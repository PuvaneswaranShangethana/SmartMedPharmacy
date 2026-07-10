namespace SmartMedPharmacy.Customer
{
    partial class frmOrderHistory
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
            this.pnlSelectedOrderDetails = new System.Windows.Forms.Panel();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportPDF = new System.Windows.Forms.Button();
            this.btnViewItems = new System.Windows.Forms.Button();
            this.lblSelectedMedicineCount = new System.Windows.Forms.Label();
            this.lblSelectedStatus = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSelectedTotal = new System.Windows.Forms.Label();
            this.lblSelectedPickupDate = new System.Windows.Forms.Label();
            this.lblSelectedOrderDate = new System.Windows.Forms.Label();
            this.lblSelectedOrderID = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.pnlOrderHistoryTable = new System.Windows.Forms.Panel();
            this.dgvOrderHistory = new System.Windows.Forms.DataGridView();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.pnlTotalSpent = new System.Windows.Forms.Panel();
            this.lblTotalSpent = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.pnlCancelledOrders = new System.Windows.Forms.Panel();
            this.lblCancelledOrders = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.pnlDeliveredOrders = new System.Windows.Forms.Panel();
            this.lblDeliveredOrders = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.pnlTotalOrders = new System.Windows.Forms.Panel();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.pnlOrderHistoryFilter = new System.Windows.Forms.Panel();
            this.txtSearchOrder = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.label18 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnSearchHistory = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbOrderStatus = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlMainContent.SuspendLayout();
            this.pnlSelectedOrderDetails.SuspendLayout();
            this.pnlOrderHistoryTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderHistory)).BeginInit();
            this.pnlTotalSpent.SuspendLayout();
            this.pnlCancelledOrders.SuspendLayout();
            this.pnlDeliveredOrders.SuspendLayout();
            this.pnlTotalOrders.SuspendLayout();
            this.pnlOrderHistoryFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Controls.Add(this.pnlSelectedOrderDetails);
            this.pnlMainContent.Controls.Add(this.pnlOrderHistoryTable);
            this.pnlMainContent.Controls.Add(this.pnlTotalSpent);
            this.pnlMainContent.Controls.Add(this.pnlCancelledOrders);
            this.pnlMainContent.Controls.Add(this.pnlDeliveredOrders);
            this.pnlMainContent.Controls.Add(this.pnlTotalOrders);
            this.pnlMainContent.Controls.Add(this.pnlOrderHistoryFilter);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 8;
            // 
            // pnlSelectedOrderDetails
            // 
            this.pnlSelectedOrderDetails.BackColor = System.Drawing.Color.White;
            this.pnlSelectedOrderDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSelectedOrderDetails.Controls.Add(this.btnExportExcel);
            this.pnlSelectedOrderDetails.Controls.Add(this.btnExportPDF);
            this.pnlSelectedOrderDetails.Controls.Add(this.btnViewItems);
            this.pnlSelectedOrderDetails.Controls.Add(this.lblSelectedMedicineCount);
            this.pnlSelectedOrderDetails.Controls.Add(this.lblSelectedStatus);
            this.pnlSelectedOrderDetails.Controls.Add(this.btnRefresh);
            this.pnlSelectedOrderDetails.Controls.Add(this.lblSelectedTotal);
            this.pnlSelectedOrderDetails.Controls.Add(this.lblSelectedPickupDate);
            this.pnlSelectedOrderDetails.Controls.Add(this.lblSelectedOrderDate);
            this.pnlSelectedOrderDetails.Controls.Add(this.lblSelectedOrderID);
            this.pnlSelectedOrderDetails.Controls.Add(this.label19);
            this.pnlSelectedOrderDetails.Controls.Add(this.label20);
            this.pnlSelectedOrderDetails.Location = new System.Drawing.Point(13, 424);
            this.pnlSelectedOrderDetails.Name = "pnlSelectedOrderDetails";
            this.pnlSelectedOrderDetails.Size = new System.Drawing.Size(920, 128);
            this.pnlSelectedOrderDetails.TabIndex = 53;
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(481, 88);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(139, 34);
            this.btnExportExcel.TabIndex = 47;
            this.btnExportExcel.Text = "EXPORT EXCEL";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnExportPDF
            // 
            this.btnExportPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnExportPDF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportPDF.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportPDF.ForeColor = System.Drawing.Color.White;
            this.btnExportPDF.Location = new System.Drawing.Point(324, 88);
            this.btnExportPDF.Name = "btnExportPDF";
            this.btnExportPDF.Size = new System.Drawing.Size(121, 34);
            this.btnExportPDF.TabIndex = 46;
            this.btnExportPDF.Text = "EXPORT PDF";
            this.btnExportPDF.UseVisualStyleBackColor = false;
            this.btnExportPDF.Click += new System.EventHandler(this.btnExportPDF_Click);
            // 
            // btnViewItems
            // 
            this.btnViewItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnViewItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewItems.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewItems.ForeColor = System.Drawing.Color.White;
            this.btnViewItems.Location = new System.Drawing.Point(168, 88);
            this.btnViewItems.Name = "btnViewItems";
            this.btnViewItems.Size = new System.Drawing.Size(120, 34);
            this.btnViewItems.TabIndex = 45;
            this.btnViewItems.Text = "VIEW ITEMS";
            this.btnViewItems.UseVisualStyleBackColor = false;
            this.btnViewItems.Click += new System.EventHandler(this.btnViewItems_Click);
            // 
            // lblSelectedMedicineCount
            // 
            this.lblSelectedMedicineCount.AutoSize = true;
            this.lblSelectedMedicineCount.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedMedicineCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedMedicineCount.Location = new System.Drawing.Point(712, 48);
            this.lblSelectedMedicineCount.Name = "lblSelectedMedicineCount";
            this.lblSelectedMedicineCount.Size = new System.Drawing.Size(147, 23);
            this.lblSelectedMedicineCount.TabIndex = 44;
            this.lblSelectedMedicineCount.Text = "Medicine Count: -";
            this.lblSelectedMedicineCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedStatus
            // 
            this.lblSelectedStatus.AutoSize = true;
            this.lblSelectedStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedStatus.Location = new System.Drawing.Point(251, 48);
            this.lblSelectedStatus.Name = "lblSelectedStatus";
            this.lblSelectedStatus.Size = new System.Drawing.Size(72, 23);
            this.lblSelectedStatus.TabIndex = 43;
            this.lblSelectedStatus.Text = "Status: -";
            this.lblSelectedStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(656, 88);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 34);
            this.btnRefresh.TabIndex = 41;
            this.btnRefresh.Text = "REFRESH";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblSelectedTotal
            // 
            this.lblSelectedTotal.AutoSize = true;
            this.lblSelectedTotal.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedTotal.Location = new System.Drawing.Point(712, 10);
            this.lblSelectedTotal.Name = "lblSelectedTotal";
            this.lblSelectedTotal.Size = new System.Drawing.Size(112, 23);
            this.lblSelectedTotal.TabIndex = 38;
            this.lblSelectedTotal.Text = "Total: Rs. 0.00";
            this.lblSelectedTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedPickupDate
            // 
            this.lblSelectedPickupDate.AutoSize = true;
            this.lblSelectedPickupDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedPickupDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedPickupDate.Location = new System.Drawing.Point(483, 48);
            this.lblSelectedPickupDate.Name = "lblSelectedPickupDate";
            this.lblSelectedPickupDate.Size = new System.Drawing.Size(117, 23);
            this.lblSelectedPickupDate.TabIndex = 37;
            this.lblSelectedPickupDate.Text = "Pickup Date: -";
            this.lblSelectedPickupDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedOrderDate
            // 
            this.lblSelectedOrderDate.AutoSize = true;
            this.lblSelectedOrderDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedOrderDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedOrderDate.Location = new System.Drawing.Point(483, 10);
            this.lblSelectedOrderDate.Name = "lblSelectedOrderDate";
            this.lblSelectedOrderDate.Size = new System.Drawing.Size(111, 23);
            this.lblSelectedOrderDate.TabIndex = 36;
            this.lblSelectedOrderDate.Text = "Order Date: -";
            this.lblSelectedOrderDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedOrderID
            // 
            this.lblSelectedOrderID.AutoSize = true;
            this.lblSelectedOrderID.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedOrderID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedOrderID.Location = new System.Drawing.Point(251, 10);
            this.lblSelectedOrderID.Name = "lblSelectedOrderID";
            this.lblSelectedOrderID.Size = new System.Drawing.Size(92, 23);
            this.lblSelectedOrderID.TabIndex = 35;
            this.lblSelectedOrderID.Text = "Order ID: -";
            this.lblSelectedOrderID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label19.Location = new System.Drawing.Point(45, -502);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(227, 30);
            this.label19.TabIndex = 34;
            this.label19.Text = "Account Information";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label20.Location = new System.Drawing.Point(3, 3);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(245, 30);
            this.label20.TabIndex = 1;
            this.label20.Text = "Selected Order Details";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlOrderHistoryTable
            // 
            this.pnlOrderHistoryTable.BackColor = System.Drawing.Color.White;
            this.pnlOrderHistoryTable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderHistoryTable.Controls.Add(this.dgvOrderHistory);
            this.pnlOrderHistoryTable.Controls.Add(this.label16);
            this.pnlOrderHistoryTable.Controls.Add(this.label17);
            this.pnlOrderHistoryTable.Location = new System.Drawing.Point(13, 189);
            this.pnlOrderHistoryTable.Name = "pnlOrderHistoryTable";
            this.pnlOrderHistoryTable.Size = new System.Drawing.Size(920, 234);
            this.pnlOrderHistoryTable.TabIndex = 52;
            // 
            // dgvOrderHistory
            // 
            this.dgvOrderHistory.AllowUserToAddRows = false;
            this.dgvOrderHistory.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.dgvOrderHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrderHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrderHistory.EnableHeadersVisualStyles = false;
            this.dgvOrderHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.dgvOrderHistory.Location = new System.Drawing.Point(21, 44);
            this.dgvOrderHistory.MultiSelect = false;
            this.dgvOrderHistory.Name = "dgvOrderHistory";
            this.dgvOrderHistory.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrderHistory.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOrderHistory.RowHeadersVisible = false;
            this.dgvOrderHistory.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvOrderHistory.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOrderHistory.RowTemplate.Height = 24;
            this.dgvOrderHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderHistory.Size = new System.Drawing.Size(880, 180);
            this.dgvOrderHistory.TabIndex = 35;
            this.dgvOrderHistory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrderHistory_CellContentClick);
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
            this.label17.Size = new System.Drawing.Size(199, 30);
            this.label17.TabIndex = 1;
            this.label17.Text = "Order History List";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalSpent
            // 
            this.pnlTotalSpent.BackColor = System.Drawing.Color.White;
            this.pnlTotalSpent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalSpent.Controls.Add(this.lblTotalSpent);
            this.pnlTotalSpent.Controls.Add(this.label15);
            this.pnlTotalSpent.Location = new System.Drawing.Point(721, 103);
            this.pnlTotalSpent.Name = "pnlTotalSpent";
            this.pnlTotalSpent.Size = new System.Drawing.Size(210, 85);
            this.pnlTotalSpent.TabIndex = 49;
            // 
            // lblTotalSpent
            // 
            this.lblTotalSpent.AutoSize = true;
            this.lblTotalSpent.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSpent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalSpent.Location = new System.Drawing.Point(93, 37);
            this.lblTotalSpent.Name = "lblTotalSpent";
            this.lblTotalSpent.Size = new System.Drawing.Size(33, 38);
            this.lblTotalSpent.TabIndex = 7;
            this.lblTotalSpent.Text = "0";
            this.lblTotalSpent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label15.Location = new System.Drawing.Point(62, 3);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(95, 23);
            this.label15.TabIndex = 6;
            this.label15.Text = "Total Spent";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCancelledOrders
            // 
            this.pnlCancelledOrders.BackColor = System.Drawing.Color.White;
            this.pnlCancelledOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCancelledOrders.Controls.Add(this.lblCancelledOrders);
            this.pnlCancelledOrders.Controls.Add(this.label13);
            this.pnlCancelledOrders.Location = new System.Drawing.Point(485, 103);
            this.pnlCancelledOrders.Name = "pnlCancelledOrders";
            this.pnlCancelledOrders.Size = new System.Drawing.Size(210, 85);
            this.pnlCancelledOrders.TabIndex = 50;
            // 
            // lblCancelledOrders
            // 
            this.lblCancelledOrders.AutoSize = true;
            this.lblCancelledOrders.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCancelledOrders.Location = new System.Drawing.Point(90, 37);
            this.lblCancelledOrders.Name = "lblCancelledOrders";
            this.lblCancelledOrders.Size = new System.Drawing.Size(33, 38);
            this.lblCancelledOrders.TabIndex = 7;
            this.lblCancelledOrders.Text = "0";
            this.lblCancelledOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label13.Location = new System.Drawing.Point(36, 3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(140, 23);
            this.label13.TabIndex = 6;
            this.label13.Text = "Cancelled Orders";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDeliveredOrders
            // 
            this.pnlDeliveredOrders.BackColor = System.Drawing.Color.White;
            this.pnlDeliveredOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDeliveredOrders.Controls.Add(this.lblDeliveredOrders);
            this.pnlDeliveredOrders.Controls.Add(this.label11);
            this.pnlDeliveredOrders.Location = new System.Drawing.Point(249, 103);
            this.pnlDeliveredOrders.Name = "pnlDeliveredOrders";
            this.pnlDeliveredOrders.Size = new System.Drawing.Size(210, 85);
            this.pnlDeliveredOrders.TabIndex = 51;
            // 
            // lblDeliveredOrders
            // 
            this.lblDeliveredOrders.AutoSize = true;
            this.lblDeliveredOrders.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveredOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDeliveredOrders.Location = new System.Drawing.Point(88, 37);
            this.lblDeliveredOrders.Name = "lblDeliveredOrders";
            this.lblDeliveredOrders.Size = new System.Drawing.Size(33, 38);
            this.lblDeliveredOrders.TabIndex = 7;
            this.lblDeliveredOrders.Text = "0";
            this.lblDeliveredOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label11.Location = new System.Drawing.Point(36, 3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(137, 23);
            this.label11.TabIndex = 6;
            this.label11.Text = "Delivered Orders";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalOrders
            // 
            this.pnlTotalOrders.BackColor = System.Drawing.Color.White;
            this.pnlTotalOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalOrders.Controls.Add(this.lblTotalOrders);
            this.pnlTotalOrders.Controls.Add(this.label12);
            this.pnlTotalOrders.Location = new System.Drawing.Point(13, 103);
            this.pnlTotalOrders.Name = "pnlTotalOrders";
            this.pnlTotalOrders.Size = new System.Drawing.Size(210, 85);
            this.pnlTotalOrders.TabIndex = 48;
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalOrders.Location = new System.Drawing.Point(90, 37);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(33, 38);
            this.lblTotalOrders.TabIndex = 7;
            this.lblTotalOrders.Text = "0";
            this.lblTotalOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label12.Location = new System.Drawing.Point(55, 3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(102, 23);
            this.label12.TabIndex = 6;
            this.label12.Text = "Total Orders";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlOrderHistoryFilter
            // 
            this.pnlOrderHistoryFilter.BackColor = System.Drawing.Color.White;
            this.pnlOrderHistoryFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderHistoryFilter.Controls.Add(this.txtSearchOrder);
            this.pnlOrderHistoryFilter.Controls.Add(this.label8);
            this.pnlOrderHistoryFilter.Controls.Add(this.dtpDateTo);
            this.pnlOrderHistoryFilter.Controls.Add(this.dtpDateFrom);
            this.pnlOrderHistoryFilter.Controls.Add(this.label18);
            this.pnlOrderHistoryFilter.Controls.Add(this.label6);
            this.pnlOrderHistoryFilter.Controls.Add(this.btnClearSearch);
            this.pnlOrderHistoryFilter.Controls.Add(this.btnSearchHistory);
            this.pnlOrderHistoryFilter.Controls.Add(this.label5);
            this.pnlOrderHistoryFilter.Controls.Add(this.cmbOrderStatus);
            this.pnlOrderHistoryFilter.Controls.Add(this.label7);
            this.pnlOrderHistoryFilter.Location = new System.Drawing.Point(12, 2);
            this.pnlOrderHistoryFilter.Name = "pnlOrderHistoryFilter";
            this.pnlOrderHistoryFilter.Size = new System.Drawing.Size(920, 100);
            this.pnlOrderHistoryFilter.TabIndex = 2;
            // 
            // txtSearchOrder
            // 
            this.txtSearchOrder.BackColor = System.Drawing.Color.White;
            this.txtSearchOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtSearchOrder.Location = new System.Drawing.Point(134, 67);
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.Size = new System.Drawing.Size(230, 27);
            this.txtSearchOrder.TabIndex = 21;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label8.Location = new System.Drawing.Point(134, 44);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(147, 20);
            this.label8.TabIndex = 20;
            this.label8.Text = "Order ID / Medicine";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(638, 59);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(140, 30);
            this.dtpDateTo.TabIndex = 19;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(638, 11);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(140, 30);
            this.dtpDateFrom.TabIndex = 18;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label18.Location = new System.Drawing.Point(549, 61);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(63, 20);
            this.label18.TabIndex = 15;
            this.label18.Text = "Date To";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label6.Location = new System.Drawing.Point(549, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "Date From";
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
            // btnSearchHistory
            // 
            this.btnSearchHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnSearchHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchHistory.ForeColor = System.Drawing.Color.White;
            this.btnSearchHistory.Location = new System.Drawing.Point(796, 11);
            this.btnSearchHistory.Name = "btnSearchHistory";
            this.btnSearchHistory.Size = new System.Drawing.Size(110, 34);
            this.btnSearchHistory.TabIndex = 12;
            this.btnSearchHistory.Text = "SEARCH";
            this.btnSearchHistory.UseVisualStyleBackColor = false;
            this.btnSearchHistory.Click += new System.EventHandler(this.btnSearchHistory_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label5.Location = new System.Drawing.Point(3, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(216, 30);
            this.label5.TabIndex = 11;
            this.label5.Text = "Order History Filter";
            // 
            // cmbOrderStatus
            // 
            this.cmbOrderStatus.AutoCompleteCustomSource.AddRange(new string[] {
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
            this.cmbOrderStatus.BackColor = System.Drawing.Color.White;
            this.cmbOrderStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOrderStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbOrderStatus.FormattingEnabled = true;
            this.cmbOrderStatus.Items.AddRange(new object[] {
            "All Status",
            "Pending",
            "Ready for Pickup",
            "Delivered",
            "Cancelled"});
            this.cmbOrderStatus.Location = new System.Drawing.Point(377, 66);
            this.cmbOrderStatus.Name = "cmbOrderStatus";
            this.cmbOrderStatus.Size = new System.Drawing.Size(160, 28);
            this.cmbOrderStatus.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label7.Location = new System.Drawing.Point(377, 44);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 20);
            this.label7.TabIndex = 2;
            this.label7.Text = "Order Status";
            // 
            // frmOrderHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmOrderHistory";
            this.Text = "SmartMed Pharmacy - Order History";
            this.Load += new System.EventHandler(this.frmOrderHistory_Load);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlSelectedOrderDetails.ResumeLayout(false);
            this.pnlSelectedOrderDetails.PerformLayout();
            this.pnlOrderHistoryTable.ResumeLayout(false);
            this.pnlOrderHistoryTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderHistory)).EndInit();
            this.pnlTotalSpent.ResumeLayout(false);
            this.pnlTotalSpent.PerformLayout();
            this.pnlCancelledOrders.ResumeLayout(false);
            this.pnlCancelledOrders.PerformLayout();
            this.pnlDeliveredOrders.ResumeLayout(false);
            this.pnlDeliveredOrders.PerformLayout();
            this.pnlTotalOrders.ResumeLayout(false);
            this.pnlTotalOrders.PerformLayout();
            this.pnlOrderHistoryFilter.ResumeLayout(false);
            this.pnlOrderHistoryFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlOrderHistoryFilter;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnSearchHistory;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbOrderStatus;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSearchOrder;
        private System.Windows.Forms.Panel pnlTotalSpent;
        private System.Windows.Forms.Label lblTotalSpent;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel pnlCancelledOrders;
        private System.Windows.Forms.Label lblCancelledOrders;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel pnlDeliveredOrders;
        private System.Windows.Forms.Label lblDeliveredOrders;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel pnlTotalOrders;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel pnlOrderHistoryTable;
        private System.Windows.Forms.DataGridView dgvOrderHistory;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Panel pnlSelectedOrderDetails;
        private System.Windows.Forms.Button btnViewItems;
        private System.Windows.Forms.Label lblSelectedMedicineCount;
        private System.Windows.Forms.Label lblSelectedStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSelectedTotal;
        private System.Windows.Forms.Label lblSelectedPickupDate;
        private System.Windows.Forms.Label lblSelectedOrderDate;
        private System.Windows.Forms.Label lblSelectedOrderID;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnExportPDF;
    }
}