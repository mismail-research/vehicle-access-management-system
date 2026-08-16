using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
//using WinFormCharpWebCam;
using System.IO;
using System.Globalization;

namespace SWA
{
    public partial class ADD_DPs : Form
    {
        SqlConnection conn = new SqlConnection(connection.con("abc"));
        //SqlCommand cmd;
        // SqlDataAdapter da;
        //DataSet ds;
        public ADD_DPs()
        {
            InitializeComponent();
            cbSecurity.Text = "White";
        }

        WebCam webcam;
        private void ADD_DPs_Load(object sender, EventArgs e)
        {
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

        private bool IsHasEntry(string cnic)
        {
            bool result = false;
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string query = "select CNIC from AddDps where CNIC = '" + cnic.Trim() + "'";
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
        private void ADD_DPs_FormClosed(object sender, FormClosedEventArgs e)
        {
            webcam.Stop();
            this.Hide();
            new NewMainForm().Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.ShowDialog();

            if (this.openFileDialog1.FileName != string.Empty)
            {
                this.imgCapture.Image = Image.FromFile(this.openFileDialog1.FileName);
            }
        }


        #region "Added coded"
        private void CheckTextBoxes(Control.ControlCollection Controls)
        {
            foreach (Control control in Controls)
            {
                if (control is TextBox)
                {
                    if (string.IsNullOrEmpty(((TextBox)control).Text))
                    {
                        MessageBox.Show("Text box field is empty. Please fill it", "Field empty", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        control.Focus();
                        return;
                    }
                    else if (control.HasChildren)
                    {
                        CheckTextBoxes(control.Controls);
                    }
                }
            }

        }

        private bool CheckComboBoxes(Control.ControlCollection Controls)
        {
            bool returnValue = false;

            foreach (Control control in Controls)
            {
                if (control is ComboBox)
                {
                    if (((ComboBox)control).SelectedIndex == -1)
                    {
                        returnValue = true;
                        return returnValue;
                    }
                    else if (control.HasChildren && !returnValue)
                    {
                        CheckComboBoxes(control.Controls);
                    }
                }
            }
            return returnValue;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Byte[] data = null;

            if (!ValidateCNIC())
            {
                return;
            }

            // Validate text boxes
            CheckTextBoxes(this.Controls);
            if (new Tasks().CheckTextBoxes(this.Controls))
            {
                MessageBox.Show("Text box field is empty, fill it first", "Empty field", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (CheckComboBoxes(panel1.Controls))
            {
                MessageBox.Show("ComboBox's value is not selected", "Value is not selected", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                return;
            }


            // check image control
            if (imgCapture.Image == null)
            {
                MessageBox.Show("Please choose image file first", "Image is not uploaded", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            else
            {
                data = Tasks.GetBytesArrayFromImage(imgCapture.Image);
                if (data == null)
                    return;
            }
            //Try to add DPs
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                SqlCommand cmd = new SqlCommand("usp_AddDps", conn);
                cmd.CommandType = CommandType.StoredProcedure;


                // Defining parameters list
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@CNIC", txtCNIC.Text.Trim()),
                    new SqlParameter("@Name", txtName.Text.Trim()),
                    new SqlParameter("@Father", txtFather.Text.Trim()),
                    new SqlParameter("@DOB", dtpDOB.Value.Date.ToString().Trim()),
                    new SqlParameter("@WattanCard", txtWattanCard.Text.Trim()),
                    new SqlParameter("@Village", cbVillage.SelectedItem.ToString().Trim()),
                    new SqlParameter("@Tribe", cbTribe.SelectedItem.ToString().Trim()),
                    new SqlParameter("@NoofWives", Convert.ToInt32(txtNoofWives.Text.Trim())),
                    new SqlParameter("@SonOverEight", Convert.ToInt32(txtSonO8.Text.Trim())),
                    new SqlParameter("@SonUnderEight", Convert.ToInt32(txtSonUnder8.Text.Trim())),
                    new SqlParameter("@DaughterOverEight", Convert.ToInt32(txtDaughterOver8.Text.Trim())),
                    new SqlParameter("@DaughterUnderEight", Convert.ToInt32(txtDaughterUnder8.Text.Trim())),
                    new SqlParameter("@Remarks", rtxtRemarks.Text.Trim()),
                    new SqlParameter("@EnteryDate", DateTime.MinValue.ToString().Trim()),
                    new SqlParameter("@ExitDate", DateTime.MinValue.ToString().Trim()),
                    new SqlParameter("@Status", cbStatus.SelectedItem.ToString().Trim()),
                    new SqlParameter("@Area", cbArea.SelectedItem.ToString().Trim()),
                    new SqlParameter("@SubTribe", cbSubTribe.SelectedItem.ToString().Trim()),
                    new SqlParameter("@Occupation", cbOccupation.SelectedItem.ToString().Trim()),
                    new SqlParameter("@Date", DateTime.Now.ToString().Trim()),
                    new SqlParameter("@Path", data),
                    new SqlParameter("@SecurityStatus", cbSecurity.SelectedItem.ToString().Trim().Trim())
                };
                cmd.Parameters.AddRange(parameters);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show(@"DP (" + txtCNIC.Text + ": " + txtName.Text + ") is added successfully", "Successfully record added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Tasks.ClearAllForm(Controls);
                    cbSecurity.SelectedText = "White";
                    txtCNIC.Focus();
                    txtCNIC.Clear();
                }
                else
                {
                    MessageBox.Show("Record is not added due to some unknown reason", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                return;
            }
            finally
            {
                conn.Close();
            }

        }

        private void txtCNIC_Leave(object sender, EventArgs e)
        {
            if (!ValidateCNIC())
            {
                MessageBox.Show("CNIC is not in correct format", "Format error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCNIC.Focus();
                return;
            }
            if (IsHasEntry(txtCNIC.Text.Trim()))
            {
                MessageBox.Show("Person already has an entry", "Duplicate entry", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCNIC.Clear();
                txtCNIC.Focus();
                return;
            }
        }
        #endregion



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            imgCapture.Image = pictureBox1.Image;
        }

        private void bntStart_Click(object sender, EventArgs e)
        {

        }

        private void bntStop_Click(object sender, EventArgs e)
        {
            webcam.Stop();
        }

        private void bntContinue_Click(object sender, EventArgs e)
        {
            webcam.Continue();
        }

        private void bntSave_Click(object sender, EventArgs e)
        {
            // Helper.SaveImageCapture(imgCapture.Image);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            webcam.AdvanceSetting();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            // Set the file dialog to filter for graphics files. 
            this.openFileDialog1.Filter =
                "Images (*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|" +
                "All files (*.*)|*.*";

            // Allow the user to select multiple images. 
            this.openFileDialog1.Multiselect = true;
            this.openFileDialog1.Title = "My Image Browser";
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            webcam.Stop();
            cbSecurity.Text = "White";
            imgCapture.Image = null;
            Tasks.HideForm(this);
            txtCNIC.Clear();
            Provider.MainForm.Show();
        }

        private void ADD_DPs_FormClosing(object sender, FormClosingEventArgs e)
        {
            imgCapture.Image = null;
            Tasks.HideForm(this);
            webcam.Stop();
            txtCNIC.Clear();
            Provider.MainForm.Show();
        }

        private void txtNoofWives_KeyPress(object sender, KeyPressEventArgs e)
        {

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

        private void cbStatus_DrawItem(object sender, DrawItemEventArgs e)
        {

        }

        private void cbSecurity_DrawItem(object sender, DrawItemEventArgs e)
        {
            int index = e.Index;
            Brush brush = Brushes.Black;// e.ForeColor;
            if (index == 0)
            {
                brush = Brushes.Red;
            }
            e.DrawBackground();
            e.Graphics.DrawString(cbSecurity.SelectedItem.ToString(), e.Font, brush, e.Bounds.X, e.Bounds.Y);
        }

        private void cbSecurity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSecurity.SelectedItem != null)
            {
                string color = cbSecurity.SelectedItem.ToString();
                switch (color)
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
                    case "Gray":
                        lblSecurity.BackColor = Color.Gray;
                        break;
                    case "Black":
                        lblSecurity.BackColor = Color.Black;
                        break;
                    default:
                        lblSecurity.BackColor = Color.White;
                        break;
                }
            }
            else
                lblSecurity.BackColor = Color.White;
        }

        private void ADD_DPs_Activated(object sender, EventArgs e)
        {
            MessageBox.Show("Activated");
        }

        private void ADD_DPs_Shown(object sender, EventArgs e)
        {
            // MessageBox.Show("Shown");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            webcam.Start();
        }



    }
}
