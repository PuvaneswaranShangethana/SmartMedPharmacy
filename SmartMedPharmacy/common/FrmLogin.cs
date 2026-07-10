using SmartMedPharmacy.Admin;
using SmartMedPharmacy.Customer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMedPharmacy
{
    public partial class frmLogin : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new[] { "Admin", "Customer" });
            cmbRole.SelectedIndex = 0;

            txtPassword.UseSystemPasswordChar = true;
        }
        
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            if (!IsValidLogin())
            {
                MessageBox.Show(
                    "Invalid username, password, or role.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (cmbRole.Text == "Admin")
                new frmAdminDashboard().Show();
            else
                new frmCustomerDashboard().Show();

            Hide();
        }

        private bool IsValidLogin()
        {
            string query;

            if (cmbRole.Text == "Admin")
            {
                query = @"
                    SELECT COUNT(*)
                    FROM Admin
                    WHERE Username = @Username
                    AND Password = @Password";
            }
            else
            {
                query = @"
                    SELECT COUNT(*)
                    FROM Customer
                    WHERE Username = @Username
                    AND Password = @Password
                    AND AccountStatus = 'Active'";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }


        private void btnEye_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new frmCustomerRegister().Show();
            Hide();
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new frmForgotPassword().Show();
            Hide();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            frmAboutSystem about = new frmAboutSystem();
            about.ShowDialog();
        }
    }
}
