using Castle.Core.Logging;
using Data.Context;
using Business.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Data.Entities;
using System.Linq.Expressions;

namespace Data.Repositories
{
    public class AdminRepository : IRepository<Admin>, IAccountRepository<Admin>
    {
        private AppDbContext _appDbContext;
        private ILogger<AdminRepository>? _logger;
        public AdminRepository(AppDbContext context, ILogger<AdminRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Admin entity)
        {
            try
            {
                _appDbContext.Accounts.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][ADMIN] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][ADMIN][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Admin> entities)
        {
            try
            {
                _appDbContext.Accounts.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][ADMIN] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][ADMIN][FAILURE] " + ex.Message);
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
                    _logger?.LogInformation("[REPOSITORY][DELETE][ADMIN] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][ADMIN] Couldn't Find Admin Account of ID = " + id);
                }                    
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][ADMIN][FAILURE] " + ex.Message);
            }
        }

        public Admin? Get(int id)
        {       
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Admin>()
                                .Where(a => a.Id == id)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ADMIN] Couldn't Find Admin Account of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ADMIN] Found Admin in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ADMIN][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Admin? Get(Expression<Func<Admin, bool>> predicate)
        {
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Admin>()
                                .Where(predicate)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ADMIN] Couldn't Find Admin Account matching the creatria");
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ADMIN] Found Admin in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ADMIN][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Admin? GetWithEmail(string email)
        {
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Admin>()
                                .Where(a => a.Email == email)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ADMIN] Couldn't Find Admin Account of Email = " + email);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ADMIN] Found Admin in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ADMIN][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Admin? GetWithPhoneNumber(string phoneNumber)
        {
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Admin>()
                                .Where(a => a.Phone == phoneNumber)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ADMIN] Couldn't Find Admin Account of Phone = " + phoneNumber);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ADMIN] Found Admin in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ADMIN][FAILURE] " + ex.Message);
                return null;
            }
        }

        public Admin? GetWithUsername(string username)
        {
            try
            {
                // get the account with the id from the database
                var admin = _appDbContext.Accounts.OfType<Admin>()
                                .Where(a => a.LoginCreds.Username == username)
                                .FirstOrDefault();

                // log for null
                if (admin == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][ADMIN] Couldn't Find Admin Account of Username = " + username);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][ADMIN] Found Admin in DB");
                }

                return admin;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][ADMIN][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Admin entity)
        {
            try
            {
                _appDbContext.Accounts.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][ADMIN] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][ADMIN][FAILURE] " + ex.Message);
            }
        }
    }
}
