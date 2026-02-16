namespace UI
{
    partial class InPageReviewCard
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
            panel1 = new Panel();
            submitBtn = new Button();
            dateLbl = new Label();
            userNameLbl = new Label();
            starsPanel = new Panel();
            fifthStarLbl = new Label();
            thirdStarLbl = new Label();
            secondStartLbl = new Label();
            forthStarLbl = new Label();
            firstStartLbl = new Label();
            textBox1 = new TextBox();
            reviewCommentLbl = new Label();
            panel1.SuspendLayout();
            starsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(submitBtn);
            panel1.Controls.Add(dateLbl);
            panel1.Controls.Add(userNameLbl);
            panel1.Controls.Add(starsPanel);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(reviewCommentLbl);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(803, 175);
            panel1.TabIndex = 0;
            // 
            // submitBtn
            // 
            submitBtn.Location = new Point(670, 138);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(112, 34);
            submitBtn.TabIndex = 7;
            submitBtn.Text = "Submit";
            submitBtn.UseVisualStyleBackColor = true;
            submitBtn.Click += submitBtn_Click;
            // 
            // dateLbl
            // 
            dateLbl.AutoSize = true;
            dateLbl.Location = new Point(11, 41);
            dateLbl.Name = "dateLbl";
            dateLbl.Size = new Size(59, 25);
            dateLbl.TabIndex = 13;
            dateLbl.Text = "label1";
            dateLbl.Visible = false;
            // 
            // userNameLbl
            // 
            userNameLbl.AutoSize = true;
            userNameLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            userNameLbl.Location = new Point(11, 7);
            userNameLbl.Name = "userNameLbl";
            userNameLbl.Size = new Size(63, 25);
            userNameLbl.TabIndex = 7;
            userNameLbl.Text = "label1";
            userNameLbl.Visible = false;
            // 
            // starsPanel
            // 
            starsPanel.Controls.Add(fifthStarLbl);
            starsPanel.Controls.Add(thirdStarLbl);
            starsPanel.Controls.Add(secondStartLbl);
            starsPanel.Controls.Add(forthStarLbl);
            starsPanel.Controls.Add(firstStartLbl);
            starsPanel.Location = new Point(421, 7);
            starsPanel.Name = "starsPanel";
            starsPanel.Size = new Size(382, 61);
            starsPanel.TabIndex = 12;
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
            // textBox1
            // 
            textBox1.Location = new Point(3, 74);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Write a comment";
            textBox1.Size = new Size(630, 98);
            textBox1.TabIndex = 0;
            // 
            // reviewCommentLbl
            // 
            reviewCommentLbl.Location = new Point(3, 74);
            reviewCommentLbl.Name = "reviewCommentLbl";
            reviewCommentLbl.Size = new Size(797, 98);
            reviewCommentLbl.TabIndex = 1;
            reviewCommentLbl.Text = "label1";
            reviewCommentLbl.Visible = false;
            // 
            // InPageReviewCard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "InPageReviewCard";
            Size = new Size(803, 175);
            Load += InPageReviewCard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            starsPanel.ResumeLayout(false);
            starsPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox textBox1;
        private Label reviewCommentLbl;
        private Label dateLbl;
        private Label userNameLbl;
        private Panel starsPanel;
        private Label fifthStarLbl;
        private Label thirdStarLbl;
        private Label secondStartLbl;
        private Label forthStarLbl;
        private Label firstStartLbl;
        private Button submitBtn;
    }
}
