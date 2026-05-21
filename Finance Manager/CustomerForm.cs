using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace Finance_Manager
{
    public partial class CustomerForm : Form
    {
        private int customerId;

        string connectionString =
            "Server=localhost;Database=financemanagerdb;User=root;Password=root;Port=3306;";

        public CustomerForm(int id)
        {
            InitializeComponent();
            customerId = id;
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT 
                        t.Transactionid,
                        c.Name AS CustomerName,
                        t.Amount,
                        t.Type,
                        t.Description
                    FROM transactions t
                    INNER JOIN customers c ON t.Customerid = c.Customerid
                    WHERE t.Customerid = @Customerid
                    ORDER BY t.Transactionid DESC";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Customerid", customerId);

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvTransactions.DataSource = table;
                dgvTransactions.Columns["Transactionid"].Visible = false;

            }
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                LoginForm login = new LoginForm();
                login.Show();

                this.Close(); // ✅ IMPORTANT (not Hide)
            }

        private void dgvTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    }
