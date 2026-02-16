namespace UI
{
    partial class HomeView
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
            productsBtn = new Button();
            accountBtn = new Button();
            cartBtn = new Button();
            ordersBtn = new Button();
            categoriesBtn = new Button();
            homeViewPanel = new Panel();
            productsSearchTxtBox = new TextBox();
            productsSearchFlowPanel = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // productsBtn
            // 
            productsBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            productsBtn.Location = new Point(3, 942);
            productsBtn.Name = "productsBtn";
            productsBtn.Size = new Size(112, 34);
            productsBtn.TabIndex = 0;
            productsBtn.Text = "Products";
            productsBtn.UseVisualStyleBackColor = true;
            productsBtn.Click += productsBtn_Click;
            // 
            // accountBtn
            // 
            accountBtn.Anchor = AnchorStyles.Bottom;
            accountBtn.Location = new Point(513, 942);
            accountBtn.Name = "accountBtn";
            accountBtn.Size = new Size(147, 34);
            accountBtn.TabIndex = 1;
            accountBtn.Text = "My Account";
            accountBtn.UseVisualStyleBackColor = true;
            accountBtn.Click += accountBtn_Click;
            // 
            // cartBtn
            // 
            cartBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cartBtn.Location = new Point(1135, 942);
            cartBtn.Name = "cartBtn";
            cartBtn.Size = new Size(112, 34);
            cartBtn.TabIndex = 2;
            cartBtn.Text = "Cart";
            cartBtn.UseVisualStyleBackColor = true;
            cartBtn.Click += cartBtn_Click;
            // 
            // ordersBtn
            // 
            ordersBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ordersBtn.Location = new Point(1018, 942);
            ordersBtn.Name = "ordersBtn";
            ordersBtn.Size = new Size(112, 34);
            ordersBtn.TabIndex = 3;
            ordersBtn.Text = "Orders";
            ordersBtn.UseVisualStyleBackColor = true;
            ordersBtn.Click += ordersBtn_Click;
            // 
            // categoriesBtn
            // 
            categoriesBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            categoriesBtn.Location = new Point(121, 942);
            categoriesBtn.Name = "categoriesBtn";
            categoriesBtn.Size = new Size(112, 34);
            categoriesBtn.TabIndex = 4;
            categoriesBtn.Text = "Categories";
            categoriesBtn.UseVisualStyleBackColor = true;
            // 
            // homeViewPanel
            // 
            homeViewPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            homeViewPanel.AutoScroll = true;
            homeViewPanel.Location = new Point(0, 65);
            homeViewPanel.Name = "homeViewPanel";
            homeViewPanel.Size = new Size(1247, 871);
            homeViewPanel.TabIndex = 5;
            homeViewPanel.Paint += homeViewPanel_Paint;
            // 
            // productsSearchTxtBox
            // 
            productsSearchTxtBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            productsSearchTxtBox.Location = new Point(285, 3);
            productsSearchTxtBox.Name = "productsSearchTxtBox";
            productsSearchTxtBox.PlaceholderText = "Search";
            productsSearchTxtBox.Size = new Size(639, 31);
            productsSearchTxtBox.TabIndex = 6;
            productsSearchTxtBox.TextChanged += productsSearchTxtBox_TextChanged;
            productsSearchTxtBox.KeyPress += productsSearchTxtBox_KeyPress;
            // 
            // productsSearchFlowPanel
            // 
            productsSearchFlowPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            productsSearchFlowPanel.AutoScroll = true;
            productsSearchFlowPanel.AutoSize = true;
            productsSearchFlowPanel.FlowDirection = FlowDirection.TopDown;
            productsSearchFlowPanel.Location = new Point(274, 31);
            productsSearchFlowPanel.MaximumSize = new Size(660, 450);
            productsSearchFlowPanel.MinimumSize = new Size(660, 10);
            productsSearchFlowPanel.Name = "productsSearchFlowPanel";
            productsSearchFlowPanel.Size = new Size(660, 12);
            productsSearchFlowPanel.TabIndex = 7;
            productsSearchFlowPanel.WrapContents = false;
            // 
            // HomeView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(productsSearchFlowPanel);
            Controls.Add(productsSearchTxtBox);
            Controls.Add(homeViewPanel);
            Controls.Add(categoriesBtn);
            Controls.Add(ordersBtn);
            Controls.Add(cartBtn);
            Controls.Add(accountBtn);
            Controls.Add(productsBtn);
            Name = "HomeView";
            Size = new Size(1252, 979);
            Load += HomeView_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button productsBtn;
        private Button accountBtn;
        private Button cartBtn;
        private Button ordersBtn;
        private Button categoriesBtn;
        private Panel homeViewPanel;
        private TextBox productsSearchTxtBox;
        private FlowLayoutPanel productsSearchFlowPanel;
    }
}
