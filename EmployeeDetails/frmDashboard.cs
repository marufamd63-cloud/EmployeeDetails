using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class frmDashboard : Form
    {
        private string connStr = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            LoadEmployees("");
        }

        private void LoadEmployees(string keyword)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string query = "SELECT EmpId, EmpName, EmpAge, EmpContact, EmpGender " +
                               "FROM Emp_details " +
                               "WHERE EmpId LIKE @kw OR EmpName LIKE @kw";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSearchResult.DataSource = dt;
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadEmployees(txtSearch.Text.Trim());
        }

        private void btnManageEmployee_Click(object sender, EventArgs e)
        {
            new Form1().Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                new frmLogin().Show();
                this.Hide();
            }
        }
    }
}
