using Business.Services;
using Data.Context;
using Data.Repositories;
using Microsoft.Extensions.Logging;

namespace UI
{
    public partial class Form1 : Form
    {        
        private readonly AppDbContext _context;
        public Form1(AppDbContext context)
        {
            _context = context;
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            var startView = new StartupView(_context, panelMain);
            startView.Dock = DockStyle.Fill;
            panelMain.Controls.Add(startView);
        }        
    }
}
