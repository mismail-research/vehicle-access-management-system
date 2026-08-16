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

namespace SWA
{
    public partial class ManageDPs : Form
    {
        AutoCompleteStringCollection names = new AutoCompleteStringCollection();
        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection wattanCards = new AutoCompleteStringCollection();


        public ManageDPs()
        {
            InitializeComponent();
        }

        

        private void PopulateTextFieldsWithAutoCompleteStrings()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select CNIC, Name, WattanCard from AddDps";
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
                                names.Add(rdr["Name"].ToString());
                                cnics.Add(rdr["CNIC"].ToString());
                                wattanCards.Add(rdr["WattanCard"].ToString());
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

        private void ManageDPs_Load(object sender, EventArgs e)
        {
            #region "Old version"
            /*
            btnSearch.Enabled = false;
            pUpdateDelDPs.Enabled = false;
            pSearch.Enabled = true;

            PopulateTextFieldsWithAutoCompleteStrings();
            if (names.Count > 0 && cnics.Count > 0 && wattanCards.Count > 0)
            {
                txtNameP.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtNameP.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtNameP.AutoCompleteCustomSource = names;

                txtCNICP.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtCNICP.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtCNICP.AutoCompleteCustomSource = cnics;

                txtWattanP.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtWattanP.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtWattanP.AutoCompleteCustomSource = wattanCards;
            }
            else
            {
                MessageBox.Show("No record found about DPs, Please first add some DPs", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Hide();
                new NewMainForm().Show();

            }
             * */
            #endregion

        }

        private void ManageDPs_FormClosed(object sender, FormClosedEventArgs e)
        {
            Hide();
            new NewMainForm().Show();
        }

    }
}
