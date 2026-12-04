using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class frmRegister : Form
    {
        private string connStr = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        public frmRegister()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "" || txtConPassword.Text == "")
            {
                MessageBox.Show("All fields are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Text = "";
                txtConPassword.Text = "";
                txtPassword.Focus();
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                string chkQuery = "SELECT COUNT(*) FROM tbl_users WHERE Username=@u";
                using (SqlCommand chk = new SqlCommand(chkQuery, con))
                {
                    chk.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    int count = (int)chk.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Username already exists. Choose another.", "Registration Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                string insQuery = "INSERT INTO tbl_users (Username, Password) VALUES (@u, @p)";
                using (SqlCommand cmd = new SqlCommand(insQuery, con))
                {
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Account created successfully! Please log in.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtConPassword.Text = "";
            new frmLogin().Show();
            this.Hide();
        }

        private void checkbxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            char pwdChar = checkbxShowPas.Checked ? '\0' : '•';
            txtPassword.PasswordChar = pwdChar;
            txtConPassword.PasswordChar = pwdChar;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtConPassword.Text = "";
            txtUsername.Focus();
        }

        private void clickLogin_Click(object sender, EventArgs e)
        {
            new frmLogin().Show();
            this.Hide();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Goodbye");
            Application.Exit();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmRegister_Load(object sender, EventArgs e)
        {

        }
    }
}
