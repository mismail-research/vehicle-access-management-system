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
    public partial class UnverifiedReport : Form
    {
        public UnverifiedReport()
        {
            InitializeComponent();
        }

        private void UnverifiedReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            Provider.MainForm.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }
        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
           
        }

        private void UnverifiedReport_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.AddDps' table. You can move, or remove it, as needed.
            this.AddDpsTableAdapter.Fill(this.DataSetSWA.AddDps);

            this.reportViewer1.RefreshReport();
        }
    }
}
