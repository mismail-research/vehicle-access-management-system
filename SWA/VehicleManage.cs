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
    public partial class VehicleManage : Form
    {
        public VehicleManage()
        {
            InitializeComponent();
        }

        WebCam webcam;
        private void VehicleManage_Load(object sender, EventArgs e)
        {
            webcam = new WebCam();
            webcam.InitializeWebCam(ref pbCam);
            Tasks.DisableButtons(Controls);
            AutoCompleteSeachFields();
            txtCNICSearch.Focus();
            txtCNIC.Enabled = false;
            btnReset.Enabled = true;
            btnClose.Enabled = true;
        }

        private void pbCam_Click(object sender, EventArgs e)
        {
            webcam.Start();
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (pbCam.Image != null)
            {
                pbUpload.Image = pbCam.Image;
            }
            else
            {
                MessageBox.Show("No picture is selected from cam", "No picture", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog open = new OpenFileDialog())
            {
                open.ShowDialog();
                if (!String.IsNullOrEmpty(open.FileName))
                {
                    pbUpload.Image = Image.FromFile(open.FileName);
                }
            }
        }

        #region Auto Search area

        AutoCompleteStringCollection vehnos = new AutoCompleteStringCollection();
        AutoCompleteStringCollection cnics = new AutoCompleteStringCollection();
        AutoCompleteStringCollection names = new AutoCompleteStringCollection();

        private void AutoCompleteSeachFields()
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select VehNo, CNIC, DriverName from AddVeh";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            string vehNo = "Empty";
                            string cnic = "Empty";
                            string name = "Empty";
                            if (!(dr["VehNo"] == DBNull.Value))
                            {
                                vehNo = dr["VehNo"].ToString();
                            }
                            
                            if (!(dr["CNIC"] == DBNull.Value))
                            {
                                cnic = dr["CNIC"].ToString();
                            }
                            
                            if (!(dr["DriverName"] == DBNull.Value))
                            {
                                name = dr["DriverName"].ToString();
                            }
                            
                            vehnos.Add(vehNo);
                            cnics.Add(cnic);
                            names.Add(name);
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message, "Sql error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
            }

            txtVehNoSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtVehNoSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtVehNoSearch.AutoCompleteCustomSource = vehnos;

            txtDriverSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtDriverSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtDriverSearch.AutoCompleteCustomSource = names;

            txtCNICSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtCNICSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtCNICSearch.AutoCompleteCustomSource = cnics;
            
        }
        private void txtVehNoSearch_TextChanged(object sender, EventArgs e)
        {
            string veh = txtVehNoSearch.Text.Trim();
            if (vehnos.Contains(veh))
            {
                contextMenuStrip1.Items.Clear();
                VehNosToContextMenuStrip(veh);
                if (contextMenuStrip1.Items.Count > 1)
                {
                    contextMenuStrip1.Show(txtVehNoSearch, txtVehNoSearch.Location, ToolStripDropDownDirection.BelowRight);
                }
                else
                {
                    int index = vehnos.IndexOf(veh);
                    txtCNICSearch.Text = cnics[index];
                }
            }
        }
        
        #endregion

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Tasks.EnableButtons(Controls);
            if (PopolateForm(txtCNICSearch.Text.Trim()))
            {
            }

            txtCNICSearch.Clear();
            btnSearch.Enabled = false;
            
            
        }

        #region Popplate page
        private bool PopolateForm(string cnic)
        {
            bool result = false;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select * from AddVeh where CNIC = '" + cnic.Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.SingleRow);
                        while (dr.Read())
                        {
                            txtVehNo.Text = dr["VehNo"].ToString();
                            cbVehType.SelectedItem = dr["VehType"].ToString();
                            txtCNIC.Text = dr["CNIC"].ToString();
                            txtColor.Text = dr["Color"].ToString();
                            txtDriverName.Text = dr["DriverName"].ToString();
                            txtFather.Text = dr["Father"].ToString();
                            txtFrom.Text = dr["PlaceFrom"].ToString();
                            txtTo.Text = dr["PlaceTo"].ToString();
                            txtFemale.Text = dr["Female"].ToString();
                            txtMale.Text = dr["Male"].ToString();
                            txtChildren.Text = dr["Children"].ToString();
                            txtRemarks.Text = dr["Remarks"].ToString();
                            pbUpload.Image = Tasks.GetImageFromBytes((byte[])dr["Path"]);

                            //If controls reaches here, mean no error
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
        #endregion

        #region Update Record

        private bool UpdateRecord(string cnic)
        {
            bool result = false;
            if (String.IsNullOrEmpty(cnic))
            {
                MessageBox.Show("Vehicle number is not provided", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            if (!Tasks.ValidateForm(gbAddVeh.Controls))
            {
                return false;
            }
            if (pbUpload.Image == null)
            {
                MessageBox.Show("Image file is not selected", "Image not selected", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            byte[] picdata;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_UpdateAddVehicle", con))
                {
                    try
                    {
                        picdata = Tasks.GetBytesArrayFromImage(pbUpload.Image);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter[] pars = new SqlParameter[]
                        {
                            new SqlParameter("@VehNo", txtVehNo.Text.Trim()),
                            new SqlParameter("@VehType", cbVehType.SelectedItem.ToString().Trim()),
                            new SqlParameter("@Color", txtColor.Text.Trim()),
                            new SqlParameter("@CNIC", txtCNIC.Text.Trim()),
                            new SqlParameter("@DriverName", txtDriverName.Text.Trim()),
                            new SqlParameter("@Father", txtFather.Text.Trim()),
                            new SqlParameter("@PlaceFrom", txtFrom.Text.Trim()),
                            new SqlParameter("@PlaceTo", txtTo.Text.Trim()),
                            new SqlParameter("@Male", txtMale.Text.Trim()),
                            new SqlParameter("@Female", txtFemale.Text.Trim()),
                            new SqlParameter("@Children", txtChildren.Text.Trim()),
                            new SqlParameter("@Remarks", txtRemarks.Text.Trim()),
                            new SqlParameter("@EntryTime", dtpEntry.Value.ToString().Trim()),
                            new SqlParameter("@Path", picdata)
                        };

                        cmd.Parameters.AddRange(pars);
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        int num = cmd.ExecuteNonQuery();
                        if (num > 0)
                        {
                            MessageBox.Show("Record is updated successfully", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        #endregion

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateRecord(txtCNIC.Text.Trim());
        }

        private void txtCNICSearch_TextChanged(object sender, EventArgs e)
        {
            string str = txtCNICSearch.Text.Trim();
            if (cnics.Contains(str))
            {
                int index = cnics.IndexOf(str);
                
                txtVehNoSearch.Text = vehnos[index];
                txtDriverSearch.Text = names[index];
                contextMenuStrip1.Hide();
                btnSearch.Enabled = true;
            }
            else
            {
                txtDriverSearch.Clear();
                txtVehNoSearch.Clear();
                btnSearch.Enabled = false;
            }
            btnReset.Enabled = true;
        }

        private void MyCloseFormMethod()
        {
            webcam.Stop();
            Tasks.HideForm(this);
            Provider.MainForm.Show();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Tasks.ClearAllForm(Controls);
            Tasks.DisableButtons(Controls);
            btnClose.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you really want to delete record", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (DelRecord(txtCNIC.Text.Trim()))
                {
                    btnReset_Click(null, null);
                }
            }
        }

        private bool DelRecord(string cnic)
        {
            bool result = false;
            if (String.IsNullOrEmpty(cnic))
            {
                MessageBox.Show("CNIC is not provided", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    string sql = "delete AddVeh where CNIC = '" + cnic.Trim() + "'";
                    cmd.CommandText = sql;
                    cmd.Connection = con;
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        int num = cmd.ExecuteNonQuery();
                        if (num > 0)
                        {
                            MessageBox.Show("Record is deleted successfully", "Record deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            MyCloseFormMethod();
        }

        private void VehicleManage_FormClosing(object sender, FormClosingEventArgs e)
        {
            MyCloseFormMethod();
        }

        private bool AddEntry(string cnic)
        {
            
            if (String.IsNullOrEmpty(cnic))
            {
                MessageBox.Show("CNIC is not provided", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            bool result = false;

            if (!Tasks.ValidateForm(gbAddVeh.Controls))
            {
                return false;
            }
            if (pbUpload.Image == null)
            {
                MessageBox.Show("Image file is not selected", "Image not selected", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            CorrectEntries(cnic.Trim());

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                using (SqlCommand cmd = new SqlCommand("usp_AddVehicleEntry", con))
                {
                    try
                    {
                        byte[] picdata = Tasks.GetBytesArrayFromImage(pbUpload.Image);
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        SqlParameter[] pars = new SqlParameter[]
                        {
                            new SqlParameter("@VehNo", txtVehNo.Text.Trim()),
                            new SqlParameter("@VehType", cbVehType.SelectedItem.ToString().Trim()),
                            new SqlParameter("@CNIC", txtCNIC.Text.Trim()),
                            new SqlParameter("@DriverName", txtDriverName.Text.Trim()),
                            new SqlParameter("@Father", txtFather.Text.Trim()),
                            new SqlParameter("@EntryTime", DateTime.Now.ToString()),
                            new SqlParameter("@Date", DateTime.Now.ToShortDateString().Trim()),
                            new SqlParameter("@ExitTime", DateTime.MinValue.ToString()),
                            new SqlParameter("@Path", picdata),
                            new SqlParameter("@Male", txtMale.Text.Trim()),
                            new SqlParameter("@Female", txtFemale.Text.Trim()),
                            new SqlParameter("@Children", txtChildren.Text.Trim()),
                            new SqlParameter("@SDateIn", DateTime.Now.ToShortDateString()),
                            new SqlParameter("@SDateOut", DateTime.MinValue.ToShortDateString())
                        };
                        cmd.Parameters.AddRange(pars);
                        int num = cmd.ExecuteNonQuery();
                        if (num > 0)
                        {
                            MessageBox.Show("Entry has been made successfully", "Record added", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void CorrectEntries(string cnic)
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "update EntryVeh set ExitTime = '" + DateTime.Now.ToString() + "', SDateOut = '" + DateTime.Now.ToShortDateString() + "' where CNIC = '" + cnic + "' and ExitTime = '" + DateTime.MinValue.ToString() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();
                    int num = cmd.ExecuteNonQuery();
                    if (num > 0)
                    {
                        MessageBox.Show("Previous entries are corrected of (" + cnic + ")", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            if (!AddEntry(txtCNIC.Text.Trim()))
            {
                MessageBox.Show("Record is not added, due to unknown reason", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool HasEntry(string cnic)
        {
            bool result = false;
            if (String.IsNullOrEmpty(cnic))
            {
                MessageBox.Show("CNIC is not provided", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return result;
            }

            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select CNIC from EntryVeh where CNIC = '" + cnic.Trim() + "' and ExitTime = '" + DateTime.MinValue.ToString() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.HasRows)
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (HasEntry(txtCNIC.Text.Trim()))
            {
                if (!MakeExit(txtCNIC.Text.Trim()))
                {
                    MessageBox.Show("Exit is not made due to unknown reasons", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show(txtCNIC.Text.Trim() + " doest not have an entry, please make entry first", "Entry doesn't exist", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private bool MakeExit(string cnic)
        {
            bool result = false;
            if (String.IsNullOrEmpty(cnic))
            {
                MessageBox.Show("CNIC is not provided", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return result;
            }

            if (!Tasks.ValidateForm(gbAddVeh.Controls))
            {
                return false;
            }
            if (pbUpload.Image == null)
            {
                MessageBox.Show("Image file is not selected", "Image not selected", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }


            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "update EntryVeh set ExitTime = '" + DateTime.Now.ToString() + "', SDateOut = '" + DateTime.Now.ToShortDateString() + "' where CNIC = '" + cnic.Trim() + "' and ExitTime = '" + DateTime.MinValue.ToString() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Successfully made the exit", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void txtMale_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
                e.Handled = true;
        }

        private void txtFemale_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
                e.Handled = true;
        }

        private void txtChildren_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
                e.Handled = true;
        }

        private void DriverNamesToContextMenuStrip(string name)
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "SELECT CNIC FROM AddVeh WHERE DriverName = '" + name.Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {                        
                        contextMenuStrip1.Items.Add(dr[0].ToString());
                    }
                }
            }
        }

        private void VehNosToContextMenuStrip(string name)
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "SELECT CNIC FROM AddVeh WHERE VehNo = '" + name.Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        contextMenuStrip1.Items.Add(dr[0].ToString());
                    }
                }
            }
        }

        private void txtDriverSearch_TextChanged(object sender, EventArgs e)
        {
            string name = txtDriverSearch.Text.Trim();
            if (names.Contains(name))
            {
                contextMenuStrip1.Items.Clear();
                DriverNamesToContextMenuStrip(name);
                if (contextMenuStrip1.Items.Count > 1)
                {
                    contextMenuStrip1.Show(txtDriverSearch, txtDriverSearch.Location, ToolStripDropDownDirection.AboveRight);
                }
            }
        }

        private void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            txtCNICSearch.Text = e.ClickedItem.Text.Trim();
        }
    }
}
