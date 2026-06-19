using PictureBox_Exercise.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PictureBox_Exercise
{
    public partial class frmCars : Form
    {
        public frmCars()
        {
            InitializeComponent();
        }

        private void frmCars_Load(object sender, EventArgs e)
        {

        }

        private void rdbBmw_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.bmw;
            lblTitle.Text = ((RadioButton)sender).Tag.ToString();
            //lblTitle.Text = Convert.ToString(rdbBmw.Tag);
        }

        private void rdbTesla_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.tesla;
            lblTitle.Text = ((RadioButton)sender).Tag.ToString();
            //lblTitle.Text = Convert.ToString(rdbTesla.Tag);
        }

        private void rdbAudi_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.audi;
            lblTitle.Text = ((RadioButton)sender).Tag.ToString();
            //lblTitle.Text = Convert.ToString(rdbAudi.Tag);
        }

        private void rdbMercedes_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.mercedesjpg;
            lblTitle.Text = ((RadioButton)sender).Tag.ToString();
            //lblTitle.Text = Convert.ToString(rdbMercedes.Tag);
        }

        private void rdbBugatti_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.bugatti;
            lblTitle.Text = ((RadioButton)sender).Tag.ToString();
            //lblTitle.Text = Convert.ToString(rdbBugatti.Tag);
        }

        private void rdbFerrari_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.ferrari;
            lblTitle.Text = ((RadioButton)sender).Tag.ToString();
            //lblTitle.Text = Convert.ToString(rdbFerrari.Tag);
        }

        private void rdbLamborghini_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.lamborghini;
            lblTitle.Text = ((RadioButton)sender).Tag.ToString();
            //lblTitle.Text = Convert.ToString(rdbLamborghini.Tag);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
