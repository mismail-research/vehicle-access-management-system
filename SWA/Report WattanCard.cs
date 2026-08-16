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
    public partial class Report_WattanCard : Form
    {
        AutoCompleteStringCollection wattanCards = new AutoCompleteStringCollection();
        public Report_WattanCard()
        {
            InitializeComponent();
        }

        private void PopolateWattanCards()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select WattanCard from EntryDps";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                        while (dr.Read())
                        {
                            wattanCards.Add(dr[0].ToString());
                        }

                    }
                    catch (Exception e)
                    {

                        MessageBox.Show(e.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            BindTextBoxWattanCard();
        }
        private void BindTextBoxWattanCard()
        {
            txtWattanCard.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtWattanCard.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtWattanCard.AutoCompleteCustomSource = wattanCards;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSetSWA.EntryDps' table. You can move, or remove it, as needed.
            this.EntryDpsTableAdapter.FillBy3(this.DataSetSWA.EntryDps, txtWattanCard.Text);

            this.reportViewer1.RefreshReport();
        }

        private void Report_WattanCard_FormClosed(object sender, FormClosedEventArgs e)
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

        private void Report_WattanCard_Load(object sender, EventArgs e)
        {
            PopolateWattanCards();
        }
    }
}
