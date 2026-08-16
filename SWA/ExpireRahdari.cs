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

namespace SWA
{
    public partial class ExpireRahdari : Form
    {
             
        public ExpireRahdari()
        {
            InitializeComponent();
        }

        private void ExpireRahdari_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SWADataSet1.usp_ExpiredRahdari' table. You can move, or remove it, as needed.
            
            
        }

        private void ExpireRahdari_FormClosed(object sender, FormClosedEventArgs e)
        {
            Provider.MainForm.Show();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.Rahdari' table. You can move, or remove it, as needed.
            //this.RahdariTableAdapter.Fill(this.DataSetSWA.Rahdari,dtpFrom.Value.ToString(),dtpTo.Value.ToString());
            this.usp_ExpiredRahdariTableAdapter.Fill(this.SWADataSet1.usp_ExpiredRahdari, dtpFrom.Value, dtpTo.Value);
            this.reportViewer1.RefreshReport();
        }
       
    }
}
