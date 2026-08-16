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
    public partial class SmartSearch : Form
    {
        public static string GlobalCNIC { get; set; }

        AutoCompleteStringCollection names = new AutoCompleteStringCollection();
        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection wattanCards = new AutoCompleteStringCollection();
        
        public SmartSearch()
        {
            InitializeComponent();
        }
        
        private void SmartSearch_Load(object sender, EventArgs e)
        {
            PopulateTextFieldsWithAutoCompleteStrings();
            btnSearch.Enabled = false;
            if (names.Count > 0 && cnics.Count > 0 && wattanCards.Count > 0)
            {
                txtName.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtName.AutoCompleteCustomSource = names;

                txtCNIC.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtCNIC.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtCNIC.AutoCompleteCustomSource = cnics;

                txtWattan.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtWattan.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtWattan.AutoCompleteCustomSource = wattanCards;
            }
            else
            {
                MessageBox.Show("No record found about DPs, Please first add some DPs", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                pnlSearch.Hide();
                this.Hide();
                new NewMainForm().Show();
            }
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

        private void txtCNIC_TextChanged(object sender, EventArgs e)
        {
            btnSearch.Enabled = false;
            string s = txtCNIC.Text;
            if (cnics.Contains(s))
            {
                GlobalCNIC = s;
                int index = cnics.IndexOf(s);
                txtName.Text = names[index];
                txtWattan.Text = wattanCards[index];
                btnSearch.Enabled = true;
            }
            else
            {
                Clear2TextBoxes(txtName, txtWattan);
            }
        }

        private void Clear2TextBoxes(TextBox one, TextBox two)
        {
            one.Clear();
            two.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.Dispose();
            Provider.UpdateDeleteEntryExit.Show();
        }

        private void SmartSearch_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            Provider.MainForm.Show();
        }
    }
}
