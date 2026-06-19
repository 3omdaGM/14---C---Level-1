using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyTest
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Plz Enter Your name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               e.Cancel = true;
                txtName.Focus();
                errorProvider1.SetError(txtName, "Plz Enter Your name");
            }
            else
            {
                e.Cancel= false;
                errorProvider1.SetError(txtName, "");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPass_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Plz Enter Your Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
                txtPass.Focus();
                errorProvider1.SetError(txtPass, "Plz Enter Your Password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPass, "");
            }

        }
       Form frmDashboard = new Form4();
        private void btnLogin_Click(object sender, EventArgs e)
        {
            frmDashboard.ShowDialog();
        }
    }
}
