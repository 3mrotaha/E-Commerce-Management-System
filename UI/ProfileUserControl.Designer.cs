namespace UI
{
    partial class ProfileUserControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProfileUserControl));
            headerPanel = new Panel();
            editNameLabel = new Label();
            editImageLabel = new Label();
            userNameLabel = new Label();
            profilePictureBox = new PictureBox();
            contentPanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            filterComboBox = new ComboBox();
            filterLabel = new Label();
            statisticsPanel = new Panel();
            ordersPanel = new Panel();
            ordersValueLabel = new Label();
            ordersTitleLabel = new Label();
            productsPanel = new Panel();
            productsValueLabel = new Label();
            productsTitleLabel = new Label();
            reviewsPanel = new Panel();
            reviewsValueLabel = new Label();
            reviewsTitleLabel = new Label();
            spentPanel = new Panel();
            spentValueLabel = new Label();
            spentTitleLabel = new Label();
            footerPanel = new Panel();
            editInfoLbl = new Label();
            editFooterButton = new Button();
            emailTextBox = new TextBox();
            emailLabel = new Label();
            phoneTextBox = new TextBox();
            phoneLabel = new Label();
            zipCodeTextBox = new TextBox();
            zipCodeLabel = new Label();
            stateTextBox = new TextBox();
            stateLabel = new Label();
            cityTextBox = new TextBox();
            cityLabel = new Label();
            streetTextBox = new TextBox();
            streetLabel = new Label();
            footerTitleLabel = new Label();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)profilePictureBox).BeginInit();
            contentPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            statisticsPanel.SuspendLayout();
            ordersPanel.SuspendLayout();
            productsPanel.SuspendLayout();
            reviewsPanel.SuspendLayout();
            spentPanel.SuspendLayout();
            footerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(240, 240, 240);
            headerPanel.Controls.Add(editNameLabel);
            headerPanel.Controls.Add(editImageLabel);
            headerPanel.Controls.Add(userNameLabel);
            headerPanel.Controls.Add(profilePictureBox);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1357, 150);
            headerPanel.TabIndex = 0;
            // 
            // editNameLabel
            // 
            editNameLabel.AutoSize = true;
            editNameLabel.Cursor = Cursors.Hand;
            editNameLabel.Font = new Font("Segoe UI", 12F);
            editNameLabel.ForeColor = Color.Blue;
            editNameLabel.Location = new Point(479, 71);
            editNameLabel.Name = "editNameLabel";
            editNameLabel.Size = new Size(87, 32);
            editNameLabel.TabIndex = 3;
            editNameLabel.Text = "✒️Edit";
            editNameLabel.Click += EditNameLabel_Click;
            // 
            // editImageLabel
            // 
            editImageLabel.AutoSize = true;
            editImageLabel.Cursor = Cursors.Hand;
            editImageLabel.Font = new Font("Segoe UI", 10F);
            editImageLabel.ForeColor = Color.Blue;
            editImageLabel.Location = new Point(45, 120);
            editImageLabel.Name = "editImageLabel";
            editImageLabel.Size = new Size(73, 28);
            editImageLabel.TabIndex = 2;
            editImageLabel.Text = "✒️Edit";
            editImageLabel.Click += EditImageLabel_Click;
            // 
            // userNameLabel
            // 
            userNameLabel.AutoSize = true;
            userNameLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            userNameLabel.Location = new Point(180, 55);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(119, 48);
            userNameLabel.TabIndex = 1;
            userNameLabel.Text = "Name";
            // 
            // profilePictureBox
            // 
            profilePictureBox.BorderStyle = BorderStyle.FixedSingle;
            profilePictureBox.Image = (Image)resources.GetObject("profilePictureBox.Image");
            profilePictureBox.Location = new Point(30, 20);
            profilePictureBox.Name = "profilePictureBox";
            profilePictureBox.Size = new Size(120, 120);
            profilePictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            profilePictureBox.TabIndex = 0;
            profilePictureBox.TabStop = false;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = SystemColors.ButtonFace;
            contentPanel.Controls.Add(tableLayoutPanel1);
            contentPanel.Dock = DockStyle.Top;
            contentPanel.Location = new Point(0, 150);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(20);
            contentPanel.Size = new Size(1357, 254);
            contentPanel.TabIndex = 1;
            contentPanel.SizeChanged += contentPanel_SizeChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(statisticsPanel, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.Location = new Point(20, 20);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 66.6666641F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1317, 214);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.Controls.Add(filterComboBox);
            panel1.Controls.Add(filterLabel);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1309, 62);
            panel1.TabIndex = 8;
            // 
            // filterComboBox
            // 
            filterComboBox.Dock = DockStyle.Left;
            filterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            filterComboBox.Font = new Font("Segoe UI", 10F);
            filterComboBox.FormattingEnabled = true;
            filterComboBox.Items.AddRange(new object[] { "All", "Last Hour", "7 days", "Month", "6 Months", "Year" });
            filterComboBox.Location = new Point(72, 0);
            filterComboBox.Name = "filterComboBox";
            filterComboBox.Size = new Size(150, 36);
            filterComboBox.TabIndex = 5;
            filterComboBox.SelectedIndexChanged += FilterComboBox_SelectedIndexChanged;
            // 
            // filterLabel
            // 
            filterLabel.AutoSize = true;
            filterLabel.Dock = DockStyle.Left;
            filterLabel.Font = new Font("Segoe UI", 10F);
            filterLabel.Location = new Point(0, 0);
            filterLabel.Name = "filterLabel";
            filterLabel.Size = new Size(72, 28);
            filterLabel.TabIndex = 4;
            filterLabel.Text = "Period:";
            // 
            // statisticsPanel
            // 
            statisticsPanel.Controls.Add(ordersPanel);
            statisticsPanel.Controls.Add(productsPanel);
            statisticsPanel.Controls.Add(reviewsPanel);
            statisticsPanel.Controls.Add(spentPanel);
            statisticsPanel.Dock = DockStyle.Fill;
            statisticsPanel.Location = new Point(4, 75);
            statisticsPanel.MaximumSize = new Size(0, 172);
            statisticsPanel.MinimumSize = new Size(1020, 0);
            statisticsPanel.Name = "statisticsPanel";
            statisticsPanel.Size = new Size(1309, 135);
            statisticsPanel.TabIndex = 6;
            statisticsPanel.Paint += statisticsPanel_Paint;
            // 
            // ordersPanel
            // 
            ordersPanel.BackColor = Color.FromArgb(192, 192, 255);
            ordersPanel.Controls.Add(ordersValueLabel);
            ordersPanel.Controls.Add(ordersTitleLabel);
            ordersPanel.Dock = DockStyle.Right;
            ordersPanel.Location = new Point(386, 0);
            ordersPanel.Name = "ordersPanel";
            ordersPanel.Size = new Size(230, 135);
            ordersPanel.TabIndex = 0;
            // 
            // ordersValueLabel
            // 
            ordersValueLabel.AutoSize = true;
            ordersValueLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            ordersValueLabel.Location = new Point(15, 50);
            ordersValueLabel.Name = "ordersValueLabel";
            ordersValueLabel.Size = new Size(56, 65);
            ordersValueLabel.TabIndex = 1;
            ordersValueLabel.Text = "0";
            // 
            // ordersTitleLabel
            // 
            ordersTitleLabel.AutoSize = true;
            ordersTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ordersTitleLabel.Location = new Point(15, 15);
            ordersTitleLabel.Name = "ordersTitleLabel";
            ordersTitleLabel.Size = new Size(91, 32);
            ordersTitleLabel.TabIndex = 0;
            ordersTitleLabel.Text = "Orders";
            // 
            // productsPanel
            // 
            productsPanel.BackColor = Color.FromArgb(192, 255, 192);
            productsPanel.Controls.Add(productsValueLabel);
            productsPanel.Controls.Add(productsTitleLabel);
            productsPanel.Dock = DockStyle.Right;
            productsPanel.Location = new Point(616, 0);
            productsPanel.Name = "productsPanel";
            productsPanel.Size = new Size(235, 135);
            productsPanel.TabIndex = 1;
            // 
            // productsValueLabel
            // 
            productsValueLabel.AutoSize = true;
            productsValueLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            productsValueLabel.Location = new Point(15, 50);
            productsValueLabel.Name = "productsValueLabel";
            productsValueLabel.Size = new Size(56, 65);
            productsValueLabel.TabIndex = 1;
            productsValueLabel.Text = "0";
            // 
            // productsTitleLabel
            // 
            productsTitleLabel.AutoSize = true;
            productsTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            productsTitleLabel.Location = new Point(15, 15);
            productsTitleLabel.Name = "productsTitleLabel";
            productsTitleLabel.Size = new Size(116, 32);
            productsTitleLabel.TabIndex = 0;
            productsTitleLabel.Text = "Products";
            // 
            // reviewsPanel
            // 
            reviewsPanel.BackColor = Color.FromArgb(255, 255, 192);
            reviewsPanel.Controls.Add(reviewsValueLabel);
            reviewsPanel.Controls.Add(reviewsTitleLabel);
            reviewsPanel.Dock = DockStyle.Right;
            reviewsPanel.Location = new Point(851, 0);
            reviewsPanel.MinimumSize = new Size(0, 136);
            reviewsPanel.Name = "reviewsPanel";
            reviewsPanel.Padding = new Padding(3);
            reviewsPanel.Size = new Size(238, 136);
            reviewsPanel.TabIndex = 2;
            // 
            // reviewsValueLabel
            // 
            reviewsValueLabel.AutoSize = true;
            reviewsValueLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            reviewsValueLabel.Location = new Point(18, 53);
            reviewsValueLabel.Name = "reviewsValueLabel";
            reviewsValueLabel.Size = new Size(56, 65);
            reviewsValueLabel.TabIndex = 1;
            reviewsValueLabel.Text = "0";
            // 
            // reviewsTitleLabel
            // 
            reviewsTitleLabel.AutoSize = true;
            reviewsTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            reviewsTitleLabel.Location = new Point(18, 18);
            reviewsTitleLabel.Name = "reviewsTitleLabel";
            reviewsTitleLabel.Size = new Size(105, 32);
            reviewsTitleLabel.TabIndex = 0;
            reviewsTitleLabel.Text = "Reviews";
            // 
            // spentPanel
            // 
            spentPanel.AutoSize = true;
            spentPanel.BackColor = Color.FromArgb(255, 224, 192);
            spentPanel.Controls.Add(spentValueLabel);
            spentPanel.Controls.Add(spentTitleLabel);
            spentPanel.Dock = DockStyle.Right;
            spentPanel.Location = new Point(1089, 0);
            spentPanel.MaximumSize = new Size(0, 120);
            spentPanel.MinimumSize = new Size(220, 136);
            spentPanel.Name = "spentPanel";
            spentPanel.Size = new Size(220, 136);
            spentPanel.TabIndex = 3;
            // 
            // spentValueLabel
            // 
            spentValueLabel.AutoSize = true;
            spentValueLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            spentValueLabel.Location = new Point(15, 50);
            spentValueLabel.Name = "spentValueLabel";
            spentValueLabel.Size = new Size(56, 65);
            spentValueLabel.TabIndex = 1;
            spentValueLabel.Text = "0";
            // 
            // spentTitleLabel
            // 
            spentTitleLabel.AutoSize = true;
            spentTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            spentTitleLabel.Location = new Point(15, 15);
            spentTitleLabel.Name = "spentTitleLabel";
            spentTitleLabel.Size = new Size(79, 32);
            spentTitleLabel.TabIndex = 0;
            spentTitleLabel.Text = "Spent";
            // 
            // footerPanel
            // 
            footerPanel.BackColor = SystemColors.ButtonFace;
            footerPanel.Controls.Add(editInfoLbl);
            footerPanel.Controls.Add(editFooterButton);
            footerPanel.Controls.Add(emailTextBox);
            footerPanel.Controls.Add(emailLabel);
            footerPanel.Controls.Add(phoneTextBox);
            footerPanel.Controls.Add(phoneLabel);
            footerPanel.Controls.Add(zipCodeTextBox);
            footerPanel.Controls.Add(zipCodeLabel);
            footerPanel.Controls.Add(stateTextBox);
            footerPanel.Controls.Add(stateLabel);
            footerPanel.Controls.Add(cityTextBox);
            footerPanel.Controls.Add(cityLabel);
            footerPanel.Controls.Add(streetTextBox);
            footerPanel.Controls.Add(streetLabel);
            footerPanel.Controls.Add(footerTitleLabel);
            footerPanel.Dock = DockStyle.Top;
            footerPanel.Location = new Point(0, 404);
            footerPanel.Name = "footerPanel";
            footerPanel.Padding = new Padding(20);
            footerPanel.Size = new Size(1357, 424);
            footerPanel.TabIndex = 2;
            // 
            // editInfoLbl
            // 
            editInfoLbl.AutoSize = true;
            editInfoLbl.Cursor = Cursors.Hand;
            editInfoLbl.Font = new Font("Segoe UI", 12F);
            editInfoLbl.ForeColor = Color.Blue;
            editInfoLbl.Location = new Point(270, 20);
            editInfoLbl.Name = "editInfoLbl";
            editInfoLbl.Size = new Size(87, 32);
            editInfoLbl.TabIndex = 14;
            editInfoLbl.Text = "✒️Edit";
            editInfoLbl.Click += editInfoLbl_Click;
            // 
            // editFooterButton
            // 
            editFooterButton.BackColor = Color.FromArgb(0, 120, 215);
            editFooterButton.FlatStyle = FlatStyle.Flat;
            editFooterButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            editFooterButton.ForeColor = Color.White;
            editFooterButton.Location = new Point(31, 363);
            editFooterButton.Name = "editFooterButton";
            editFooterButton.Size = new Size(170, 40);
            editFooterButton.TabIndex = 13;
            editFooterButton.Text = "Save Changes";
            editFooterButton.UseVisualStyleBackColor = false;
            editFooterButton.Visible = false;
            editFooterButton.Click += EditFooterButton_Click;
            // 
            // emailTextBox
            // 
            emailTextBox.BorderStyle = BorderStyle.None;
            emailTextBox.Font = new Font("Segoe UI", 10F);
            emailTextBox.Location = new Point(31, 292);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.ReadOnly = true;
            emailTextBox.Size = new Size(350, 27);
            emailTextBox.TabIndex = 12;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            emailLabel.Location = new Point(31, 261);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(69, 28);
            emailLabel.TabIndex = 11;
            emailLabel.Text = "Email:";
            // 
            // phoneTextBox
            // 
            phoneTextBox.BorderStyle = BorderStyle.None;
            phoneTextBox.Font = new Font("Segoe UI", 10F);
            phoneTextBox.Location = new Point(434, 292);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.ReadOnly = true;
            phoneTextBox.Size = new Size(350, 27);
            phoneTextBox.TabIndex = 10;
            // 
            // phoneLabel
            // 
            phoneLabel.AutoSize = true;
            phoneLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            phoneLabel.Location = new Point(434, 261);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(76, 28);
            phoneLabel.TabIndex = 9;
            phoneLabel.Text = "Phone:";
            // 
            // zipCodeTextBox
            // 
            zipCodeTextBox.BorderStyle = BorderStyle.None;
            zipCodeTextBox.Font = new Font("Segoe UI", 10F);
            zipCodeTextBox.Location = new Point(341, 204);
            zipCodeTextBox.Name = "zipCodeTextBox";
            zipCodeTextBox.ReadOnly = true;
            zipCodeTextBox.Size = new Size(250, 27);
            zipCodeTextBox.TabIndex = 8;
            // 
            // zipCodeLabel
            // 
            zipCodeLabel.AutoSize = true;
            zipCodeLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            zipCodeLabel.Location = new Point(341, 174);
            zipCodeLabel.Name = "zipCodeLabel";
            zipCodeLabel.Size = new Size(100, 28);
            zipCodeLabel.TabIndex = 7;
            zipCodeLabel.Text = "Zip Code:";
            // 
            // stateTextBox
            // 
            stateTextBox.BorderStyle = BorderStyle.None;
            stateTextBox.Font = new Font("Segoe UI", 10F);
            stateTextBox.Location = new Point(31, 204);
            stateTextBox.Name = "stateTextBox";
            stateTextBox.ReadOnly = true;
            stateTextBox.Size = new Size(280, 27);
            stateTextBox.TabIndex = 6;
            // 
            // stateLabel
            // 
            stateLabel.AutoSize = true;
            stateLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            stateLabel.Location = new Point(31, 174);
            stateLabel.Name = "stateLabel";
            stateLabel.Size = new Size(66, 28);
            stateLabel.TabIndex = 5;
            stateLabel.Text = "State:";
            // 
            // cityTextBox
            // 
            cityTextBox.BorderStyle = BorderStyle.None;
            cityTextBox.Font = new Font("Segoe UI", 10F);
            cityTextBox.Location = new Point(341, 124);
            cityTextBox.Name = "cityTextBox";
            cityTextBox.ReadOnly = true;
            cityTextBox.Size = new Size(250, 27);
            cityTextBox.TabIndex = 4;
            // 
            // cityLabel
            // 
            cityLabel.AutoSize = true;
            cityLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cityLabel.Location = new Point(341, 94);
            cityLabel.Name = "cityLabel";
            cityLabel.Size = new Size(54, 28);
            cityLabel.TabIndex = 3;
            cityLabel.Text = "City:";
            // 
            // streetTextBox
            // 
            streetTextBox.BorderStyle = BorderStyle.None;
            streetTextBox.Font = new Font("Segoe UI", 10F);
            streetTextBox.Location = new Point(31, 124);
            streetTextBox.Name = "streetTextBox";
            streetTextBox.ReadOnly = true;
            streetTextBox.Size = new Size(280, 27);
            streetTextBox.TabIndex = 2;
            // 
            // streetLabel
            // 
            streetLabel.AutoSize = true;
            streetLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            streetLabel.Location = new Point(31, 94);
            streetLabel.Name = "streetLabel";
            streetLabel.Size = new Size(74, 28);
            streetLabel.TabIndex = 1;
            streetLabel.Text = "Street:";
            // 
            // footerTitleLabel
            // 
            footerTitleLabel.AutoSize = true;
            footerTitleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            footerTitleLabel.Location = new Point(30, 20);
            footerTitleLabel.Name = "footerTitleLabel";
            footerTitleLabel.Size = new Size(226, 38);
            footerTitleLabel.TabIndex = 0;
            footerTitleLabel.Text = "Personal Details";
            // 
            // ProfileUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(footerPanel);
            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Name = "ProfileUserControl";
            Size = new Size(1357, 814);
            Load += ProfileUserControl_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)profilePictureBox).EndInit();
            contentPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            statisticsPanel.ResumeLayout(false);
            statisticsPanel.PerformLayout();
            ordersPanel.ResumeLayout(false);
            ordersPanel.PerformLayout();
            productsPanel.ResumeLayout(false);
            productsPanel.PerformLayout();
            reviewsPanel.ResumeLayout(false);
            reviewsPanel.PerformLayout();
            spentPanel.ResumeLayout(false);
            spentPanel.PerformLayout();
            footerPanel.ResumeLayout(false);
            footerPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private PictureBox profilePictureBox;
        private Label userNameLabel;
        private Label editImageLabel;
        private Label editNameLabel;
        private Panel contentPanel;
        private ComboBox filterComboBox;
        private Label filterLabel;
        private Panel footerPanel;
        private Label footerTitleLabel;
        private TextBox streetTextBox;
        private Label streetLabel;
        private TextBox cityTextBox;
        private Label cityLabel;
        private TextBox stateTextBox;
        private Label stateLabel;
        private TextBox zipCodeTextBox;
        private Label zipCodeLabel;
        private TextBox phoneTextBox;
        private Label phoneLabel;
        private TextBox emailTextBox;
        private Label emailLabel;
        private Button editFooterButton;
        private Label editInfoLbl;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Panel statisticsPanel;
        private Panel ordersPanel;
        private Label ordersValueLabel;
        private Label ordersTitleLabel;
        private Panel productsPanel;
        private Label productsValueLabel;
        private Label productsTitleLabel;
        private Panel reviewsPanel;
        private Label reviewsValueLabel;
        private Label reviewsTitleLabel;
        private Panel spentPanel;
        private Label spentValueLabel;
        private Label spentTitleLabel;
    }
}
