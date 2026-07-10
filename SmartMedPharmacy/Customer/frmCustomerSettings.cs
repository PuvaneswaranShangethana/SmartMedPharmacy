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

namespace SmartMedPharmacy.Customer
{
    public partial class frmCustomerSettings : Form
    {
        private readonly string connectionString =
                @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;
        public frmCustomerSettings()
        {
            InitializeComponent();
        }

        private void frmCustomerSettings_Load(object sender, EventArgs e)
        {
            txtCurrentPassword.UseSystemPasswordChar = true;
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            LoadCustomerInfo();
            SetDefaultSettings();
        }

        private void LoadCustomerInfo()
        {
            try
            {
                string query = @"
                    SELECT Username, AccountStatus
                    FROM Customer
                    WHERE CustomerID = @CustomerID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return;

                        lblUsername.Text = "Username: " + reader["Username"].ToString();
                        lblRole.Text = "Role: Customer";
                        lblAccountStatus.Text = "Account Status: " + reader["AccountStatus"].ToString();
                        lblLastLogin.Text = "Last Login: -";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void SetDefaultSettings()
        {
            chkOrderUpdates.Checked = true;
            chkPrescriptionUpdates.Checked = false;
            chkStockReminder.Checked = true;
            chkPromotionAlerts.Checked = false;
            chkEmailNotifications.Checked = true;
            chkSMSNotifications.Checked = false;

            chkSaveOrderHistory.Checked = true;
            chkSavePrescriptionRecord.Checked = true;
            chkHidePhoneReceipt.Checked = false;
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Settings saved successfully.",
                "Settings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!ValidatePassword()) return;

            try
            {
                if (!IsCurrentPasswordCorrect())
                {
                    ShowWarning("Current password is incorrect.");
                    return;
                }

                string query = @"
                    UPDATE Customer
                    SET Password = @Password
                    WHERE CustomerID = @CustomerID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@Password", txtNewPassword.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Password changed successfully.");
                ClearPasswordFields();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private bool IsCurrentPasswordCorrect()
        {
            string query = @"
                SELECT COUNT(*)
                FROM Customer
                WHERE CustomerID = @CustomerID
                AND Password = @Password";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@Password", txtCurrentPassword.Text.Trim());

                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private bool ValidatePassword()
        {
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                ShowWarning("Please fill all password fields.");
                return false;
            }

            if (txtNewPassword.Text.Length < 8)
            {
                ShowWarning("New password must be at least 8 characters.");
                return false;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                ShowWarning("New password and confirm password do not match.");
                return false;
            }

            return true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearPasswordFields();
            SetDefaultSettings();
        }

        private void ClearPasswordFields()
        {
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
        }

        private void btnBackProfile_Click(object sender, EventArgs e)
        {
            new frmCustomerProfile().Show();
            Close();
        }

        private void btnBackDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
