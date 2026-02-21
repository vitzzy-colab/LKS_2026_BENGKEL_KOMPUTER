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
    public partial class Technicians : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;
        public Technicians()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Technicians";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvTechnicians.DataSource = dt;
                }
            }
        }

        private void btFilter_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Technicians WHERE 1=1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(tbName.Text))
                {
                    query += " AND TechnicianName LIKE @name";
                    cmd.Parameters.AddWithValue("@name", "%" + tbName.Text + "%");
                }

                if (!string.IsNullOrWhiteSpace(tbSkill.Text))
                {
                    query += " AND Skill LIKE @skill";
                    cmd.Parameters.AddWithValue("@skill", "%" + tbSkill.Text + "%");
                }

                cmd.CommandText = query;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvTechnicians.DataSource = dt;
            }
        }

        private void dgvTechnicians_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            tbTechID.Text = dgvTechnicians.Rows[e.RowIndex].Cells["TechnicianID"].Value.ToString();
            tbName.Text = dgvTechnicians.Rows[e.RowIndex].Cells["TechnicianName"].Value.ToString();
            tbSkill.Text = dgvTechnicians.Rows[e.RowIndex].Cells["Skill"].Value.ToString();
        }

        private void btNew_Click(object sender, EventArgs e)
        {
            tbTechID.Text = "";
            tbName.Text = "";
            tbSkill.Text = "";
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if (dgvTechnicians.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Pilih Technician yang ingin dihapus!");
                    return;
                }
                int techId = Convert.ToInt32(dgvTechnicians.SelectedRows[0].Cells["TechnicianID"].Value);
                conn.Open();
                string query = "DELETE FROM Technicians WHERE TechnicianID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", techId);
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
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if (tbName.Text == "" || tbSkill.Text == "")
                {
                    MessageBox.Show("Semua data harus diisi!");
                    return;
                }
                conn.Open();
                string query = @"
                        MERGE INTO Technicians AS target
                        USING (VALUES (@id, @name, @skill)) 
                                AS source(TechnicianID, TechnicianName, Skill)
                        ON target.TechnicianID = source.TechnicianID

                        WHEN MATCHED THEN
                            UPDATE SET 
                                TechnicianName = source.TechnicianName,
                                Skill = source.Skill

                        WHEN NOT MATCHED THEN
                            INSERT (TechnicianName, Skill)
                            VALUES (source.TechnicianName, source.Skill);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("id", tbTechID.Text);
                    cmd.Parameters.AddWithValue("@name", tbName.Text);
                    cmd.Parameters.AddWithValue("@skill", tbSkill.Text);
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
    }
}
