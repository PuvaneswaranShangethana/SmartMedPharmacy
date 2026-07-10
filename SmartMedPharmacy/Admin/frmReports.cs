using System;
using System.IO;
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
    public partial class frmReports : Form
    {
        private readonly string connectionString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;";

        private DataTable reportTable = new DataTable();

        public frmReports()
        {
            InitializeComponent();
        }


        private void frmReports_Load(object sender, EventArgs e)
        {
            LoadReportTypes();
            LoadSummary();
        }

        private void LoadReportTypes()
        {
            cmbReportType.Items.Clear();

            cmbReportType.Items.Add("Sales Report");
            cmbReportType.Items.Add("Order Report");
            cmbReportType.Items.Add("Medicine Report");
            cmbReportType.Items.Add("Low Stock Report");
            cmbReportType.Items.Add("Expiry Report");

            cmbReportType.SelectedIndex = 0;
        }

        private void LoadSummary()
        {
            lblTotalSales.Text = "Rs. " + GetValue(
                "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE OrderStatus='Delivered'");

            lblTotalOrders.Text = GetValue("SELECT COUNT(*) FROM Orders");
            lblTotalMedicines.Text = GetValue("SELECT COUNT(*) FROM Medicine");
            lblLowStock.Text = GetValue("SELECT COUNT(*) FROM Medicine WHERE Stock < 50");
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

                    decimal number;

                    if (decimal.TryParse(result.ToString(), out number))
                        return number.ToString("0.00");

                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "0";
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            if (reportTable.Rows.Count == 0)
            {
                ShowWarning("Please generate a report first.");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Text Report (*.txt)|*.txt";
            save.FileName = cmbReportType.Text + ".txt";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SmartMed Pharmacy");
                sb.AppendLine(cmbReportType.Text);
                sb.AppendLine("Date: " + DateTime.Now.ToString("yyyy-MM-dd"));
                sb.AppendLine("----------------------------------------");

                foreach (DataColumn column in reportTable.Columns)
                    sb.Append(column.ColumnName + "\t");

                sb.AppendLine();

                foreach (DataRow row in reportTable.Rows)
                {
                    foreach (DataColumn column in reportTable.Columns)
                        sb.Append(row[column].ToString() + "\t");

                    sb.AppendLine();
                }

                File.WriteAllText(save.FileName, sb.ToString());
                MessageBox.Show("Report exported successfully.");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (reportTable.Rows.Count == 0)
            {
                ShowWarning("Please generate a report first.");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel CSV File (*.csv)|*.csv";
            save.FileName = cmbReportType.Text + ".csv";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < reportTable.Columns.Count; i++)
                {
                    sb.Append(reportTable.Columns[i].ColumnName);

                    if (i < reportTable.Columns.Count - 1)
                        sb.Append(",");
                }

                sb.AppendLine();

                foreach (DataRow row in reportTable.Rows)
                {
                    for (int i = 0; i < reportTable.Columns.Count; i++)
                    {
                        sb.Append(row[i].ToString());

                        if (i < reportTable.Columns.Count - 1)
                            sb.Append(",");
                    }

                    sb.AppendLine();
                }

                File.WriteAllText(save.FileName, sb.ToString());
                MessageBox.Show("Excel file exported successfully.");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (reportTable.Rows.Count == 0)
            {
                ShowWarning("Please generate a report first.");
                return;
            }

            MessageBox.Show(
                "Print function can be added later.\nPlease export the report first.",
                "Print Report",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearReport();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbReportType.Text))
            {
                ShowWarning("Please select report type.");
                return;
            }

            GenerateReport();
        }
        private void GenerateReport()
        {
            string query = GetReportQuery();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    reportTable = new DataTable();
                    adapter.Fill(reportTable);

                    dgvReportResults.DataSource = reportTable;
                    lblRecords.Text = "Records: " + reportTable.Rows.Count;

                    LoadSummary();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private string GetReportQuery()
        {
            string fromDate = dtpDateFrom.Value.ToString("yyyy-MM-dd");
            string toDate = dtpDateTo.Value.ToString("yyyy-MM-dd");

            if (cmbReportType.Text == "Sales Report")
            {
                return @"
                    SELECT
                        O.OrderID,
                        C.FullName AS CustomerName,
                        O.OrderDate,
                        O.TotalAmount,
                        O.OrderStatus
                    FROM Orders O
                    INNER JOIN Customer C ON O.CustomerID = C.CustomerID
                    WHERE O.OrderStatus = 'Delivered'
                    AND CAST(O.OrderDate AS DATE) BETWEEN '" + fromDate + "' AND '" + toDate + @"'
                    ORDER BY O.OrderID ASC";
            }

            if (cmbReportType.Text == "Order Report")
            {
                return @"
                    SELECT
                        O.OrderID,
                        C.FullName AS CustomerName,
                        O.OrderDate,
                        O.TotalAmount,
                        O.OrderStatus
                    FROM Orders O
                    INNER JOIN Customer C ON O.CustomerID = C.CustomerID
                    WHERE CAST(O.OrderDate AS DATE) BETWEEN '" + fromDate + "' AND '" + toDate + @"'
                    ORDER BY O.OrderID ASC";
            }

            if (cmbReportType.Text == "Medicine Report")
            {
                return @"
                    SELECT
                        MedicineID,
                        MedicineName,
                        Category,
                        Price,
                        Stock,
                        ExpiryDate
                    FROM Medicine
                    ORDER BY MedicineID ASC";
            }

            if (cmbReportType.Text == "Low Stock Report")
            {
                return @"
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
            }

            return @"
                SELECT
                    MedicineID,
                    MedicineName,
                    Category,
                    Price,
                    Stock,
                    ExpiryDate
                FROM Medicine
                WHERE ExpiryDate <= DATEADD(MONTH,3,GETDATE())
                ORDER BY ExpiryDate ASC";
        }
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            ClearReport();
        }

        private void ClearReport()
        {
            cmbReportType.SelectedIndex = 0;
            dtpDateFrom.Value = DateTime.Today;
            dtpDateTo.Value = DateTime.Today;

            reportTable.Clear();
            dgvReportResults.DataSource = null;
            lblRecords.Text = "Records: 0";

            LoadSummary();
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvReportResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
