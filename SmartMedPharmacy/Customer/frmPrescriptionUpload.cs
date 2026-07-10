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

namespace SmartMedPharmacy.Customer
{
    public partial class frmPrescriptionUpload : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;
        private string selectedFilePath = "";

        public frmPrescriptionUpload()
        {
            InitializeComponent();
        }

        private void frmPrescriptionUpload_Load(object sender, EventArgs e)
        {
            LoadOrders();
            LoadMedicines();
            LoadUploadedPrescriptions();
            ClearFields();
        }

        private void LoadOrders()
        {
            try
            {
                cmbOrderID.Items.Clear();

                string query = @"
                    SELECT OrderID
                    FROM Orders
                    WHERE CustomerID = @CustomerID
                    ORDER BY OrderID DESC";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            cmbOrderID.Items.Add(reader["OrderID"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoadMedicines()
        {
            try
            {
                cmbMedicineName.Items.Clear();

                string query = @"
                    SELECT MedicineName
                    FROM Medicine
                    ORDER BY MedicineName ASC";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            cmbMedicineName.Items.Add(reader["MedicineName"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoadUploadedPrescriptions()
        {
            try
            {
                string query = @"
                    SELECT
                        PrescriptionID,
                        OrderID,
                        MedicineName,
                        UploadDate,
                        Status,
                        FilePath,
                        AdminRemark
                    FROM Prescription
                    WHERE CustomerID = @CustomerID
                    ORDER BY PrescriptionID DESC";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvUploadedPrescriptions.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Prescription Files|*.jpg;*.jpeg;*.png;*.pdf";

            if (open.ShowDialog() != DialogResult.OK) return;

            selectedFilePath = open.FileName;
            txtFilePath.Text = selectedFilePath;

            ShowPreview(selectedFilePath);
        }

        private void ShowPreview(string filePath)
        {
            try
            {
                picPrescriptionPreview.Image = null;
                picPrescriptionPreview.SizeMode = PictureBoxSizeMode.Zoom;

                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                {
                    picPrescriptionPreview.Image = Image.FromFile(filePath);
                }
                else
                {
                    picPrescriptionPreview.Image = null;
                    MessageBox.Show("PDF selected. Preview is not available.");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnUploadPrescription_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                string query = @"
                    INSERT INTO Prescription
                    (CustomerID, OrderID, MedicineName, UploadDate, Status, FilePath, AdminRemark)
                    VALUES
                    (@CustomerID, @OrderID, @MedicineName, @UploadDate, @Status, @FilePath, @AdminRemark)";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@OrderID", cmbOrderID.Text);
                    cmd.Parameters.AddWithValue("@MedicineName", cmbMedicineName.Text);
                    cmd.Parameters.AddWithValue("@UploadDate", DateTime.Today);
                    cmd.Parameters.AddWithValue("@Status", "Pending");
                    cmd.Parameters.AddWithValue("@FilePath", selectedFilePath);
                    cmd.Parameters.AddWithValue("@AdminRemark", txtPrescriptionNotes.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Prescription uploaded successfully.");

                LoadUploadedPrescriptions();
                ClearFields();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(cmbOrderID.Text))
            {
                ShowWarning("Please select order ID.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbMedicineName.Text))
            {
                ShowWarning("Please select medicine name.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(selectedFilePath))
            {
                ShowWarning("Please browse prescription file.");
                return false;
            }

            return true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            cmbOrderID.SelectedIndex = -1;
            cmbMedicineName.SelectedIndex = -1;
            txtPrescriptionStatus.Text = "Pending";
            txtPrescriptionNotes.Clear();
            txtFilePath.Clear();

            selectedFilePath = "";
            picPrescriptionPreview.Image = null;

            txtPrescriptionStatus.ReadOnly = true;
            txtFilePath.ReadOnly = true;
        }

        private void btnBackCart_Click(object sender, EventArgs e)
        {
            new frmCart().Show();
            Close();
        }

        private void btnBackOrder_Click(object sender, EventArgs e)
        {
            new frmPlaceOrder().Show();
            Close();
        }

        private void picPrescriptionPreview_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedFilePath))
            {
                ShowWarning("No prescription file selected.");
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(selectedFilePath);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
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
