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
    public partial class Login : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;
        public event EventHandler OnRegisterClick;
        public event EventHandler<int> OnLoginSuccess;
        public Login()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
        }

        private void btRegister_Click(object sender, EventArgs e)
        {
            OnRegisterClick?.Invoke(this, e);
        }

        public class GlobalSession
        {
            public static int UserID { get; set; }
            public static string Username { get; set; }
            public static string Role { get; set; }
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
            if(tbUsername.Text == "" || tbPassword.Text == "")
            {
                MessageBox.Show("Username dan Password tidak boleh kosong!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT UserID, Username, Role FROM Users WHERE Username = @name AND Password = @pass";

                string hash = Hash(tbPassword.Text);
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", tbUsername.Text);
                    cmd.Parameters.AddWithValue("@pass", hash);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int userid = Convert.ToInt32(reader["UserID"]);
                        string username = reader["Username"].ToString();
                        string role = reader["Role"].ToString();

                        GlobalSession.UserID = userid;
                        GlobalSession.Username = username;
                        GlobalSession.Role = role;

                        MessageBox.Show($"Login Berhasil! Login Sebagai {role}");
                        OnLoginSuccess?.Invoke(this, userid);
                    }
                    else
                    {
                        MessageBox.Show("Login Gagal! Pastikan username dan password benar."); return;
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
