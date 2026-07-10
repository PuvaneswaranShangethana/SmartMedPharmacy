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
    public partial class frmManageCustomer : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        public frmManageCustomer()
        {
            InitializeComponent();
        }

        private void frmManageCustomer_Load(object sender, EventArgs e)
        {
            LoadAccountStatus();
            LoadCustomers();
            ClearFields();
        }

        private void LoadAccountStatus()
        {
            cmbAccountStatus.Items.Clear();
            cmbSearchAccountStatus.Items.Clear();

            cmbAccountStatus.Items.Add("Active");
            cmbAccountStatus.Items.Add("Blocked");

            cmbSearchAccountStatus.Items.Add("All");
            cmbSearchAccountStatus.Items.Add("Active");
            cmbSearchAccountStatus.Items.Add("Blocked");

            cmbAccountStatus.SelectedIndex = 0;
            cmbSearchAccountStatus.SelectedIndex = 0;
        }

        private void LoadCustomers()
        {
            string query = @"
                SELECT
                    CustomerID,
                    FullName,
                    Email,
                    Phone,
                    Address,
                    Username,
                    AccountStatus,
                    RegisterDate
                FROM Customer
                ORDER BY CustomerID ASC";

            LoadGrid(query);
        }

        private void LoadGrid(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgvCustomerList.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                ShowWarning("Please select a customer to update.");
                return;
            }

            if (!ValidateFields()) return;

            try
            {
                string query = @"
                    UPDATE Customer SET
                        FullName = @FullName,
                        Email = @Email,
                        Phone = @Phone,
                        Address = @Address,
                        Username = @Username,
                        AccountStatus = @AccountStatus,
                        RegisterDate = @RegisterDate
                    WHERE CustomerID = @CustomerID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddCustomerParameters(cmd);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer updated successfully.");
                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnBlockCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                ShowWarning("Please select a customer to block.");
                return;
            }

            try
            {
                string query = @"
                    UPDATE Customer
                    SET AccountStatus = 'Blocked'
                    WHERE CustomerID = @CustomerID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer blocked successfully.");
                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnViewCustomerOrders_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                ShowWarning("Please select a customer first.");
                return;
            }

            string message = "Selected Customer ID: " + txtCustomerID.Text +
                             "\nUse this ID to view customer orders.";

            MessageBox.Show(message, "Customer Orders");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchCustomer.Text.Trim();

            string query = @"
                SELECT
                    CustomerID,
                    FullName,
                    Email,
                    Phone,
                    Address,
                    Username,
                    AccountStatus,
                    RegisterDate
                FROM Customer
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (FullName LIKE '%" + keyword + "%' " +
                         "OR Email LIKE '%" + keyword + "%' " +
                         "OR Phone LIKE '%" + keyword + "%')";
            }

            if (cmbSearchAccountStatus.Text != "All")
            {
                query += " AND AccountStatus = '" + cmbSearchAccountStatus.Text + "'";
            }

            query += " ORDER BY CustomerID ASC";

            LoadGrid(query);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchCustomer.Clear();
            cmbSearchAccountStatus.SelectedIndex = 0;
            LoadCustomers();
        }

        private void dgvCustomerList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedCustomer(e);
        }

        private void dgvCustomerList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedCustomer(e);
        }

        private void LoadSelectedCustomer(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCustomerList.Rows[e.RowIndex];

            txtCustomerID.Text = row.Cells["CustomerID"].Value.ToString();
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            cmbAccountStatus.Text = row.Cells["AccountStatus"].Value.ToString();

            if (row.Cells["RegisterDate"].Value != DBNull.Value)
                dtpRegisteredDate.Value = Convert.ToDateTime(row.Cells["RegisterDate"].Value);
        }

        private void AddCustomerParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text);
            cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
            cmd.Parameters.AddWithValue("@AccountStatus", cmbAccountStatus.Text);
            cmd.Parameters.AddWithValue("@RegisterDate", dtpRegisteredDate.Value.Date);
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(cmbAccountStatus.Text))
            {
                ShowWarning("Please fill all required fields.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtCustomerID.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtUsername.Clear();

            cmbAccountStatus.SelectedIndex = 0;
            dtpRegisteredDate.Value = DateTime.Today;

            txtCustomerID.ReadOnly = true;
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
