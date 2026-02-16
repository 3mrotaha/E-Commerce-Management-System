using Business.Interfaces;
using Data.Context;
using Data.Entities;
using Data.Interfaces;
using Data.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Data.Repositories
{
    public class PaymentRepository : IRepository<Payment>, IByCustomerRepository<Payment>
    {
        private AppDbContext _appDbContext;
        private ILogger<PaymentRepository>? _logger;
        public PaymentRepository(AppDbContext context, ILogger<PaymentRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Payment entity)
        {
            try
            {
                _appDbContext.Payments.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][PAYMENT] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][PAYMENT][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Payment> entities)
        {
            try
            {
                _appDbContext.Payments.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][PAYMENT] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][PAYMENT][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var payment = _appDbContext.Payments.Find(id);

                if (payment != null)
                {
                    _appDbContext.Payments.Remove(payment);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][PAYMENT] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][PAYMENT] Couldn't Find Payment of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][PAYMENT][FAILURE] " + ex.Message);
            }
        }

        public Payment? Get(int id)
        {
            try
            {
                // get the payment with the id from the database
                var payment = _appDbContext.Payments.Where(a => a.Id == id)
                                .FirstOrDefault();

                // log for null
                if (payment == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PAYMENT] Couldn't Find Payment of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][PAYMENT] Found Payment in DB");
                }

                return payment;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PAYMENT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Payment>? GetByCustomerId(int id)
        {
            try
            {

                var payments = _appDbContext.Payments.Include(p => p.Invoice)
                                                    .ThenInclude(i => i.Order)
                                                    .Where(p => p.Invoice != null && p.Invoice.Order != null && p.Invoice.Order.CustomerId == id)
                                                    .ToList();

                _logger?.LogInformation($"[REPOSITORY][GET][PAYMENT] Found {payments.Count} payments for customer of id = {id}");

                return payments;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PAYMENT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Payment>? GetByCustomerIdFiltered(int id, Expression<Func<Payment, bool>> predicate)
        {
            try
            {
                var payments = _appDbContext.Payments.Include(p => p.Invoice)
                                                    .ThenInclude(i => i.Order)
                                                    .Where(p => p.Invoice != null && p.Invoice.Order != null && p.Invoice.Order.CustomerId == id)
                                                    .Where(predicate)
                                                    .ToList();

                _logger?.LogInformation($"[REPOSITORY][GET][PAYMENT] Found {payments.Count} payments for customer of id = {id}");

                return payments;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PAYMENT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Payment? Get(Expression<Func<Payment, bool>> predicate)
        {
            try
            {
                var payment = _appDbContext.Payments.Where(predicate)
                                .FirstOrDefault();

                if (payment == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PAYMENT] Couldn't Find Payment matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][PAYMENT] Found Payment in DB");
                }

                return payment;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PAYMENT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Payment entity)
        {
            try
            {
                _appDbContext.Payments.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][PAYMENT] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][PAYMENT][FAILURE] " + ex.Message);
            }
        }
    }
}
