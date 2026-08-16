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
using System.IO.MemoryMappedFiles;


namespace SWA
{
    public partial class UpdateDeleteEntryExit : Form
    {
        byte[] picData = null;
        WebCam webcam = null;
        String refrenceCNIC = String.Empty;
        #region "Code for Search Dps group box"

        AutoCompleteStringCollection names = new AutoCompleteStringCollection();
        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection wattanCards = new AutoCompleteStringCollection();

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
            string s = cnicTxt.Text;
            if (cnics.Contains(s))
            {
                int index = cnics.IndexOf(s);
                nameTxt.Text = names[index];
                conMenuStrip.Hide();
                wattanTxt.Text = wattanCards[index];
                btnSearch.Enabled = true;
            }
            else
            {
                Clear2TextBoxes(nameTxt, wattanTxt);
            }
        }

        private void Clear2TextBoxes(TextBox one, TextBox two)
        {
            one.Clear();
            two.Clear();
        }

        #endregion
        public UpdateDeleteEntryExit()
        {
            InitializeComponent();
            cnicTxt.Focus();
        }

        private void UpdateDeleteEntryExit_Load(object sender, EventArgs e)
        {

            PopulateTextFieldsWithAutoCompleteStrings();
            nameTxt.AutoCompleteMode = AutoCompleteMode.Suggest;
            nameTxt.AutoCompleteSource = AutoCompleteSource.CustomSource;
            nameTxt.AutoCompleteCustomSource = names;

            cnicTxt.AutoCompleteMode = AutoCompleteMode.Suggest;
            cnicTxt.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cnicTxt.AutoCompleteCustomSource = cnics;

            wattanTxt.AutoCompleteMode = AutoCompleteMode.Suggest;
            wattanTxt.AutoCompleteSource = AutoCompleteSource.CustomSource;
            wattanTxt.AutoCompleteCustomSource = wattanCards;
            Tasks.DisableButtons(this.Controls);
            cnicTxt.Focus();

            try
            {
                webcam = new WebCam();
                webcam.InitializeWebCam(ref pictureBox1);
                //webcam.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void PopolateForm()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select * from AddDps where CNIC = '" + cnicTxt.Text + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.SingleRow);
                        if (dr.Read())
                        {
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
                            txtCNIC.Text = dr["CNIC"].ToString();
                            refrenceCNIC = dr["CNIC"].ToString();
                            txtName.Text = dr["Name"].ToString();
                            txtFather.Text = dr["Father"].ToString();
                            txtWattanCard.Text = dr["WattanCard"].ToString().Trim();
                            cbOccupation.SelectedItem = dr["Occupation"].ToString().Trim();
                            cbVillage.SelectedItem = dr["Village"].ToString().Trim();
                            cbSecurityStatus.SelectedItem = dr["SecurityStatus"].ToString().Trim();
                            cbTribe.SelectedItem = dr["Tribe"].ToString().Trim();
                            txtNoofWives.Text = dr["NoofWives"].ToString();
                            txtSonO8.Text = dr["SonOverEight"].ToString();
                            txtSonUnder8.Text = dr["SonUnderEight"].ToString();
                            txtDaughterOver8.Text = dr["DaughterOverEight"].ToString();
                            txtDaughterUnder8.Text = dr["DaughterUnderEight"].ToString();
                            rtxtRemarks.Text = dr["Remarks"].ToString();
                            cbStatus.SelectedItem = dr["Status"].ToString().Trim();
                            cbArea.SelectedItem = dr["Area"].ToString().Trim();
                            cbSubTribe.SelectedItem = dr["SubTribe"].ToString();
                            picData = (Byte[])dr["Path"];


                            if (picData != null)
                            {
                                pbImage.Image = Tasks.GetImageFromBytes(picData);
                                if (picData == null)
                                    return;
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Tasks.ValidateForm(Controls))
            {
                if (UpdateForm())
                {
                    MessageBox.Show("Record is successfully updated", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //Tasks.ClearAllForm(Controls);
                    dtpDOB.Value = DateTime.Now;

                }
                else
                {
                    MessageBox.Show("Record is not updated successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
                            picData = Tasks.GetBytesArrayFromImage(pbImage.Image);
                            if (picData == null)
                                return false;
                        }
                        else
                        {
                            MessageBox.Show("Please select the image file first", "Image is not selected", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                        SqlParameter[] pars = new SqlParameter[]
                        {
                            new SqlParameter("@CNIC", txtCNIC.Text),
                            new SqlParameter("@RefCNIC", refrenceCNIC),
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
                            new SqlParameter("@Status", cbStatus.SelectedItem.ToString()),
                            new SqlParameter("@SecurityStatus", cbSecurityStatus.SelectedItem.ToString()),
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
                            status = true;
                        }
                        else
                        {
                            return false;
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
            if (!String.IsNullOrEmpty(txtCNIC.Text))
            {
                DialogResult result = MessageBox.Show("Do you really want to delete", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == System.Windows.Forms.DialogResult.Yes)
                {
                    if (DeleteForm())
                    {
                        MessageBox.Show("Record is deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Tasks.ClearAllForm(Controls);
                        pbImage.Image = null;
                        dtpDOB.Value = DateTime.Now;
                    }
                    else
                    {
                        MessageBox.Show("Record is not deleted successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("CNIC is not provided", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Tasks.ClearAllForm(Controls);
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
                            new SqlParameter("@CNIC", SmartSearch.GlobalCNIC)                            
                        };

                        cmd.Parameters.AddRange(pars);
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        int num = cmd.ExecuteNonQuery();
                        if (num > 0)
                        {
                            status = true;
                        }
                        else
                        {
                            return false;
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

        private void CheckEntryExists(string cnic)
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

                            }

                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            if (Tasks.ValidateForm(Controls))
            {
                CheckEntryExists(txtCNIC.Text);


                using (SqlConnection con = new SqlConnection(connection.con("abc")))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = "usp_AddEntryDps";
                        cmd.CommandType = CommandType.StoredProcedure;


                        try
                        {
                            SqlParameter[] pars = new SqlParameter[]
                        {
                            new SqlParameter("@Name", txtName.Text),
                            new SqlParameter("@Father", txtFather.Text),
                            new SqlParameter("@CNIC", txtCNIC.Text),
                            new SqlParameter("@WattanCard", txtWattanCard.Text),
                            new SqlParameter("@Village", cbVillage.SelectedItem.ToString()),
                            new SqlParameter("@Tribe", cbTribe.SelectedItem.ToString()),
                            new SqlParameter("@SecurityStatus", cbSecurityStatus.SelectedItem.ToString()),
                            new SqlParameter("@TimeIn", DateTime.Now.ToString()),
                            new SqlParameter("@TimeOut", DateTime.MinValue.ToString()),
                            new SqlParameter("@Date", DateTime.Now.ToShortDateString().Trim()),
                            new SqlParameter("@PicPath", picData)
                        };
                            if (con.State != ConnectionState.Open)
                            {
                                con.Open();
                            }
                            cmd.Parameters.AddRange(pars);
                            int num = cmd.ExecuteNonQuery();
                            if (num > 0)
                            {
                                MessageBox.Show("Entry successfully done", "Entry done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                //Tasks.ClearAllForm(Controls);
                                return;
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
                            return;
                        }
                    }


                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (Tasks.ValidateForm(Controls))
            {
                if (IsHasEntry())
                {
                    using (SqlConnection con = new SqlConnection(connection.con("abc")))
                    {
                        string minDate = DateTime.MinValue.ToString();
                        string sql = "update EntryDps set TimeOut ='" + DateTime.Now.ToString() + "' where TimeOut = '" + minDate + "' AND CNIC = '" + txtCNIC.Text + "'";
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
                                    //Tasks.ClearAllForm(Controls);
                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("Could not make the exit entry due to unknown reason", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                                return;
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show(string.Format("DPs: {0} doesn't have ENTRY, Please make his/her entry first", txtCNIC.Text), "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }
        }
        private bool IsHasEntry()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select CNIC from EntryDps where CNIC = '" + txtCNIC.Text + "' AND TimeOut = '" + DateTime.MinValue.ToString() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                        return true;
                    else
                        return false;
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Tasks.HideForm(this);
            webcam.Stop();
            pbImage.Image = null;
            Provider.MainForm.Show();
        }

        private void UpdateDeleteEntryExit_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            Provider.MainForm.Show();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PopolateForm();
            btnUpdate.Enabled = true;
            btnDel.Enabled = true;
            btnCancel.Enabled = true;
            btnEntry.Enabled = true;
            btnExit.Enabled = true;
            btnBrowse.Enabled = true;
            btnReset.Enabled = true;
            btnCapture.Enabled = true;

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            nameTxt.Clear();
            cnicTxt.Clear();
            wattanTxt.Clear();
            Tasks.ClearAllForm(Controls);
            pbImage.Image = null;
            Tasks.DisableButtons(Controls);
        }

        private void UpdateDeleteEntryExit_FormClosing(object sender, FormClosingEventArgs e)
        {
            Tasks.HideForm(this);
            pbImage.Image = null;
            webcam.Stop();
            Provider.MainForm.Show();
        }

        private void generic_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar) || e.KeyChar == (Char)Keys.Back)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
                MessageBox.Show(e.KeyChar.ToString() + ": is not allowed in this text box", "Invalid character", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            webcam.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            webcam.Stop();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            webcam.Continue();
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            pbImage.Image = pictureBox1.Image;
        }

        private void cbSecurity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSecurityStatus.SelectedItem != null)
            {
                string str = cbSecurityStatus.SelectedItem.ToString();
                switch (str)
                {
                    case "Red":
                        lblSecurity.BackColor = Color.Red;
                        break;
                    case "Green":
                        lblSecurity.BackColor = Color.Green;
                        break;
                    case "Blue":
                        lblSecurity.BackColor = Color.Blue;
                        break;
                    case "Yellow":
                        lblSecurity.BackColor = Color.Yellow;
                        break;
                    case "Black":
                        lblSecurity.BackColor = Color.Black;
                        break;
                    case "Gray":
                        lblSecurity.BackColor = Color.Gray;
                        break;
                    default:
                        lblSecurity.BackColor = Color.White;
                        break;
                }
            }
            else
            {
                lblSecurity.BackColor = Color.White;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            webcam.Start();
        }

        private void nameTxt_TextChanged(object sender, EventArgs e)
        {
            string text = nameTxt.Text.Trim();
            if (names.Contains(text))
            {
                conMenuStrip.Items.Clear();
                PoplateListView(text);
                if (conMenuStrip.Items.Count > 1)
                {
                    conMenuStrip.Show(nameTxt, nameTxt.Location, ToolStripDropDownDirection.AboveRight);
                }
                else
                {
                    int index = names.IndexOf(text);
                    cnicTxt.Text = cnics[index];
                }
            }
        }

        private void PoplateListView(string text)
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select CNIC from AddDps where Name = '" + text.Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        conMenuStrip.Items.Add(dr[0].ToString());
                    }
                }
            }
        }

        private void lstBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void conMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            cnicTxt.Text = e.ClickedItem.Text.Trim();
        }

    }
}
