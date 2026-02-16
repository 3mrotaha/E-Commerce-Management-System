namespace UI
{
    partial class AddPaymentMethodView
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
            label4 = new Label();
            cardNumberPayPalEmailTxtBox = new TextBox();
            saveBtn = new Button();
            cardInfoPanel = new Panel();
            cardCVVTxtBox = new TextBox();
            label3 = new Label();
            cardEXPYTxtBox = new TextBox();
            cardEXPMTxtBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            paymentMethodTypeCombobox = new ComboBox();
            emailOrCardNumberLbl = new Label();
            cancelBtn = new Button();
            panel1.SuspendLayout();
            cardInfoPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(cancelBtn);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cardNumberPayPalEmailTxtBox);
            panel1.Controls.Add(saveBtn);
            panel1.Controls.Add(cardInfoPanel);
            panel1.Controls.Add(paymentMethodTypeCombobox);
            panel1.Controls.Add(emailOrCardNumberLbl);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(488, 519);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 57);
            label4.Name = "label4";
            label4.Size = new Size(49, 25);
            label4.TabIndex = 8;
            label4.Text = "Type";
            // 
            // cardNumberPayPalEmailTxtBox
            // 
            cardNumberPayPalEmailTxtBox.Location = new Point(176, 126);
            cardNumberPayPalEmailTxtBox.Name = "cardNumberPayPalEmailTxtBox";
            cardNumberPayPalEmailTxtBox.Size = new Size(226, 31);
            cardNumberPayPalEmailTxtBox.TabIndex = 7;
            // 
            // saveBtn
            // 
            saveBtn.Location = new Point(134, 424);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(112, 34);
            saveBtn.TabIndex = 6;
            saveBtn.Text = "Save";
            saveBtn.UseVisualStyleBackColor = true;
            saveBtn.Click += saveBtn_Click;
            // 
            // cardInfoPanel
            // 
            cardInfoPanel.Controls.Add(cardCVVTxtBox);
            cardInfoPanel.Controls.Add(label3);
            cardInfoPanel.Controls.Add(cardEXPYTxtBox);
            cardInfoPanel.Controls.Add(cardEXPMTxtBox);
            cardInfoPanel.Controls.Add(label2);
            cardInfoPanel.Controls.Add(label1);
            cardInfoPanel.Location = new Point(22, 178);
            cardInfoPanel.Name = "cardInfoPanel";
            cardInfoPanel.Size = new Size(449, 193);
            cardInfoPanel.TabIndex = 2;
            // 
            // cardCVVTxtBox
            // 
            cardCVVTxtBox.Location = new Point(154, 119);
            cardCVVTxtBox.Name = "cardCVVTxtBox";
            cardCVVTxtBox.Size = new Size(171, 31);
            cardCVVTxtBox.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(230, 46);
            label3.Name = "label3";
            label3.Size = new Size(19, 25);
            label3.TabIndex = 4;
            label3.Text = "/";
            // 
            // cardEXPYTxtBox
            // 
            cardEXPYTxtBox.Location = new Point(255, 43);
            cardEXPYTxtBox.Name = "cardEXPYTxtBox";
            cardEXPYTxtBox.Size = new Size(70, 31);
            cardEXPYTxtBox.TabIndex = 3;
            // 
            // cardEXPMTxtBox
            // 
            cardEXPMTxtBox.Location = new Point(154, 43);
            cardEXPMTxtBox.Name = "cardEXPMTxtBox";
            cardEXPMTxtBox.Size = new Size(70, 31);
            cardEXPMTxtBox.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 125);
            label2.Name = "label2";
            label2.Size = new Size(45, 25);
            label2.TabIndex = 1;
            label2.Text = "CVV";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 43);
            label1.Name = "label1";
            label1.Size = new Size(99, 25);
            label1.TabIndex = 0;
            label1.Text = "Expriy date";
            // 
            // paymentMethodTypeCombobox
            // 
            paymentMethodTypeCombobox.FormattingEnabled = true;
            paymentMethodTypeCombobox.Location = new Point(165, 49);
            paymentMethodTypeCombobox.Name = "paymentMethodTypeCombobox";
            paymentMethodTypeCombobox.Size = new Size(182, 33);
            paymentMethodTypeCombobox.TabIndex = 1;
            paymentMethodTypeCombobox.SelectedValueChanged += paymentMethodTypeCombobox_SelectedValueChanged;
            // 
            // emailOrCardNumberLbl
            // 
            emailOrCardNumberLbl.AutoSize = true;
            emailOrCardNumberLbl.Location = new Point(43, 129);
            emailOrCardNumberLbl.Name = "emailOrCardNumberLbl";
            emailOrCardNumberLbl.Size = new Size(119, 25);
            emailOrCardNumberLbl.TabIndex = 0;
            emailOrCardNumberLbl.Text = "Card Number";
            // 
            // cancelBtn
            // 
            cancelBtn.Location = new Point(277, 424);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(112, 34);
            cancelBtn.TabIndex = 9;
            cancelBtn.Text = "Cancel";
            cancelBtn.UseVisualStyleBackColor = true;
            cancelBtn.Click += cancelBtn_Click;
            // 
            // AddPaymentMethodView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "AddPaymentMethodView";
            Size = new Size(488, 519);
            Load += AddPaymentMethodView_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            cardInfoPanel.ResumeLayout(false);
            cardInfoPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox paymentMethodTypeCombobox;
        private Label emailOrCardNumberLbl;
        private Panel cardInfoPanel;
        private TextBox cardCVVTxtBox;
        private Label label3;
        private TextBox cardEXPYTxtBox;
        private TextBox cardEXPMTxtBox;
        private Label label2;
        private Label label1;
        private Button saveBtn;
        private Label label4;
        private TextBox cardNumberPayPalEmailTxtBox;
        private Button cancelBtn;
    }
}
