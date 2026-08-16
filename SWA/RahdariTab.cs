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
    public partial class RahdariTab : Form
    {

        WebCam webcam1;
        public RahdariTab()
        {
            InitializeComponent();
        }



        private void RahdariNew_Load(object sender, EventArgs e)
        {
            if (webcam1 == null)
            {
                webcam1 = new WebCam();
                webcam1.InitializeWebCam(ref pbCamAddRahdari);
                webcam1.InitializeWebCam(ref pictureBox1);
            }



        }

        private void DisableButtons(Control.ControlCollection CS)
        {
            foreach (Control c in CS)
                if (c is Button)
                    c.Enabled = false;
                else if (c.HasChildren)
                    DisableButtons(c.Controls);
        }

        private void PartiallyDisableGroupBoxInformation()
        {
            DisableDTPs(gbInfo.Controls);
            DisableTextBoxes(gbInfo.Controls);
            DisableButtons(gbInfo.Controls);
            btnCancel.Enabled = true;

        }
        private void DisableDTPs(Control.ControlCollection CS)
        {
            foreach (Control c in CS)
                if (c is DateTimePicker)
                    c.Enabled = false;
                else if (c.HasChildren)
                    DisableDTPs(c.Controls);
        }




        private void dtpDateIn_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtDays_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtDays.Text.Trim()))
            {
                MessageBox.Show("Please enter Days", "Missing field", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtDays.Focus();
            }
            else
            {
                int days = Convert.ToInt32(txtDays.Text.Trim());
                dtpValidUpto.Value = dtpDateIn.Value.AddDays(days);
            }
        }



        private void DisableTextBoxes(Control.ControlCollection CS)
        {
            foreach (Control c in CS)
            {
                if (c is TextBox || c is MaskedTextBox)
                    c.Enabled = false;
                else if (c.HasChildren)
                    DisableTextBoxes(c.Controls);
            }
        }

        private void EnableTextBoxes(Control.ControlCollection CS)
        {
            foreach (Control c in CS)
            {
                if (c is TextBox || c is MaskedTextBox)
                    c.Enabled = true;
                else if (c.HasChildren)
                    EnableTextBoxes(c.Controls);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CloseThisForm();
        }

        private void CloseThisForm()
        {
            Tasks.HideForm(this);
            //gbImageUpload.Enabled = false;
            PartiallyDisableGroupBoxInformation();
            Provider.MainForm.Show();
            Tasks.ClearAllForm(Controls);
        }

        private void RahdariNew_FormClosing(object sender, FormClosingEventArgs e)
        {
            thisMyClosing();
        }

        private bool AddRahdari()
        {
            bool result = false;
            if (string.IsNullOrEmpty(txtCNIC.Text))
            {
                MessageBox.Show("CNIC is not provided", "CNIC", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            //if (pbImageUpload.Image == null)
            //{
            //    MessageBox.Show("Image file is not selected", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    return result;
            //}
            //byte[] picdata = Tasks.GetBytesArrayFromImage(pbImageUpload.Image);
            if (!Tasks.ValidateForm(gbInfo.Controls))
            {
                return result;
            }
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    string cmdText = "usp_AddRahdary";
                    cmd.CommandText = cmdText;
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        SqlParameter[] pars = new SqlParameter[] 
                    {
                        new SqlParameter("@CNIC",               txtCNIC.Text.Trim()),
                        new SqlParameter("@Name",               txtName.Text.Trim()),
                        new SqlParameter("@Father",             txtFather.Text.Trim()),
                        new SqlParameter("@Department",         txtDepartment.Text.Trim()),
                        new SqlParameter("@ProcedingTo",        txtProcedingTo.Text.Trim()),
                        new SqlParameter("@Days",               txtDays.Text.Trim()),
                        new SqlParameter("@DateIn",             dtpDateIn.Value.ToString().Trim()),
                        new SqlParameter("@DateOut",            DateTime.MinValue.ToString().Trim()),
                        new SqlParameter("@ValidUpto",          dtpValidUpto.Value.ToString().Trim()),
                        new SqlParameter("@Address",            txtAddress.Text.Trim()),
                        new SqlParameter("@VisitorPassNo",      txtVisitorPassNo.Text.Trim()),
                        new SqlParameter("@VehicleNo",          txtVehicleNo.Text.Trim()),
                        new SqlParameter("@NoofIndividual",     txtNoOfIndividual.Text.Trim()),
                        new SqlParameter("@Remarks",            txtRemarks.Text.Trim()),
                        new SqlParameter("@Path",               "")
                    };
                        cmd.Parameters.AddRange(pars);
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Successfully added data in database", "Data added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            result = true;
                            return result;
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
            return result;
        }

        private void btnRahdarIN_Click(object sender, EventArgs e)
        {
            if (AddEntryRahdari())
            {
                Tasks.ClearAllForm(Controls);
                btnAddRahdari.Enabled = false;
            }

        }

        private void txtCNIC_Leave(object sender, EventArgs e)
        {
            if (txtCNIC.Text.Length < 15)
            {
                MessageBox.Show("Invalid CNIC", "Invalid CNIC", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCNIC.Focus();
            }
            else if (IsHasEntry(txtCNIC.Text))
            {
                MessageBox.Show(string.Format("CNIC ({0}) already has Rahdari IN. Make its Rahdari OUT first", txtCNIC.Text), txtCNIC.Text, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCNIC.Clear();
            }
        }

        private bool IsHasEntry(string cnic)
        {
            bool result = false;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select CNIC from Rahdari where CNIC = '" + cnic.Trim() + "' and DateOut = '" + DateTime.MinValue.ToString().Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                            result = true;
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
            return result;
        }

        private bool IsHasEntry1(string cnic)
        {
            bool result = false;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select CNIC from EntryRahdari where CNIC = '" + cnic.Trim() + "' and DateOut = '" + DateTime.MinValue.ToString().Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                            result = true;
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
            return result;
        }


        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection names = new AutoCompleteStringCollection();
        AutoCompleteStringCollection fatherNames = new AutoCompleteStringCollection();

        private void AddAutoStrings()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select CNIC, Name, Father from Rahdari";
                string cnic = null;
                string name = null;
                string fatherName = null;
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            name = "Not set";
                            fatherName = "Not set";
                            cnic = "Not set";


                            if (!(dr["CNIC"] == DBNull.Value))
                                cnic = dr["CNIC"].ToString();
                            if (!(dr["Name"] == DBNull.Value))
                                name = dr["Name"].ToString();
                            if (dr["Father"] != DBNull.Value)
                                fatherName = dr["Father"].ToString();

                            names.Add(name);
                            cnics.Add(cnic);
                            fatherNames.Add(fatherName);
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }


            txtCNICSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtCNICSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtCNICSearch.AutoCompleteCustomSource = cnics;

            txtNameSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtNameSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtNameSearch.AutoCompleteCustomSource = names;
        }

        private void txtCNICSearch_TextChanged(object sender, EventArgs e)
        {
            string cnic = txtCNICSearch.Text.Trim();
            if (cnics.Contains(cnic))
            {
                int index = cnics.IndexOf(cnic);
                txtNameSearch.Text = names[index];
                contextMenuStrip.Hide();
                txtFatherSearch.Text = fatherNames[index];
                btnSearch.Enabled = true;
            }
            else
            {
                txtFatherSearch.Clear();
                txtNameSearch.Clear();
                btnSearch.Enabled = false;
            }
        }



        private bool PopolateForm(string cnic)
        {
            bool result = false;

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select * from Rahdari where CNIC = '" + cnic.Trim() + "' and DateOut = '" + DateTime.MinValue.ToString().Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.SingleRow);
                        if (dr.Read())
                        {
                            txtCNIC.Text = dr["CNIC"].ToString();
                            txtName.Text = dr["Name"].ToString();
                            txtFather.Text = dr["Father"].ToString();
                            txtDepartment.Text = dr["Department"].ToString();
                            txtProcedingTo.Text = dr["ProcedingTo"].ToString();
                            txtDays.Text = dr["Days"].ToString();
                            dtpDateIn.Value = Convert.ToDateTime(dr["DateIn"].ToString());
                            dtpValidUpto.Value = Convert.ToDateTime(dr["ValidUpto"].ToString());
                            txtAddress.Text = dr["Address"].ToString();
                            txtVisitorPassNo.Text = dr["VisitorPassNo"].ToString();
                            txtVehicleNo.Text = dr["VehicleNo"].ToString();
                            txtNoOfIndividual.Text = dr["NoofIndividual"].ToString();
                            txtRemarks.Text = dr["Remarks"].ToString();
                            //pbImageUpload.Image = Tasks.GetImageFromBytes((byte[])dr["Path"]);

                            result = true;
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }

            return result;
        }

        private bool PopulateEditMode(string cnic)
        {
            bool result = false;

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select * from Rahdari where CNIC = '" + cnic.Trim() + "' and DateOut = '" + DateTime.MinValue.ToString().Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.SingleRow);
                        if (dr.Read())
                        {
                            RtxtCNIC.Text = dr["CNIC"].ToString();
                            RtxtName.Text = dr["Name"].ToString();
                            RtxtFName.Text = dr["Father"].ToString();
                            RtxtDepartmentName.Text = dr["Department"].ToString();
                            RtxtProceedingTo.Text = dr["ProcedingTo"].ToString();
                            RtxtDays.Text = dr["Days"].ToString();
                            RDateIN.Value = Convert.ToDateTime(dr["DateIn"].ToString());
                            RValidUpto.Value = Convert.ToDateTime(dr["ValidUpto"].ToString());
                            dtpValidUpto1.Value = Convert.ToDateTime(dr["ValidUpto"].ToString());
                            RtxtAddress.Text = dr["Address"].ToString();
                            txtAddress.Text = dr["Address"].ToString();
                            RVisitorPassNum.Text = dr["VisitorPassNo"].ToString();
                            RVehicleNum.Text = dr["VehicleNo"].ToString();
                            RtxtNumInd.Text = dr["NoofIndividual"].ToString();
                            txtRremarks.Text = dr["Remarks"].ToString();
                            pictureBox2.Image = Tasks.GetImageFromBytes((byte[])dr["Path"]);
                            result = true;
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }

            return result;
        }

        private void btnRahdariOUT_Click(object sender, EventArgs e)
        {
            if (RahdariOUT(txtCNIC.Text))
            {
                MessageBox.Show("Rahdari OUT is made successfully", txtCNIC.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Tasks.ClearAllForm(Controls);

            }
            else
            {
                MessageBox.Show("Rahdari OUT is not made, (unknown reason)", txtCNIC.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool RahdariOUT(string cnic)
        {
            bool result = false;

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "update EntryRahdari set DateOut = '" + dtpDateOut.Value.ToString().Trim() + "' where CNIC = '" + cnic.Trim() + "' and DateOut = '" + DateTime.MinValue.ToString().Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            result = true;
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }

            return result;
        }

        private void bntReset_Click(object sender, EventArgs e)
        {
            txtCNICSearch.Clear();

        }

        private void addNewRahdariToolStripMenuItem_Click(object sender, EventArgs e)
        {



        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void rahdariToolStripMenuItem_MouseHover(object sender, EventArgs e)
        {

        }

        private void btnAddRahdari_Click(object sender, EventArgs e)
        {
            if (pbUploadAddRahdari.Image == null)
            {
                MessageBox.Show("Image file is not selected", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (!Tasks.ValidateForm(pnlAddRahdari.Controls))
            {
                return;
            }

            if (!ValidateCNIC())
            {
                MessageBox.Show("CNIC is not in correct format", "Format errot", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCNIC.Focus();
                return;
            }

            byte[] picdata = Tasks.GetBytesArrayFromImage(pbUploadAddRahdari.Image);
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    string cmdText = "usp_AddRahdary";
                    cmd.CommandText = cmdText;
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        SqlParameter[] pars = new SqlParameter[] 
                    {
                        new SqlParameter("@CNIC",               txtCNIC.Text.Trim()),
                        new SqlParameter("@Name",               txtName.Text.Trim()),
                        new SqlParameter("@Father",             txtFather.Text.Trim()),
                        new SqlParameter("@Department",         txtDepartment.Text.Trim()),
                        new SqlParameter("@ProcedingTo",        txtProcedingTo.Text.Trim()),
                        new SqlParameter("@Days",               txtDays.Text.Trim()),
                        new SqlParameter("@DateIn",             dtpDateIn.Value.ToString().Trim()),
                        new SqlParameter("@DateOut",            DateTime.MinValue.ToString().Trim()),
                        new SqlParameter("@ValidUpto",          dtpValidUpto.Value.ToString().Trim()),
                        new SqlParameter("@Address",            txtAddress.Text.Trim()),
                        new SqlParameter("@VisitorPassNo",      txtVisitorPassNo.Text.Trim()),
                        new SqlParameter("@VehicleNo",          txtVehicleNo.Text.Trim()),
                        new SqlParameter("@NoofIndividual",     txtNoOfIndividual.Text.Trim()),
                        new SqlParameter("@Remarks",            txtRemarks.Text.Trim()),
                        new SqlParameter("@Path",               picdata)
                    };
                        cmd.Parameters.AddRange(pars);
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Successfully added data in database", "Data added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Tasks.ClearTxtBoxes(pnlAddRahdari.Controls);
                            txtCNIC.Clear();
                            pbUploadAddRahdari.Image = null;
                        }
                        else
                        {
                            MessageBox.Show("Record is not added successfully");
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }

        }

        private void btnUpdateRahdari_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == null)
            {
                MessageBox.Show("Image file is not selected", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //if (!Tasks.ValidateForm(pnlAddRahdari.Controls))
            //{
            //    return;
            //}

            if (!ValidateCNICUpdate())
            {
                MessageBox.Show("CNIC is not in correct format", "Format errot", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCNIC.Focus();
                return;
            }

            byte[] picdata = Tasks.GetBytesArrayFromImage(pictureBox2.Image);
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    string cmdText = "usp_UpdateRahdary";
                    cmd.CommandText = cmdText;
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        SqlParameter[] pars = new SqlParameter[] 
                    {
                        new SqlParameter("@CNIC",               RtxtCNIC.Text.Trim()),
                        new SqlParameter("@Name",               RtxtName.Text.Trim()),
                        new SqlParameter("@Father",             RtxtFName.Text.Trim()),
                        new SqlParameter("@Department",         RtxtDepartmentName.Text.Trim()),
                        new SqlParameter("@ProcedingTo",        RtxtProceedingTo.Text.Trim()),
                        new SqlParameter("@Days",               RtxtDays.Text.Trim()),
                        new SqlParameter("@DateIn",             RDateIN.Value.ToString().Trim()),
                        new SqlParameter("@DateOut",            DateTime.MinValue.ToString().Trim()),
                        new SqlParameter("@ValidUpto",          RValidUpto.Value.ToString().Trim()),
                        new SqlParameter("@Address",            RtxtAddress.Text.Trim()),
                        new SqlParameter("@VisitorPassNo",      RVisitorPassNum.Text.Trim()),
                        new SqlParameter("@VehicleNo",          RVehicleNum.Text.Trim()),
                        new SqlParameter("@NoofIndividual",     RtxtNumInd.Text.Trim()),
                        new SqlParameter("@Remarks",            txtRremarks.Text.Trim()),
                        new SqlParameter("@Path",               picdata)
                    };
                        cmd.Parameters.AddRange(pars);
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Successfully added data in database", "Data added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Tasks.ClearTxtBoxes(pnlAddRahdari.Controls);
                            txtCNIC.Clear();
                            pbUploadAddRahdari.Image = null;
                        }
                        else
                        {
                            MessageBox.Show("Record is not added successfully");
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }

        private void btnUploadAddRahdari_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fileChooser = new OpenFileDialog())
            {
                fileChooser.ShowDialog();
                if (!String.IsNullOrEmpty(fileChooser.FileName))
                {
                    pbUploadAddRahdari.Image = Image.FromFile(fileChooser.FileName);
                }
            }
        }

        private void btnUploadEditRahdari_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fileChooser = new OpenFileDialog())
            {
                fileChooser.ShowDialog();
                if (!String.IsNullOrEmpty(fileChooser.FileName))
                {
                    pictureBox2.Image = Image.FromFile(fileChooser.FileName);
                }
            }
        }
        private bool IsRahdariHasEntry(string cnic)
        {
            bool result = false;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select CNIC from Rahdari where CNIC = '" + cnic.Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                            result = true;
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
            return result;
        }

        private void txtCNIC_Leave_1(object sender, EventArgs e)
        {
            if (ValidateCNIC())
            {
                if (IsRahdariHasEntry(txtCNIC.Text))
                {
                    MessageBox.Show(string.Format("{0} has already an entry. You can't add duplicate persons", txtCNIC.Text), "Duplicate error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCNIC.Focus();
                    return;
                }

            }
            else
            {
                MessageBox.Show("CNIC is not in correct format", "Format errot", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCNIC.Focus();
            }

        }

        private bool ValidateCNIC()
        {
            string[] tokens = txtCNIC.Text.Split('-');
            if (tokens[0].Trim().Length != 5)
            {
                return false;
            }
            else if (tokens[1].Trim().Length != 7)
            {
                return false;
            }
            else if (tokens[2].Trim().Length != 1)
            {
                return false;
            }
            return true;
        }

        private bool ValidateCNICUpdate()
        {
            string[] tokens = RtxtCNIC.Text.Split('-');
            if (tokens[0].Trim().Length != 5)
            {
                return false;
            }
            else if (tokens[1].Trim().Length != 7)
            {
                return false;
            }
            else if (tokens[2].Trim().Length != 1)
            {
                return false;
            }
            return true;
        }

        private void rahdariINToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnInOut_MouseHover(object sender, EventArgs e)
        {

        }


        private void bntReset_Click_1(object sender, EventArgs e)
        {
            txtCNIC.Clear();
        }

        private bool AddEntryRahdari()
        {
            bool result = false;

            foreach (Control c in gbRahdariInOut.Controls)
            {
                if (c is TextBox && (String.IsNullOrEmpty(((TextBox)c).Text)))
                {
                    MessageBox.Show("Text box field is empty", "Empty field", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    c.Focus();
                    return false;
                }

            }

            if (IsHasEntry1(stxtCNIC.Text.Trim()))
            {
                MessageBox.Show(string.Format("CNIC ({0}) already has Rahdari IN. Make its Rahdari OUT first", stxtCNIC.Text), stxtCNIC.Text, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "usp_AddEntryRahdari";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        SqlParameter[] pars = new SqlParameter[] 
                        {
                            new SqlParameter("@PassNo",             stxtVisitorPassNo.Text.Trim()),
                            new SqlParameter("@CNIC",               stxtCNIC.Text.Trim()),
                            new SqlParameter("@Name",               stxtName.Text.Trim()),
                            new SqlParameter("@Father",             stxtFather.Text.Trim()),
                            new SqlParameter("@Department",         stxtDepartment.Text.Trim()),
                            new SqlParameter("@ProcedingTo",        stxtProcedingTo.Text.Trim()),
                            new SqlParameter("@Days",               stxtDays.Text.Trim()),
                            new SqlParameter("@DateIn",             sdtpDateIn.Value.ToString().Trim()),
                            new SqlParameter("@DateOut",            DateTime.MinValue.ToString().Trim())
                        };

                        cmd.Parameters.AddRange(pars);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Entry in Rahdari is made successfully", "Entry made", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            result = true;
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Entry is not made", "Unknown reason", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                    }
                    catch (Exception e)
                    {

                        MessageBox.Show(e.Message);
                        return false;
                    }
                }
            }

            return result;
        }


        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            if (LoadEntry(txtCNICSearch.Text))
            {
                PopulateEditMode(txtCNICSearch.Text);
            }
            else
            {
            }
        }

        private bool LoadEntry(string cnic)
        {
            bool result = false;
            String query = String.Empty;

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                //string query = "select * from Rahdari where CNIC = '" + cnic.Trim() + "'";
                if (IsHasEntry1(cnic))
                {
                    query = "select * from EntryRahdari where CNIC = '" + cnic.Trim() + "' and DateOut = '" + DateTime.MinValue.ToString().Trim() + "'";
                }
                else
                {
                    query = "select * from Rahdari where CNIC = '" + cnic.Trim() + "'";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.SingleRow);
                        if (dr.Read())
                        {
                            stxtCNIC.Text = dr["CNIC"].ToString();
                            stxtName.Text = dr["Name"].ToString();
                            stxtFather.Text = dr["Father"].ToString();
                            stxtDepartment.Text = dr["Department"].ToString();
                            stxtProcedingTo.Text = dr["ProcedingTo"].ToString();
                            stxtDays.Text = dr["Days"].ToString();
                            sdtpDateIn.Value = Convert.ToDateTime(dr["DateIn"].ToString());
                            //= dr["Address"].ToString();
                            stxtVisitorPassNo.Text = dr["PassNo"].ToString();
                            //pictureBox2.Image = Tasks.GetImageFromBytes((byte[])dr["Path"]);

                            result = true;
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }

            return result;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (AddEntryRahdari())
            {
            }
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            if (IsHasEntry1(stxtCNIC.Text.Trim()))
            {
                if (RahdariOUT(stxtCNIC.Text))
                {
                    MessageBox.Show("Rahdari out is made successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("The person don't have Rahdari IN", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            thisMyClosing();
        }

        private void thisMyClosing()
        {
            Tasks.ClearAllForm(Controls);

            webcam1.Stop();

            this.Hide();
            Provider.MainForm.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            thisMyClosing();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            thisMyClosing();
        }

        private void pbCamAddRahdari_Click(object sender, EventArgs e)
        {
            webcam1.Start();
        }
        private void picturebox1_Click(object sender, EventArgs e)
        {
            webcam1.Start();
        }

        private void btnCaptureAddRahdari_Click(object sender, EventArgs e)
        {
            pbUploadAddRahdari.Image = pbCamAddRahdari.Image;
        }
        private void btnCaptureEditRahdari_Click(object sender, EventArgs e)
        {
            pictureBox2.Image = pictureBox1.Image;
        }
        private void pbCamAddRahdari_Click_1(object sender, EventArgs e)
        {

        }

        private void pbCamAddRahdari_Click_2(object sender, EventArgs e)
        {
            webcam1.Start();
        }

        private void txtDays_TextChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtDays.Text))
            {
                int num = Int32.Parse(txtDays.Text.Trim());
                dtpValidUpto.Value = dtpDateIn.Value.AddDays(num);
            }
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
                //MessageBox.Show(e.KeyChar.ToString() + ": is not allowed in this text box", "Invalid character", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void dtpDateIn_ValueChanged_1(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtDays.Text))
            {
                int num = Int32.Parse(txtDays.Text.Trim());
                dtpValidUpto.Value = dtpDateIn.Value.AddDays(num);
            }
        }

        private void stxtDays_TextChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(stxtDays.Text))
            {
                int num = Int32.Parse(stxtDays.Text.Trim());
                dtpValidUpto1.Value = sdtpDateIn.Value.AddDays(num);
            }
        }

        private void sdtpDateIn_ValueChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(stxtDays.Text))
            {
                int num = Int32.Parse(stxtDays.Text.Trim());
                dtpValidUpto1.Value = sdtpDateIn.Value.AddDays(num);
            }
        }

        private void tabControlRahdari_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabControl control = sender as TabControl;
            if (control.SelectedIndex == 1)
            {
                AddAutoStrings();
            }
            else
            {
                Tasks.ClearTxtBoxes(tabPageRahdarInOut.Controls);
                txtCNIC.Clear();
            }
        }

        private void txtNameSearch_TextChanged(object sender, EventArgs e)
        {
            string name = txtNameSearch.Text;
            if (names.Contains(name))
            {
                contextMenuStrip.Items.Clear();
                AddCNICToContextMenuStrip(name);
                if (contextMenuStrip.Items.Count > 1)
                {
                    contextMenuStrip.Show(this, new Point(txtNameSearch.Size.Width + txtNameSearch.Location.X, txtNameSearch.Location.Y + txtNameSearch.Size.Height));
                }
                else
                {
                    int index = names.IndexOf(name);
                    txtCNICSearch.Text = cnics[index];
                }
            }
        }

        private void AddCNICToContextMenuStrip(string name)
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select CNIC from Rahdari where Name = '" + name.Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        contextMenuStrip.Items.Add(dr[0].ToString());
                    }
                }
            }
        }

        private void contextMenuStrip_Opening(object sender, CancelEventArgs e)
        {

        }

        private void contextMenuStrip_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            txtCNICSearch.Text = e.ClickedItem.Text.Trim();
        }

    }
}
