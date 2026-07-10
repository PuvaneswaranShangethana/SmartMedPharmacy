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
    public partial class frmMedicineDetails : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private readonly int customerId = 1;
        private int medicineId = 1;
        private int availableStock = 0;
        private bool prescriptionRequired = false;

        public frmMedicineDetails()
        {
            InitializeComponent();
        }

        public frmMedicineDetails(int selectedMedicineId)
        {
            InitializeComponent();
            medicineId = selectedMedicineId;
        }

        private void frmMedicineDetails_Load(object sender, EventArgs e)
        {
            LoadMedicineDetails();
        }

        private void LoadMedicineDetails()
        {
            try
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
                        Description
                    FROM Medicine
                    WHERE MedicineID = @MedicineID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MedicineID", medicineId);
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Medicine not found.");
                            ClearMedicineDetails();
                            return;
                        }

                        availableStock = Convert.ToInt32(reader["Stock"]);
                        prescriptionRequired = Convert.ToBoolean(reader["PrescriptionRequired"]);

                        lblMedicineName.Text = "Medicine Name: " + reader["MedicineName"].ToString();
                        lblCategory.Text = "Category: " + reader["Category"].ToString();
                        lblDosage.Text = "Dosage: " + reader["Dosage"].ToString();
                        lblPrice.Text = "Price: Rs. " + Convert.ToDecimal(reader["Price"]).ToString("0.00");
                        lblAvailableStock.Text = "Available Stock: " + availableStock.ToString();
                        lblSupplier.Text = "Supplier: " + reader["Supplier"].ToString();

                        lblExpiryDate.Text = "Expiry Date: " +
                            Convert.ToDateTime(reader["ExpiryDate"]).ToString("yyyy-MM-dd");

                        lblPrescriptionRequired.Text = prescriptionRequired
                            ? "Prescription Required: Yes"
                            : "Prescription Required: No";

                        lblDescription.Text = reader["Description"] == DBNull.Value
                            ? "Medicine description"
                            : reader["Description"].ToString();

                        LoadDefaultImage();
                        SetQuantityControl();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void SetQuantityControl()
        {
            if (availableStock <= 0)
            {
                numQuantity.Minimum = 0;
                numQuantity.Maximum = 0;
                numQuantity.Value = 0;
                btnAddToCart.Enabled = false;
                return;
            }

            numQuantity.Minimum = 1;
            numQuantity.Maximum = availableStock;
            numQuantity.Value = 1;
            btnAddToCart.Enabled = true;
        }

        private void LoadDefaultImage()
        {
            try
            {
                picMedicine.SizeMode = PictureBoxSizeMode.Zoom;

                string imagePath = Path.Combine(Application.StartupPath, "Images", "default.png");

                if (File.Exists(imagePath))
                    picMedicine.Image = Image.FromFile(imagePath);
                else
                    picMedicine.Image = null;
            }
            catch
            {
                picMedicine.Image = null;
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (availableStock <= 0)
            {
                ShowWarning("This medicine is out of stock.");
                return;
            }

            if (numQuantity.Value <= 0)
            {
                ShowWarning("Please enter a valid quantity.");
                return;
            }

            if (prescriptionRequired)
            {
                ShowWarning("This medicine requires a prescription. Please upload prescription first.");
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
                    cmd.Parameters.AddWithValue("@MedicineID", medicineId);
                    cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(numQuantity.Value));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Medicine added to cart successfully.");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnUploadPrescription_Click(object sender, EventArgs e)
        {
            new frmPrescriptionUpload().Show();
        }

        private void btnBackSearch_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void picMedicine_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Medicine image preview is not available.",
                "Medicine Image",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ClearMedicineDetails()
        {
            lblMedicineName.Text = "Medicine Name: -";
            lblCategory.Text = "Category: -";
            lblDosage.Text = "Dosage: -";
            lblPrice.Text = "Price: Rs. 0.00";
            lblAvailableStock.Text = "Available Stock: -";
            lblSupplier.Text = "Supplier: -";
            lblExpiryDate.Text = "Expiry Date: -";
            lblPrescriptionRequired.Text = "Prescription Required: -";
            lblDescription.Text = "Medicine description";

            numQuantity.Minimum = 0;
            numQuantity.Maximum = 0;
            numQuantity.Value = 0;

            picMedicine.Image = null;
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