namespace SmartMedPharmacy.Customer
{
    partial class frmTrackOrders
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
            this.pnlSelectedMedicine = new System.Windows.Forms.Panel();
            this.btnViewOrderItems = new System.Windows.Forms.Button();
            this.lblSelectedPrescription = new System.Windows.Forms.Label();
            this.lblSelectedStatus = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSelectedTotal = new System.Windows.Forms.Label();
            this.lblSelectedPickupDate = new System.Windows.Forms.Label();
            this.lblSelectedOrderDate = new System.Windows.Forms.Label();
            this.lblSelectedOrderID = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.pnlCurrentOrders = new System.Windows.Forms.Panel();
            this.dgvTrackOrders = new System.Windows.Forms.DataGridView();
            this.label11 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.pnlCancelledOrders = new System.Windows.Forms.Panel();
            this.lblCancelledOrders = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.pnlDeliveredOrders = new System.Windows.Forms.Panel();
            this.lblDeliveredOrders = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.pnlReadyOrders = new System.Windows.Forms.Panel();
            this.lblReadyForPickup = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.pnlPendingOrders = new System.Windows.Forms.Panel();
            this.lblPendingOrders = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.pnlOrderSearch = new System.Windows.Forms.Panel();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSearchOrder = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbSearchOrderStatus = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlMainContent.SuspendLayout();
            this.pnlSelectedMedicine.SuspendLayout();
            this.pnlCurrentOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrackOrders)).BeginInit();
            this.pnlCancelledOrders.SuspendLayout();
            this.pnlDeliveredOrders.SuspendLayout();
            this.pnlReadyOrders.SuspendLayout();
            this.pnlPendingOrders.SuspendLayout();
            this.pnlOrderSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Controls.Add(this.pnlSelectedMedicine);
            this.pnlMainContent.Controls.Add(this.pnlCurrentOrders);
            this.pnlMainContent.Controls.Add(this.pnlCancelledOrders);
            this.pnlMainContent.Controls.Add(this.pnlDeliveredOrders);
            this.pnlMainContent.Controls.Add(this.pnlReadyOrders);
            this.pnlMainContent.Controls.Add(this.pnlPendingOrders);
            this.pnlMainContent.Controls.Add(this.pnlOrderSearch);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 8;
            // 
            // pnlSelectedMedicine
            // 
            this.pnlSelectedMedicine.BackColor = System.Drawing.Color.White;
            this.pnlSelectedMedicine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSelectedMedicine.Controls.Add(this.btnViewOrderItems);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedPrescription);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedStatus);
            this.pnlSelectedMedicine.Controls.Add(this.btnRefresh);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedTotal);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedPickupDate);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedOrderDate);
            this.pnlSelectedMedicine.Controls.Add(this.lblSelectedOrderID);
            this.pnlSelectedMedicine.Controls.Add(this.label18);
            this.pnlSelectedMedicine.Controls.Add(this.label19);
            this.pnlSelectedMedicine.Location = new System.Drawing.Point(13, 433);
            this.pnlSelectedMedicine.Name = "pnlSelectedMedicine";
            this.pnlSelectedMedicine.Size = new System.Drawing.Size(920, 118);
            this.pnlSelectedMedicine.TabIndex = 49;
            // 
            // btnViewOrderItems
            // 
            this.btnViewOrderItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnViewOrderItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewOrderItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewOrderItems.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewOrderItems.ForeColor = System.Drawing.Color.White;
            this.btnViewOrderItems.Location = new System.Drawing.Point(669, 3);
            this.btnViewOrderItems.Name = "btnViewOrderItems";
            this.btnViewOrderItems.Size = new System.Drawing.Size(120, 34);
            this.btnViewOrderItems.TabIndex = 45;
            this.btnViewOrderItems.Text = "VIEW ITEMS";
            this.btnViewOrderItems.UseVisualStyleBackColor = false;
            this.btnViewOrderItems.Click += new System.EventHandler(this.btnViewOrderItems_Click);
            // 
            // lblSelectedPrescription
            // 
            this.lblSelectedPrescription.AutoSize = true;
            this.lblSelectedPrescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedPrescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedPrescription.Location = new System.Drawing.Point(546, 81);
            this.lblSelectedPrescription.Name = "lblSelectedPrescription";
            this.lblSelectedPrescription.Size = new System.Drawing.Size(116, 23);
            this.lblSelectedPrescription.TabIndex = 44;
            this.lblSelectedPrescription.Text = "Prescription: -";
            this.lblSelectedPrescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedStatus
            // 
            this.lblSelectedStatus.AutoSize = true;
            this.lblSelectedStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedStatus.Location = new System.Drawing.Point(317, 81);
            this.lblSelectedStatus.Name = "lblSelectedStatus";
            this.lblSelectedStatus.Size = new System.Drawing.Size(72, 23);
            this.lblSelectedStatus.TabIndex = 43;
            this.lblSelectedStatus.Text = "Status: -";
            this.lblSelectedStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(795, 3);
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
            this.lblSelectedTotal.Location = new System.Drawing.Point(546, 43);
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
            this.lblSelectedPickupDate.Location = new System.Drawing.Point(75, 81);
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
            this.lblSelectedOrderDate.Location = new System.Drawing.Point(317, 43);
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
            this.lblSelectedOrderID.Location = new System.Drawing.Point(75, 43);
            this.lblSelectedOrderID.Name = "lblSelectedOrderID";
            this.lblSelectedOrderID.Size = new System.Drawing.Size(92, 23);
            this.lblSelectedOrderID.TabIndex = 35;
            this.lblSelectedOrderID.Text = "Order ID: -";
            this.lblSelectedOrderID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label18.Location = new System.Drawing.Point(45, -502);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(227, 30);
            this.label18.TabIndex = 34;
            this.label18.Text = "Account Information";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label19.Location = new System.Drawing.Point(3, 3);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(245, 30);
            this.label19.TabIndex = 1;
            this.label19.Text = "Selected Order Details";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCurrentOrders
            // 
            this.pnlCurrentOrders.BackColor = System.Drawing.Color.White;
            this.pnlCurrentOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCurrentOrders.Controls.Add(this.dgvTrackOrders);
            this.pnlCurrentOrders.Controls.Add(this.label11);
            this.pnlCurrentOrders.Controls.Add(this.label16);
            this.pnlCurrentOrders.Location = new System.Drawing.Point(13, 189);
            this.pnlCurrentOrders.Name = "pnlCurrentOrders";
            this.pnlCurrentOrders.Size = new System.Drawing.Size(920, 241);
            this.pnlCurrentOrders.TabIndex = 48;
            // 
            // dgvTrackOrders
            // 
            this.dgvTrackOrders.AllowUserToAddRows = false;
            this.dgvTrackOrders.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.dgvTrackOrders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTrackOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTrackOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvTrackOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrackOrders.EnableHeadersVisualStyles = false;
            this.dgvTrackOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.dgvTrackOrders.Location = new System.Drawing.Point(21, 44);
            this.dgvTrackOrders.MultiSelect = false;
            this.dgvTrackOrders.Name = "dgvTrackOrders";
            this.dgvTrackOrders.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTrackOrders.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTrackOrders.RowHeadersVisible = false;
            this.dgvTrackOrders.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvTrackOrders.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTrackOrders.RowTemplate.Height = 24;
            this.dgvTrackOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrackOrders.Size = new System.Drawing.Size(880, 189);
            this.dgvTrackOrders.TabIndex = 35;
            this.dgvTrackOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrackOrders_CellContentClick);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label11.Location = new System.Drawing.Point(45, -502);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(227, 30);
            this.label11.TabIndex = 34;
            this.label11.Text = "Account Information";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label16.Location = new System.Drawing.Point(3, 3);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(169, 30);
            this.label16.TabIndex = 1;
            this.label16.Text = "Current Orders";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCancelledOrders
            // 
            this.pnlCancelledOrders.BackColor = System.Drawing.Color.White;
            this.pnlCancelledOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCancelledOrders.Controls.Add(this.lblCancelledOrders);
            this.pnlCancelledOrders.Controls.Add(this.label15);
            this.pnlCancelledOrders.Location = new System.Drawing.Point(720, 102);
            this.pnlCancelledOrders.Name = "pnlCancelledOrders";
            this.pnlCancelledOrders.Size = new System.Drawing.Size(210, 85);
            this.pnlCancelledOrders.TabIndex = 45;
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
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label15.Location = new System.Drawing.Point(36, 3);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(140, 23);
            this.label15.TabIndex = 6;
            this.label15.Text = "Cancelled Orders";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDeliveredOrders
            // 
            this.pnlDeliveredOrders.BackColor = System.Drawing.Color.White;
            this.pnlDeliveredOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDeliveredOrders.Controls.Add(this.lblDeliveredOrders);
            this.pnlDeliveredOrders.Controls.Add(this.label13);
            this.pnlDeliveredOrders.Location = new System.Drawing.Point(484, 102);
            this.pnlDeliveredOrders.Name = "pnlDeliveredOrders";
            this.pnlDeliveredOrders.Size = new System.Drawing.Size(210, 85);
            this.pnlDeliveredOrders.TabIndex = 46;
            // 
            // lblDeliveredOrders
            // 
            this.lblDeliveredOrders.AutoSize = true;
            this.lblDeliveredOrders.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveredOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDeliveredOrders.Location = new System.Drawing.Point(91, 37);
            this.lblDeliveredOrders.Name = "lblDeliveredOrders";
            this.lblDeliveredOrders.Size = new System.Drawing.Size(33, 38);
            this.lblDeliveredOrders.TabIndex = 7;
            this.lblDeliveredOrders.Text = "0";
            this.lblDeliveredOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label13.Location = new System.Drawing.Point(39, 3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(137, 23);
            this.label13.TabIndex = 6;
            this.label13.Text = "Delivered Orders";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlReadyOrders
            // 
            this.pnlReadyOrders.BackColor = System.Drawing.Color.White;
            this.pnlReadyOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReadyOrders.Controls.Add(this.lblReadyForPickup);
            this.pnlReadyOrders.Controls.Add(this.label9);
            this.pnlReadyOrders.Location = new System.Drawing.Point(248, 102);
            this.pnlReadyOrders.Name = "pnlReadyOrders";
            this.pnlReadyOrders.Size = new System.Drawing.Size(210, 85);
            this.pnlReadyOrders.TabIndex = 47;
            // 
            // lblReadyForPickup
            // 
            this.lblReadyForPickup.AutoSize = true;
            this.lblReadyForPickup.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyForPickup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblReadyForPickup.Location = new System.Drawing.Point(90, 37);
            this.lblReadyForPickup.Name = "lblReadyForPickup";
            this.lblReadyForPickup.Size = new System.Drawing.Size(33, 38);
            this.lblReadyForPickup.TabIndex = 7;
            this.lblReadyForPickup.Text = "0";
            this.lblReadyForPickup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label9.Location = new System.Drawing.Point(38, 3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(137, 23);
            this.label9.TabIndex = 6;
            this.label9.Text = "Ready for Pickup";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlPendingOrders
            // 
            this.pnlPendingOrders.BackColor = System.Drawing.Color.White;
            this.pnlPendingOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPendingOrders.Controls.Add(this.lblPendingOrders);
            this.pnlPendingOrders.Controls.Add(this.label12);
            this.pnlPendingOrders.Location = new System.Drawing.Point(12, 102);
            this.pnlPendingOrders.Name = "pnlPendingOrders";
            this.pnlPendingOrders.Size = new System.Drawing.Size(210, 85);
            this.pnlPendingOrders.TabIndex = 44;
            // 
            // lblPendingOrders
            // 
            this.lblPendingOrders.AutoSize = true;
            this.lblPendingOrders.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendingOrders.Location = new System.Drawing.Point(89, 37);
            this.lblPendingOrders.Name = "lblPendingOrders";
            this.lblPendingOrders.Size = new System.Drawing.Size(33, 38);
            this.lblPendingOrders.TabIndex = 7;
            this.lblPendingOrders.Text = "0";
            this.lblPendingOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label12.Location = new System.Drawing.Point(41, 3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(128, 23);
            this.label12.TabIndex = 6;
            this.label12.Text = "Pending Orders";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlOrderSearch
            // 
            this.pnlOrderSearch.BackColor = System.Drawing.Color.White;
            this.pnlOrderSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderSearch.Controls.Add(this.btnClearSearch);
            this.pnlOrderSearch.Controls.Add(this.btnSearch);
            this.pnlOrderSearch.Controls.Add(this.label5);
            this.pnlOrderSearch.Controls.Add(this.txtSearchOrder);
            this.pnlOrderSearch.Controls.Add(this.label6);
            this.pnlOrderSearch.Controls.Add(this.cmbSearchOrderStatus);
            this.pnlOrderSearch.Controls.Add(this.label7);
            this.pnlOrderSearch.Location = new System.Drawing.Point(12, 5);
            this.pnlOrderSearch.Name = "pnlOrderSearch";
            this.pnlOrderSearch.Size = new System.Drawing.Size(920, 95);
            this.pnlOrderSearch.TabIndex = 2;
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
            this.label5.Size = new System.Drawing.Size(149, 30);
            this.label5.TabIndex = 11;
            this.label5.Text = "Search Order";
            // 
            // txtSearchOrder
            // 
            this.txtSearchOrder.BackColor = System.Drawing.Color.White;
            this.txtSearchOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtSearchOrder.Location = new System.Drawing.Point(443, 16);
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.Size = new System.Drawing.Size(300, 27);
            this.txtSearchOrder.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label6.Location = new System.Drawing.Point(236, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(193, 20);
            this.label6.TabIndex = 1;
            this.label6.Text = "Order ID / Medicine Name";
            // 
            // cmbSearchOrderStatus
            // 
            this.cmbSearchOrderStatus.AutoCompleteCustomSource.AddRange(new string[] {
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
            this.cmbSearchOrderStatus.BackColor = System.Drawing.Color.White;
            this.cmbSearchOrderStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSearchOrderStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbSearchOrderStatus.FormattingEnabled = true;
            this.cmbSearchOrderStatus.Items.AddRange(new object[] {
            "All Status",
            "Pending",
            "Ready for Pickup",
            "Delivered",
            "Cancelled"});
            this.cmbSearchOrderStatus.Location = new System.Drawing.Point(443, 56);
            this.cmbSearchOrderStatus.Name = "cmbSearchOrderStatus";
            this.cmbSearchOrderStatus.Size = new System.Drawing.Size(200, 28);
            this.cmbSearchOrderStatus.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label7.Location = new System.Drawing.Point(236, 60);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 20);
            this.label7.TabIndex = 2;
            this.label7.Text = "Order Status";
            // 
            // frmTrackOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmTrackOrders";
            this.Text = "SmartMed Pharmacy - Track Orders";
            this.Load += new System.EventHandler(this.frmTrackOrders_Load);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlSelectedMedicine.ResumeLayout(false);
            this.pnlSelectedMedicine.PerformLayout();
            this.pnlCurrentOrders.ResumeLayout(false);
            this.pnlCurrentOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrackOrders)).EndInit();
            this.pnlCancelledOrders.ResumeLayout(false);
            this.pnlCancelledOrders.PerformLayout();
            this.pnlDeliveredOrders.ResumeLayout(false);
            this.pnlDeliveredOrders.PerformLayout();
            this.pnlReadyOrders.ResumeLayout(false);
            this.pnlReadyOrders.PerformLayout();
            this.pnlPendingOrders.ResumeLayout(false);
            this.pnlPendingOrders.PerformLayout();
            this.pnlOrderSearch.ResumeLayout(false);
            this.pnlOrderSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlOrderSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSearchOrder;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbSearchOrderStatus;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel pnlCancelledOrders;
        private System.Windows.Forms.Label lblCancelledOrders;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel pnlDeliveredOrders;
        private System.Windows.Forms.Label lblDeliveredOrders;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel pnlReadyOrders;
        private System.Windows.Forms.Label lblReadyForPickup;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel pnlPendingOrders;
        private System.Windows.Forms.Label lblPendingOrders;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel pnlCurrentOrders;
        private System.Windows.Forms.DataGridView dgvTrackOrders;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel pnlSelectedMedicine;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSelectedTotal;
        private System.Windows.Forms.Label lblSelectedPickupDate;
        private System.Windows.Forms.Label lblSelectedOrderDate;
        private System.Windows.Forms.Label lblSelectedOrderID;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lblSelectedPrescription;
        private System.Windows.Forms.Label lblSelectedStatus;
        private System.Windows.Forms.Button btnViewOrderItems;
    }
}