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
    public partial class NewEntryDps : Form
    {
        public NewEntryDps()
        {
            InitializeComponent();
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

        private void btnEntry_Click(object sender, EventArgs e)
        {
            txtEntry.Text = DateTime.Now.ToString();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            txtStatus.Text = "Verified";
        }
        byte[] data = null;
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
                            new SqlParameter("@WattanCard", txtWattanCard.Text),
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
    }
}
