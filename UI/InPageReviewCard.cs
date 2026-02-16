using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class InPageReviewCard : UserControl
    {

        Dictionary<int, Label> starLabels = new Dictionary<int, Label>();
        Dictionary<int, bool> starSelected = new Dictionary<int, bool>()
        {
            {1, false },
            {2, false },
            {3, false },
            {4, false },
            {5, false }
        };

        private readonly AppDbContext _context;
        private readonly ProductReviewRepository _productReviewRepository;
        private readonly Product? _product;
        private readonly ProductReview? _productReview;
        private readonly UserControl? _callerControl;
        public InPageReviewCard(AppDbContext context, Product p, UserControl control)
        {
            _context = context;
            _product = p;
            _productReview = null;
            _callerControl = control;
            _productReviewRepository = new ProductReviewRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<ProductReviewRepository>()
            );

            InitializeComponent();
        }

        public InPageReviewCard(AppDbContext context, ProductReview pr)
        {
            _productReview = pr;
            _context = context;
            _product = null;
            _callerControl = null;
            _productReviewRepository = new ProductReviewRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<ProductReviewRepository>()
            );

            InitializeComponent();
        }

        private void starUntil(int starNumber)
        {
            // color all stars up to this one
            if (starUntil_Hovered(starNumber))
            {
                // remove the enter/leave events to prevent changing stars
                firstStartLbl.MouseEnter -= firstStartLbl_MouseEnter;
                firstStartLbl.MouseLeave -= firstStartLbl_MouseLeave;

                secondStartLbl.MouseEnter -= secondStartLbl_MouseEnter;
                secondStartLbl.MouseLeave -= secondStartLbl_MouseLeave;

                thirdStarLbl.MouseEnter -= thirdStarLbl_MouseEnter;
                thirdStarLbl.MouseLeave -= thirdStarLbl_MouseLeave;


                forthStarLbl.MouseEnter -= forthStarLbl_MouseEnter;
                forthStarLbl.MouseLeave -= forthStarLbl_MouseLeave;

                fifthStarLbl.MouseEnter -= fifthStarLbl_MouseEnter;
                fifthStarLbl.MouseLeave -= fifthStarLbl_MouseLeave;
            }
        }

        bool starUntil_Hovered(int starNumber)
        {
            if (starNumber == 1 && starSelected[starNumber] == true && starSelected.Values.Count(s => s == true) == 1)
            {
                starLabels[starNumber].ForeColor = Color.Gray;
                starSelected[starNumber] = false;

                firstStartLbl.MouseEnter += firstStartLbl_MouseEnter;
                firstStartLbl.MouseLeave += firstStartLbl_MouseLeave;

                secondStartLbl.MouseEnter += secondStartLbl_MouseEnter;
                secondStartLbl.MouseLeave += secondStartLbl_MouseLeave;

                thirdStarLbl.MouseEnter += thirdStarLbl_MouseEnter;
                thirdStarLbl.MouseLeave += thirdStarLbl_MouseLeave;


                forthStarLbl.MouseEnter += forthStarLbl_MouseEnter;
                forthStarLbl.MouseLeave += forthStarLbl_MouseLeave;

                fifthStarLbl.MouseEnter += fifthStarLbl_MouseEnter;
                fifthStarLbl.MouseLeave += fifthStarLbl_MouseLeave;
                return false; // no stars selected
            }

            // color all stars up to this one
            for (int i = 1; i <= 5; i++)
            {
                if (i <= starNumber)
                {
                    starLabels[i].ForeColor = Color.Gold;
                    starSelected[i] = true;
                }
                else
                {
                    starLabels[i].ForeColor = Color.Gray;
                    starSelected[i] = false;
                }
            }

            return true; // stars selected
        }

        void resetStars()
        {
            for (int i = 1; i <= 5; i++)
            {
                starLabels[i].ForeColor = Color.Gray;
                starSelected[i] = false;
            }
        }

        private void firstStartLbl_Click(object? sender, EventArgs e)
        {
            starUntil(1);
        }

        private void secondStartLbl_Click(object? sender, EventArgs e)
        {
            starUntil(2);
        }

        private void thirdStarLbl_Click(object? sender, EventArgs e)
        {
            starUntil(3);
        }

        private void forthStarLbl_Click(object? sender, EventArgs e)
        {
            starUntil(4);
        }

        private void fifthStarLbl_Click(object? sender, EventArgs e)
        {
            starUntil(5);
        }

        private void firstStartLbl_MouseEnter(object? sender, EventArgs e)
        {
            starUntil_Hovered(1);
        }

        private void secondStartLbl_MouseEnter(object? sender, EventArgs e)
        {
            starUntil_Hovered(2);
        }

        private void thirdStarLbl_MouseEnter(object? sender, EventArgs e)
        {
            starUntil_Hovered(3);
        }

        private void forthStarLbl_MouseEnter(object? sender, EventArgs e)
        {
            starUntil_Hovered(4);
        }

        private void fifthStarLbl_MouseEnter(object? sender, EventArgs e)
        {
            starUntil_Hovered(5);
        }

        private void firstStartLbl_MouseLeave(object? sender, EventArgs e)
        {
            resetStars();
        }

        private void secondStartLbl_MouseLeave(object? sender, EventArgs e)
        {
            resetStars();
        }

        private void thirdStarLbl_MouseLeave(object? sender, EventArgs e)
        {
            resetStars();
        }

        private void forthStarLbl_MouseLeave(object? sender, EventArgs e)
        {
            resetStars();
        }

        private void fifthStarLbl_MouseLeave(object? sender, EventArgs e)
        {
            resetStars();
        }

        private void submitBtn_Click(object? sender, EventArgs e)
        {            
            ProductReview review = new ProductReview()
            {
                ProductId = _product?.ProductId ?? -1,
                CustomerId = LoginClientDetails.LoginCustomerId,
                Rating = starSelected.Count(s => s.Value),
                Comment = textBox1.Text
            };

            _productReviewRepository.Add(review);

            // disable further editing
            textBox1.Enabled = false;
            submitBtn.Enabled = false;

            firstStartLbl.Click -= firstStartLbl_Click;
            secondStartLbl.Click -= secondStartLbl_Click;
            thirdStarLbl.Click -= thirdStarLbl_Click;
            forthStarLbl.Click -= forthStarLbl_Click;
            fifthStarLbl.Click -= fifthStarLbl_Click;

            if (_callerControl != null && _callerControl is ProductPageView productPage)
                productPage.RefreshReviews();
        }

        private void LoadEnterAReviewMode()
        {
            textBox1.Visible = true;
            submitBtn.Visible = true;
        }

        private void LoadViewExistingReviewMode()
        {
            textBox1.Visible = false;
            submitBtn.Visible = false;


            submitBtn.Click -= submitBtn_Click;
            // remove click events from stars
            firstStartLbl.Click -= firstStartLbl_Click;
            secondStartLbl.Click -= secondStartLbl_Click;
            thirdStarLbl.Click -= thirdStarLbl_Click;
            forthStarLbl.Click -= forthStarLbl_Click;
            fifthStarLbl.Click -= fifthStarLbl_Click;

            // remove hover events from stars
            firstStartLbl.MouseEnter -= firstStartLbl_MouseEnter;
            firstStartLbl.MouseLeave -= firstStartLbl_MouseLeave;
            secondStartLbl.MouseEnter -= secondStartLbl_MouseEnter;
            secondStartLbl.MouseLeave -= secondStartLbl_MouseLeave;
            thirdStarLbl.MouseEnter -= thirdStarLbl_MouseEnter;
            thirdStarLbl.MouseLeave -= thirdStarLbl_MouseLeave;
            forthStarLbl.MouseEnter -= forthStarLbl_MouseEnter;
            forthStarLbl.MouseLeave -= forthStarLbl_MouseLeave;
            fifthStarLbl.MouseEnter -= fifthStarLbl_MouseEnter;
            fifthStarLbl.MouseLeave -= fifthStarLbl_MouseLeave;

            dateLbl.Visible = true;
            userNameLbl.Visible = true;
            reviewCommentLbl.Visible = true;            
            
            reviewCommentLbl.Text = _productReview?.Comment;
            dateLbl.Text = _productReview?.CreatedAt.ToString("yyyy-MM-dd");
            userNameLbl.Text = $"{_productReview?.Customer?.FirstName} {_productReview?.Customer?.LastName}"?? "Anonymous";
            // set stars
            starUntil_Hovered(_productReview?.Rating ?? 0);
        }

        private void InPageReviewCard_Load(object sender, EventArgs e)
        {
            starLabels.Add(1, firstStartLbl);
            starLabels.Add(2, secondStartLbl);
            starLabels.Add(3, thirdStarLbl);
            starLabels.Add(4, forthStarLbl);
            starLabels.Add(5, fifthStarLbl);

            if (_product == null)
            {
                LoadViewExistingReviewMode();
            }
            else
            {
                LoadEnterAReviewMode();
            }
        }
    }
}
