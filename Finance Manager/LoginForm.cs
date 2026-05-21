using MySqlConnector;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Finance_Manager
{
    public partial class LoginForm : Form
    {
        string connectionString =
            "Server=localhost;Database=financemanagerdb;User=root;Password=root;Port=3306;";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            txtUsername.Focus();

          
        }

      

       

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT Username, Password, Role, CustomerId
                        FROM users
                        WHERE Username = @Username";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Invalid username or password.");
                            return;
                        }

                        string storedHash = reader["Password"].ToString();
                        string enteredPassword = txtPassword.Text.Trim();

                        bool isCorrect = BCrypt.Net.BCrypt.Verify(enteredPassword, storedHash);

                        if (!isCorrect)
                        {
                            MessageBox.Show("Invalid username or password.");
                            return;
                        }

                        string role = reader["Role"].ToString();

                        if (role == "Admin")
                        {
                            Form1 adminForm = new Form1();
                            adminForm.Show();
                            this.Hide();
                        }
                        else if (role == "Customer")
                        {
                            int customerId = Convert.ToInt32(reader["CustomerId"]);

                            CustomerForm customerForm = new CustomerForm(customerId);
                            customerForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid user role.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            chkShowPassword.Checked = false;
            txtPassword.UseSystemPasswordChar = true;
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Empty duplicate event kept to avoid designer error.
            // You can remove this method only if it is not connected in Designer.
        }
    }
}