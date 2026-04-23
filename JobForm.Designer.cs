namespace GarageWorkshopManagementSystem
{
    partial class JobForm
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
            this.grpJob = new System.Windows.Forms.GroupBox();
            this.txtQuantityUsed = new System.Windows.Forms.TextBox();
            this.lblQuantityUsed = new System.Windows.Forms.Label();
            this.cmbPartUsed = new System.Windows.Forms.ComboBox();
            this.lblPartUsed = new System.Windows.Forms.Label();
            this.txtTotalCost = new System.Windows.Forms.TextBox();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtPartsCost = new System.Windows.Forms.TextBox();
            this.lblPartsCost = new System.Windows.Forms.Label();
            this.txtLabourCost = new System.Windows.Forms.TextBox();
            this.lblLabourCost = new System.Windows.Forms.Label();
            this.txtJobDescription = new System.Windows.Forms.TextBox();
            this.lblJobDescription = new System.Windows.Forms.Label();
            this.txtVehicleRegistration = new System.Windows.Forms.TextBox();
            this.lblVehicleReg = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtJobId = new System.Windows.Forms.TextBox();
            this.lblJobId = new System.Windows.Forms.Label();
            this.btnAddJob = new System.Windows.Forms.Button();
            this.btnUpdateJob = new System.Windows.Forms.Button();
            this.btnMarkCompleted = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.grpJob.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).BeginInit();
            this.SuspendLayout();
            // 
            // grpJob
            // 
            this.grpJob.Controls.Add(this.txtQuantityUsed);
            this.grpJob.Controls.Add(this.lblQuantityUsed);
            this.grpJob.Controls.Add(this.cmbPartUsed);
            this.grpJob.Controls.Add(this.lblPartUsed);
            this.grpJob.Controls.Add(this.txtTotalCost);
            this.grpJob.Controls.Add(this.lblTotalCost);
            this.grpJob.Controls.Add(this.cmbStatus);
            this.grpJob.Controls.Add(this.lblStatus);
            this.grpJob.Controls.Add(this.txtPartsCost);
            this.grpJob.Controls.Add(this.lblPartsCost);
            this.grpJob.Controls.Add(this.txtLabourCost);
            this.grpJob.Controls.Add(this.lblLabourCost);
            this.grpJob.Controls.Add(this.txtJobDescription);
            this.grpJob.Controls.Add(this.lblJobDescription);
            this.grpJob.Controls.Add(this.txtVehicleRegistration);
            this.grpJob.Controls.Add(this.lblVehicleReg);
            this.grpJob.Controls.Add(this.cmbCustomer);
            this.grpJob.Controls.Add(this.lblCustomer);
            this.grpJob.Controls.Add(this.txtJobId);
            this.grpJob.Controls.Add(this.lblJobId);
            this.grpJob.Location = new System.Drawing.Point(12, 12);
            this.grpJob.Name = "grpJob";
            this.grpJob.Size = new System.Drawing.Size(1068, 173);
            this.grpJob.TabIndex = 0;
            this.grpJob.TabStop = false;
            this.grpJob.Text = "Repair Job Details";
            // 
            // txtQuantityUsed
            // 
            this.txtQuantityUsed.Location = new System.Drawing.Point(892, 138);
            this.txtQuantityUsed.Name = "txtQuantityUsed";
            this.txtQuantityUsed.Size = new System.Drawing.Size(155, 23);
            this.txtQuantityUsed.TabIndex = 19;
            // 
            // lblQuantityUsed
            // 
            this.lblQuantityUsed.AutoSize = true;
            this.lblQuantityUsed.Location = new System.Drawing.Point(794, 141);
            this.lblQuantityUsed.Name = "lblQuantityUsed";
            this.lblQuantityUsed.Size = new System.Drawing.Size(76, 15);
            this.lblQuantityUsed.TabIndex = 18;
            this.lblQuantityUsed.Text = "Quantity Used";
            // 
            // cmbPartUsed
            // 
            this.cmbPartUsed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartUsed.FormattingEnabled = true;
            this.cmbPartUsed.Location = new System.Drawing.Point(892, 104);
            this.cmbPartUsed.Name = "cmbPartUsed";
            this.cmbPartUsed.Size = new System.Drawing.Size(155, 23);
            this.cmbPartUsed.TabIndex = 17;
            // 
            // lblPartUsed
            // 
            this.lblPartUsed.AutoSize = true;
            this.lblPartUsed.Location = new System.Drawing.Point(794, 107);
            this.lblPartUsed.Name = "lblPartUsed";
            this.lblPartUsed.Size = new System.Drawing.Size(55, 15);
            this.lblPartUsed.TabIndex = 16;
            this.lblPartUsed.Text = "Part Used";
            // 
            // txtTotalCost
            // 
            this.txtTotalCost.Location = new System.Drawing.Point(892, 68);
            this.txtTotalCost.Name = "txtTotalCost";
            this.txtTotalCost.ReadOnly = true;
            this.txtTotalCost.Size = new System.Drawing.Size(155, 23);
            this.txtTotalCost.TabIndex = 15;
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Location = new System.Drawing.Point(794, 71);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(56, 15);
            this.lblTotalCost.TabIndex = 14;
            this.lblTotalCost.Text = "Total Cost";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(892, 35);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(155, 23);
            this.cmbStatus.TabIndex = 13;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(794, 38);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(39, 15);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "Status";
            // 
            // txtPartsCost
            // 
            this.txtPartsCost.Location = new System.Drawing.Point(615, 138);
            this.txtPartsCost.Name = "txtPartsCost";
            this.txtPartsCost.Size = new System.Drawing.Size(155, 23);
            this.txtPartsCost.TabIndex = 11;
            this.txtPartsCost.TextChanged += new System.EventHandler(this.txtCosts_TextChanged);
            // 
            // lblPartsCost
            // 
            this.lblPartsCost.AutoSize = true;
            this.lblPartsCost.Location = new System.Drawing.Point(517, 141);
            this.lblPartsCost.Name = "lblPartsCost";
            this.lblPartsCost.Size = new System.Drawing.Size(57, 15);
            this.lblPartsCost.TabIndex = 10;
            this.lblPartsCost.Text = "Parts Cost";
            // 
            // txtLabourCost
            // 
            this.txtLabourCost.Location = new System.Drawing.Point(615, 104);
            this.txtLabourCost.Name = "txtLabourCost";
            this.txtLabourCost.Size = new System.Drawing.Size(155, 23);
            this.txtLabourCost.TabIndex = 9;
            this.txtLabourCost.TextChanged += new System.EventHandler(this.txtCosts_TextChanged);
            // 
            // lblLabourCost
            // 
            this.lblLabourCost.AutoSize = true;
            this.lblLabourCost.Location = new System.Drawing.Point(517, 107);
            this.lblLabourCost.Name = "lblLabourCost";
            this.lblLabourCost.Size = new System.Drawing.Size(67, 15);
            this.lblLabourCost.TabIndex = 8;
            this.lblLabourCost.Text = "Labour Cost";
            // 
            // txtJobDescription
            // 
            this.txtJobDescription.Location = new System.Drawing.Point(113, 101);
            this.txtJobDescription.Multiline = true;
            this.txtJobDescription.Name = "txtJobDescription";
            this.txtJobDescription.Size = new System.Drawing.Size(359, 60);
            this.txtJobDescription.TabIndex = 7;
            // 
            // lblJobDescription
            // 
            this.lblJobDescription.AutoSize = true;
            this.lblJobDescription.Location = new System.Drawing.Point(18, 104);
            this.lblJobDescription.Name = "lblJobDescription";
            this.lblJobDescription.Size = new System.Drawing.Size(84, 15);
            this.lblJobDescription.TabIndex = 6;
            this.lblJobDescription.Text = "Job Description";
            // 
            // txtVehicleRegistration
            // 
            this.txtVehicleRegistration.Location = new System.Drawing.Point(615, 37);
            this.txtVehicleRegistration.Name = "txtVehicleRegistration";
            this.txtVehicleRegistration.Size = new System.Drawing.Size(155, 23);
            this.txtVehicleRegistration.TabIndex = 5;
            // 
            // lblVehicleReg
            // 
            this.lblVehicleReg.AutoSize = true;
            this.lblVehicleReg.Location = new System.Drawing.Point(517, 40);
            this.lblVehicleReg.Name = "lblVehicleReg";
            this.lblVehicleReg.Size = new System.Drawing.Size(70, 15);
            this.lblVehicleReg.TabIndex = 4;
            this.lblVehicleReg.Text = "Vehicle Reg.";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(113, 67);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(359, 23);
            this.cmbCustomer.TabIndex = 3;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(18, 70);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(70, 15);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Customer ID";
            // 
            // txtJobId
            // 
            this.txtJobId.Location = new System.Drawing.Point(113, 34);
            this.txtJobId.Name = "txtJobId";
            this.txtJobId.ReadOnly = true;
            this.txtJobId.Size = new System.Drawing.Size(199, 23);
            this.txtJobId.TabIndex = 1;
            // 
            // lblJobId
            // 
            this.lblJobId.AutoSize = true;
            this.lblJobId.Location = new System.Drawing.Point(18, 37);
            this.lblJobId.Name = "lblJobId";
            this.lblJobId.Size = new System.Drawing.Size(38, 15);
            this.lblJobId.TabIndex = 0;
            this.lblJobId.Text = "Job ID";
            // 
            // btnAddJob
            // 
            this.btnAddJob.Location = new System.Drawing.Point(327, 191);
            this.btnAddJob.Name = "btnAddJob";
            this.btnAddJob.Size = new System.Drawing.Size(95, 32);
            this.btnAddJob.TabIndex = 1;
            this.btnAddJob.Text = "Add Job";
            this.btnAddJob.UseVisualStyleBackColor = true;
            this.btnAddJob.Click += new System.EventHandler(this.btnAddJob_Click);
            // 
            // btnUpdateJob
            // 
            this.btnUpdateJob.Location = new System.Drawing.Point(428, 191);
            this.btnUpdateJob.Name = "btnUpdateJob";
            this.btnUpdateJob.Size = new System.Drawing.Size(95, 32);
            this.btnUpdateJob.TabIndex = 2;
            this.btnUpdateJob.Text = "Update Job";
            this.btnUpdateJob.UseVisualStyleBackColor = true;
            this.btnUpdateJob.Click += new System.EventHandler(this.btnUpdateJob_Click);
            // 
            // btnMarkCompleted
            // 
            this.btnMarkCompleted.Location = new System.Drawing.Point(529, 191);
            this.btnMarkCompleted.Name = "btnMarkCompleted";
            this.btnMarkCompleted.Size = new System.Drawing.Size(116, 32);
            this.btnMarkCompleted.TabIndex = 3;
            this.btnMarkCompleted.Text = "Mark Completed";
            this.btnMarkCompleted.UseVisualStyleBackColor = true;
            this.btnMarkCompleted.Click += new System.EventHandler(this.btnMarkCompleted_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(651, 191);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 32);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(752, 191);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(95, 32);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // dgvJobs
            // 
            this.dgvJobs.AllowUserToAddRows = false;
            this.dgvJobs.AllowUserToDeleteRows = false;
            this.dgvJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobs.Location = new System.Drawing.Point(12, 229);
            this.dgvJobs.MultiSelect = false;
            this.dgvJobs.Name = "dgvJobs";
            this.dgvJobs.ReadOnly = true;
            this.dgvJobs.RowTemplate.Height = 25;
            this.dgvJobs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvJobs.Size = new System.Drawing.Size(1068, 284);
            this.dgvJobs.TabIndex = 6;
            this.dgvJobs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvJobs_CellClick);
            // 
            // JobForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 525);
            this.Controls.Add(this.dgvJobs);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnMarkCompleted);
            this.Controls.Add(this.btnUpdateJob);
            this.Controls.Add(this.btnAddJob);
            this.Controls.Add(this.grpJob);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "JobForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Job Tracking";
            this.Load += new System.EventHandler(this.JobForm_Load);
            this.grpJob.ResumeLayout(false);
            this.grpJob.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox grpJob;
        private System.Windows.Forms.TextBox txtQuantityUsed;
        private System.Windows.Forms.Label lblQuantityUsed;
        private System.Windows.Forms.ComboBox cmbPartUsed;
        private System.Windows.Forms.Label lblPartUsed;
        private System.Windows.Forms.TextBox txtTotalCost;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtPartsCost;
        private System.Windows.Forms.Label lblPartsCost;
        private System.Windows.Forms.TextBox txtLabourCost;
        private System.Windows.Forms.Label lblLabourCost;
        private System.Windows.Forms.TextBox txtJobDescription;
        private System.Windows.Forms.Label lblJobDescription;
        private System.Windows.Forms.TextBox txtVehicleRegistration;
        private System.Windows.Forms.Label lblVehicleReg;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.TextBox txtJobId;
        private System.Windows.Forms.Label lblJobId;
        private System.Windows.Forms.Button btnAddJob;
        private System.Windows.Forms.Button btnUpdateJob;
        private System.Windows.Forms.Button btnMarkCompleted;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridView dgvJobs;
    }
}
