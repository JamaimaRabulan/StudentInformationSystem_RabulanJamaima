using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentInformationSystem_RabulanJamaima
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;port=3306;database=students_db;uid=root;pwd=123456;";

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void LoadData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM students_info";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

              
                    dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                    dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    dataGridView1.RowTemplate.Height = 30;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading data: " + ex.Message);
            }
        }

       
        private void ClearFields()
        {
            txtID.Clear();
            txtFullname.Clear();
            txtAge.Clear();
            txtCourse.Clear();
            txtEmail.Clear();
            txtSearch.Clear();
        }

     
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFullname.Text == "" || txtAge.Text == "" || txtCourse.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("⚠️ Please fill all fields!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM students_info WHERE full_name = @full_name";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@full_name", txtFullname.Text);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("⚠️ Student with this fullname already exists!");
                    return;
                }

                string query = "INSERT INTO students_info(full_name, age, course, email) VALUES (@full_name, @age, @course, @email)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@full_name", txtFullname.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("✅ Student Added Successfully!");
                LoadData();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("⚠️ Please select a student to update!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE students_info SET full_name=@full_name, age=@age, course=@course, email=@email WHERE student_id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@full_name", txtFullname.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("✅ Student Updated Successfully!");
                LoadData();
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("⚠️ Please select a student to delete!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "🗑️ Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM students_info WHERE student_id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Student Deleted Successfully!");
                LoadData();
                ClearFields();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM students_info WHERE full_name LIKE @search OR course LIKE @search OR email LIKE @search";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtID.Text = row.Cells["student_id"].Value.ToString();
                txtFullname.Text = row.Cells["full_name"].Value.ToString();
                txtAge.Text = row.Cells["age"].Value.ToString();
                txtCourse.Text = row.Cells["course"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to clear all fields and reload data?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                ClearFields();
                LoadData();
                MessageBox.Show("✅ Fields cleared and data reloaded!");
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("⚠️ No data to export!");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "CSV File|*.csv";
            save.Title = "Export to CSV";
            save.FileName = "students_export.csv";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                 
                    string[] columnNames = dataGridView1.Columns
                        .Cast<DataGridViewColumn>()
                        .Select(col => col.HeaderText)
                        .ToArray();
                    sb.AppendLine(string.Join(",", columnNames));

                    
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string[] cells = row.Cells
                                .Cast<DataGridViewCell>()
                                .Select(c => c.Value?.ToString()?.Replace(",", " ") ?? "")
                                .ToArray();
                            sb.AppendLine(string.Join(",", cells));
                        }
                    }

                    System.IO.File.WriteAllText(save.FileName, sb.ToString());
                    MessageBox.Show("✅ Data exported successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error exporting: " + ex.Message);
                }
            }
        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource == null)
            {
                MessageBox.Show("⚠️ No data to sort!");
                return;
            }

            DataTable dt = (DataTable)dataGridView1.DataSource;

            string[] columns = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
            string columnToSort = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter column name to sort by:\n\n" + string.Join(", ", columns),
                "Sort Data",
                "full_name"
            );

            if (string.IsNullOrEmpty(columnToSort) || !dt.Columns.Contains(columnToSort))
            {
                MessageBox.Show("⚠️ Invalid column name!");
                return;
            }

            DialogResult sortOrder = MessageBox.Show(
                "Sort in ascending order?",
                "Sort Order",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            if (sortOrder == DialogResult.Cancel) return;

            string direction = (sortOrder == DialogResult.Yes) ? "ASC" : "DESC";

            DataView dv = dt.DefaultView;
            dv.Sort = $"{columnToSort} {direction}";
            dataGridView1.DataSource = dv.ToTable();
        }
    }
}


