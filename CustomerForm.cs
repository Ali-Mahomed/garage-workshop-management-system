using System;
using System.Linq;
using System.Windows.Forms;

namespace GarageWorkshopManagementSystem
{
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            RefreshCustomerGrid();
            SetNextCustomerId();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateCustomerInput())
            {
                return;
            }

            try
            {
                if (AppData.Customers.Any(c => c.CustomerId.Equals(txtCustomerId.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Customer ID already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Customer customer = BuildCustomerFromFields();
                AppData.Customers.Add(customer);
                AppData.SaveCustomers();

                RefreshCustomerGrid();
                ClearCustomerFields();
                SetNextCustomerId();
                MessageBox.Show("Customer added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateCustomerInput())
            {
                return;
            }

            try
            {
                Customer existingCustomer = AppData.FindCustomerById(txtCustomerId.Text.Trim());
                if (existingCustomer == null)
                {
                    MessageBox.Show("Customer not found for update.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Customer updatedCustomer = BuildCustomerFromFields();
                existingCustomer.FullName = updatedCustomer.FullName;
                existingCustomer.PhoneNumber = updatedCustomer.PhoneNumber;
                existingCustomer.Email = updatedCustomer.Email;
                existingCustomer.Address = updatedCustomer.Address;
                existingCustomer.VehicleRegistration = updatedCustomer.VehicleRegistration;
                existingCustomer.VehicleMake = updatedCustomer.VehicleMake;
                existingCustomer.VehicleModel = updatedCustomer.VehicleModel;
                existingCustomer.VehicleYear = updatedCustomer.VehicleYear;

                AppData.SaveCustomers();
                RefreshCustomerGrid();
                MessageBox.Show("Customer updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string customerId = txtCustomerId.Text.Trim();
            if (string.IsNullOrWhiteSpace(customerId))
            {
                MessageBox.Show("Select a customer record to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Customer customerToDelete = AppData.FindCustomerById(customerId);
                if (customerToDelete == null)
                {
                    MessageBox.Show("Customer not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AppData.Customers.Remove(customerToDelete);
                AppData.SaveCustomers();
                RefreshCustomerGrid();
                ClearCustomerFields();
                SetNextCustomerId();
                MessageBox.Show("Customer deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearCustomerFields();
            SetNextCustomerId();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
            txtVehicleRegistration.Text = row.Cells["VehicleRegistration"].Value?.ToString();
            txtVehicleMake.Text = row.Cells["VehicleMake"].Value?.ToString();
            txtVehicleModel.Text = row.Cells["VehicleModel"].Value?.ToString();
            txtVehicleYear.Text = row.Cells["VehicleYear"].Value?.ToString();
        }

        public bool ValidateCustomerInput()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Phone number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneNumber.Focus();
                return false;
            }

            long phoneNumber;
            if (!long.TryParse(txtPhoneNumber.Text.Trim(), out phoneNumber))
            {
                MessageBox.Show("Phone number must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneNumber.Focus();
                return false;
            }

            if (txtPhoneNumber.Text.Trim().Length < 10 || txtPhoneNumber.Text.Trim().Length > 12)
            {
                MessageBox.Show("Phone number length should be between 10 and 12 digits.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtVehicleRegistration.Text))
            {
                MessageBox.Show("Vehicle registration is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleRegistration.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtVehicleMake.Text))
            {
                MessageBox.Show("Vehicle make is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleMake.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtVehicleModel.Text))
            {
                MessageBox.Show("Vehicle model is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleModel.Focus();
                return false;
            }

            int vehicleYear;
            if (!int.TryParse(txtVehicleYear.Text.Trim(), out vehicleYear))
            {
                MessageBox.Show("Vehicle year must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleYear.Focus();
                return false;
            }

            int currentYear = DateTime.Now.Year;
            if (vehicleYear < 1980 || vehicleYear > currentYear + 1)
            {
                MessageBox.Show("Vehicle year must be between 1980 and " + (currentYear + 1) + ".", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleYear.Focus();
                return false;
            }

            return true;
        }

        private Customer BuildCustomerFromFields()
        {
            int vehicleYear;
            int.TryParse(txtVehicleYear.Text.Trim(), out vehicleYear);

            return new Customer
            {
                CustomerId = txtCustomerId.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                VehicleRegistration = txtVehicleRegistration.Text.Trim().ToUpperInvariant(),
                VehicleMake = txtVehicleMake.Text.Trim(),
                VehicleModel = txtVehicleModel.Text.Trim(),
                VehicleYear = vehicleYear
            };
        }

        private void RefreshCustomerGrid()
        {
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = AppData.Customers
                .Select(c => new
                {
                    c.CustomerId,
                    c.FullName,
                    c.PhoneNumber,
                    c.Email,
                    c.Address,
                    c.VehicleRegistration,
                    c.VehicleMake,
                    c.VehicleModel,
                    c.VehicleYear
                })
                .ToList();

            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ClearCustomerFields()
        {
            TextBox[] fields =
            {
                txtFullName,
                txtPhoneNumber,
                txtEmail,
                txtAddress,
                txtVehicleRegistration,
                txtVehicleMake,
                txtVehicleModel,
                txtVehicleYear
            };

            // for loop included explicitly for course repetition-structure requirement.
            for (int i = 0; i < fields.Length; i++)
            {
                fields[i].Clear();
            }
        }

        private void SetNextCustomerId()
        {
            txtCustomerId.Text = AppData.GenerateNextId("C", AppData.Customers.Select(c => c.CustomerId));
        }
    }
}
