namespace UI
{
    partial class RegisterCustomerView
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
            FnameTxtBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            lNameTxtBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            emailTxtBox = new TextBox();
            phoneTxtBox = new TextBox();
            usernameTxtBox = new TextBox();
            passwordTxtBox = new TextBox();
            registerBtn = new Button();
            emailErrorLbl = new Label();
            usernameErrorLbl = new Label();
            dateTimePicker1 = new DateTimePicker();
            label8 = new Label();
            SuspendLayout();
            // 
            // FnameTxtBox
            // 
            FnameTxtBox.Location = new Point(269, 171);
            FnameTxtBox.Name = "FnameTxtBox";
            FnameTxtBox.Size = new Size(212, 31);
            FnameTxtBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(269, 143);
            label1.Name = "label1";
            label1.Size = new Size(105, 25);
            label1.TabIndex = 1;
            label1.Text = "First Name*";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(584, 143);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 2;
            label2.Text = "Last Name*";
            // 
            // lNameTxtBox
            // 
            lNameTxtBox.Location = new Point(584, 171);
            lNameTxtBox.Name = "lNameTxtBox";
            lNameTxtBox.Size = new Size(212, 31);
            lNameTxtBox.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(269, 241);
            label3.Name = "label3";
            label3.Size = new Size(62, 25);
            label3.TabIndex = 4;
            label3.Text = "Email*";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(269, 318);
            label4.Name = "label4";
            label4.Size = new Size(70, 25);
            label4.TabIndex = 5;
            label4.Text = "Phone*";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(269, 395);
            label5.Name = "label5";
            label5.Size = new Size(91, 25);
            label5.TabIndex = 6;
            label5.Text = "Birthdate*";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(269, 479);
            label6.Name = "label6";
            label6.Size = new Size(99, 25);
            label6.TabIndex = 7;
            label6.Text = "Username*";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(269, 564);
            label7.Name = "label7";
            label7.Size = new Size(95, 25);
            label7.TabIndex = 8;
            label7.Text = "Password*";
            // 
            // emailTxtBox
            // 
            emailTxtBox.Location = new Point(269, 269);
            emailTxtBox.Name = "emailTxtBox";
            emailTxtBox.Size = new Size(527, 31);
            emailTxtBox.TabIndex = 9;
            emailTxtBox.TextChanged += emailTxtBox_TextChanged;
            emailTxtBox.Validating += emailTxtBox_Validating;
            // 
            // phoneTxtBox
            // 
            phoneTxtBox.Location = new Point(269, 346);
            phoneTxtBox.Name = "phoneTxtBox";
            phoneTxtBox.Size = new Size(527, 31);
            phoneTxtBox.TabIndex = 10;
            // 
            // usernameTxtBox
            // 
            usernameTxtBox.Location = new Point(269, 507);
            usernameTxtBox.Name = "usernameTxtBox";
            usernameTxtBox.Size = new Size(527, 31);
            usernameTxtBox.TabIndex = 17;
            // 
            // passwordTxtBox
            // 
            passwordTxtBox.Location = new Point(269, 592);
            passwordTxtBox.Name = "passwordTxtBox";
            passwordTxtBox.Size = new Size(527, 31);
            passwordTxtBox.TabIndex = 18;
            // 
            // registerBtn
            // 
            registerBtn.Location = new Point(451, 674);
            registerBtn.Name = "registerBtn";
            registerBtn.Size = new Size(112, 34);
            registerBtn.TabIndex = 22;
            registerBtn.Text = "Register";
            registerBtn.UseVisualStyleBackColor = true;
            registerBtn.Click += registerBtn_Click;
            // 
            // emailErrorLbl
            // 
            emailErrorLbl.AutoSize = true;
            emailErrorLbl.Location = new Point(469, 241);
            emailErrorLbl.Name = "emailErrorLbl";
            emailErrorLbl.Size = new Size(115, 25);
            emailErrorLbl.TabIndex = 23;
            emailErrorLbl.Text = "emailErrorLbl";
            // 
            // usernameErrorLbl
            // 
            usernameErrorLbl.AutoSize = true;
            usernameErrorLbl.Location = new Point(465, 479);
            usernameErrorLbl.Name = "usernameErrorLbl";
            usernameErrorLbl.Size = new Size(150, 25);
            usernameErrorLbl.TabIndex = 24;
            usernameErrorLbl.Text = "usernameErrorLbl";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "";
            dateTimePicker1.Location = new Point(269, 423);
            dateTimePicker1.MaxDate = new DateTime(2026, 1, 28, 20, 46, 35, 0);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(300, 31);
            dateTimePicker1.TabIndex = 25;
            dateTimePicker1.Value = new DateTime(2026, 1, 28, 0, 0, 0, 0);
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(396, 52);
            label8.Name = "label8";
            label8.Size = new Size(274, 45);
            label8.TabIndex = 26;
            label8.Text = "Register Account";
            // 
            // RegisterCustomerView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label8);
            Controls.Add(dateTimePicker1);
            Controls.Add(usernameErrorLbl);
            Controls.Add(emailErrorLbl);
            Controls.Add(registerBtn);
            Controls.Add(passwordTxtBox);
            Controls.Add(usernameTxtBox);
            Controls.Add(phoneTxtBox);
            Controls.Add(emailTxtBox);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lNameTxtBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(FnameTxtBox);
            Name = "RegisterCustomerView";
            Size = new Size(1138, 871);
            Load += RegisterCustomerView_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private TextBox FnameTxtBox;
        private TextBox lNameTxtBox;
        private TextBox emailTxtBox;
        private TextBox phoneTxtBox;
        private TextBox usernameTxtBox;
        private TextBox passwordTxtBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button registerBtn;
        private Label emailErrorLbl;
        private Label usernameErrorLbl;
        private DateTimePicker dateTimePicker1;
        private Label label8;
    }
}
