using Business.Interfaces;
using Data.Context;
using Data.Interfaces;
using Microsoft.Extensions.Logging;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories
{
    public class OrderRepository : IRepository<Order>, IByCustomerRepository<Order>
    {
        private AppDbContext _appDbContext;
        private ILogger<OrderRepository>? _logger;
        public OrderRepository(AppDbContext context, ILogger<OrderRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Order entity)
        {
            try
            {
                _appDbContext.Orders.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][ORDER] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][ORDER][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Order> entities)
        {
            try
            {
                _appDbContext.Orders.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][ORDER] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][ORDER][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var order = _appDbContext.Orders.Find(id);

                if (order != null)
                {
                    _appDbContext.Orders.Remove(order);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][ORDER] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][ORDER] Couldn't Find Order of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][ORDER][FAILURE] " + ex.Message);
            }
        }

        public Order? Get(int id)
        {
            try
            {
                // get the order with the id from the database
                var order = _appDbContext.Orders.Where(a => a.OrderId == id)
                                .FirstOrDefault();

                // log for null
                if (order == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ORDER] Couldn't Find Order of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][ORDER] Found Order in DB");
                }

                return order;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ORDER][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Order>? GetByCustomerId(int id)
        {
            try
            {
                // get the order with the id from the database
                var orders = _appDbContext.Orders.Where(a => a.CustomerId == id)
                                .ToList();

                _logger?.LogError("[REPOSITORY][GET][ORDER] Found " + orders.Count + " orders for customer id = " + id);

                return orders;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ORDER][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Order>? GetByCustomerIdFiltered(int id, Expression<Func<Order, bool>> predicate)
        {
            try
            {
                // get the order with the id from the database
                var orders = _appDbContext.Orders.Where(a => a.CustomerId == id)
                                .Where(predicate)
                                .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][ORDER] Found " + orders.Count + " orders for customer id = " + id);

                return orders;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ORDER][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Order entity)
        {
            try
            {
                _appDbContext.Orders.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][ORDER] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][ORDER][FAILURE] " + ex.Message);
            }
        }

        public Order? Get(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var order = _appDbContext.Orders.Where(predicate)
                                .FirstOrDefault();

                if (order == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ORDER] Couldn't Find Order matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][ORDER] Found Order in DB");
                }

                return order;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ORDER][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Order> GetAll(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var orders = _appDbContext.Orders.Include(o => o.OrderItems)
                                .ThenInclude(oi => oi.Product)
                                .ThenInclude(p => p.ProductReviews)
                                .Where(predicate)
                                .ToList();

                return orders;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GETALL][ORDER][FAILURE] " + ex.Message);
                return new List<Order>();
            }
        }
    }
}
