using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWA
{
    public partial class RahdariReportForm : Form
    {
        public RahdariReportForm()
        {
            InitializeComponent();
        }

        private void RahdariReportForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Provider.MainForm.Show();
        }

        private void RahdariReportForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SWADataSetRahdariReport.usp_RahdariReport' table. You can move, or remove it, as needed.
            
            // TODO: This line of code loads data into the 'SWADataSet1.usp_ExpiredRahdari' table. You can move, or remove it, as needed.
            
            // TODO: This line of code loads data into the 'SWADataSetRahdariReport.usp_RahdariReport' table. You can move, or remove it, as needed.
            
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.Rahdari' table. You can move, or remove it, as needed.
            //this.RahdariTableAdapter.FillBy(this.DataSetSWA.Rahdari, dtpDateFrom.Value.ToString(), dtpDateTo.Value.ToString());
            this.usp_RahdariReportTableAdapter.Fill(this.SWADataSetRahdariReport.usp_RahdariReport, dtpDateFrom.Value, dtpDateTo.Value);
            //this.usp_RahdariReportTableAdapter.Fill(this.SWADataSetRahdariReport.usp_RahdariReport);
            //this.usp_ExpiredRahdariTableAdapter.Fill(this.SWADataSet1.usp_ExpiredRahdari, dtpDateFrom.Value, dtpDateTo.Value);
            this.reportViewer1.RefreshReport();
        }
    }
}
