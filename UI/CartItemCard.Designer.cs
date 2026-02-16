namespace UI
{
    partial class CartItemCard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartItemCard));
            cartItemPrdImage = new PictureBox();
            cartItemPrdName = new Label();
            cartItemPrdUnitPrice = new Label();
            cartItemSubtotalPrice = new Label();
            cartItemPrdDecrement = new Button();
            cartItemPrdIncrement = new Button();
            cartItemPrdCountLbl = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)cartItemPrdImage).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cartItemPrdImage
            // 
            cartItemPrdImage.Image = Properties.Resources.no_image;
            cartItemPrdImage.InitialImage = (Image)resources.GetObject("cartItemPrdImage.InitialImage");
            cartItemPrdImage.Location = new Point(3, 3);
            cartItemPrdImage.Name = "cartItemPrdImage";
            cartItemPrdImage.Size = new Size(110, 117);
            cartItemPrdImage.SizeMode = PictureBoxSizeMode.Zoom;
            cartItemPrdImage.TabIndex = 0;
            cartItemPrdImage.TabStop = false;
            // 
            // cartItemPrdName
            // 
            cartItemPrdName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cartItemPrdName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cartItemPrdName.Location = new Point(119, 16);
            cartItemPrdName.Name = "cartItemPrdName";
            cartItemPrdName.Size = new Size(313, 70);
            cartItemPrdName.TabIndex = 1;
            cartItemPrdName.Text = "label1";
            // 
            // cartItemPrdUnitPrice
            // 
            cartItemPrdUnitPrice.AutoSize = true;
            cartItemPrdUnitPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cartItemPrdUnitPrice.Location = new Point(119, 82);
            cartItemPrdUnitPrice.Name = "cartItemPrdUnitPrice";
            cartItemPrdUnitPrice.Size = new Size(63, 25);
            cartItemPrdUnitPrice.TabIndex = 2;
            cartItemPrdUnitPrice.Text = "label2";
            // 
            // cartItemSubtotalPrice
            // 
            cartItemSubtotalPrice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cartItemSubtotalPrice.AutoSize = true;
            cartItemSubtotalPrice.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cartItemSubtotalPrice.Location = new Point(701, 45);
            cartItemSubtotalPrice.Name = "cartItemSubtotalPrice";
            cartItemSubtotalPrice.Size = new Size(76, 30);
            cartItemSubtotalPrice.TabIndex = 3;
            cartItemSubtotalPrice.Text = "label1";
            // 
            // cartItemPrdDecrement
            // 
            cartItemPrdDecrement.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cartItemPrdDecrement.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cartItemPrdDecrement.Location = new Point(480, 40);
            cartItemPrdDecrement.MaximumSize = new Size(39, 38);
            cartItemPrdDecrement.MinimumSize = new Size(39, 38);
            cartItemPrdDecrement.Name = "cartItemPrdDecrement";
            cartItemPrdDecrement.Size = new Size(39, 38);
            cartItemPrdDecrement.TabIndex = 4;
            cartItemPrdDecrement.Text = "-";
            cartItemPrdDecrement.UseVisualStyleBackColor = true;
            cartItemPrdDecrement.Click += cartItemPrdDecrement_Click;
            // 
            // cartItemPrdIncrement
            // 
            cartItemPrdIncrement.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cartItemPrdIncrement.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cartItemPrdIncrement.Location = new Point(594, 40);
            cartItemPrdIncrement.MaximumSize = new Size(39, 38);
            cartItemPrdIncrement.MinimumSize = new Size(39, 38);
            cartItemPrdIncrement.Name = "cartItemPrdIncrement";
            cartItemPrdIncrement.Size = new Size(39, 38);
            cartItemPrdIncrement.TabIndex = 5;
            cartItemPrdIncrement.Text = "+";
            cartItemPrdIncrement.UseVisualStyleBackColor = true;
            cartItemPrdIncrement.Click += cartItemPrdIncrement_Click;
            // 
            // cartItemPrdCountLbl
            // 
            cartItemPrdCountLbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cartItemPrdCountLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cartItemPrdCountLbl.Location = new Point(525, 49);
            cartItemPrdCountLbl.Name = "cartItemPrdCountLbl";
            cartItemPrdCountLbl.Size = new Size(63, 25);
            cartItemPrdCountLbl.TabIndex = 6;
            cartItemPrdCountLbl.Text = "label1";
            cartItemPrdCountLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(cartItemPrdImage);
            panel1.Controls.Add(cartItemPrdCountLbl);
            panel1.Controls.Add(cartItemPrdName);
            panel1.Controls.Add(cartItemPrdIncrement);
            panel1.Controls.Add(cartItemPrdUnitPrice);
            panel1.Controls.Add(cartItemPrdDecrement);
            panel1.Controls.Add(cartItemSubtotalPrice);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(835, 134);
            panel1.TabIndex = 7;
            // 
            // CartItemCard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(panel1);
            Name = "CartItemCard";
            Size = new Size(835, 134);
            Load += CartItemCard_Load;
            ((System.ComponentModel.ISupportInitialize)cartItemPrdImage).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox cartItemPrdImage;
        private Label cartItemPrdName;
        private Label cartItemPrdUnitPrice;
        private Label cartItemSubtotalPrice;
        private Button cartItemPrdDecrement;
        private Button cartItemPrdIncrement;
        private Label cartItemPrdCountLbl;
        private Panel panel1;
    }
}
