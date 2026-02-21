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
    public partial class Register : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;
        public event EventHandler OnBack;
        public Register()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btBack_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke(this, e);
        }

        private void btRegister_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                if(tbUsername.Text == "" || tbPassword.Text == "")
                {
                    MessageBox.Show("Username dan Password tidak boleh kosong!");
                    return;
                }
                conn.Open();
                string query = "INSERT INTO Users (Username, Password, Role) VALUES (@name, @pass, 'User')";
                string hash = Hash(tbPassword.Text);
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", tbUsername.Text);
                    cmd.Parameters.AddWithValue("@pass", hash);
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Register Berhasil!");
                        OnBack?.Invoke(this, e);
                    }
                    else
                    {
                        MessageBox.Show("Register Gagal!");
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
