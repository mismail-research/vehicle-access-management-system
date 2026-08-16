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

namespace SWA
{
    public partial class NewMainForm : Form
    {
        //SqlDataAdapter da;
        //SqlDataReader dr;
        //DataSet ds;
        //SqlCommand cmd;
        string dd = DateTime.Now.ToString();

        public NewMainForm()
        {
            InitializeComponent();
            timer1_Tick(null, null);
            
        }

        private void Form3_Load(object sender, EventArgs e)
        {

            // pbDps.BackColor = Color.Transparent;
            // pbRahdari.BackColor = Color.Transparent;
        }

        private void pbIndividualBasicDataRecord_Click(object sender, EventArgs e)
        {
            this.Hide();
            Provider.UpdateDeleteEntryExit.Show();
        }

        private void pbDps_Click(object sender, EventArgs e)
        {
            //ADD_DPs ad = new ADD_DPs();
            //this.Hide();
            //ad.Show();
        }

        private void pbRahdari_Click(object sender, EventArgs e)
        {
            //Rahdari ra = new Rahdari();
            //this.Hide();
            //ra.Show();
            this.Hide();
            //Provider.Rahdari.Show();
            Provider.Rahdari1.Show();
        }

        private void pbNewVehicle_Click(object sender, EventArgs e)
        {
            this.Hide();
            Provider.AddVehicle.Show();
            //AddVehicle av = new AddVehicle();
            //this.Hide();
            //av.Show();
        }

        private void pbCnic_Click(object sender, EventArgs e)
        {
            //ReportCNIC rc = new ReportCNIC();
            // SearchRecord rc = new SearchRecord();
            this.Hide();
            Provider.ReportCNIC.Show();
            //rc.Show();
        }

        private void pbWattanCard_Click(object sender, EventArgs e)
        {
            //Report_WattanCard rw = new Report_WattanCard();
            this.Hide();
            Provider.ReportWattanCard.Show();
            //rw.Show();
        }

        private void pbDate_Click(object sender, EventArgs e)
        {
            //DateReport rd = new DateReport();
            //this.Hide();
            //rd.Show();
            this.Hide();
            Provider.DateReport.Show();
        }

        private void pbVillage_Click(object sender, EventArgs e)
        {
            this.Hide();
            Provider.ReportVillage.Show();
        }

        private void pbEntryVehicle_Click(object sender, EventArgs e)
        {
            VehReport vr = new VehReport();
            this.Hide();
            vr.Show();
        }

        private void pbUnverified_Click(object sender, EventArgs e)
        {
            UnverifiedReport ru = new UnverifiedReport();
            this.Hide();
            ru.Show();
        }

        private void pbEntryRahdari_Click(object sender, EventArgs e)
        {
            RahdariReportForm rr = new RahdariReportForm();
            this.Hide();
            rr.Show();
        }

        private void pbExpiredRahdari_Click(object sender, EventArgs e)
        {
            ExpireRahdari er = new ExpireRahdari();
            this.Hide();
            er.Show();
        }

        private void pbVehicleRecord_Click(object sender, EventArgs e)
        {
            #region Previous Code
            //conn.Open();
            //cmd = new SqlCommand("select Date from EntrySummary where Date='" + dd.ToString() + "'", conn);
            //da = new SqlDataAdapter(cmd);
            //ds = new DataSet();
            //da.Fill(ds, "search");
            //int r = Convert.ToInt32(ds.Tables["search"].Rows.Count);
            //if (r > 0)
            //{
            //}
            //else
            //{
            //    cmd = new SqlCommand("insert into EntrySummary (Hiace,Truck,Car,MotorCycle,Tractor,Bus, Datsun,FWO,Women,Children,Date,Men,MilitaryVehicle) Values (@Hiace,@Truck,@Car,@MotorCycle,@Tractor,@Bus, @Datsun,@FWO,@Women,@Children,@Date,@Men,@MilitaryVehicle)", conn);
            //    cmd.Parameters.AddWithValue("@Hiace", "0");
            //    cmd.Parameters.AddWithValue("@Truck", "0");
            //    cmd.Parameters.AddWithValue("@Car", "0");
            //    cmd.Parameters.AddWithValue("@MotorCycle", 0);
            //    cmd.Parameters.AddWithValue("@Tractor", 0);
            //    cmd.Parameters.AddWithValue("@Bus", 0);
            //    cmd.Parameters.AddWithValue("@Datsun", 0);
            //    cmd.Parameters.AddWithValue("@FWO", 0);
            //    cmd.Parameters.AddWithValue("@Women", 0);
            //    cmd.Parameters.AddWithValue("@Children", 0);
            //    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
            //    cmd.Parameters.AddWithValue("@Men", 0);
            //    cmd.Parameters.AddWithValue("@MilitaryVehicle", 0);
            //    cmd.ExecuteNonQuery();
            //}
            //conn.Close();

            //conn.Open();
            //cmd = new SqlCommand("select Date from ExitSummary where Date='" + dd.ToString() + "'", conn);
            //da = new SqlDataAdapter(cmd);
            //ds = new DataSet();
            //da.Fill(ds, "search");
            //int r1 = Convert.ToInt32(ds.Tables["search"].Rows.Count);
            //if (r1 > 0)
            //{
            //}
            //else
            //{
            //    cmd = new SqlCommand("insert into ExitSummary (Hiace,Truck,Car,MotorCycle,Tractor,Bus, Datsun,FWO,Women,Children,Date,Men,MilitaryVehicle) Values (@Hiace,@Truck,@Car,@MotorCycle,@Tractor,@Bus, @Datsun,@FWO,@Women,@Children,@Date,@Men,@MilitaryVehicle)", conn);
            //    cmd.Parameters.AddWithValue("@Hiace", "0");
            //    cmd.Parameters.AddWithValue("@Truck", "0");
            //    cmd.Parameters.AddWithValue("@Car", "0");
            //    cmd.Parameters.AddWithValue("@MotorCycle", 0);
            //    cmd.Parameters.AddWithValue("@Tractor", 0);
            //    cmd.Parameters.AddWithValue("@Bus", 0);
            //    cmd.Parameters.AddWithValue("@Datsun", 0);
            //    cmd.Parameters.AddWithValue("@FWO", 0);
            //    cmd.Parameters.AddWithValue("@Women", 0);
            //    cmd.Parameters.AddWithValue("@Children", 0);
            //    cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString());
            //    cmd.Parameters.AddWithValue("@Men", 0);
            //    cmd.Parameters.AddWithValue("@MilitaryVehicle", 0);
            //    cmd.ExecuteNonQuery();
            //}
            //conn.Close();
            //SearchVeh sv = new SearchVeh();
            //this.Hide();
            //sv.Show();
            #endregion


            #region Code Added by Sherserve
            this.Hide();
            Provider.VehicleManage.Show();
            #endregion
        }

