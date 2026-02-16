using Business.Interfaces;
using Data.Context;
using Data.Interfaces;
using Microsoft.Extensions.Logging;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Data.Repositories
{
    public class ProductRepository : IRepository<Product>
    {
        private AppDbContext _appDbContext;
        private ILogger<ProductRepository>? _logger;
        public ProductRepository(AppDbContext context, ILogger<ProductRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Product entity)
        {
            try
            {
                _appDbContext.Products.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][PRODUCT] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][PRODUCT][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Product> entities)
        {
            try
            {
                _appDbContext.Products.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][PRODUCT] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][PRODUCT][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var product = _appDbContext.Products.Find(id);

                if (product != null)
                {
                    _appDbContext.Products.Remove(product);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][PRODUCT] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][PRODUCT] Couldn't Find Product of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][PRODUCT][FAILURE] " + ex.Message);
            }
        }

        public Product? Get(int id)
        {
            try
            {
                // get the product with the id from the database
                var product = _appDbContext.Products.Where(a => a.ProductId == id)
                                .FirstOrDefault();

                // log for null
                if (product == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PRODUCT] Couldn't Find Product of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][PRODUCT] Found Product in DB");
                }

                return product;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PRODUCT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Product entity)
        {
            try
            {
                _appDbContext.Products.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][PRODUCT] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][PRODUCT][FAILURE] " + ex.Message);
            }
        }

        public Product? Get(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                var product = _appDbContext.Products.Where(predicate)
                                    .FirstOrDefault();

                if (product == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PRODUCT] Couldn't Find Product matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][PRODUCT] Found Product in DB");
                }

                return product;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PRODUCT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Product>? GetAll(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                var products = _appDbContext.Products
                        .Include(p => p.Category)
                        .Include(p => p.ProductReviews)
                        .Where(predicate)
                        .ToList();

                if (products == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PRODUCT] Couldn't Find Product matching the criteria");
                    return new List<Product>();
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][PRODUCT] Found Product in DB");
                }

                return products;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PRODUCT][FAILURE] " + ex.Message);
                return new List<Product>();
            }
        }
    }
}
