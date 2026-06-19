using ComboBox_Exercise.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComboBox_Exercise
{
    public partial class frmCars : Form
    {
        public frmCars()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.Text)
            {
                case "Audi":
                    PbCar.Image = Resources.audi;
                    break;

                case "Bmw":
                    PbCar.Image = Resources.bmw;
                    break;

                case "Bugatti":
                    PbCar.Image = Resources.bugatti;
                    break;

                case "Ferrari":
                    PbCar.Image = Resources.ferrari;
                    break;

                case "Jeep":
                    PbCar.Image = Resources.jeep;
                    break;

                case "Lamborghini":
                    PbCar.Image = Resources.lamborghini;
                    break;

                case "Lancer":
                    PbCar.Image = Resources.lancer;
                    break;

                case "Mercedes":
                    PbCar.Image = Resources.mercedesjpg;
                    break;

                case "Tesla":
                    PbCar.Image = Resources.tesla;
                    break;

                case "Toyota":
                    PbCar.Image = Resources.toyota;
                    break;

                case "Verna":
                    PbCar.Image = Resources.verna;
                    break;
            }

        }

        private void frmCars_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }
    }
}
