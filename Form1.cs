using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace LKS_2026_BENGKEL_KOMPUTER
{
    public partial class Form1 : Form
    {
        Login login;
        Register register;
        AdminDashboard adminDashboard;

        public Form1()
        {
            InitializeComponent();

            login = new Login();
            register = new Register();
            adminDashboard = new AdminDashboard();

            login.Dock = DockStyle.Fill;
            register.Dock = DockStyle.Fill;
            adminDashboard.Dock = DockStyle.Fill;

            login.OnRegisterClick += (s, e) => REGISTER();
            login.OnLoginSuccess += LOGINHANDLER;

            register.OnBack += (s, e) => LOGIN();

            panel1.Controls.Add(login);
            panel1.Controls.Add(register);
            panel1.Controls.Add(adminDashboard);

            LOGIN();
        }

        void LOGIN()
        {
            login.BringToFront();
        }

        void REGISTER()
        {
            register.BringToFront();
        }

        private void LOGINHANDLER(object sender, int userid)
        {
                adminDashboard.BringToFront();
                adminDashboard.LoadWelcome();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
