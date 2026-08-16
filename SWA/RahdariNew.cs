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
    public partial class RahdariNew : Form
    {
        WebCam webcam;
        public RahdariNew()
        {
            InitializeComponent();
        }

        private void pbImageCam_Click(object sender, EventArgs e)
        {
            webcam.Start();
        }

        private void RahdariNew_Load(object sender, EventArgs e)
        {
            webcam = new WebCam();
            webcam.InitializeWebCam(ref pbImageCam);
            PartiallyDisableGroupBoxInformation();
            gbImageUpload.Enabled = false;
            gbImageCam.Enabled = false;
            gbSearch.Enabled = false;
            cbRahdarInOut.Enabled = true;
            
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

        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (pbImageCam.Image != null)
            {
                pbImageUpload.Image = pbImageCam.Image;
            }
            else
            {
                MessageBox.Show("Image from cam is not captured", "No image", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fileChooser = new OpenFileDialog())
            {
                string filename = null;
                fileChooser.ShowDialog();
                filename = fileChooser.FileName;
                if (!String.IsNullOrEmpty(filename))
                {
                    pbImageUpload.Image = Image.FromFile(filename);
                }
                else
                {
                    MessageBox.Show("Select an image file", "File not selected", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
        }

        private void dtpDateIn_ValueChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtDays.Text.Trim()))
            {
                int days = Convert.ToInt32(txtDays.Text.Trim());
                dtpValidUpto.Value = dtpDateIn.Value.AddDays(days);

                //MessageBox.Show(string.Format("Added {0} days in Valid Date field", days), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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

        private void cbRahdarInOut_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRahdarInOut.SelectedIndex != -1)
            {
                string choice = cbRahdarInOut.SelectedItem.ToString().Trim();
                if (choice.Equals("Rahdari IN"))
                {
                    btnRahdarIN.Enabled = true;
                    dtpExitDate.Enabled = false;
                    btnRahdariOUT.Enabled = false;
                    EnableTextBoxes(gbInfo.Controls);
                    dtpDateIn.Enabled = true;
                    gbSearch.Enabled = false;
                    gbImageCam.Enabled = true;
                    gbImageUpload.Enabled = true;
                    
                }
                else
                {
                    PartiallyDisableGroupBoxInformation();
                    gbImageUpload.Enabled = false;
                    gbImageCam.Enabled = false;
                    gbSearch.Enabled = true;
                    DisableTextBoxes(gbInfo.Controls);
                    dtpExitDate.Value = DateTime.Now;
                    //cnics.Clear();
                    AddAutoStrings();
                }
            }
            else
            {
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
            gbImageCam.Enabled = false;
            gbImageUpload.Enabled = false;
            PartiallyDisableGroupBoxInformation();
            Provider.MainForm.Show();
            Tasks.ClearAllForm(Controls);
        }

        private void RahdariNew_FormClosing(object sender, FormClosingEventArgs e)
        {
            CloseThisForm();
        }

        private bool AddRahdari()
        {
            bool result = false;
            if (string.IsNullOrEmpty(txtCNIC.Text))
            {
                MessageBox.Show("CNIC is not provided", "CNIC", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            if (pbImageUpload.Image == null)
            {
                MessageBox.Show("Image file is not selected", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return result;
            }
            byte[] picdata = Tasks.GetBytesArrayFromImage(pbImageUpload.Image);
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
                        new SqlParameter("@Path",               picdata)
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
            if (AddRahdari())
            {
                Tasks.ClearAllForm(Controls);
                btnRahdarIN.Enabled = false;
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

        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection names = new AutoCompleteStringCollection();
        AutoCompleteStringCollection fatherNames = new AutoCompleteStringCollection();

        private void AddAutoStrings()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select CNIC, Name, Father from Rahdari where DateOut = '" + DateTime.MinValue.ToString().Trim() + "'";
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
        }

        private void txtCNICSearch_TextChanged(object sender, EventArgs e)
        {
            string cnic = txtCNICSearch.Text.Trim();
            if (cnics.Contains(cnic))
            {
                int index = cnics.IndexOf(cnic);
                txtNameSearch.Text = names[index];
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            cbRahdarInOut.SelectedIndex = -1;
            if (PopolateForm(txtCNICSearch.Text))
            {
                MessageBox.Show("Successfully uploaded data", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCNICSearch.Clear();
                gbSearch.Enabled = false;
                dtpExitDate.Enabled = true;
                btnRahdariOUT.Enabled = true;
            }
            else
            {
                MessageBox.Show(string.Format("Data of CNIC ({0}) is not loaded successfully", txtCNICSearch.Text), txtCNICSearch.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                            pbImageUpload.Image = Tasks.GetImageFromBytes((byte[])dr["Path"]);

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
                btnRahdariOUT.Enabled = false;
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
                string query = "update Rahdari set DateOut = '" + dtpExitDate.Value.ToString().Trim() + "' where CNIC = '" + cnic.Trim() + "' and DateOut = '" + DateTime.MinValue.ToString().Trim() + "'";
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
    }
}
