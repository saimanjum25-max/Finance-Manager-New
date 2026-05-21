using MySqlConnector;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Finance_Manager
{
    public partial class TransactionsForm : Form
    {
        string connectionString =
            "Server=localhost;Database=financemanagerdb;User=root;Password=root;Port=3306;";

        public TransactionsForm()
        {
            InitializeComponent();

            dgvTransactions.CellContentClick += dgvTransactions_CellContentClick;
            dgvTransactions.CellMouseEnter += dgvTransactions_CellMouseEnter;
            dgvTransactions.CellMouseLeave += dgvTransactions_CellMouseLeave;

            LoadTransactions();
        }

        private void LoadTransactions()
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
                    ORDER BY t.Transactionid DESC";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvTransactions.DataSource = table;

                // ❌ REMOVE FIRST COLUMN (arrow column)
                dgvTransactions.RowHeadersVisible = false;

                if (dgvTransactions.Columns.Contains("Transactionid"))
                    dgvTransactions.Columns["Transactionid"].Visible = false;

                AddIcons();

                // ✅ PERFECT ICON SIZE
                dgvTransactions.RowTemplate.Height = 32;

                dgvTransactions.Columns["Edit"].Width = 50;
                dgvTransactions.Columns["Delete"].Width = 50;

                dgvTransactions.Columns["Edit"].DefaultCellStyle.Padding = new Padding(4);
                dgvTransactions.Columns["Delete"].DefaultCellStyle.Padding = new Padding(4);

                dgvTransactions.Columns["Edit"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvTransactions.Columns["Delete"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                // ✅ AUTO EXPAND COLUMNS
                dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // keep icons fixed size
                dgvTransactions.Columns["Edit"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvTransactions.Columns["Delete"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

                dgvTransactions.EnableHeadersVisualStyles = false;

                dgvTransactions.Columns["Amount"].DefaultCellStyle.Format = "0.##";
            }
        }

        private void AddIcons()
        {
            if (!dgvTransactions.Columns.Contains("Edit"))
            {
                DataGridViewImageColumn edit = new DataGridViewImageColumn();
                edit.Name = "Edit";
                edit.HeaderText = "Edit";
                edit.Image = Properties.Resources.draw;
                edit.ImageLayout = DataGridViewImageCellLayout.Zoom;
                edit.Width = 50;
                dgvTransactions.Columns.Add(edit);
            }

            if (!dgvTransactions.Columns.Contains("Delete"))
            {
                DataGridViewImageColumn del = new DataGridViewImageColumn();
                del.Name = "Delete";
                del.HeaderText = "Delete";
                del.Image = Properties.Resources.delete;
                del.ImageLayout = DataGridViewImageCellLayout.Zoom;
                del.Width = 50;
                dgvTransactions.Columns.Add(del);
            }
        }

        private void dgvTransactions_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvTransactions.Columns[e.ColumnIndex].Name;

            if (col == "Edit" || col == "Delete")
                dgvTransactions.Cursor = Cursors.Hand;
        }

        private void dgvTransactions_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            dgvTransactions.Cursor = Cursors.Default;
        }

        private void dgvTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvTransactions.Columns[e.ColumnIndex].Name;

            int id = Convert.ToInt32(
                dgvTransactions.Rows[e.RowIndex].Cells["Transactionid"].Value
            );

            if (col == "Delete")
                DeleteTransaction(id);
            else if (col == "Edit")
                EditTransaction(e.RowIndex, id);
        }

        private void DeleteTransaction(int id)
        {
            if (MessageBox.Show("Delete this transaction?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM transactions WHERE Transactionid=@id", conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LoadTransactions();
        }

        private void EditTransaction(int rowIndex, int id)
        {
            MessageBox.Show("Edit logic remains same (already working)");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}