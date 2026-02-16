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
    public class CustomerRepository : IRepository<Customer>, IAccountRepository<Customer>
    {
        private AppDbContext _appDbContext;
        private ILogger<CustomerRepository>? _logger;
        public CustomerRepository(AppDbContext context, ILogger<CustomerRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Customer entity)
        {
            try
            {
                _appDbContext.Accounts.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][CUSTOMER] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][CUSTOMER][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Customer> entities)
        {
            try
            {
                _appDbContext.Accounts.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][CUSTOMER] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][CUSTOMER][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var acc = _appDbContext.Accounts.Find(id);

                if (acc != null)
                {
                    _appDbContext.Accounts.Remove(acc);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][CUSTOMER] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][CUSTOMER] Couldn't Find Customer Account of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][CUSTOMER][FAILURE] " + ex.Message);
            }
        }

        public Customer? Get(int id)
        {
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Customer>()
                                .Where(a => a.Id == id)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CUSTOMER] Couldn't Find Customer Account of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][CUSTOMER] Found Customer in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CUSTOMER][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Customer? GetWithEmail(string email)
        {
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Customer>()
                                .Where(a => a.Email == email)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CUSTOMER] Couldn't Find Customer Account of Email = " + email);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][CUSTOMER] Found Customer in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CUSTOMER][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Customer? GetWithPhoneNumber(string phoneNumber)
        {
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Customer>()
                                .Where(a => a.Phone == phoneNumber)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CUSTOMER] Couldn't Find Customer Account of Phone = " + phoneNumber);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][CUSTOMER] Found Customer in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CUSTOMER][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Customer? GetWithUsername(string username)
        {
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Customer>()
                                .Where(a => a.LoginCreds.Username == username)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CUSTOMER] Couldn't Find Customer Account of Username = " + username);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][CUSTOMER] Found Customer in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CUSTOMER][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Customer entity)
        {
            try
            {
                _appDbContext.Accounts.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][CUSTOMER] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][CUSTOMER][FAILURE] " + ex.Message);
            }
        }

        public Customer? Get(Expression<Func<Customer, bool>> predicate)
        {
            try
            {
                var customer = _appDbContext.Accounts.OfType<Customer>()
                                .Where(predicate)
                                .FirstOrDefault();

                if (customer == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CUSTOMER] Couldn't Find Customer matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][CUSTOMER] Found Customer in DB");
                }

                return customer;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CUSTOMER][FAILURE] " + ex.Message);
                return null;
            }
        }
    }
}
