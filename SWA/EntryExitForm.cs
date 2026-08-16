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
    public partial class EntryExitForm : Form
    {
        public EntryExitForm()
        {
            InitializeComponent();
        }

        private void btnEntryDPs_Click(object sender, EventArgs e)
        {
            this.Hide();
            new EntryDps().Show();

        }

        private void btnExitDPs_Click(object sender, EventArgs e)
        {
            this.Hide();
            new ExitDps().Show();
        }

        private void btnUpdateDelete_Click(object sender, EventArgs e)
        {
            this.Hide();
            new UpdateDeleteDPs().Show();

        }

        private void EntryExitForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            new NewMainForm().Show();
        }
    }
}
