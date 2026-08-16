using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWA
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            textBox1.Text = "SWA";
            //textBox2.Text = "asdf";
                       
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "SWA" && textBox2.Text == "asdf")
            {
                this.Hide();
                Provider.MainForm.Show();
            }
            else
            {
                MessageBox.Show("User Name or Password is not Correct....");
            }
        }
    }
}
