using System;
using System.Windows.Forms;

namespace GarageWorkshopManagementSystem
{
    public partial class DashboardForm : Form
    {
        private readonly LoginForm _loginForm;

        public DashboardForm(LoginForm loginForm)
        {
            _loginForm = loginForm;
            InitializeComponent();
        }

        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_loginForm != null && !_loginForm.IsDisposed)
            {
                _loginForm.Close();
            }
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            NavigateTo("Customer");
        }

        private void btnJob_Click(object sender, EventArgs e)
        {
            NavigateTo("Job");
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            NavigateTo("Inventory");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Hide();
            if (_loginForm != null && !_loginForm.IsDisposed)
            {
                _loginForm.Show();
            }
            Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void NavigateTo(string destination)
        {
            // Switch statement is used to demonstrate course decision-structure requirements.
            switch (destination)
            {
                case "Customer":
                    using (CustomerForm customerForm = new CustomerForm())
                    {
                        customerForm.ShowDialog();
                    }
                    break;
                case "Job":
                    using (JobForm jobForm = new JobForm())
                    {
                        jobForm.ShowDialog();
                    }
                    break;
                case "Inventory":
                    using (InventoryForm inventoryForm = new InventoryForm())
                    {
                        inventoryForm.ShowDialog();
                    }
                    break;
                default:
                    MessageBox.Show("Unknown module selected.", "Navigation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }
    }
}
