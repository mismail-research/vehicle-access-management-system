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
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

namespace SWA
{
    public partial class UpdateDeleteDPs : Form
    {
        #region "Autocomplete objects"
        AutoCompleteStringCollection names = new AutoCompleteStringCollection();
        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection wattanCards = new AutoCompleteStringCollection();
        #endregion

        byte[] picData = null;

        public UpdateDeleteDPs()
        {
            InitializeComponent();
        }

        private void UpdateDeleteDPs_Load(object sender, EventArgs e)
        {
            //PopulateTextFieldsWithAutoCompleteStrings();

            //if (names.Count > 0 && cnics.Count > 0 && wattanCards.Count > 0)
            //{
            //    txtNameP.AutoCompleteMode = AutoCompleteMode.Suggest;
            //    txtNameP.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    txtNameP.AutoCompleteCustomSource = names;

            //    txtCNICP.AutoCompleteMode = AutoCompleteMode.Suggest;
            //    txtCNICP.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    txtCNICP.AutoCompleteCustomSource = cnics;

            //    txtWattanP.AutoCompleteMode = AutoCompleteMode.Suggest;
            //    txtWattanP.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    txtWattanP.AutoCompleteCustomSource = wattanCards;
            //}
            //else
            //{
            //    MessageBox.Show("No record found about DPs, Please first add some DPs", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    this.Hide();
            //    new NewMainForm().Show();

            //}
            //panel1.Visible = false;
            //btnSearch.Enabled = false;
            pnlSearch.Visible = false;
            panel1.Visible = true;
            panel1.Parent = null;
            PopolateForm();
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
            string str = txtNameP.Text;
            if (names.Contains(str))
            {
                int index = names.IndexOf(str);
                txtCNICP.Text = cnics[index];
                txtWattanP.Text = wattanCards[index];
                btnSearch.Enabled = true;
            }
            else
            {
                //Clear2TextBoxes(txtCNICP, txtWattanP);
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
            string s = txtCNICP.Text;
            if (cnics.Contains(s))
            {
                int index = cnics.IndexOf(s);
                txtNameP.Text = names[index];
                txtWattanP.Text = wattanCards[index];
                btnSearch.Enabled = true;
            }
            else
            {
                //Clear2TextBoxes(txtNameP, txtWattanP);
            }
        }

        private void txtWattan_TextChanged(object sender, EventArgs e)
        {
            btnSearch.Enabled = false;
            string str = txtWattanP.Text;
            if (wattanCards.Contains(str))
            {
                int index = wattanCards.IndexOf(str);
                txtNameP.Text = names[index];
                txtCNICP.Text = cnics[index];
                btnSearch.Enabled = true;
            }
            else
            {
                //Clear2TextBoxes(txtCNICP, txtNameP);
            }
        }

        //public static byte[] ConvertImageToByteArray(Image imageToConvert)
        //{
        //    using (var ms = new MemoryStream())
        //    {
        //        ImageFormat format;
        //        switch (imageToConvert.)
        //        {
        //            case "image/png":
        //                format = ImageFormat.Png;
        //                break;
        //            case "image/gif":
        //                format = ImageFormat.Gif;
        //                break;
        //            default:
        //                format = ImageFormat.Jpeg;
        //                break;
        //        }

        //        imageToConvert.Save(ms, format);
        //        return ms.ToArray();
        //    }
        //}
        private void PopolateForm()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select * from AddDps where CNIC = '" + SmartSearch.GlobalCNIC + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.SingleRow);
                        if (dr.Read())
                        {
                            txtName.Text = txtNameP.Text;
                            txtCNIC.Text = txtCNICP.Text;
                            txtWattanCard.Text = txtWattanP.Text;
                            txtFather.Text = dr["Father"].ToString();
                            try
                            {
                                if (!String.IsNullOrEmpty(dr["DOB"].ToString()))
                                {
                                    dtpDOB.Value = Convert.ToDateTime(dr["DOB"].ToString());
                                }
                                else
                                {
                                    dtpDOB.Value = DateTime.MinValue;
                                }
                            }
                            catch (Exception dt)
                            {
                                MessageBox.Show(dt.Message + "\nToday date is set", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                dtpDOB.Value = DateTime.Now;

                            }
                            cbOccupation.SelectedItem = dr["Occupation"].ToString();
                            cbVillage.SelectedItem = dr["Village"].ToString();
                            cbTribe.SelectedItem = dr["Tribe"].ToString();
                            txtNoofWives.Text = dr["NoofWives"].ToString();
                            txtSonO8.Text = dr["SonOverEight"].ToString();
                            txtSonUnder8.Text = dr["SonUnderEight"].ToString();
                            txtDaughterOver8.Text = dr["DaughterOverEight"].ToString();
                            txtDaughterUnder8.Text = dr["DaughterUnderEight"].ToString();
                            rtxtRemarks.Text = dr["Remarks"].ToString();
                            txtStatus.Text = dr["Status"].ToString();
                            cbArea.SelectedItem = dr["Area"].ToString();
                            cbSubTribe.SelectedItem = dr["SubTribe"].ToString();
                            picData = (Byte[])dr["Path"];

                            if (picData != null)
                            {
                                using (System.IO.MemoryStream stream = new System.IO.MemoryStream(picData))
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
                    catch (Exception exp)
                    {
                        MessageBox.Show("Sql exception: " + exp.Message);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            pnlSearch.Visible = false;
            PopolateForm();
        }
        private bool UpdateForm()
        {
            bool status = false;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "usp_UpdateDps";
                    cmd.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        if (pbImage.Image != null)
                        {
                            using (System.IO.MemoryStream s = new System.IO.MemoryStream())
                            {
                                pbImage.Image.Save(s, System.Drawing.Imaging.ImageFormat.Jpeg);
                                picData = s.ToArray();
                            }
                           
                        }
                        else
                        {
                            MessageBox.Show("Please select the image file first", "Image is not selected", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                        SqlParameter[] pars = new SqlParameter[]
                        {
                            new SqlParameter("@CNIC", txtCNIC.Text),
                            new SqlParameter("@Name", txtName.Text),
                            new SqlParameter("@Father", txtFather.Text),
                            new SqlParameter("@DOB", dtpDOB.Value.ToString()),
                            new SqlParameter("@WattanCard", txtWattanCard.Text),
                            new SqlParameter("@Village", cbVillage.SelectedItem.ToString()),
                            new SqlParameter("@Tribe", cbTribe.SelectedItem.ToString()),
                            new SqlParameter("@NoofWives", Convert.ToInt32(txtNoofWives.Text)),
                            new SqlParameter("@SonOverEight", Convert.ToInt32(txtSonO8.Text)),
                            new SqlParameter("@SonUnderEight", Convert.ToInt32(txtSonUnder8.Text)),
                            new SqlParameter("@DaughterOverEight", Convert.ToInt32(txtDaughterOver8.Text)),
                            new SqlParameter("@DaughterUnderEight", Convert.ToInt32(txtDaughterUnder8.Text)),
                            new SqlParameter("@Remarks", rtxtRemarks.Text),
                            new SqlParameter("@Status", txtStatus.Text),
                            new SqlParameter("@Area", cbArea.SelectedItem.ToString()),
                            new SqlParameter("@SubTribe", cbSubTribe.SelectedItem.ToString()),
                            new SqlParameter("@Occupation", cbOccupation.SelectedItem.ToString()),
                            new SqlParameter("@Path", picData)
                        };

                        cmd.Parameters.AddRange(pars);
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        int num = cmd.ExecuteNonQuery();
                        if (num > 0)
                        {
                            MessageBox.Show("Record is successfully updated", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            status = true;
                        }
                        else
                        {
                            MessageBox.Show("Record is not updated successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
            }
            return status;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (UpdateForm())
            {
                this.Hide();
                new NewMainForm().Show();
            }
        }

        private bool DeleteForm()
        {
            bool status = false;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "usp_DeleteDps";
                    cmd.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        SqlParameter[] pars = new SqlParameter[]
                        {
                            new SqlParameter("@CNIC", txtCNIC.Text)                            
                        };

                        cmd.Parameters.AddRange(pars);
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        int num = cmd.ExecuteNonQuery();
                        if (num > 0)
                        {
                            MessageBox.Show("Record is deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            status = true;
                        }
                        else
                        {
                            MessageBox.Show("Record is not deleted successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
            }
            return status;
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you really want to delete record?", "Question", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                if (DeleteForm())
                {
                    this.Hide();
                    new NewMainForm().Show();
                }
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.ShowDialog();
                if (!String.IsNullOrEmpty(ofd.FileName))
                {
                    pbImage.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        private void UpdateDeleteDPs_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            new NewMainForm().Show();
        }
    }
}
