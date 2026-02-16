using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace UI
{
    public partial class ProfileUserControl : UserControl
    {
        private readonly AppDbContext _context;
        private Customer? _currentCustomer;
        private bool _isEditingFooter = false;

        public ProfileUserControl(AppDbContext context, int customerId)
        {
            InitializeComponent();
            _context = context;

            LoadCustomerData(customerId);
            InitializeFilters();
        }

        private void CenterControlInPanel(int childPanelWidth, Panel parentPanel)
        {
            int rightPadding = (parentPanel.Width - childPanelWidth) / 2;
            parentPanel.Padding = new Padding(0, 5, rightPadding, 5);
        }

        private void LoadCustomerData(int customerId)
        {
            _currentCustomer = _context.Accounts.OfType<Customer>()
                    .Include(c => c.Orders)
                    .ThenInclude(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .ThenInclude(c => c.ProductReviews)
                    .Include(c => c.Orders)
                    .ThenInclude(o => o.Invoice)
                        .ThenInclude(i => i.Payments)
                .FirstOrDefault(c => c.Id == customerId);

            if (_currentCustomer == null)
            {
                MessageBox.Show("Customer not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UpdateHeaderPanel();
            UpdateFooterPanel();
        }

        private void InitializeFilters()
        {
            filterComboBox.SelectedIndex = 0;
            UpdateStatistics();
        }

        private void UpdateHeaderPanel()
        {
            if (_currentCustomer == null) return;

            userNameLabel.Text = $"{_currentCustomer.FirstName} {_currentCustomer.LastName}";

            if (_currentCustomer.ProfileImage != null && _currentCustomer.ProfileImage.Length > 0)
            {
                using (var ms = new MemoryStream(_currentCustomer.ProfileImage))
                {
                    profilePictureBox.Image = Image.FromStream(ms);
                }
            }
        }

        private void UpdateFooterPanel()
        {
            if (_currentCustomer == null) return;

            streetTextBox.Text = _currentCustomer.UserAddress?.Street ?? "";
            cityTextBox.Text = _currentCustomer.UserAddress?.City ?? "";
            stateTextBox.Text = _currentCustomer.UserAddress?.State ?? "";
            zipCodeTextBox.Text = _currentCustomer.UserAddress?.ZipCode ?? "";
            phoneTextBox.Text = _currentCustomer.Phone ?? "";
            emailTextBox.Text = _currentCustomer.Email ?? "";
        }

        private void UpdateStatistics()
        {
            if (_currentCustomer == null) return;

            DateTime startDate = GetStartDateFromFilter();

            var filteredOrders = _currentCustomer.Orders?
                .Where(o => o.OrderDate >= startDate)
                .ToList() ?? new List<Order>();

            int ordersCount = filteredOrders.Count;

            var ordersItems = filteredOrders
                .SelectMany(o => o.OrderItems ?? Enumerable.Empty<OrderItem>());

            int productsCount = ordersItems.GroupBy(o => o.ProductId)
                                    .Distinct()
                                    .Count();

            int reviewsCount = _currentCustomer.ProductReviews?
                .Count(r => r.CreatedAt >= startDate) ?? 0;

            decimal totalSpent = filteredOrders
                .Where(o => o.Invoice != null && o.Invoice.Payments != null)
                .Sum(o => o.Invoice!.Payments!.Sum(p => p.paymentValue));

            ordersValueLabel.Text = ordersCount.ToString();
            productsValueLabel.Text = productsCount.ToString();
            reviewsValueLabel.Text = reviewsCount.ToString();
            spentValueLabel.Text = $"${totalSpent:N2}";
        }

        private DateTime GetStartDateFromFilter()
        {
            return filterComboBox.SelectedIndex switch
            {
                0 => DateTime.MinValue,
                1 => DateTime.Now.AddHours(-1),
                2 => DateTime.Now.AddDays(-7),
                3 => DateTime.Now.AddMonths(-1),
                4 => DateTime.Now.AddMonths(-6),
                5 => DateTime.Now.AddYears(-1),
                _ => DateTime.MinValue
            };
        }

        private void EditImageLabel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Select a Profile Picture";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] imageBytes = File.ReadAllBytes(openFileDialog.FileName);

                        if (_currentCustomer != null)
                        {
                            _currentCustomer.ProfileImage = imageBytes;
                            _context.SaveChanges();

                            UpdateHeaderPanel();
                            MessageBox.Show("Profile picture updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error updating profile picture: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void EditNameLabel_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            using (Form nameEditForm = new Form())
            {
                nameEditForm.Text = "Edit Name";
                nameEditForm.Size = new Size(400, 200);
                nameEditForm.StartPosition = FormStartPosition.CenterParent;
                nameEditForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                nameEditForm.MaximizeBox = false;
                nameEditForm.MinimizeBox = false;

                Label firstNameLabel = new Label { Text = "First Name:", Location = new Point(20, 20), AutoSize = true };
                TextBox firstNameTextBox = new TextBox { Location = new Point(20, 45), Size = new Size(340, 30), Text = _currentCustomer.FirstName };

                Label lastNameLabel = new Label { Text = "Last Name:", Location = new Point(20, 80), AutoSize = true };
                TextBox lastNameTextBox = new TextBox { Location = new Point(20, 105), Size = new Size(340, 30), Text = _currentCustomer.LastName };

                Button saveButton = new Button { Text = "Save", Location = new Point(180, 140), Size = new Size(80, 30) };
                Button cancelButton = new Button { Text = "Cancel", Location = new Point(270, 140), Size = new Size(80, 30) };

                saveButton.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) || string.IsNullOrWhiteSpace(lastNameTextBox.Text))
                    {
                        MessageBox.Show("Please fill in both first and last name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _currentCustomer.FirstName = firstNameTextBox.Text.Trim();
                    _currentCustomer.LastName = lastNameTextBox.Text.Trim();
                    _context.SaveChanges();

                    UpdateHeaderPanel();
                    nameEditForm.DialogResult = DialogResult.OK;
                    MessageBox.Show("Name updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                cancelButton.Click += (s, ev) => { nameEditForm.DialogResult = DialogResult.Cancel; };

                nameEditForm.Controls.AddRange(new Control[] { firstNameLabel, firstNameTextBox, lastNameLabel, lastNameTextBox, saveButton, cancelButton });
                nameEditForm.ShowDialog();
            }
        }

        private void FilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStatistics();
        }

        private void EditFooterButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            if (string.IsNullOrWhiteSpace(emailTextBox.Text) || !emailTextBox.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (_currentCustomer.UserAddress == null)
                {
                    _currentCustomer.UserAddress = new Address();
                }

                _currentCustomer.UserAddress.Street = streetTextBox.Text.Trim();
                _currentCustomer.UserAddress.City = cityTextBox.Text.Trim();
                _currentCustomer.UserAddress.State = stateTextBox.Text.Trim();
                _currentCustomer.UserAddress.ZipCode = zipCodeTextBox.Text.Trim();
                _currentCustomer.Phone = phoneTextBox.Text.Trim();
                _currentCustomer.Email = emailTextBox.Text.Trim();

                _context.SaveChanges();

                streetTextBox.ReadOnly = true;
                cityTextBox.ReadOnly = true;
                stateTextBox.ReadOnly = true;
                zipCodeTextBox.ReadOnly = true;
                phoneTextBox.ReadOnly = true;
                emailTextBox.ReadOnly = true;
                editFooterButton.Enabled = false;
                editFooterButton.Visible = false;

                streetTextBox.BackColor = SystemColors.Control;
                cityTextBox.BackColor = SystemColors.Control;
                stateTextBox.BackColor = SystemColors.Control;
                zipCodeTextBox.BackColor = SystemColors.Control;
                phoneTextBox.BackColor = SystemColors.Control;
                emailTextBox.BackColor = SystemColors.Control;

                streetTextBox.BorderStyle = BorderStyle.None;
                cityTextBox.BorderStyle = BorderStyle.None;
                stateTextBox.BorderStyle = BorderStyle.None;
                zipCodeTextBox.BorderStyle = BorderStyle.None;
                phoneTextBox.BorderStyle = BorderStyle.None;
                emailTextBox.BorderStyle = BorderStyle.None;

                MessageBox.Show("Personal information updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating information: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void editInfoLbl_Click(object sender, EventArgs e)
        {
            streetTextBox.ReadOnly = false;
            cityTextBox.ReadOnly = false;
            stateTextBox.ReadOnly = false;
            zipCodeTextBox.ReadOnly = false;
            phoneTextBox.ReadOnly = false;
            emailTextBox.ReadOnly = false;

            streetTextBox.BackColor = Color.White;
            cityTextBox.BackColor = Color.White;
            stateTextBox.BackColor = Color.White;
            zipCodeTextBox.BackColor = Color.White;
            phoneTextBox.BackColor = Color.White;
            emailTextBox.BackColor = Color.White;


            streetTextBox.BorderStyle = BorderStyle.Fixed3D;
            cityTextBox.BorderStyle = BorderStyle.Fixed3D;
            stateTextBox.BorderStyle = BorderStyle.Fixed3D;
            zipCodeTextBox.BorderStyle = BorderStyle.Fixed3D;
            phoneTextBox.BorderStyle = BorderStyle.Fixed3D;
            emailTextBox.BorderStyle = BorderStyle.Fixed3D;

            editFooterButton.Text = "Save Changes";
            editFooterButton.Enabled = true;
            editFooterButton.Visible = true;
        }

        private void contentPanel_SizeChanged(object sender, EventArgs e)
        {
            if (contentPanel != null && statisticsPanel != null)
            {
                int width = ordersPanel.Width + productsPanel.Width + reviewsPanel.Width + spentPanel.Width;
                CenterControlInPanel(width, statisticsPanel);
            }
        }

        private void statisticsPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ProfileUserControl_Load(object sender, EventArgs e)
        {

        }
    }
}
