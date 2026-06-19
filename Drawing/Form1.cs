using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Drawing
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color color = Color.FromArgb(250,150,130);

            Pen pen = new Pen(color);
            Point[] points = new Point[]
{
    new Point(50, 200),
    new Point(150, 100),
    new Point(250, 200),
    new Point(350, 300),
    new Point(450, 300),
    new Point(450, 150)
}; 

            pen.Width = 10;

            pen.StartCap= System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            //e.Graphics.DrawLine(pen, 100, 50, 200, 150);
            //e.Graphics.DrawRectangle(pen, 300, 100, 200, 200);
            //e.Graphics.DrawEllipse(pen, 200, 100, 200, 200);

            e.Graphics.DrawCurve(pen, points);
            

        }
    }
}
