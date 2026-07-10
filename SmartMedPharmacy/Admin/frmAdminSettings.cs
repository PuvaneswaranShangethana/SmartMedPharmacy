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

namespace SmartMedPharmacy.Admin
{
    public partial class frmAdminSettings : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int adminId = 1;

        public frmAdminSettings()
        {
            InitializeComponent();
        }

        private void frmAdminSettings_Load(object sender, EventArgs e)
        {
            txtAdminID.ReadOnly = true;

            txtCurrentPassword.UseSystemPasswordChar = true;
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            LoadAdminProfile();
        }

        private void LoadAdminProfile()
        {
            try
            {
                string query = @"
                    SELECT AdminID, FullName, Username, Email, Phone
                    FROM Admin
                    WHERE AdminID = @AdminID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AdminID", adminId);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return;

                        txtAdminID.Text = reader["AdminID"].ToString();
                        txtFullName.Text = reader["FullName"].ToString();
                        txtUsername.Text = reader["Username"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtPhone.Text = reader["Phone"].ToString();

                        lblAdminRole.Text = "Role: Admin";
                        lblAccountStatus.Text = "Account Status: Active";
                        lblLastLogin.Text = "Last Login: -";
                        lblCreatedDate.Text = "Created Date: -";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (!ValidateProfile()) return;

            try
            {
                string query = @"
                    UPDATE Admin SET
                        FullName = @FullName,
                        Username = @Username,
                        Email = @Email,
                        Phone = @Phone
                    WHERE AdminID = @AdminID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AdminID", adminId);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Admin profile updated successfully.");
                LoadAdminProfile();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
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
                    UPDATE Admin
                    SET Password = @Password
                    WHERE AdminID = @AdminID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AdminID", adminId);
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
                FROM Admin
                WHERE AdminID = @AdminID
                AND Password = @Password";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@AdminID", adminId);
                cmd.Parameters.AddWithValue("@Password", txtCurrentPassword.Text.Trim());

                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private bool ValidateProfile()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                ShowWarning("Please fill all profile details.");
                return false;
            }

            return true;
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
            LoadAdminProfile();
            ClearPasswordFields();
        }

        private void ClearPasswordFields()
        {
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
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
