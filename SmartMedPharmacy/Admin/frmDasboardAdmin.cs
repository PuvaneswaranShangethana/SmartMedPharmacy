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
    public partial class frmDasboardAdmin : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        public frmDasboardAdmin()
        {
            InitializeComponent();
        }

        private void FrmDasboardAdmin_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            lblTotalMedicines.Text = GetValue("SELECT COUNT(*) FROM Medicine");
            lblTotalCustomers.Text = GetValue("SELECT COUNT(*) FROM Customer");

            lblActiveOrders.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE OrderStatus IN ('Pending','Processing')");

            lblTotalSales.Text = GetValue(
                "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE OrderStatus='Delivered'");

            lblLowStock.Text = GetValue(
                "SELECT COUNT(*) FROM Medicine WHERE Stock < 50");

            lblExpiryAlerts.Text = GetValue(
                "SELECT COUNT(*) FROM Medicine WHERE ExpiryDate <= DATEADD(MONTH,3,GETDATE())");

            lblLowStockCount.Text = lblLowStock.Text;
            lblExpiryCount.Text = lblExpiryAlerts.Text;

            lblPendingCount.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE OrderStatus='Pending'");

            lblReadyCount.Text = GetValue(
                "SELECT COUNT(*) FROM Orders WHERE OrderStatus='Ready for Pickup'");

            LoadRecentOrders();
        }

        private string GetValue(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return "0";

                    decimal number;

                    if (decimal.TryParse(result.ToString(), out number))
                        return number.ToString("0.##");

                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return "0";
            }
        }

        private void LoadRecentOrders()
        {
            try
            {
                string query = @"
                    SELECT TOP 10 
                        O.OrderID,
                        C.FullName AS CustomerName,
                        O.TotalAmount,
                        O.OrderStatus,
                        O.OrderDate
                    FROM Orders O
                    INNER JOIN Customer C ON O.CustomerID = C.CustomerID
                    ORDER BY O.OrderID DESC";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvRecentOrders.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Recent Orders Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnViewAlerts_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Please open Low Stock Alerts or Expiry Alerts from the side menu.",
                "Alerts",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
