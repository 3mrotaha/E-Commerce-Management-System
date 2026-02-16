namespace UI
{
    partial class ReviewProductView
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
            reviewCommentTxtBox = new TextBox();
            submitReviewBtn = new Button();
            firstStartLbl = new Label();
            secondStartLbl = new Label();
            thirdStarLbl = new Label();
            fifthStarLbl = new Label();
            forthStarLbl = new Label();
            prdNameLbl = new Label();
            prdPictureBox = new PictureBox();
            panel1 = new Panel();
            starsPanel = new Panel();
            prdInfoPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)prdPictureBox).BeginInit();
            panel1.SuspendLayout();
            starsPanel.SuspendLayout();
            prdInfoPanel.SuspendLayout();
            SuspendLayout();
            // 
            // reviewCommentTxtBox
            // 
            reviewCommentTxtBox.Location = new Point(0, 304);
            reviewCommentTxtBox.Multiline = true;
            reviewCommentTxtBox.Name = "reviewCommentTxtBox";
            reviewCommentTxtBox.PlaceholderText = "Write a comment";
            reviewCommentTxtBox.Size = new Size(382, 79);
            reviewCommentTxtBox.TabIndex = 0;
            // 
            // submitReviewBtn
            // 
            submitReviewBtn.Location = new Point(131, 389);
            submitReviewBtn.Name = "submitReviewBtn";
            submitReviewBtn.Size = new Size(129, 42);
            submitReviewBtn.TabIndex = 1;
            submitReviewBtn.Text = "Submit";
            submitReviewBtn.UseVisualStyleBackColor = true;
            submitReviewBtn.Click += submitReviewBtn_Click;
            // 
            // firstStartLbl
            // 
            firstStartLbl.AutoSize = true;
            firstStartLbl.BackColor = SystemColors.ActiveCaption;
            firstStartLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            firstStartLbl.ForeColor = Color.Gray;
            firstStartLbl.Location = new Point(20, 9);
            firstStartLbl.Name = "firstStartLbl";
            firstStartLbl.Size = new Size(63, 43);
            firstStartLbl.TabIndex = 2;
            firstStartLbl.Text = "⭐";
            firstStartLbl.Click += firstStartLbl_Click;
            firstStartLbl.MouseEnter += firstStartLbl_MouseEnter;
            firstStartLbl.MouseLeave += firstStartLbl_MouseLeave;
            // 
            // secondStartLbl
            // 
            secondStartLbl.AutoSize = true;
            secondStartLbl.BackColor = SystemColors.ActiveCaption;
            secondStartLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            secondStartLbl.ForeColor = Color.Gray;
            secondStartLbl.Location = new Point(89, 9);
            secondStartLbl.Name = "secondStartLbl";
            secondStartLbl.Size = new Size(63, 43);
            secondStartLbl.TabIndex = 3;
            secondStartLbl.Text = "⭐";
            secondStartLbl.Click += secondStartLbl_Click;
            secondStartLbl.MouseEnter += secondStartLbl_MouseEnter;
            secondStartLbl.MouseLeave += secondStartLbl_MouseLeave;
            // 
            // thirdStarLbl
            // 
            thirdStarLbl.AutoSize = true;
            thirdStarLbl.BackColor = SystemColors.ActiveCaption;
            thirdStarLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            thirdStarLbl.ForeColor = Color.Gray;
            thirdStarLbl.Location = new Point(158, 9);
            thirdStarLbl.Name = "thirdStarLbl";
            thirdStarLbl.Size = new Size(63, 43);
            thirdStarLbl.TabIndex = 4;
            thirdStarLbl.Text = "⭐";
            thirdStarLbl.Click += thirdStarLbl_Click;
            thirdStarLbl.MouseEnter += thirdStarLbl_MouseEnter;
            thirdStarLbl.MouseLeave += thirdStarLbl_MouseLeave;
            // 
            // fifthStarLbl
            // 
            fifthStarLbl.AutoSize = true;
            fifthStarLbl.BackColor = SystemColors.ActiveCaption;
            fifthStarLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fifthStarLbl.ForeColor = Color.Gray;
            fifthStarLbl.Location = new Point(296, 9);
            fifthStarLbl.Name = "fifthStarLbl";
            fifthStarLbl.Size = new Size(63, 43);
            fifthStarLbl.TabIndex = 5;
            fifthStarLbl.Text = "⭐";
            fifthStarLbl.Click += fifthStarLbl_Click;
            fifthStarLbl.MouseEnter += fifthStarLbl_MouseEnter;
            fifthStarLbl.MouseLeave += fifthStarLbl_MouseLeave;
            // 
            // forthStarLbl
            // 
            forthStarLbl.AutoSize = true;
            forthStarLbl.BackColor = SystemColors.ActiveCaption;
            forthStarLbl.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            forthStarLbl.ForeColor = Color.Gray;
            forthStarLbl.Location = new Point(227, 9);
            forthStarLbl.Name = "forthStarLbl";
            forthStarLbl.Size = new Size(63, 43);
            forthStarLbl.TabIndex = 6;
            forthStarLbl.Text = "⭐";
            forthStarLbl.Click += forthStarLbl_Click;
            forthStarLbl.MouseEnter += forthStarLbl_MouseEnter;
            forthStarLbl.MouseLeave += forthStarLbl_MouseLeave;
            // 
            // prdNameLbl
            // 
            prdNameLbl.BackColor = SystemColors.ActiveCaption;
            prdNameLbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            prdNameLbl.Location = new Point(3, 158);
            prdNameLbl.Name = "prdNameLbl";
            prdNameLbl.Size = new Size(382, 61);
            prdNameLbl.TabIndex = 7;
            prdNameLbl.Text = "label1";
            prdNameLbl.Click += prdNameLbl_Click;
            prdNameLbl.MouseEnter += prdNameLbl_MouseEnter;
            prdNameLbl.MouseLeave += prdNameLbl_MouseLeave;
            // 
            // prdPictureBox
            // 
            prdPictureBox.BackColor = SystemColors.ActiveCaption;
            prdPictureBox.Image = Properties.Resources.no_image;
            prdPictureBox.Location = new Point(74, 3);
            prdPictureBox.Name = "prdPictureBox";
            prdPictureBox.Size = new Size(242, 152);
            prdPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            prdPictureBox.TabIndex = 8;
            prdPictureBox.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(starsPanel);
            panel1.Controls.Add(prdInfoPanel);
            panel1.Controls.Add(submitReviewBtn);
            panel1.Controls.Add(reviewCommentTxtBox);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(385, 434);
            panel1.TabIndex = 9;
            // 
            // starsPanel
            // 
            starsPanel.Controls.Add(fifthStarLbl);
            starsPanel.Controls.Add(thirdStarLbl);
            starsPanel.Controls.Add(secondStartLbl);
            starsPanel.Controls.Add(forthStarLbl);
            starsPanel.Controls.Add(firstStartLbl);
            starsPanel.Location = new Point(0, 237);
            starsPanel.Name = "starsPanel";
            starsPanel.Size = new Size(382, 61);
            starsPanel.TabIndex = 11;
            // 
            // prdInfoPanel
            // 
            prdInfoPanel.Controls.Add(prdPictureBox);
            prdInfoPanel.Controls.Add(prdNameLbl);
            prdInfoPanel.Location = new Point(3, 3);
            prdInfoPanel.Name = "prdInfoPanel";
            prdInfoPanel.Size = new Size(385, 228);
            prdInfoPanel.TabIndex = 10;
            // 
            // ReviewProductView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "ReviewProductView";
            Size = new Size(385, 434);
            Load += ReviewProductView_Load;
            ((System.ComponentModel.ISupportInitialize)prdPictureBox).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            starsPanel.ResumeLayout(false);
            starsPanel.PerformLayout();
            prdInfoPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox reviewCommentTxtBox;
        private Button submitReviewBtn;
        private Label firstStartLbl;
        private Label secondStartLbl;
        private Label thirdStarLbl;
        private Label fifthStarLbl;
        private Label forthStarLbl;
        private Label prdNameLbl;
        private PictureBox prdPictureBox;
        private Panel panel1;
        private Panel starsPanel;
        private Panel prdInfoPanel;
    }
}
