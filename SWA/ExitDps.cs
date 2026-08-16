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
    public partial class ExitDps : Form
    {
        AutoCompleteStringCollection names = new AutoCompleteStringCollection();
        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection wattanCards = new AutoCompleteStringCollection();
        public ExitDps()
        {
            InitializeComponent();
            ProcessAutoCompleteStringCollections();

            txtCNIC.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtName.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtWattan.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtCNIC.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtCNIC.AutoCompleteCustomSource = cnics;

            txtName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtName.AutoCompleteCustomSource = names;

            txtWattan.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtWattan.AutoCompleteCustomSource = wattanCards;

            btnSearch.Enabled = false;

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }
        private void Clear2TextBoxes(TextBox one, TextBox two)
        {
            one.Clear();
            two.Clear();
        }
        private void txtCNIC_TextChanged(object sender, EventArgs e)
        {
            btnSearch.Enabled = false;
            string s = txtCNIC.Text;
            if (cnics.Contains(s))
            {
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

        private void txtWattan_TextChanged(object sender, EventArgs e)
        {

        }
        private void ProcessAutoCompleteStringCollections()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string minDate = DateTime.MinValue.ToString();
                string sql = "select Name, WattanCard, CNIC from EntryDps where TimeOut = '" + minDate + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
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
                        else
                        {
                            string msg = "Sorry, there is no record which has an entry state. All records has exit state";
                            MessageBox.Show(msg, "No Entry", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            pSearch.Hide();
                            pEntry.Hide();
                            this.Hide();
                            new NewMainForm().Show();
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }


                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            pSearch.Visible = false;
            pEntry.Visible = true;

            DisableTextBoxes(pEntry.Controls);
            txtCNIC1.Text = txtCNIC.Text;
            txtName1.Text = txtName.Text;
            txtWattan1.Text = txtWattan.Text;

            LoadFieldsInForm();
        }

        private void LoadFieldsInForm()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string minDate = DateTime.MinValue.ToString();
                string sql = "select * from EntryDps where TimeOut = '" + minDate + "' AND CNIC = '" + txtCNIC.Text + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }
                        SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);
                        if (rdr.HasRows)
                        {
                            Byte[] picData = null;
                            if (rdr.Read())
                            {
                                txtFather.Text = rdr["Father"].ToString();
                                txtVillage.Text = rdr["Village"].ToString();
                                txtTribe.Text = rdr["Tribe"].ToString();
                                txtTimeIn.Text = rdr["TimeIn"].ToString();
                                picData = (Byte[])rdr["PicPath"];

                                if (picData != null)
                                {
                                    using (System.IO.MemoryStream m = new System.IO.MemoryStream(picData))
                                    {
                                        pbImage.Image = Image.FromStream(m);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Sorry, picture of the user could not be read", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        else
                        {
                            string msg = "Sorry, there is no record which has an entry state. All records has exit state";
                            MessageBox.Show(msg, "No Entry", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            pSearch.Hide();
                            this.Hide();
                            new NewMainForm().Show();
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }


                }
            }
        }
        private void DisableTextBoxes(Control.ControlCollection Controls)
        {
            foreach (Control c in Controls)
            {
                if (c is TextBox)
                {
                    c.Enabled = false;
                }
                else if (c.HasChildren)
                {
                    DisableTextBoxes(c.Controls);
                }
            }
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            txtExit.Text = DateTime.Now.ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtExit.Text))
            {
                MessageBox.Show("Please first set exit time and date first", "Exit date not set", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string minDate = DateTime.MinValue.ToString();
                string sql = "update EntryDps set TimeOut ='" + txtExit.Text + "' where TimeOut = '" + minDate + "' AND CNIC = '" + txtCNIC.Text + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }
                        int num = cmd.ExecuteNonQuery();
                        if (num > 0)
                        {
                            MessageBox.Show("Successfully made the exit entry of the DP(" + txtCNIC.Text + ")", "Exit success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            pSearch.Hide();
                            new NewMainForm().Show();
                        }
                        else
                        {
                            MessageBox.Show("Could not make the exit entry due to unknown reason", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }

        private void ExitDps_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            
            new NewMainForm().Show();
        }
    }
}
