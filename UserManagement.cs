using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_2026_BENGKEL_KOMPUTER
{
    public partial class UserManagement : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;
        public UserManagement()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using(System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT UserID, Username, Password, Role FROM Users";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, conn))
                {
                    System.Data.SqlClient.SqlDataAdapter adapter = new System.Data.SqlClient.SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUsers.DataSource = dt;
                }
            }
        }

        private void btFilter_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Users WHERE 1=1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(tbUsername.Text))
                {
                    query += " AND Username LIKE @name";
                    cmd.Parameters.AddWithValue("@name", "%" + tbUsername.Text + "%");
                }

                if (!string.IsNullOrWhiteSpace(tbPassword.Text))
                {
                    query += " AND Password LIKE @pass";
                    cmd.Parameters.AddWithValue("@pass", "%" + tbPassword.Text + "%");
                }

                if (!string.IsNullOrWhiteSpace(cbRole.Text))
                {
                    if(cbRole.Text == "Admin")
                    {
                        query += " AND Role LIKE @role";
                        cmd.Parameters.AddWithValue("@role", cbRole.Text);
                    }
                }
                else
                {
                    MessageBox.Show("Role harus dipilih antara Admin atau User!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                cmd.CommandText = query;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvUsers.DataSource = dt;
            }
        }

        private void dgvUsers_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            tbUsID.Text = dgvUsers.Rows[e.RowIndex].Cells["UserID"].Value.ToString();
            tbUsername.Text = dgvUsers.Rows[e.RowIndex].Cells["Username"].Value.ToString();
            tbPassword.Text = dgvUsers.Rows[e.RowIndex].Cells["Password"].Value.ToString();
            cbRole.Text = dgvUsers.Rows[e.RowIndex].Cells["Role"].Value.ToString();
        }

        private void btNew_Click(object sender, EventArgs e)
        {
            tbUsID.Text = "";
            tbUsername.Text = "";
            tbPassword.Text = "";
            cbRole.SelectedIndex = -1;
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if (dgvUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Pilih data yang ingin dihapus!");
                    return;
                }
                int usID = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserID"].Value);
                conn.Open();
                string query = "DELETE FROM Users WHERE UserID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", usID);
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

        private void btSimpan_Click(object sender, EventArgs e)
        {
            string hash = Hash(tbPassword.Text);
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if (tbUsername.Text == "" || tbPassword.Text == "" || cbRole.Text == "")
                {
                    MessageBox.Show("Semua data harus diisi!");
                    return;
                }
                conn.Open();
                string query = @"
                        MERGE INTO Users AS target
                        USING (VALUES (@id, @name, @pass, @role)) 
                                AS source(UserID, Username, Password, Role)
                        ON target.UserID = source.UserID

                        WHEN MATCHED THEN
                            UPDATE SET 
                                Username = source.Username,
                                Password = source.Password,
                                Role = source.Role

                        WHEN NOT MATCHED THEN
                            INSERT (Username, Password, Role)
                            VALUES (source.Username, source.Password, source.Role);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbUsID.Text);
                    cmd.Parameters.AddWithValue("@name", tbUsername.Text);
                    cmd.Parameters.AddWithValue("@pass", hash);
                    cmd.Parameters.AddWithValue("@role", cbRole.Text);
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

        private string Hash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
