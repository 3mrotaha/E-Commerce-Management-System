using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services
{
    public enum ProductAddStatus
    {
        Success,
        Error_Product_Name_Invalid,
        Error_Product_Exists,
        Error_Product_Category_Invalid,
        Error_Product_Price_Invalid,
        Error_Product_Stock_Invalid,
        Failure
    }

    public enum ProductRemoveStatus
    {
        Success,
        Error_Product_Not_Found,
        Failure
    }

    public struct ProductParams
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int? CategoryId { get; set; }
    }

    public class ProductService
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _productCategories;
        private readonly AppDbContext _appDbContext;
        private readonly ILogger? _logger = null;

        public ProductService(AppDbContext context, bool enableLogging = false)
        {
            _appDbContext = context;

            _productRepository = new ProductRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<ProductRepository>() : null
            );

            _productCategories = new CategoryRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<CategoryRepository>() : null
            );

            if (enableLogging)
                _logger = AppDbContext.AppContextLoggerFactory.CreateLogger<ProductService>();
        }

        public ProductAddStatus AddProduct(ProductParams productReq)
        {

            if (!IsValidProductName(productReq.Name))
            {
                _logger?.LogWarning("[SERVICE][ADD][PRODUCT][FAILURE] Product name is invalid");
                return ProductAddStatus.Error_Product_Name_Invalid;
            }
            else if (productReq.Price < 0)
            {
                _logger?.LogWarning("[SERVICE][ADD][PRODUCT][FAILURE] Product price is invalid");
                return ProductAddStatus.Error_Product_Price_Invalid;
            }
            else if (productReq.StockQuantity < 0)
            {
                _logger?.LogWarning("[SERVICE][ADD][PRODUCT][FAILURE] Product stock quantity is invalid");
                return ProductAddStatus.Error_Product_Stock_Invalid;
            }
            else if (productReq.CategoryId >= 0 && _productCategories.Get((int)productReq.CategoryId) == null)
            {
                _logger?.LogWarning("[SERVICE][ADD][PRODUCT][FAILURE] Product has no valid category");
                return ProductAddStatus.Error_Product_Category_Invalid;
            }
            else if (_productRepository.Get(p => p.Name == productReq.Name && !p.IsDeleted) != null)
            {
                _logger?.LogWarning("[SERVICE][ADD][PRODUCT][FAILURE] Product with the same name already exists");
                return ProductAddStatus.Error_Product_Exists;
            }

            Product product = new Product
            {
                Name = productReq.Name,
                Price = productReq.Price,
                StockQuantity = (uint)productReq.StockQuantity,
                CategoryId = productReq.CategoryId,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _productRepository.Add(product);
            return ProductAddStatus.Success;
        }

        public ProductRemoveStatus RemoveProduct(int productId)
        {
            var product = _productRepository.Get(productId);
            if (product == null || product.IsDeleted)
            {
                _logger?.LogWarning("[SERVICE][REMOVE][PRODUCT][FAILURE] Product not found");
                return ProductRemoveStatus.Error_Product_Not_Found;
            }
            _productRepository.Delete(productId);            
            return ProductRemoveStatus.Success;
        }

        public bool PurchasedByCustomer(int productId, int customerId)
        {
            try
            {
                var purchaseExists = _appDbContext.OrderItems
                                        .Include(o => o.Order)
                                        .Any(oi => oi.ProductId == productId && oi.Order.CustomerId == customerId);
                _logger?.LogInformation("[SERVICE][CHECK][PURCHASED] Checked purchase record for Product ID: " + productId + " and Customer ID: " + customerId);
                return purchaseExists;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "[SERVICE][CHECK][PURCHASED][FAILURE] Exception occurred while checking purchase record");
                return false;
            }
        }

        public IEnumerable<Product> GetNextNProducts(int n, int offset = 0)
        {
            try
            {
                var nextNProducts = _appDbContext.Products.Skip(offset)
                                        .Take(n);

                _logger?.LogInformation("[SERVICE][GET][PRODUCTS] Fetched next " + n);


                return nextNProducts;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "[SERVICE][GET][PRODUCTS][FAILURE] Exception occurred while fetching products");
                return new List<Product>();
            }
        }

        public IEnumerable<Product> GetNextNProducts(IEnumerable<Product> products, int n, int offset = 0)
        {
            try
            {
                var nextNProducts = products.Skip(offset)
                                        .Take(n);

                _logger?.LogInformation("[SERVICE][GET][PRODUCTS] Fetched next " + n);


                return nextNProducts;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "[SERVICE][GET][PRODUCTS][FAILURE] Exception occurred while fetching products");
                return new List<Product>();
            }
        }

        private static bool IsValidProductName(string name)
        {
            if(string.IsNullOrWhiteSpace(name) || name.Length < 3 || name.Length > 100)
            {
                return false;
            }

            // has only a-z, A-Z, 0-9, spaces, hyphens, underscores, parentheses
            return System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z0-9 \-_\(\)]+$");
        }

    }
}
