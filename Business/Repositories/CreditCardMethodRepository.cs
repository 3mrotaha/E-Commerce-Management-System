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
    public class CreditCardMethodRepository : IRepository<CreditCardPayment>, IByCustomerRepository<CreditCardPayment>
    {
        private AppDbContext _appDbContext;
        private ILogger<CreditCardMethodRepository>? _logger;
        public CreditCardMethodRepository(AppDbContext context, ILogger<CreditCardMethodRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(CreditCardPayment entity)
        {
            try
            {
                _appDbContext.PaymentMethods.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][CREDIT CARD] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][CREDIT CARD][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<CreditCardPayment> entities)
        {
            try
            {
                _appDbContext.PaymentMethods.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][CREDIT CARD] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][CREDIT CARD][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var creditCard = _appDbContext.PaymentMethods.Find(id);

                if (creditCard != null)
                {
                    _appDbContext.PaymentMethods.Remove(creditCard);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][CREDIT CARD] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][CREDIT CARD] Couldn't Find CreditCardPayment of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][CREDIT CARD][FAILURE] " + ex.Message);
            }
        }

        public CreditCardPayment? Get(int id)
        {
            try
            {
                // get the creditCard with the id from the database
                var creditCard = _appDbContext.PaymentMethods.OfType<CreditCardPayment>()
                                .Where(a => a.PaymentMethodId == id)
                                .FirstOrDefault();

                // log for null
                if (creditCard == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CREDIT CARD] Couldn't Find CreditCardPayment of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][CREDIT CARD] Found CreditCardPayment in DB");
                }

                return creditCard;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CREDIT CARD][FAILURE] " + ex.Message);
                return null;
            }
        }
        public void Update(CreditCardPayment entity)
        {
            try
            {
                _appDbContext.PaymentMethods.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][CREDIT CARD] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][CREDIT CARD][FAILURE] " + ex.Message);
            }
        }
        public List<CreditCardPayment>? GetByCustomerId(int id)
        {
            try
            {
                var creditCards = _appDbContext.PaymentMethods.OfType<CreditCardPayment>()
                                    .Where(pm => pm.CustomerId == id)
                                    .ToList();

                _logger?.LogInformation($"[REPOSITORY][GET][CREDIT CARD] Found {creditCards.Count} credit cards for customer of id = {id}");

                return creditCards;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CREDIT CARD][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<CreditCardPayment>? GetByCustomerIdFiltered(int id, Expression<Func<CreditCardPayment, bool>> predicate)
        {
            try
            {
                var creditCards = _appDbContext.PaymentMethods.OfType<CreditCardPayment>()
                                    .Where(pm => pm.CustomerId == id)
                                    .Where(predicate)
                                    .ToList();

                _logger?.LogInformation($"[REPOSITORY][GET][CREDIT CARD] Found {creditCards.Count} credit cards for customer of id = {id}");

                return creditCards;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CREDIT CARD][FAILURE] " + ex.Message);
                return null;
            }
        }

        public CreditCardPayment? Get(Expression<Func<CreditCardPayment, bool>> predicate)
        {
            try
            {
                var creditCard = _appDbContext.PaymentMethods.OfType<CreditCardPayment>()
                                    .Where(predicate)
                                    .FirstOrDefault();

                if (creditCard == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CREDIT CARD] Couldn't Find CreditCardPayment matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][CREDIT CARD] Found CreditCardPayment in DB");
                }

                return creditCard;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CREDIT CARD][FAILURE] " + ex.Message);
                return null;
            }
        }
    }
}
