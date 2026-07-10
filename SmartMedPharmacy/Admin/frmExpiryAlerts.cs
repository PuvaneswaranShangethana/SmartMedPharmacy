using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMedPharmacy.Admin
{
    public partial class frmExpiryAlerts : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private DataTable expiryTable = new DataTable();

        public frmExpiryAlerts()
        {
            InitializeComponent();
        }

        private void frmExpiryAlerts_Load(object sender, EventArgs e)
        {
            LoadFilters();
            LoadExpiryMedicines();
            LoadCounts();
        }

        private void LoadFilters()
        {
            cmbCategory.Items.Clear();
            cmbExpiryStatus.Items.Clear();

            cmbCategory.Items.Add("All");
            cmbCategory.Items.Add("Tablet");
            cmbCategory.Items.Add("Capsule");
            cmbCategory.Items.Add("Syrup");
            cmbCategory.Items.Add("Injection");
            cmbCategory.Items.Add("Cream");
            cmbCategory.Items.Add("Powder");

            cmbExpiryStatus.Items.Add("All");
            cmbExpiryStatus.Items.Add("Expired");
            cmbExpiryStatus.Items.Add("Near Expiry");
            cmbExpiryStatus.Items.Add("Valid");

            cmbCategory.SelectedIndex = 0;
            cmbExpiryStatus.SelectedIndex = 0;
        }

        private void LoadCounts()
        {
            lblExpiredMedicines.Text = GetValue(
                "SELECT COUNT(*) FROM Medicine WHERE ExpiryDate < CAST(GETDATE() AS DATE)");

            lblNearExpiryMedicines.Text = GetValue(
                "SELECT COUNT(*) FROM Medicine WHERE ExpiryDate BETWEEN CAST(GETDATE() AS DATE) AND DATEADD(MONTH,3,GETDATE())");

            lblValidMedicines.Text = GetValue(
                "SELECT COUNT(*) FROM Medicine WHERE ExpiryDate > DATEADD(MONTH,3,GETDATE())");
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

        private void LoadExpiryMedicines()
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
                ORDER BY ExpiryDate ASC";

            LoadGrid(query);
        }

        private void LoadGrid(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    expiryTable = new DataTable();
                    adapter.Fill(expiryTable);

                    dgvExpiryMedicines.DataSource = expiryTable;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadExpiryMedicines();
            LoadCounts();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (expiryTable.Rows.Count == 0)
            {
                ShowWarning("No records to export.");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "CSV File (*.csv)|*.csv";
            save.FileName = "Expiry Medicines.csv";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < expiryTable.Columns.Count; i++)
                {
                    sb.Append(expiryTable.Columns[i].ColumnName);

                    if (i < expiryTable.Columns.Count - 1)
                        sb.Append(",");
                }

                sb.AppendLine();

                foreach (DataRow row in expiryTable.Rows)
                {
                    for (int i = 0; i < expiryTable.Columns.Count; i++)
                    {
                        sb.Append(row[i].ToString());

                        if (i < expiryTable.Columns.Count - 1)
                            sb.Append(",");
                    }

                    sb.AppendLine();
                }

                File.WriteAllText(save.FileName, sb.ToString());
                MessageBox.Show("Expiry report exported successfully.");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFilters();
            dgvExpiryMedicines.DataSource = null;
            lblExpiredMedicines.Text = "0";
            lblNearExpiryMedicines.Text = "0";
            lblValidMedicines.Text = "0";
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
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (MedicineName LIKE '%" + keyword + "%' " +
                         "OR MedicineTag LIKE '%" + keyword + "%')";
            }

            if (cmbCategory.Text != "All")
            {
                query += " AND Category = '" + cmbCategory.Text + "'";
            }

            if (cmbExpiryStatus.Text == "Expired")
            {
                query += " AND ExpiryDate < CAST(GETDATE() AS DATE)";
            }
            else if (cmbExpiryStatus.Text == "Near Expiry")
            {
                query += " AND ExpiryDate BETWEEN CAST(GETDATE() AS DATE) AND DATEADD(MONTH,3,GETDATE())";
            }
            else if (cmbExpiryStatus.Text == "Valid")
            {
                query += " AND ExpiryDate > DATEADD(MONTH,3,GETDATE())";
            }

            query += " ORDER BY ExpiryDate ASC";

            LoadGrid(query);
            LoadCounts();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            ClearFilters();
            LoadExpiryMedicines();
            LoadCounts();
        }

        private void ClearFilters()
        {
            txtSearchMedicine.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbExpiryStatus.SelectedIndex = 0;
        }

        private void dgvExpiryMedicines_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
