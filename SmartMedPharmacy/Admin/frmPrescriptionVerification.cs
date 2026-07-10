using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMedPharmacy.Admin
{
    public partial class frmPrescriptionVerification : Form
    {
        private readonly string connectionString =
           @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        public frmPrescriptionVerification()
        {
            InitializeComponent();
        }

        private void frmPrescriptionVerification_Load(object sender, EventArgs e)
        {
            LoadStatus();
            LoadPrescriptions();
            ClearFields();
        }

        private void LoadStatus()
        {
            cmbVerificationStatus.Items.Clear();
            cmbSearchVerificationStatus.Items.Clear();

            cmbVerificationStatus.Items.Add("Pending");
            cmbVerificationStatus.Items.Add("Accepted");
            cmbVerificationStatus.Items.Add("Rejected");

            cmbSearchVerificationStatus.Items.Add("All");
            cmbSearchVerificationStatus.Items.Add("Pending");
            cmbSearchVerificationStatus.Items.Add("Accepted");
            cmbSearchVerificationStatus.Items.Add("Rejected");

            cmbSearchVerificationStatus.SelectedIndex = 0;
        }

        private void LoadPrescriptions()
        {
            string query = @"
                SELECT
                    P.PrescriptionID,
                    P.OrderID,
                    C.FullName AS CustomerName,
                    P.MedicineName,
                    P.UploadDate,
                    P.Status,
                    P.FilePath
                FROM Prescription P
                INNER JOIN Customer C ON P.CustomerID = C.CustomerID
                ORDER BY P.PrescriptionID ASC";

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
                    dgvPrescriptionList.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                ShowWarning("No prescription file selected.");
                return;
            }

            try
            {
                Process.Start(txtFilePath.Text);
            }
            catch (Exception ex)
            {
                ShowError("Cannot open file. " + ex.Message);
            }
        }

        private void btnAcceptPrescription_Click(object sender, EventArgs e)
        {
            UpdatePrescriptionStatus("Accepted", "Prescription accepted successfully.");
        }

        private void btnRejectPrescription_Click(object sender, EventArgs e)
        {
            UpdatePrescriptionStatus("Rejected", "Prescription rejected successfully.");
        }

        private void UpdatePrescriptionStatus(string status, string message)
        {
            if (string.IsNullOrWhiteSpace(txtPrescriptionID.Text))
            {
                ShowWarning("Please select a prescription.");
                return;
            }

            try
            {
                string query = @"
                    UPDATE Prescription
                    SET Status = @Status
                    WHERE PrescriptionID = @PrescriptionID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PrescriptionID", txtPrescriptionID.Text);
                    cmd.Parameters.AddWithValue("@Status", status);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(message);
                LoadPrescriptions();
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
            string keyword = txtSearchPrescription.Text.Trim();

            string query = @"
                SELECT
                    P.PrescriptionID,
                    P.OrderID,
                    C.FullName AS CustomerName,
                    P.MedicineName,
                    P.UploadDate,
                    P.Status,
                    P.FilePath
                FROM Prescription P
                INNER JOIN Customer C ON P.CustomerID = C.CustomerID
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (C.FullName LIKE '%" + keyword + "%' " +
                         "OR CAST(P.OrderID AS VARCHAR) LIKE '%" + keyword + "%')";
            }

            if (cmbSearchVerificationStatus.Text != "All")
            {
                query += " AND P.Status = '" + cmbSearchVerificationStatus.Text + "'";
            }

            query += " ORDER BY P.PrescriptionID ASC";

            LoadGrid(query);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchPrescription.Clear();
            cmbSearchVerificationStatus.SelectedIndex = 0;
            LoadPrescriptions();
        }

        private void ClearFields()
        {
            txtPrescriptionID.Clear();
            txtOrderID.Clear();
            txtCustomerName.Clear();
            txtMedicineName.Clear();
            txtFilePath.Clear();

            dtpUploadedDate.Value = DateTime.Today;
            cmbVerificationStatus.SelectedIndex = -1;

            txtPrescriptionID.ReadOnly = true;
            txtOrderID.ReadOnly = true;
            txtCustomerName.ReadOnly = true;
            txtMedicineName.ReadOnly = true;
            txtFilePath.ReadOnly = true;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvPrescriptionList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedPrescription(e);
        }

        private void dgvPrescriptionList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadSelectedPrescription(e);
        }

        private void LoadSelectedPrescription(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPrescriptionList.Rows[e.RowIndex];

            txtPrescriptionID.Text = row.Cells["PrescriptionID"].Value.ToString();
            txtOrderID.Text = row.Cells["OrderID"].Value.ToString();
            txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
            txtMedicineName.Text = row.Cells["MedicineName"].Value.ToString();
            dtpUploadedDate.Value = Convert.ToDateTime(row.Cells["UploadDate"].Value);
            cmbVerificationStatus.Text = row.Cells["Status"].Value.ToString();
            txtFilePath.Text = row.Cells["FilePath"].Value.ToString();
        }
    }
}
