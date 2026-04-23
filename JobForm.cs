using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GarageWorkshopManagementSystem
{
    public partial class JobForm : Form
    {
        public JobForm()
        {
            InitializeComponent();
        }

        private void JobForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new[] { "Pending", "In Progress", "Completed" });
            cmbStatus.SelectedIndex = 0;

            RefreshCustomerDropdown();
            RefreshPartDropdown();
            RefreshJobGrid();
            SetNextJobId();
        }

        private void txtCosts_TextChanged(object sender, EventArgs e)
        {
            decimal labourCost;
            decimal partsCost;
            decimal.TryParse(txtLabourCost.Text.Trim(), out labourCost);
            decimal.TryParse(txtPartsCost.Text.Trim(), out partsCost);
            txtTotalCost.Text = CalculateJobTotal(labourCost, partsCost).ToString("0.00");
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCustomerId = cmbCustomer.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(selectedCustomerId))
            {
                return;
            }

            Customer selectedCustomer = AppData.FindCustomerById(selectedCustomerId);
            if (selectedCustomer != null)
            {
                txtVehicleRegistration.Text = selectedCustomer.VehicleRegistration;
            }
        }

        private void btnAddJob_Click(object sender, EventArgs e)
        {
            if (!ValidateJobInput())
            {
                return;
            }

            try
            {
                if (AppData.Jobs.Any(j => j.JobId.Equals(txtJobId.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Job ID already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                RepairJob newJob = BuildJobFromFields();
                AppData.Jobs.Add(newJob);

                if (newJob.Status == "Completed" && !string.IsNullOrWhiteSpace(newJob.PartIdUsed) && newJob.QuantityUsed > 0)
                {
                    UpdatePartStock(newJob.PartIdUsed, newJob.QuantityUsed);
                }

                AppData.SaveJobs();
                RefreshJobGrid();
                ClearJobFields();
                SetNextJobId();
                MessageBox.Show("Job added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding job: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateJob_Click(object sender, EventArgs e)
        {
            if (!ValidateJobInput())
            {
                return;
            }

            try
            {
                RepairJob existingJob = AppData.Jobs.FirstOrDefault(j => j.JobId.Equals(txtJobId.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                if (existingJob == null)
                {
                    MessageBox.Show("Job not found for update.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string previousStatus = existingJob.Status;
                RepairJob updatedJob = BuildJobFromFields();

                existingJob.CustomerId = updatedJob.CustomerId;
                existingJob.VehicleRegistration = updatedJob.VehicleRegistration;
                existingJob.JobDescription = updatedJob.JobDescription;
                existingJob.LabourCost = updatedJob.LabourCost;
                existingJob.PartsCost = updatedJob.PartsCost;
                existingJob.Status = updatedJob.Status;
                existingJob.TotalCost = updatedJob.TotalCost;
                existingJob.PartIdUsed = updatedJob.PartIdUsed;
                existingJob.QuantityUsed = updatedJob.QuantityUsed;

                HandleStatusTransition(previousStatus, existingJob.Status, existingJob.PartIdUsed, existingJob.QuantityUsed);

                AppData.SaveJobs();
                RefreshJobGrid();
                MessageBox.Show("Job updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating job: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarkCompleted_Click(object sender, EventArgs e)
        {
            try
            {
                RepairJob existingJob = AppData.Jobs.FirstOrDefault(j => j.JobId.Equals(txtJobId.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                if (existingJob == null)
                {
                    MessageBox.Show("Select a valid job first.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string previousStatus = existingJob.Status;
                existingJob.Status = "Completed";
                cmbStatus.SelectedItem = "Completed";

                string selectedPartId = cmbPartUsed.SelectedItem as string;
                int quantityUsed;
                int.TryParse(txtQuantityUsed.Text.Trim(), out quantityUsed);

                existingJob.PartIdUsed = selectedPartId;
                existingJob.QuantityUsed = quantityUsed;

                HandleStatusTransition(previousStatus, existingJob.Status, existingJob.PartIdUsed, existingJob.QuantityUsed);

                AppData.SaveJobs();
                RefreshJobGrid();
                MessageBox.Show("Job marked as completed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error marking job completed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearJobFields();
            SetNextJobId();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvJobs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvJobs.Rows[e.RowIndex];
            txtJobId.Text = row.Cells["JobId"].Value?.ToString();

            string customerId = row.Cells["CustomerId"].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(customerId))
            {
                cmbCustomer.SelectedItem = customerId;
            }

            txtVehicleRegistration.Text = row.Cells["VehicleRegistration"].Value?.ToString();
            txtJobDescription.Text = row.Cells["JobDescription"].Value?.ToString();
            txtLabourCost.Text = row.Cells["LabourCost"].Value?.ToString();
            txtPartsCost.Text = row.Cells["PartsCost"].Value?.ToString();

            string status = row.Cells["Status"].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(status))
            {
                cmbStatus.SelectedItem = status;
            }

            txtTotalCost.Text = row.Cells["TotalCost"].Value?.ToString();
            string partIdUsed = row.Cells["PartIdUsed"].Value?.ToString();
            txtQuantityUsed.Text = row.Cells["QuantityUsed"].Value?.ToString();

            if (!string.IsNullOrWhiteSpace(partIdUsed))
            {
                cmbPartUsed.SelectedItem = partIdUsed;
            }
        }

        private bool ValidateJobInput()
        {
            if (cmbCustomer.SelectedItem == null)
            {
                MessageBox.Show("Select a customer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCustomer.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtVehicleRegistration.Text))
            {
                MessageBox.Show("Vehicle registration is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleRegistration.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtJobDescription.Text))
            {
                MessageBox.Show("Job description is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJobDescription.Focus();
                return false;
            }

            decimal labourCost;
            if (!decimal.TryParse(txtLabourCost.Text.Trim(), out labourCost) || labourCost < 0)
            {
                MessageBox.Show("Labour cost must be numeric and non-negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLabourCost.Focus();
                return false;
            }

            decimal partsCost;
            if (!decimal.TryParse(txtPartsCost.Text.Trim(), out partsCost) || partsCost < 0)
            {
                MessageBox.Show("Parts cost must be numeric and non-negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPartsCost.Focus();
                return false;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Select a job status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtQuantityUsed.Text))
            {
                int quantityUsed;
                if (!int.TryParse(txtQuantityUsed.Text.Trim(), out quantityUsed) || quantityUsed < 0)
                {
                    MessageBox.Show("Quantity used must be numeric and non-negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantityUsed.Focus();
                    return false;
                }
            }

            return true;
        }

        public decimal CalculateJobTotal(decimal labourCost, decimal partsCost)
        {
            return labourCost + partsCost;
        }

        public void UpdatePartStock(string partId, int quantityUsed)
        {
            if (string.IsNullOrWhiteSpace(partId) || quantityUsed <= 0)
            {
                return;
            }

            try
            {
                Part part = AppData.Parts.FirstOrDefault(p => p.PartId.Equals(partId, StringComparison.OrdinalIgnoreCase));
                if (part == null)
                {
                    MessageBox.Show("Selected part could not be found for stock update.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (part.QuantityInStock < quantityUsed)
                {
                    MessageBox.Show("Not enough stock available for the selected part.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                part.QuantityInStock -= quantityUsed;
                AppData.SaveParts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating part stock: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleStatusTransition(string oldStatus, string newStatus, string partId, int quantityUsed)
        {
            // switch is used to demonstrate course decision structures with status-based behavior.
            switch (newStatus)
            {
                case "Completed":
                    if (!string.Equals(oldStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        UpdatePartStock(partId, quantityUsed);
                    }
                    break;
                case "Pending":
                case "In Progress":
                    break;
                default:
                    MessageBox.Show("Unknown job status selected.", "Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        private RepairJob BuildJobFromFields()
        {
            decimal labourCost;
            decimal.TryParse(txtLabourCost.Text.Trim(), out labourCost);
            decimal partsCost;
            decimal.TryParse(txtPartsCost.Text.Trim(), out partsCost);
            int quantityUsed;
            int.TryParse(txtQuantityUsed.Text.Trim(), out quantityUsed);

            string customerId = cmbCustomer.SelectedItem?.ToString() ?? string.Empty;
            string selectedPartId = cmbPartUsed.SelectedItem as string;

            return new RepairJob
            {
                JobId = txtJobId.Text.Trim(),
                CustomerId = customerId,
                VehicleRegistration = txtVehicleRegistration.Text.Trim().ToUpperInvariant(),
                JobDescription = txtJobDescription.Text.Trim(),
                LabourCost = labourCost,
                PartsCost = partsCost,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Pending",
                TotalCost = CalculateJobTotal(labourCost, partsCost),
                PartIdUsed = selectedPartId,
                QuantityUsed = quantityUsed
            };
        }

        private void RefreshCustomerDropdown()
        {
            List<string> customerIds = new List<string>();
            foreach (Customer customer in AppData.Customers)
            {
                customerIds.Add(customer.CustomerId);
            }

            cmbCustomer.DataSource = null;
            cmbCustomer.DataSource = customerIds;
        }

        private void RefreshPartDropdown()
        {
            List<string> partIds = new List<string>();
            foreach (Part part in AppData.Parts)
            {
                partIds.Add(part.PartId);
            }

            cmbPartUsed.DataSource = null;
            cmbPartUsed.DataSource = partIds;
            cmbPartUsed.SelectedIndex = -1;
        }

        private void RefreshJobGrid()
        {
            dgvJobs.DataSource = null;
            dgvJobs.DataSource = AppData.Jobs
                .Select(j => new
                {
                    j.JobId,
                    j.CustomerId,
                    j.VehicleRegistration,
                    j.JobDescription,
                    j.LabourCost,
                    j.PartsCost,
                    j.Status,
                    j.TotalCost,
                    j.PartIdUsed,
                    j.QuantityUsed
                })
                .ToList();

            dgvJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ClearJobFields()
        {
            txtVehicleRegistration.Clear();
            txtJobDescription.Clear();
            txtLabourCost.Clear();
            txtPartsCost.Clear();
            txtTotalCost.Clear();
            txtQuantityUsed.Clear();

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            if (cmbCustomer.Items.Count > 0)
            {
                cmbCustomer.SelectedIndex = 0;
            }

            cmbPartUsed.SelectedIndex = -1;
        }

        private void SetNextJobId()
        {
            txtJobId.Text = AppData.GenerateNextId("J", AppData.Jobs.Select(j => j.JobId));
        }
    }
}
