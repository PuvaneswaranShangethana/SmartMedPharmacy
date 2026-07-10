namespace SmartMedPharmacy.Customer
{
    partial class frmPrescriptionUpload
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
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.btnBackOrder = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnUploadPrescription = new System.Windows.Forms.Button();
            this.btnBackCart = new System.Windows.Forms.Button();
            this.pnlOrderHistoryTable = new System.Windows.Forms.Panel();
            this.dgvUploadedPrescriptions = new System.Windows.Forms.DataGridView();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.pnlUploadFile = new System.Windows.Forms.Panel();
            this.picPrescriptionPreview = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnBrowseFile = new System.Windows.Forms.Button();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.pnlPrescriptionDetails = new System.Windows.Forms.Panel();
            this.cmbMedicineName = new System.Windows.Forms.ComboBox();
            this.txtPrescriptionNotes = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.cmbOrderID = new System.Windows.Forms.ComboBox();
            this.txtPrescriptionStatus = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlMainContent.SuspendLayout();
            this.pnlOrderHistoryTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUploadedPrescriptions)).BeginInit();
            this.pnlUploadFile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPrescriptionPreview)).BeginInit();
            this.pnlPrescriptionDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Controls.Add(this.btnBackOrder);
            this.pnlMainContent.Controls.Add(this.btnClear);
            this.pnlMainContent.Controls.Add(this.btnUploadPrescription);
            this.pnlMainContent.Controls.Add(this.btnBackCart);
            this.pnlMainContent.Controls.Add(this.pnlOrderHistoryTable);
            this.pnlMainContent.Controls.Add(this.pnlUploadFile);
            this.pnlMainContent.Controls.Add(this.pnlPrescriptionDetails);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 8;
            // 
            // btnBackOrder
            // 
            this.btnBackOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnBackOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackOrder.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackOrder.ForeColor = System.Drawing.Color.White;
            this.btnBackOrder.Location = new System.Drawing.Point(637, 511);
            this.btnBackOrder.Name = "btnBackOrder";
            this.btnBackOrder.Size = new System.Drawing.Size(160, 38);
            this.btnBackOrder.TabIndex = 57;
            this.btnBackOrder.Text = "BACK TO ORDER";
            this.btnBackOrder.UseVisualStyleBackColor = false;
            this.btnBackOrder.Click += new System.EventHandler(this.btnBackOrder_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(325, 511);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 38);
            this.btnClear.TabIndex = 56;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnUploadPrescription
            // 
            this.btnUploadPrescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnUploadPrescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUploadPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadPrescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUploadPrescription.ForeColor = System.Drawing.Color.White;
            this.btnUploadPrescription.Location = new System.Drawing.Point(164, 511);
            this.btnUploadPrescription.Name = "btnUploadPrescription";
            this.btnUploadPrescription.Size = new System.Drawing.Size(140, 38);
            this.btnUploadPrescription.TabIndex = 55;
            this.btnUploadPrescription.Text = "UPLOAD";
            this.btnUploadPrescription.UseVisualStyleBackColor = false;
            this.btnUploadPrescription.Click += new System.EventHandler(this.btnUploadPrescription_Click);
            // 
            // btnBackCart
            // 
            this.btnBackCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnBackCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackCart.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackCart.ForeColor = System.Drawing.Color.White;
            this.btnBackCart.Location = new System.Drawing.Point(466, 511);
            this.btnBackCart.Name = "btnBackCart";
            this.btnBackCart.Size = new System.Drawing.Size(150, 38);
            this.btnBackCart.TabIndex = 54;
            this.btnBackCart.Text = "BACK TO CART";
            this.btnBackCart.UseVisualStyleBackColor = false;
            this.btnBackCart.Click += new System.EventHandler(this.btnBackCart_Click);
            // 
            // pnlOrderHistoryTable
            // 
            this.pnlOrderHistoryTable.BackColor = System.Drawing.Color.White;
            this.pnlOrderHistoryTable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderHistoryTable.Controls.Add(this.dgvUploadedPrescriptions);
            this.pnlOrderHistoryTable.Controls.Add(this.label16);
            this.pnlOrderHistoryTable.Controls.Add(this.label17);
            this.pnlOrderHistoryTable.Location = new System.Drawing.Point(14, 300);
            this.pnlOrderHistoryTable.Name = "pnlOrderHistoryTable";
            this.pnlOrderHistoryTable.Size = new System.Drawing.Size(920, 208);
            this.pnlOrderHistoryTable.TabIndex = 53;
            // 
            // dgvUploadedPrescriptions
            // 
            this.dgvUploadedPrescriptions.AllowUserToAddRows = false;
            this.dgvUploadedPrescriptions.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.dgvUploadedPrescriptions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUploadedPrescriptions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUploadedPrescriptions.BackgroundColor = System.Drawing.Color.White;
            this.dgvUploadedPrescriptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUploadedPrescriptions.EnableHeadersVisualStyles = false;
            this.dgvUploadedPrescriptions.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.dgvUploadedPrescriptions.Location = new System.Drawing.Point(21, 44);
            this.dgvUploadedPrescriptions.MultiSelect = false;
            this.dgvUploadedPrescriptions.Name = "dgvUploadedPrescriptions";
            this.dgvUploadedPrescriptions.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUploadedPrescriptions.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUploadedPrescriptions.RowHeadersVisible = false;
            this.dgvUploadedPrescriptions.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvUploadedPrescriptions.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUploadedPrescriptions.RowTemplate.Height = 24;
            this.dgvUploadedPrescriptions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUploadedPrescriptions.Size = new System.Drawing.Size(880, 155);
            this.dgvUploadedPrescriptions.TabIndex = 35;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label16.Location = new System.Drawing.Point(45, -502);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(227, 30);
            this.label16.TabIndex = 34;
            this.label16.Text = "Account Information";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label17.Location = new System.Drawing.Point(3, 3);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(288, 30);
            this.label17.TabIndex = 1;
            this.label17.Text = "Uploaded Prescription List";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlUploadFile
            // 
            this.pnlUploadFile.BackColor = System.Drawing.Color.White;
            this.pnlUploadFile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUploadFile.Controls.Add(this.picPrescriptionPreview);
            this.pnlUploadFile.Controls.Add(this.label6);
            this.pnlUploadFile.Controls.Add(this.btnBrowseFile);
            this.pnlUploadFile.Controls.Add(this.txtFilePath);
            this.pnlUploadFile.Controls.Add(this.label5);
            this.pnlUploadFile.Controls.Add(this.label13);
            this.pnlUploadFile.Location = new System.Drawing.Point(444, 2);
            this.pnlUploadFile.Name = "pnlUploadFile";
            this.pnlUploadFile.Size = new System.Drawing.Size(490, 297);
            this.pnlUploadFile.TabIndex = 4;
            // 
            // picPrescriptionPreview
            // 
            this.picPrescriptionPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.picPrescriptionPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPrescriptionPreview.Location = new System.Drawing.Point(65, 134);
            this.picPrescriptionPreview.Name = "picPrescriptionPreview";
            this.picPrescriptionPreview.Size = new System.Drawing.Size(180, 110);
            this.picPrescriptionPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPrescriptionPreview.TabIndex = 48;
            this.picPrescriptionPreview.TabStop = false;
            this.picPrescriptionPreview.Click += new System.EventHandler(this.picPrescriptionPreview_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label6.Location = new System.Drawing.Point(237, 91);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(211, 20);
            this.label6.TabIndex = 47;
            this.label6.Text = "Supported Files: JPG, PNG, PDF";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBrowseFile
            // 
            this.btnBrowseFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnBrowseFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseFile.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseFile.ForeColor = System.Drawing.Color.White;
            this.btnBrowseFile.Location = new System.Drawing.Point(295, 163);
            this.btnBrowseFile.Name = "btnBrowseFile";
            this.btnBrowseFile.Size = new System.Drawing.Size(130, 36);
            this.btnBrowseFile.TabIndex = 46;
            this.btnBrowseFile.Text = "BROWSE FILE";
            this.btnBrowseFile.UseVisualStyleBackColor = false;
            this.btnBrowseFile.Click += new System.EventHandler(this.btnBrowseFile_Click);
            // 
            // txtFilePath
            // 
            this.txtFilePath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.txtFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilePath.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtFilePath.Location = new System.Drawing.Point(128, 48);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.ReadOnly = true;
            this.txtFilePath.Size = new System.Drawing.Size(320, 30);
            this.txtFilePath.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(43, 53);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 20);
            this.label5.TabIndex = 22;
            this.label5.Text = "File Path";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label13.Location = new System.Drawing.Point(3, 1);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(261, 30);
            this.label13.TabIndex = 0;
            this.label13.Text = "Upload Prescription File";
            // 
            // pnlPrescriptionDetails
            // 
            this.pnlPrescriptionDetails.BackColor = System.Drawing.Color.White;
            this.pnlPrescriptionDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPrescriptionDetails.Controls.Add(this.cmbMedicineName);
            this.pnlPrescriptionDetails.Controls.Add(this.txtPrescriptionNotes);
            this.pnlPrescriptionDetails.Controls.Add(this.label12);
            this.pnlPrescriptionDetails.Controls.Add(this.label14);
            this.pnlPrescriptionDetails.Controls.Add(this.cmbOrderID);
            this.pnlPrescriptionDetails.Controls.Add(this.txtPrescriptionStatus);
            this.pnlPrescriptionDetails.Controls.Add(this.label10);
            this.pnlPrescriptionDetails.Controls.Add(this.label9);
            this.pnlPrescriptionDetails.Controls.Add(this.label8);
            this.pnlPrescriptionDetails.Location = new System.Drawing.Point(11, 2);
            this.pnlPrescriptionDetails.Name = "pnlPrescriptionDetails";
            this.pnlPrescriptionDetails.Size = new System.Drawing.Size(430, 297);
            this.pnlPrescriptionDetails.TabIndex = 3;
            // 
            // cmbMedicineName
            // 
            this.cmbMedicineName.AutoCompleteCustomSource.AddRange(new string[] {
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
            this.cmbMedicineName.BackColor = System.Drawing.Color.White;
            this.cmbMedicineName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbMedicineName.FormattingEnabled = true;
            this.cmbMedicineName.Items.AddRange(new object[] {
            "Pending",
            "Accepted",
            "Rejected"});
            this.cmbMedicineName.Location = new System.Drawing.Point(40, 124);
            this.cmbMedicineName.Name = "cmbMedicineName";
            this.cmbMedicineName.Size = new System.Drawing.Size(350, 28);
            this.cmbMedicineName.TabIndex = 25;
            // 
            // txtPrescriptionNotes
            // 
            this.txtPrescriptionNotes.BackColor = System.Drawing.Color.White;
            this.txtPrescriptionNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrescriptionNotes.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrescriptionNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtPrescriptionNotes.Location = new System.Drawing.Point(40, 252);
            this.txtPrescriptionNotes.Multiline = true;
            this.txtPrescriptionNotes.Name = "txtPrescriptionNotes";
            this.txtPrescriptionNotes.Size = new System.Drawing.Size(350, 22);
            this.txtPrescriptionNotes.TabIndex = 24;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label12.Location = new System.Drawing.Point(18, 227);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(48, 20);
            this.label12.TabIndex = 23;
            this.label12.Text = "Notes";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label14.Location = new System.Drawing.Point(18, 37);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(66, 20);
            this.label14.TabIndex = 21;
            this.label14.Text = "Order ID";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbOrderID
            // 
            this.cmbOrderID.AutoCompleteCustomSource.AddRange(new string[] {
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
            this.cmbOrderID.BackColor = System.Drawing.Color.White;
            this.cmbOrderID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOrderID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbOrderID.FormattingEnabled = true;
            this.cmbOrderID.Items.AddRange(new object[] {
            "Pending",
            "Accepted",
            "Rejected"});
            this.cmbOrderID.Location = new System.Drawing.Point(40, 59);
            this.cmbOrderID.Name = "cmbOrderID";
            this.cmbOrderID.Size = new System.Drawing.Size(350, 28);
            this.cmbOrderID.TabIndex = 20;
            // 
            // txtPrescriptionStatus
            // 
            this.txtPrescriptionStatus.BackColor = System.Drawing.Color.White;
            this.txtPrescriptionStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrescriptionStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrescriptionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtPrescriptionStatus.Location = new System.Drawing.Point(40, 188);
            this.txtPrescriptionStatus.Name = "txtPrescriptionStatus";
            this.txtPrescriptionStatus.ReadOnly = true;
            this.txtPrescriptionStatus.Size = new System.Drawing.Size(350, 30);
            this.txtPrescriptionStatus.TabIndex = 10;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label10.Location = new System.Drawing.Point(18, 163);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(131, 20);
            this.label10.TabIndex = 2;
            this.label10.Text = "Prescription Status";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label9.Location = new System.Drawing.Point(18, 101);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(114, 20);
            this.label9.TabIndex = 1;
            this.label9.Text = "Medicine Name";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label8.Location = new System.Drawing.Point(3, 1);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(216, 30);
            this.label8.TabIndex = 0;
            this.label8.Text = "Prescription Details";
            // 
            // frmPrescriptionUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmPrescriptionUpload";
            this.Text = "SmartMed Pharmacy - Upload Prescription";
            this.Load += new System.EventHandler(this.frmPrescriptionUpload_Load);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlOrderHistoryTable.ResumeLayout(false);
            this.pnlOrderHistoryTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUploadedPrescriptions)).EndInit();
            this.pnlUploadFile.ResumeLayout(false);
            this.pnlUploadFile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPrescriptionPreview)).EndInit();
            this.pnlPrescriptionDetails.ResumeLayout(false);
            this.pnlPrescriptionDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlPrescriptionDetails;
        private System.Windows.Forms.TextBox txtPrescriptionNotes;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cmbOrderID;
        private System.Windows.Forms.TextBox txtPrescriptionStatus;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbMedicineName;
        private System.Windows.Forms.Panel pnlUploadFile;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnBrowseFile;
        private System.Windows.Forms.PictureBox picPrescriptionPreview;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlOrderHistoryTable;
        private System.Windows.Forms.DataGridView dgvUploadedPrescriptions;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button btnBackCart;
        private System.Windows.Forms.Button btnUploadPrescription;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBackOrder;
    }
}