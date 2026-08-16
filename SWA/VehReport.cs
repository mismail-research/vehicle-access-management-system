using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Configuration;
using System.IO;

namespace SWA
{
    public partial class VehReport : Form
    {
        public VehReport()
        {
            InitializeComponent();
        }

        private void VehReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            Provider.MainForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.EntryVeh' table. You can move, or remove it, as needed.
            this.EntryVehTableAdapter.FillBy1(this.DataSetSWA.EntryVeh,txtVehNo.Text);

            this.reportViewer1.RefreshReport();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

        }

        private void VehReport_Load(object sender, EventArgs e)
        {
            FillTextBoxWithAutoCompleteStrings();
        }

        AutoCompleteStringCollection vehNos = new AutoCompleteStringCollection();
        private void FillTextBoxWithAutoCompleteStrings()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "SELECT VehNo FROM dbo.EntryVeh";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                        while (dr.Read())
                        {
                            vehNos.Add(dr[0].ToString());
                        }
                    }
                    catch (Exception e)
                    {

                        MessageBox.Show(e.Message);
                    }
                }
            }

            txtVehNo.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtVehNo.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtVehNo.AutoCompleteCustomSource = vehNos;
        }
    }
}
