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
    public class ProductReviewRepository : IRepository<ProductReview>, IByCustomerRepository<ProductReview>
    {
        private AppDbContext _appDbContext;
        private ILogger<ProductReviewRepository>? _logger;
        public ProductReviewRepository(AppDbContext context, ILogger<ProductReviewRepository>? logger = null)
        {
            _appDbContext = context;
            _logger = logger;
        }

        public void Add(ProductReview entity)
        {
            try
            {
                _appDbContext.ProductReviews.Add(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][ADD][PRODUCT REVIEW] Added Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADD][PRODUCT REVIEW][FAILURE] " + ex.Message);
            }
        }

        public void AddRange(IEnumerable<ProductReview> entities)
        {
            try
            {
                _appDbContext.ProductReviews.AddRange(entities);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation($"[REPOSITORY][ADDRANGE][PRODUCT REVIEW] Added {entities.Count()} entities successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][ADDRANGE][PRODUCT REVIEW][FAILURE] " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var productReview = _appDbContext.ProductReviews.Find(id);

                if (productReview != null)
                {
                    _appDbContext.ProductReviews.Remove(productReview);
                    // save the changes
                    _appDbContext.SaveChanges();
                    // log progress
                    _logger?.LogInformation("[REPOSITORY][DELETE][PRODUCT REVIEW] Deleted Successfully");
                }
                else
                {
                    _logger?.LogWarning("[REPOSITORY][DELETE][PRODUCT REVIEW] Couldn't Find ProductReview of ID = " + id);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][DELETE][PRODUCT REVIEW][FAILURE] " + ex.Message);
            }
        }

        public ProductReview? Get(int id)
        {
            try
            {
                // get the productReviews with the id from the database
                var productReview = _appDbContext.ProductReviews.Where(a => a.Id == id)
                                .FirstOrDefault();

                // log for null
                if (productReview == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PRODUCT REVIEW] Couldn't Find ProductReview of ID = " + id);
                }
                else
                {
                    _logger?.LogInformation($"[REPOSITORY][GET][PRODUCT REVIEW] Found ProductReview in DB");
                }

                return productReview;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PRODUCT REVIEW][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<ProductReview>? GetByCustomerId(int id)
        {
            try
            {
                // get the productReviews with the id from the database
                var productReviews = _appDbContext.ProductReviews.Where(a => a.CustomerId == id)
                                .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][PRODUCT REVIEW] Found " + productReviews.Count + " product reviews for customer id = " + id);

                return productReviews;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PRODUCT REVIEW][FAILURE] " + ex.Message);
                return null;
            }
        }

        public List<ProductReview>? GetByCustomerIdFiltered(int id, Expression<Func<ProductReview, bool>> predicate)
        {
            try
            {
                // get the productReviews with the id from the database
                var productReviews = _appDbContext.ProductReviews.Where(a => a.CustomerId == id)
                                .Where(predicate)
                                .ToList();

                _logger?.LogInformation("[REPOSITORY][GET][PRODUCT REVIEW] Found " + productReviews.Count + " product reviews for customer id = " + id);

                return productReviews;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PRODUCT REVIEW][FAILURE] " + ex.Message);
                return null;
            }
        }

        public void Update(ProductReview entity)
        {
            try
            {
                _appDbContext.ProductReviews.Update(entity);
                // save the changes
                _appDbContext.SaveChanges();
                // log progress
                _logger?.LogInformation("[REPOSITORY][UPDATE][PRODUCT REVIEW] Updated Successfully");
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][UPDATE][PRODUCT REVIEW][FAILURE] " + ex.Message);
            }
        }

        public ProductReview? Get(Expression<Func<ProductReview, bool>> predicate)
        {
            try
            {
                var productReview = _appDbContext.ProductReviews.Where(predicate)
                                .FirstOrDefault();

                if (productReview == null)
                {
                    _logger?.LogWarning("[REPOSITORY][GET][PRODUCT REVIEW] Couldn't Find ProductReview matching the criteria");
                }
                else
                {
                    _logger?.LogInformation("[REPOSITORY][GET][PRODUCT REVIEW] Found ProductReview in DB");
                }

                return productReview;
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET][PRODUCT REVIEW][FAILURE] " + ex.Message);
                return null;
            }
        }

        public int GetAverageProductReviews(int productId)
        {
            try
            {
                float avgRate = _appDbContext.GetProductAverageRating(productId);

                _logger?.LogInformation("[REPOSITORY][GET AVERAGE][PRODUCT REVIEW] Average rating for product id " + productId + " is " + avgRate);
                return (int)Math.Round(avgRate);
            }
            catch (Exception ex)
            {
                _logger?.LogError("[REPOSITORY][GET AVERAGE][PRODUCT REVIEW][FAILURE] " + ex.Message);
                return 0;
            }
        }
    }
}
