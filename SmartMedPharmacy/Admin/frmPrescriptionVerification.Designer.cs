namespace SmartMedPharmacy.Admin
{
    partial class frmPrescriptionVerification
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
            this.label7 = new System.Windows.Forms.Label();
            this.btnRejectPrescription = new System.Windows.Forms.Button();
            this.btnAcceptPrescription = new System.Windows.Forms.Button();
            this.btnOpenFile = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlPrescriptionDetails = new System.Windows.Forms.Panel();
            this.txtMedicineName = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtPrescriptionID = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.cmbVerificationStatus = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpUploadedDate = new System.Windows.Forms.DateTimePicker();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.txtOrderID = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSearchPrescription = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbSearchVerificationStatus = new System.Windows.Forms.ComboBox();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlPrescriptionFile = new System.Windows.Forms.Panel();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.pnlPrescriptionTable = new System.Windows.Forms.Panel();
            this.dgvPrescriptionList = new System.Windows.Forms.DataGridView();
            this.label17 = new System.Windows.Forms.Label();
            this.pnlPrescriptionDetails.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlMainContent.SuspendLayout();
            this.pnlPrescriptionFile.SuspendLayout();
            this.pnlPrescriptionTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptionList)).BeginInit();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label7.Location = new System.Drawing.Point(236, 60);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 20);
            this.label7.TabIndex = 2;
            this.label7.Text = "Verification Status";
            // 
            // btnRejectPrescription
            // 
            this.btnRejectPrescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnRejectPrescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRejectPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectPrescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectPrescription.ForeColor = System.Drawing.Color.White;
            this.btnRejectPrescription.Location = new System.Drawing.Point(589, 44);
            this.btnRejectPrescription.Name = "btnRejectPrescription";
            this.btnRejectPrescription.Size = new System.Drawing.Size(110, 36);
            this.btnRejectPrescription.TabIndex = 9;
            this.btnRejectPrescription.Text = "REJECT";
            this.btnRejectPrescription.UseVisualStyleBackColor = false;
            this.btnRejectPrescription.Click += new System.EventHandler(this.btnRejectPrescription_Click);
            // 
            // btnAcceptPrescription
            // 
            this.btnAcceptPrescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAcceptPrescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAcceptPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcceptPrescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAcceptPrescription.ForeColor = System.Drawing.Color.White;
            this.btnAcceptPrescription.Location = new System.Drawing.Point(416, 44);
            this.btnAcceptPrescription.Name = "btnAcceptPrescription";
            this.btnAcceptPrescription.Size = new System.Drawing.Size(110, 36);
            this.btnAcceptPrescription.TabIndex = 8;
            this.btnAcceptPrescription.Text = "ACCEPT";
            this.btnAcceptPrescription.UseVisualStyleBackColor = false;
            this.btnAcceptPrescription.Click += new System.EventHandler(this.btnAcceptPrescription_Click);
            // 
            // btnOpenFile
            // 
            this.btnOpenFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnOpenFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenFile.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenFile.ForeColor = System.Drawing.Color.White;
            this.btnOpenFile.Location = new System.Drawing.Point(233, 44);
            this.btnOpenFile.Name = "btnOpenFile";
            this.btnOpenFile.Size = new System.Drawing.Size(120, 36);
            this.btnOpenFile.TabIndex = 7;
            this.btnOpenFile.Text = "OPEN FILE";
            this.btnOpenFile.UseVisualStyleBackColor = false;
            this.btnOpenFile.Click += new System.EventHandler(this.btnOpenFile_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(762, 44);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 36);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // pnlPrescriptionDetails
            // 
            this.pnlPrescriptionDetails.BackColor = System.Drawing.Color.White;
            this.pnlPrescriptionDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPrescriptionDetails.Controls.Add(this.txtMedicineName);
            this.pnlPrescriptionDetails.Controls.Add(this.label12);
            this.pnlPrescriptionDetails.Controls.Add(this.txtPrescriptionID);
            this.pnlPrescriptionDetails.Controls.Add(this.label14);
            this.pnlPrescriptionDetails.Controls.Add(this.cmbVerificationStatus);
            this.pnlPrescriptionDetails.Controls.Add(this.label13);
            this.pnlPrescriptionDetails.Controls.Add(this.dtpUploadedDate);
            this.pnlPrescriptionDetails.Controls.Add(this.txtCustomerName);
            this.pnlPrescriptionDetails.Controls.Add(this.txtOrderID);
            this.pnlPrescriptionDetails.Controls.Add(this.label11);
            this.pnlPrescriptionDetails.Controls.Add(this.label10);
            this.pnlPrescriptionDetails.Controls.Add(this.label9);
            this.pnlPrescriptionDetails.Controls.Add(this.label8);
            this.pnlPrescriptionDetails.Location = new System.Drawing.Point(12, 103);
            this.pnlPrescriptionDetails.Name = "pnlPrescriptionDetails";
            this.pnlPrescriptionDetails.Size = new System.Drawing.Size(360, 360);
            this.pnlPrescriptionDetails.TabIndex = 2;
            // 
            // txtMedicineName
            // 
            this.txtMedicineName.BackColor = System.Drawing.Color.White;
            this.txtMedicineName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMedicineName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtMedicineName.Location = new System.Drawing.Point(40, 252);
            this.txtMedicineName.Name = "txtMedicineName";
            this.txtMedicineName.Size = new System.Drawing.Size(300, 30);
            this.txtMedicineName.TabIndex = 24;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label12.Location = new System.Drawing.Point(18, 227);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(114, 20);
            this.label12.TabIndex = 23;
            this.label12.Text = "Medicine Name";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPrescriptionID
            // 
            this.txtPrescriptionID.BackColor = System.Drawing.Color.White;
            this.txtPrescriptionID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrescriptionID.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrescriptionID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtPrescriptionID.Location = new System.Drawing.Point(40, 62);
            this.txtPrescriptionID.Name = "txtPrescriptionID";
            this.txtPrescriptionID.Size = new System.Drawing.Size(300, 30);
            this.txtPrescriptionID.TabIndex = 22;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label14.Location = new System.Drawing.Point(18, 37);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(106, 20);
            this.label14.TabIndex = 21;
            this.label14.Text = "Prescription ID";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbVerificationStatus
            // 
            this.cmbVerificationStatus.AutoCompleteCustomSource.AddRange(new string[] {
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
            this.cmbVerificationStatus.BackColor = System.Drawing.Color.White;
            this.cmbVerificationStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbVerificationStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbVerificationStatus.FormattingEnabled = true;
            this.cmbVerificationStatus.Items.AddRange(new object[] {
            "Pending",
            "Accepted",
            "Rejected"});
            this.cmbVerificationStatus.Location = new System.Drawing.Point(181, 320);
            this.cmbVerificationStatus.Name = "cmbVerificationStatus";
            this.cmbVerificationStatus.Size = new System.Drawing.Size(150, 28);
            this.cmbVerificationStatus.TabIndex = 20;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label13.Location = new System.Drawing.Point(192, 292);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(128, 20);
            this.label13.TabIndex = 19;
            this.label13.Text = "Verification Status";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpUploadedDate
            // 
            this.dtpUploadedDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpUploadedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpUploadedDate.Location = new System.Drawing.Point(29, 319);
            this.dtpUploadedDate.Name = "dtpUploadedDate";
            this.dtpUploadedDate.Size = new System.Drawing.Size(140, 30);
            this.dtpUploadedDate.TabIndex = 17;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BackColor = System.Drawing.Color.White;
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtCustomerName.Location = new System.Drawing.Point(40, 188);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(300, 30);
            this.txtCustomerName.TabIndex = 10;
            // 
            // txtOrderID
            // 
            this.txtOrderID.BackColor = System.Drawing.Color.White;
            this.txtOrderID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOrderID.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrderID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtOrderID.Location = new System.Drawing.Point(40, 126);
            this.txtOrderID.Name = "txtOrderID";
            this.txtOrderID.Size = new System.Drawing.Size(300, 30);
            this.txtOrderID.TabIndex = 9;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label11.Location = new System.Drawing.Point(44, 292);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(111, 20);
            this.label11.TabIndex = 3;
            this.label11.Text = "Uploaded Date";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label10.Location = new System.Drawing.Point(18, 163);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(116, 20);
            this.label10.TabIndex = 2;
            this.label10.Text = "Customer Name";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label9.Location = new System.Drawing.Point(18, 101);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 20);
            this.label9.TabIndex = 1;
            this.label9.Text = "Order ID ";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label8.Location = new System.Drawing.Point(3, 1);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(151, 30);
            this.label8.TabIndex = 0;
            this.label8.Text = "Order Details";
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearch.Controls.Add(this.btnClearSearch);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.label5);
            this.pnlSearch.Controls.Add(this.txtSearchPrescription);
            this.pnlSearch.Controls.Add(this.label6);
            this.pnlSearch.Controls.Add(this.cmbSearchVerificationStatus);
            this.pnlSearch.Controls.Add(this.label7);
            this.pnlSearch.Location = new System.Drawing.Point(12, 6);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(920, 95);
            this.pnlSearch.TabIndex = 1;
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
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(796, 11);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 34);
            this.btnSearch.TabIndex = 12;
            this.btnSearch.Text = "SEARCH";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label5.Location = new System.Drawing.Point(3, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(214, 30);
            this.label5.TabIndex = 11;
            this.label5.Text = "Search Prescription";
            // 
            // txtSearchPrescription
            // 
            this.txtSearchPrescription.BackColor = System.Drawing.Color.White;
            this.txtSearchPrescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchPrescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtSearchPrescription.Location = new System.Drawing.Point(443, 16);
            this.txtSearchPrescription.Name = "txtSearchPrescription";
            this.txtSearchPrescription.Size = new System.Drawing.Size(300, 27);
            this.txtSearchPrescription.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label6.Location = new System.Drawing.Point(236, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(198, 20);
            this.label6.TabIndex = 1;
            this.label6.Text = "Customer Name / Order ID";
            // 
            // cmbSearchVerificationStatus
            // 
            this.cmbSearchVerificationStatus.AutoCompleteCustomSource.AddRange(new string[] {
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
            this.cmbSearchVerificationStatus.BackColor = System.Drawing.Color.White;
            this.cmbSearchVerificationStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSearchVerificationStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbSearchVerificationStatus.FormattingEnabled = true;
            this.cmbSearchVerificationStatus.Items.AddRange(new object[] {
            "All Status",
            "Pending",
            "Accepted",
            "Rejected"});
            this.cmbSearchVerificationStatus.Location = new System.Drawing.Point(443, 56);
            this.cmbSearchVerificationStatus.Name = "cmbSearchVerificationStatus";
            this.cmbSearchVerificationStatus.Size = new System.Drawing.Size(200, 28);
            this.cmbSearchVerificationStatus.TabIndex = 7;
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlMainContent.Controls.Add(this.pnlPrescriptionFile);
            this.pnlMainContent.Controls.Add(this.pnlPrescriptionTable);
            this.pnlMainContent.Controls.Add(this.pnlPrescriptionDetails);
            this.pnlMainContent.Controls.Add(this.pnlSearch);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 14;
            // 
            // pnlPrescriptionFile
            // 
            this.pnlPrescriptionFile.BackColor = System.Drawing.Color.White;
            this.pnlPrescriptionFile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPrescriptionFile.Controls.Add(this.txtFilePath);
            this.pnlPrescriptionFile.Controls.Add(this.label16);
            this.pnlPrescriptionFile.Controls.Add(this.label15);
            this.pnlPrescriptionFile.Controls.Add(this.btnOpenFile);
            this.pnlPrescriptionFile.Controls.Add(this.btnClear);
            this.pnlPrescriptionFile.Controls.Add(this.btnAcceptPrescription);
            this.pnlPrescriptionFile.Controls.Add(this.btnRejectPrescription);
            this.pnlPrescriptionFile.Location = new System.Drawing.Point(12, 468);
            this.pnlPrescriptionFile.Name = "pnlPrescriptionFile";
            this.pnlPrescriptionFile.Size = new System.Drawing.Size(920, 88);
            this.pnlPrescriptionFile.TabIndex = 11;
            // 
            // txtFilePath
            // 
            this.txtFilePath.BackColor = System.Drawing.Color.White;
            this.txtFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilePath.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtFilePath.Location = new System.Drawing.Point(342, 8);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Size = new System.Drawing.Size(500, 30);
            this.txtFilePath.TabIndex = 24;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label16.Location = new System.Drawing.Point(260, 13);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(64, 20);
            this.label16.TabIndex = 23;
            this.label16.Text = "File Path";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label15.Location = new System.Drawing.Point(3, 4);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(180, 30);
            this.label15.TabIndex = 11;
            this.label15.Text = "Prescription File";
            // 
            // pnlPrescriptionTable
            // 
            this.pnlPrescriptionTable.BackColor = System.Drawing.Color.White;
            this.pnlPrescriptionTable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPrescriptionTable.Controls.Add(this.dgvPrescriptionList);
            this.pnlPrescriptionTable.Controls.Add(this.label17);
            this.pnlPrescriptionTable.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlPrescriptionTable.Location = new System.Drawing.Point(392, 103);
            this.pnlPrescriptionTable.Name = "pnlPrescriptionTable";
            this.pnlPrescriptionTable.Size = new System.Drawing.Size(540, 360);
            this.pnlPrescriptionTable.TabIndex = 3;
            // 
            // dgvPrescriptionList
            // 
            this.dgvPrescriptionList.AllowUserToAddRows = false;
            this.dgvPrescriptionList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrescriptionList.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrescriptionList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescriptionList.Location = new System.Drawing.Point(21, 63);
            this.dgvPrescriptionList.Name = "dgvPrescriptionList";
            this.dgvPrescriptionList.ReadOnly = true;
            this.dgvPrescriptionList.RowHeadersVisible = false;
            this.dgvPrescriptionList.RowHeadersWidth = 51;
            this.dgvPrescriptionList.RowTemplate.Height = 24;
            this.dgvPrescriptionList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvPrescriptionList.Size = new System.Drawing.Size(500, 285);
            this.dgvPrescriptionList.TabIndex = 2;
            this.dgvPrescriptionList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrescriptionList_CellContentClick);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label17.Location = new System.Drawing.Point(3, 9);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(181, 30);
            this.label17.TabIndex = 1;
            this.label17.Text = "Prescription List";
            // 
            // frmPrescriptionVerification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Name = "frmPrescriptionVerification";
            this.Text = "SmartMed Pharmacy - Prescription Verification";
            this.Load += new System.EventHandler(this.frmPrescriptionVerification_Load);
            this.pnlPrescriptionDetails.ResumeLayout(false);
            this.pnlPrescriptionDetails.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlMainContent.ResumeLayout(false);
            this.pnlPrescriptionFile.ResumeLayout(false);
            this.pnlPrescriptionFile.PerformLayout();
            this.pnlPrescriptionTable.ResumeLayout(false);
            this.pnlPrescriptionTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptionList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnRejectPrescription;
        private System.Windows.Forms.Button btnAcceptPrescription;
        private System.Windows.Forms.Button btnOpenFile;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlPrescriptionDetails;
        private System.Windows.Forms.ComboBox cmbVerificationStatus;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dtpUploadedDate;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtOrderID;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSearchPrescription;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbSearchVerificationStatus;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlPrescriptionTable;
        private System.Windows.Forms.DataGridView dgvPrescriptionList;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtMedicineName;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtPrescriptionID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel pnlPrescriptionFile;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
    }
}