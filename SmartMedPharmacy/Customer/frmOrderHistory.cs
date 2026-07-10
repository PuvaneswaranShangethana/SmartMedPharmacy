using System;
using System.IO;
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
    public partial class frmOrderHistory : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;
        private int selectedOrderId = 0;
        private DataTable historyTable = new DataTable();

        public frmOrderHistory()
        {
            InitializeComponent();
        }

        private void frmOrderHistory_Load(object sender, EventArgs e)
        {
            LoadStatus();
            LoadHistory();
            LoadCounts();
            ClearSelectedOrder();
        }

        private void LoadStatus()
        {
            cmbOrderStatus.Items.Clear();

            cmbOrderStatus.Items.Add("All");
            cmbOrderStatus.Items.Add("Pending");
            cmbOrderStatus.Items.Add("Processing");
            cmbOrderStatus.Items.Add("Ready for Pickup");
            cmbOrderStatus.Items.Add("Delivered");
            cmbOrderStatus.Items.Add("Cancelled");

            cmbOrderStatus.SelectedIndex = 0;
        }

        private void LoadHistory()
        {
            string query = @"
                SELECT
                    O.OrderID,
                    O.OrderDate,
                    O.OrderDate AS PickupDate,
                    O.TotalAmount,
                    O.OrderStatus,
                    COUNT(OD.OrderDetailID) AS MedicineCount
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

                    historyTable = new DataTable();
                    adapter.Fill(historyTable);

                    dgvOrderHistory.DataSource = historyTable;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoadCounts()
        {
            lblTotalOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID");

            lblDeliveredOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Delivered'");

            lblCancelledOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Cancelled'");

            lblTotalSpent.Text = GetValue(
                "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Delivered'");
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
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "0";
            }
        }

        private void btnSearchHistory_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchOrder.Text.Trim();

            string query = @"
                SELECT
                    O.OrderID,
                    O.OrderDate,
                    O.OrderDate AS PickupDate,
                    O.TotalAmount,
                    O.OrderStatus,
                    COUNT(OD.OrderDetailID) AS MedicineCount
                FROM Orders O
                LEFT JOIN OrderDetails OD ON O.OrderID = OD.OrderID
                LEFT JOIN Medicine M ON OD.MedicineID = M.MedicineID
                WHERE O.CustomerID = @CustomerID";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (CAST(O.OrderID AS VARCHAR) LIKE '%" + keyword + "%' " +
                         "OR M.MedicineName LIKE '%" + keyword + "%')";
            }

            if (cmbOrderStatus.Text != "All")
            {
                query += " AND O.OrderStatus = '" + cmbOrderStatus.Text + "'";
            }

            query += " AND CAST(O.OrderDate AS DATE) BETWEEN '" +
                     dtpDateFrom.Value.ToString("yyyy-MM-dd") + "' AND '" +
                     dtpDateTo.Value.ToString("yyyy-MM-dd") + "'";

            query += @"
                GROUP BY O.OrderID, O.OrderDate, O.TotalAmount, O.OrderStatus
                ORDER BY O.OrderID DESC";

            LoadGrid(query);
            LoadCounts();
            ClearSelectedOrder();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchOrder.Clear();
            cmbOrderStatus.SelectedIndex = 0;
            dtpDateFrom.Value = DateTime.Today;
            dtpDateTo.Value = DateTime.Today;

            LoadHistory();
            LoadCounts();
            ClearSelectedOrder();
        }

        private void dgvOrderHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedOrder(e);
        }

        private void dgvOrderHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedOrder(e);
        }

        private void LoadSelectedOrder(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvOrderHistory.Rows[e.RowIndex];

            selectedOrderId = Convert.ToInt32(row.Cells["OrderID"].Value);

            lblSelectedOrderID.Text = "Order ID: " + row.Cells["OrderID"].Value;
            lblSelectedOrderDate.Text = "Order Date: " +
                Convert.ToDateTime(row.Cells["OrderDate"].Value).ToString("yyyy-MM-dd");

            lblSelectedPickupDate.Text = "Pickup Date: " +
                Convert.ToDateTime(row.Cells["PickupDate"].Value).ToString("yyyy-MM-dd");

            lblSelectedTotal.Text = "Total: Rs. " +
                Convert.ToDecimal(row.Cells["TotalAmount"].Value).ToString("0.00");

            lblSelectedStatus.Text = "Status: " + row.Cells["OrderStatus"].Value;
            lblSelectedMedicineCount.Text = "Medicine Count: " + row.Cells["MedicineCount"].Value;
        }

        private void btnViewItems_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                ShowWarning("Please select an order.");
                return;
            }

            MessageBox.Show("Selected Order ID: " + selectedOrderId);
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            ExportReport("Order History.txt", "Text Report (*.txt)|*.txt");
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportReport("Order History.csv", "CSV File (*.csv)|*.csv");
        }

        private void ExportReport(string fileName, string filter)
        {
            if (historyTable.Rows.Count == 0)
            {
                ShowWarning("No records to export.");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.FileName = fileName;
            save.Filter = filter;

            if (save.ShowDialog() != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();

            foreach (DataColumn column in historyTable.Columns)
                sb.Append(column.ColumnName + ",");

            sb.AppendLine();

            foreach (DataRow row in historyTable.Rows)
            {
                foreach (DataColumn column in historyTable.Columns)
                    sb.Append(row[column].ToString() + ",");

                sb.AppendLine();
            }

            File.WriteAllText(save.FileName, sb.ToString());
            MessageBox.Show("Export completed successfully.");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHistory();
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
            lblSelectedMedicineCount.Text = "Medicine Count: -";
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
