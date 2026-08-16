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
using System.IO;

namespace SWA
{
    public partial class SampleImages : Form
    {
        public SampleImages()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connection.con("abc")))
            {
                string sql = "select Path from Rahdari";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    int count = 0;
                    //byte[] picdata = null;
                    Image image = null;
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con.Open();
                        string dir = @"D:\Images";
                        MessageBox.Show("Current Directory: " + Directory.GetCurrentDirectory());

                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }

                        Environment.CurrentDirectory = dir;

                        MessageBox.Show("Current Directory: " + Directory.GetCurrentDirectory());
                        SqlDataReader dr = cmd.ExecuteReader();

                        
                        while (dr.Read())
                        {
                            if (dr["Path"] != DBNull.Value)
                            {
                                //MemoryStream stream = new MemoryStream((byte[])dr["Path"]);
                                //image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

                                image = Tasks.GetImageFromBytes((byte[])dr["Path"]);
                                image.Save("image_" + count++.ToString(), System.Drawing.Imaging.ImageFormat.Bmp);
                            }
                        }

                        MessageBox.Show("Created.. " + count.ToString() + " images", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                }
            }
        }
    }
}
