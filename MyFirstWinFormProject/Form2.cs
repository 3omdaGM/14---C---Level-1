using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFirstWinFormProject
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnFromOne_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Would you wanna open from 1 ?","coniform",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form frm1 = new Form1();
                frm1.ShowDialog();
            }
           
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            Form frm1 = new Form1();
            frm1.Show();
        }

        private void btnEnable_CheckedChanged(object sender, EventArgs e)
        {
            btnFromOne.Enabled = chkEnable.Checked ;
        }
    }
}
