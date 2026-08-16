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
    public partial class ExitSummaryForm : Form
    {
        public ExitSummaryForm()
        {
            InitializeComponent();
        }

        private void ExitSummaryForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SWADataExit.usp_ExitSummary' table. You can move, or remove it, as needed.
            //this.usp_ExitSummaryTableAdapter.Fill(this.SWADataExit.usp_ExitSummary);
            // TODO: This line of code loads data into the 'SWADataExit.usp_ExitSummary' table. You can move, or remove it, as needed.
            
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.ExitSummary' table. You can move, or remove it, as needed.
            //this.ExitSummaryTableAdapter.Fill(this.DataSetSWA.ExitSummary,dateTimePicker1.Value.ToString(),dateTimePicker2.Value.ToString());
            this.usp_ExitSummaryTableAdapter.Fill(this.SWADataExit.usp_ExitSummary, dateTimePicker1.Value.ToShortDateString(), dateTimePicker2.Value.ToShortDateString());
            this.reportViewer1.RefreshReport();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ExitSummaryForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Provider.MainForm.Show();
        }
    }
}
