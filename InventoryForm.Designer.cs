namespace GarageWorkshopManagementSystem
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpPart = new System.Windows.Forms.GroupBox();
            this.txtRestockQuantity = new System.Windows.Forms.TextBox();
            this.lblRestockQuantity = new System.Windows.Forms.Label();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.txtQuantityInStock = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtPartName = new System.Windows.Forms.TextBox();
            this.lblPartName = new System.Windows.Forms.Label();
            this.txtPartId = new System.Windows.Forms.TextBox();
            this.lblPartId = new System.Windows.Forms.Label();
            this.btnAddPart = new System.Windows.Forms.Button();
            this.btnUpdatePart = new System.Windows.Forms.Button();
            this.btnDeletePart = new System.Windows.Forms.Button();
            this.btnRestock = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvParts = new System.Windows.Forms.DataGridView();
            this.grpPart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPart
            // 
            this.grpPart.Controls.Add(this.txtRestockQuantity);
            this.grpPart.Controls.Add(this.lblRestockQuantity);
            this.grpPart.Controls.Add(this.txtUnitPrice);
            this.grpPart.Controls.Add(this.lblUnitPrice);
            this.grpPart.Controls.Add(this.txtQuantityInStock);
            this.grpPart.Controls.Add(this.lblQuantity);
            this.grpPart.Controls.Add(this.txtCategory);
            this.grpPart.Controls.Add(this.lblCategory);
            this.grpPart.Controls.Add(this.txtPartName);
            this.grpPart.Controls.Add(this.lblPartName);
            this.grpPart.Controls.Add(this.txtPartId);
            this.grpPart.Controls.Add(this.lblPartId);
            this.grpPart.Location = new System.Drawing.Point(12, 12);
            this.grpPart.Name = "grpPart";
            this.grpPart.Size = new System.Drawing.Size(918, 122);
            this.grpPart.TabIndex = 0;
            this.grpPart.TabStop = false;
            this.grpPart.Text = "Spare Parts Details";
            // 
            // txtRestockQuantity
            // 
            this.txtRestockQuantity.Location = new System.Drawing.Point(744, 82);
            this.txtRestockQuantity.Name = "txtRestockQuantity";
            this.txtRestockQuantity.Size = new System.Drawing.Size(155, 23);
            this.txtRestockQuantity.TabIndex = 11;
            // 
            // lblRestockQuantity
            // 
            this.lblRestockQuantity.AutoSize = true;
            this.lblRestockQuantity.Location = new System.Drawing.Point(651, 85);
            this.lblRestockQuantity.Name = "lblRestockQuantity";
            this.lblRestockQuantity.Size = new System.Drawing.Size(92, 15);
            this.lblRestockQuantity.TabIndex = 10;
            this.lblRestockQuantity.Text = "Restock Quantity";
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.Location = new System.Drawing.Point(744, 46);
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.Size = new System.Drawing.Size(155, 23);
            this.txtUnitPrice.TabIndex = 9;
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Location = new System.Drawing.Point(651, 49);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(55, 15);
            this.lblUnitPrice.TabIndex = 8;
            this.lblUnitPrice.Text = "Unit Price";
            // 
            // txtQuantityInStock
            // 
            this.txtQuantityInStock.Location = new System.Drawing.Point(744, 15);
            this.txtQuantityInStock.Name = "txtQuantityInStock";
            this.txtQuantityInStock.Size = new System.Drawing.Size(155, 23);
            this.txtQuantityInStock.TabIndex = 7;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(651, 18);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(74, 15);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "Qty In Stock";
            // 
            // txtCategory
            // 
            this.txtCategory.Location = new System.Drawing.Point(113, 82);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new System.Drawing.Size(517, 23);
            this.txtCategory.TabIndex = 5;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(18, 85);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(55, 15);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "Category";
            // 
            // txtPartName
            // 
            this.txtPartName.Location = new System.Drawing.Point(113, 48);
            this.txtPartName.Name = "txtPartName";
            this.txtPartName.Size = new System.Drawing.Size(517, 23);
            this.txtPartName.TabIndex = 3;
            // 
            // lblPartName
            // 
            this.lblPartName.AutoSize = true;
            this.lblPartName.Location = new System.Drawing.Point(18, 51);
            this.lblPartName.Name = "lblPartName";
            this.lblPartName.Size = new System.Drawing.Size(62, 15);
            this.lblPartName.TabIndex = 2;
            this.lblPartName.Text = "Part Name";
            // 
            // txtPartId
            // 
            this.txtPartId.Location = new System.Drawing.Point(113, 15);
            this.txtPartId.Name = "txtPartId";
            this.txtPartId.ReadOnly = true;
            this.txtPartId.Size = new System.Drawing.Size(199, 23);
            this.txtPartId.TabIndex = 1;
            // 
            // lblPartId
            // 
            this.lblPartId.AutoSize = true;
            this.lblPartId.Location = new System.Drawing.Point(18, 18);
            this.lblPartId.Name = "lblPartId";
            this.lblPartId.Size = new System.Drawing.Size(44, 15);
            this.lblPartId.TabIndex = 0;
            this.lblPartId.Text = "Part ID";
            // 
            // btnAddPart
            // 
            this.btnAddPart.Location = new System.Drawing.Point(203, 149);
            this.btnAddPart.Name = "btnAddPart";
            this.btnAddPart.Size = new System.Drawing.Size(90, 32);
            this.btnAddPart.TabIndex = 1;
            this.btnAddPart.Text = "Add Part";
            this.btnAddPart.UseVisualStyleBackColor = true;
            this.btnAddPart.Click += new System.EventHandler(this.btnAddPart_Click);
            // 
            // btnUpdatePart
            // 
            this.btnUpdatePart.Location = new System.Drawing.Point(299, 149);
            this.btnUpdatePart.Name = "btnUpdatePart";
            this.btnUpdatePart.Size = new System.Drawing.Size(90, 32);
            this.btnUpdatePart.TabIndex = 2;
            this.btnUpdatePart.Text = "Update Part";
            this.btnUpdatePart.UseVisualStyleBackColor = true;
            this.btnUpdatePart.Click += new System.EventHandler(this.btnUpdatePart_Click);
            // 
            // btnDeletePart
            // 
            this.btnDeletePart.Location = new System.Drawing.Point(395, 149);
            this.btnDeletePart.Name = "btnDeletePart";
            this.btnDeletePart.Size = new System.Drawing.Size(90, 32);
            this.btnDeletePart.TabIndex = 3;
            this.btnDeletePart.Text = "Delete Part";
            this.btnDeletePart.UseVisualStyleBackColor = true;
            this.btnDeletePart.Click += new System.EventHandler(this.btnDeletePart_Click);
            // 
            // btnRestock
            // 
            this.btnRestock.Location = new System.Drawing.Point(491, 149);
            this.btnRestock.Name = "btnRestock";
            this.btnRestock.Size = new System.Drawing.Size(90, 32);
            this.btnRestock.TabIndex = 4;
            this.btnRestock.Text = "Restock";
            this.btnRestock.UseVisualStyleBackColor = true;
            this.btnRestock.Click += new System.EventHandler(this.btnRestock_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(587, 149);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 32);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(683, 149);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 32);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // dgvParts
            // 
            this.dgvParts.AllowUserToAddRows = false;
            this.dgvParts.AllowUserToDeleteRows = false;
            this.dgvParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParts.Location = new System.Drawing.Point(12, 190);
            this.dgvParts.MultiSelect = false;
            this.dgvParts.Name = "dgvParts";
            this.dgvParts.ReadOnly = true;
            this.dgvParts.RowTemplate.Height = 25;
            this.dgvParts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvParts.Size = new System.Drawing.Size(918, 311);
            this.dgvParts.TabIndex = 7;
            this.dgvParts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvParts_CellClick);
            // 
            // InventoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(942, 513);
            this.Controls.Add(this.dgvParts);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnRestock);
            this.Controls.Add(this.btnDeletePart);
            this.Controls.Add(this.btnUpdatePart);
            this.Controls.Add(this.btnAddPart);
            this.Controls.Add(this.grpPart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "InventoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory Management";
            this.Load += new System.EventHandler(this.InventoryForm_Load);
            this.grpPart.ResumeLayout(false);
            this.grpPart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox grpPart;
        private System.Windows.Forms.TextBox txtRestockQuantity;
        private System.Windows.Forms.Label lblRestockQuantity;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.TextBox txtQuantityInStock;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtPartName;
        private System.Windows.Forms.Label lblPartName;
        private System.Windows.Forms.TextBox txtPartId;
        private System.Windows.Forms.Label lblPartId;
        private System.Windows.Forms.Button btnAddPart;
        private System.Windows.Forms.Button btnUpdatePart;
        private System.Windows.Forms.Button btnDeletePart;
        private System.Windows.Forms.Button btnRestock;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridView dgvParts;
    }
}
