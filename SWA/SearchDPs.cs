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
using System.Configuration;
using System.IO;

namespace SWA
{
    public partial class SearchDPs : Form
    {
        SqlConnection conn = new SqlConnection(connection.con("abc"));
        SqlCommand cmd;
        SqlDataAdapter da;
        SqlDataReader dr;
        DataSet ds;
        int wo, wo1, wo2;
        string dd = DateTime.Now.ToString();
        WebCam webcam;
        public SearchDPs()
        {
            InitializeComponent();
        }

        private void SearchDPs_FormClosed(object sender, FormClosedEventArgs e)
        {
            webcam.Stop();
            NewMainForm fr = new NewMainForm();
            this.Hide();
            fr.Show();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Byte[] data = new Byte[0];
            panel2.Visible = true;
            panel1.Visible = false;
            conn.Open();
            cmd = new SqlCommand("Select * from AddDps where CNIC='" + CNICSearch.Text + "'", conn);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    textBox1.Text = (dr[1].ToString());
                    textBox2.Text = (dr[2].ToString());
                    textBox3.Text = dr["Father"].ToString();
                    textBox4.Text = dr["DOB"].ToString();
                    textBox5.Text = dr["WattanCard"].ToString();
                    comboBox1.SelectedItem = dr["Village"].ToString();
                    comboBox2.SelectedItem = dr["Occupation"].ToString();
                    comboBox3.SelectedItem = dr["Area"].ToString();
                    comboBox4.SelectedItem = dr["Tribe"].ToString();
                    comboBox5.SelectedItem = dr["SubTribe"].ToString();
                    //textBox6.Text = dr["Village"].ToString();
                    //textBox7.Text = dr["Tribe"].ToString();
                    textBox8.Text = dr["NoofWives"].ToString();
                    textBox9.Text = dr["SonOverEight"].ToString();
                    textBox10.Text = dr["SonUnderEight"].ToString();
                    textBox11.Text = dr["DaughterOverEight"].ToString();
                    textBox12.Text = dr["DaughterUnderEight"].ToString();
                    textBox13.Text = dr["Remarks"].ToString();
                    //txtEntry.Text = dr["EnteryDate"].ToString();
                    txtEntry.Text = "";
                    //textBox15.Text = dr["ExitDate"].ToString();
                    txtExit.Text = "";
                    textBox16.Text = dr["Status"].ToString();
                    data = (Byte[])dr["Path"];
                    MemoryStream mem = new MemoryStream(data);
                    pictureBox1.Image = Image.FromStream(mem);
                }
            }
            conn.Close();
        }

        private void but1_Click(object sender, EventArgs e)
        {
            Byte[] data = new Byte[0];
            panel2.Visible = true;
            panel1.Visible = false;
            conn.Open();
            cmd = new SqlCommand("Select * from AddDps where WattanCard='" + WCSearch.Text + "'", conn);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    textBox1.Text = (dr[1].ToString());
                    textBox2.Text = (dr[2].ToString());
                    textBox3.Text = dr["Father"].ToString();
                    textBox4.Text = dr["DOB"].ToString();
                    textBox5.Text = dr["WattanCard"].ToString();
                    comboBox1.SelectedItem = dr["Village"].ToString();
                    comboBox2.SelectedItem = dr["Occupation"].ToString();
                    comboBox3.SelectedItem = dr["Area"].ToString();
                    comboBox4.SelectedItem = dr["Tribe"].ToString();
                    comboBox5.SelectedItem = dr["SubTribe"].ToString();
                    //textBox6.Text = dr["Village"].ToString();
                    //textBox7.Text = dr["Tribe"].ToString();
                    textBox8.Text = dr["NoofWives"].ToString();
                    textBox9.Text = dr["SonOverEight"].ToString();
                    textBox10.Text = dr["SonUnderEight"].ToString();
                    textBox11.Text = dr["DaughterOverEight"].ToString();
                    textBox12.Text = dr["DaughterUnderEight"].ToString();
                    textBox13.Text = dr["Remarks"].ToString();
                    txtEntry.Text = dr["EnteryDate"].ToString();
                    txtExit.Text = dr["ExitDate"].ToString();
                    textBox16.Text = dr["Status"].ToString();
                    data = (Byte[])dr["Path"];
                    MemoryStream mem = new MemoryStream(data);
                    pictureBox1.Image = Image.FromStream(mem);
                }
            }
            conn.Close();
            }
        private void button1_Click(object sender, EventArgs e)
        {
            if (btnExit.Enabled)
            {
                txtEntry.Text = DateTime.Now.ToString();
                txtExit.Text = null;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (btnEntry.Enabled)
            {
                txtEntry.Text = null;
            }
            else
            {
                txtExit.Text = DateTime.Now.ToString();
                //textBox17.Text = txtEntry.Text;
                
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox16.Text = "Verified";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (btnExit.Enabled && txtExit.Text.Length > 0)
            {
                conn.Open();
                cmd = new SqlCommand("select Date from ExitSummary where Date='" + dd.ToString() + "'", conn);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds, "search");
                int r = Convert.ToInt32(ds.Tables["search"].Rows.Count);
                if (r > 0)
                {
                    cmd = new SqlCommand("select * from ExitSummary where Date='" + dd.ToString() + "'", conn);
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            wo1 = int.Parse(dr["Men"].ToString());
                            wo = 1;
                            wo2 = wo + wo1;
                        }
                    }
                    dr.Close();
                    cmd = new SqlCommand("update ExitSummary Set Men=@Men", conn);
                    cmd.Parameters.AddWithValue("@Men", wo2.ToString());
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    MessageBox.Show("Enter");
                    cmd = new SqlCommand("insert into ExitSummary (Men,Date) Values (@Men,@Date)", conn);
                    cmd.Parameters.AddWithValue("@Men", textBox9.Text);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
                    cmd.ExecuteNonQuery();
                }
                conn.Close();

                MemoryStream stream = new MemoryStream();
                pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] pic = stream.ToArray();
                conn.Open();
                cmd = new SqlCommand("insert into EntryDps (Name,Father,CNIC,WattanCard,Village,Tribe,TimeIn,TimeOut,Date,PicPath) values(@Name,@Father,@CNIC,@WattanCard,@Village,@Tribe,@TimeIn,@TimeOut,@Date,@Path)", conn);
                cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                cmd.Parameters.AddWithValue("@Father", textBox3.Text);
                cmd.Parameters.AddWithValue("@CNIC", textBox1.Text);
                cmd.Parameters.AddWithValue("@WattanCard", textBox5.Text);
                cmd.Parameters.AddWithValue("@Village", comboBox1.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Tribe", comboBox4.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@TimeIn", txtEntry.Text);
                cmd.Parameters.AddWithValue("@TimeOut", txtExit.Text);
                cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
                cmd.Parameters.AddWithValue("@Path", pic);
                cmd.ExecuteNonQuery();
                conn.Close();
                conn.Open();
                // here , EnteryDate='" + null + "'
                cmd = new SqlCommand("Update AddDps set Status='" + textBox16.Text + "', Exitdate='" + txtExit.Text + "', EnteryDate='" + null + "' where CNIC='" + textBox1.Text + "'", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Updated");
                btnExit.Enabled = false;
                txtEntry.Text = "";
            }
            else if (btnEntry.Enabled && txtEntry.Text.Length > 0)
            {
                conn.Open();
                cmd = new SqlCommand("select Date from EntrySummary where Date='" + dd.ToString() + "'", conn);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds, "search");
                int r = Convert.ToInt32(ds.Tables["search"].Rows.Count);
                if (r > 0)
                {
                    cmd = new SqlCommand("select * from EntrySummary where Date='" + dd.ToString() + "'", conn);
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            wo1 = int.Parse(dr["Men"].ToString());
                            wo = 1;
                            wo2 = wo + wo1;
                        }
                    }
                    dr.Close();
                    cmd = new SqlCommand("update EntrySummary Set Men=@Men", conn);
                    cmd.Parameters.AddWithValue("@Men", wo2.ToString());
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    cmd = new SqlCommand("insert into EntrySummary (Men,Date) Values (@Men,@Date)", conn);
                    cmd.Parameters.AddWithValue("@Men", textBox9.Text);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
                    cmd.ExecuteNonQuery();
                }
                conn.Close();

                conn.Open();
                //here , Exitdate='" + null + "'
                cmd = new SqlCommand("Update AddDps set Status='" + textBox16.Text + "' ,EnteryDate='" + txtEntry.Text + "', Exitdate='" + null + "'  where CNIC='" + textBox1.Text + "'", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                btnEntry.Enabled = false;
                MessageBox.Show("Updated");

            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1 || comboBox3.SelectedIndex == -1 || comboBox4.SelectedIndex == -1 || comboBox5.SelectedIndex == -1 || textBox8.Text == "" || textBox9.Text == "" || textBox10.Text == "" || textBox11.Text == "" || textBox12.Text == "" || textBox13.Text == "" || textBox16.Text == "")
            {
                MessageBox.Show("Please Fill All the Fields Correctly");
            }
            else
            {
                MemoryStream stream = new MemoryStream();
                pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] pic = stream.ToArray();

                conn.Open();
                cmd = new SqlCommand("Update AddDps set CNIC=@CNIC , Name=@Name , Father=@Father, DOB=@DOB, WattanCard=@WattanCard, Occupation=@Occupation,Area=@Area, Village=@Village, Tribe=@Tribe ,SubTribe=@SubTribe, NoofWives=@NoofWives , SonOverEight=@SonOverEight , SonUnderEight=@SonUnderEight , DaughterOverEight=@DaughterOverEight , DaughterUnderEight=@DaughterUnderEight , Remarks=@Remarks, STATUs=@STATUS , Path=@Path where CNIC='" + textBox1.Text + "' or WattanCard='" + textBox5.Text + "'", conn);
                cmd.Parameters.AddWithValue("@CNIC", textBox1.Text);
                cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                cmd.Parameters.AddWithValue("@Father", textBox3.Text);
                cmd.Parameters.AddWithValue("@DOB", textBox4.Text);
                cmd.Parameters.AddWithValue("@WattanCard", textBox5.Text);
                cmd.Parameters.AddWithValue("@Occupation", comboBox2.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Area", comboBox3.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Village", comboBox1.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Tribe", comboBox4.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@SubTribe", comboBox5.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@NoofWives", textBox8.Text);
                cmd.Parameters.AddWithValue("@SonOverEight", textBox9.Text);
                cmd.Parameters.AddWithValue("@SonUnderEight", textBox10.Text);
                cmd.Parameters.AddWithValue("@DaughterOverEight", textBox11.Text);
                cmd.Parameters.AddWithValue("@DaughterUnderEight", textBox12.Text);
                cmd.Parameters.AddWithValue("@Remarks", textBox13.Text);
                cmd.Parameters.AddWithValue("@STATUS", textBox16.Text);
                cmd.Parameters.AddWithValue("@Path", pic);
                cmd.ExecuteNonQuery();
                cmd = new SqlCommand("Update EntryDps set CNIC=@CNIC , Name=@Name , Father=@Father, WattanCard=@WattanCard, Village=@Village, Tribe=@Tribe,  PicPath=@Path where CNIC='" + textBox1.Text + "' or WattanCard='" + textBox5.Text + "'", conn);
                cmd.Parameters.AddWithValue("@CNIC", textBox1.Text);
                cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                cmd.Parameters.AddWithValue("@Father", textBox3.Text);
                cmd.Parameters.AddWithValue("@WattanCard", textBox5.Text);
                cmd.Parameters.AddWithValue("@Village", comboBox1.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Tribe", comboBox4.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Path", pic);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Record Updated");
                NewMainForm nf = new NewMainForm();
                this.Hide();
                nf.Show();
            }
        }

        private void SearchDPs_Load(object sender, EventArgs e)
        {
            AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();
            conn.Open();
            String query = "select Name from AddDps ";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader rr = cmd.ExecuteReader();
            rr.Read();
            while (rr.Read())
             namesCollection.Add(rr["Name"].ToString());
            rr.Close();
            textBox18.AutoCompleteMode = AutoCompleteMode.Suggest;
            textBox18.AutoCompleteSource = AutoCompleteSource.CustomSource;
            textBox18.AutoCompleteCustomSource = namesCollection;
            conn.Close();
            
            try
            {
                webcam = new WebCam();
                webcam.InitializeWebCam(ref pictureBox2);
                //webcam.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            conn.Open();
            cmd = new SqlCommand("select Date from EntrySummary where Date='" + dd.ToString() + "'", conn);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "search");
            int r = Convert.ToInt32(ds.Tables["search"].Rows.Count);
            if (r > 0)
            {
            }
            else
            {
                cmd = new SqlCommand("insert into EntrySummary (Hiace,Truck,Car,MotorCycle,Tractor,Bus, Datsun,FWO,Women,Children,Date,Men,MilitaryVehicle) Values (@Hiace,@Truck,@Car,@MotorCycle,@Tractor,@Bus, @Datsun,@FWO,@Women,@Children,@Date,@Men,@MilitaryVehicle)", conn);
                cmd.Parameters.AddWithValue("@Hiace", "0");
                cmd.Parameters.AddWithValue("@Truck", "0");
                cmd.Parameters.AddWithValue("@Car", "0");
                cmd.Parameters.AddWithValue("@MotorCycle", 0);
                cmd.Parameters.AddWithValue("@Tractor", 0);
                cmd.Parameters.AddWithValue("@Bus", 0);
                cmd.Parameters.AddWithValue("@Datsun", 0);
                cmd.Parameters.AddWithValue("@FWO", 0);
                cmd.Parameters.AddWithValue("@Women", 0);
                cmd.Parameters.AddWithValue("@Children", 0);
                cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
                cmd.Parameters.AddWithValue("@Men", 0);
                cmd.Parameters.AddWithValue("@MilitaryVehicle", 0);
                cmd.ExecuteNonQuery();
            }
            conn.Close();
            conn.Open();
            cmd = new SqlCommand("select Date from ExitSummary where Date='" + dd.ToString() + "'", conn);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "search");
            int r1 = Convert.ToInt32(ds.Tables["search"].Rows.Count);
            if (r1 > 0)
            {
            }
            else
            {
                cmd = new SqlCommand("insert into ExitSummary (Hiace,Truck,Car,MotorCycle,Tractor,Bus, Datsun,FWO,Women,Children,Date,Men,MilitaryVehicle) Values (@Hiace,@Truck,@Car,@MotorCycle,@Tractor,@Bus, @Datsun,@FWO,@Women,@Children,@Date,@Men,@MilitaryVehicle)", conn);
                cmd.Parameters.AddWithValue("@Hiace", "0");
                cmd.Parameters.AddWithValue("@Truck", "0");
                cmd.Parameters.AddWithValue("@Car", "0");
                cmd.Parameters.AddWithValue("@MotorCycle", 0);
                cmd.Parameters.AddWithValue("@Tractor", 0);
                cmd.Parameters.AddWithValue("@Bus", 0);
                cmd.Parameters.AddWithValue("@Datsun", 0);
                cmd.Parameters.AddWithValue("@FWO", 0);
                cmd.Parameters.AddWithValue("@Women", 0);
                cmd.Parameters.AddWithValue("@Children", 0);
                cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
                cmd.Parameters.AddWithValue("@Men", 0);
                cmd.Parameters.AddWithValue("@MilitaryVehicle", 0);
                cmd.ExecuteNonQuery();
            }
            conn.Close();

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
            pictureBox1.Image = pictureBox2.Image;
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

        private void button4_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.ShowDialog();

            if (this.openFileDialog1.FileName != string.Empty)
            {
                this.pictureBox1.Image = Image.FromFile(this.openFileDialog1.FileName);
                this.pictureBox2.Image = Image.FromFile(this.openFileDialog1.FileName);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            conn.Open();
            cmd = new SqlCommand("delete from AddDps Where CNIC = '" + CNICSearch.Text + "' or WattanCard='" + WCSearch.Text + "'", conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Record Deleted");
            conn.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //textBox6.Text = comboBox1.SelectedItem.ToString();
        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox18_TextChanged(object sender, EventArgs e)
        {
            conn.Open();
            cmd = new SqlCommand("select * from AddDps where Name='" + textBox18.Text + "'", conn);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    CNICSearch.Text = dr["CNIC"].ToString();
                    WCSearch.Text = dr["WattanCard"].ToString();
                }
            }
            dr.Close();
            conn.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Byte[] data = new Byte[0];
            panel2.Visible = true;
            panel1.Visible = false;
            conn.Open();
            cmd = new SqlCommand("Select * from AddDps where Name='" + textBox18.Text + "'", conn);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    textBox1.Text = (dr[1].ToString());
                    textBox2.Text = (dr[2].ToString());
                    textBox3.Text = dr["Father"].ToString();
                    textBox4.Text = dr["DOB"].ToString();
                    textBox5.Text = dr["WattanCard"].ToString();
                    //textBox6.Text = dr["Village"].ToString();
                    //textBox7.Text = dr["Tribe"].ToString();
                    textBox8.Text = dr["NoofWives"].ToString();
                    textBox9.Text = dr["SonOverEight"].ToString();
                    textBox10.Text = dr["SonUnderEight"].ToString();
                    textBox11.Text = dr["DaughterOverEight"].ToString();
                    textBox12.Text = dr["DaughterUnderEight"].ToString();
                    textBox13.Text = dr["Remarks"].ToString();
                    txtEntry.Text = dr["EnteryDate"].ToString();
                    txtExit.Text = dr["ExitDate"].ToString();
                    textBox16.Text = dr["Status"].ToString();
                    data = (Byte[])dr["Path"];
                    MemoryStream mem = new MemoryStream(data);
                    pictureBox1.Image = Image.FromStream(mem);
                }
            }
            conn.Close();
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            txtEntry.Text = DateTime.Now.ToString();
            if (btnExit.Enabled)
            {
                txtExit.Text = string.Empty;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            txtExit.Text = DateTime.Now.ToString();
            if (btnEntry.Enabled)
            {
                txtEntry.Text = string.Empty;
            }
        }
    }
}
