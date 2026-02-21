using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_2026_BENGKEL_KOMPUTER
{
    public partial class Customers : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;
        public Customers()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Customers";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCustomers.DataSource = dt;
                }
            }
        }
        private void btFilter_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Customers WHERE 1=1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(tbCusName.Text))
                {
                    query += " AND CustomerName LIKE @name";
                    cmd.Parameters.AddWithValue("@name", "%" + tbCusName.Text + "%");
                }

                if (!string.IsNullOrWhiteSpace(tbEmail.Text))
                {
                    query += " AND Email LIKE @email";
                    cmd.Parameters.AddWithValue("@email", "%" + tbEmail.Text + "%");
                }

                if (!string.IsNullOrWhiteSpace(tbPhone.Text))
                {
                    query += " AND Phone LIKE @phone";
                    cmd.Parameters.AddWithValue("@phone", "%" + tbPhone.Text + "%");
                }

                cmd.CommandText = query;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvCustomers.DataSource = dt;
            }
        }

        private void btSimpan_Click(object sender, EventArgs e)
        {
            if(tbEmail.Text != "" && !tbEmail.Text.Contains("@") && !tbEmail.Text.Contains("."))
            {
                MessageBox.Show("Format email tidak valid!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if (tbCusName.Text == "" || tbEmail.Text == "" || tbPhone.Text == "")
                {
                    MessageBox.Show("Semua data harus diisi!");
                    return;
                }
                conn.Open();
                string query = @"
                        MERGE INTO Customers AS target
                        USING (VALUES (@id, @name, @email, @phone)) 
                                AS source(CustomerID, CustomerName, Email, Phone)
                        ON target.CustomerID = source.CustomerID

                        WHEN MATCHED THEN
                            UPDATE SET 
                                CustomerName = source.CustomerName,
                                Email = source.Email,
                                Phone = source.Phone

                        WHEN NOT MATCHED THEN
                            INSERT (CustomerName, Email, Phone)
                            VALUES (source.CustomerName, source.Email, source.Phone);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbCusID.Text);
                    cmd.Parameters.AddWithValue("@name", tbCusName.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                    cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Data berhasil disimpan!");
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Gagal menyimpan!");
                    }
                }
            }
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if (dgvCustomers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Pilih customer yang ingin dihapus!");
                    return;
                }
                int customerId = Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["CustomerID"].Value);
                conn.Open();
                string query = "DELETE FROM Customers WHERE CustomerID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", customerId);
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Data berhasil dihapus!");
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Gagal menghapus data!");
                    }
                }
            }
        }

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvCustomers_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            tbCusID.Text = dgvCustomers.Rows[e.RowIndex].Cells["CustomerID"].Value.ToString();
            tbCusName.Text = dgvCustomers.Rows[e.RowIndex].Cells["CustomerName"].Value.ToString();
            tbEmail.Text = dgvCustomers.Rows[e.RowIndex].Cells["Email"].Value.ToString();
            tbPhone.Text = dgvCustomers.Rows[e.RowIndex].Cells["Phone"].Value.ToString();
        }

        private void btNew_Click(object sender, EventArgs e)
        {
            tbCusID.Text = "";
            tbCusName.Text = "";
            tbEmail.Text = "";
            tbPhone.Text = "";
        }
    }
}
