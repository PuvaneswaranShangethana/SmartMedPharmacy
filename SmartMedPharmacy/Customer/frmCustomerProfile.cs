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
    public partial class frmCustomerProfile : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;

        public frmCustomerProfile()
        {
            InitializeComponent();
        }

        private void frmCustomerProfile_Load(object sender, EventArgs e)
        {
            LoadGender();
            LoadProfile();
            LoadOrderSummary();
            LoadRecentActivity();

            txtCustomerID.ReadOnly = true;
        }

        private void LoadGender()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.Items.Add("Other");
        }

        private void LoadProfile()
        {
            try
            {
                string query = @"
                    SELECT
                        CustomerID,
                        FullName,
                        Email,
                        Phone,
                        Address,
                        Username,
                        Gender,
                        RegisterDate,
                        AccountStatus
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

                        txtCustomerID.Text = reader["CustomerID"].ToString();
                        txtFullName.Text = reader["FullName"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtPhone.Text = reader["Phone"].ToString();
                        txtAddress.Text = reader["Address"].ToString();
                        txtUsername.Text = reader["Username"].ToString();
                        cmbGender.Text = reader["Gender"].ToString();

                        lblCustomerRole.Text = "Role: Customer";
                        lblAccountStatus.Text = "Account Status: " + reader["AccountStatus"];
                        lblRegisteredDate.Text = "Registered Date: " +
                            Convert.ToDateTime(reader["RegisterDate"]).ToString("yyyy-MM-dd");

                        lblLastLogin.Text = "Last Login: -";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoadOrderSummary()
        {
            lblTotalOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID");

            lblPendingOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Pending'");

            lblDeliveredOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Delivered'");

            lblTotalSpent.Text = GetValue(
                "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Delivered'");
        }

        private void LoadRecentActivity()
        {
            lblLastOrder.Text = "Last Order: " + GetValue(
                "SELECT ISNULL(CONVERT(VARCHAR, MAX(OrderDate), 23), '-') FROM Orders WHERE CustomerID = @CustomerID");

            lblLastPrescriptionUpload.Text = "Last Prescription Upload: " + GetValue(
                "SELECT ISNULL(CONVERT(VARCHAR, MAX(UploadDate), 23), '-') FROM Prescription WHERE CustomerID = @CustomerID");

            lblLastProfileUpdate.Text = "Last Profile Update: -";
        }

        private string GetValue(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    con.Open();

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return "0";

                    decimal number;
                    if (decimal.TryParse(result.ToString(), out number))
                        return number.ToString("0.00");

                    return result.ToString();
                }
            }
            catch
            {
                return "0";
            }
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (!ValidateProfile()) return;

            try
            {
                string query = @"
                    UPDATE Customer SET
                        FullName = @FullName,
                        Email = @Email,
                        Phone = @Phone,
                        Address = @Address,
                        Username = @Username,
                        Gender = @Gender
                    WHERE CustomerID = @CustomerID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Profile updated successfully.");
                LoadProfile();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private bool ValidateProfile()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text) ||
            string.IsNullOrWhiteSpace(txtPhone.Text) ||
            string.IsNullOrWhiteSpace(txtUsername.Text) ||
            string.IsNullOrWhiteSpace(cmbGender.Text))
                {
                    ShowWarning("Please fill all required fields.");
                    return false;
                }

                if (!txtPhone.Text.All(char.IsDigit))
                {
                    ShowWarning("Phone number must contain numbers only.");
                    txtPhone.Focus();
                    return false;
                }

                if (txtPhone.Text.Length != 10)
                {
                    ShowWarning("Phone number must be 10 digits.");
                    txtPhone.Focus();
                    return false;
                }

                if (!txtPhone.Text.StartsWith("0"))
                {
                    ShowWarning("Phone number must start with 0.");
                    txtPhone.Focus();
                    return false;
                }

                if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
                {
                    ShowWarning("Please enter a valid email address.");
                    txtEmail.Focus();
                    return false;
                }

                return true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void btnBackDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            new frmCustomerSettings().Show();
        }

        private void pnlMainContent_Paint(object sender, PaintEventArgs e)
        {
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
