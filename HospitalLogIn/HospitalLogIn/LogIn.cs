using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalLogIn
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();

            txtPassword.PasswordChar = '*';
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string role;

            try
            {
                SqlParameter user =
                    new SqlParameter("@u", SqlDbType.VarChar, 50);

                user.Value = username;

                SqlParameter pass =
                    new SqlParameter("@p", SqlDbType.VarChar, 100);

                pass.Value = password;

                object result = Db.GetScalar(
                    "SELECT Role FROM Users " +
                    "WHERE Username = @u " +
                    "AND PasswordHash = HASHBYTES('SHA2_256', @p)",
                    user,
                    pass);

                role = result == null
                    ? null
                    : Convert.ToString(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to connect to the database:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (role == null)
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Clear();
                txtPassword.Focus();

                return;
            }

            bool loggedOut = false;

            this.Hide();

            try
            {
                using (LandingPage landing = new LandingPage(role))
                {
                    landing.ShowDialog();
                    loggedOut = landing.LoggedOut;
                }
            }
            catch (Exception ex)
            {
                this.Show();

                MessageBox.Show(
                    "Unable to open the Landing Page:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (loggedOut)
            {
                txtUsername.Clear();
                txtPassword.Clear();

                this.Show();
                txtUsername.Focus();
            }
            else
            {
                this.Close();
            }
        }

        private void LogIn_Load(object sender, EventArgs e)
        {
        }
    }
}