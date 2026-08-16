using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Drawing.Printing;

namespace SWA
{
    public partial class DateReport : Form
    {
        
        public DateReport()
        {
            InitializeComponent();
        }

        private void DateReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            Provider.MainForm.Show();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)

        {
            repVehicleByDate.Visible = true;
            reportViewer1.Visible = false;
            this.usp_VehicleReportTableAdapter.Fill(this.SWADataSetVehicleDateReport.usp_VehicleReport, Convert.ToDateTime(dtpDateFrom.Value.ToShortDateString()), Convert.ToDateTime(dtpDateTo.Value.ToShortDateString()));
            //this.EntryVehTableAdapter.FillBy(this.DataSetSWA.EntryVeh,dtpDateFrom.Value.ToString(),dtpDateTo.Value.ToString());
            //this.usp_VehicleReportTableAdapter.Fill(this.SWADataSetVehicleDateReport.usp_VehicleReport, dtpDateFrom.Value.ToShortDateString(), dtpDateTo.Value.ToShortDateString());
            this.repVehicleByDate.RefreshReport();
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }
        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CaptureScreen()
        {
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
        }

        private void btnSeachPersonFrom_Click(object sender, EventArgs e)
        {
            reportViewer1.Visible = true;
            repVehicleByDate.Visible = false;
            // TODO: This line of code loads data into the 'DataSetSWA.EntryDps' table. You can move, or remove it, as needed.
            //this.EntryDpsTableAdapter.Fill(this.DataSetSWA.EntryDps, dtpDateFrom.Value.ToString(), dtpDateTo.Value.ToString());
            this.usp_DPsEntryReportTableAdapter.Fill(this.DateSetSWAEntryDpsReport.usp_DPsEntryReport, dtpDateFrom.Value, dtpDateTo.Value);
            
            this.reportViewer1.RefreshReport();
        }

        private void btnSearchVehicleFrom_Click(object sender, EventArgs e)
        {
    
        }

        private void DateReport_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DateSetSWAEntryDpsReport.usp_DPsEntryReport' table. You can move, or remove it, as needed.
            // TODO: This line of code loads data into the 'SWADataSetVehicleDateReport.usp_VehicleReport' table. You can move, or remove it, as needed.
            
            // TODO: This line of code loads data into the 'DataSetSWA.EntryVeh' table. You can move, or remove it, as needed.
            //this.EntryVehTableAdapter.Fill(this.DataSetSWA.EntryVeh);
            reportViewer1.Visible = false;
            repVehicleByDate.Visible = false;
            // TODO: This line of code loads data into the 'DataSetSWA.EntryVeh' table. You can move, or remove it, as needed.
            
        }
    }
}
