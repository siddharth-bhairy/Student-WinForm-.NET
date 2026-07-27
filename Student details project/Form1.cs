using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dgvStudents.Visible = false;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter both Name and Email.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "INSERT INTO Students (Name, Email) VALUES (@Name, @Email)";
                DatabaseHelper.ExecuteNonQuery(query,
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Email", email));
                MessageBox.Show("Insert successful!");
                lblResult.Text = $"Stored Details:\nName: {name}\nEmail: {email}";

                txtName.Clear();
                txtEmail.Clear();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT Name, Email FROM Students ORDER BY Id";
                DataTable dt = DatabaseHelper.GetDataTable(query);

                dt.Columns.Add("SrNo", typeof(int));
                dt.Columns["SrNo"].SetOrdinal(0);

                int srNo = 1;
                foreach (DataRow row in dt.Rows)
                    row["SrNo"] = srNo++;

                dgvStudents.DataSource = dt;
                dgvStudents.Visible = true;
                dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvStudents.Columns["SrNo"].HeaderText = "Sr No";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}