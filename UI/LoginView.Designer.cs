namespace UI
{
    partial class LoginView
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
            loginViewLoginBtn = new Button();
            label3 = new Label();
            label2 = new Label();
            loginViewRegisterLnkdLbl = new LinkLabel();
            label1 = new Label();
            loginViewPasswordTxtbox = new TextBox();
            loginViewUsernamTxtbox = new TextBox();
            label4 = new Label();
            loginAsAdminCheckBox = new CheckBox();
            SuspendLayout();
            // 
            // loginViewLoginBtn
            // 
            loginViewLoginBtn.Location = new Point(428, 588);
            loginViewLoginBtn.Name = "loginViewLoginBtn";
            loginViewLoginBtn.Size = new Size(275, 34);
            loginViewLoginBtn.TabIndex = 19;
            loginViewLoginBtn.Text = "Login";
            loginViewLoginBtn.UseVisualStyleBackColor = true;
            loginViewLoginBtn.Click += loginViewLoginBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(508, 215);
            label3.Name = "label3";
            label3.Size = new Size(104, 45);
            label3.TabIndex = 18;
            label3.Text = "Login";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(396, 378);
            label2.Name = "label2";
            label2.Size = new Size(87, 25);
            label2.TabIndex = 17;
            label2.Text = "Password";
            // 
            // loginViewRegisterLnkdLbl
            // 
            loginViewRegisterLnkdLbl.AutoSize = true;
            loginViewRegisterLnkdLbl.LinkVisited = true;
            loginViewRegisterLnkdLbl.Location = new Point(428, 546);
            loginViewRegisterLnkdLbl.Name = "loginViewRegisterLnkdLbl";
            loginViewRegisterLnkdLbl.Size = new Size(110, 25);
            loginViewRegisterLnkdLbl.TabIndex = 16;
            loginViewRegisterLnkdLbl.TabStop = true;
            loginViewRegisterLnkdLbl.Text = "Create New?";
            loginViewRegisterLnkdLbl.LinkClicked += loginViewRegisterLnkdLbl_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(396, 318);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 15;
            label1.Text = "Username";
            // 
            // loginViewPasswordTxtbox
            // 
            loginViewPasswordTxtbox.Location = new Point(508, 378);
            loginViewPasswordTxtbox.Name = "loginViewPasswordTxtbox";
            loginViewPasswordTxtbox.PasswordChar = '*';
            loginViewPasswordTxtbox.Size = new Size(195, 31);
            loginViewPasswordTxtbox.TabIndex = 14;
            loginViewPasswordTxtbox.Text = "12345678";
            loginViewPasswordTxtbox.TextChanged += loginViewPasswordTxtbox_TextChanged;
            // 
            // loginViewUsernamTxtbox
            // 
            loginViewUsernamTxtbox.Location = new Point(508, 318);
            loginViewUsernamTxtbox.Name = "loginViewUsernamTxtbox";
            loginViewUsernamTxtbox.Size = new Size(195, 31);
            loginViewUsernamTxtbox.TabIndex = 13;
            loginViewUsernamTxtbox.Text = "3mrotaha";
            loginViewUsernamTxtbox.TextChanged += loginViewUsernamTxtbox_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Crimson;
            label4.Location = new Point(508, 421);
            label4.Name = "label4";
            label4.Size = new Size(59, 25);
            label4.TabIndex = 20;
            label4.Text = "label4";
            label4.Click += label4_Click;
            // 
            // loginAsAdminCheckBox
            // 
            loginAsAdminCheckBox.AutoSize = true;
            loginAsAdminCheckBox.Location = new Point(428, 491);
            loginAsAdminCheckBox.Name = "loginAsAdminCheckBox";
            loginAsAdminCheckBox.Size = new Size(162, 29);
            loginAsAdminCheckBox.TabIndex = 21;
            loginAsAdminCheckBox.Text = "Login as Admin";
            loginAsAdminCheckBox.UseVisualStyleBackColor = true;
            loginAsAdminCheckBox.CheckedChanged += loginAsAdminCheckBox_CheckedChanged;
            // 
            // LoginView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(loginAsAdminCheckBox);
            Controls.Add(label4);
            Controls.Add(loginViewLoginBtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(loginViewRegisterLnkdLbl);
            Controls.Add(label1);
            Controls.Add(loginViewPasswordTxtbox);
            Controls.Add(loginViewUsernamTxtbox);
            Name = "LoginView";
            Size = new Size(1138, 871);
            Load += LoginView_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginViewLoginBtn;
        private Label label3;
        private Label label2;
        private LinkLabel loginViewRegisterLnkdLbl;
        private Label label1;
        private TextBox loginViewPasswordTxtbox;
        private TextBox loginViewUsernamTxtbox;
        private Label label4;
        private CheckBox loginAsAdminCheckBox;
    }
}
