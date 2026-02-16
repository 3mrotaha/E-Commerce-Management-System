using Business.Repositories;
using Business.Services;
using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class RegisterCustomerView : UserControl, INavigatable
    {
        public RegisterCustomerView(AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            _accountRepository = new AccountRepository(context, AppDbContext.AppContextLoggerFactory.CreateLogger<AccountRepository>());
            _customerRepository = new CustomerRepository(context, AppDbContext.AppContextLoggerFactory.CreateLogger<CustomerRepository>());
            _accountService = new AccountService(context, true);
        }

        private readonly AccountRepository _accountRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly AccountService _accountService;
        private readonly AppDbContext _context;

        public event Action<UserControl>? NavigationRequested;

        private void emailTxtBox_TextChanged(object sender, EventArgs e)
        {
            if (emailTxtBox.Text.Contains("@") && emailTxtBox.Text.Contains("."))
            {
                emailTxtBox.BackColor = Color.LightGreen;
                emailErrorLbl.Visible = false;
            }
            else
            {
                emailTxtBox.BackColor = Color.LightCoral;
                emailErrorLbl.Text = "Invalid email format.";
                emailErrorLbl.Visible = true;
            }
        }

        private void emailTxtBox_Validating(object sender, CancelEventArgs e)
        {
            // Simple email validation
            if (_accountRepository.GetWithEmail(emailTxtBox.Text) != null)
            {
                // email already exists
                emailTxtBox.BackColor = Color.LightCoral;
                emailErrorLbl.Visible = true;
                emailErrorLbl.Text = "Email already registered.";

                // disable the register button
                registerBtn.Enabled = false;
            }
            else
            {
                emailTxtBox.BackColor = Color.LightGreen;
                emailErrorLbl.Visible = false;

                // enable the register button
                registerBtn.Enabled = true;
            }
        }

        private void registerBtn_Click(object sender, EventArgs e)
        {
            if (registerBtn.Enabled)
            {
                // check that all fields are filled
                if (string.IsNullOrWhiteSpace(FnameTxtBox.Text) ||
                    string.IsNullOrWhiteSpace(lNameTxtBox.Text) ||
                    string.IsNullOrWhiteSpace(emailTxtBox.Text) ||
                    string.IsNullOrWhiteSpace(usernameTxtBox.Text) ||
                    string.IsNullOrWhiteSpace(passwordTxtBox.Text))
                {
                    MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    // register the data
                    var customerReq = new RegisterAccountRequest
                    {
                        FName = FnameTxtBox.Text.Trim(),
                        LName = lNameTxtBox.Text.Trim(),
                        Email = emailTxtBox.Text.Trim(),
                        Phone = phoneTxtBox.Text.Trim(),
                        BirthDate = dateTimePicker1.Value,
                        Username = usernameTxtBox.Text.Trim(),
                        Password = passwordTxtBox.Text.Trim(),
                    };

                    var result = _accountService.RegisterNewAccount(customerReq);

                    if (result != AccountRegisterationStatus.Success)
                    {
                        MessageBox.Show("An account with this email or username already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        // move to login view
                        NavigationRequested?.Invoke(new LoginView(_context));
                    }
                }
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void RegisterCustomerView_Load(object sender, EventArgs e)
        {
            // change the datetime picker format to only show date in (dd/MM/yyyy) format
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            dateTimePicker1.MaxDate = DateTime.Now;
            dateTimePicker1.Value = DateTime.Now.Date;

            // clear error labels
            emailErrorLbl.Visible = false;
            emailErrorLbl.Text = "";

            // clear username error label
            usernameErrorLbl.Visible = false;
            usernameErrorLbl.Text = "";

            // clear all fields
            FnameTxtBox.Clear();
            lNameTxtBox.Clear();
            emailTxtBox.Clear();
            phoneTxtBox.Clear();
            usernameTxtBox.Clear();
            passwordTxtBox.Clear();
        }
    }
}
