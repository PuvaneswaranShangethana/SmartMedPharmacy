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
    public partial class frmTrackOrders : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;
        private int selectedOrderId = 0;


        public frmTrackOrders()
        {
            InitializeComponent();
        }

        private void frmTrackOrders_Load(object sender, EventArgs e)
        {
            LoadStatus();
            LoadOrders();
            LoadCounts();
            ClearSelectedOrder();
        }

        private void LoadStatus()
        {
            cmbSearchOrderStatus.Items.Clear();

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
                    O.OrderDate,
                    O.OrderDate AS PickupDate,
                    O.TotalAmount,
                    O.OrderStatus,
                    COUNT(OD.OrderDetailID) AS TotalItems
                FROM Orders O
                LEFT JOIN OrderDetails OD ON O.OrderID = OD.OrderID
                WHERE O.CustomerID = @CustomerID
                GROUP BY O.OrderID, O.OrderDate, O.TotalAmount, O.OrderStatus
                ORDER BY O.OrderID DESC";

            LoadGrid(query);
        }

        private void LoadGrid(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvTrackOrders.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoadCounts()
        {
            lblPendingOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Pending'");

            lblReadyForPickup.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Ready for Pickup'");

            lblDeliveredOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Delivered'");

            lblCancelledOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Cancelled'");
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

                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "0";
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchOrder.Text.Trim();

            string query = @"
                SELECT
                    O.OrderID,
                    O.OrderDate,
                    O.OrderDate AS PickupDate,
                    O.TotalAmount,
                    O.OrderStatus,
                    COUNT(OD.OrderDetailID) AS TotalItems
                FROM Orders O
                LEFT JOIN OrderDetails OD ON O.OrderID = OD.OrderID
                LEFT JOIN Medicine M ON OD.MedicineID = M.MedicineID
                WHERE O.CustomerID = @CustomerID";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (CAST(O.OrderID AS VARCHAR) LIKE '%" + keyword + "%' " +
                         "OR M.MedicineName LIKE '%" + keyword + "%')";
            }

            if (cmbSearchOrderStatus.Text != "All")
            {
                query += " AND O.OrderStatus = '" + cmbSearchOrderStatus.Text + "'";
            }

            query += @"
                GROUP BY O.OrderID, O.OrderDate, O.TotalAmount, O.OrderStatus
                ORDER BY O.OrderID DESC";

            LoadGrid(query);
            LoadCounts();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchOrder.Clear();
            cmbSearchOrderStatus.SelectedIndex = 0;

            LoadOrders();
            LoadCounts();
            ClearSelectedOrder();
        }

        private void dgvTrackOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedOrder(e);
        }

        private void dgvTrackOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedOrder(e);
        }

        private void LoadSelectedOrder(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTrackOrders.Rows[e.RowIndex];

            selectedOrderId = Convert.ToInt32(row.Cells["OrderID"].Value);

            lblSelectedOrderID.Text = "Order ID: " + row.Cells["OrderID"].Value;
            lblSelectedOrderDate.Text = "Order Date: " +
                Convert.ToDateTime(row.Cells["OrderDate"].Value).ToString("yyyy-MM-dd");

            lblSelectedPickupDate.Text = "Pickup Date: " +
                Convert.ToDateTime(row.Cells["PickupDate"].Value).ToString("yyyy-MM-dd");

            lblSelectedTotal.Text = "Total: Rs. " +
                Convert.ToDecimal(row.Cells["TotalAmount"].Value).ToString("0.00");

            lblSelectedStatus.Text = "Status: " + row.Cells["OrderStatus"].Value;
            lblSelectedPrescription.Text = "Prescription: -";
        }

        private void btnViewOrderItems_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                ShowWarning("Please select an order.");
                return;
            }

            MessageBox.Show(
                "Selected Order ID: " + selectedOrderId + "\nOrder items are shown in Order History page.",
                "Order Items",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
            LoadCounts();
            ClearSelectedOrder();
        }

        private void ClearSelectedOrder()
        {
            selectedOrderId = 0;

            lblSelectedOrderID.Text = "Order ID: -";
            lblSelectedOrderDate.Text = "Order Date: -";
            lblSelectedPickupDate.Text = "Pickup Date: -";
            lblSelectedTotal.Text = "Total: Rs. 0.00";
            lblSelectedStatus.Text = "Status: -";
            lblSelectedPrescription.Text = "Prescription: -";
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
