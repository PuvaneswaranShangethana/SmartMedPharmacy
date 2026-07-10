namespace SmartMedPharmacy.Admin
{
    partial class frmLowStockAlerts
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label18 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlOutOfStockCount = new System.Windows.Forms.Panel();
            this.lblOutOfStock = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlCriticalStockCount = new System.Windows.Forms.Panel();
            this.lblCriticalStock = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlLowStockCount = new System.Windows.Forms.Panel();
            this.lblLowStockMedicines = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnGoToMedicine = new System.Windows.Forms.Button();
            this.pnlLowStockTable = new System.Windows.Forms.Panel();
            this.dgvLowStockMedicines = new System.Windows.Forms.DataGridView();
            this.label15 = new System.Windows.Forms.Label();
            this.pnlLowStockFilter = new System.Windows.Forms.Panel();
            this.cmbStockLevel = new System.Windows.Forms.ComboBox();
            this.txtSearchMedicine = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlMainContent.SuspendLayout();
            this.pnlOutOfStockCount.SuspendLayout();
            this.pnlCriticalStockCount.SuspendLayout();
            this.pnlLowStockCount.SuspendLayout();
            this.pnlLowStockTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStockMedicines)).BeginInit();
            this.pnlLowStockFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label18.Location = new System.Drawing.Point(489, 54);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(87, 20);
            this.label18.TabIndex = 15;
            this.label18.Text = "Stock Level";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label6.Location = new System.Drawing.Point(220, 54);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "Category";
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClearSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSearch.ForeColor = System.Drawing.Color.White;
            this.btnClearSearch.Location = new System.Drawing.Point(796, 52);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(110, 34);
            this.btnClearSearch.TabIndex = 13;
            this.btnClearSearch.Text = "CLEAR";
            this.btnClearSearch.UseVisualStyleBackColor = false;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(796, 11);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(110, 34);
            this.btnGenerateReport.TabIndex = 12;
            this.btnGenerateReport.Text = "GENERATE";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label5.Location = new System.Drawing.Point(3, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(176, 30);
            this.label5.TabIndex = 11;
            this.label5.Text = "Low Stock Filter";
            // 
            // cmbCategory
            // 
            this.cmbCategory.AutoCompleteCustomSource.AddRange(new string[] {
            "All Categories",
            "Painkiller",
            "Antibiotic",
            "Vitamin",
            "Cold and Flu",
            "Allergy",
            "Diabetes",
            "Blood Pressure",
            "Skin Care",
            "First Aid",
            "Prescription Medicine",
            "Other"});
            this.cmbCategory.BackColor = System.Drawing.Color.White;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "All Categories",
            "Painkiller",
            "Antibiotic",
            "Vitamin",
            "Cold and Flu",
            "Allergy",
            "Diabetes",
            "Blood Pressure",
            "Skin Care",
            "First Aid",
            "Prescription Medicine",
            "Other"});
            this.cmbCategory.Location = new System.Drawing.Point(301, 50);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(180, 28);
            this.cmbCategory.TabIndex = 7;
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlMainContent.Controls.Add(this.pnlOutOfStockCount);
            this.pnlMainContent.Controls.Add(this.btnRefresh);
            this.pnlMainContent.Controls.Add(this.pnlCriticalStockCount);
            this.pnlMainContent.Controls.Add(this.btnClear);
            this.pnlMainContent.Controls.Add(this.btnExport);
            this.pnlMainContent.Controls.Add(this.pnlLowStockCount);
            this.pnlMainContent.Controls.Add(this.btnGoToMedicine);
            this.pnlMainContent.Controls.Add(this.pnlLowStockTable);
            this.pnlMainContent.Controls.Add(this.pnlLowStockFilter);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 20;
            // 
            // pnlOutOfStockCount
            // 
            this.pnlOutOfStockCount.BackColor = System.Drawing.Color.White;
            this.pnlOutOfStockCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOutOfStockCount.Controls.Add(this.lblOutOfStock);
            this.pnlOutOfStockCount.Controls.Add(this.label13);
            this.pnlOutOfStockCount.Location = new System.Drawing.Point(646, 106);
            this.pnlOutOfStockCount.Name = "pnlOutOfStockCount";
            this.pnlOutOfStockCount.Size = new System.Drawing.Size(285, 90);
            this.pnlOutOfStockCount.TabIndex = 15;
            // 
            // lblOutOfStock
            // 
            this.lblOutOfStock.AutoSize = true;
            this.lblOutOfStock.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutOfStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblOutOfStock.Location = new System.Drawing.Point(131, 32);
            this.lblOutOfStock.Name = "lblOutOfStock";
            this.lblOutOfStock.Size = new System.Drawing.Size(43, 50);
            this.lblOutOfStock.TabIndex = 6;
            this.lblOutOfStock.Text = "0";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label13.Location = new System.Drawing.Point(95, 4);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(104, 23);
            this.label13.TabIndex = 5;
            this.label13.Text = "Out of Stock";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(125, 484);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 38);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "REFRESH";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlCriticalStockCount
            // 
            this.pnlCriticalStockCount.BackColor = System.Drawing.Color.White;
            this.pnlCriticalStockCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCriticalStockCount.Controls.Add(this.lblCriticalStock);
            this.pnlCriticalStockCount.Controls.Add(this.label11);
            this.pnlCriticalStockCount.Location = new System.Drawing.Point(329, 106);
            this.pnlCriticalStockCount.Name = "pnlCriticalStockCount";
            this.pnlCriticalStockCount.Size = new System.Drawing.Size(285, 90);
            this.pnlCriticalStockCount.TabIndex = 13;
            // 
            // lblCriticalStock
            // 
            this.lblCriticalStock.AutoSize = true;
            this.lblCriticalStock.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCriticalStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCriticalStock.Location = new System.Drawing.Point(131, 32);
            this.lblCriticalStock.Name = "lblCriticalStock";
            this.lblCriticalStock.Size = new System.Drawing.Size(43, 50);
            this.lblCriticalStock.TabIndex = 6;
            this.lblCriticalStock.Text = "0";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label11.Location = new System.Drawing.Point(94, 4);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(107, 23);
            this.label11.TabIndex = 5;
            this.label11.Text = "Critical Stock";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(465, 484);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 38);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(295, 484);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 38);
            this.btnExport.TabIndex = 8;
            this.btnExport.Text = "EXPORT EXCEL";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // pnlLowStockCount
            // 
            this.pnlLowStockCount.BackColor = System.Drawing.Color.White;
            this.pnlLowStockCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLowStockCount.Controls.Add(this.lblLowStockMedicines);
            this.pnlLowStockCount.Controls.Add(this.label8);
            this.pnlLowStockCount.Location = new System.Drawing.Point(12, 106);
            this.pnlLowStockCount.Name = "pnlLowStockCount";
            this.pnlLowStockCount.Size = new System.Drawing.Size(285, 90);
            this.pnlLowStockCount.TabIndex = 12;
            // 
            // lblLowStockMedicines
            // 
            this.lblLowStockMedicines.AutoSize = true;
            this.lblLowStockMedicines.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowStockMedicines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblLowStockMedicines.Location = new System.Drawing.Point(125, 32);
            this.lblLowStockMedicines.Name = "lblLowStockMedicines";
            this.lblLowStockMedicines.Size = new System.Drawing.Size(43, 50);
            this.lblLowStockMedicines.TabIndex = 4;
            this.lblLowStockMedicines.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label8.Location = new System.Drawing.Point(58, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(166, 23);
            this.label8.TabIndex = 3;
            this.label8.Text = "Low Stock Medicines";
            // 
            // btnGoToMedicine
            // 
            this.btnGoToMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnGoToMedicine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoToMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToMedicine.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGoToMedicine.ForeColor = System.Drawing.Color.White;
            this.btnGoToMedicine.Location = new System.Drawing.Point(635, 484);
            this.btnGoToMedicine.Name = "btnGoToMedicine";
            this.btnGoToMedicine.Size = new System.Drawing.Size(189, 38);
            this.btnGoToMedicine.TabIndex = 9;
            this.btnGoToMedicine.Text = "MANAGE MEDICINE";
            this.btnGoToMedicine.UseVisualStyleBackColor = false;
            this.btnGoToMedicine.Click += new System.EventHandler(this.btnGoToMedicine_Click);
            // 
            // pnlLowStockTable
            // 
            this.pnlLowStockTable.BackColor = System.Drawing.Color.White;
            this.pnlLowStockTable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLowStockTable.Controls.Add(this.dgvLowStockMedicines);
            this.pnlLowStockTable.Controls.Add(this.label15);
            this.pnlLowStockTable.Location = new System.Drawing.Point(10, 201);
            this.pnlLowStockTable.Name = "pnlLowStockTable";
            this.pnlLowStockTable.Size = new System.Drawing.Size(920, 277);
            this.pnlLowStockTable.TabIndex = 11;
            // 
            // dgvLowStockMedicines
            // 
            this.dgvLowStockMedicines.AllowUserToAddRows = false;
            this.dgvLowStockMedicines.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.dgvLowStockMedicines.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLowStockMedicines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLowStockMedicines.BackgroundColor = System.Drawing.Color.White;
            this.dgvLowStockMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLowStockMedicines.EnableHeadersVisualStyles = false;
            this.dgvLowStockMedicines.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.dgvLowStockMedicines.Location = new System.Drawing.Point(19, 50);
            this.dgvLowStockMedicines.MultiSelect = false;
            this.dgvLowStockMedicines.Name = "dgvLowStockMedicines";
            this.dgvLowStockMedicines.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLowStockMedicines.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLowStockMedicines.RowHeadersVisible = false;
            this.dgvLowStockMedicines.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvLowStockMedicines.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLowStockMedicines.RowTemplate.Height = 24;
            this.dgvLowStockMedicines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStockMedicines.Size = new System.Drawing.Size(880, 215);
            this.dgvLowStockMedicines.TabIndex = 26;
            this.dgvLowStockMedicines.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLowStockMedicines_CellContentClick);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label15.Location = new System.Drawing.Point(6, 3);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(260, 30);
            this.label15.TabIndex = 11;
            this.label15.Text = "Low Stock Medicine List";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlLowStockFilter
            // 
            this.pnlLowStockFilter.BackColor = System.Drawing.Color.White;
            this.pnlLowStockFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLowStockFilter.Controls.Add(this.cmbStockLevel);
            this.pnlLowStockFilter.Controls.Add(this.txtSearchMedicine);
            this.pnlLowStockFilter.Controls.Add(this.label18);
            this.pnlLowStockFilter.Controls.Add(this.label6);
            this.pnlLowStockFilter.Controls.Add(this.btnClearSearch);
            this.pnlLowStockFilter.Controls.Add(this.btnGenerateReport);
            this.pnlLowStockFilter.Controls.Add(this.label5);
            this.pnlLowStockFilter.Controls.Add(this.cmbCategory);
            this.pnlLowStockFilter.Controls.Add(this.label7);
            this.pnlLowStockFilter.Location = new System.Drawing.Point(12, 6);
            this.pnlLowStockFilter.Name = "pnlLowStockFilter";
            this.pnlLowStockFilter.Size = new System.Drawing.Size(920, 95);
            this.pnlLowStockFilter.TabIndex = 1;
            // 
            // cmbStockLevel
            // 
            this.cmbStockLevel.AutoCompleteCustomSource.AddRange(new string[] {
            "All Categories",
            "Painkiller",
            "Antibiotic",
            "Vitamin",
            "Cold and Flu",
            "Allergy",
            "Diabetes",
            "Blood Pressure",
            "Skin Care",
            "First Aid",
            "Prescription Medicine",
            "Other"});
            this.cmbStockLevel.BackColor = System.Drawing.Color.White;
            this.cmbStockLevel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStockLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbStockLevel.FormattingEnabled = true;
            this.cmbStockLevel.Items.AddRange(new object[] {
            "All Low Stock",
            "Low Stock",
            "Critical Stock",
            "Out of Stock"});
            this.cmbStockLevel.Location = new System.Drawing.Point(584, 50);
            this.cmbStockLevel.Name = "cmbStockLevel";
            this.cmbStockLevel.Size = new System.Drawing.Size(180, 28);
            this.cmbStockLevel.TabIndex = 21;
            // 
            // txtSearchMedicine
            // 
            this.txtSearchMedicine.BackColor = System.Drawing.Color.White;
            this.txtSearchMedicine.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtSearchMedicine.Location = new System.Drawing.Point(415, 8);
            this.txtSearchMedicine.Name = "txtSearchMedicine";
            this.txtSearchMedicine.Size = new System.Drawing.Size(260, 27);
            this.txtSearchMedicine.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label7.Location = new System.Drawing.Point(220, 11);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(158, 20);
            this.label7.TabIndex = 2;
            this.label7.Text = "Medicine Name / Tag";
            // 
            // frmLowStockAlerts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Name = "frmLowStockAlerts";
            this.Text = "SmartMed Pharmacy - Low Stock Alerts";
            this.Load += new System.EventHandler(this.frmLowStockAlerts_Load);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlOutOfStockCount.ResumeLayout(false);
            this.pnlOutOfStockCount.PerformLayout();
            this.pnlCriticalStockCount.ResumeLayout(false);
            this.pnlCriticalStockCount.PerformLayout();
            this.pnlLowStockCount.ResumeLayout(false);
            this.pnlLowStockCount.PerformLayout();
            this.pnlLowStockTable.ResumeLayout(false);
            this.pnlLowStockTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStockMedicines)).EndInit();
            this.pnlLowStockFilter.ResumeLayout(false);
            this.pnlLowStockFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlOutOfStockCount;
        private System.Windows.Forms.Label lblOutOfStock;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlCriticalStockCount;
        private System.Windows.Forms.Label lblCriticalStock;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel pnlLowStockCount;
        private System.Windows.Forms.Label lblLowStockMedicines;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnGoToMedicine;
        private System.Windows.Forms.Panel pnlLowStockTable;
        private System.Windows.Forms.DataGridView dgvLowStockMedicines;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel pnlLowStockFilter;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSearchMedicine;
        private System.Windows.Forms.ComboBox cmbStockLevel;
    }
}