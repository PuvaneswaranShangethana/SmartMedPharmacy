namespace SmartMedPharmacy.Admin
{
    partial class frmExpiryAlerts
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
            this.label4 = new System.Windows.Forms.Label();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnlValidMedicineCount = new System.Windows.Forms.Panel();
            this.lblValidMedicines = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlNearExpiryCount = new System.Windows.Forms.Panel();
            this.lblNearExpiryMedicines = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlExpiredCount = new System.Windows.Forms.Panel();
            this.lblExpiredMedicines = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnGoToMedicine = new System.Windows.Forms.Button();
            this.pnlExpiryTable = new System.Windows.Forms.Panel();
            this.dgvExpiryMedicines = new System.Windows.Forms.DataGridView();
            this.label15 = new System.Windows.Forms.Label();
            this.pnlExpiryFilter = new System.Windows.Forms.Panel();
            this.cmbExpiryStatus = new System.Windows.Forms.ComboBox();
            this.txtSearchMedicine = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlMainContent.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlValidMedicineCount.SuspendLayout();
            this.pnlNearExpiryCount.SuspendLayout();
            this.pnlExpiredCount.SuspendLayout();
            this.pnlExpiryTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpiryMedicines)).BeginInit();
            this.pnlExpiryFilter.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label4.Location = new System.Drawing.Point(649, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 23);
            this.label4.TabIndex = 1;
            this.label4.Text = "Welcome, Admin";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlMainContent.Controls.Add(this.panel2);
            this.pnlMainContent.Controls.Add(this.pnlHeader);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 23;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.panel2.Controls.Add(this.pnlValidMedicineCount);
            this.panel2.Controls.Add(this.btnRefresh);
            this.panel2.Controls.Add(this.pnlNearExpiryCount);
            this.panel2.Controls.Add(this.btnClear);
            this.panel2.Controls.Add(this.btnExport);
            this.panel2.Controls.Add(this.pnlExpiredCount);
            this.panel2.Controls.Add(this.btnGoToMedicine);
            this.panel2.Controls.Add(this.pnlExpiryTable);
            this.panel2.Controls.Add(this.pnlExpiryFilter);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(944, 556);
            this.panel2.TabIndex = 25;
            // 
            // pnlValidMedicineCount
            // 
            this.pnlValidMedicineCount.BackColor = System.Drawing.Color.White;
            this.pnlValidMedicineCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlValidMedicineCount.Controls.Add(this.lblValidMedicines);
            this.pnlValidMedicineCount.Controls.Add(this.label13);
            this.pnlValidMedicineCount.Location = new System.Drawing.Point(646, 112);
            this.pnlValidMedicineCount.Name = "pnlValidMedicineCount";
            this.pnlValidMedicineCount.Size = new System.Drawing.Size(285, 90);
            this.pnlValidMedicineCount.TabIndex = 33;
            // 
            // lblValidMedicines
            // 
            this.lblValidMedicines.AutoSize = true;
            this.lblValidMedicines.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValidMedicines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblValidMedicines.Location = new System.Drawing.Point(125, 32);
            this.lblValidMedicines.Name = "lblValidMedicines";
            this.lblValidMedicines.Size = new System.Drawing.Size(43, 50);
            this.lblValidMedicines.TabIndex = 6;
            this.lblValidMedicines.Text = "0";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label13.Location = new System.Drawing.Point(82, 4);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(128, 23);
            this.label13.TabIndex = 5;
            this.label13.Text = "Valid Medicines";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(116, 508);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 38);
            this.btnRefresh.TabIndex = 26;
            this.btnRefresh.Text = "REFRESH";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlNearExpiryCount
            // 
            this.pnlNearExpiryCount.BackColor = System.Drawing.Color.White;
            this.pnlNearExpiryCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNearExpiryCount.Controls.Add(this.lblNearExpiryMedicines);
            this.pnlNearExpiryCount.Controls.Add(this.label11);
            this.pnlNearExpiryCount.Location = new System.Drawing.Point(329, 112);
            this.pnlNearExpiryCount.Name = "pnlNearExpiryCount";
            this.pnlNearExpiryCount.Size = new System.Drawing.Size(285, 90);
            this.pnlNearExpiryCount.TabIndex = 32;
            // 
            // lblNearExpiryMedicines
            // 
            this.lblNearExpiryMedicines.AutoSize = true;
            this.lblNearExpiryMedicines.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNearExpiryMedicines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblNearExpiryMedicines.Location = new System.Drawing.Point(125, 32);
            this.lblNearExpiryMedicines.Name = "lblNearExpiryMedicines";
            this.lblNearExpiryMedicines.Size = new System.Drawing.Size(43, 50);
            this.lblNearExpiryMedicines.TabIndex = 6;
            this.lblNearExpiryMedicines.Text = "0";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label11.Location = new System.Drawing.Point(57, 4);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(178, 23);
            this.label11.TabIndex = 5;
            this.label11.Text = "Near Expiry Medicines";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(456, 508);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 38);
            this.btnClear.TabIndex = 29;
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
            this.btnExport.Location = new System.Drawing.Point(286, 508);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 38);
            this.btnExport.TabIndex = 27;
            this.btnExport.Text = "EXPORT EXCEL";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // pnlExpiredCount
            // 
            this.pnlExpiredCount.BackColor = System.Drawing.Color.White;
            this.pnlExpiredCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlExpiredCount.Controls.Add(this.lblExpiredMedicines);
            this.pnlExpiredCount.Controls.Add(this.label8);
            this.pnlExpiredCount.Location = new System.Drawing.Point(12, 112);
            this.pnlExpiredCount.Name = "pnlExpiredCount";
            this.pnlExpiredCount.Size = new System.Drawing.Size(285, 90);
            this.pnlExpiredCount.TabIndex = 31;
            // 
            // lblExpiredMedicines
            // 
            this.lblExpiredMedicines.AutoSize = true;
            this.lblExpiredMedicines.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpiredMedicines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblExpiredMedicines.Location = new System.Drawing.Point(122, 32);
            this.lblExpiredMedicines.Name = "lblExpiredMedicines";
            this.lblExpiredMedicines.Size = new System.Drawing.Size(43, 50);
            this.lblExpiredMedicines.TabIndex = 4;
            this.lblExpiredMedicines.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label8.Location = new System.Drawing.Point(70, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(147, 23);
            this.label8.TabIndex = 3;
            this.label8.Text = "Expired Medicines";
            // 
            // btnGoToMedicine
            // 
            this.btnGoToMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnGoToMedicine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoToMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToMedicine.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGoToMedicine.ForeColor = System.Drawing.Color.White;
            this.btnGoToMedicine.Location = new System.Drawing.Point(626, 508);
            this.btnGoToMedicine.Name = "btnGoToMedicine";
            this.btnGoToMedicine.Size = new System.Drawing.Size(189, 38);
            this.btnGoToMedicine.TabIndex = 28;
            this.btnGoToMedicine.Text = "MANAGE MEDICINE";
            this.btnGoToMedicine.UseVisualStyleBackColor = false;
            this.btnGoToMedicine.Click += new System.EventHandler(this.btnGoToMedicine_Click);
            // 
            // pnlExpiryTable
            // 
            this.pnlExpiryTable.BackColor = System.Drawing.Color.White;
            this.pnlExpiryTable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlExpiryTable.Controls.Add(this.dgvExpiryMedicines);
            this.pnlExpiryTable.Controls.Add(this.label15);
            this.pnlExpiryTable.Location = new System.Drawing.Point(10, 211);
            this.pnlExpiryTable.Name = "pnlExpiryTable";
            this.pnlExpiryTable.Size = new System.Drawing.Size(920, 286);
            this.pnlExpiryTable.TabIndex = 30;
            // 
            // dgvExpiryMedicines
            // 
            this.dgvExpiryMedicines.AllowUserToAddRows = false;
            this.dgvExpiryMedicines.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.dgvExpiryMedicines.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvExpiryMedicines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExpiryMedicines.BackgroundColor = System.Drawing.Color.White;
            this.dgvExpiryMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpiryMedicines.EnableHeadersVisualStyles = false;
            this.dgvExpiryMedicines.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.dgvExpiryMedicines.Location = new System.Drawing.Point(19, 50);
            this.dgvExpiryMedicines.MultiSelect = false;
            this.dgvExpiryMedicines.Name = "dgvExpiryMedicines";
            this.dgvExpiryMedicines.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvExpiryMedicines.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvExpiryMedicines.RowHeadersVisible = false;
            this.dgvExpiryMedicines.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvExpiryMedicines.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvExpiryMedicines.RowTemplate.Height = 24;
            this.dgvExpiryMedicines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExpiryMedicines.Size = new System.Drawing.Size(880, 231);
            this.dgvExpiryMedicines.TabIndex = 26;
            this.dgvExpiryMedicines.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExpiryMedicines_CellContentClick);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label15.Location = new System.Drawing.Point(6, 3);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(222, 30);
            this.label15.TabIndex = 11;
            this.label15.Text = "Expiry Medicine List";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlExpiryFilter
            // 
            this.pnlExpiryFilter.BackColor = System.Drawing.Color.White;
            this.pnlExpiryFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlExpiryFilter.Controls.Add(this.cmbExpiryStatus);
            this.pnlExpiryFilter.Controls.Add(this.txtSearchMedicine);
            this.pnlExpiryFilter.Controls.Add(this.label18);
            this.pnlExpiryFilter.Controls.Add(this.label9);
            this.pnlExpiryFilter.Controls.Add(this.btnClearSearch);
            this.pnlExpiryFilter.Controls.Add(this.btnGenerateReport);
            this.pnlExpiryFilter.Controls.Add(this.label10);
            this.pnlExpiryFilter.Controls.Add(this.cmbCategory);
            this.pnlExpiryFilter.Controls.Add(this.label12);
            this.pnlExpiryFilter.Location = new System.Drawing.Point(12, 5);
            this.pnlExpiryFilter.Name = "pnlExpiryFilter";
            this.pnlExpiryFilter.Size = new System.Drawing.Size(920, 95);
            this.pnlExpiryFilter.TabIndex = 25;
            // 
            // cmbExpiryStatus
            // 
            this.cmbExpiryStatus.AutoCompleteCustomSource.AddRange(new string[] {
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
            this.cmbExpiryStatus.BackColor = System.Drawing.Color.White;
            this.cmbExpiryStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbExpiryStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbExpiryStatus.FormattingEnabled = true;
            this.cmbExpiryStatus.Items.AddRange(new object[] {
            "All Status",
            "Expired",
            "Near Expiry",
            "Valid"});
            this.cmbExpiryStatus.Location = new System.Drawing.Point(568, 50);
            this.cmbExpiryStatus.Name = "cmbExpiryStatus";
            this.cmbExpiryStatus.Size = new System.Drawing.Size(180, 28);
            this.cmbExpiryStatus.TabIndex = 21;
            // 
            // txtSearchMedicine
            // 
            this.txtSearchMedicine.BackColor = System.Drawing.Color.White;
            this.txtSearchMedicine.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtSearchMedicine.Location = new System.Drawing.Point(388, 8);
            this.txtSearchMedicine.Name = "txtSearchMedicine";
            this.txtSearchMedicine.Size = new System.Drawing.Size(260, 27);
            this.txtSearchMedicine.TabIndex = 20;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label18.Location = new System.Drawing.Point(460, 54);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(101, 20);
            this.label18.TabIndex = 15;
            this.label18.Text = "Expiry Status";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label9.Location = new System.Drawing.Point(193, 54);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 20);
            this.label9.TabIndex = 14;
            this.label9.Text = "Category";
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
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label10.Location = new System.Drawing.Point(3, 5);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(138, 30);
            this.label10.TabIndex = 11;
            this.label10.Text = "Expiry Filter";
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
            this.cmbCategory.Location = new System.Drawing.Point(273, 50);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(180, 28);
            this.cmbCategory.TabIndex = 7;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label12.Location = new System.Drawing.Point(193, 11);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(158, 20);
            this.label12.TabIndex = 2;
            this.label12.Text = "Medicine Name / Tag";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.label4);
            this.pnlHeader.Controls.Add(this.label3);
            this.pnlHeader.Location = new System.Drawing.Point(220, 3);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(962, 70);
            this.pnlHeader.TabIndex = 22;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(359, 41);
            this.label3.TabIndex = 0;
            this.label3.Text = "Prescription Verification";
            // 
            // frmExpiryAlerts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmExpiryAlerts";
            this.Text = "SmartMed Pharmacy - Expiry Alerts";
            this.Load += new System.EventHandler(this.frmExpiryAlerts_Load);
            this.pnlMainContent.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.pnlValidMedicineCount.ResumeLayout(false);
            this.pnlValidMedicineCount.PerformLayout();
            this.pnlNearExpiryCount.ResumeLayout(false);
            this.pnlNearExpiryCount.PerformLayout();
            this.pnlExpiredCount.ResumeLayout(false);
            this.pnlExpiredCount.PerformLayout();
            this.pnlExpiryTable.ResumeLayout(false);
            this.pnlExpiryTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpiryMedicines)).EndInit();
            this.pnlExpiryFilter.ResumeLayout(false);
            this.pnlExpiryFilter.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pnlValidMedicineCount;
        private System.Windows.Forms.Label lblValidMedicines;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlNearExpiryCount;
        private System.Windows.Forms.Label lblNearExpiryMedicines;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel pnlExpiredCount;
        private System.Windows.Forms.Label lblExpiredMedicines;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnGoToMedicine;
        private System.Windows.Forms.Panel pnlExpiryTable;
        private System.Windows.Forms.DataGridView dgvExpiryMedicines;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel pnlExpiryFilter;
        private System.Windows.Forms.ComboBox cmbExpiryStatus;
        private System.Windows.Forms.TextBox txtSearchMedicine;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label label12;
    }
}