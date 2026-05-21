using MySqlConnector;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Finance_Manager
{
    public partial class AddCustomerForm : Form
    {
        string connectionString =
            "Server=localhost;Database=financemanagerdb;User=root;Password=root;Port=3306;";

        public AddCustomerForm()
        {
            InitializeComponent();


        }
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter customer name.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    INSERT INTO customers (Name, Phone, Address)
                    VALUES (@Name, @Phone, @Address)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Customer added successfully.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }



        }
    }
