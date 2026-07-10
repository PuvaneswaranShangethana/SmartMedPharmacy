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
    public partial class frmManageOrders : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        public frmManageOrders()
        {
            InitializeComponent();
        }

        private void frmManageOrders_Load(object sender, EventArgs e)
        {
            dgvOrderList.CellClick -= dgvOrderList_CellClick;
            dgvOrderList.CellClick += dgvOrderList_CellClick;

            LoadOrderStatus();
            LoadOrders();
            ClearFields();
        }

        private void LoadOrderStatus()
        {
            cmbOrderStatus.Items.Clear();
            cmbSearchOrderStatus.Items.Clear();

            cmbOrderStatus.Items.Add("Pending");
            cmbOrderStatus.Items.Add("Processing");
            cmbOrderStatus.Items.Add("Ready for Pickup");
            cmbOrderStatus.Items.Add("Delivered");
            cmbOrderStatus.Items.Add("Cancelled");

            cmbSearchOrderStatus.Items.Add("All");
            cmbSearchOrderStatus.Items.Add("Pending");
            cmbSearchOrderStatus.Items.Add("Processing");
            cmbSearchOrderStatus.Items.Add("Ready for Pickup");
            cmbSearchOrderStatus.Items.Add("Delivered");
            cmbSearchOrderStatus.Items.Add("Cancelled");

            cmbSearchOrderStatus.SelectedIndex = 0;
        }

        private void LoadOrders()
        {
            string query = @"
                SELECT 
                    O.OrderID,
                    C.FullName AS CustomerName,
                    O.OrderDate,
                    O.TotalAmount,
                    O.OrderStatus
                FROM Orders O
                INNER JOIN Customer C ON O.CustomerID = C.CustomerID
                ORDER BY O.OrderID ASC";

            LoadOrderGrid(query);
        }

        private void LoadOrderGrid(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgvOrderList.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void dgvOrderList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedOrder(e);
        }

        private void LoadSelectedOrder(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvOrderList.Rows[e.RowIndex];

            txtOrderID.Text = row.Cells["OrderID"].Value.ToString();
            txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
            dtpOrderDate.Value = Convert.ToDateTime(row.Cells["OrderDate"].Value);
            txtTotalAmount.Text = row.Cells["TotalAmount"].Value.ToString();
            cmbOrderStatus.Text = row.Cells["OrderStatus"].Value.ToString();

            LoadOrderItems(txtOrderID.Text);
        }

        private void LoadOrderItems(string orderId)
        {
            try
            {
                string query = @"
                    SELECT
                        M.MedicineName,
                        OD.Quantity,
                        OD.UnitPrice,
                        OD.Quantity * OD.UnitPrice AS Total
                    FROM OrderDetails OD
                    INNER JOIN Medicine M ON OD.MedicineID = M.MedicineID
                    WHERE OD.OrderID = @OrderID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);

                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgvOrderItems.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderID.Text))
            {
                ShowWarning("Please select an order.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbOrderStatus.Text))
            {
                ShowWarning("Please select order status.");
                return;
            }

            try
            {
                string query = @"
                    UPDATE Orders
                    SET OrderStatus = @OrderStatus
                    WHERE OrderID = @OrderID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderID", txtOrderID.Text);
                    cmd.Parameters.AddWithValue("@OrderStatus", cmbOrderStatus.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Order status updated successfully.");
                LoadOrders();
                ClearFields();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderID.Text))
            {
                ShowWarning("Please select an order.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this order?",
                "Cancel Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                string query = @"
                    UPDATE Orders
                    SET OrderStatus = 'Cancelled'
                    WHERE OrderID = @OrderID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderID", txtOrderID.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Order cancelled successfully.");
                LoadOrders();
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

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderID.Text))
            {
                ShowWarning("Please select an order.");
                return;
            }

            MessageBox.Show(
                "Receipt printing function can be added later.\nOrder ID: " + txtOrderID.Text,
                "Print Receipt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchOrder.Text.Trim();

            string query = @"
                SELECT 
                    O.OrderID,
                    C.FullName AS CustomerName,
                    O.OrderDate,
                    O.TotalAmount,
                    O.OrderStatus
                FROM Orders O
                INNER JOIN Customer C ON O.CustomerID = C.CustomerID
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (CAST(O.OrderID AS VARCHAR) LIKE '%" + keyword + "%' " +
                         "OR C.FullName LIKE '%" + keyword + "%')";
            }

            if (cmbSearchOrderStatus.Text != "All")
            {
                query += " AND O.OrderStatus = '" + cmbSearchOrderStatus.Text + "'";
            }

            query += " AND CAST(O.OrderDate AS DATE) = '" + dtpSearchOrderDate.Value.ToString("yyyy-MM-dd") + "'";
            query += " ORDER BY O.OrderID ASC";

            LoadOrderGrid(query);
            ClearFields();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchOrder.Clear();
            cmbSearchOrderStatus.SelectedIndex = 0;
            dtpSearchOrderDate.Value = DateTime.Today;
            LoadOrders();
        }

        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void ClearFields()
        {
            txtOrderID.Clear();
            txtCustomerName.Clear();
            txtTotalAmount.Clear();

            dtpOrderDate.Value = DateTime.Today;
            cmbOrderStatus.SelectedIndex = -1;

            dgvOrderItems.DataSource = null;

            txtOrderID.ReadOnly = true;
            txtCustomerName.ReadOnly = true;
            txtTotalAmount.ReadOnly = true;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvOrderList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedOrder(e);
        }
    }
}
