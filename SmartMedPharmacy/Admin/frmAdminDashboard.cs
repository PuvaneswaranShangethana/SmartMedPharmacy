using SmartMedPharmacy.Customer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMedPharmacy.Admin
{
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
        }

        private void frmAdminDashboard_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frmDasboardAdmin());
            btnDashboard.Click += btnDashboard_Click;
            btnManageMedicine.Click += btnManageMedicine_Click;
            btnManageCustomer.Click += btnManageCustomer_Click;
            btnManageOrders.Click += btnManageOrders_Click;
            btnPrescriptionVerification.Click += btnPrescriptionVerification_Click;
            btnReports.Click += btnReports_Click;
            btnLowStockAlerts.Click += btnLowStockAlerts_Click;
            btnExpiryAlerts.Click += btnExpiryAlerts_Click;
            btnSettings.Click += btnSettings_Click;
            btnAbout.Click += btnAbout_Click;

            btnDashboard.PerformClick();
        }

        private void OpenChildForm(Form childForm)
        {
            pnlMainContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlMainContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void NavItems(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn == null) return;

            lblPageTitle.Text = btn.Text.Trim();

            foreach (Control control in pnlSidebar.Controls)
            {
                if (control is Button menuButton)
                {
                    if (menuButton == btnLogout)
                    {
                        menuButton.BackColor = Color.FromArgb(220, 53, 69); 
                        menuButton.ForeColor = Color.White;
                    }
                    else
                    {
                        menuButton.BackColor = Color.FromArgb(33, 99, 207); 
                        menuButton.ForeColor = Color.White;
                    }
                }
            }

            btn.BackColor = Color.FromArgb(0, 122, 204); 
            btn.ForeColor = Color.White;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDasboardAdmin());
        }

        private void btnManageMedicine_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManageMedicine());
        }

        private void btnManageCustomer_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManageCustomer());
        }

        private void btnManageOrders_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManageOrders());
        }

        private void btnPrescriptionVerification_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmPrescriptionVerification());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmReports());
        }

        private void btnLowStockAlerts_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLowStockAlerts());
        }

        private void btnExpiryAlerts_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmExpiryAlerts());
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmAdminSettings());
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmAboutSystem());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            new frmLogin().Show();
            Close();
        }

        
    }
}
