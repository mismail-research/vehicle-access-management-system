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
    public partial class SearchVeh : Form
    {
        SqlConnection conn = new SqlConnection(connection.con("abc"));
        SqlCommand cmd;
        SqlDataAdapter da;
        SqlDataReader dr;
        DataSet ds;
        int wo, wo1, wo2;
        int ch, ch1, ch2;
        int hi, hi1, hi2;
        int tr, tr2, tr1, cr, cr1, cr2, mc, mc1, mc2, tra, tra1, tra2, bu, bu1, bu2, dat, dat1, dat2, fw, fw1, fw2;
        string dd = DateTime.Now.ToString();
        WebCam webcam;

        public SearchVeh()
        {
            InitializeComponent();
        }

        private void SearchVeh_FormClosed(object sender, FormClosedEventArgs e)
        {
            webcam.Stop();
            NewMainForm fr = new NewMainForm();
            this.Hide();
            fr.Show();
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox14.Text = DateTime.Now.ToString();
            textBox15.Text = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox15.Text = DateTime.Now.ToString();
            textBox17.Text = textBox14.Text.ToString();
            textBox14.Text = null;
        }

        private void but1_Click(object sender, EventArgs e)
        {
            Byte[] data = new Byte[0];
            panel2.Visible = true;
            panel1.Visible = false;
            conn.Open();
            cmd = new SqlCommand("Select * from AddVeh where VehNo='" + VehSearch.Text + "'", conn);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                textBox1.Text = (dr["VehNo"].ToString());
                textBox2.Text = (dr["VehType"].ToString());
                textBox3.Text = dr["Color"].ToString();
                textBox4.Text = dr["CNIC"].ToString();
                textBox5.Text = dr["DriverName"].ToString();
                textBox6.Text = dr["Father"].ToString();
                textBox7.Text = dr["PlaceFrom"].ToString();
                textBox8.Text = dr["PlaceTo"].ToString();
                textBox9.Text = dr["Male"].ToString();
                textBox10.Text = dr["Female"].ToString();
                textBox11.Text = dr["Children"].ToString();
                textBox12.Text = dr["Remarks"].ToString();
                textBox14.Text = dr["EntryTime"].ToString();
                textBox15.Text = dr["ExitTime"].ToString();
                data = (Byte[])dr["Path"];
                MemoryStream mem = new MemoryStream(data);
                pictureBox1.Image = Image.FromStream(mem);
            }
            conn.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MemoryStream stream = new MemoryStream();
            pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

            byte[] pic = stream.ToArray();

           
            if (textBox14.Text == "")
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
                            wo1 = int.Parse(dr["Women"].ToString());
                            ch1 = int.Parse(dr["Children"].ToString());
                            hi1 = int.Parse(dr["Hiace"].ToString());
                            tr1 = int.Parse(dr["Truck"].ToString());
                            cr1 = int.Parse(dr["Car"].ToString());
                            mc1 = int.Parse(dr["MotorCycle"].ToString());
                            tra1 = int.Parse(dr["Tractor"].ToString());
                            bu1 = int.Parse(dr["Bus"].ToString());
                            dat1 = int.Parse(dr["Datsun"].ToString());
                            fw1 = int.Parse(dr["FWO"].ToString());
                            wo = int.Parse(textBox10.Text);
                            ch = int.Parse(textBox11.Text);
                            wo2 = wo + wo1;
                            ch2 = ch + ch1;
                        }
                    }
                    dr.Close();
                    cmd = new SqlCommand("update ExitSummary Set Women=@Women, Children=@Children", conn);
                    cmd.Parameters.AddWithValue("@Women", wo2.ToString());
                    cmd.Parameters.AddWithValue("@Children", ch2.ToString());
                    cmd.ExecuteNonQuery();
                    if (textBox2.Text == "Hiace")
                    {
                        hi = 1;
                        hi2 = hi + hi1;
                        cmd = new SqlCommand("update ExitSummary Set Hiace=@Hiace Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Hiace", hi2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Truck")
                    {
                        tr = 1;
                        tr2 = tr + tr1;
                        cmd = new SqlCommand("update ExitSummary Set Truck=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", tr2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Car")
                    {
                        cr = 1;
                        cr2 = cr + cr1;
                        cmd = new SqlCommand("update ExitSummary Set Car=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", cr2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Motor Cycle")
                    {
                        mc = 1;
                        mc2 = mc + mc1;
                        cmd = new SqlCommand("update ExitSummary Set MotorCycle=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", mc2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Tractor")
                    {
                        tra = 1;
                        tra2 = tra + tra1;
                        cmd = new SqlCommand("update ExitSummary Set Tractor=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", tra2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Bus")
                    {
                        bu = 1;
                        bu2 = bu + bu1;
                        cmd = new SqlCommand("update ExitSummary Set Bus=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", bu2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Datsun")
                    {
                        dat = 1;
                        dat2 = dat + dat1;
                        cmd = new SqlCommand("update ExitSummary Set Datsun=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", dat2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "FWO")
                    {
                        fw = 1;
                        fw2 = fw + fw1;
                        cmd = new SqlCommand("update ExitSummary Set FWO=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", fw2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    MessageBox.Show("Enter");
                    cmd = new SqlCommand("insert into ExitSummary (Women,Children,Date) Values (@Women, @Children,@Date)", conn);
                    cmd.Parameters.AddWithValue("@Women", textBox10.Text);
                    cmd.Parameters.AddWithValue("@Children", textBox11.Text);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
                    cmd.ExecuteNonQuery();
                    if (textBox2.Text == "Hiace")
                    {
                        hi2 = 1;
                        cmd = new SqlCommand("insert into ExitSummary (Hiace) Values (@Hiace)", conn);
                        cmd.Parameters.AddWithValue("@Hiace", hi2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Truck")
                    {
                        tr2 = 1;
                        cmd = new SqlCommand("insert into ExitSummary (Truck) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", tr2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Car")
                    {
                        cr2 = 1;
                        cmd = new SqlCommand("insert into ExitSummary (Car) Values (@Car)", conn);
                        cmd.Parameters.AddWithValue("@Truck", cr2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Motor Cycle")
                    {
                        mc2 = 1;
                        cmd = new SqlCommand("insert into ExitSummary (MotorCycle) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", mc2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Tractor")
                    {
                        tra2 = 1;
                        cmd = new SqlCommand("insert into ExitSummary (Tractor) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", tra2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Bus")
                    {
                        bu2 = 1;
                        cmd = new SqlCommand("insert into ExitSummary (Bus) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", bu2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Datsun")
                    {
                        dat2 = 1;
                        cmd = new SqlCommand("insert into ExitSummary (Datsun) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", dat2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "FWO")
                    {
                        fw2 = 1;
                        cmd = new SqlCommand("insert into ExitSummary (FWO) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", fw2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                conn.Close();


                conn.Open();
                cmd = new SqlCommand("insert into EntryVeh (VehNo,VehType,CNIC,DriverName,Father,EntryTime,ExitTime,Date,Path) values(@VehNo,@VehType,@CNIC,@DriverName,@Father,@EntryTime,@ExitTime,@Date,@Path)", conn);
                cmd.Parameters.AddWithValue("@VehNo", textBox1.Text);
                cmd.Parameters.AddWithValue("@VehType", textBox2.Text);
                cmd.Parameters.AddWithValue("@CNIC", textBox4.Text);
                cmd.Parameters.AddWithValue("@DriverName", textBox5.Text);
                cmd.Parameters.AddWithValue("@Father", textBox6.Text);
                cmd.Parameters.AddWithValue("@EntryTime", textBox17.Text.ToString());
                cmd.Parameters.AddWithValue("@ExitTime", textBox15.Text.ToString());
                cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
                cmd.Parameters.AddWithValue("@Path", pic);
                cmd.ExecuteNonQuery();
                conn.Close();
                conn.Open();
                cmd = new SqlCommand("Update AddVeh set EntryTime='" + null + "' , ExitTime='" + textBox15.Text + "' where VehNo='" + textBox1.Text + "'", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Updated");
                textBox17.Text = "";
            }
            else if (textBox15.Text == "")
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
                            wo1 = int.Parse(dr["Women"].ToString());
                            ch1 = int.Parse(dr["Children"].ToString());
                            hi1 = int.Parse(dr["Hiace"].ToString());
                            tr1 = int.Parse(dr["Truck"].ToString());
                            cr1 = int.Parse(dr["Car"].ToString());
                            mc1 = int.Parse(dr["MotorCycle"].ToString());
                            tra1 = int.Parse(dr["Tractor"].ToString());
                            bu1 = int.Parse(dr["Bus"].ToString());
                            dat1 = int.Parse(dr["Datsun"].ToString());
                            fw1 = int.Parse(dr["FWO"].ToString());
                            wo = int.Parse(textBox10.Text);
                            ch = int.Parse(textBox11.Text);
                            wo2 = wo + wo1;
                            ch2 = ch + ch1;
                        }
                    }
                    dr.Close();
                    cmd = new SqlCommand("update EntrySummary Set Women=@Women, Children=@Children", conn);
                    cmd.Parameters.AddWithValue("@Women", wo2.ToString());
                    cmd.Parameters.AddWithValue("@Children", ch2.ToString());
                    cmd.ExecuteNonQuery();
                    if (textBox2.Text == "Hiace")
                    {
                        hi = 1;
                        hi2 = hi + hi1;
                        cmd = new SqlCommand("update EntrySummary Set Hiace=@Hiace Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Hiace", hi2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Truck")
                    {
                        tr = 1;
                        tr2 = tr + tr1;
                        cmd = new SqlCommand("update EntrySummary Set Truck=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", tr2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Car")
                    {
                        cr = 1;
                        cr2 = cr + cr1;
                        cmd = new SqlCommand("update EntrySummary Set Car=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", cr2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Motor Cycle")
                    {
                        mc = 1;
                        mc2 = mc + mc1;
                        cmd = new SqlCommand("update EntrySummary Set MotorCycle=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", mc2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Tractor")
                    {
                        tra = 1;
                        tra2 = tra + tra1;
                        cmd = new SqlCommand("update EntrySummary Set Tractor=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", tra2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Bus")
                    {
                        bu = 1;
                        bu2 = bu + bu1;
                        cmd = new SqlCommand("update EntrySummary Set Bus=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", bu2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Datsun")
                    {
                        dat = 1;
                        dat2 = dat + dat1;
                        cmd = new SqlCommand("update EntrySummary Set Datsun=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", dat2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "FWO")
                    {
                        fw = 1;
                        fw2 = fw + fw1;
                        cmd = new SqlCommand("update EntrySummary Set FWO=@Truck Where Date='" + dd.ToString() + "'", conn);
                        cmd.Parameters.AddWithValue("@Truck", fw2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    MessageBox.Show("Enter");
                    cmd = new SqlCommand("insert into EntrySummary (Women,Children,Date) Values (@Women, @Children,@Date)", conn);
                    cmd.Parameters.AddWithValue("@Women", textBox9.Text);
                    cmd.Parameters.AddWithValue("@Children", textBox10.Text);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
                    cmd.ExecuteNonQuery();
                    if (textBox2.Text == "Hiace")
                    {
                        hi2 = 1;
                        cmd = new SqlCommand("insert into EntrySummary (Hiace) Values (@Hiace)", conn);
                        cmd.Parameters.AddWithValue("@Hiace", hi2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Truck")
                    {
                        tr2 = 1;
                        cmd = new SqlCommand("insert into EntrySummary (Truck) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", tr2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Car")
                    {
                        cr2 = 1;
                        cmd = new SqlCommand("insert into EntrySummary (Car) Values (@Car)", conn);
                        cmd.Parameters.AddWithValue("@Truck", cr2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Motor Cycle")
                    {
                        mc2 = 1;
                        cmd = new SqlCommand("insert into EntrySummary (MotorCycle) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", mc2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Tractor")
                    {
                        tra2 = 1;
                        cmd = new SqlCommand("insert into EntrySummary (Tractor) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", tra2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Bus")
                    {
                        bu2 = 1;
                        cmd = new SqlCommand("insert into EntrySummary (Bus) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", bu2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "Datsun")
                    {
                        dat2 = 1;
                        cmd = new SqlCommand("insert into EntrySummary (Datsun) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", dat2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else if (textBox2.Text == "FWO")
                    {
                        fw2 = 1;
                        cmd = new SqlCommand("insert into EntrySummary (FWO) Values (@Truck)", conn);
                        cmd.Parameters.AddWithValue("@Truck", fw2.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                conn.Close();


                conn.Open();
                cmd = new SqlCommand("Update AddVeh set EntryTime='" + textBox14.Text + "' , ExitTime='" + null + "' where VehNo='" + textBox1.Text + "'", conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Updated");

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox10.Text == "" || textBox11.Text == "" || textBox12.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "" || textBox8.Text == "" || textBox9.Text == "" )
            {
                MessageBox.Show("Please Fill the Complete Fields");
            }
            else
            {
                MemoryStream stream = new MemoryStream();
                pictureBox1.Image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] pic = stream.ToArray();

                conn.Open();
                cmd = new SqlCommand("Update AddVeh set  VehType=@VehType , Color=@Color , CNIC=@CNIC, DriverName=@DriverName, Father=@Father, PlaceFrom=@PlaceFrom, PlaceTo=@PlaceTo,Male=@Male, Female=@Female, Children=@Children, Remarks=@Remarks, Path=@Path where VehNo='" + textBox1.Text + "'", conn);

                cmd.Parameters.AddWithValue("@VehType", textBox2.Text);
                cmd.Parameters.AddWithValue("@Color", textBox3.Text);
                cmd.Parameters.AddWithValue("@CNIC", textBox4.Text);
                cmd.Parameters.AddWithValue("@DriverName", textBox5.Text);
                cmd.Parameters.AddWithValue("@Father", textBox6.Text);
                cmd.Parameters.AddWithValue("@PlaceFrom", textBox7.Text);
                cmd.Parameters.AddWithValue("@PlaceTo", textBox8.Text);
                cmd.Parameters.AddWithValue("@Male", textBox9.Text);
                cmd.Parameters.AddWithValue("@Female", textBox10.Text);
                cmd.Parameters.AddWithValue("@Children", textBox11.Text);
                cmd.Parameters.AddWithValue("@Remarks", textBox12.Text);
                cmd.Parameters.AddWithValue("@Path", pic);
                cmd.ExecuteNonQuery();
                cmd = new SqlCommand("Update AddVeh set VehType=@VehType , CNIC=@CNIC, DriverName=@DriverName, Father=@Father, Path=@Path where VehNo='" + textBox1.Text + "'", conn);
                cmd.Parameters.AddWithValue("@VehType", textBox2.Text);
                cmd.Parameters.AddWithValue("@CNIC", textBox4.Text);
                cmd.Parameters.AddWithValue("@DriverName", textBox5.Text);
                cmd.Parameters.AddWithValue("@Father", textBox6.Text);
                cmd.Parameters.AddWithValue("@Path", pic);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Record Updated");
                NewMainForm nf = new NewMainForm();
                this.Hide();
                nf.Show();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }

        private void SearchVeh_Load(object sender, EventArgs e)
        {
            AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();
            conn.Open();
            String query = "select DriverName from AddVeh ";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader rr = cmd.ExecuteReader();
            rr.Read();
            while (rr.Read())
                namesCollection.Add(rr["DriverName"].ToString());
            rr.Close();
            textBox16.AutoCompleteMode = AutoCompleteMode.Suggest;
            textBox16.AutoCompleteSource = AutoCompleteSource.CustomSource;
            textBox16.AutoCompleteCustomSource = namesCollection;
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.openFileDialog1.ShowDialog();

            if (this.openFileDialog1.FileName != string.Empty)
            {
                this.pictureBox1.Image = Image.FromFile(this.openFileDialog1.FileName);
            }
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

        private void textBox16_TextChanged(object sender, EventArgs e)
        {
            conn.Open();
            cmd = new SqlCommand("select * from AddVeh where DriverName='" + textBox16.Text + "'", conn);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    VehSearch.Text = dr["VehNo"].ToString();
                    textBox13.Text = dr["CNIC"].ToString();
                }
            }
            dr.Close();
            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Byte[] data = new Byte[0];
            panel2.Visible = true;
            panel1.Visible = false;
            conn.Open();
            cmd = new SqlCommand("Select * from AddVeh where CNIC='" + textBox13.Text + "'", conn);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                textBox1.Text = (dr["VehNo"].ToString());
                textBox2.Text = (dr["VehType"].ToString());
                textBox3.Text = dr["Color"].ToString();
                textBox4.Text = dr["CNIC"].ToString();
                textBox5.Text = dr["DriverName"].ToString();
                textBox6.Text = dr["Father"].ToString();
                textBox7.Text = dr["PlaceFrom"].ToString();
                textBox8.Text = dr["PlaceTo"].ToString();
                textBox9.Text = dr["Male"].ToString();
                textBox10.Text = dr["Female"].ToString();
                textBox11.Text = dr["Children"].ToString();
                textBox12.Text = dr["Remarks"].ToString();
                textBox14.Text = dr["EntryTime"].ToString();
                textBox15.Text = dr["ExitTime"].ToString();
                data = (Byte[])dr["Path"];
                MemoryStream mem = new MemoryStream(data);
                pictureBox1.Image = Image.FromStream(mem);
            }
            conn.Close();
        }
    }
}
