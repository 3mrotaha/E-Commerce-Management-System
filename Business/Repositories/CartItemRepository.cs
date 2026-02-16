using Business.Interfaces;
using Data.Context;
using Data.Entities;
using Data.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Data.Repositories
{
    public class CartItemRepository : IRepository<CartItem>
    {
        private AppDbContext _appDbContext;
        private ILogger<CartItemRepository>? _logger;
        public CartItemRepository(AppDbContext context, ILogger<CartItemRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(CartItem entity)
        {
            try
            {
                _appDbContext.CartItems.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][CART ITEM] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][CART ITEM][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<CartItem> entities)
        {
            try
            {
                _appDbContext.CartItems.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][CART ITEM] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][CART ITEM][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var item = _appDbContext.CartItems.Find(id);

                if (item != null)
                {
                    _appDbContext.CartItems.Remove(item);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][CART ITEM] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][CART ITEM] Couldn't Find CartItem of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][CART ITEM][FAILURE] " + ex.Message);
            }
        }

        public CartItem? Get(int id)
        {
            try
            {
                // get the cart item with the id from the database
                var cartItem = _appDbContext.CartItems.Where(a => a.Id == id)
                                .FirstOrDefault();

                // log for null
                if (cartItem == null)
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][CART ITEM] Couldn't Find CartItem of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][DELETE][CART ITEM] Found CartItem in DB");
                }

                return cartItem;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CART ITEM][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(CartItem entity)
        {
            try
            {
                _appDbContext.CartItems.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][CART ITEM] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][CART ITEM][FAILURE] " + ex.Message);
            }
        }

        public List<CartItem>? GetCartItems(int cartId)
        {
            try
            {
                var cartItems = _appDbContext.CartItems.Where(c => c.CartId == cartId)
                                        .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][CART ITEM] Found " + cartItems.Count() + " Items in Cart of ID = " + cartId);

                return cartItems;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CART ITEM][FAILURE] " + ex.Message);
                // return an empty list.
                return null;
            }
        }

        public CartItem? Get(Expression<Func<CartItem, bool>> predicate)
        {
            try
            {
                // get the cart item with the id from the database
                var cartItem = _appDbContext.CartItems.Where(predicate)
                                .FirstOrDefault();

                // log for null
                if (cartItem == null)
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][CART ITEM] Couldn't Find CartItem matching the creatria");
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][DELETE][CART ITEM] Found CartItem in DB");
                }

                return cartItem;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CART ITEM][FAILURE] " + ex.Message);
                return null;
            }
        }
    }
}