        private void pbSummary_Click(object sender, EventArgs e)
        {
            SummaryForm sf = new SummaryForm();
            this.Hide();
            sf.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ADD_DPs ad = new ADD_DPs();
            this.Hide();
            ad.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void NewMainForm_FormClosed(object sender, FormClosedEventArgs e)
        {

            Application.Exit();
        }
        int slideIndex = 1;
        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (slideIndex)
            {
                case 1:
                    this.pictureBox3.Image = Image.FromFile(@"1.jpg");
                    slideIndex++;
                    break;
                case 2:
                    this.pictureBox3.Image = Image.FromFile(@"Images\2.jpg");
                    slideIndex++;
                    break;
                case 3:
                    this.pictureBox3.Image = Image.FromFile(@"Images\3.jpg");
                    slideIndex++;
                    break;
                case 4:
                    this.pictureBox3.Image = Image.FromFile(@"Images\4.jpg");
                    slideIndex++;
                    break;
                case 5:
                    this.pictureBox3.Image = Image.FromFile(@"Images\5.jpg");
                    slideIndex++;
                    break;
                case 6:
                    this.pictureBox3.Image = Image.FromFile(@"Images\6.jpg");
                    slideIndex++;
                    break;
                case 7:
                    this.pictureBox3.Image = Image.FromFile(@"Images\7.jpg");
                    slideIndex++;
                    break;
                case 8:
                    this.pictureBox3.Image = Image.FromFile(@"Images\8.jpg");
                    slideIndex++;
                    break;
                case 9:
                    this.pictureBox3.Image = Image.FromFile(@"Images\9.jpg");
                    slideIndex++;
                    break;
                case 10:
                    this.pictureBox3.Image = Image.FromFile(@"Images\10.jpg");
                    slideIndex++;
                    break;
                case 11:
                    this.pictureBox3.Image = Image.FromFile(@"Images\11.jpg");
                    slideIndex++;
                    break;
                case 12:
                    this.pictureBox3.Image = Image.FromFile(@"Images\12.jpg");
                    slideIndex++;
                    break;
                case 13:
                    this.pictureBox3.Image = Image.FromFile(@"Images\13.jpg");
                    slideIndex++;
                    break;
                case 14:
                    this.pictureBox3.Image = Image.FromFile(@"Images\14.jpg");
                    slideIndex++;
                    break;
                case 15:
                    this.pictureBox3.Image = Image.FromFile(@"Images\15.jpg");
                    slideIndex++;
                    break;
                case 16:
                    this.pictureBox3.Image = Image.FromFile(@"Images\16.jpg");
                    slideIndex++;
                    break;
                case 17:
                    this.pictureBox3.Image = Image.FromFile(@"Images\17.jpg");
                    slideIndex++;
                    break;
                case 18:
                    this.pictureBox3.Image = Image.FromFile(@"Images\18.jpg");
                    slideIndex++;
                    break;
                case 19:
                    this.pictureBox3.Image = Image.FromFile(@"Images\19.jpg");
                    slideIndex++;
                    break;
                case 20:
                    this.pictureBox3.Image = Image.FromFile(@"Images\20.jpg");
                    slideIndex++;
                    break;
                case 21:
                    this.pictureBox3.Image = Image.FromFile(@"Images\21.jpg");
                    slideIndex++;
                    break;
                case 22:
                    this.pictureBox3.Image = Image.FromFile(@"Images\22.jpg");
                    slideIndex++;
                    break;
                case 23:
                    this.pictureBox3.Image = Image.FromFile(@"Images\23.jpg");
                    slideIndex++;
                    break;
                case 24:
                    this.pictureBox3.Image = Image.FromFile(@"Images\24.jpg");
                    slideIndex++;
                    break;
                default:
                    slideIndex = 1;
                    break;
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            ExitSummaryForm sf = new ExitSummaryForm();
            this.Hide();
            sf.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Provider.Convoy.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void btnAddDps_Click(object sender, EventArgs e)
        {
            new ADD_DPs().Show();
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            new EntryDps().Show();
        }

        private void pbbtnAddDps_Click(object sender, EventArgs e)
        {
            this.Hide();
            Provider.ADD_Dps.Show();
        }

        private void NewMainForm_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Provider.ReportByColor.Show();
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Provider.ReportByColor.Show();
        }
    }
}
