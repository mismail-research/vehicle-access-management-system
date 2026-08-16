using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Data;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;


namespace SWA
{
    public partial class SummaryForm1 : Form
    {
        public SummaryForm1()
        {
            InitializeComponent();
        }

        private void SummaryForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.EntrySummary' table. You can move, or remove it, as needed.
            //this.EntrySummaryTableAdapter.Fill(this.DataSetSWA.EntrySummary);
            // TODO: This line of code loads data into the 'DataSetSWA.DataTable1' table. You can move, or remove it, as needed.
            //this.DataTable1TableAdapter.Fill(this.DataSetSWA.DataTable1);
            // TODO: This line of code loads data into the 'DataSetSWA.EntrySummary' table. You can move, or remove it, as needed.

            //this.reportViewer1.RefreshReport();
            //this.reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
            //this.reportViewer2.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dateFrom = dtpDateFrom.Value.ToShortDateString();
            string dateTo = dtpDateTo.Value.ToShortDateString();
            
            
            
            
            
            
            //reportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local;
            //reportViewer1.LocalReport.ReportPath = @"C:\Users\shussain\Desktop\SWA_1.0.1.0\SWA_1.0.0.8\SWA\Report2.rdlc";
            //reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("Local table", GetTotalDPs(dateFrom, dateTo)));
            //reportViewer1.LocalReport.DataSources.Clear();
            //ReportDataSource a = new ReportDataSource("Total DPs", GetTotalDPs(dateFrom, dateTo));
            //reportViewer1.LocalReport.DataSources.Add(a);

            //this.EntrySummaryTableAdapter.Fill(this.DataSetSWA.EntrySummary,dtpDateFrom.Value.ToString(),dtpDateTo.Value.ToString());

            this.reportViewer1.RefreshReport();
            reportViewer1.LocalReport.Refresh();

            
        }

        class clsTables
        {
        }
        private DataTable GetTotalDPs(string start, string end)
        {
            
            DataTable table = null;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_CountTotalDps", con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlParameter[] pars = new SqlParameter[]
                        {
                            new SqlParameter("@DateIn1", start),
                            new SqlParameter("@DateIn2", end)
                        };

                        cmd.Parameters.AddRange(pars);
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        table = new System.Data.DataTable();
                        sda.Fill(table);
                        
                    }
                    catch (Exception e)
                    {

                        MessageBox.Show(e.Message);
                    }
                }
            }
            return table;
        }
        private void SummaryForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            NewMainForm NF = new NewMainForm();
            this.Hide();
            NF.Show();
        }
    }
}
