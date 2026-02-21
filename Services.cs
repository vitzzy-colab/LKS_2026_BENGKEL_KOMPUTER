using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_2026_BENGKEL_KOMPUTER
{
    public partial class Services : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;
        public Services()
        {
            InitializeComponent();
            LoadData();
            LoadCmbCus();
            LoadCmbDev();
            LoadCmbTech();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT ServiceID, C.CustomerName, D.DeviceType, T.TechnicianName, Status, Cost, ServiceDate FROM Services S, Customers C, Devices D, Technicians T" +
                               " WHERE S.CustomerID = C.CustomerID AND S.DeviceID = D.DeviceID AND S.TechnicianID = T.TechnicianID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvServices.DataSource = dt;
                }
            }
        }

        private void LoadCmbCus()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT CustomerID, CustomerName FROM Customers";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cbCusID.DataSource = dt;
                    cbCusID.DisplayMember = "CustomerName";
                    cbCusID.ValueMember = "CustomerID";
                }
            }
        }

        private void LoadCmbDev()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT DeviceID, DeviceType FROM Devices";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cbDevID.DataSource = dt;
                    cbDevID.DisplayMember = "DeviceType";
                    cbDevID.ValueMember = "DeviceID";
                }
            }
        }

        private void LoadCmbTech()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT TechnicianID, TechnicianName FROM Technicians";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cbTechID.DataSource = dt;
                    cbTechID.DisplayMember = "TechnicianName";
                    cbTechID.ValueMember = "TechnicianID";
                }
            }
        }

        private void btNew_Click(object sender, EventArgs e)
        {
            tbSerID.Text = "";
            cbCusID.SelectedIndex = -1;
            cbDevID.SelectedIndex = -1;
            cbTechID.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;
            tbCost.Text = "";
        }

        private void btSimpan_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                
                if (cbCusID.Text == "" || cbDevID.Text == "" || cbTechID.Text == "" || cbStatus.Text == "")
                {
                    MessageBox.Show("Semua data harus diisi!");
                    return;
                }

                decimal tbCost = Convert.ToDecimal(this.tbCost.Text);
                conn.Open();
                string query = @"
                        MERGE INTO Services AS target
                        USING (VALUES (@sid, @cid, @did, @tid, @st, @cost, @srdt)) 
                                AS source(ServiceID, CustomerID, DeviceID, TechnicianID, Status, Cost, ServiceDate)
                        ON target.ServiceID = source.ServiceID

                        WHEN MATCHED THEN
                            UPDATE SET 
                                CustomerID = source.CustomerID,
                                DeviceID = source.DeviceID,
                                TechnicianID = source.TechnicianID,
                                Status = source.Status,
                                Cost = source.Cost,
                                ServiceDate = source.ServiceDate

                        WHEN NOT MATCHED THEN
                            INSERT (CustomerID, DeviceID, TechnicianID, Status, Cost, ServiceDate)
                            VALUES (source.CustomerID, source.DeviceID, source.TechnicianID, source.Status, source.Cost, source.ServiceDate);";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", tbSerID.Text);
                    cmd.Parameters.AddWithValue("@cid", cbCusID.SelectedValue);
                    cmd.Parameters.AddWithValue("@did", cbDevID.SelectedValue);
                    cmd.Parameters.AddWithValue("@tid", cbTechID.SelectedValue);
                    cmd.Parameters.AddWithValue("@st", cbStatus.Text);
                    cmd.Parameters.AddWithValue("@cost", tbCost);
                    cmd.Parameters.AddWithValue("@srdt", DateTime.Now);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Service berhasil disimpan!");
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Gagal menyimpan service!");
                    }
                }
            }
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            using (SqlCommand cmd = new SqlCommand(connStr))
            {
                if (tbSerID.Text == "")
                {
                    MessageBox.Show("Service ID harus diisi!");
                    return;
                }

                int serviceId;
                if (!int.TryParse(tbSerID.Text, out serviceId))
                {
                    MessageBox.Show("Service ID harus berupa angka!");
                    return;
                }

                if (MessageDialog.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi", MessageDialogButtons.YesNo, MessageDialogIcon.Question, MessageDialogStyle.Dark) == DialogResult.No)
                {
                    return;
                }

                cmd.CommandText = "DELETE FROM Services WHERE ServiceID = @id";
                cmd.Parameters.AddWithValue("@id", serviceId);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Service berhasil dihapus!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Gagal menghapus service!");
                }
            }
        }

        private void dgvServices_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            tbSerID.Text = dgvServices.Rows[e.RowIndex].Cells["ServiceID"].Value.ToString();
            cbCusID.Text = dgvServices.Rows[e.RowIndex].Cells["CustomerName"].Value.ToString();
            cbDevID.Text = dgvServices.Rows[e.RowIndex].Cells["DeviceType"].Value.ToString();
            cbTechID.Text = dgvServices.Rows[e.RowIndex].Cells["TechnicianName"].Value.ToString();
            cbStatus.Text = dgvServices.Rows[e.RowIndex].Cells["Status"].Value.ToString();
            tbCost.Text = dgvServices.Rows[e.RowIndex].Cells["Cost"].Value.ToString();
        }
    }
}
