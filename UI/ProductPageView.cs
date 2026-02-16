using Business.Services;
using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class ProductPageView : UserControl, INavigatable
    {
        private readonly AppDbContext _context;
        private Product? _product;
        private readonly UserControl _viewToReturn;
        private readonly Panel _homeViewPanel;
        private readonly ProductRepository _productRepository;
        private readonly ProductReviewRepository _productReviewRepository;
        private readonly OrderRepository _orderRepository;
        private readonly CartService _cartService;

        private readonly Dictionary<int, ProgressBar> bars = new Dictionary<int, ProgressBar>();
        private readonly Dictionary<int, Label> CountLabels = new Dictionary<int, Label>();
        private readonly Dictionary<int, Label> AverageReviewLabels = new Dictionary<int, Label>();


        public ProductPageView(AppDbContext context, Product product, UserControl viewToReturnTo, Panel homeViewPanel)
        {
            _context = context;
            _product = product;
            _viewToReturn = viewToReturnTo;
            _homeViewPanel = homeViewPanel;

            _productRepository = new ProductRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<ProductRepository>()
            );

            _productReviewRepository = new ProductReviewRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<ProductReviewRepository>()
            );

            _orderRepository = new OrderRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<OrderRepository>()
            );

            _cartService = new CartService(context, true);

            InitializeComponent();
        }

        public ProductPageView(AppDbContext context, int product_id, UserControl viewToReturnTo, Panel homeViewPanel)
        {
            _context = context;
            _viewToReturn = viewToReturnTo;
            _homeViewPanel = homeViewPanel;

            _productRepository = new ProductRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<ProductRepository>()
            );

            _productReviewRepository = new ProductReviewRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<ProductReviewRepository>()
            );

            _orderRepository = new OrderRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<OrderRepository>()
            );

            _cartService = new CartService(_context, true);

            _product = _productRepository.Get(product_id) ?? new Product();

            InitializeComponent();
        }

        public event Action<UserControl>? NavigationRequested;

        private void backBtn_Click(object? sender, EventArgs e)
        {
            NavigationRequested?.Invoke(_viewToReturn);
        }

        private bool CheckIfCustomerPurchasedProduct()
        {
            var customerOrders = _orderRepository.GetAll(o => o.CustomerId == LoginClientDetails.LoginCustomerId);

            if (customerOrders == null || customerOrders.Count == 0)
                return false;

            foreach (var order in customerOrders)
            {
                if (order.OrderItems != null && order.OrderItems.Any(oi => oi.ProductId == _product.ProductId))
                {
                    return true;
                }
            }

            return false;
        }

        private void ProductPageView_Load(object sender, EventArgs e)
        {
            // initialize bars
            bars[0] = oneStarCountBar;
            bars[1] = twoStarsCountBar;
            bars[2] = threeStarsCountBar;
            bars[3] = fourStarsCountBar;
            bars[4] = fiveStarsCountBar;

            // initialize count labels dictionary
            CountLabels[0] = firstStarReviewsCountLbl;
            CountLabels[1] = secondStarReviewsCountLbl;
            CountLabels[2] = thirdStarReviewsCountLbl;
            CountLabels[3] = forthStarReviewsCountLbl;
            CountLabels[4] = fiveStarReviewsCountLbl;

            // initialize averageReview Labels
            AverageReviewLabels[0] = firstStartLbl;
            AverageReviewLabels[1] = secondStartLbl;
            AverageReviewLabels[2] = thirdStarLbl;
            AverageReviewLabels[3] = forthStarLbl;
            AverageReviewLabels[4] = fifthStarLbl;

            // auto size rows for table layout
            tableLayoutPanel1.RowStyles[0] = new RowStyle(SizeType.AutoSize);
            tableLayoutPanel1.RowStyles[1] = new RowStyle(SizeType.Absolute, 362);
            tableLayoutPanel1.RowStyles[2] = new RowStyle(SizeType.AutoSize);
            tableLayoutPanel1.RowStyles[3] = new RowStyle(SizeType.Absolute, 34);



            // Set up the back button click event
            backBtn.Click += backBtn_Click;

            // Reload product with navigation properties
            var product = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductReviews)
                .ThenInclude(pr => pr.Customer)
                .FirstOrDefault(p => p.ProductId == _product.ProductId);

            if (product != null)
            {
                // Update the local product reference with loaded navigation properties
                _product.Category = product.Category;
                _product.ProductReviews = product.ProductReviews;
            }

            // Load product details
            LoadProductDetails();

            // Load reviews
            LoadReviews();
        }

        private void LoadProductDetails()
        {
            productNameLbl.Text = _product.Name;
            categoryLbl.Text = $"Category: {_product.Category?.Name ?? "N/A"}";
            priceLbl.Text = $"${_product.Price:F2}";
            descriptionLbl.Text = _product.Description;
            if (_product.StockQuantity > 0)
            {
                NumStockLbl.Text = $"In Stock: {_product.StockQuantity}";
                NumStockLbl.ForeColor = Color.YellowGreen;
                NumStockLbl.Font = new Font(NumStockLbl.Font, FontStyle.Bold);
            }
            else
            {
                NumStockLbl.Text = $"Out Of Stock";
                NumStockLbl.ForeColor = Color.Red;
                NumStockLbl.Font = new Font(NumStockLbl.Font, FontStyle.Bold);
            }

            if (_product.ProductImage != null && _product.ProductImage.Length > 0)
            {
                try
                {
                    using (var ms = new System.IO.MemoryStream(_product.ProductImage))
                    {
                        productPictureBox.Image = Image.FromStream(ms);
                    }
                }
                catch
                {
                    productPictureBox.Image = null;
                }
            }
        }

        public void RefreshReviews()
        {
            LoadReviews();
        }

        private void LoadReviews()
        {
            reviewsPanel.Controls.Clear();
            if (_product == null)
                return;

            var reviews = _context.ProductReviews
                .Where(r => r.ProductId == _product.ProductId)
                .Include(r => r.Customer)
                .ToList();

            var existingReview = _productReviewRepository.Get(r => r.ProductId == _product.ProductId
                                    && r.CustomerId == LoginClientDetails.LoginCustomerId);
            if (CheckIfCustomerPurchasedProduct() && existingReview == null)
            {
                reviewsPanel.Controls.Add(new InPageReviewCard(_context, _product, this));
            }

            if (reviews == null || reviews.Count == 0)
            {
                var noReviewsLbl = new Label
                {
                    Text = "No reviews yet. Be the first to review this product!",
                    Location = new Point(10, 10),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 11, FontStyle.Italic),
                    ForeColor = Color.Gray
                };
                reviewsPanel.Controls.Add(noReviewsLbl);
                return;
            }

            foreach (var review in reviews.OrderByDescending(r => r.CreatedAt))
            {
                var reviewCard = new InPageReviewCard(_context, review);
                reviewsPanel.Controls.Add(reviewCard);
            }

            var reviewsGrouped = _context.ProductReviews.Where(r => r.ProductId == _product.ProductId)
                                    .GroupBy(r => r.Rating)
                                    .OrderBy(r => r.Key)
                                    .Select((g) => new { Rating = g.Key, Count = g.Count() })
                                    .AsEnumerable()
                                    .Select((r, i) => new { Index = i, r.Rating, r.Count })
                                    .ToArray();

            int countGroups = reviewsGrouped.Count();
            int sumOfReviews = reviewsGrouped.Sum(rg => rg.Count);
            int avgOfReviews = (int)Math.Round(reviewsGrouped.Average(rg => rg.Rating));

            reviewsCountLbl.Text = $"{sumOfReviews} (reviews)";

            foreach (var review in reviewsGrouped)
            {
                InitializeProgressBarsForReviewCounts(review.Count, sumOfReviews, bars[review.Rating - 1], CountLabels[review.Rating - 1]);
            }

            foreach (var avgStar in AverageReviewLabels)
            {
                if (avgStar.Key < avgOfReviews)
                {
                    avgStar.Value.ForeColor = Color.Gold;
                }
                else
                {
                    avgStar.Value.ForeColor = Color.Gray;
                }
            }
        }

        private void reviewsCountLbl_MouseEnter(object sender, EventArgs e)
        {
            // underline
            reviewsCountLbl.Font = new Font(reviewsCountLbl.Font, FontStyle.Underline);
        }

        private void reviewsCountLbl_MouseLeave(object sender, EventArgs e)
        {
            reviewsCountLbl.Font = new Font(reviewsCountLbl.Font, FontStyle.Regular);
        }

        private void InitializeProgressBarsForReviewCounts(int value, int total, ProgressBar bar, Label label)
        {
            if (total != 0)
            {
                bar.Minimum = 0;
                bar.Maximum = 100;
                bar.Value = (int)((value / (double)total) * 100);
                label.Text = $"({value.ToString()} reviews)";
            }
            else
            {
                bar.Value = 0;
                label.Text = "(0 reviews)";
            }
        }

        private void FilterReviewsByStar(int starCount)
        {
            reviewsPanel.Controls.Clear();
            if (_product == null)
                return;

            var reviews = _context.ProductReviews
                .Where(r => r.ProductId == _product.ProductId && r.Rating == starCount)
                .Include(r => r.Customer)
                .ToList();
            if (reviews == null || reviews.Count == 0)
            {
                var noReviewsLbl = new Label
                {
                    Text = $"No {starCount}-star reviews yet.",
                    Location = new Point(10, 10),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 11, FontStyle.Italic),
                    ForeColor = Color.Gray
                };
                reviewsPanel.Controls.Add(noReviewsLbl);
                return;
            }


            foreach (var review in reviews.OrderByDescending(r => r.CreatedAt))
            {
                var reviewCard = new InPageReviewCard(_context, review);
                reviewsPanel.Controls.Add(reviewCard);
            }

        }

        private void firstStarReviewsCountLbl_Click(object sender, EventArgs e)
        {
            FilterReviewsByStar(1);
        }

        private void secondStarReviewsCountLbl_Click(object sender, EventArgs e)
        {
            FilterReviewsByStar(2);
        }

        private void thirdStarReviewsCountLbl_Click(object sender, EventArgs e)
        {
            FilterReviewsByStar(3);
        }

        private void forthStarReviewsCountLbl_Click(object sender, EventArgs e)
        {
            FilterReviewsByStar(4);
        }

        private void fiveStarReviewsCountLbl_Click(object sender, EventArgs e)
        {
            FilterReviewsByStar(5);
        }

        private void fiveStarReviewsCountLbl_MouseEnter(object sender, EventArgs e)
        {
            // underline
            fiveStarReviewsCountLbl.Font = new Font(fiveStarReviewsCountLbl.Font, FontStyle.Underline);
        }

        private void fiveStarReviewsCountLbl_MouseLeave(object sender, EventArgs e)
        {
            // remove underline
            fiveStarReviewsCountLbl.Font = new Font(fiveStarReviewsCountLbl.Font, FontStyle.Regular);
        }

        private void forthStarReviewsCountLbl_MouseEnter(object sender, EventArgs e)
        {
            // underline
            forthStarReviewsCountLbl.Font = new Font(forthStarReviewsCountLbl.Font, FontStyle.Underline);
        }

        private void forthStarReviewsCountLbl_MouseLeave(object sender, EventArgs e)
        {
            // remove underline
            forthStarReviewsCountLbl.Font = new Font(forthStarReviewsCountLbl.Font, FontStyle.Regular);
        }

        private void thirdStarReviewsCountLbl_MouseEnter(object sender, EventArgs e)
        {
            // underline
            thirdStarReviewsCountLbl.Font = new Font(thirdStarReviewsCountLbl.Font, FontStyle.Underline);
        }

        private void thirdStarReviewsCountLbl_MouseLeave(object sender, EventArgs e)
        {
            // remove underline
            thirdStarReviewsCountLbl.Font = new Font(thirdStarReviewsCountLbl.Font, FontStyle.Regular);
        }

        private void secondStarReviewsCountLbl_MouseEnter(object sender, EventArgs e)
        {
            // underline
            secondStarReviewsCountLbl.Font = new Font(secondStarReviewsCountLbl.Font, FontStyle.Underline);
        }

        private void secondStarReviewsCountLbl_MouseLeave(object sender, EventArgs e)
        {
            // remove underline
            secondStarReviewsCountLbl.Font = new Font(secondStarReviewsCountLbl.Font, FontStyle.Regular);
        }

        private void firstStarReviewsCountLbl_MouseEnter(object sender, EventArgs e)
        {
            // underline
            firstStarReviewsCountLbl.Font = new Font(firstStarReviewsCountLbl.Font, FontStyle.Underline);
        }

        private void firstStarReviewsCountLbl_MouseLeave(object sender, EventArgs e)
        {
            // remove underline
            firstStarReviewsCountLbl.Font = new Font(firstStarReviewsCountLbl.Font, FontStyle.Regular);
        }

        private void reviewsCountLbl_Click(object sender, EventArgs e)
        {
            RefreshReviews();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void addToCartBtn_Click(object sender, EventArgs e)
        {
            if (LoginClientDetails.LoginCustomerId == 0)
            {
                MessageBox.Show("Please log in to add items to your cart.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }else if(_product == null)
            {
                MessageBox.Show("Product Error or Deleted");
                return;
            }

                // update product from db to check stock
                _product = _context.Products.Where(p => p.ProductId == _product.ProductId)
                                    .FirstOrDefault();

            if (_product == null)
            {
                // product error or deleted (back from the page)
                MessageBox.Show("Product Error or Deleted");
                NavigationRequested?.Invoke(_viewToReturn);
                return;
            }

            if ((uint)addToCartNum.Value > _product?.StockQuantity)
            {
                MessageBox.Show("Requested quantity exceeds available stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CartItemRequest cartItemReq = new CartItemRequest
            {
                CustomerId = LoginClientDetails.LoginCustomerId,
                ProductId = _product?.ProductId ?? -1,
                Quantity = (uint)addToCartNum.Value
            };

            // nothing for now
            _cartService.AddCartItem(cartItemReq);


            // update numeric updown
            addToCartNum.Value = 1;

            // show success label
            addedToCartSuccessLbl.Visible = true;
        }

        private void addToCartNum_ValueChanged(object sender, EventArgs e)
        {
            // hide success label
            addedToCartSuccessLbl.Visible = false;
        }
    }
}
