using Business.Interfaces;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Data.Repositories
{
    public class RecieptRepository : IRepository<Dictionary<string, object>>
    {
        private AppDbContext _appDbContext;
        private ILogger<RecieptRepository>? _logger;
        public RecieptRepository(AppDbContext context, ILogger<RecieptRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Dictionary<string, object> entity)
        {
            try
            {
                _appDbContext.Receipts.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][RECEIPT] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][RECEIPT][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Dictionary<string, object>> entities)
        {
            try
            {
                _appDbContext.Receipts.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][RECEIPT] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][RECEIPT][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var receipt = _appDbContext.Receipts.Find(id);

                if (receipt != null)
                {
                    _appDbContext.Receipts.Remove(receipt);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][RECEIPT] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][RECEIPT] Couldn't Find Receipt of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][RECEIPT][FAILURE] " + ex.Message);
            }
        }

        public Dictionary<string, object>? Get(int id)
        {
            try
            {
                // get the receipt with the id from the database
                var receipt = _appDbContext.Receipts.Where(a => (int)a["ReceiptId"] == id)
                                .FirstOrDefault();

                // log for null
                if (receipt == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][RECEIPT] Couldn't Find Receipt of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][RECEIPT] Found Receipt in DB");
                }

                return receipt;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][RECEIPT][FAILURE] " + ex.Message);
                return null;
            }
        }      

        public void Update(Dictionary<string, object> entity)
        {
            try
            {
                _appDbContext.Receipts.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][RECEIPT] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][RECEIPT][FAILURE] " + ex.Message);
            }
        }

        public Dictionary<string, object>? Get(Expression<Func<Dictionary<string, object>, bool>> predicate)
        {
            try
            {
                var receipt = _appDbContext.Receipts.Where(predicate).FirstOrDefault();

                if (receipt == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][RECEIPT] Couldn't Find Receipt matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][RECEIPT] Found Receipt in DB");
                }

                return receipt;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][RECEIPT][FAILURE] " + ex.Message);
                return null;
            }
        }
    }
}
