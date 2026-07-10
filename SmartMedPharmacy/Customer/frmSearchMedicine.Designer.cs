namespace SmartMedPharmacy.Customer
{
    partial class frmSearchMedicine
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
            this.label7 = new System.Windows.Forms.Label();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlSearchFilter = new System.Windows.Forms.Panel();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.txtMaxPrice = new System.Windows.Forms.TextBox();
            this.txtMinPrice = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSearchMedicine = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbSearchCategory = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.pnlMedicineResults = new System.Windows.Forms.Panel();
            this.dgvMedicineResults = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.pnlSelectedMedicine = new System.Windows.Forms.Panel();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.label17 = new System.Windows.Forms.Label();
            this.lblPrescriptionRequired = new System.Windows.Forms.Label();
            this.lblSelectedStock = new System.Windows.Forms.Label();
            this.lblSelectedPrice = new System.Windows.Forms.Label();
            this.lblSelectedMedicineName = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlMainContent.SuspendLayout();
            this.pnlSearchFilter.SuspendLayout();
            this.pnlMedicineResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicineResults)).BeginInit();
            this.pnlSelectedMedicine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label7.Location = new System.Drawing.Point(45, -502);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(227, 30);
            this.label7.TabIndex = 34;
            this.label7.Text = "Account Information";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Controls.Add(this.pnlSearchFilter);
            this.pnlMainContent.Controls.Add(this.pnlMedicineResults);
            this.pnlMainContent.Controls.Add(this.pnlSelectedMedicine);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 8;
            // 
            // pnlSearchFilter
            // 
            this.pnlSearchFilter.BackColor = System.Drawing.Color.White;
            this.pnlSearchFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchFilter.Controls.Add(this.btnClearSearch);
            this.pnlSearchFilter.Controls.Add(this.txtMaxPrice);
            this.pnlSearchFilter.Controls.Add(this.txtMinPrice);
            this.pnlSearchFilter.Controls.Add(this.label10);
            this.pnlSearchFilter.Controls.Add(this.label5);
            this.pnlSearchFilter.Controls.Add(this.btnSearch);
            this.pnlSearchFilter.Controls.Add(this.label8);
            this.pnlSearchFilter.Controls.Add(this.txtSearchMedicine);
            this.pnlSearchFilter.Controls.Add(this.label12);
            this.pnlSearchFilter.Controls.Add(this.cmbSearchCategory);
            this.pnlSearchFilter.Controls.Add(this.label14);
            this.pnlSearchFilter.Location = new System.Drawing.Point(12, 3);
            this.pnlSearchFilter.Name = "pnlSearchFilter";
            this.pnlSearchFilter.Size = new System.Drawing.Size(920, 100);
            this.pnlSearchFilter.TabIndex = 40;
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnClearSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSearch.ForeColor = System.Drawing.Color.White;
            this.btnClearSearch.Location = new System.Drawing.Point(816, 55);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(90, 32);
            this.btnClearSearch.TabIndex = 13;
            this.btnClearSearch.Text = "CLEAR";
            this.btnClearSearch.UseVisualStyleBackColor = false;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);
            // 
            // txtMaxPrice
            // 
            this.txtMaxPrice.BackColor = System.Drawing.Color.White;
            this.txtMaxPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtMaxPrice.Location = new System.Drawing.Point(701, 55);
            this.txtMaxPrice.Name = "txtMaxPrice";
            this.txtMaxPrice.Size = new System.Drawing.Size(88, 30);
            this.txtMaxPrice.TabIndex = 10;
            // 
            // txtMinPrice
            // 
            this.txtMinPrice.BackColor = System.Drawing.Color.White;
            this.txtMinPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtMinPrice.Location = new System.Drawing.Point(701, 11);
            this.txtMinPrice.Name = "txtMinPrice";
            this.txtMinPrice.Size = new System.Drawing.Size(88, 30);
            this.txtMinPrice.TabIndex = 9;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label10.Location = new System.Drawing.Point(590, 60);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(77, 20);
            this.label10.TabIndex = 5;
            this.label10.Text = "Max Price";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(590, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Min Price";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(816, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 32);
            this.btnSearch.TabIndex = 12;
            this.btnSearch.Text = "SEARCH";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label8.Location = new System.Drawing.Point(2, -1);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(168, 28);
            this.label8.TabIndex = 11;
            this.label8.Text = "Search Medicine";
            // 
            // txtSearchMedicine
            // 
            this.txtSearchMedicine.BackColor = System.Drawing.Color.White;
            this.txtSearchMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtSearchMedicine.Location = new System.Drawing.Point(346, 11);
            this.txtSearchMedicine.Name = "txtSearchMedicine";
            this.txtSearchMedicine.Size = new System.Drawing.Size(230, 30);
            this.txtSearchMedicine.TabIndex = 6;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label12.Location = new System.Drawing.Point(182, 16);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(158, 20);
            this.label12.TabIndex = 1;
            this.label12.Text = "Medicine Name / Tag";
            // 
            // cmbSearchCategory
            // 
            this.cmbSearchCategory.AutoCompleteCustomSource.AddRange(new string[] {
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
            this.cmbSearchCategory.BackColor = System.Drawing.Color.White;
            this.cmbSearchCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbSearchCategory.FormattingEnabled = true;
            this.cmbSearchCategory.Items.AddRange(new object[] {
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
            this.cmbSearchCategory.Location = new System.Drawing.Point(346, 55);
            this.cmbSearchCategory.Name = "cmbSearchCategory";
            this.cmbSearchCategory.Size = new System.Drawing.Size(160, 31);
            this.cmbSearchCategory.TabIndex = 7;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label14.Location = new System.Drawing.Point(182, 60);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(73, 20);
            this.label14.TabIndex = 2;
            this.label14.Text = "Category";
            // 
            // pnlMedicineResults
            // 
            this.pnlMedicineResults.BackColor = System.Drawing.Color.White;
            this.pnlMedicineResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMedicineResults.Controls.Add(this.dgvMedicineResults);
            this.pnlMedicineResults.Controls.Add(this.label9);
            this.pnlMedicineResults.Controls.Add(this.label11);
            this.pnlMedicineResults.Location = new System.Drawing.Point(12, 105);
            this.pnlMedicineResults.Name = "pnlMedicineResults";
            this.pnlMedicineResults.Size = new System.Drawing.Size(920, 282);
            this.pnlMedicineResults.TabIndex = 39;
            // 
            // dgvMedicineResults
            // 
            this.dgvMedicineResults.AllowUserToAddRows = false;
            this.dgvMedicineResults.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.dgvMedicineResults.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMedicineResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicineResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvMedicineResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicineResults.EnableHeadersVisualStyles = false;
            this.dgvMedicineResults.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.dgvMedicineResults.Location = new System.Drawing.Point(21, 43);
            this.dgvMedicineResults.MultiSelect = false;
            this.dgvMedicineResults.Name = "dgvMedicineResults";
            this.dgvMedicineResults.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMedicineResults.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMedicineResults.RowHeadersVisible = false;
            this.dgvMedicineResults.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvMedicineResults.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvMedicineResults.RowTemplate.Height = 24;
            this.dgvMedicineResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicineResults.Size = new System.Drawing.Size(880, 228);
            this.dgvMedicineResults.TabIndex = 35;
            this.dgvMedicineResults.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMedicineResults_CellContentClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label9.Location = new System.Drawing.Point(45, -502);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(227, 30);
            this.label9.TabIndex = 34;
            this.label9.Text = "Account Information";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label11.Location = new System.Drawing.Point(3, 3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(219, 30);
            this.label11.TabIndex = 1;
            this.label11.Text = "Available Medicines";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSelectedMedicine
            // 
            this.pnlSelectedMedicine.BackColor = System.Drawing.Color.White;
            this.pnlSelectedMedicine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSelectedMedicine.Controls.Add(this.btnAddToCart);
            this.pnlSelectedMedicine.Controls.Add(this.btnViewDetails);
            this.pnlSelectedMedicine.Controls.Add(this.numQuantity);
            this.pnlSelectedMedicine.Controls.Add(this.label17);
            this.pnlSelectedMedicine.Controls.Add(this.lblPrescriptionRequired);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedStock);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedPrice);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedMedicineName);
            this.pnlSelectedMedicine.Controls.Add(this.label7);
            this.pnlSelectedMedicine.Controls.Add(this.label6);
            this.pnlSelectedMedicine.Location = new System.Drawing.Point(12, 389);
            this.pnlSelectedMedicine.Name = "pnlSelectedMedicine";
            this.pnlSelectedMedicine.Size = new System.Drawing.Size(920, 164);
            this.pnlSelectedMedicine.TabIndex = 12;
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(718, 104);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(183, 38);
            this.btnAddToCart.TabIndex = 42;
            this.btnAddToCart.Text = "ADD TO CART";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(718, 39);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(183, 38);
            this.btnViewDetails.TabIndex = 41;
            this.btnViewDetails.Text = "VIEW DETAILS";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(186, 122);
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(120, 30);
            this.numQuantity.TabIndex = 40;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.label17.Location = new System.Drawing.Point(75, 122);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(76, 23);
            this.label17.TabIndex = 39;
            this.label17.Text = "Quantity";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPrescriptionRequired
            // 
            this.lblPrescriptionRequired.AutoSize = true;
            this.lblPrescriptionRequired.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrescriptionRequired.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPrescriptionRequired.Location = new System.Drawing.Point(417, 84);
            this.lblPrescriptionRequired.Name = "lblPrescriptionRequired";
            this.lblPrescriptionRequired.Size = new System.Drawing.Size(116, 23);
            this.lblPrescriptionRequired.TabIndex = 38;
            this.lblPrescriptionRequired.Text = "Prescription: -";
            this.lblPrescriptionRequired.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedStock
            // 
            this.lblSelectedStock.AutoSize = true;
            this.lblSelectedStock.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedStock.Location = new System.Drawing.Point(75, 84);
            this.lblSelectedStock.Name = "lblSelectedStock";
            this.lblSelectedStock.Size = new System.Drawing.Size(66, 23);
            this.lblSelectedStock.TabIndex = 37;
            this.lblSelectedStock.Text = "Stock: -";
            this.lblSelectedStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedPrice
            // 
            this.lblSelectedPrice.AutoSize = true;
            this.lblSelectedPrice.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedPrice.Location = new System.Drawing.Point(417, 42);
            this.lblSelectedPrice.Name = "lblSelectedPrice";
            this.lblSelectedPrice.Size = new System.Drawing.Size(113, 23);
            this.lblSelectedPrice.TabIndex = 36;
            this.lblSelectedPrice.Text = "Price: Rs. 0.00";
            this.lblSelectedPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedMedicineName
            // 
            this.lblSelectedMedicineName.AutoSize = true;
            this.lblSelectedMedicineName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedMedicineName.Location = new System.Drawing.Point(75, 42);
            this.lblSelectedMedicineName.Name = "lblSelectedMedicineName";
            this.lblSelectedMedicineName.Size = new System.Drawing.Size(95, 23);
            this.lblSelectedMedicineName.TabIndex = 35;
            this.lblSelectedMedicineName.Text = "Medicine: -";
            this.lblSelectedMedicineName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label6.Location = new System.Drawing.Point(3, 3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(279, 30);
            this.label6.TabIndex = 1;
            this.label6.Text = "Selected Medicine Details";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmSearchMedicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmSearchMedicine";
            this.Text = "SmartMed Pharmacy - Search Medicines";
            this.Load += new System.EventHandler(this.frmSearchMedicine_Load);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlSearchFilter.ResumeLayout(false);
            this.pnlSearchFilter.PerformLayout();
            this.pnlMedicineResults.ResumeLayout(false);
            this.pnlMedicineResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicineResults)).EndInit();
            this.pnlSelectedMedicine.ResumeLayout(false);
            this.pnlSelectedMedicine.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlMedicineResults;
        private System.Windows.Forms.DataGridView dgvMedicineResults;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel pnlSelectedMedicine;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlSearchFilter;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.TextBox txtMaxPrice;
        private System.Windows.Forms.TextBox txtMinPrice;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSearchMedicine;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmbSearchCategory;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblPrescriptionRequired;
        private System.Windows.Forms.Label lblSelectedStock;
        private System.Windows.Forms.Label lblSelectedPrice;
        private System.Windows.Forms.Label lblSelectedMedicineName;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label label17;
    }
}