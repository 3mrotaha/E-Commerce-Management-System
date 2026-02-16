namespace UI
{
    partial class ProductInSearchCard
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
            imageBox = new PictureBox();
            nameLbl = new Label();
            inStockLbl = new Label();
            priceLbl = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)imageBox).BeginInit();
            SuspendLayout();
            // 
            // imageBox
            // 
            imageBox.Image = Properties.Resources.no_image;
            imageBox.Location = new Point(6, 6);
            imageBox.Name = "imageBox";
            imageBox.Size = new Size(78, 75);
            imageBox.SizeMode = PictureBoxSizeMode.StretchImage;
            imageBox.TabIndex = 0;
            imageBox.TabStop = false;
            // 
            // nameLbl
            // 
            nameLbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameLbl.Location = new Point(90, 6);
            nameLbl.Name = "nameLbl";
            nameLbl.Size = new Size(362, 75);
            nameLbl.TabIndex = 1;
            nameLbl.Text = "label1";
            // 
            // inStockLbl
            // 
            inStockLbl.AutoSize = true;
            inStockLbl.Location = new Point(90, 113);
            inStockLbl.Name = "inStockLbl";
            inStockLbl.Size = new Size(59, 25);
            inStockLbl.TabIndex = 2;
            inStockLbl.Text = "label2";
            // 
            // priceLbl
            // 
            priceLbl.AutoSize = true;
            priceLbl.Location = new Point(430, 113);
            priceLbl.Margin = new Padding(3);
            priceLbl.Name = "priceLbl";
            priceLbl.Size = new Size(22, 25);
            priceLbl.TabIndex = 3;
            priceLbl.Text = "0";
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(620, 145);
            panel1.TabIndex = 4;
            // 
            // ProductInSearchCard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(priceLbl);
            Controls.Add(inStockLbl);
            Controls.Add(nameLbl);
            Controls.Add(imageBox);
            Controls.Add(panel1);
            Cursor = Cursors.Hand;
            Name = "ProductInSearchCard";
            Padding = new Padding(3);
            Size = new Size(626, 151);
            Load += ProductInSearchCard_Load;
            Click += ProductInSearchCard_Click;
            MouseEnter += ProductInSearchCard_MouseEnter;
            MouseLeave += ProductInSearchCard_MouseLeave;
            ((System.ComponentModel.ISupportInitialize)imageBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox imageBox;
        private Label nameLbl;
        private Label inStockLbl;
        private Label priceLbl;
        private Panel panel1;
    }
}
