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
    public partial class MilitaryVehicle : Form
    {

        public MilitaryVehicle()
        {
            InitializeComponent();
        }

        private void MilitaryVehicle_FormClosed(object sender, FormClosedEventArgs e)
        {
            NewMainForm nf = new NewMainForm();
            this.Hide();
            nf.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtConvoyName.Text == "" || txtOfficers.Text == "" || txtJCOs.Text == "" || txtSoldiers.Text == "" || txt5ton.Text == "" || txtDCabin.Text == "" || txtRemarks.Text == "" || txtCommandName.Text == "" || txtCivilVehicle.Text == "")
            {
                MessageBox.Show("Please Fill the Complete Fields");
            }
            else
            {
                using (SqlConnection con = new SqlConnection(connection.con("abc")))
                {
                    SqlCommand cmd = null;
                    
                    cmd = new SqlCommand("insert into MilitaryVehicle (ConvoyName,ComanderName,CivilVehicle,Officers,JCOs,Soldiers,FiveTon,DCabin,Remarks,Date)Values(@ConvoyName,@ComanderName,@CivilVehicle,@Officers,@JCOs,@Soldiers,@FiveTon,@DCabin,@Remarks,@Date)", con);
                    cmd.Parameters.AddWithValue("@ConvoyName", txtConvoyName.Text);
                    cmd.Parameters.AddWithValue("@ComanderName", txtCommandName.Text);
                    cmd.Parameters.AddWithValue("@CivilVehicle", txtCivilVehicle.Text);
                    cmd.Parameters.AddWithValue("@Officers", txtOfficers.Text);
                    cmd.Parameters.AddWithValue("@JCOs", txtJCOs.Text);
                    cmd.Parameters.AddWithValue("@Soldiers", txtSoldiers.Text);
                    cmd.Parameters.AddWithValue("@FiveTon", txt5ton.Text);
                    cmd.Parameters.AddWithValue("@DCabin", txtDCabin.Text);
                    cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToShortDateString());
                    cmd.Connection = con;
                    if (con.State != ConnectionState.Open)
                        con.Open();
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Record Added....");
                        Tasks.ClearTxtBoxes(Controls);
                    }
                }
            }
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
                e.Handled = true;
        }

        private void MilitaryVehicle_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SWADataSet2.usp_ConvoyReport' table. You can move, or remove it, as needed.
            reportViewer1.Visible = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = false;
            reportViewer1.Visible = true;
            //reportViewer1.Visible = true;
            // TODO: This line of code loads data into the 'DataSetSWA.MilitaryVehicle' table. You can move, or remove it, as needed.
            //this.MilitaryVehicleTableAdapter.Fill(this.DataSetSWA.MilitaryVehicle, dateTimePicker1.Value.ToString(), dateTimePicker2.Value.ToString());
            this.usp_ConvoyReportTableAdapter.Fill(this.SWADataSet2.usp_ConvoyReport, dateTimePicker1.Value, dateTimePicker2.Value);
            this.reportViewer1.RefreshReport();
        }

        private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void MilitaryVehicle_FormClosing(object sender, FormClosingEventArgs e)
        {
            Tasks.ClearTxtBoxes(Controls);
            this.Hide();
            Provider.MainForm.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Tasks.ClearTxtBoxes(Controls);
            this.Hide();
            Provider.MainForm.Show();
        }
    }
}
