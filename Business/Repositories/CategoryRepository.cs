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
    public class CategoryRepository : IRepository<Category>
    {
        private AppDbContext _appDbContext;
        private ILogger<CategoryRepository>? _logger;
        public CategoryRepository(AppDbContext context, ILogger<CategoryRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(Category entity)
        {
            try
            {
                _appDbContext.Categories.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][CATEGORY] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][CATEGORY][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<Category> entities)
        {
            try
            {
                _appDbContext.Categories.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][CATEGORY] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][CATEGORY][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var category = _appDbContext.Categories.Find(id);

                if (category != null)
                {
                    _appDbContext.Categories.Remove(category);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][CATEGORY] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][CATEGORY] Couldn't Find Category of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][CATEGORY][FAILURE] " + ex.Message);
            }
        }

        public Category? Get(int id)
        {
            try
            {
                // get the account with the id from the database
                var category = _appDbContext.Categories.Where(a => a.CategoryId == id)
                                .FirstOrDefault();

                // log for null
                if (category == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CATEGORY] Couldn't Find Category of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][CATEGORY] Found Category in DB");
                }

                return category;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CATEGORY][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(Category entity)
        {
            try
            {
                _appDbContext.Categories.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][CATEGORY] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][CATEGORY][FAILURE] " + ex.Message);
            }
        }

        public Category? Get(Expression<Func<Category, bool>> predicate)
        {
            try
            {
                var category = _appDbContext.Categories
                                .Where(predicate)
                                .FirstOrDefault();

                if (category == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][CATEGORY] Couldn't Find Category matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][CATEGORY] Found Category in DB");
                }

                return category;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][CATEGORY][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<Category> GetAll()
        {
            try
            {
                var categories = _appDbContext.Categories.ToList();
                _logger?.LogInformation("[REPOSITORY][GETALL][CATEGORY] Fetched all categories from DB");
                return categories;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GETALL][CATEGORY][FAILURE] " + ex.Message);
                return new List<Category>();
            }
        }
    }
}
