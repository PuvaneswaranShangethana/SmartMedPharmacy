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
    public partial class frmSearchMedicine : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;
        private int selectedMedicineId = 0;

        public frmSearchMedicine()
        {
            InitializeComponent();
        }

        private void frmSearchMedicine_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadMedicines();
            ClearSelectedMedicine();
        }

        private void LoadCategories()
        {
            cmbSearchCategory.Items.Clear();

            cmbSearchCategory.Items.Add("All");
            cmbSearchCategory.Items.Add("Tablet");
            cmbSearchCategory.Items.Add("Capsule");
            cmbSearchCategory.Items.Add("Syrup");
            cmbSearchCategory.Items.Add("Injection");
            cmbSearchCategory.Items.Add("Cream");
            cmbSearchCategory.Items.Add("Powder");

            cmbSearchCategory.SelectedIndex = 0;
        }

        private void LoadMedicines()
        {
            string query = @"
                SELECT
                    MedicineID,
                    MedicineName,
                    Category,
                    Price,
                    Stock,
                    PrescriptionRequired
                FROM Medicine
                WHERE Stock > 0
                ORDER BY MedicineID ASC";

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

                    dgvMedicineResults.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (selectedMedicineId == 0)
            {
                ShowWarning("Please select a medicine.");
                return;
            }

            frmMedicineDetails details = new frmMedicineDetails();
            details.Show();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (selectedMedicineId == 0)
            {
                ShowWarning("Please select a medicine.");
                return;
            }

            try
            {
                string query = @"
                    INSERT INTO Cart
                    (CustomerID, MedicineID, Quantity)
                    VALUES
                    (@CustomerID, @MedicineID, @Quantity)";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@MedicineID", selectedMedicineId);
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(numQuantity.Value));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Medicine added to cart successfully.");
                ClearSelectedMedicine();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchMedicine.Text.Trim();

            string query = @"
                SELECT
                    MedicineID,
                    MedicineName,
                    Category,
                    Price,
                    Stock,
                    PrescriptionRequired
                FROM Medicine
                WHERE Stock > 0";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (MedicineName LIKE '%" + keyword + "%' " +
                         "OR MedicineTag LIKE '%" + keyword + "%')";
            }

            if (cmbSearchCategory.Text != "All")
            {
                query += " AND Category = '" + cmbSearchCategory.Text + "'";
            }

            if (!string.IsNullOrWhiteSpace(txtMinPrice.Text))
            {
                query += " AND Price >= " + txtMinPrice.Text;
            }

            if (!string.IsNullOrWhiteSpace(txtMaxPrice.Text))
            {
                query += " AND Price <= " + txtMaxPrice.Text;
            }

            query += " ORDER BY MedicineID ASC";

            LoadGrid(query);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchMedicine.Clear();
            txtMinPrice.Clear();
            txtMaxPrice.Clear();
            cmbSearchCategory.SelectedIndex = 0;

            LoadMedicines();
            ClearSelectedMedicine();
        }

        private void dgvAvailableMedicines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedMedicine(e);
        }

        private void dgvMedicineResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedMedicine(e);
        }

        private void LoadSelectedMedicine(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMedicineResults.Rows[e.RowIndex];

            selectedMedicineId = Convert.ToInt32(row.Cells["MedicineID"].Value);

            lblSelectedMedicineName.Text = "Medicine: " + row.Cells["MedicineName"].Value.ToString();
            lblSelectedPrice.Text = "Price: Rs. " + row.Cells["Price"].Value.ToString();
            lblSelectedStock.Text = "Stock: " + row.Cells["Stock"].Value.ToString();

            bool prescription = Convert.ToBoolean(row.Cells["PrescriptionRequired"].Value);
            lblPrescriptionRequired.Text = prescription ? "Prescription: Required" : "Prescription: Not Required";

            numQuantity.Minimum = 1;
            numQuantity.Maximum = Convert.ToDecimal(row.Cells["Stock"].Value);
            numQuantity.Value = 1;
        }

        private void ClearSelectedMedicine()
        {
            selectedMedicineId = 0;

            lblSelectedMedicineName.Text = "Medicine: -";
            lblSelectedPrice.Text = "Price: Rs. 0.00";
            lblSelectedStock.Text = "Stock: -";
            lblPrescriptionRequired.Text = "Prescription: -";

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
