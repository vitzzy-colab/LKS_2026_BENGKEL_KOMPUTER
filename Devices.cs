using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Messaging.Design;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_2026_BENGKEL_KOMPUTER
{
    public partial class Devices : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;

        public Devices()
        {
            InitializeComponent();
            LoadData();
            LoadCmbBox();
        }

        private void LoadCmbBox()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT CustomerID, CustomerName FROM Customers";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cbCusID.DataSource = dt;
                cbCusID.DisplayMember = "CustomerName";
                cbCusID.ValueMember = "CustomerID";
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Devices";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvDevices.DataSource = dt;
                }
            }
        }
        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btSimpan_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if (cbCusID.Text == "" || tbType.Text == "" || tbBrand.Text == "" || tbComplaint.Text == "")
                {
                    MessageBox.Show("Semua data harus diisi!");
                    return;
                }
                conn.Open();
                string query = @"
                        MERGE INTO Devices AS target
                        USING (VALUES (@id, @csd, @type, @br, @cmp)) 
                                AS source(DeviceID, CustomerID, DeviceType, Brand, Complaint)
                        ON target.DeviceID = source.DeviceID

                        WHEN MATCHED THEN
                            UPDATE SET 
                                CustomerID = source.CustomerID,
                                DeviceType = source.DeviceType,
                                Brand = source.Brand,
                                Complaint = source.Complaint

                        WHEN NOT MATCHED THEN
                            INSERT (CustomerID, DeviceType, Brand, Complaint)
                            VALUES (source.CustomerID, source.DeviceType, source.Brand, source.Complaint);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tbDevID.Text);
                    cmd.Parameters.AddWithValue("@csd", cbCusID.SelectedValue);
                    cmd.Parameters.AddWithValue("@type", tbType.Text);
                    cmd.Parameters.AddWithValue("@br", tbBrand.Text);
                    cmd.Parameters.AddWithValue("@cmp", tbComplaint.Text);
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

        private void dgvDevices_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            tbDevID.Text = dgvDevices.Rows[e.RowIndex].Cells["DeviceID"].Value.ToString();
            cbCusID.Text = dgvDevices.Rows[e.RowIndex].Cells["CustomerID"].Value.ToString();
            tbType.Text = dgvDevices.Rows[e.RowIndex].Cells["DeviceType"].Value.ToString();
            tbBrand.Text = dgvDevices.Rows[e.RowIndex].Cells["Brand"].Value.ToString();
            tbComplaint.Text = dgvDevices.Rows[e.RowIndex].Cells["Complaint"].Value.ToString();
        }

        private void btFilter_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Devices WHERE 1=1";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(tbType.Text))
                {
                    query += " AND DeviceType LIKE @type";
                    cmd.Parameters.AddWithValue("@type", "%" + tbType.Text + "%");
                }

                if (!string.IsNullOrWhiteSpace(tbBrand.Text))
                {
                    query += " AND Brand LIKE @br";
                    cmd.Parameters.AddWithValue("@br", "%" + tbBrand.Text + "%");
                }

                if (!string.IsNullOrWhiteSpace(tbComplaint.Text))
                {
                    query += " AND Complaint LIKE @cmp";
                    cmd.Parameters.AddWithValue("@cmp", "%" + tbComplaint.Text + "%");
                }

                cmd.CommandText = query;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvDevices.DataSource = dt;
            }
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if (dgvDevices.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Pilih devices yang ingin dihapus!");
                    return;
                }

                if (MessageDialog.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi", MessageDialogButtons.YesNo, MessageDialogIcon.Question, MessageDialogStyle.Dark)  == DialogResult.No)
                {
                    return;
                }

                int deviceId = Convert.ToInt32(dgvDevices.SelectedRows[0].Cells["DeviceID"].Value);
                conn.Open();
                string query = "DELETE FROM Devices WHERE DeviceID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", deviceId);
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

        private void btNew_Click(object sender, EventArgs e)
        {
            tbDevID.Text = "";
            cbCusID.SelectedIndex = -1;
            tbType.Text = "";
            tbBrand.Text = "";
            tbComplaint.Text = "";

            cbCusID.Focus();
        }
    }
}
