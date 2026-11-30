using System;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();

            txtPassword.PasswordChar = '*';

            // Prevent duplicate event connections
            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim().ToLower();
            string password = txtPassword.Text;
            string role = "";

            if (username == "admin" && password == "admin123")
            {
                role = "Admin";
            }
            else if (username == "billing" && password == "billing123")
            {
                role = "Billing";
            }
            else if (username == "cashier" && password == "cashier123")
            {
                role = "Cashier";
            }
            else
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                LandingPage landing = new LandingPage(role);

                this.Hide();
                landing.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                this.Show();

                MessageBox.Show(
                    "Unable to open the Landing Page:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LogIn_Load(object sender, EventArgs e)
        {
        }
    }
}