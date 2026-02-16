using Business.Services;
using Data.Context;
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
    public partial class StartupView : UserControl
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly AppDbContext _context;
        private readonly Panel _mainPanel;

        public StartupView(AppDbContext context, Panel mainPanel)
        {
            _context = context;
            _mainPanel = mainPanel;
            _productRepository = new ProductRepository(context, AppDbContext.AppContextLoggerFactory.CreateLogger<ProductRepository>());
            _categoryRepository = new CategoryRepository(context, AppDbContext.AppContextLoggerFactory.CreateLogger<CategoryRepository>());
            InitializeComponent();
        }

        public void LoadView(UserControl view)
        {
            panelMain.Controls.Clear();
            view.Dock = DockStyle.Fill;

            if (view is INavigatable navigatableView)
            {
                navigatableView.NavigationRequested += LoadView;
            }

            panelMain.Controls.Add(view);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadView(new LoginView(_context));
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void mainViewCategoriesList_SelectedValueChanged(object sender, EventArgs e)
        {
            // view all products of the selected category in the flow layout panel
            var selectedCategory = mainViewCategoriesList?.SelectedItem?.ToString();
            if (selectedCategory != null)
            {
                var products = _productRepository.GetAll(p => p.Category != null && p.Category.Name == selectedCategory);
                flowLayoutPanel1.Controls.Clear();
                foreach (var product in products)
                {
                    ProductCardView productCard = new ProductCardView(_context, this, _mainPanel);
                    productCard.SetProductData(product.ProductId, product.ProductImage, product.Name, product.Price, product.StockQuantity);
                    flowLayoutPanel1.Controls.Add(productCard);
                }
            }
        }

        private void StartupView_Load(object sender, EventArgs e)
        {
            // load all categories into the list box
            mainViewCategoriesList.Items.Clear();
            var categories = _categoryRepository.GetAll().Select(c => c.Name).ToArray();
            mainViewCategoriesList.Items.AddRange(categories);

            // select the first category by default
            if (mainViewCategoriesList.Items.Count > 0)
            {
                mainViewCategoriesList.SelectedIndex = 0;
            }

            // view all products of the first category in the flow layout panel
            var selectedCategory = mainViewCategoriesList?.SelectedItem?.ToString();
            if (selectedCategory != null)
            {
                var products = _productRepository.GetAll(p => p.Category != null && p.Category.Name == selectedCategory);
                flowLayoutPanel1.Controls.Clear();
                foreach (var product in products)
                {
                    ProductCardView productCard = new ProductCardView(_context, this, _mainPanel);
                    productCard.SetProductData(product.ProductId, product.ProductImage, product.Name, product.Price, product.StockQuantity);
                    flowLayoutPanel1.Controls.Add(productCard);
                }
            }
        }

        private void flowLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
