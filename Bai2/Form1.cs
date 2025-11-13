using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai2
{
    public partial class Form1 : Form
    {
        private Random rand = new Random();
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int x = rand.Next(0, this.ClientSize.Width - 200);
            int y = rand.Next(0, this.ClientSize.Height - 80);
            PointF drawPoint = new PointF(x, y);

            string textToDraw = "Paint Event";
            using (Font drawFont = new Font("Arial", 16, FontStyle.Bold))
            using (SolidBrush drawBrush = new SolidBrush(Color.Red))
            {
                g.DrawString(textToDraw, drawFont, drawBrush, drawPoint);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Invalidate();
        }
    }
}
