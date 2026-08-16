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
    public partial class AddVehicleNew : Form
    {
        private string connection_string = connection.con("abc");
        public AddVehicleNew()
        {
            InitializeComponent();
        }
        WebCam webcam;
        private void AddVehicleNew_Load(object sender, EventArgs e)
        {
            webcam = new WebCam();
            webcam.InitializeWebCam(ref pictureBox1);
            
        }

        private void TestDBNullValue()
        {
            using (SqlConnection con = new SqlConnection(connection_string))
            {
                string sql = "select SecurityStatus from AddDPs";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        object abc = dr["SecurityStatus"];
                        string str = dr["SecurityStatus"].ToString();
                        try
                        {
                            if (abc == DBNull.Value)
                            {
                                MessageBox.Show("Caught DBNullValue, String is: " + str);
                            }
                            else
                            {
                                MessageBox.Show("No null value: " + dr["SecurityStatus"].ToString());
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                            return;
                        }
                    }
                }
            }
        }
        private void btnUpload_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.ShowDialog();

            if (this.openFileDialog1.FileName != string.Empty)
            {
                this.imgCapture.Image = Image.FromFile(this.openFileDialog1.FileName);
            }
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            imgCapture.Image = pictureBox1.Image;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            webcam.Start();
        }

        private bool AddVehicle()
        {
            bool result = false;
            using (SqlConnection con = new SqlConnection(connection_string))
            {
                using (SqlCommand cmd = new SqlCommand("usp_AddVehicle", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    try
                    {
                        byte[] picdata = Tasks.GetBytesArrayFromImage(imgCapture.Image);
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
                            new SqlParameter("@Date", DateTime.Now.ToShortDateString().Trim()),
                            new SqlParameter("@EntryTime", dtpEntry.Value.ToString().Trim()),
                            new SqlParameter("@ExitTime", DateTime.MinValue.ToString().Trim()),
                            new SqlParameter("@Path", picdata)
                        };

                        cmd.Parameters.AddRange(pars);
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        int num = cmd.ExecuteNonQuery();
                        if (num > 0)
                        {
                            result = true;
                            MessageBox.Show("Record is added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            result = false;
                            MessageBox.Show("Record is not added", "Unknown reason", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show("Sql exception in AddVehicle method: " + exp.Message);
                        result = false;
                        
                    }
                }
            }
            return result;
        }

        private void txtCNIC_Leave(object sender, EventArgs e)
        {
            int length = txtCNIC.Text.Length;
            if (length != 15)
            {
                txtCNIC.Focus();
                MessageBox.Show("Invalid CNIC", "Invalid CNIC", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (IsHasEntry())
            {
                MessageBox.Show("Person is already added in database", "Trying duplicate", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private bool IsHasEntry()
        {
            bool isHas = false;
            using (SqlConnection con = new SqlConnection(connection_string))
            {
                using (SqlCommand cmd = new SqlCommand("select CNIC from AddVeh where CNIC = '" + txtCNIC.Text.Trim() + "'", con))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.SingleRow);
                        if (dr.HasRows)
                            isHas = true;
                        else
                            isHas = false;
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
            return isHas;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Tasks.HideForm(this);
            Provider.MainForm.Show();
            webcam.Stop();
        }

        private void AddVehicleNew_FormClosing(object sender, FormClosingEventArgs e)
        {
            webcam.Stop();
            Tasks.HideForm(this);
            Provider.MainForm.Show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (imgCapture.Image == null)
            {
                MessageBox.Show("Image is not selected", "Image null", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (!Tasks.ValidateForm(this.Controls))
            {
                return;
            }
            //IF no error and any invalid state
            //then add info in database
            if (AddVehicle())
            {
                Tasks.ClearAllForm(Controls);
            }
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            webcam.Start();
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
    }
}
