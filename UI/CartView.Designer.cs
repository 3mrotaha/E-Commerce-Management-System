namespace UI
{
    partial class CartView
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
            emptyCartBtn = new Button();
            updateCartBtn = new Button();
            checkoutBtn = new Button();
            cartItemsPanel = new FlowLayoutPanel();
            panel1 = new Panel();
            shippingAddressLbl = new Label();
            calcShippingLnkdLbl = new LinkLabel();
            cartShippingValueLbl = new Label();
            cartSubtotalValueLbl = new Label();
            cartTotalValueLbl = new Label();
            totalLbl = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            AddressEntryPanel = new Panel();
            saveAddressBtn = new Button();
            zipCodeTextBox = new TextBox();
            statesComboBox = new ComboBox();
            cityTextBox = new TextBox();
            streetTextBox = new TextBox();
            saveAsYourAddressChkBox = new CheckBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            panel1.SuspendLayout();
            AddressEntryPanel.SuspendLayout();
            SuspendLayout();
            // 
            // emptyCartBtn
            // 
            emptyCartBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            emptyCartBtn.Location = new Point(3, 834);
            emptyCartBtn.Name = "emptyCartBtn";
            emptyCartBtn.Size = new Size(112, 34);
            emptyCartBtn.TabIndex = 0;
            emptyCartBtn.Text = "Empty Cart";
            emptyCartBtn.UseVisualStyleBackColor = true;
            emptyCartBtn.Click += emptyCartBtn_Click;
            // 
            // updateCartBtn
            // 
            updateCartBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            updateCartBtn.Location = new Point(121, 834);
            updateCartBtn.Name = "updateCartBtn";
            updateCartBtn.Size = new Size(120, 34);
            updateCartBtn.TabIndex = 1;
            updateCartBtn.Text = "Update Cart";
            updateCartBtn.UseVisualStyleBackColor = true;
            updateCartBtn.Click += updateCartBtn_Click;
            // 
            // checkoutBtn
            // 
            checkoutBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            checkoutBtn.BackColor = SystemColors.HotTrack;
            checkoutBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkoutBtn.ForeColor = SystemColors.ButtonFace;
            checkoutBtn.Location = new Point(1023, 834);
            checkoutBtn.Name = "checkoutBtn";
            checkoutBtn.Size = new Size(112, 34);
            checkoutBtn.TabIndex = 2;
            checkoutBtn.Text = "Checkout";
            checkoutBtn.UseVisualStyleBackColor = false;
            checkoutBtn.Click += checkoutBtn_Click;
            // 
            // cartItemsPanel
            // 
            cartItemsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cartItemsPanel.AutoScroll = true;
            cartItemsPanel.FlowDirection = FlowDirection.TopDown;
            cartItemsPanel.Location = new Point(0, 0);
            cartItemsPanel.Name = "cartItemsPanel";
            cartItemsPanel.Size = new Size(773, 828);
            cartItemsPanel.TabIndex = 3;
            cartItemsPanel.WrapContents = false;
            cartItemsPanel.SizeChanged += cartItemsPanel_SizeChanged;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel1.Controls.Add(shippingAddressLbl);
            panel1.Controls.Add(calcShippingLnkdLbl);
            panel1.Controls.Add(cartShippingValueLbl);
            panel1.Controls.Add(cartSubtotalValueLbl);
            panel1.Controls.Add(cartTotalValueLbl);
            panel1.Controls.Add(totalLbl);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(779, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(356, 419);
            panel1.TabIndex = 0;
            // 
            // shippingAddressLbl
            // 
            shippingAddressLbl.Location = new Point(14, 218);
            shippingAddressLbl.Name = "shippingAddressLbl";
            shippingAddressLbl.Size = new Size(305, 104);
            shippingAddressLbl.TabIndex = 8;
            shippingAddressLbl.Text = "No Address Selected";
            // 
            // calcShippingLnkdLbl
            // 
            calcShippingLnkdLbl.AutoSize = true;
            calcShippingLnkdLbl.Location = new Point(14, 176);
            calcShippingLnkdLbl.Name = "calcShippingLnkdLbl";
            calcShippingLnkdLbl.Size = new Size(170, 25);
            calcShippingLnkdLbl.TabIndex = 7;
            calcShippingLnkdLbl.TabStop = true;
            calcShippingLnkdLbl.Text = "Calculate Shipping>";
            calcShippingLnkdLbl.LinkClicked += calcShippingLnkdLbl_LinkClicked;
            // 
            // cartShippingValueLbl
            // 
            cartShippingValueLbl.AutoSize = true;
            cartShippingValueLbl.Location = new Point(232, 142);
            cartShippingValueLbl.Name = "cartShippingValueLbl";
            cartShippingValueLbl.Size = new Size(66, 25);
            cartShippingValueLbl.TabIndex = 6;
            cartShippingValueLbl.Text = "0.0000";
            // 
            // cartSubtotalValueLbl
            // 
            cartSubtotalValueLbl.AutoSize = true;
            cartSubtotalValueLbl.Location = new Point(232, 74);
            cartSubtotalValueLbl.Name = "cartSubtotalValueLbl";
            cartSubtotalValueLbl.Size = new Size(66, 25);
            cartSubtotalValueLbl.TabIndex = 5;
            cartSubtotalValueLbl.Text = "0.0000";
            // 
            // cartTotalValueLbl
            // 
            cartTotalValueLbl.AutoSize = true;
            cartTotalValueLbl.Location = new Point(232, 337);
            cartTotalValueLbl.Name = "cartTotalValueLbl";
            cartTotalValueLbl.Size = new Size(66, 25);
            cartTotalValueLbl.TabIndex = 4;
            cartTotalValueLbl.Text = "0.0000";
            // 
            // totalLbl
            // 
            totalLbl.AutoSize = true;
            totalLbl.Location = new Point(14, 337);
            totalLbl.Name = "totalLbl";
            totalLbl.Size = new Size(61, 25);
            totalLbl.TabIndex = 3;
            totalLbl.Text = "TOTAL";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 142);
            label3.Name = "label3";
            label3.Size = new Size(90, 25);
            label3.TabIndex = 2;
            label3.Text = "SHIPPING";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 74);
            label2.Name = "label2";
            label2.Size = new Size(92, 25);
            label2.TabIndex = 1;
            label2.Text = "SUBTOTAL";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 14);
            label1.Name = "label1";
            label1.Size = new Size(118, 25);
            label1.TabIndex = 0;
            label1.Text = "CART TOTALS";
            // 
            // AddressEntryPanel
            // 
            AddressEntryPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AddressEntryPanel.Controls.Add(saveAddressBtn);
            AddressEntryPanel.Controls.Add(zipCodeTextBox);
            AddressEntryPanel.Controls.Add(statesComboBox);
            AddressEntryPanel.Controls.Add(cityTextBox);
            AddressEntryPanel.Controls.Add(streetTextBox);
            AddressEntryPanel.Controls.Add(saveAsYourAddressChkBox);
            AddressEntryPanel.Controls.Add(label8);
            AddressEntryPanel.Controls.Add(label7);
            AddressEntryPanel.Controls.Add(label6);
            AddressEntryPanel.Controls.Add(label5);
            AddressEntryPanel.Controls.Add(label4);
            AddressEntryPanel.Location = new Point(779, 428);
            AddressEntryPanel.Name = "AddressEntryPanel";
            AddressEntryPanel.Size = new Size(356, 333);
            AddressEntryPanel.TabIndex = 4;
            AddressEntryPanel.Visible = false;
            // 
            // saveAddressBtn
            // 
            saveAddressBtn.Location = new Point(117, 287);
            saveAddressBtn.Name = "saveAddressBtn";
            saveAddressBtn.Size = new Size(112, 34);
            saveAddressBtn.TabIndex = 10;
            saveAddressBtn.Text = "Save";
            saveAddressBtn.UseVisualStyleBackColor = true;
            saveAddressBtn.Click += saveAddressBtn_Click;
            // 
            // zipCodeTextBox
            // 
            zipCodeTextBox.Location = new Point(126, 197);
            zipCodeTextBox.Name = "zipCodeTextBox";
            zipCodeTextBox.Size = new Size(193, 31);
            zipCodeTextBox.TabIndex = 9;
            // 
            // statesComboBox
            // 
            statesComboBox.FormattingEnabled = true;
            statesComboBox.Location = new Point(96, 154);
            statesComboBox.Name = "statesComboBox";
            statesComboBox.Size = new Size(223, 33);
            statesComboBox.TabIndex = 8;
            // 
            // cityTextBox
            // 
            cityTextBox.Location = new Point(96, 111);
            cityTextBox.Name = "cityTextBox";
            cityTextBox.Size = new Size(223, 31);
            cityTextBox.TabIndex = 7;
            // 
            // streetTextBox
            // 
            streetTextBox.Location = new Point(96, 63);
            streetTextBox.Name = "streetTextBox";
            streetTextBox.Size = new Size(223, 31);
            streetTextBox.TabIndex = 6;
            // 
            // saveAsYourAddressChkBox
            // 
            saveAsYourAddressChkBox.AutoSize = true;
            saveAsYourAddressChkBox.ForeColor = SystemColors.Highlight;
            saveAsYourAddressChkBox.Location = new Point(16, 252);
            saveAsYourAddressChkBox.Name = "saveAsYourAddressChkBox";
            saveAsYourAddressChkBox.Size = new Size(213, 29);
            saveAsYourAddressChkBox.TabIndex = 5;
            saveAsYourAddressChkBox.Text = "Save as your address?";
            saveAsYourAddressChkBox.UseVisualStyleBackColor = true;
            saveAsYourAddressChkBox.CheckedChanged += saveAsYourAddressChkBox_CheckedChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(14, 203);
            label8.Name = "label8";
            label8.Size = new Size(106, 25);
            label8.TabIndex = 4;
            label8.Text = "Postal Code";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 157);
            label7.Name = "label7";
            label7.Size = new Size(51, 25);
            label7.TabIndex = 3;
            label7.Text = "State";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 111);
            label6.Name = "label6";
            label6.Size = new Size(42, 25);
            label6.TabIndex = 2;
            label6.Text = "City";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 63);
            label5.Name = "label5";
            label5.Size = new Size(57, 25);
            label5.TabIndex = 1;
            label5.Text = "Street";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 11);
            label4.Name = "label4";
            label4.Size = new Size(208, 30);
            label4.TabIndex = 0;
            label4.Text = "Enter your address";
            // 
            // CartView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(AddressEntryPanel);
            Controls.Add(panel1);
            Controls.Add(cartItemsPanel);
            Controls.Add(checkoutBtn);
            Controls.Add(updateCartBtn);
            Controls.Add(emptyCartBtn);
            Name = "CartView";
            Size = new Size(1138, 871);
            Load += CartView_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            AddressEntryPanel.ResumeLayout(false);
            AddressEntryPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button emptyCartBtn;
        private Button updateCartBtn;
        private Button checkoutBtn;
        private FlowLayoutPanel cartItemsPanel;
        private Panel panel1;
        private LinkLabel calcShippingLnkdLbl;
        private Label cartShippingValueLbl;
        private Label cartSubtotalValueLbl;
        private Label cartTotalValueLbl;
        private Label totalLbl;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label shippingAddressLbl;
        private Panel AddressEntryPanel;
        private Label label4;
        private CheckBox saveAsYourAddressChkBox;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox zipCodeTextBox;
        private ComboBox statesComboBox;
        private TextBox cityTextBox;
        private TextBox streetTextBox;
        private Button saveAddressBtn;
    }
}
