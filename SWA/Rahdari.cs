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
    public partial class Rahdari : Form
    {
        SqlCommand cmd;
        SqlDataReader dr;
        public Rahdari()
        {
            InitializeComponent();
        }

        WebCam webcam;
        private void Rahdari_Load(object sender, EventArgs e)
        {
            webcam = new WebCam();
            webcam.InitializeWebCam(ref pictureBox1);

        }

        private void Rahdari_FormClosed(object sender, FormClosedEventArgs e)
        {
            webcam.Stop();
            NewMainForm fr = new NewMainForm();
            this.Hide();
            fr.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = true;
            
        }

       

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            btnCapture.Enabled = false;
            Byte[] data = new Byte[0];
            panel2.Visible = true;
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;
            button4.Enabled = false;
            panel1.Visible = false;
            conn.Open();
            cmd = new SqlCommand("Select * from Rahdari where CNIC='" + RahBox.Text + "'", conn);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                textBox1.Text = (dr["CNIC"].ToString());
                textBox2.Text = (dr["Name"].ToString());
                textBox3.Text = dr["Father"].ToString();
                textBox4.Text = dr["Department"].ToString();
                textBox5.Text = dr["ProcedingTo"].ToString();
                textBox6.Text = dr["Days"].ToString();
                dateTimePicker1.Text = dr["DateIn"].ToString();
                dateTimePicker2.Text = dr["ValidUpto"].ToString();
                textBox8.Text = dr["Address"].ToString();
                textBox9.Text = dr["VisitorPassNo"].ToString();
                textBox10.Text = dr["VehicleNo"].ToString();
                textBox11.Text = dr["NoofIndividual"].ToString();
                textBox12.Text = dr["Remarks"].ToString();
                 
                string s=dr["ExitDateTime"].ToString();
                textBox7.Text = s;
                data = (Byte[])dr["Path"];
                MemoryStream mem = new MemoryStream(data);
                pictureBox1.Image = Image.FromStream(mem);
            }
            conn.Close();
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
            if (textBox1.Text == "" || textBox10.Text == "" || textBox11.Text == "" || textBox12.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox8.Text == "" || textBox9.Text == "")
            {
                MessageBox.Show("Please Fill the Complete Fields");
            }
            else
            {

                if (dateTimePicker1.Enabled == false)
                {
                    conn.Open();
                    cmd = new SqlCommand("Update Rahdari set ExitDateTime='" + DateTime.Now.ToString() + "' where CNIC='" + textBox1.Text + "'", conn);
                    //cmd = new SqlCommand("update Rahdari set(ExitDateTime) value(@ExitDateTime) where CNIC='" + textBox1.Text + "'", conn);
                    //cmd.Parameters.AddWithValue("@ExitDateTime", DateTime.Now.ToString());
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Rahdari Out");
                }
                else if (dateTimePicker1.Enabled == true)
                {
                    MemoryStream stream = new MemoryStream();
                    imgCapture.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                    byte[] pic = stream.ToArray();
                    conn.Open();
                    cmd = new SqlCommand("insert into Rahdari (CNIC,Name,Father,Department,ProcedingTo,Days,DateIn,ValidUpto,Address,VisitorPassNo,VehicleNo,NoofIndividual,Remarks,Path) values (@CNIC,@Name,@Father,@Department,@ProcedingTo,@Days,@DateIn,@ValidUpto,@Address,@VisitorPassNo,@VehicleNo,@NoofIndividual,@Remarks,@Path)", conn);
                    cmd.Parameters.AddWithValue("@CNIC", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Father", textBox3.Text);
                    cmd.Parameters.AddWithValue("@Department", textBox4.Text);
                    cmd.Parameters.AddWithValue("@ProcedingTo", textBox5.Text);
                    cmd.Parameters.AddWithValue("@Days", textBox6.Text);
                    cmd.Parameters.AddWithValue("@DateIn", dateTimePicker1.Value.ToString());
                    cmd.Parameters.AddWithValue("@ValidUpto", dateTimePicker2.Value.ToString());
                    //cmd.Parameters.AddWithValue("@ValidUpto", textBox7.Text);
                    cmd.Parameters.AddWithValue("@Address", textBox8.Text);
                    cmd.Parameters.AddWithValue("@VisitorPassNo", textBox9.Text);
                    cmd.Parameters.AddWithValue("@VehicleNo", textBox10.Text);
                    cmd.Parameters.AddWithValue("@NoofIndividual", textBox11.Text);
                    cmd.Parameters.AddWithValue("@Remarks", textBox12.Text);
                    cmd.Parameters.AddWithValue("@Path", pic);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Record Added");
                }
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}
