using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_2026_BENGKEL_KOMPUTER
{
    public partial class AdminDashboard : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;

        Customers customers;
        Devices devices;
        Technicians technicians;
        Services services;
        Reports reports;
        UserManagement userManagement;
        public AdminDashboard()
        {
            InitializeComponent();
            panel1.Visible = false;

            this.DoubleBuffered = true;

            customers = new Customers();
            devices = new Devices();
            technicians = new Technicians();
            services = new Services();
            reports = new Reports();
            userManagement = new UserManagement();

            customers.Dock = DockStyle.Fill;
            devices.Dock = DockStyle.Fill;
            technicians.Dock = DockStyle.Fill;
            services.Dock = DockStyle.Fill;
            reports.Dock = DockStyle.Fill;
            userManagement.Dock = DockStyle.Fill;

            panel1.Controls.Add(customers);
            panel1.Controls.Add(devices);
            panel1.Controls.Add(technicians);
            panel1.Controls.Add(services);
            panel1.Controls.Add(reports);
            panel1.Controls.Add(userManagement);
        }

        public void LoadWelcome()
        {
            welcome.Text = "Welcome " + Login.GlobalSession.Username;
            welcome.AutoSize = false;
            welcome.Dock = DockStyle.Fill;
            welcome.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void NAVIGATE(UserControl uc)
        {
            panel1.Visible = true;
            uc.BringToFront();
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(Login.GlobalSession.Role != "Admin")
            {
                MessageBox.Show("Maaf menu ini hanya boleh di akses oleh admin, user hanya di perbolehkan mengakses menu Transaksi dan report", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            NAVIGATE(customers);
        }

        private void deToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Login.GlobalSession.Role != "Admin")
            {
                MessageBox.Show("Maaf menu ini hanya boleh di akses oleh admin, user hanya di perbolehkan mengakses menu Transaksi dan report", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            NAVIGATE(devices);
        }

        private void techniciansToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Login.GlobalSession.Role != "Admin")
            {
                MessageBox.Show("Maaf menu ini hanya boleh di akses oleh admin, user hanya di perbolehkan mengakses menu Transaksi dan report", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            NAVIGATE(technicians);
        }

        private void servicesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NAVIGATE(services);
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NAVIGATE(reports);
        }

        private void userManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Login.GlobalSession.Role != "Admin")
            {
                MessageBox.Show("Maaf menu ini hanya boleh di akses oleh admin, user hanya di perbolehkan mengakses menu Transaksi dan report", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            NAVIGATE(userManagement);
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }
    }
}
