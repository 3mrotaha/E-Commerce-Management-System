namespace UI
{
    partial class ProductPageView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            backBtn = new Button();
            productNameLbl = new Label();
            categoryLbl = new Label();
            priceLbl = new Label();
            productPictureBox = new PictureBox();
            reviewsHeaderLbl = new Label();
            reviewsPanel = new FlowLayoutPanel();
            addToCartNum = new NumericUpDown();
            addToCartBtn = new Button();
            NumStockLbl = new Label();
            starsPanel = new Panel();
            fifthStarLbl = new Label();
            thirdStarLbl = new Label();
            secondStartLbl = new Label();
            forthStarLbl = new Label();
            firstStartLbl = new Label();
            reviewsCountLbl = new Label();
            descriptionLbl = new Label();
            prdHeaderPanel = new Panel();
            addedToCartSuccessLbl = new Label();
            prdDescriptionPanel = new Panel();
            firstStarReviewsCountLbl = new Label();
            secondStarReviewsCountLbl = new Label();
            thirdStarReviewsCountLbl = new Label();
            forthStarReviewsCountLbl = new Label();
            fiveStarReviewsCountLbl = new Label();
            oneStarCountBar = new ProgressBar();
            twoStarsCountBar = new ProgressBar();
            threeStarsCountBar = new ProgressBar();
            fourStarsCountBar = new ProgressBar();
            fiveStarsCountBar = new ProgressBar();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)productPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)addToCartNum).BeginInit();
            starsPanel.SuspendLayout();
            prdHeaderPanel.SuspendLayout();
            prdDescriptionPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // backBtn
            // 
            backBtn.Dock = DockStyle.Bottom;
            backBtn.Location = new Point(3, 595);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(1218, 34);
            backBtn.TabIndex = 0;
            backBtn.Text = "Back";
            backBtn.UseVisualStyleBackColor = true;
            // 
            // productNameLbl
            // 
            productNameLbl.AutoSize = true;
            productNameLbl.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            productNameLbl.Location = new Point(342, 18);
            productNameLbl.Name = "productNameLbl";
            productNameLbl.Size = new Size(262, 48);
            productNameLbl.TabIndex = 1;
            productNameLbl.Text = "Product Name";
            // 
            // categoryLbl
            // 
            categoryLbl.AutoSize = true;
            categoryLbl.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            categoryLbl.Location = new Point(342, 66);
            categoryLbl.Name = "categoryLbl";
            categoryLbl.Size = new Size(93, 25);
            categoryLbl.TabIndex = 2;
            categoryLbl.Text = "Category: ";
            // 
            // priceLbl
            // 
            priceLbl.AutoSize = true;
            priceLbl.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            priceLbl.ForeColor = Color.Green;
            priceLbl.Location = new Point(342, 131);
            priceLbl.Name = "priceLbl";
            priceLbl.Size = new Size(89, 38);
            priceLbl.TabIndex = 3;
            priceLbl.Text = "$0.00";
            // 
            // productPictureBox
            // 
            productPictureBox.BorderStyle = BorderStyle.FixedSingle;
            productPictureBox.Image = Properties.Resources.no_image;
            productPictureBox.Location = new Point(12, 18);
            productPictureBox.Name = "productPictureBox";
            productPictureBox.Size = new Size(300, 300);
            productPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            productPictureBox.TabIndex = 4;
            productPictureBox.TabStop = false;
            // 
            // reviewsHeaderLbl
            // 
            reviewsHeaderLbl.AutoSize = true;
            reviewsHeaderLbl.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            reviewsHeaderLbl.Location = new Point(19, 15);
            reviewsHeaderLbl.Name = "reviewsHeaderLbl";
            reviewsHeaderLbl.Size = new Size(255, 38);
            reviewsHeaderLbl.TabIndex = 6;
            reviewsHeaderLbl.Text = "Customer Reviews";
            // 
            // reviewsPanel
            // 
            reviewsPanel.AutoSize = true;
            reviewsPanel.Dock = DockStyle.Fill;
            reviewsPanel.FlowDirection = FlowDirection.TopDown;
            reviewsPanel.Location = new Point(3, 487);
            reviewsPanel.Name = "reviewsPanel";
            reviewsPanel.Size = new Size(1218, 86);
            reviewsPanel.TabIndex = 0;
            reviewsPanel.WrapContents = false;
            // 
            // addToCartNum
            // 
            addToCartNum.Location = new Point(342, 287);
            addToCartNum.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            addToCartNum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            addToCartNum.Name = "addToCartNum";
            addToCartNum.Size = new Size(180, 31);
            addToCartNum.TabIndex = 7;
            addToCartNum.Value = new decimal(new int[] { 1, 0, 0, 0 });
            addToCartNum.ValueChanged += addToCartNum_ValueChanged;
            // 
            // addToCartBtn
            // 
            addToCartBtn.BackColor = Color.DodgerBlue;
            addToCartBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addToCartBtn.ForeColor = Color.Transparent;
            addToCartBtn.Location = new Point(541, 284);
            addToCartBtn.Name = "addToCartBtn";
            addToCartBtn.Size = new Size(121, 34);
            addToCartBtn.TabIndex = 8;
            addToCartBtn.Text = "Add to cart";
            addToCartBtn.UseVisualStyleBackColor = false;
            addToCartBtn.Click += addToCartBtn_Click;
            // 
            // NumStockLbl
            // 
            NumStockLbl.AutoSize = true;
            NumStockLbl.Location = new Point(342, 240);
            NumStockLbl.Name = "NumStockLbl";
            NumStockLbl.Size = new Size(59, 25);
            NumStockLbl.TabIndex = 9;
            NumStockLbl.Text = "label1";
            // 
            // starsPanel
            // 
            starsPanel.Controls.Add(fifthStarLbl);
            starsPanel.Controls.Add(thirdStarLbl);
            starsPanel.Controls.Add(secondStartLbl);
            starsPanel.Controls.Add(forthStarLbl);
            starsPanel.Controls.Add(firstStartLbl);
            starsPanel.Location = new Point(610, 15);
            starsPanel.Name = "starsPanel";
            starsPanel.Size = new Size(382, 61);
            starsPanel.TabIndex = 12;
            // 
            // fifthStarLbl
            // 
            fifthStarLbl.AutoSize = true;
            fifthStarLbl.BackColor = SystemColors.ButtonFace;
            fifthStarLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fifthStarLbl.ForeColor = Color.Gray;
            fifthStarLbl.Location = new Point(296, 9);
            fifthStarLbl.Name = "fifthStarLbl";
            fifthStarLbl.Size = new Size(63, 43);
            fifthStarLbl.TabIndex = 5;
            fifthStarLbl.Text = "⭐";
            // 
            // thirdStarLbl
            // 
            thirdStarLbl.AutoSize = true;
            thirdStarLbl.BackColor = SystemColors.ButtonFace;
            thirdStarLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            thirdStarLbl.ForeColor = Color.Gray;
            thirdStarLbl.Location = new Point(158, 9);
            thirdStarLbl.Name = "thirdStarLbl";
            thirdStarLbl.Size = new Size(63, 43);
            thirdStarLbl.TabIndex = 4;
            thirdStarLbl.Text = "⭐";
            // 
            // secondStartLbl
            // 
            secondStartLbl.AutoSize = true;
            secondStartLbl.BackColor = SystemColors.ButtonFace;
            secondStartLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            secondStartLbl.ForeColor = Color.Gray;
            secondStartLbl.Location = new Point(89, 9);
            secondStartLbl.Name = "secondStartLbl";
            secondStartLbl.Size = new Size(63, 43);
            secondStartLbl.TabIndex = 3;
            secondStartLbl.Text = "⭐";
            // 
            // forthStarLbl
            // 
            forthStarLbl.AutoSize = true;
            forthStarLbl.BackColor = SystemColors.ButtonFace;
            forthStarLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            forthStarLbl.ForeColor = Color.Gray;
            forthStarLbl.Location = new Point(227, 9);
            forthStarLbl.Name = "forthStarLbl";
            forthStarLbl.Size = new Size(63, 43);
            forthStarLbl.TabIndex = 6;
            forthStarLbl.Text = "⭐";
            // 
            // firstStartLbl
            // 
            firstStartLbl.AutoSize = true;
            firstStartLbl.BackColor = SystemColors.ButtonFace;
            firstStartLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            firstStartLbl.ForeColor = Color.Gray;
            firstStartLbl.Location = new Point(20, 9);
            firstStartLbl.Name = "firstStartLbl";
            firstStartLbl.Size = new Size(63, 43);
            firstStartLbl.TabIndex = 2;
            firstStartLbl.Text = "⭐";
            // 
            // reviewsCountLbl
            // 
            reviewsCountLbl.Location = new Point(998, 15);
            reviewsCountLbl.Name = "reviewsCountLbl";
            reviewsCountLbl.Size = new Size(173, 57);
            reviewsCountLbl.TabIndex = 13;
            reviewsCountLbl.Text = "(0 Reviews)";
            reviewsCountLbl.TextAlign = ContentAlignment.MiddleCenter;
            reviewsCountLbl.Click += reviewsCountLbl_Click;
            reviewsCountLbl.MouseEnter += reviewsCountLbl_MouseEnter;
            reviewsCountLbl.MouseLeave += reviewsCountLbl_MouseLeave;
            // 
            // descriptionLbl
            // 
            descriptionLbl.AutoSize = true;
            descriptionLbl.Location = new Point(12, 10);
            descriptionLbl.MaximumSize = new Size(1200, 0);
            descriptionLbl.Name = "descriptionLbl";
            descriptionLbl.Size = new Size(59, 25);
            descriptionLbl.TabIndex = 14;
            descriptionLbl.Text = "label1";
            // 
            // prdHeaderPanel
            // 
            prdHeaderPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            prdHeaderPanel.Controls.Add(addedToCartSuccessLbl);
            prdHeaderPanel.Controls.Add(productPictureBox);
            prdHeaderPanel.Controls.Add(productNameLbl);
            prdHeaderPanel.Controls.Add(categoryLbl);
            prdHeaderPanel.Controls.Add(priceLbl);
            prdHeaderPanel.Controls.Add(NumStockLbl);
            prdHeaderPanel.Controls.Add(addToCartNum);
            prdHeaderPanel.Controls.Add(addToCartBtn);
            prdHeaderPanel.Location = new Point(20, 12);
            prdHeaderPanel.Name = "prdHeaderPanel";
            prdHeaderPanel.Size = new Size(1224, 411);
            prdHeaderPanel.TabIndex = 15;
            // 
            // addedToCartSuccessLbl
            // 
            addedToCartSuccessLbl.AutoSize = true;
            addedToCartSuccessLbl.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addedToCartSuccessLbl.ForeColor = Color.Green;
            addedToCartSuccessLbl.Location = new Point(668, 289);
            addedToCartSuccessLbl.Name = "addedToCartSuccessLbl";
            addedToCartSuccessLbl.Size = new Size(35, 24);
            addedToCartSuccessLbl.TabIndex = 10;
            addedToCartSuccessLbl.Text = "✅";
            addedToCartSuccessLbl.Visible = false;
            // 
            // prdDescriptionPanel
            // 
            prdDescriptionPanel.AutoSize = true;
            prdDescriptionPanel.Controls.Add(descriptionLbl);
            prdDescriptionPanel.Dock = DockStyle.Fill;
            prdDescriptionPanel.Location = new Point(3, 3);
            prdDescriptionPanel.Name = "prdDescriptionPanel";
            prdDescriptionPanel.Size = new Size(1218, 107);
            prdDescriptionPanel.TabIndex = 16;
            // 
            // firstStarReviewsCountLbl
            // 
            firstStarReviewsCountLbl.AutoSize = true;
            firstStarReviewsCountLbl.Location = new Point(445, 100);
            firstStarReviewsCountLbl.Name = "firstStarReviewsCountLbl";
            firstStarReviewsCountLbl.Size = new Size(99, 25);
            firstStarReviewsCountLbl.TabIndex = 22;
            firstStarReviewsCountLbl.Text = "(0 Reviews)";
            firstStarReviewsCountLbl.TextAlign = ContentAlignment.MiddleCenter;
            firstStarReviewsCountLbl.Click += firstStarReviewsCountLbl_Click;
            firstStarReviewsCountLbl.MouseEnter += firstStarReviewsCountLbl_MouseEnter;
            firstStarReviewsCountLbl.MouseLeave += firstStarReviewsCountLbl_MouseLeave;
            // 
            // secondStarReviewsCountLbl
            // 
            secondStarReviewsCountLbl.AutoSize = true;
            secondStarReviewsCountLbl.Location = new Point(445, 151);
            secondStarReviewsCountLbl.Name = "secondStarReviewsCountLbl";
            secondStarReviewsCountLbl.Size = new Size(99, 25);
            secondStarReviewsCountLbl.TabIndex = 23;
            secondStarReviewsCountLbl.Text = "(0 Reviews)";
            secondStarReviewsCountLbl.TextAlign = ContentAlignment.MiddleCenter;
            secondStarReviewsCountLbl.Click += secondStarReviewsCountLbl_Click;
            secondStarReviewsCountLbl.MouseEnter += secondStarReviewsCountLbl_MouseEnter;
            secondStarReviewsCountLbl.MouseLeave += secondStarReviewsCountLbl_MouseLeave;
            // 
            // thirdStarReviewsCountLbl
            // 
            thirdStarReviewsCountLbl.AutoSize = true;
            thirdStarReviewsCountLbl.Location = new Point(445, 202);
            thirdStarReviewsCountLbl.Name = "thirdStarReviewsCountLbl";
            thirdStarReviewsCountLbl.Size = new Size(99, 25);
            thirdStarReviewsCountLbl.TabIndex = 24;
            thirdStarReviewsCountLbl.Text = "(0 Reviews)";
            thirdStarReviewsCountLbl.TextAlign = ContentAlignment.MiddleCenter;
            thirdStarReviewsCountLbl.Click += thirdStarReviewsCountLbl_Click;
            thirdStarReviewsCountLbl.MouseEnter += thirdStarReviewsCountLbl_MouseEnter;
            thirdStarReviewsCountLbl.MouseLeave += thirdStarReviewsCountLbl_MouseLeave;
            // 
            // forthStarReviewsCountLbl
            // 
            forthStarReviewsCountLbl.AutoSize = true;
            forthStarReviewsCountLbl.Location = new Point(445, 253);
            forthStarReviewsCountLbl.Name = "forthStarReviewsCountLbl";
            forthStarReviewsCountLbl.Size = new Size(99, 25);
            forthStarReviewsCountLbl.TabIndex = 25;
            forthStarReviewsCountLbl.Text = "(0 Reviews)";
            forthStarReviewsCountLbl.TextAlign = ContentAlignment.MiddleCenter;
            forthStarReviewsCountLbl.Click += forthStarReviewsCountLbl_Click;
            forthStarReviewsCountLbl.MouseEnter += forthStarReviewsCountLbl_MouseEnter;
            forthStarReviewsCountLbl.MouseLeave += forthStarReviewsCountLbl_MouseLeave;
            // 
            // fiveStarReviewsCountLbl
            // 
            fiveStarReviewsCountLbl.AutoSize = true;
            fiveStarReviewsCountLbl.Location = new Point(445, 304);
            fiveStarReviewsCountLbl.Name = "fiveStarReviewsCountLbl";
            fiveStarReviewsCountLbl.Size = new Size(99, 25);
            fiveStarReviewsCountLbl.TabIndex = 26;
            fiveStarReviewsCountLbl.Text = "(0 Reviews)";
            fiveStarReviewsCountLbl.TextAlign = ContentAlignment.MiddleCenter;
            fiveStarReviewsCountLbl.Click += fiveStarReviewsCountLbl_Click;
            fiveStarReviewsCountLbl.MouseEnter += fiveStarReviewsCountLbl_MouseEnter;
            fiveStarReviewsCountLbl.MouseLeave += fiveStarReviewsCountLbl_MouseLeave;
            // 
            // oneStarCountBar
            // 
            oneStarCountBar.Location = new Point(148, 96);
            oneStarCountBar.Name = "oneStarCountBar";
            oneStarCountBar.Size = new Size(280, 34);
            oneStarCountBar.Step = 1;
            oneStarCountBar.Style = ProgressBarStyle.Continuous;
            oneStarCountBar.TabIndex = 7;
            // 
            // twoStarsCountBar
            // 
            twoStarsCountBar.Location = new Point(148, 147);
            twoStarsCountBar.Name = "twoStarsCountBar";
            twoStarsCountBar.Size = new Size(280, 34);
            twoStarsCountBar.Step = 1;
            twoStarsCountBar.Style = ProgressBarStyle.Continuous;
            twoStarsCountBar.TabIndex = 27;
            // 
            // threeStarsCountBar
            // 
            threeStarsCountBar.Location = new Point(148, 198);
            threeStarsCountBar.Name = "threeStarsCountBar";
            threeStarsCountBar.Size = new Size(280, 34);
            threeStarsCountBar.Step = 1;
            threeStarsCountBar.Style = ProgressBarStyle.Continuous;
            threeStarsCountBar.TabIndex = 28;
            // 
            // fourStarsCountBar
            // 
            fourStarsCountBar.Location = new Point(148, 249);
            fourStarsCountBar.Name = "fourStarsCountBar";
            fourStarsCountBar.Size = new Size(280, 34);
            fourStarsCountBar.Step = 1;
            fourStarsCountBar.Style = ProgressBarStyle.Continuous;
            fourStarsCountBar.TabIndex = 29;
            // 
            // fiveStarsCountBar
            // 
            fiveStarsCountBar.Location = new Point(148, 300);
            fiveStarsCountBar.Name = "fiveStarsCountBar";
            fiveStarsCountBar.Size = new Size(280, 34);
            fiveStarsCountBar.Step = 1;
            fiveStarsCountBar.Style = ProgressBarStyle.Continuous;
            fiveStarsCountBar.TabIndex = 30;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 1);
            tableLayoutPanel1.Controls.Add(prdDescriptionPanel, 0, 0);
            tableLayoutPanel1.Controls.Add(reviewsPanel, 0, 2);
            tableLayoutPanel1.Controls.Add(backBtn, 0, 3);
            tableLayoutPanel1.Location = new Point(20, 429);
            tableLayoutPanel1.MinimumSize = new Size(1200, 628);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 23.363287F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 76.63671F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1224, 632);
            tableLayoutPanel1.TabIndex = 31;
            // 
            // panel1
            // 
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(reviewsCountLbl);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(starsPanel);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(reviewsHeaderLbl);
            panel1.Controls.Add(fiveStarsCountBar);
            panel1.Controls.Add(firstStarReviewsCountLbl);
            panel1.Controls.Add(fourStarsCountBar);
            panel1.Controls.Add(secondStarReviewsCountLbl);
            panel1.Controls.Add(threeStarsCountBar);
            panel1.Controls.Add(thirdStarReviewsCountLbl);
            panel1.Controls.Add(twoStarsCountBar);
            panel1.Controls.Add(forthStarReviewsCountLbl);
            panel1.Controls.Add(oneStarCountBar);
            panel1.Controls.Add(fiveStarReviewsCountLbl);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 116);
            panel1.Name = "panel1";
            panel1.Size = new Size(1218, 365);
            panel1.TabIndex = 32;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(59, 304);
            label5.Name = "label5";
            label5.Size = new Size(64, 25);
            label5.TabIndex = 35;
            label5.Text = "5 stars";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(59, 253);
            label4.Name = "label4";
            label4.Size = new Size(64, 25);
            label4.TabIndex = 34;
            label4.Text = "4 stars";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(59, 198);
            label3.Name = "label3";
            label3.Size = new Size(64, 25);
            label3.TabIndex = 33;
            label3.Text = "3 stars";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 151);
            label2.Name = "label2";
            label2.Size = new Size(64, 25);
            label2.TabIndex = 32;
            label2.Text = "2 stars";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 100);
            label1.Name = "label1";
            label1.Size = new Size(56, 25);
            label1.TabIndex = 31;
            label1.Text = "1 star";
            // 
            // ProductPageView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            Controls.Add(tableLayoutPanel1);
            Controls.Add(prdHeaderPanel);
            Name = "ProductPageView";
            Size = new Size(1269, 1107);
            Load += ProductPageView_Load;
            ((System.ComponentModel.ISupportInitialize)productPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)addToCartNum).EndInit();
            starsPanel.ResumeLayout(false);
            starsPanel.PerformLayout();
            prdHeaderPanel.ResumeLayout(false);
            prdHeaderPanel.PerformLayout();
            prdDescriptionPanel.ResumeLayout(false);
            prdDescriptionPanel.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button backBtn;
        private Label productNameLbl;
        private Label categoryLbl;
        private Label priceLbl;
        private PictureBox productPictureBox;
        private Label reviewsHeaderLbl;
        private FlowLayoutPanel reviewsPanel;
        private NumericUpDown addToCartNum;
        private Button addToCartBtn;
        private Label NumStockLbl;
        private Panel starsPanel;
        private Label fifthStarLbl;
        private Label thirdStarLbl;
        private Label secondStartLbl;
        private Label forthStarLbl;
        private Label firstStartLbl;
        private Label reviewsCountLbl;
        private Label descriptionLbl;
        private Panel prdHeaderPanel;
        private Panel prdDescriptionPanel;
        private Label firstStarReviewsCountLbl;
        private Label secondStarReviewsCountLbl;
        private Label thirdStarReviewsCountLbl;
        private Label forthStarReviewsCountLbl;
        private Label fiveStarReviewsCountLbl;
        private ProgressBar oneStarCountBar;
        private ProgressBar twoStarsCountBar;
        private ProgressBar threeStarsCountBar;
        private ProgressBar fourStarsCountBar;
        private ProgressBar fiveStarsCountBar;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label addedToCartSuccessLbl;
    }
}
