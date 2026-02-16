using Business.Interfaces;
using Data.Context;
using Data.Interfaces;
using Microsoft.Extensions.Logging;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Expressions;

namespace Data.Repositories
{
    public class CartRepository : IRepository<Cart>, IByCustomerRepository<Cart>
    {
        private AppDbContext _appDbContext;
        private ILogger<CartRepository>? _logger;
        public CartRepository(AppDbContext context, ILogger<CartRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Cart entity)
        {
            try
            {
                _appDbContext.Carts.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][CART] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][CART][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Cart> entities)
        {
            try
            {
                _appDbContext.Carts.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][CART] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][CART][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var cart = _appDbContext.Carts.Find(id);

                if (cart != null)
                {
                    _appDbContext.Carts.Remove(cart);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][CART] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][CART] Couldn't Find Cart of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][CART][FAILURE] " + ex.Message);
            }
        }

        public Cart? Get(int id)
        {
            try
            {
                // get the cart with the id from the database
                var cart = _appDbContext.Carts.Where(a => a.Id == id)
                                .FirstOrDefault();

                // log for null
                if (cart == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CART] Couldn't Find Cart of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][CART] Found Cart in DB");
                }

                return cart;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CART][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Cart entity)
        {
            try
            {
                _appDbContext.Carts.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][CART] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][CART][FAILURE] " + ex.Message);
            }
        }
        public List<Cart>? GetByCustomerId(int id)
        {
            try
            {
                // get the customer current active cart.
                var carts = _appDbContext.Carts.Where(c => c.CustomerId == id)
                    .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][CART] Found " + carts.Count() + " carts for customer of ID = " + id);

                return carts;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CART][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Cart>? GetByCustomerIdFiltered(int id, Expression<Func<Cart, bool>> predicate)
        {
            try
            {
                // get the customer current active cart.
                var carts = _appDbContext.Carts.Where(c => c.CustomerId == id)
                    .Where(predicate)
                    .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][CART] Found " + carts.Count() + " carts for customer of ID = " + id);

                return carts;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CART][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Cart? Get(Expression<Func<Cart, bool>> predicate)
        {
            try
            {
                // get the cart with the id from the database
                var cart = _appDbContext.Carts.Where(predicate)
                                .FirstOrDefault();

                // log for null
                if (cart == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CART] Couldn't Find Cart matching the criteria");
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][CART] Found Cart in DB");
                }

                return cart;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CART][FAILURE] " + ex.Message);
                return null;
            }
        }
    }
}
