namespace UI
{
    partial class OrderCardView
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
            orderNumberLbl = new Label();
            orderTotalPriceLbl = new Label();
            genInvoiceBtn = new Button();
            genRecieptBtn = new Button();
            orderDateLbl = new Label();
            panel1 = new Panel();
            orderStatusLabel = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // orderNumberLbl
            // 
            orderNumberLbl.AutoSize = true;
            orderNumberLbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            orderNumberLbl.Location = new Point(37, 30);
            orderNumberLbl.Name = "orderNumberLbl";
            orderNumberLbl.Size = new Size(24, 28);
            orderNumberLbl.TabIndex = 0;
            orderNumberLbl.Text = "#";
            // 
            // orderTotalPriceLbl
            // 
            orderTotalPriceLbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            orderTotalPriceLbl.AutoSize = true;
            orderTotalPriceLbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            orderTotalPriceLbl.ForeColor = Color.SeaGreen;
            orderTotalPriceLbl.Location = new Point(409, 30);
            orderTotalPriceLbl.Name = "orderTotalPriceLbl";
            orderTotalPriceLbl.Size = new Size(70, 28);
            orderTotalPriceLbl.TabIndex = 1;
            orderTotalPriceLbl.Text = "label2";
            // 
            // genInvoiceBtn
            // 
            genInvoiceBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            genInvoiceBtn.BackColor = Color.SteelBlue;
            genInvoiceBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            genInvoiceBtn.Location = new Point(564, 19);
            genInvoiceBtn.Name = "genInvoiceBtn";
            genInvoiceBtn.Size = new Size(110, 50);
            genInvoiceBtn.TabIndex = 2;
            genInvoiceBtn.Text = "Invoice";
            genInvoiceBtn.UseVisualStyleBackColor = false;
            // 
            // genRecieptBtn
            // 
            genRecieptBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            genRecieptBtn.BackColor = Color.SteelBlue;
            genRecieptBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            genRecieptBtn.Location = new Point(707, 19);
            genRecieptBtn.Name = "genRecieptBtn";
            genRecieptBtn.Size = new Size(112, 50);
            genRecieptBtn.TabIndex = 3;
            genRecieptBtn.Text = "Reciept";
            genRecieptBtn.UseVisualStyleBackColor = false;
            // 
            // orderDateLbl
            // 
            orderDateLbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            orderDateLbl.AutoSize = true;
            orderDateLbl.Location = new Point(127, 33);
            orderDateLbl.Name = "orderDateLbl";
            orderDateLbl.Size = new Size(59, 25);
            orderDateLbl.TabIndex = 4;
            orderDateLbl.Text = "label1";
            // 
            // panel1
            // 
            panel1.Controls.Add(orderStatusLabel);
            panel1.Controls.Add(orderTotalPriceLbl);
            panel1.Controls.Add(orderDateLbl);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.MinimumSize = new Size(855, 101);
            panel1.Name = "panel1";
            panel1.Size = new Size(855, 101);
            panel1.TabIndex = 5;
            // 
            // orderStatusLabel
            // 
            orderStatusLabel.AutoSize = true;
            orderStatusLabel.Location = new Point(263, 33);
            orderStatusLabel.Name = "orderStatusLabel";
            orderStatusLabel.Size = new Size(59, 25);
            orderStatusLabel.TabIndex = 5;
            orderStatusLabel.Text = "label1";
            // 
            // OrderCardView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(genRecieptBtn);
            Controls.Add(genInvoiceBtn);
            Controls.Add(orderNumberLbl);
            Controls.Add(panel1);
            MinimumSize = new Size(855, 101);
            Name = "OrderCardView";
            Size = new Size(855, 101);
            Load += OrderCardView_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label orderNumberLbl;
        private Label orderTotalPriceLbl;
        private Button genInvoiceBtn;
        private Button genRecieptBtn;
        private Label orderDateLbl;
        private Panel panel1;
        private Label orderStatusLabel;
    }
}
