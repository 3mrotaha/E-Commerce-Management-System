using Business.Interfaces;
using Data.Context;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Data.Repositories
{
    public class InvoiceRepository : IRepository<Invoice>, IByCustomerRepository<Invoice>
    {
        private AppDbContext _appDbContext;
        private ILogger<InvoiceRepository>? _logger;
        public InvoiceRepository(AppDbContext context, ILogger<InvoiceRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Invoice entity)
        {
            try
            {
                _appDbContext.Invoices.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][INVOICE] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][INVOICE][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Invoice> entities)
        {
            try
            {
                _appDbContext.Invoices.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][INVOICE] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][INVOICE][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var invoice = _appDbContext.Invoices.Find(id);

                if (invoice != null)
                {
                    _appDbContext.Invoices.Remove(invoice);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][INVOICE] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][INVOICE] Couldn't Find Invoice of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][INVOICE][FAILURE] " + ex.Message);
            }
        }

        public Invoice? Get(int id)
        {
            try
            {
                // get the invoice with the id from the database
                var invoice = _appDbContext.Invoices.Where(a => a.InvoiceId == id)
                                .FirstOrDefault();

                // log for null
                if (invoice == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][INVOICE] Couldn't Find Invoice of ID = " + id);
                } 
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][INVOICE] Found Invoice in DB");
                }

                return invoice;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][INVOICE][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Invoice>? GetByCustomerId(int id)
        {
            try
            {
                // get the invoice with the id from the database
                var invoices = _appDbContext.Invoices
                                .Include(i => i.Order)
                                .Where(i => i.Order != null && i.Order.CustomerId == id)
                                .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][CART] Found " + invoices.Count() + " invoices for customer of ID = " + id);

                return invoices;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][INVOICE][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Invoice>? GetByCustomerIdFiltered(int id, Expression<Func<Invoice, bool>> predicate)
        {
            try
            {
                // get the invoice with the id from the database
                var invoices = _appDbContext.Invoices
                                .Include(i => i.Order)
                                .Where(i => i.Order != null && i.Order.CustomerId == id)
                                .Where(predicate)
                                .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][CART] Found " + invoices.Count() + " invoices for customer of ID = " + id);

                return invoices;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][INVOICE][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Invoice entity)
        {
            try
            {
                _appDbContext.Invoices.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][INVOICE] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][INVOICE][FAILURE] " + ex.Message);
            }
        }

        public Invoice? Get(Expression<Func<Invoice, bool>> predicate)
        {
            try
            {
                var invoice = _appDbContext.Invoices
                                .Where(predicate)
                                .FirstOrDefault();

                if (invoice == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][INVOICE] Couldn't Find Invoice matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][INVOICE] Found Invoice in DB");
                }

                return invoice;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][INVOICE][FAILURE] " + ex.Message);
                return null;
            }
        }

    }
}
