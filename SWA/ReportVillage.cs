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

namespace SWA
{
    public partial class ReportVillage : Form
    {    
        public ReportVillage()
        {
            InitializeComponent();
        }

        private void ReportVillage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Provider.MainForm.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (cmbVillage.SelectedItem != null)
            this.EntryDpsTableAdapter.FillBy1(this.DataSetSWA.EntryDps,cmbVillage.SelectedItem.ToString());


            this.reportViewer1.RefreshReport();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            
        }

        private void ReportVillage_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.EntryDps' table. You can move, or remove it, as needed.
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.EntryDpsTableAdapter.FillBy(this.DataSetSWA.EntryDps);


            this.reportViewer1.RefreshReport();
        }
    }
}
