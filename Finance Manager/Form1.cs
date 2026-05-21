using MySqlConnector;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Finance_Manager
{
    public partial class Form1 : Form
    {
        string connectionString =
            "Server=localhost;Database=financemanagerdb;User=root;Password=root;Port=3306;";

        private bool isDarkMode = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1000, 600);
            this.MinimumSize = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            ApplyRoundedDesign();

            dataGridView1.CellContentClick -= dataGridView1_CellContentClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            dataGridView1.CellMouseEnter -= dataGridView1_CellMouseEnter;
            dataGridView1.CellMouseEnter += dataGridView1_CellMouseEnter;

            dataGridView1.CellMouseLeave -= dataGridView1_CellMouseLeave;
            dataGridView1.CellMouseLeave += dataGridView1_CellMouseLeave;

            button6.Text = "Dark Mode";

            LoadCustomers();
            LoadTotals();
            ApplyTheme();
        }

        private void ApplyRoundedDesign()
        {
            MakeRoundedButton(button1);
            MakeRoundedButton(button2);
            MakeRoundedButton(button3);
            MakeRoundedButton(button4);
            MakeRoundedButton(button5);
            MakeRoundedButton(button6);

            MakeRoundedPanel(panel2);
            MakeRoundedPanel(panel3);
            MakeRoundedPanel(panel4);
        }

        private void MakeRoundedButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;

            btn.Paint -= Button_Paint;
            btn.Paint += Button_Paint;

            btn.Resize += (s, e) => btn.Invalidate();
        }

        private void MakeRoundedPanel(Panel panel)
        {
            panel.Paint -= Panel_Paint;
            panel.Paint += Panel_Paint;
            panel.Resize += (s, e) => panel.Invalidate();
        }

        private void Button_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(btn.Parent.BackColor);

            Rectangle rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);

            using (GraphicsPath path = GetRoundPath(rect, btn.Height))
            using (SolidBrush brush = new SolidBrush(btn.BackColor))
            {
                btn.Region = new Region(path);
                e.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                btn.Text,
                btn.Font,
                rect,
                btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(panel.Parent.BackColor);

            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            using (GraphicsPath path = GetRoundPath(rect, 18))
            using (SolidBrush brush = new SolidBrush(panel.BackColor))
            {
                panel.Region = new Region(path);
                e.Graphics.FillPath(brush, path);
            }
        }

        private GraphicsPath GetRoundPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);

            path.CloseFigure();
            return path;
        }

        private void ApplyTheme()
        {
            dataGridView1.EnableHeadersVisualStyles = false;

            if (isDarkMode)
            {
                this.BackColor = Color.FromArgb(18, 18, 28);

                panel1.BackColor = Color.FromArgb(25, 25, 40);

                panel2.BackColor = Color.FromArgb(34, 139, 90);
                panel3.BackColor = Color.FromArgb(45, 110, 220);
                panel4.BackColor = Color.FromArgb(220, 120, 45);

                labelTitle.ForeColor = Color.White;
                labelHello.ForeColor = Color.White;

                labelCredit.ForeColor = Color.White;
                labelDebit.ForeColor = Color.White;
                labelBalance.ForeColor = Color.White;

                dataGridView1.BackgroundColor = Color.FromArgb(24, 24, 36);
                dataGridView1.GridColor = Color.FromArgb(60, 60, 80);

                dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 45);
                dataGridView1.DefaultCellStyle.ForeColor = Color.White;
                dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 100);
                dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

                dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 55);
                dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;

                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 65);
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                button6.Text = "Light Mode";
                button6.BackColor = Color.FromArgb(255, 193, 7);
                button6.ForeColor = Color.Black;
            }
            else
            {
                this.BackColor = Color.WhiteSmoke;

                panel1.BackColor = Color.White;

                panel2.BackColor = Color.FromArgb(34, 197, 94);
                panel3.BackColor = Color.FromArgb(59, 130, 246);
                panel4.BackColor = Color.FromArgb(251, 146, 60);

                labelTitle.ForeColor = Color.Black;
                labelHello.ForeColor = Color.Black;

                labelCredit.ForeColor = Color.White;
                labelDebit.ForeColor = Color.White;
                labelBalance.ForeColor = Color.White;

                dataGridView1.BackgroundColor = Color.White;
                dataGridView1.GridColor = Color.LightGray;

                dataGridView1.DefaultCellStyle.BackColor = Color.White;
                dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
                dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 225, 245);
                dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

                dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(49, 125, 240);
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                button6.Text = "Dark Mode";
                button6.BackColor = Color.FromArgb(40, 40, 60);
                button6.ForeColor = Color.White;
            }

            panel1.Invalidate();
            panel2.Invalidate();
            panel3.Invalidate();
            panel4.Invalidate();
            button6.Invalidate();
            dataGridView1.Refresh();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddCustomerForm form = new AddCustomerForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCustomers();
                LoadTotals();
                ApplyTheme();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenTransactionForm("credit");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenTransactionForm("debit");
        }

        private void OpenTransactionForm(string type)
        {
            AddTransactionForm form = new AddTransactionForm(type);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCustomers();
                LoadTotals();
                ApplyTheme();
            }
        }

        private void LoadCustomers()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT 
                        c.Customerid,
                        c.Name,
                        c.Phone,
                        c.Address,
                        IFNULL(SUM(CASE WHEN t.Type = 'credit' THEN t.Amount ELSE 0 END), 0) AS TotalCredit,
                        IFNULL(SUM(CASE WHEN t.Type = 'debit' THEN t.Amount ELSE 0 END), 0) AS TotalDebit,
                        IFNULL(SUM(CASE WHEN t.Type = 'credit' THEN t.Amount ELSE -t.Amount END), 0) AS Balance
                    FROM customers c
                    LEFT JOIN transactions t ON c.Customerid = t.Customerid
                    GROUP BY c.Customerid, c.Name, c.Phone, c.Address";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;

                AddActionButtons();

                dataGridView1.RowTemplate.Height = 35;

                dataGridView1.Columns["Customerid"].ReadOnly = true;
                dataGridView1.Columns["TotalCredit"].ReadOnly = true;
                dataGridView1.Columns["TotalDebit"].ReadOnly = true;
                dataGridView1.Columns["Balance"].ReadOnly = true;

                dataGridView1.Columns["TotalCredit"].DefaultCellStyle.Format = "0.##";
                dataGridView1.Columns["TotalDebit"].DefaultCellStyle.Format = "0.##";
                dataGridView1.Columns["Balance"].DefaultCellStyle.Format = "0.##";

                dataGridView1.Columns["Edit"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dataGridView1.Columns["Delete"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void AddActionButtons()
        {
            if (!dataGridView1.Columns.Contains("Edit"))
            {
                DataGridViewImageColumn editCol = new DataGridViewImageColumn();
                editCol.Name = "Edit";
                editCol.HeaderText = "Edit";
                editCol.Image = Properties.Resources.draw;
                editCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                editCol.Width = 50;
                dataGridView1.Columns.Add(editCol);
            }

            if (!dataGridView1.Columns.Contains("Delete"))
            {
                DataGridViewImageColumn deleteCol = new DataGridViewImageColumn();
                deleteCol.Name = "Delete";
                deleteCol.HeaderText = "Delete";
                deleteCol.Image = Properties.Resources.delete;
                deleteCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                deleteCol.Width = 50;
                dataGridView1.Columns.Add(deleteCol);
            }
        }

        private void dataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;

            if (columnName == "Edit" || columnName == "Delete")
            {
                dataGridView1.Cursor = Cursors.Hand;
            }
        }

        private void dataGridView1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.Cursor = Cursors.Default;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            int customerId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Customerid"].Value);

            if (columnName == "Delete")
            {
                DeleteCustomer(customerId);
            }
            else if (columnName == "Edit")
            {
                UpdateCustomer(e.RowIndex, customerId);
            }
        }

        private void DeleteCustomer(int customerId)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string deleteTransactions = "DELETE FROM transactions WHERE Customerid = @Customerid";
                MySqlCommand cmd1 = new MySqlCommand(deleteTransactions, conn);
                cmd1.Parameters.AddWithValue("@Customerid", customerId);
                cmd1.ExecuteNonQuery();

                string deleteCustomer = "DELETE FROM customers WHERE Customerid = @Customerid";
                MySqlCommand cmd2 = new MySqlCommand(deleteCustomer, conn);
                cmd2.Parameters.AddWithValue("@Customerid", customerId);
                cmd2.ExecuteNonQuery();

                ResetAutoIncrementIfEmpty(conn);
            }

            MessageBox.Show("Customer deleted successfully.");

            LoadCustomers();
            LoadTotals();
            ApplyTheme();
        }

        private void ResetAutoIncrementIfEmpty(MySqlConnection conn)
        {
            string checkTransactions = "SELECT COUNT(*) FROM transactions";
            MySqlCommand cmdTransCount = new MySqlCommand(checkTransactions, conn);
            int transactionCount = Convert.ToInt32(cmdTransCount.ExecuteScalar());

            if (transactionCount == 0)
            {
                string resetTransactions = "ALTER TABLE transactions AUTO_INCREMENT = 1";
                MySqlCommand cmdResetTrans = new MySqlCommand(resetTransactions, conn);
                cmdResetTrans.ExecuteNonQuery();
            }

            string checkCustomers = "SELECT COUNT(*) FROM customers";
            MySqlCommand cmdCustomerCount = new MySqlCommand(checkCustomers, conn);
            int customerCount = Convert.ToInt32(cmdCustomerCount.ExecuteScalar());

            if (customerCount == 0)
            {
                string resetCustomers = "ALTER TABLE customers AUTO_INCREMENT = 1";
                MySqlCommand cmdResetCustomers = new MySqlCommand(resetCustomers, conn);
                cmdResetCustomers.ExecuteNonQuery();
            }
        }

        private void UpdateCustomer(int rowIndex, int customerId)
        {
            string oldName = dataGridView1.Rows[rowIndex].Cells["Name"].Value.ToString();
            string oldPhone = dataGridView1.Rows[rowIndex].Cells["Phone"].Value.ToString();
            string oldAddress = dataGridView1.Rows[rowIndex].Cells["Address"].Value.ToString();
            string oldCredit = dataGridView1.Rows[rowIndex].Cells["TotalCredit"].Value.ToString();
            string oldDebit = dataGridView1.Rows[rowIndex].Cells["TotalDebit"].Value.ToString();

            Form editForm = new Form();
            editForm.Text = "Edit Customer";
            editForm.Size = new Size(370, 380);
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            editForm.MaximizeBox = false;
            editForm.MinimizeBox = false;

            if (isDarkMode)
            {
                editForm.BackColor = Color.FromArgb(25, 25, 40);
                editForm.ForeColor = Color.White;
            }

            Label lblName = new Label() { Text = "Name", Left = 20, Top = 25, Width = 100 };
            TextBox txtName = new TextBox() { Left = 130, Top = 22, Width = 190, Text = oldName };

            Label lblPhone = new Label() { Text = "Phone", Left = 20, Top = 70, Width = 100 };
            TextBox txtPhone = new TextBox() { Left = 130, Top = 67, Width = 190, Text = oldPhone };

            Label lblAddress = new Label() { Text = "Address", Left = 20, Top = 115, Width = 100 };
            TextBox txtAddress = new TextBox() { Left = 130, Top = 112, Width = 190, Text = oldAddress };

            Label lblCredit = new Label() { Text = "Total Credit", Left = 20, Top = 160, Width = 100 };
            TextBox txtCredit = new TextBox() { Left = 130, Top = 157, Width = 190, Text = oldCredit };

            Label lblDebit = new Label() { Text = "Total Debit", Left = 20, Top = 205, Width = 100 };
            TextBox txtDebit = new TextBox() { Left = 130, Top = 202, Width = 190, Text = oldDebit };

            Button btnSave = new Button() { Text = "Save", Left = 130, Top = 270, Width = 90 };
            Button btnCancel = new Button() { Text = "Cancel", Left = 230, Top = 270, Width = 90 };

            btnSave.BackColor = Color.FromArgb(34, 197, 94);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;

            btnCancel.BackColor = Color.FromArgb(239, 68, 68);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;

            btnSave.DialogResult = DialogResult.OK;
            btnCancel.DialogResult = DialogResult.Cancel;

            editForm.Controls.Add(lblName);
            editForm.Controls.Add(txtName);
            editForm.Controls.Add(lblPhone);
            editForm.Controls.Add(txtPhone);
            editForm.Controls.Add(lblAddress);
            editForm.Controls.Add(txtAddress);
            editForm.Controls.Add(lblCredit);
            editForm.Controls.Add(txtCredit);
            editForm.Controls.Add(lblDebit);
            editForm.Controls.Add(txtDebit);
            editForm.Controls.Add(btnSave);
            editForm.Controls.Add(btnCancel);

            editForm.AcceptButton = btnSave;
            editForm.CancelButton = btnCancel;

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                decimal credit, debit;

                if (!decimal.TryParse(txtCredit.Text.Trim(), out credit))
                {
                    MessageBox.Show("Please enter a valid credit amount.");
                    return;
                }

                if (!decimal.TryParse(txtDebit.Text.Trim(), out debit))
                {
                    MessageBox.Show("Please enter a valid debit amount.");
                    return;
                }

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string updateCustomer = @"
                        UPDATE customers
                        SET Name = @Name,
                            Phone = @Phone,
                            Address = @Address
                        WHERE Customerid = @Customerid";

                    MySqlCommand cmd1 = new MySqlCommand(updateCustomer, conn);
                    cmd1.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd1.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd1.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                    cmd1.Parameters.AddWithValue("@Customerid", customerId);
                    cmd1.ExecuteNonQuery();

                    string deleteOldTransactions = "DELETE FROM transactions WHERE Customerid = @Customerid";
                    MySqlCommand cmd2 = new MySqlCommand(deleteOldTransactions, conn);
                    cmd2.Parameters.AddWithValue("@Customerid", customerId);
                    cmd2.ExecuteNonQuery();

                    if (credit > 0)
                    {
                        string insertCredit = @"
                            INSERT INTO transactions (Customerid, Type, Amount)
                            VALUES (@Customerid, 'credit', @Amount)";

                        MySqlCommand cmd3 = new MySqlCommand(insertCredit, conn);
                        cmd3.Parameters.AddWithValue("@Customerid", customerId);
                        cmd3.Parameters.AddWithValue("@Amount", credit);
                        cmd3.ExecuteNonQuery();
                    }

                    if (debit > 0)
                    {
                        string insertDebit = @"
                            INSERT INTO transactions (Customerid, Type, Amount)
                            VALUES (@Customerid, 'debit', @Amount)";

                        MySqlCommand cmd4 = new MySqlCommand(insertDebit, conn);
                        cmd4.Parameters.AddWithValue("@Customerid", customerId);
                        cmd4.Parameters.AddWithValue("@Amount", debit);
                        cmd4.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer updated successfully.");

                LoadCustomers();
                LoadTotals();
                ApplyTheme();
            }
        }

        private void LoadTotals()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT 
                        IFNULL(SUM(CASE WHEN Type = 'credit' THEN Amount ELSE 0 END), 0) AS total_credit,
                        IFNULL(SUM(CASE WHEN Type = 'debit' THEN Amount ELSE 0 END), 0) AS total_debit,
                        IFNULL(SUM(CASE WHEN Type = 'credit' THEN Amount ELSE -Amount END), 0) AS balance
                    FROM transactions";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    labelCredit.Text = Convert.ToDecimal(reader["total_credit"]).ToString("0.##");
                    labelDebit.Text = Convert.ToDecimal(reader["total_debit"]).ToString("0.##");
                    labelBalance.Text = Convert.ToDecimal(reader["balance"]).ToString("0.##");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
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

            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            TransactionsForm form = new TransactionsForm();
            form.ShowDialog();

            LoadCustomers();
            LoadTotals();
            ApplyTheme();
        }
    }
}