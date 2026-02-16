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
    public class PayPalMethodRepository : IRepository<PayPalPayment>, IByCustomerRepository<PayPalPayment>
    {
        private AppDbContext _appDbContext;
        private ILogger<PayPalMethodRepository>? _logger;
        public PayPalMethodRepository(AppDbContext context, ILogger<PayPalMethodRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(PayPalPayment entity)
        {
            try
            {
                _appDbContext.PaymentMethods.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][PAYPAL] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][PAYPAL][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<PayPalPayment> entities)
        {
            try
            {
                _appDbContext.PaymentMethods.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][PAYPAL] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][PAYPAL][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var paypalAcc = _appDbContext.PaymentMethods.Find(id);

                if (paypalAcc != null)
                {
                    _appDbContext.PaymentMethods.Remove(paypalAcc);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][PAYPAL] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][PAYPAL] Couldn't Find PayPalPayment of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][PAYPAL][FAILURE] " + ex.Message);
            }
        }

        public PayPalPayment? Get(int id)
        {
            try
            {
                // get the paypalAcc with the id from the database
                var paypalAcc = _appDbContext.PaymentMethods.OfType<PayPalPayment>()
                                .Where(a => a.PaymentMethodId == id)
                                .FirstOrDefault();

                // log for null
                if (paypalAcc == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PAYPAL] Couldn't Find PayPalPayment of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][PAYPAL] Found PayPalPayment in DB");
                }

                return paypalAcc;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PAYPAL][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<PayPalPayment>? GetByCustomerId(int id)
        {
            try
            {
                var paypalAccs = _appDbContext.PaymentMethods.OfType<PayPalPayment>()
                                    .Where(pm => pm.CustomerId == id)
                                    .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][PAYPAL] Found " + paypalAccs.Count + " Paypal Accounts for customer of id = " + id);

                return paypalAccs;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PAYPAL][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<PayPalPayment>? GetByCustomerIdFiltered(int id, Expression<Func<PayPalPayment, bool>> predicate)
        {
            try
            {
                var paypalAccs = _appDbContext.PaymentMethods.OfType<PayPalPayment>()
                                    .Where(pm => pm.CustomerId == id)
                                    .Where(predicate)
                                    .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][PAYPAL] Found " + paypalAccs.Count + " Paypal Accounts for customer of id = " + id);

                return paypalAccs;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PAYPAL][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(PayPalPayment entity)
        {
            try
            {
                _appDbContext.PaymentMethods.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][PAYPAL] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][PAYPAL][FAILURE] " + ex.Message);
            }
        }

        public PayPalPayment? Get(Expression<Func<PayPalPayment, bool>> predicate)
        {
            try
            {
                var paypal = _appDbContext.PaymentMethods.OfType<PayPalPayment>()
                                    .Where(predicate)
                                    .FirstOrDefault();

                if (paypal == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PAYPAL] Couldn't Find PayPalPayment matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][PAYPAL] Found PayPalPayment in DB");
                }

                return paypal;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PAYPAL][FAILURE] " + ex.Message);
                return null;
            }
        }
    }
}
