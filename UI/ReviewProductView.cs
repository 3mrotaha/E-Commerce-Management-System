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
    public partial class ReviewProductView : UserControl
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
        private readonly Product _product;
        private UserControl _viewToReturnTo;

        public ReviewProductView(AppDbContext context, Product p, UserControl viewToReturnTo)
        {
            _context = context;
            _product = p;
            _viewToReturnTo = viewToReturnTo;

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

        private void submitReviewBtn_Click(object? sender, EventArgs e)
        {
            ProductReview review = new ProductReview()
            {
                ProductId = _product.ProductId,
                CustomerId = LoginClientDetails.LoginCustomerId,
                Rating = starSelected.Count(s => s.Value),
                Comment = reviewCommentTxtBox.Text                
            };

            _productReviewRepository.Add(review);

            // disable further editing
            reviewCommentTxtBox.Enabled = false;
            submitReviewBtn.Enabled = false;

            firstStartLbl.Click -= firstStartLbl_Click;
            secondStartLbl.Click -= secondStartLbl_Click;
            thirdStarLbl.Click -= thirdStarLbl_Click;
            forthStarLbl.Click -= forthStarLbl_Click;
            fifthStarLbl.Click -= fifthStarLbl_Click;
        }

        private void prdNameLbl_MouseEnter(object? sender, EventArgs e)
        {
            // underline
            prdNameLbl.Font = new Font(prdNameLbl.Font, FontStyle.Underline);
        }

        private void prdNameLbl_MouseLeave(object? sender, EventArgs e)
        {
            // remove underline
            prdNameLbl.Font = new Font(prdNameLbl.Font, FontStyle.Regular | FontStyle.Bold);
        }

        private void prdNameLbl_Click(object? sender, EventArgs e)
        {
            // go to product page view
            //throw new NotImplementedException();

        }

        private void ReviewProductView_Load(object sender, EventArgs e)
        {
            starLabels.Add(1, firstStartLbl);
            starLabels.Add(2, secondStartLbl);
            starLabels.Add(3, thirdStarLbl);
            starLabels.Add(4, forthStarLbl);
            starLabels.Add(5, fifthStarLbl);

            // set product name and picture box
            prdNameLbl.Text = _product.Name;
            if (_product.ProductImage != null)
            {
                using (var ms = new System.IO.MemoryStream(_product.ProductImage))
                {
                    prdPictureBox.Image = Image.FromStream(ms);
                }
            }

            // load client review for this product if exists
            var existingReview = _productReviewRepository.Get(r => r.ProductId == _product.ProductId 
                                                && r.CustomerId == LoginClientDetails.LoginCustomerId);

            if (existingReview != null)
            {
                reviewCommentTxtBox.Text = existingReview.Comment;
                // set stars
                starUntil(existingReview.Rating);
                // disable further editing
                reviewCommentTxtBox.Enabled = false;
                submitReviewBtn.Enabled = false;

                firstStartLbl.Click -= firstStartLbl_Click;
                secondStartLbl.Click -= secondStartLbl_Click;
                thirdStarLbl.Click -= thirdStarLbl_Click;
                forthStarLbl.Click -= forthStarLbl_Click;
                fifthStarLbl.Click -= fifthStarLbl_Click;
            }
        }


    }
}
