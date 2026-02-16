using Business.Interfaces;
using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Business.Repositories
{
    public class AccountRepository : IRepository<Account>, IAccountRepository<Account>
    {
        private AppDbContext _appDbContext;
        private ILogger<AccountRepository>? _logger;
        public AccountRepository(AppDbContext context, ILogger<AccountRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Account entity)
        {
            try
            {
                _appDbContext.Accounts.Add(entity);
                _appDbContext.SaveChanges();
                _logger?.LogInformation("[REPOSITORY][ADD][ACCOUNT] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][ACCOUNT][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Account> entities)
        {
            try
            {
                _appDbContext.Accounts.AddRange(entities);
                _appDbContext.SaveChanges();
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][ACCOUNT] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][ACCOUNT][FAILURE] " + ex.Message);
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
                    _appDbContext.SaveChanges();
                    _logger?.LogInformation("[REPOSITORY][DELETE][ACCOUNT] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][ACCOUNT] Couldn't Find Account of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][ACCOUNT][FAILURE] " + ex.Message);
            }
        }

        public Account? Get(int id)
        {
            try
            {
                var account = _appDbContext.Accounts
                                .Where(a => a.Id == id)
                                .FirstOrDefault();

                if (account == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ACCOUNT] Couldn't Find Account of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ACCOUNT] Found Account in DB");
                }

                return account;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ACCOUNT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Account? Get(Expression<Func<Account,bool>> predicate)
        {
            try
            {
                var account = _appDbContext.Accounts
                                .Where(predicate)
                                .FirstOrDefault();

                if (account == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ACCOUNT] Couldn't Find Account matching the criteria");
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ACCOUNT] Found Account in DB");
                }

                return account;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ACCOUNT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Account? GetWithEmail(string email)
        {
            try
            {
                var account = _appDbContext.Accounts
                                .Where(a => a.Email == email)
                                .FirstOrDefault();

                if (account == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ACCOUNT] Couldn't Find Account of Email = " + email);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ACCOUNT] Found Account in DB");
                }

                return account;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ACCOUNT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Account? GetWithPhoneNumber(string phoneNumber)
        {
            try
            {
                var account = _appDbContext.Accounts
                                .Where(a => a.Phone == phoneNumber)
                                .FirstOrDefault();

                if (account == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ACCOUNT] Couldn't Find Account of Phone = " + phoneNumber);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ACCOUNT] Found Account in DB");
                }

                return account;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ACCOUNT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Account? GetWithUsername(string username)
        {
            try
            {
                var account = _appDbContext.Accounts
                                .Where(a => a.LoginCreds.Username == username)
                                .FirstOrDefault();

                if (account == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ACCOUNT] Couldn't Find Account of Username = " + username);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ACCOUNT] Found Account in DB");
                }

                return account;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ACCOUNT][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Account entity)
        {
            try
            {
                _appDbContext.Accounts.Update(entity);
                _appDbContext.SaveChanges();
                _logger?.LogInformation("[REPOSITORY][UPDATE][ACCOUNT] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][ACCOUNT][FAILURE] " + ex.Message);
            }
        }
    }
}
