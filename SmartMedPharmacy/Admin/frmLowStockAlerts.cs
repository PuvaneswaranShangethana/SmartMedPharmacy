using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMedPharmacy.Admin
{
    public partial class frmLowStockAlerts : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private DataTable lowStockTable = new DataTable();
        public frmLowStockAlerts()
        {
            InitializeComponent();
        }

        private void frmLowStockAlerts_Load(object sender, EventArgs e)
        {
            LoadFilters();
            LoadLowStockMedicines();
            LoadCounts();
        }

        private void LoadFilters()
        {
            cmbCategory.Items.Clear();
            cmbStockLevel.Items.Clear();

            cmbCategory.Items.Add("All");
            cmbCategory.Items.Add("Tablet");
            cmbCategory.Items.Add("Capsule");
            cmbCategory.Items.Add("Syrup");
            cmbCategory.Items.Add("Injection");
            cmbCategory.Items.Add("Cream");
            cmbCategory.Items.Add("Powder");

            cmbStockLevel.Items.Add("All");
            cmbStockLevel.Items.Add("Low Stock");
            cmbStockLevel.Items.Add("Critical Stock");
            cmbStockLevel.Items.Add("Out of Stock");

            cmbCategory.SelectedIndex = 0;
            cmbStockLevel.SelectedIndex = 0;
        }

        private void LoadCounts()
        {
            lblLowStockMedicines.Text = GetValue(
                "SELECT COUNT(*) FROM Medicine WHERE Stock > 0 AND Stock < 50");

            lblCriticalStock.Text = GetValue(
                "SELECT COUNT(*) FROM Medicine WHERE Stock > 0 AND Stock <= 10");

            lblOutOfStock.Text = GetValue(
                "SELECT COUNT(*) FROM Medicine WHERE Stock = 0");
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

                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "0";
            }
        }

        private void LoadLowStockMedicines()
        {
            string query = @"
                SELECT
                    MedicineID,
                    MedicineName,
                    Category,
                    Price,
                    Stock,
                    ExpiryDate
                FROM Medicine
                WHERE Stock < 50
                ORDER BY Stock ASC";

            LoadGrid(query);
        }

        private void LoadGrid(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    lowStockTable = new DataTable();
                    adapter.Fill(lowStockTable);

                    dgvLowStockMedicines.DataSource = lowStockTable;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLowStockMedicines();
            LoadCounts();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (lowStockTable.Rows.Count == 0)
            {
                ShowWarning("No records to export.");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "CSV File (*.csv)|*.csv";
            save.FileName = "Low Stock Medicines.csv";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < lowStockTable.Columns.Count; i++)
                {
                    sb.Append(lowStockTable.Columns[i].ColumnName);

                    if (i < lowStockTable.Columns.Count - 1)
                        sb.Append(",");
                }

                sb.AppendLine();

                foreach (DataRow row in lowStockTable.Rows)
                {
                    for (int i = 0; i < lowStockTable.Columns.Count; i++)
                    {
                        sb.Append(row[i].ToString());

                        if (i < lowStockTable.Columns.Count - 1)
                            sb.Append(",");
                    }

                    sb.AppendLine();
                }

                File.WriteAllText(save.FileName, sb.ToString());
                MessageBox.Show("Low stock report exported successfully.");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFilters();
            dgvLowStockMedicines.DataSource = null;
            lblLowStockMedicines.Text = "0";
            lblCriticalStock.Text = "0";
            lblOutOfStock.Text = "0";
        }

        private void btnGoToMedicine_Click(object sender, EventArgs e)
        {
            frmManageMedicine medicineForm = new frmManageMedicine();
            medicineForm.Show();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchMedicine.Text.Trim();

            string query = @"
                SELECT
                    MedicineID,
                    MedicineName,
                    Category,
                    Price,
                    Stock,
                    ExpiryDate
                FROM Medicine
                WHERE Stock < 50";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (MedicineName LIKE '%" + keyword + "%' " +
                         "OR MedicineTag LIKE '%" + keyword + "%')";
            }

            if (cmbCategory.Text != "All")
            {
                query += " AND Category = '" + cmbCategory.Text + "'";
            }

            if (cmbStockLevel.Text == "Low Stock")
            {
                query += " AND Stock > 10 AND Stock < 50";
            }
            else if (cmbStockLevel.Text == "Critical Stock")
            {
                query += " AND Stock > 0 AND Stock <= 10";
            }
            else if (cmbStockLevel.Text == "Out of Stock")
            {
                query += " AND Stock = 0";
            }

            query += " ORDER BY Stock ASC";

            LoadGrid(query);
            LoadCounts();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            ClearFilters();
            LoadLowStockMedicines();
            LoadCounts();
        }

        private void ClearFilters()
        {
            txtSearchMedicine.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbStockLevel.SelectedIndex = 0;
        }

        private void dgvLowStockMedicines_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
