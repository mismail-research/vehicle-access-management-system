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
    public partial class ColorReportForm : Form
    {
        public ColorReportForm()
        {
            InitializeComponent();
        }

        private void ColorReportForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SWADataSetForReportByColor.usp_ReportByColor' table. You can move, or remove it, as needed.
            
        }

        private void btnGenReport_Click(object sender, EventArgs e)
        {
            if (cbSecurityColors.SelectedItem != null)
            {
                this.usp_ReportByColorTableAdapter.Fill(this.SWADataSetForReportByColor.usp_ReportByColor, cbSecurityColors.SelectedItem.ToString().Trim());
                this.reportViewer1.RefreshReport();
            }
            else
            {
                MessageBox.Show("First select your option from combo box", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
            Provider.MainForm.Show();
        }

        private void ColorReportForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            Provider.MainForm.Show();
        }
    }
}
