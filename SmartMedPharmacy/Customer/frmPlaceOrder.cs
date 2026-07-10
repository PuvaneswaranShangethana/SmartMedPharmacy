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
    public partial class frmPlaceOrder : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;
        private decimal subtotal = 0;
        private decimal discount = 0;
        private decimal finalTotal = 0;

        public frmPlaceOrder()
        {
            InitializeComponent();
        }

        private void frmPlaceOrder_Load(object sender, EventArgs e)
        {
            LoadCustomerDetails();
            LoadOrderItems();
        }

        private void LoadCustomerDetails()
        {
            try
            {
                string query = @"
                    SELECT FullName, Phone, Address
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

                        txtCustomerName.Text = reader["FullName"].ToString();
                        txtPhoneNumber.Text = reader["Phone"].ToString();
                        txtAddressNotes.Text = reader["Address"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoadOrderItems()
        {
            try
            {
                string query = @"
                    SELECT
                        C.CartID,
                        M.MedicineID,
                        M.MedicineName,
                        M.Price AS UnitPrice,
                        C.Quantity,
                        C.Quantity * M.Price AS Subtotal
                    FROM Cart C
                    INNER JOIN Medicine M ON C.MedicineID = M.MedicineID
                    WHERE C.CustomerID = @CustomerID
                    ORDER BY C.CartID ASC";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvOrderItems.DataSource = table;
                    CalculateSummary(table);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void CalculateSummary(DataTable table)
        {
            subtotal = 0;

            foreach (DataRow row in table.Rows)
                subtotal += Convert.ToDecimal(row["Subtotal"]);

            discount = subtotal >= 5000 ? subtotal * 0.05m : 0;
            finalTotal = subtotal - discount;

            lblTotalItems.Text = table.Rows.Count.ToString();
            lblSubtotal.Text = subtotal.ToString("0.00");
            lblDiscount.Text = discount.ToString("0.00");
            lblFinalTotal.Text = finalTotal.ToString("0.00");
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.Rows.Count == 0)
            {
                ShowWarning("Cart is empty.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                ShowWarning("Please enter customer and phone details.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        int orderId = CreateOrder(con, transaction);
                        InsertOrderDetails(con, transaction, orderId);
                        UpdateMedicineStock(con, transaction);
                        ClearCustomerCart(con, transaction);

                        transaction.Commit();

                        MessageBox.Show("Order placed successfully.");

                        LoadOrderItems();
                        ClearFields();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private int CreateOrder(SqlConnection con, SqlTransaction transaction)
        {
            string query = @"
                INSERT INTO Orders
                (CustomerID, TotalAmount, OrderDate, OrderStatus)
                OUTPUT INSERTED.OrderID
                VALUES
                (@CustomerID, @TotalAmount, @OrderDate, @OrderStatus)";

            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@TotalAmount", finalTotal);
                cmd.Parameters.AddWithValue("@OrderDate", dtpPickupDate.Value.Date);
                cmd.Parameters.AddWithValue("@OrderStatus", "Pending");

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void InsertOrderDetails(SqlConnection con, SqlTransaction transaction, int orderId)
        {
            foreach (DataGridViewRow row in dgvOrderItems.Rows)
            {
                if (row.IsNewRow) continue;

                string query = @"
                    INSERT INTO OrderDetails
                    (OrderID, MedicineID, Quantity, UnitPrice)
                    VALUES
                    (@OrderID, @MedicineID, @Quantity, @UnitPrice)";

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    cmd.Parameters.AddWithValue("@MedicineID", row.Cells["MedicineID"].Value);
                    cmd.Parameters.AddWithValue("@Quantity", row.Cells["Quantity"].Value);
                    cmd.Parameters.AddWithValue("@UnitPrice", row.Cells["UnitPrice"].Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void UpdateMedicineStock(SqlConnection con, SqlTransaction transaction)
        {
            foreach (DataGridViewRow row in dgvOrderItems.Rows)
            {
                if (row.IsNewRow) continue;

                string query = @"
                    UPDATE Medicine
                    SET Stock = Stock - @Quantity
                    WHERE MedicineID = @MedicineID";

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@MedicineID", row.Cells["MedicineID"].Value);
                    cmd.Parameters.AddWithValue("@Quantity", row.Cells["Quantity"].Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void ClearCustomerCart(SqlConnection con, SqlTransaction transaction)
        {
            string query = "DELETE FROM Cart WHERE CustomerID = @CustomerID";

            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnBackCart_Click(object sender, EventArgs e)
        {
            new frmCart().Show();
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ClearFields()
        {
            txtAddressNotes.Clear();
            dtpPickupDate.Value = DateTime.Today;
        }

        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
