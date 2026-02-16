using Business.Repositories;
using Business.Services;
using Data.Context;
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
    public partial class LoginView : UserControl, INavigatable
    {
        public LoginView(AppDbContext context)
        {
            InitializeComponent();

            // initialize dependencies
            _context = context;
            _accountService = new AccountService(_context, true);
            _accountRepository = new AccountRepository(_context, AppDbContext.AppContextLoggerFactory.CreateLogger<AccountRepository>());
        }

        private readonly AppDbContext _context;
        private readonly AccountService _accountService;
        private readonly AccountRepository _accountRepository;

        public event Action<UserControl>? NavigationRequested;
        private bool isAdminLogin = false;

        private void LoginView_Load(object sender, EventArgs e)
        {
            // clear all feilds
            loginViewUsernamTxtbox.Clear();
            loginViewPasswordTxtbox.Clear();

            // clear error label
            label4.Text = "";
            label4.Visible = false;
        }

        private void loginViewRegisterLnkdLbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationRequested?.Invoke(new RegisterCustomerView(_context));
        }

        private void loginViewLoginBtn_Click(object sender, EventArgs e)
        {
            // check that fields are not empty
            if (string.IsNullOrWhiteSpace(loginViewUsernamTxtbox.Text) || string.IsNullOrWhiteSpace(loginViewPasswordTxtbox.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            EmailLoginCreds emailLoginCreds;
            UsernameLoginCreds usernameLoginCreds;

            emailLoginCreds = new EmailLoginCreds
            {
                Email = loginViewUsernamTxtbox.Text.Trim(),
                Password = loginViewPasswordTxtbox.Text.Trim()
            };

            usernameLoginCreds = new UsernameLoginCreds
            {
                Username = loginViewUsernamTxtbox.Text.Trim(),
                Password = loginViewPasswordTxtbox.Text.Trim()
            };

            if (loginViewUsernamTxtbox.Text.Contains("@")) // login with email
            {

                if (!isAdminLogin && _accountService.LoginCustomerAccount(emailLoginCreds) != AccountLoginStatus.Success)
                {
                    label4.Text = "Invalid Email or password.";
                    label4.Visible = true;
                }
                else if(isAdminLogin && _accountService.LoginAdminAccount(emailLoginCreds) != AccountLoginStatus.Success)
                {
                    label4.Text = "Invalid Email or password.";
                    label4.Visible = true;
                }
                else
                {
                    LoginClientDetails.LoginCustomerId = _accountRepository.GetWithEmail(emailLoginCreds.Email)?.Id ?? 0;
                    // successful login
                    //MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    NavigationRequested?.Invoke(new HomeView(_context));
                }
            }
            else // login with username
            {
                if (!isAdminLogin && _accountService.LoginCustomerAccount(usernameLoginCreds) != AccountLoginStatus.Success)
                {
                    label4.Text = "Invalid username or password.";
                    label4.Visible = true;
                }
                else if(isAdminLogin && _accountService.LoginAdminAccount(usernameLoginCreds) != AccountLoginStatus.Success)
                {
                    label4.Text = "Invalid username or password.";
                    label4.Visible = true;
                }
                else
                {
                    LoginClientDetails.LoginCustomerId = _accountRepository.GetWithUsername(usernameLoginCreds.Username)?.Id ?? 0;
                    NavigationRequested?.Invoke(new HomeView(_context));
                    // successful login
                    //MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void loginViewUsernamTxtbox_TextChanged(object sender, EventArgs e)
        {
            label4.Visible = false;
        }

        private void loginViewPasswordTxtbox_TextChanged(object sender, EventArgs e)
        {
            label4.Visible = false;
        }

        private void loginAsAdminCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (loginAsAdminCheckBox.Checked == true)
                isAdminLogin = true;
            else
                isAdminLogin = false;
        }
    }
}
