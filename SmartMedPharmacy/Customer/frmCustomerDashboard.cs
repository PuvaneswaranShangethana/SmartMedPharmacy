using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMedPharmacy.Customer
{
    public partial class frmCustomerDashboard : Form
    {
        public frmCustomerDashboard()
        {
            InitializeComponent();
        }

        private void frmCustomerDashboard_Load_1(object sender, EventArgs e)
        {
            btnDashboard.Click += btnDashboard_Click_1;
            btnSearchMedicine.Click += btnSearchMedicine_Click_1;
            btnMedicineDetails.Click += btnMedicineDetails_Click_1;
            btnCart.Click += btnCart_Click_1;
            btnPlaceOrder.Click += btnPlaceOrder_Click_1;
            btnTrackOrders.Click += btnTrackOrders_Click_1;
            btnOrderHistory.Click += btnOrderHistory_Click_1;
            btnPrescriptionUpload.Click += btnPrescriptionUpload_Click_1;
            btnProfile.Click += btnProfile_Click_1;
            btnSettings.Click += btnSettings_Click_1;
            btnAbout.Click += btnAbout_Click;
            btnLogout.Click += btnLogout_Click_1;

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

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmDashboardCustomer());
        }

        private void btnSearchMedicine_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmSearchMedicine());
        }

        private void btnMedicineDetails_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmMedicineDetails());
        }

        private void btnCart_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmCart());
        }

        private void btnPlaceOrder_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmPlaceOrder());
        }

        private void btnTrackOrders_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmTrackOrders());
        }

        private void btnOrderHistory_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmOrderHistory());
        }

        private void btnPrescriptionUpload_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmPrescriptionUpload());
        }

        private void btnProfile_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmCustomerProfile());
        }

        private void btnSettings_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmCustomerSettings());
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmAboutSystem());
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            new frmLogin().Show();
            Close();
        }

        
    }
}
