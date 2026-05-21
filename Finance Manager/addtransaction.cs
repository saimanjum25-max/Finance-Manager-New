using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace Finance_Manager
{
    public partial class AddTransactionForm : Form
    {
        private string transactionType;

        string connectionString =
            "Server=localhost;Database=financemanagerdb;User=root;Password=root;Port=3306;";

        public AddTransactionForm(string type)
        {
            InitializeComponent();

            transactionType = type.ToLower();

            SetFormUI();
            LoadCustomers();
        }

        private void SetFormUI()
        {
            if (transactionType == "credit")
            {
                this.Text = "Add Credit";
                lblHeading.Text = "Add Credit";
                lblAmount.Text = "Credit Amount";
                btnSave.Text = "Save Credit";
            }
            else
            {
                this.Text = "Add Debit";
                lblHeading.Text = "Add Debit";
                lblAmount.Text = "Debit Amount";
                btnSave.Text = "Save Debit";
            }
        }

        private void LoadCustomers()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Customerid, Name FROM customers ORDER BY Name";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);

                cmbCustomer.DataSource = table;
                cmbCustomer.DisplayMember = "Name";
                cmbCustomer.ValueMember = "Customerid";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }

            int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    INSERT INTO transactions (Customerid, Amount, Type, Description)
                    VALUES (@Customerid, @Amount, @Type, @Description)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Customerid", customerId);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@Type", transactionType);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show(transactionType == "credit"
                ? "Credit added successfully."
                : "Debit added successfully.");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     
       
    }
    }
