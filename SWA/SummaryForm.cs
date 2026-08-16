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
    public partial class SummaryForm : Form
    {
        public SummaryForm()
        {
            InitializeComponent();
        }

        private void SummaryForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SWADataSetEntry.usp_EntrySummary' table. You can move, or remove it, as needed.
            //this.usp_EntrySummaryTableAdapter.Fill(this.SWADataSetEntry.usp_EntrySummary);
            // TODO: This line of code loads data into the 'SWADataSetEntry.usp_EntrySummary' table. You can move, or remove it, as needed.
            
            // TODO: This line of code loads data into the 'SWADataSet1.usp_EntrySummary' table. You can move, or remove it, as needed.
            //this.usp_EntrySummaryTableAdapter.Fill(this.SWADataSet1.usp_EntrySummary);
            // TODO: This line of code loads data into the 'SWADataSet1.usp_EntrySummary' table. You can move, or remove it, as needed.
            
            // TODO: This line of code loads data into the 'SWADataSet1.usp_EntrySummary' table. You can move, or remove it, as needed.
           // this.usp_EntrySummaryTableAdapter.Fill(this.SWADataSet1.usp_EntrySummary);
            // TODO: This line of code loads data into the 'DataSetSWA.EntrySummary' table. You can move, or remove it, as needed.
            //this.EntrySummaryTableAdapter.Fill(this.DataSetSWA.EntrySummary);
            // TODO: This line of code loads data into the 'DataSetSWA.DataTable1' table. You can move, or remove it, as needed.
            //this.DataTable1TableAdapter.Fill(this.DataSetSWA.DataTable1);
            // TODO: This line of code loads data into the 'DataSetSWA.EntrySummary' table. You can move, or remove it, as needed.
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //this.EntrySummaryTableAdapter.Fill(this.DataSetSWA.EntrySummary,dateTimePicker1.Value.ToString(),dateTimePicker2.Value.ToString());
            //this.usp_EntrySummaryTableAdapter.Fill(this.SWADataSet1.usp_EntrySummary, dateTimePicker1.Value.ToShortDateString(), dateTimePicker2.Value.ToShortDateString());
            this.usp_EntrySummaryTableAdapter.Fill(this.SWADataSetEntry.usp_EntrySummary, dateTimePicker1.Value.ToShortDateString(), dateTimePicker2.Value.ToShortDateString());
            this.reportViewer1.RefreshReport();
        }

        private void SummaryForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Provider.MainForm.Show();
        }
    }
}
