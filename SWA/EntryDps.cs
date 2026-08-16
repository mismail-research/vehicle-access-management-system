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
using System.IO;


namespace SWA
{
    public partial class EntryDps : Form
    {
        AutoCompleteStringCollection names = new AutoCompleteStringCollection();
        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection wattanCards = new AutoCompleteStringCollection();
        public EntryDps()
        {
            InitializeComponent();
            btnSearch.Enabled = false;

            PopulateTextFieldsWithAutoCompleteStrings();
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
                pEntry.Hide();
                pSearch.Hide();
                this.Hide();
                new NewMainForm().Show();                
            }
        }

        private void EntryDps_Load(object sender, EventArgs e)
        {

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

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            btnSearch.Enabled = false;
            string str = txtName.Text;
            if (names.Contains(str))
            {
                int index = names.IndexOf(str);
                txtCNIC.Text = cnics[index];
                txtWattan.Text = wattanCards[index];
                btnSearch.Enabled = true;
            }
            else
            {
                Clear2TextBoxes(txtCNIC, txtWattan);
            }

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
            btnSearch.Enabled = false;
            string str = txtWattan.Text;
            if (wattanCards.Contains(str))
            {
                int index = wattanCards.IndexOf(str);
                txtName.Text = names[index];
                txtCNIC.Text = cnics[index];
                btnSearch.Enabled = true;
            }
            else
            {
                Clear2TextBoxes(txtCNIC, txtName);
            }
        }
        Byte[] data;
        private void PopolateFields()
        {
            txtCNIC1.Text = txtCNIC.Text;
            txtName1.Text = txtName.Text;
            txtWattan1.Text = txtWattan.Text;

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select * from AddDps where CNIC = '" + txtCNIC.Text + "'";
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
                            if (rdr.Read())
                            {
                                
                                txtFather.Text = rdr["Father"].ToString();
                                txtDOB.Text = rdr["DOB"].ToString();
                                cbOccupation.SelectedItem = rdr["Occupation"].ToString();
                                cbVillage.SelectedItem = rdr["Village"].ToString();
                                cbTribe.SelectedItem = rdr["Tribe"].ToString();
                                txtWives.Text = rdr["NoofWives"].ToString();
                                txtSO8.Text = rdr["SonOverEight"].ToString();
                                txtSU8.Text = rdr["SonUnderEight"].ToString();
                                txtDO8.Text = rdr["DaughterOverEight"].ToString();
                                txtDU8.Text = rdr["DaughterUnderEight"].ToString();
                                txtRemarks.Text = rdr["Remarks"].ToString();
                                txtStatus.Text = rdr["Status"].ToString();
                                cbArea.SelectedItem = rdr["Area"].ToString();
                                cbSubTribe.SelectedItem = rdr["SubTribe"].ToString();
                                data = (Byte[])rdr["Path"];

                                // Retrieve image code
                                if (data != null)
                                {
                                    using (System.IO.MemoryStream stream = new System.IO.MemoryStream(data))
                                    {
                                        pbImage.Image = Image.FromStream(stream);
                                    }

                                }
                                else
                                {
                                    MessageBox.Show("Image is not retrieved from database", "Image load fail", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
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

        private void DisableComboBoxes(Control.ControlCollection Controls)
        {
            foreach (Control c in Controls)
            {
                if (c is ComboBox )
                {
                    c.Enabled = false;
                }
                else if (c.HasChildren)
                {
                    DisableComboBoxes(c.Controls);
                }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            
            if (!CheckEntryExists(txtCNIC.Text))
            {
                if (String.IsNullOrEmpty(txtEntry.Text))
                {
                    MessageBox.Show("Enter date and time is not set.\nPlease first set time in", "Enter time required", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    btnEntry.Focus();
                    return;
                }
                
                
                
                using (SqlConnection con = new SqlConnection(connection.con("abc")))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = "usp_AddEntryDps";
                        cmd.CommandType = CommandType.StoredProcedure;

                        


                        SqlParameter[] pars = new SqlParameter[]
                        {
                            new SqlParameter("@Name", txtName.Text),
                            new SqlParameter("@Father", txtFather.Text),
                            new SqlParameter("@CNIC", txtCNIC.Text),
                            new SqlParameter("@WattanCard", txtWattan.Text),
                            new SqlParameter("@Village", cbVillage.SelectedItem.ToString()),
                            new SqlParameter("@Tribe", cbTribe.SelectedItem.ToString()),
                            new SqlParameter("@TimeIn", txtEntry.Text),
                            new SqlParameter("@TimeOut", DateTime.MinValue.ToString()),
                            new SqlParameter("@Date", DateTime.Now.ToString()),
                            new SqlParameter("@PicPath", data)
                        };
                        try
                        {
                            if (con.State != ConnectionState.Open)
                            {
                                con.Open();
                            }
                            cmd.Parameters.AddRange(pars);
                            int num = cmd.ExecuteNonQuery();
                            if (num > 0)
                            {
                                MessageBox.Show("Entry successfully done", "Entry done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();
                                new NewMainForm().Show();
                            }
                            else
                            {
                                MessageBox.Show("Entry not saved, due to unkown reasons.", "Unkown error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        catch (Exception exp)
                        {
                            MessageBox.Show("Sql Exception: " + exp.Message);
                        }
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            pEntry.Visible = true;
            pSearch.Visible = false;
            lblName.Text = txtName.Text;

            PopolateFields();
            DisableTextBoxes(Controls);
            DisableComboBoxes(Controls);
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            txtStatus.Text = "Verified";
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            txtEntry.Text = DateTime.Now.ToString();
        }

        private bool CheckEntryExists(string cnic)
        {
            
            DateTime inDate = DateTime.MinValue;
            DateTime outDate = DateTime.MinValue;
            SqlConnection con1 = new SqlConnection(connection.con("abc"));
            SqlConnection con2 = new SqlConnection(connection.con("abc"));


            string sql = "select TimeIn, TimeOut from EntryDps where CNIC = '" + cnic + "'";
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }
                        SqlDataReader dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            if (dr["TimeIn"].ToString().Length > 0)
                            {
                                inDate = Convert.ToDateTime(dr["TimeIn"].ToString());
                            }
                            else
                            {
                                using (SqlCommand c = new SqlCommand())
                                {
                                    try
                                    {
                                        if (con1.State != ConnectionState.Open)
                                        {
                                            con1.Open();
                                        }
                                        string query = "update EntryDps set TimeIn = '" + DateTime.Now.ToString() + "' where CNIC = '" + cnic + "' AND TimeIn = is null'";
                                        c.CommandText = query;
                                        c.Connection = con1;
                                        c.ExecuteNonQuery();
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show(ex.Message);
                                    }
                                    finally
                                    {
                                        con1.Close();
                                    }
                                }
                            }
                            if (dr["TimeOut"].ToString().Length > 0)
                            {
                                outDate = Convert.ToDateTime(dr["TimeOut"].ToString());

                                //Check if outDate is MinValue, then its mean the exit is happen
                                // of the a person, and that person again trying to enter.
                                //Make it stop
                                if (DateTime.MinValue == outDate)
                                {
                                   DialogResult result = MessageBox.Show(string.Format("CNIC: {0} already has an entry at: {1}\n in database, its exit has made now.",
                                        cnic, inDate.ToString()), "Already entered",
                                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                                   if (result == System.Windows.Forms.DialogResult.OK)
                                   {
                                       using (SqlCommand c1 = new SqlCommand())
                                       {
                                           try
                                           {
                                               if (con2.State != ConnectionState.Open)
                                               {
                                                   con2.Open();
                                               }
                                               string query = "update EntryDps set TimeOut = '" + DateTime.Now.ToString() + "' where CNIC = '" + cnic + "'AND TimeOut = '" + dr["TimeOut"].ToString() + "'";
                                               c1.CommandText = query;
                                               c1.Connection = con2;
                                               c1.ExecuteNonQuery();
                                           }
                                           catch (Exception ex)
                                           {
                                               MessageBox.Show(ex.Message);
                                           }
                                           finally
                                           {
                                               con2.Close();
                                           }
                                       }
                                   }
                                    return true;
                                }
                            }
                            else
                            {
                                MessageBox.Show(string.Format("CNIC: {0} has no information about exit.\nIts entry was made at: {1} make the exit first", cnic, inDate.ToString()), "Error",
                                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return true;
                            }
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            return false;
        }

        private void EntryDps_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            pSearch.Hide();
            pEntry.Hide();
            new NewMainForm().Show();
        }
    }
}
