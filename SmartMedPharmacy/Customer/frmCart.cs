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
    public partial class frmCart : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;
        private int selectedCartId = 0;
        private decimal selectedUnitPrice = 0;

        public frmCart()
        {
            InitializeComponent();
        }

        private void frmCart_Load(object sender, EventArgs e)
        {
            LoadCartItems();
            ClearSelectedItem();
        }
        private void LoadCartItems()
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

                    dgvCartItems.DataSource = table;

                    LoadSummary(table);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoadSummary(DataTable table)
        {
            decimal subtotal = 0;

            foreach (DataRow row in table.Rows)
                subtotal += Convert.ToDecimal(row["Subtotal"]);

            decimal discount = subtotal >= 5000 ? subtotal * 0.05m : 0;
            decimal finalTotal = subtotal - discount;

            lblCartItems.Text = table.Rows.Count.ToString();
            lblSubtotal.Text = subtotal.ToString("0.00");
            lblDiscount.Text = discount.ToString("0.00");
            lblFinalTotal.Text = finalTotal.ToString("0.00");
        }

        private void dgvCartItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedCartItem(e);
        }

        private void dgvCartItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedCartItem(e);
        }

        private void LoadSelectedCartItem(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCartItems.Rows[e.RowIndex];

            selectedCartId = Convert.ToInt32(row.Cells["CartID"].Value);
            selectedUnitPrice = Convert.ToDecimal(row.Cells["UnitPrice"].Value);

            lblSelectedMedicine.Text = "Medicine: " + row.Cells["MedicineName"].Value.ToString();
            lblSelectedUnitPrice.Text = "Unit Price: Rs. " + selectedUnitPrice.ToString("0.00");
            lblSelectedSubtotal.Text = "Subtotal: Rs. " + Convert.ToDecimal(row.Cells["Subtotal"].Value).ToString("0.00");

            numQuantity.Minimum = 1;
            numQuantity.Value = Convert.ToDecimal(row.Cells["Quantity"].Value);
        }

        private void btnUpdateQuantity_Click(object sender, EventArgs e)
        {
            if (selectedCartId == 0)
            {
                ShowWarning("Please select a cart item.");
                return;
            }

            try
            {
                string query = @"
                    UPDATE Cart
                    SET Quantity = @Quantity
                    WHERE CartID = @CartID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CartID", selectedCartId);
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(numQuantity.Value));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Quantity updated successfully.");
                LoadCartItems();
                ClearSelectedItem();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (selectedCartId == 0)
            {
                ShowWarning("Please select a cart item.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this item?",
                "Remove Item",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                string query = "DELETE FROM Cart WHERE CartID = @CartID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CartID", selectedCartId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Item removed successfully.");
                LoadCartItems();
                ClearSelectedItem();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear the cart?",
                "Clear Cart",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                string query = "DELETE FROM Cart WHERE CustomerID = @CustomerID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cart cleared successfully.");
                LoadCartItems();
                ClearSelectedItem();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnContinueShopping_Click(object sender, EventArgs e)
        {
            new frmSearchMedicine().Show();
        }

        private void btnProceedOrder_Click(object sender, EventArgs e)
        {
            if (dgvCartItems.Rows.Count == 0)
            {
                ShowWarning("Cart is empty.");
                return;
            }

            new frmPlaceOrder().Show();
        }

        private void btnBackDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ClearSelectedItem()
        {
            selectedCartId = 0;
            selectedUnitPrice = 0;

            lblSelectedMedicine.Text = "Medicine: -";
            lblSelectedUnitPrice.Text = "Unit Price: Rs. 0.00";
            lblSelectedSubtotal.Text = "Subtotal: Rs. 0.00";

            numQuantity.Minimum = 0;
            numQuantity.Value = 0;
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
