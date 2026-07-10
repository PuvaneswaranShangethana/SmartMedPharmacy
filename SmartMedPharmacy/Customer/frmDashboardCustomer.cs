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
    public partial class frmDashboardCustomer : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;

        public frmDashboardCustomer()
        {
            InitializeComponent();
        }

        private void frmDashboardCustomer_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }
        private void LoadDashboard()
        {
            lblTotalOrders.Text = GetValue("SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID");
            lblPendingOrders.Text = GetValue("SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Pending'");
            lblDeliveredOrders.Text = GetValue("SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderStatus = 'Delivered'");
            lblCartItems.Text = GetValue("SELECT COUNT(*) FROM Cart WHERE CustomerID = @CustomerID");
            lblUploadedPrescriptions.Text = GetValue("SELECT COUNT(*) FROM Prescription WHERE CustomerID = @CustomerID");
            lblOrderHistory.Text = lblTotalOrders.Text;

            LoadRecentOrders();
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
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "0";
            }
        }
        private void LoadRecentOrders()
        {
            try
            {
                string query = @"
                    SELECT TOP 10
                        OrderID,
                        OrderDate,
                        TotalAmount,
                        OrderStatus
                    FROM Orders
                    WHERE CustomerID = @CustomerID
                    ORDER BY OrderID DESC";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvRecentOrders.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Recent Orders Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnQuickSearch_Click(object sender, EventArgs e)
        {
            new frmSearchMedicine().Show();
        }

        private void btnQuickCart_Click(object sender, EventArgs e)
        {
            new frmCart().Show();
        }

        private void btnQuickTrack_Click(object sender, EventArgs e)
        {
            new frmTrackOrders().Show();
        }

        private void btnQuickPrescription_Click(object sender, EventArgs e)
        {
            new frmPrescriptionUpload().Show();
        }

        private void dgvRecentOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
