using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services
{
    public enum CartItemAddStatus
    {
        Success, Failure
    }
    public enum CartItemDeleteStatus
    {
        Success, Failure
    }
    public enum CartItemUpdateStatus
    {
        Success, Failure
    }

    public enum ClearCartStatus
    {
        Success, Failure
    }

    public struct CartItemRequest
    {
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public uint Quantity { get; set; }
    }

    public class CartService
    {
        private readonly CartRepository _cartRepository;
        private readonly CartItemRepository _cartItemRepository;
        private readonly ProductRepository _productRepository;
        private readonly ILogger? _logger = null;

        public CartService(AppDbContext context, bool enableLogging = false)
        {
            _cartItemRepository = new CartItemRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<CartItemRepository>() : null
            );
            _cartRepository = new CartRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<CartRepository>() : null
            );
            _productRepository = new ProductRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<ProductRepository>() : null
            );
            if (enableLogging)
                _logger = AppDbContext.AppContextLoggerFactory.CreateLogger<CartService>();
        }
        
        public int GetActiveCartId(int customerId)
        {
            var cart = _cartRepository.GetByCustomerIdFiltered(customerId, c => c.IsDeleted == false)?
                                        .FirstOrDefault();
            return cart?.Id ?? 0;
        }

        public List<CartItem> GetCartItems(int cartId)
        {
            try
            {
                var cartItems = _cartItemRepository.GetCartItems(cartId);

                if (cartItems == null)
                {
                    _logger?.LogWarning("[SERVICE][CART][GET ITEMS] No items found for cart ID " + cartId);
                    return new List<CartItem>();
                }

                return cartItems;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[SERVICE][CART][GET ITEMS][FAILURE] " + ex.Message);
                return new List<CartItem>();
            }
        }

        public CartItemAddStatus AddCartItem(CartItemRequest cartItemRequest)
        {
            try
            {
                var product = _productRepository.Get(cartItemRequest.ProductId);
                if (product == null)
                {
                    _logger?.LogWarning("[SERVICE][CART][ADD ITEM] Product not found");
                    return CartItemAddStatus.Failure;
                }
                var cart = _cartRepository.GetByCustomerIdFiltered(cartItemRequest.CustomerId, c => c.IsDeleted == false)?
                                            .FirstOrDefault();
                if (cart == null)
                {
                    cart = new Cart()
                    {
                        CustomerId = cartItemRequest.CustomerId,
                        Date = DateTime.UtcNow,
                        IsDeleted = false
                    };
                    
                    _cartRepository.Add(cart);

                    _logger?.LogInformation("[SERVICE][CART][ADD ITEM] New cart created for customer ID " + cartItemRequest.CustomerId);

                    // Need to retrieve the cart again to get the generated ID
                    cart = _cartRepository.GetByCustomerIdFiltered(cartItemRequest.CustomerId, c => c.IsDeleted == false)?
                                            .FirstOrDefault();

                    if (cart == null)
                    {
                        _logger?.LogError("[SERVICE][CART][ADD ITEM][FAILURE] Unable to retrieve newly created cart for customer ID " + cartItemRequest.CustomerId);
                        throw new Exception("Failed to create or retrieve new cart.");
                    }
                }

                // check if the cart item is in the cart already
                var existingCartItem = _cartItemRepository.Get(ci => ci.CartId == cart.Id &&
                                                                ci.ProductId == cartItemRequest.ProductId &&
                                                                ci.CustomerId == cartItemRequest.CustomerId);
                if (existingCartItem == null) // items not found in cart
                {
                    var cartItem = new CartItem
                    {
                        CartId = cart.Id,
                        CustomerId = cart.CustomerId,
                        ProductId = cartItemRequest.ProductId,
                        Quantity = cartItemRequest.Quantity
                    };

                    _cartItemRepository.Add(cartItem);
                }
                else
                {
                    existingCartItem.Quantity += cartItemRequest.Quantity;
                    _cartItemRepository.Update(existingCartItem);
                }

                return CartItemAddStatus.Success;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[SERVICE][CART][ADD ITEM][FAILURE] " + ex.Message);
                return CartItemAddStatus.Failure;
            }
        }

        public CartItemUpdateStatus UpdateCartItemQuantity(int cartId, int cartItemId, uint newQuantity)
        {
            try
            {
                var cartItem = _cartItemRepository.Get(cartItemId);
                if (cartItem == null || cartItem.CartId != cartId)
                {
                    _logger?.LogWarning("[SERVICE][CART][UPDATE ITEM] Cart item not found or does not belong to the specified cart");
                    return CartItemUpdateStatus.Failure;
                }

                cartItem.Quantity = newQuantity;
                _cartItemRepository.Update(cartItem);
                return CartItemUpdateStatus.Success;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[SERVICE][CART][UPDATE ITEM][FAILURE] " + ex.Message);
                return CartItemUpdateStatus.Failure;
            }
        }

        public CartItemDeleteStatus DeleteCartItem(int cartId, int cartItemId)
        {
            try
            {
                var cartItem = _cartItemRepository.Get(cartItemId);
                if (cartItem == null || cartItem.CartId != cartId)
                {
                    _logger?.LogWarning("[SERVICE][CART][DELETE ITEM] Cart item not found or does not belong to the specified cart");
                    return CartItemDeleteStatus.Failure;
                }
                _cartItemRepository.Delete(cartItemId);
                return CartItemDeleteStatus.Success;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[SERVICE][CART][DELETE ITEM][FAILURE] " + ex.Message);
                return CartItemDeleteStatus.Failure;
            }
        }

        public ClearCartStatus ClearCart(int cartId)
        {
            try
            {
                // delete the current cart
                _cartRepository.Delete(cartId);

                return ClearCartStatus.Success;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[SERVICE][CART][CLEAR CART][FAILURE] " + ex.Message);
                return ClearCartStatus.Failure;
            }
        }
    }
}
