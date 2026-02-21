using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_2026_BENGKEL_KOMPUTER
{
    public partial class Reports : UserControl
    {
        string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;
        public Reports()
        {
            InitializeComponent();
            LoadData("1");
        }

        private void LoadData(string j)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT ServiceID, C.CustomerName, D.DeviceType, T.TechnicianName, Status, Cost, ServiceDate " +
                               " FROM Services S, Customers C, Devices D, Technicians T" +
                               " WHERE S.CustomerID = C.CustomerID AND S.DeviceID = D.DeviceID AND S.TechnicianID = T.TechnicianID ";
                if (j != "1")
                {
                    query += " AND CAST(ServiceDate AS DATE) >= '" + dtp1.Value.ToString("yyyy-MM-dd") + "' AND CAST(ServiceDate AS DATE) <= '" + dtp2.Value.ToString("yyyy-MM-dd") + "'";
                    if (cbStatus.Text != "All")
                    {
                        query += " AND Status = '" + cbStatus.Text + "'";
                    }
                    if (tbFilter.Text != "")
                    {
                        query += " AND " + cbFilter.Text + " LIKE '%" + tbFilter.Text + "%'";
                    }
                }
                else
                {
                    query += " AND S.CustomerID = 999999999999999";
                }
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        System.Data.DataTable dt = new System.Data.DataTable();
                        adapter.Fill(dt);
                        dgvReports.DataSource = dt;

                        /* DESIGN DATA GRID VIEW */
                        dgvReports.Columns["Cost"].DefaultCellStyle.Format = "###,###,##0.00"; /*N0 untuk pemisah ribuan, contoh : 100.000.000*/
                        //dgvReports.Columns["Cost"].DefaultCellStyle.FormatProvider = new CultureInfo("id-ID"); /*Tambahan untuk currency indo*/
                        dgvReports.Columns["Cost"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvReports.Columns["Cost"].Width = 90;
                        dgvReports.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvReports.Columns["ServiceID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                        decimal total = GetTotalCost();
                        tbtotalcost.Text = total.ToString("###,###,##0.00");

                        if (j == "1")
                        {
                            cbFilter.Items.Clear();
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                cbFilter.Items.Add(dt.Columns[i].ColumnName);
                            }
                            cbStatus.SelectedIndex = 0;
                            cbFilter.SelectedIndex = 0;
                        }
                    }
            }
        }

        private void btFilter_Click(object sender, EventArgs e)
        {
            LoadData("2");

        }

        private void btPDF_Click(object sender, EventArgs e)
        {
            if (dgvReports.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk di export!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF (*.pdf)|*.pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Document doc = new Document(PageSize.A4);
                doc.SetMargins(1, 1, 90, 1);

                PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                doc.Open();
                int vcount = dgvReports.Columns.Count;
                PdfPTable table = new PdfPTable(dgvReports.Columns.Count);
                
                // Header
                foreach (DataGridViewColumn col in dgvReports.Columns)
                {
                    table.AddCell(new Phrase(col.HeaderText));
                }

                // Data
                foreach (DataGridViewRow row in dgvReports.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            table.AddCell(cell.Value?.ToString());
                        }
                    }
                }
                int i = 1;
                foreach (DataGridViewColumn col in dgvReports.Columns)
                {
                    if (i == 1)
                    {
                        table.AddCell(new Phrase("Total"));
                    }
                    else if (col.HeaderText=="Cost")
                    {
                        table.AddCell(new Phrase(tbtotalcost.Text));
                    }
                    else
                    {
                        table.AddCell(new Phrase(""));
                    }
                    i++;

                }

                doc.Add(table);
                doc.Close();

                MessageBox.Show("Berhasil export ke PDF!");
            }
        }

        private void btEXCEL_Click(object sender, EventArgs e)
        {
            if (dgvReports.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk di export!");
                return;
            }

            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            excel.Workbooks.Add();

            _Worksheet sheet = excel.ActiveSheet;

            // Header
            for (int r = 0; r < dgvReports.Columns.Count; r++)
            {
                sheet.Cells[1, r + 1] = dgvReports.Columns[r].HeaderText;
            }

            // Data
            int i = 0;
            int j = 0;
            for (i = 0; i < dgvReports.Rows.Count; i++)
            {
                for (j = 0; j < dgvReports.Columns.Count; j++)
                {
                    sheet.Cells[i + 2, j + 1] = dgvReports.Rows[i].Cells[j].Value?.ToString();
                }
            }

            sheet.Cells[i + 1, 1] = "Total";
            sheet.Cells[i + 1, 6] = tbtotalcost.Text;

            excel.Visible = true;
        }

        private decimal GetTotalCost()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvReports.Rows)
            {
                if (!row.IsNewRow && row.Cells["Cost"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["Cost"].Value);
                }
            }

            return total;
        }
    }
}
