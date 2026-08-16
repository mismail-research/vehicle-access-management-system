using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
//using WinFormCharpWebCam;
using System.IO;
namespace SWA
{
    public partial class AddVehicle : Form
    {
        //public static string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\42 Baloch\Desktop\SWA - Copy\DBs\SWA.mdf;Integrated Security=True;";
        SqlConnection conn = new SqlConnection(connection.con("abc"));
        //SqlConnection conn = new SqlConnection(connectionString);
        
        SqlCommand cmd;
        public AddVehicle()
        {
            InitializeComponent();
        }

        WebCam webcam;
        private void AddVehicle_Load(object sender, EventArgs e)
        {
            webcam = new WebCam();
            webcam.InitializeWebCam(ref pictureBox1);

        }


        private void AddVehicle_FormClosed(object sender, FormClosedEventArgs e)
        {
            webcam.Stop();
            NewMainForm fr = new NewMainForm();
            this.Hide();
            fr.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
             }

        private void button4_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.ShowDialog();

            if (this.openFileDialog1.FileName != string.Empty)
            {
                this.imgCapture.Image = Image.FromFile(this.openFileDialog1.FileName);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox10.Text == "" || textBox11.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "" || textBox8.Text == "" || textBox9.Text == "" || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please Fill the Complete Fields");
            }
            else
            {
                MemoryStream stream = new MemoryStream();
                imgCapture.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] pic = stream.ToArray();


                conn.Open();
                cmd = new SqlCommand("insert into AddVeh (VehNo,VehType,Color,CNIC,DriverName,Father,PlaceFrom,PlaceTo,Male,Female,Children,Remarks,Path) values (@VehNo,@VehType,@Color,@CNIC,@DriverName,@Father,@PlaceFrom,@PlaceTo,@Male,@Female,@Children,@Remarks,@Path)", conn);
                cmd.Parameters.AddWithValue("@VehNo", textBox1.Text);
                cmd.Parameters.AddWithValue("@VehType", comboBox1.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Color", textBox2.Text);
                cmd.Parameters.AddWithValue("@CNIC", textBox3.Text);
                cmd.Parameters.AddWithValue("@DriverName", textBox4.Text);
                cmd.Parameters.AddWithValue("@Father", textBox5.Text);
                cmd.Parameters.AddWithValue("@PlaceFrom", textBox6.Text);
                cmd.Parameters.AddWithValue("@PlaceTo", textBox7.Text);
                cmd.Parameters.AddWithValue("@Male", textBox8.Text);
                cmd.Parameters.AddWithValue("@Female", textBox9.Text);
                cmd.Parameters.AddWithValue("@Children", textBox10.Text);
                cmd.Parameters.AddWithValue("@Remarks", textBox11.Text);
                // cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                //cmd.Parameters.AddWithValue("@EntryTime", textBox14.Text);
                //cmd.Parameters.AddWithValue("@Exittime", textBox15.Text);
                cmd.Parameters.AddWithValue("@Path", pic);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Record Added");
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
        private void bntStart_Click(object sender, EventArgs e)
        {
            webcam.Start();
        }

        private void bntStop_Click(object sender, EventArgs e)
        {
            webcam.Stop();
        }

        private void bntContinue_Click(object sender, EventArgs e)
        {
            webcam.Continue();
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            imgCapture.Image = pictureBox1.Image;
        }

        private void bntSave_Click(object sender, EventArgs e)
        {
           // Helper.SaveImageCapture(imgCapture.Image);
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

       
    }
}
