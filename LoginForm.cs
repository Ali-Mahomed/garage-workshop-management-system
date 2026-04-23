using System;
using System.Windows.Forms;

namespace GarageWorkshopManagementSystem
{
    public partial class LoginForm : Form
    {
        private const string DefaultUsername = "admin";
        private const string DefaultPassword = "1234";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username == DefaultUsername && password == DefaultPassword)
            {
                DashboardForm dashboardForm = new DashboardForm(this);
                dashboardForm.Show();
                Hide();
                txtPassword.Clear();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
