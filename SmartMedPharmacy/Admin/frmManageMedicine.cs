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
    public partial class frmManageMedicine : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        public frmManageMedicine()
        {
            InitializeComponent();
        }

        private void frmManageMedicine_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadStockStatus();
            LoadMedicines();
            ClearFields();
        }
        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbSearchCategory.Items.Clear();

            string[] categories =
            {
                "Tablet",
                "Capsule",
                "Syrup",
                "Injection",
                "Cream",
                "Powder"
            };

            cmbCategory.Items.AddRange(categories);
            cmbSearchCategory.Items.Add("All");
            cmbSearchCategory.Items.AddRange(categories);

            cmbSearchCategory.SelectedIndex = 0;
        }

        private void LoadStockStatus()
        {
            cmbStockStatus.Items.Clear();

            cmbStockStatus.Items.Add("All");
            cmbStockStatus.Items.Add("In Stock");
            cmbStockStatus.Items.Add("Low Stock");
            cmbStockStatus.Items.Add("Out of Stock");

            cmbStockStatus.SelectedIndex = 0;
        }

        private void LoadMedicines()
        {
            string query = @"
                SELECT 
                    MedicineID,
                    MedicineName,
                    Category,
                    Dosage,
                    Price,
                    Stock,
                    Supplier,
                    ExpiryDate,
                    PrescriptionRequired,
                    MedicineTag
                FROM Medicine
                ORDER BY MedicineID DESC";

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
                    dgvMedicineList.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            string query = @"
                INSERT INTO Medicine
                (MedicineName, Category, Dosage, Price, Stock, Supplier, ExpiryDate, PrescriptionRequired, MedicineTag)
                VALUES
                (@MedicineName, @Category, @Dosage, @Price, @Stock, @Supplier, @ExpiryDate, @PrescriptionRequired, @MedicineTag)";

            ExecuteMedicineQuery(query, "Medicine added successfully.");
        }

        private void btnUpdateMedicine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicineID.Text))
            {
                ShowWarning("Please select a medicine to update.");
                return;
            }

            if (!ValidateFields()) return;

            string query = @"
                UPDATE Medicine SET
                    MedicineName = @MedicineName,
                    Category = @Category,
                    Dosage = @Dosage,
                    Price = @Price,
                    Stock = @Stock,
                    Supplier = @Supplier,
                    ExpiryDate = @ExpiryDate,
                    PrescriptionRequired = @PrescriptionRequired,
                    MedicineTag = @MedicineTag
                WHERE MedicineID = @MedicineID";

            ExecuteMedicineQuery(query, "Medicine updated successfully.");
        }

        private void btnDeleteMedicine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicineID.Text))
            {
                ShowWarning("Please select a medicine to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this medicine?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                string query = "DELETE FROM Medicine WHERE MedicineID = @MedicineID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MedicineID", txtMedicineID.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Medicine deleted successfully.");
                LoadMedicines();
                ClearFields();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void ExecuteMedicineQuery(string query, string successMessage)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(txtMedicineID.Text))
                        cmd.Parameters.AddWithValue("@MedicineID", txtMedicineID.Text);

                    cmd.Parameters.AddWithValue("@MedicineName", txtMedicineName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);
                    cmd.Parameters.AddWithValue("@Dosage", txtDosage.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStockQuantity.Text));
                    cmd.Parameters.AddWithValue("@Supplier", txtSupplier.Text.Trim());
                    cmd.Parameters.AddWithValue("@ExpiryDate", dtpExpiryDate.Value.Date);
                    cmd.Parameters.AddWithValue("@PrescriptionRequired", chkPrescriptionRequired.Checked);
                    cmd.Parameters.AddWithValue("@MedicineTag", txtMedicineTag.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(successMessage);
                LoadMedicines();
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    MedicineID,
                    MedicineName,
                    Category,
                    Dosage,
                    Price,
                    Stock,
                    Supplier,
                    ExpiryDate,
                    PrescriptionRequired,
                    MedicineTag
                FROM Medicine
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(txtSearchMedicine.Text))
                query += $" AND (MedicineName LIKE '%{txtSearchMedicine.Text}%' OR MedicineTag LIKE '%{txtSearchMedicine.Text}%')";

            if (cmbSearchCategory.Text != "All")
                query += $" AND Category = '{cmbSearchCategory.Text}'";

            if (!string.IsNullOrWhiteSpace(txtMinPrice.Text))
                query += $" AND Price >= {txtMinPrice.Text}";

            if (!string.IsNullOrWhiteSpace(txtMaxPrice.Text))
                query += $" AND Price <= {txtMaxPrice.Text}";

            if (cmbStockStatus.Text == "In Stock")
                query += " AND Stock > 10";

            if (cmbStockStatus.Text == "Low Stock")
                query += " AND Stock > 0 AND Stock <= 10";

            if (cmbStockStatus.Text == "Out of Stock")
                query += " AND Stock = 0";

            query += " ORDER BY MedicineID DESC";

            LoadGrid(query);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchMedicine.Clear();
            txtMinPrice.Clear();
            txtMaxPrice.Clear();
            cmbSearchCategory.SelectedIndex = 0;
            cmbStockStatus.SelectedIndex = 0;

            LoadMedicines();
        }

        private void dgvMedicineList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMedicineList.Rows[e.RowIndex];

            txtMedicineID.Text = row.Cells["MedicineID"].Value.ToString();
            txtMedicineName.Text = row.Cells["MedicineName"].Value.ToString();
            cmbCategory.Text = row.Cells["Category"].Value.ToString();
            txtDosage.Text = row.Cells["Dosage"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtStockQuantity.Text = row.Cells["Stock"].Value.ToString();
            txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
            dtpExpiryDate.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
            chkPrescriptionRequired.Checked = Convert.ToBoolean(row.Cells["PrescriptionRequired"].Value);
            txtMedicineTag.Text = row.Cells["MedicineTag"].Value.ToString();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtMedicineName.Text) ||
                string.IsNullOrWhiteSpace(cmbCategory.Text) ||
                string.IsNullOrWhiteSpace(txtDosage.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtStockQuantity.Text))
            {
                ShowWarning("Please fill all required fields.");
                return false;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                ShowWarning("Please enter a valid price.");
                return false;
            }

            int stock;
            if (!int.TryParse(txtStockQuantity.Text, out stock))
            {
                ShowWarning("Please enter a valid stock quantity.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtMedicineID.Clear();
            txtMedicineName.Clear();
            txtDosage.Clear();
            txtPrice.Clear();
            txtStockQuantity.Clear();
            txtSupplier.Clear();
            txtMedicineTag.Clear();

            cmbCategory.SelectedIndex = -1;
            chkPrescriptionRequired.Checked = false;
            dtpExpiryDate.Value = DateTime.Today;

            txtMedicineID.ReadOnly = true;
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
