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
using System.IO;

namespace SWA
{
    public partial class ReportCNIC : Form
    {
        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        public ReportCNIC()
        {
            InitializeComponent();
        }

        private void ReportCNIC_FormClosed(object sender, FormClosedEventArgs e)
        {
            //this.Hide();
            Provider.MainForm.Show();
        }

        private void PopulateTextFieldsWithAutoCompleteStrings()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select CNIC from EntryDps";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }
                        SqlDataReader rdr = cmd.ExecuteReader();
                        if (rdr.HasRows)
                        {
                            while (rdr.Read())
                            {
                                
                                cnics.Add(rdr["CNIC"].ToString());
                               
                            }
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show("Exception: " + exp.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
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

        private void ReportCNIC_Load(object sender, EventArgs e)
        {
            PopulateTextFieldsWithAutoCompleteStrings();

            txtCNIC.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtCNIC.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtCNIC.AutoCompleteCustomSource = cnics;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.EntryDps' table. You can move, or remove it, as needed.
            this.EntryDpsTableAdapter.FillBy2(this.DataSetSWA.EntryDps,txtCNIC.Text);

            this.reportViewer1.RefreshReport();
        }
    }
}
