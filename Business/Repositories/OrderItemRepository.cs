using Business.Interfaces;
using Data.Context;
using Data.Interfaces;
using Microsoft.Extensions.Logging;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Data.Repositories
{
    public class OrderItemRepository : IRepository<OrderItem>
    {
        private AppDbContext _appDbContext;
        private ILogger<OrderItemRepository>? _logger;
        public OrderItemRepository(AppDbContext context, ILogger<OrderItemRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(OrderItem entity)
        {
            try
            {
                _appDbContext.OrderItems.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][ORDER ITEM] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][ORDER ITEM][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<OrderItem> entities)
        {
            try
            {
                _appDbContext.OrderItems.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][ORDER ITEM] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][ORDER ITEM][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var orderItems = _appDbContext.OrderItems.Find(id);

                if (orderItems != null)
                {
                    _appDbContext.OrderItems.Remove(orderItems);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][ORDER ITEM] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][ORDER ITEM] Couldn't Find OrderItem of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][ORDER ITEM][FAILURE] " + ex.Message);
            }
        }

        public OrderItem? Get(int id)
        {
            try
            {
                // get the orderItems with the id from the database
                var orderItems = _appDbContext.OrderItems.Where(a => a.OrderItemId == id)
                                .FirstOrDefault();

                // log for null
                if (orderItems == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ORDER ITEM] Couldn't Find OrderItem of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ORDER ITEM] Found OrderItem in DB");
                }

                return orderItems;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ORDER ITEM][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(OrderItem entity)
        {
            try
            {
                _appDbContext.OrderItems.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][ORDER ITEM] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][ORDER ITEM][FAILURE] " + ex.Message);
            }
        }

        public OrderItem? Get(Expression<Func<OrderItem, bool>> predicate)
        {
            try
            {
                var orderItem = _appDbContext.OrderItems.Where(predicate)
                                .FirstOrDefault();

                if (orderItem == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ORDER ITEM] Couldn't Find OrderItem matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][ORDER ITEM] Found OrderItem in DB");
                }

                return orderItem;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ORDER ITEM][FAILURE] " + ex.Message);
                return null;
            }
        }
    }
}
