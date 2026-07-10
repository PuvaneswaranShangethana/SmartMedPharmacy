namespace SmartMedPharmacy.Customer
{
    partial class frmDashboardCustomer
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
            this.pnlRecentOrders = new System.Windows.Forms.Panel();
            this.dgvRecentOrders = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.pnlQuickActions = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.btnQuickSearch = new System.Windows.Forms.Button();
            this.btnQuickTrack = new System.Windows.Forms.Button();
            this.btnQuickCart = new System.Windows.Forms.Button();
            this.btnQuickPrescription = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlOrderHistory = new System.Windows.Forms.Panel();
            this.lblOrderHistory = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.pnlPrescriptions = new System.Windows.Forms.Panel();
            this.lblUploadedPrescriptions = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.pnlCartItems = new System.Windows.Forms.Panel();
            this.lblCartItems = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.pnlDeliveredOrders = new System.Windows.Forms.Panel();
            this.lblDeliveredOrders = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.pnlPendingOrders = new System.Windows.Forms.Panel();
            this.lblPendingOrders = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlTotalOrders = new System.Windows.Forms.Panel();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlRecentOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).BeginInit();
            this.pnlQuickActions.SuspendLayout();
            this.pnlOrderHistory.SuspendLayout();
            this.pnlPrescriptions.SuspendLayout();
            this.pnlCartItems.SuspendLayout();
            this.pnlDeliveredOrders.SuspendLayout();
            this.pnlPendingOrders.SuspendLayout();
            this.pnlTotalOrders.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRecentOrders
            // 
            this.pnlRecentOrders.BackColor = System.Drawing.Color.White;
            this.pnlRecentOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRecentOrders.Controls.Add(this.dgvRecentOrders);
            this.pnlRecentOrders.Controls.Add(this.label9);
            this.pnlRecentOrders.Controls.Add(this.label11);
            this.pnlRecentOrders.Location = new System.Drawing.Point(13, 330);
            this.pnlRecentOrders.Name = "pnlRecentOrders";
            this.pnlRecentOrders.Size = new System.Drawing.Size(920, 220);
            this.pnlRecentOrders.TabIndex = 47;
            // 
            // dgvRecentOrders
            // 
            this.dgvRecentOrders.AllowUserToAddRows = false;
            this.dgvRecentOrders.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.dgvRecentOrders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecentOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentOrders.EnableHeadersVisualStyles = false;
            this.dgvRecentOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.dgvRecentOrders.Location = new System.Drawing.Point(21, 52);
            this.dgvRecentOrders.MultiSelect = false;
            this.dgvRecentOrders.Name = "dgvRecentOrders";
            this.dgvRecentOrders.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecentOrders.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecentOrders.RowHeadersVisible = false;
            this.dgvRecentOrders.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRecentOrders.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRecentOrders.RowTemplate.Height = 24;
            this.dgvRecentOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentOrders.Size = new System.Drawing.Size(880, 155);
            this.dgvRecentOrders.TabIndex = 35;
            this.dgvRecentOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecentOrders_CellContentClick);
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
            this.label11.Size = new System.Drawing.Size(160, 30);
            this.label11.TabIndex = 1;
            this.label11.Text = "Recent Orders";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlQuickActions
            // 
            this.pnlQuickActions.BackColor = System.Drawing.Color.White;
            this.pnlQuickActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuickActions.Controls.Add(this.label7);
            this.pnlQuickActions.Controls.Add(this.btnQuickSearch);
            this.pnlQuickActions.Controls.Add(this.btnQuickTrack);
            this.pnlQuickActions.Controls.Add(this.btnQuickCart);
            this.pnlQuickActions.Controls.Add(this.btnQuickPrescription);
            this.pnlQuickActions.Controls.Add(this.label6);
            this.pnlQuickActions.Location = new System.Drawing.Point(13, 222);
            this.pnlQuickActions.Name = "pnlQuickActions";
            this.pnlQuickActions.Size = new System.Drawing.Size(920, 105);
            this.pnlQuickActions.TabIndex = 46;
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
            // btnQuickSearch
            // 
            this.btnQuickSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnQuickSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickSearch.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuickSearch.ForeColor = System.Drawing.Color.White;
            this.btnQuickSearch.Location = new System.Drawing.Point(147, 43);
            this.btnQuickSearch.Name = "btnQuickSearch";
            this.btnQuickSearch.Size = new System.Drawing.Size(183, 38);
            this.btnQuickSearch.TabIndex = 35;
            this.btnQuickSearch.Text = "SEARCH MEDICINES";
            this.btnQuickSearch.UseVisualStyleBackColor = false;
            this.btnQuickSearch.Click += new System.EventHandler(this.btnQuickSearch_Click);
            // 
            // btnQuickTrack
            // 
            this.btnQuickTrack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnQuickTrack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickTrack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickTrack.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuickTrack.ForeColor = System.Drawing.Color.White;
            this.btnQuickTrack.Location = new System.Drawing.Point(494, 43);
            this.btnQuickTrack.Name = "btnQuickTrack";
            this.btnQuickTrack.Size = new System.Drawing.Size(170, 38);
            this.btnQuickTrack.TabIndex = 38;
            this.btnQuickTrack.Text = "TRACK ORDERS";
            this.btnQuickTrack.UseVisualStyleBackColor = false;
            this.btnQuickTrack.Click += new System.EventHandler(this.btnQuickTrack_Click);
            // 
            // btnQuickCart
            // 
            this.btnQuickCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnQuickCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickCart.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuickCart.ForeColor = System.Drawing.Color.White;
            this.btnQuickCart.Location = new System.Drawing.Point(337, 43);
            this.btnQuickCart.Name = "btnQuickCart";
            this.btnQuickCart.Size = new System.Drawing.Size(150, 38);
            this.btnQuickCart.TabIndex = 36;
            this.btnQuickCart.Text = "MY CART";
            this.btnQuickCart.UseVisualStyleBackColor = false;
            this.btnQuickCart.Click += new System.EventHandler(this.btnQuickCart_Click);
            // 
            // btnQuickPrescription
            // 
            this.btnQuickPrescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnQuickPrescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickPrescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuickPrescription.ForeColor = System.Drawing.Color.White;
            this.btnQuickPrescription.Location = new System.Drawing.Point(671, 43);
            this.btnQuickPrescription.Name = "btnQuickPrescription";
            this.btnQuickPrescription.Size = new System.Drawing.Size(220, 38);
            this.btnQuickPrescription.TabIndex = 37;
            this.btnQuickPrescription.Text = "UPLOAD PRESCRIPTION";
            this.btnQuickPrescription.UseVisualStyleBackColor = false;
            this.btnQuickPrescription.Click += new System.EventHandler(this.btnQuickPrescription_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label6.Location = new System.Drawing.Point(3, 3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 30);
            this.label6.TabIndex = 1;
            this.label6.Text = "Quick Actions";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlOrderHistory
            // 
            this.pnlOrderHistory.BackColor = System.Drawing.Color.White;
            this.pnlOrderHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderHistory.Controls.Add(this.lblOrderHistory);
            this.pnlOrderHistory.Controls.Add(this.label16);
            this.pnlOrderHistory.Location = new System.Drawing.Point(647, 114);
            this.pnlOrderHistory.Name = "pnlOrderHistory";
            this.pnlOrderHistory.Size = new System.Drawing.Size(285, 105);
            this.pnlOrderHistory.TabIndex = 41;
            // 
            // lblOrderHistory
            // 
            this.lblOrderHistory.AutoSize = true;
            this.lblOrderHistory.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblOrderHistory.Location = new System.Drawing.Point(123, 43);
            this.lblOrderHistory.Name = "lblOrderHistory";
            this.lblOrderHistory.Size = new System.Drawing.Size(43, 50);
            this.lblOrderHistory.TabIndex = 11;
            this.lblOrderHistory.Text = "0";
            this.lblOrderHistory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label16.Location = new System.Drawing.Point(93, 9);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(112, 23);
            this.label16.TabIndex = 10;
            this.label16.Text = "Order History";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlPrescriptions
            // 
            this.pnlPrescriptions.BackColor = System.Drawing.Color.White;
            this.pnlPrescriptions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPrescriptions.Controls.Add(this.lblUploadedPrescriptions);
            this.pnlPrescriptions.Controls.Add(this.label14);
            this.pnlPrescriptions.Location = new System.Drawing.Point(330, 114);
            this.pnlPrescriptions.Name = "pnlPrescriptions";
            this.pnlPrescriptions.Size = new System.Drawing.Size(285, 105);
            this.pnlPrescriptions.TabIndex = 42;
            // 
            // lblUploadedPrescriptions
            // 
            this.lblUploadedPrescriptions.AutoSize = true;
            this.lblUploadedPrescriptions.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUploadedPrescriptions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUploadedPrescriptions.Location = new System.Drawing.Point(120, 40);
            this.lblUploadedPrescriptions.Name = "lblUploadedPrescriptions";
            this.lblUploadedPrescriptions.Size = new System.Drawing.Size(43, 50);
            this.lblUploadedPrescriptions.TabIndex = 9;
            this.lblUploadedPrescriptions.Text = "0";
            this.lblUploadedPrescriptions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label14.Location = new System.Drawing.Point(48, 6);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(186, 23);
            this.label14.TabIndex = 8;
            this.label14.Text = "Uploaded Prescriptions";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCartItems
            // 
            this.pnlCartItems.BackColor = System.Drawing.Color.White;
            this.pnlCartItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCartItems.Controls.Add(this.lblCartItems);
            this.pnlCartItems.Controls.Add(this.label12);
            this.pnlCartItems.Location = new System.Drawing.Point(13, 114);
            this.pnlCartItems.Name = "pnlCartItems";
            this.pnlCartItems.Size = new System.Drawing.Size(285, 105);
            this.pnlCartItems.TabIndex = 43;
            // 
            // lblCartItems
            // 
            this.lblCartItems.AutoSize = true;
            this.lblCartItems.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartItems.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCartItems.Location = new System.Drawing.Point(123, 43);
            this.lblCartItems.Name = "lblCartItems";
            this.lblCartItems.Size = new System.Drawing.Size(43, 50);
            this.lblCartItems.TabIndex = 7;
            this.lblCartItems.Text = "0";
            this.lblCartItems.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label12.Location = new System.Drawing.Point(100, 9);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 23);
            this.label12.TabIndex = 6;
            this.label12.Text = "Cart Items";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDeliveredOrders
            // 
            this.pnlDeliveredOrders.BackColor = System.Drawing.Color.White;
            this.pnlDeliveredOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDeliveredOrders.Controls.Add(this.lblDeliveredOrders);
            this.pnlDeliveredOrders.Controls.Add(this.label10);
            this.pnlDeliveredOrders.Location = new System.Drawing.Point(647, 4);
            this.pnlDeliveredOrders.Name = "pnlDeliveredOrders";
            this.pnlDeliveredOrders.Size = new System.Drawing.Size(285, 105);
            this.pnlDeliveredOrders.TabIndex = 44;
            // 
            // lblDeliveredOrders
            // 
            this.lblDeliveredOrders.AutoSize = true;
            this.lblDeliveredOrders.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveredOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDeliveredOrders.Location = new System.Drawing.Point(119, 45);
            this.lblDeliveredOrders.Name = "lblDeliveredOrders";
            this.lblDeliveredOrders.Size = new System.Drawing.Size(43, 50);
            this.lblDeliveredOrders.TabIndex = 5;
            this.lblDeliveredOrders.Text = "0";
            this.lblDeliveredOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label10.Location = new System.Drawing.Point(84, 11);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(137, 23);
            this.label10.TabIndex = 4;
            this.label10.Text = "Delivered Orders";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlPendingOrders
            // 
            this.pnlPendingOrders.BackColor = System.Drawing.Color.White;
            this.pnlPendingOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPendingOrders.Controls.Add(this.lblPendingOrders);
            this.pnlPendingOrders.Controls.Add(this.label8);
            this.pnlPendingOrders.Location = new System.Drawing.Point(330, 4);
            this.pnlPendingOrders.Name = "pnlPendingOrders";
            this.pnlPendingOrders.Size = new System.Drawing.Size(285, 105);
            this.pnlPendingOrders.TabIndex = 45;
            // 
            // lblPendingOrders
            // 
            this.lblPendingOrders.AutoSize = true;
            this.lblPendingOrders.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendingOrders.Location = new System.Drawing.Point(121, 45);
            this.lblPendingOrders.Name = "lblPendingOrders";
            this.lblPendingOrders.Size = new System.Drawing.Size(43, 50);
            this.lblPendingOrders.TabIndex = 3;
            this.lblPendingOrders.Text = "0";
            this.lblPendingOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label8.Location = new System.Drawing.Point(76, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(128, 23);
            this.label8.TabIndex = 2;
            this.label8.Text = "Pending Orders";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTotalOrders
            // 
            this.pnlTotalOrders.BackColor = System.Drawing.Color.White;
            this.pnlTotalOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalOrders.Controls.Add(this.lblTotalOrders);
            this.pnlTotalOrders.Controls.Add(this.label5);
            this.pnlTotalOrders.Location = new System.Drawing.Point(13, 4);
            this.pnlTotalOrders.Name = "pnlTotalOrders";
            this.pnlTotalOrders.Size = new System.Drawing.Size(285, 105);
            this.pnlTotalOrders.TabIndex = 40;
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalOrders.Location = new System.Drawing.Point(118, 45);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(43, 50);
            this.lblTotalOrders.TabIndex = 1;
            this.lblTotalOrders.Text = "0";
            this.lblTotalOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(88, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 23);
            this.label5.TabIndex = 0;
            this.label5.Text = "Total Orders";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmDashboardCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlRecentOrders);
            this.Controls.Add(this.pnlQuickActions);
            this.Controls.Add(this.pnlOrderHistory);
            this.Controls.Add(this.pnlPrescriptions);
            this.Controls.Add(this.pnlCartItems);
            this.Controls.Add(this.pnlDeliveredOrders);
            this.Controls.Add(this.pnlPendingOrders);
            this.Controls.Add(this.pnlTotalOrders);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmDashboardCustomer";
            this.Text = "frmDashboardCustomer";
            this.Load += new System.EventHandler(this.frmDashboardCustomer_Load);
            this.pnlRecentOrders.ResumeLayout(false);
            this.pnlRecentOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).EndInit();
            this.pnlQuickActions.ResumeLayout(false);
            this.pnlQuickActions.PerformLayout();
            this.pnlOrderHistory.ResumeLayout(false);
            this.pnlOrderHistory.PerformLayout();
            this.pnlPrescriptions.ResumeLayout(false);
            this.pnlPrescriptions.PerformLayout();
            this.pnlCartItems.ResumeLayout(false);
            this.pnlCartItems.PerformLayout();
            this.pnlDeliveredOrders.ResumeLayout(false);
            this.pnlDeliveredOrders.PerformLayout();
            this.pnlPendingOrders.ResumeLayout(false);
            this.pnlPendingOrders.PerformLayout();
            this.pnlTotalOrders.ResumeLayout(false);
            this.pnlTotalOrders.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlRecentOrders;
        private System.Windows.Forms.DataGridView dgvRecentOrders;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel pnlQuickActions;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnQuickSearch;
        private System.Windows.Forms.Button btnQuickTrack;
        private System.Windows.Forms.Button btnQuickCart;
        private System.Windows.Forms.Button btnQuickPrescription;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlOrderHistory;
        private System.Windows.Forms.Label lblOrderHistory;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel pnlPrescriptions;
        private System.Windows.Forms.Label lblUploadedPrescriptions;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel pnlCartItems;
        private System.Windows.Forms.Label lblCartItems;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel pnlDeliveredOrders;
        private System.Windows.Forms.Label lblDeliveredOrders;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel pnlPendingOrders;
        private System.Windows.Forms.Label lblPendingOrders;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnlTotalOrders;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Label label5;
    }
}