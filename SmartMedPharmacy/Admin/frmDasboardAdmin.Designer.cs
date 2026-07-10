namespace SmartMedPharmacy.Admin
{
    partial class frmDasboardAdmin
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
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlAlertSummary = new System.Windows.Forms.Panel();
            this.btnViewAlerts = new System.Windows.Forms.Button();
            this.lblReadyCount = new System.Windows.Forms.Label();
            this.lblPendingCount = new System.Windows.Forms.Label();
            this.lblExpiryCount = new System.Windows.Forms.Label();
            this.lblLowStockCount = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvRecentOrders = new System.Windows.Forms.DataGridView();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlExpiryAlerts = new System.Windows.Forms.Panel();
            this.lblExpiryAlerts = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.pnlLowStock = new System.Windows.Forms.Panel();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.pnlTotalSales = new System.Windows.Forms.Panel();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.pnlActiveOrders = new System.Windows.Forms.Panel();
            this.lblActiveOrders = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.pnlTotalCustomers = new System.Windows.Forms.Panel();
            this.lblTotalCustomers = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlTotalMedicines = new System.Windows.Forms.Panel();
            this.lblTotalMedicines = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlMainContent.SuspendLayout();
            this.pnlAlertSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).BeginInit();
            this.pnlExpiryAlerts.SuspendLayout();
            this.pnlLowStock.SuspendLayout();
            this.pnlTotalSales.SuspendLayout();
            this.pnlActiveOrders.SuspendLayout();
            this.pnlTotalCustomers.SuspendLayout();
            this.pnlTotalMedicines.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Controls.Add(this.pnlAlertSummary);
            this.pnlMainContent.Controls.Add(this.dgvRecentOrders);
            this.pnlMainContent.Controls.Add(this.label6);
            this.pnlMainContent.Controls.Add(this.pnlExpiryAlerts);
            this.pnlMainContent.Controls.Add(this.pnlLowStock);
            this.pnlMainContent.Controls.Add(this.pnlTotalSales);
            this.pnlMainContent.Controls.Add(this.pnlActiveOrders);
            this.pnlMainContent.Controls.Add(this.pnlTotalCustomers);
            this.pnlMainContent.Controls.Add(this.pnlTotalMedicines);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 3;
            // 
            // pnlAlertSummary
            // 
            this.pnlAlertSummary.BackColor = System.Drawing.Color.White;
            this.pnlAlertSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAlertSummary.Controls.Add(this.btnViewAlerts);
            this.pnlAlertSummary.Controls.Add(this.lblReadyCount);
            this.pnlAlertSummary.Controls.Add(this.lblPendingCount);
            this.pnlAlertSummary.Controls.Add(this.lblExpiryCount);
            this.pnlAlertSummary.Controls.Add(this.lblLowStockCount);
            this.pnlAlertSummary.Controls.Add(this.label15);
            this.pnlAlertSummary.Controls.Add(this.label13);
            this.pnlAlertSummary.Controls.Add(this.label11);
            this.pnlAlertSummary.Controls.Add(this.label9);
            this.pnlAlertSummary.Controls.Add(this.label7);
            this.pnlAlertSummary.Location = new System.Drawing.Point(639, 259);
            this.pnlAlertSummary.Name = "pnlAlertSummary";
            this.pnlAlertSummary.Size = new System.Drawing.Size(285, 280);
            this.pnlAlertSummary.TabIndex = 4;
            // 
            // btnViewAlerts
            // 
            this.btnViewAlerts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnViewAlerts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAlerts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAlerts.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewAlerts.ForeColor = System.Drawing.Color.White;
            this.btnViewAlerts.Location = new System.Drawing.Point(20, 228);
            this.btnViewAlerts.Name = "btnViewAlerts";
            this.btnViewAlerts.Size = new System.Drawing.Size(245, 38);
            this.btnViewAlerts.TabIndex = 10;
            this.btnViewAlerts.Text = "VIEW ALERTS";
            this.btnViewAlerts.UseVisualStyleBackColor = false;
            this.btnViewAlerts.Click += new System.EventHandler(this.btnViewAlerts_Click);
            // 
            // lblReadyCount
            // 
            this.lblReadyCount.AutoSize = true;
            this.lblReadyCount.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.lblReadyCount.Location = new System.Drawing.Point(233, 160);
            this.lblReadyCount.Name = "lblReadyCount";
            this.lblReadyCount.Size = new System.Drawing.Size(22, 25);
            this.lblReadyCount.TabIndex = 9;
            this.lblReadyCount.Text = "0";
            this.lblReadyCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPendingCount
            // 
            this.lblPendingCount.AutoSize = true;
            this.lblPendingCount.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.lblPendingCount.Location = new System.Drawing.Point(233, 125);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Size = new System.Drawing.Size(22, 25);
            this.lblPendingCount.TabIndex = 8;
            this.lblPendingCount.Text = "0";
            this.lblPendingCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblExpiryCount
            // 
            this.lblExpiryCount.AutoSize = true;
            this.lblExpiryCount.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpiryCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.lblExpiryCount.Location = new System.Drawing.Point(233, 90);
            this.lblExpiryCount.Name = "lblExpiryCount";
            this.lblExpiryCount.Size = new System.Drawing.Size(22, 25);
            this.lblExpiryCount.TabIndex = 7;
            this.lblExpiryCount.Text = "0";
            this.lblExpiryCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLowStockCount
            // 
            this.lblLowStockCount.AutoSize = true;
            this.lblLowStockCount.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowStockCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.lblLowStockCount.Location = new System.Drawing.Point(233, 55);
            this.lblLowStockCount.Name = "lblLowStockCount";
            this.lblLowStockCount.Size = new System.Drawing.Size(22, 25);
            this.lblLowStockCount.TabIndex = 6;
            this.lblLowStockCount.Text = "0";
            this.lblLowStockCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.label15.Location = new System.Drawing.Point(4, 162);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(110, 16);
            this.label15.TabIndex = 5;
            this.label15.Text = "Ready for Pickup";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.label13.Location = new System.Drawing.Point(4, 127);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 16);
            this.label13.TabIndex = 4;
            this.label13.Text = "Pending Orders";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.label11.Location = new System.Drawing.Point(4, 92);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(142, 16);
            this.label11.TabIndex = 3;
            this.label11.Text = "Near Expiry Medicines";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.label9.Location = new System.Drawing.Point(4, 57);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(133, 16);
            this.label9.TabIndex = 2;
            this.label9.Text = "Low Stock Medicines";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label7.Location = new System.Drawing.Point(3, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(226, 28);
            this.label7.TabIndex = 2;
            this.label7.Text = "Stock & Order Summary";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvRecentOrders
            // 
            this.dgvRecentOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentOrders.Location = new System.Drawing.Point(15, 291);
            this.dgvRecentOrders.Name = "dgvRecentOrders";
            this.dgvRecentOrders.RowHeadersWidth = 51;
            this.dgvRecentOrders.RowTemplate.Height = 24;
            this.dgvRecentOrders.Size = new System.Drawing.Size(600, 247);
            this.dgvRecentOrders.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.label6.Location = new System.Drawing.Point(13, 259);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(160, 30);
            this.label6.TabIndex = 2;
            this.label6.Text = "Recent Orders";
            // 
            // pnlExpiryAlerts
            // 
            this.pnlExpiryAlerts.BackColor = System.Drawing.Color.White;
            this.pnlExpiryAlerts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlExpiryAlerts.Controls.Add(this.lblExpiryAlerts);
            this.pnlExpiryAlerts.Controls.Add(this.label16);
            this.pnlExpiryAlerts.Location = new System.Drawing.Point(641, 148);
            this.pnlExpiryAlerts.Name = "pnlExpiryAlerts";
            this.pnlExpiryAlerts.Size = new System.Drawing.Size(285, 105);
            this.pnlExpiryAlerts.TabIndex = 1;
            // 
            // lblExpiryAlerts
            // 
            this.lblExpiryAlerts.AutoSize = true;
            this.lblExpiryAlerts.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpiryAlerts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblExpiryAlerts.Location = new System.Drawing.Point(123, 43);
            this.lblExpiryAlerts.Name = "lblExpiryAlerts";
            this.lblExpiryAlerts.Size = new System.Drawing.Size(43, 50);
            this.lblExpiryAlerts.TabIndex = 11;
            this.lblExpiryAlerts.Text = "0";
            this.lblExpiryAlerts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label16.Location = new System.Drawing.Point(93, 9);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(81, 16);
            this.label16.TabIndex = 10;
            this.label16.Text = "Expiry Alerts";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLowStock
            // 
            this.pnlLowStock.BackColor = System.Drawing.Color.White;
            this.pnlLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLowStock.Controls.Add(this.lblLowStock);
            this.pnlLowStock.Controls.Add(this.label14);
            this.pnlLowStock.Location = new System.Drawing.Point(328, 148);
            this.pnlLowStock.Name = "pnlLowStock";
            this.pnlLowStock.Size = new System.Drawing.Size(285, 105);
            this.pnlLowStock.TabIndex = 1;
            // 
            // lblLowStock
            // 
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblLowStock.Location = new System.Drawing.Point(122, 43);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(43, 50);
            this.lblLowStock.TabIndex = 9;
            this.lblLowStock.Text = "0";
            this.lblLowStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label14.Location = new System.Drawing.Point(77, 9);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(105, 16);
            this.label14.TabIndex = 8;
            this.label14.Text = "Low Stock Alerts";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalSales
            // 
            this.pnlTotalSales.BackColor = System.Drawing.Color.White;
            this.pnlTotalSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalSales.Controls.Add(this.lblTotalSales);
            this.pnlTotalSales.Controls.Add(this.label12);
            this.pnlTotalSales.Location = new System.Drawing.Point(15, 148);
            this.pnlTotalSales.Name = "pnlTotalSales";
            this.pnlTotalSales.Size = new System.Drawing.Size(285, 105);
            this.pnlTotalSales.TabIndex = 1;
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalSales.Location = new System.Drawing.Point(121, 43);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(43, 50);
            this.lblTotalSales.TabIndex = 7;
            this.lblTotalSales.Text = "0";
            this.lblTotalSales.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label12.Location = new System.Drawing.Point(98, 9);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(76, 16);
            this.label12.TabIndex = 6;
            this.label12.Text = "Total Sales";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlActiveOrders
            // 
            this.pnlActiveOrders.BackColor = System.Drawing.Color.White;
            this.pnlActiveOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActiveOrders.Controls.Add(this.lblActiveOrders);
            this.pnlActiveOrders.Controls.Add(this.label10);
            this.pnlActiveOrders.Location = new System.Drawing.Point(641, 10);
            this.pnlActiveOrders.Name = "pnlActiveOrders";
            this.pnlActiveOrders.Size = new System.Drawing.Size(285, 105);
            this.pnlActiveOrders.TabIndex = 1;
            // 
            // lblActiveOrders
            // 
            this.lblActiveOrders.AutoSize = true;
            this.lblActiveOrders.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblActiveOrders.Location = new System.Drawing.Point(119, 45);
            this.lblActiveOrders.Name = "lblActiveOrders";
            this.lblActiveOrders.Size = new System.Drawing.Size(43, 50);
            this.lblActiveOrders.TabIndex = 5;
            this.lblActiveOrders.Text = "0";
            this.lblActiveOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label10.Location = new System.Drawing.Point(84, 11);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(88, 16);
            this.label10.TabIndex = 4;
            this.label10.Text = "Active Orders";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalCustomers
            // 
            this.pnlTotalCustomers.BackColor = System.Drawing.Color.White;
            this.pnlTotalCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalCustomers.Controls.Add(this.lblTotalCustomers);
            this.pnlTotalCustomers.Controls.Add(this.label8);
            this.pnlTotalCustomers.Location = new System.Drawing.Point(328, 10);
            this.pnlTotalCustomers.Name = "pnlTotalCustomers";
            this.pnlTotalCustomers.Size = new System.Drawing.Size(285, 105);
            this.pnlTotalCustomers.TabIndex = 1;
            // 
            // lblTotalCustomers
            // 
            this.lblTotalCustomers.AutoSize = true;
            this.lblTotalCustomers.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCustomers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalCustomers.Location = new System.Drawing.Point(121, 45);
            this.lblTotalCustomers.Name = "lblTotalCustomers";
            this.lblTotalCustomers.Size = new System.Drawing.Size(43, 50);
            this.lblTotalCustomers.TabIndex = 3;
            this.lblTotalCustomers.Text = "0";
            this.lblTotalCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label8.Location = new System.Drawing.Point(76, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 16);
            this.label8.TabIndex = 2;
            this.label8.Text = "Total Customers";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalMedicines
            // 
            this.pnlTotalMedicines.BackColor = System.Drawing.Color.White;
            this.pnlTotalMedicines.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalMedicines.Controls.Add(this.lblTotalMedicines);
            this.pnlTotalMedicines.Controls.Add(this.label5);
            this.pnlTotalMedicines.Location = new System.Drawing.Point(15, 10);
            this.pnlTotalMedicines.Name = "pnlTotalMedicines";
            this.pnlTotalMedicines.Size = new System.Drawing.Size(285, 105);
            this.pnlTotalMedicines.TabIndex = 0;
            // 
            // lblTotalMedicines
            // 
            this.lblTotalMedicines.AutoSize = true;
            this.lblTotalMedicines.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalMedicines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalMedicines.Location = new System.Drawing.Point(116, 45);
            this.lblTotalMedicines.Name = "lblTotalMedicines";
            this.lblTotalMedicines.Size = new System.Drawing.Size(43, 50);
            this.lblTotalMedicines.TabIndex = 1;
            this.lblTotalMedicines.Text = "0";
            this.lblTotalMedicines.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(74, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Total Medicines";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmDasboardAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Name = "FrmDasboardAdmin";
            this.Text = "SmartMed Pharmacy - Admin Dashboard";
            this.Load += new System.EventHandler(this.FrmDasboardAdmin_Load);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlMainContent.PerformLayout();
            this.pnlAlertSummary.ResumeLayout(false);
            this.pnlAlertSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).EndInit();
            this.pnlExpiryAlerts.ResumeLayout(false);
            this.pnlExpiryAlerts.PerformLayout();
            this.pnlLowStock.ResumeLayout(false);
            this.pnlLowStock.PerformLayout();
            this.pnlTotalSales.ResumeLayout(false);
            this.pnlTotalSales.PerformLayout();
            this.pnlActiveOrders.ResumeLayout(false);
            this.pnlActiveOrders.PerformLayout();
            this.pnlTotalCustomers.ResumeLayout(false);
            this.pnlTotalCustomers.PerformLayout();
            this.pnlTotalMedicines.ResumeLayout(false);
            this.pnlTotalMedicines.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlAlertSummary;
        private System.Windows.Forms.Button btnViewAlerts;
        private System.Windows.Forms.Label lblReadyCount;
        private System.Windows.Forms.Label lblPendingCount;
        private System.Windows.Forms.Label lblExpiryCount;
        private System.Windows.Forms.Label lblLowStockCount;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvRecentOrders;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlExpiryAlerts;
        private System.Windows.Forms.Label lblExpiryAlerts;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel pnlTotalSales;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel pnlActiveOrders;
        private System.Windows.Forms.Label lblActiveOrders;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel pnlTotalCustomers;
        private System.Windows.Forms.Label lblTotalCustomers;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnlTotalMedicines;
        private System.Windows.Forms.Label lblTotalMedicines;
        private System.Windows.Forms.Label label5;
    }
}