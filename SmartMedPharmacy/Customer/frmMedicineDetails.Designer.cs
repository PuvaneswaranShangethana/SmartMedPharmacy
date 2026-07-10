namespace SmartMedPharmacy.Customer
{
    partial class frmMedicineDetails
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
            this.pnlActionPanel = new System.Windows.Forms.Panel();
            this.btnBackSearch = new System.Windows.Forms.Button();
            this.btnUploadPrescription = new System.Windows.Forms.Button();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.label17 = new System.Windows.Forms.Label();
            this.pnlMedicineDescription = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.pnlMedicineForm = new System.Windows.Forms.Panel();
            this.lblPrescriptionRequired = new System.Windows.Forms.Label();
            this.lblExpiryDate = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblAvailableStock = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblDosage = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblMedicineName = new System.Windows.Forms.Label();
            this.picMedicine = new System.Windows.Forms.PictureBox();
            this.label11 = new System.Windows.Forms.Label();
            this.pnlMainContent.SuspendLayout();
            this.pnlActionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.pnlMedicineDescription.SuspendLayout();
            this.pnlMedicineForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMedicine)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Controls.Add(this.pnlActionPanel);
            this.pnlMainContent.Controls.Add(this.pnlMedicineDescription);
            this.pnlMainContent.Controls.Add(this.pnlMedicineForm);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(944, 556);
            this.pnlMainContent.TabIndex = 11;
            // 
            // pnlActionPanel
            // 
            this.pnlActionPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActionPanel.Controls.Add(this.btnBackSearch);
            this.pnlActionPanel.Controls.Add(this.btnUploadPrescription);
            this.pnlActionPanel.Controls.Add(this.btnAddToCart);
            this.pnlActionPanel.Controls.Add(this.numQuantity);
            this.pnlActionPanel.Controls.Add(this.label17);
            this.pnlActionPanel.Location = new System.Drawing.Point(12, 476);
            this.pnlActionPanel.Name = "pnlActionPanel";
            this.pnlActionPanel.Size = new System.Drawing.Size(920, 70);
            this.pnlActionPanel.TabIndex = 45;
            // 
            // btnBackSearch
            // 
            this.btnBackSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnBackSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackSearch.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackSearch.ForeColor = System.Drawing.Color.White;
            this.btnBackSearch.Location = new System.Drawing.Point(738, 14);
            this.btnBackSearch.Name = "btnBackSearch";
            this.btnBackSearch.Size = new System.Drawing.Size(170, 38);
            this.btnBackSearch.TabIndex = 45;
            this.btnBackSearch.Text = "BACK TO SEARCH";
            this.btnBackSearch.UseVisualStyleBackColor = false;
            this.btnBackSearch.Click += new System.EventHandler(this.btnBackSearch_Click);
            // 
            // btnUploadPrescription
            // 
            this.btnUploadPrescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnUploadPrescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUploadPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadPrescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUploadPrescription.ForeColor = System.Drawing.Color.White;
            this.btnUploadPrescription.Location = new System.Drawing.Point(500, 14);
            this.btnUploadPrescription.Name = "btnUploadPrescription";
            this.btnUploadPrescription.Size = new System.Drawing.Size(215, 38);
            this.btnUploadPrescription.TabIndex = 44;
            this.btnUploadPrescription.Text = "UPLOAD PRESCRIPTION";
            this.btnUploadPrescription.UseVisualStyleBackColor = false;
            this.btnUploadPrescription.Click += new System.EventHandler(this.btnUploadPrescription_Click);
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(294, 14);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(183, 38);
            this.btnAddToCart.TabIndex = 43;
            this.btnAddToCart.Text = "ADD TO CART";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(125, 18);
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(120, 30);
            this.numQuantity.TabIndex = 42;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.label17.Location = new System.Drawing.Point(14, 22);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(76, 23);
            this.label17.TabIndex = 41;
            this.label17.Text = "Quantity";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMedicineDescription
            // 
            this.pnlMedicineDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMedicineDescription.Controls.Add(this.lblDescription);
            this.pnlMedicineDescription.Controls.Add(this.label14);
            this.pnlMedicineDescription.Location = new System.Drawing.Point(12, 354);
            this.pnlMedicineDescription.Name = "pnlMedicineDescription";
            this.pnlMedicineDescription.Size = new System.Drawing.Size(920, 120);
            this.pnlMedicineDescription.TabIndex = 44;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDescription.Location = new System.Drawing.Point(37, 41);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(168, 23);
            this.lblDescription.TabIndex = 37;
            this.lblDescription.Text = "Medicine description";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label14.Location = new System.Drawing.Point(3, 1);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(328, 30);
            this.label14.TabIndex = 0;
            this.label14.Text = "Description / Important Notes";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMedicineForm
            // 
            this.pnlMedicineForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMedicineForm.Controls.Add(this.lblPrescriptionRequired);
            this.pnlMedicineForm.Controls.Add(this.lblExpiryDate);
            this.pnlMedicineForm.Controls.Add(this.lblSupplier);
            this.pnlMedicineForm.Controls.Add(this.lblAvailableStock);
            this.pnlMedicineForm.Controls.Add(this.lblPrice);
            this.pnlMedicineForm.Controls.Add(this.lblDosage);
            this.pnlMedicineForm.Controls.Add(this.lblCategory);
            this.pnlMedicineForm.Controls.Add(this.lblMedicineName);
            this.pnlMedicineForm.Controls.Add(this.picMedicine);
            this.pnlMedicineForm.Controls.Add(this.label11);
            this.pnlMedicineForm.Location = new System.Drawing.Point(12, 2);
            this.pnlMedicineForm.Name = "pnlMedicineForm";
            this.pnlMedicineForm.Size = new System.Drawing.Size(920, 349);
            this.pnlMedicineForm.TabIndex = 2;
            // 
            // lblPrescriptionRequired
            // 
            this.lblPrescriptionRequired.AutoSize = true;
            this.lblPrescriptionRequired.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrescriptionRequired.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPrescriptionRequired.Location = new System.Drawing.Point(291, 308);
            this.lblPrescriptionRequired.Name = "lblPrescriptionRequired";
            this.lblPrescriptionRequired.Size = new System.Drawing.Size(189, 23);
            this.lblPrescriptionRequired.TabIndex = 43;
            this.lblPrescriptionRequired.Text = "Prescription Required: -";
            this.lblPrescriptionRequired.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExpiryDate
            // 
            this.lblExpiryDate.AutoSize = true;
            this.lblExpiryDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpiryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblExpiryDate.Location = new System.Drawing.Point(291, 272);
            this.lblExpiryDate.Name = "lblExpiryDate";
            this.lblExpiryDate.Size = new System.Drawing.Size(112, 23);
            this.lblExpiryDate.TabIndex = 42;
            this.lblExpiryDate.Text = "Expiry Date: -";
            this.lblExpiryDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSupplier.Location = new System.Drawing.Point(291, 236);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(88, 23);
            this.lblSupplier.TabIndex = 41;
            this.lblSupplier.Text = "Supplier: -";
            this.lblSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAvailableStock
            // 
            this.lblAvailableStock.AutoSize = true;
            this.lblAvailableStock.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAvailableStock.Location = new System.Drawing.Point(291, 200);
            this.lblAvailableStock.Name = "lblAvailableStock";
            this.lblAvailableStock.Size = new System.Drawing.Size(139, 23);
            this.lblAvailableStock.TabIndex = 40;
            this.lblAvailableStock.Text = "Available Stock: -";
            this.lblAvailableStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPrice.Location = new System.Drawing.Point(291, 164);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(113, 23);
            this.lblPrice.TabIndex = 39;
            this.lblPrice.Text = "Price: Rs. 0.00";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDosage
            // 
            this.lblDosage.AutoSize = true;
            this.lblDosage.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDosage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDosage.Location = new System.Drawing.Point(291, 128);
            this.lblDosage.Name = "lblDosage";
            this.lblDosage.Size = new System.Drawing.Size(83, 23);
            this.lblDosage.TabIndex = 38;
            this.lblDosage.Text = "Dosage: -";
            this.lblDosage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCategory.Location = new System.Drawing.Point(291, 92);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(95, 23);
            this.lblCategory.TabIndex = 37;
            this.lblCategory.Text = "Category: -";
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMedicineName
            // 
            this.lblMedicineName.AutoSize = true;
            this.lblMedicineName.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblMedicineName.Location = new System.Drawing.Point(290, 50);
            this.lblMedicineName.Name = "lblMedicineName";
            this.lblMedicineName.Size = new System.Drawing.Size(250, 38);
            this.lblMedicineName.TabIndex = 36;
            this.lblMedicineName.Text = "Medicine Name: -";
            this.lblMedicineName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picMedicine
            // 
            this.picMedicine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.picMedicine.Location = new System.Drawing.Point(41, 50);
            this.picMedicine.Name = "picMedicine";
            this.picMedicine.Size = new System.Drawing.Size(180, 180);
            this.picMedicine.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMedicine.TabIndex = 1;
            this.picMedicine.TabStop = false;
            this.picMedicine.Click += new System.EventHandler(this.picMedicine_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.label11.Location = new System.Drawing.Point(3, 1);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(185, 30);
            this.label11.TabIndex = 0;
            this.label11.Text = "Medicine Details";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmMedicineDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 556);
            this.Controls.Add(this.pnlMainContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmMedicineDetails";
            this.Text = "SmartMed Pharmacy - Medicine Details";
            this.Load += new System.EventHandler(this.frmMedicineDetails_Load);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlActionPanel.ResumeLayout(false);
            this.pnlActionPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.pnlMedicineDescription.ResumeLayout(false);
            this.pnlMedicineDescription.PerformLayout();
            this.pnlMedicineForm.ResumeLayout(false);
            this.pnlMedicineForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMedicine)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlMedicineForm;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.PictureBox picMedicine;
        private System.Windows.Forms.Label lblExpiryDate;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblAvailableStock;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblDosage;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblMedicineName;
        private System.Windows.Forms.Label lblPrescriptionRequired;
        private System.Windows.Forms.Panel pnlActionPanel;
        private System.Windows.Forms.Panel pnlMedicineDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Button btnUploadPrescription;
        private System.Windows.Forms.Button btnBackSearch;
    }
}