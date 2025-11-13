using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2;
            bool isNum1 = double.TryParse(textBox1.Text, out num1);
            bool isNum2 = double.TryParse(textBox2.Text, out num2);

            if (isNum1 && isNum2)
            {
                double sum = num1 + num2;
                textBox3.Text = sum.ToString();
            }
            else
            {
                MessageBox.Show("Vui long nhap so hop le.");
                textBox3.Text = "Error";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double num1, num2;
            bool isNum1 = double.TryParse(textBox1.Text, out num1);
            bool isNum2 = double.TryParse(textBox2.Text, out num2);

            if (isNum1 && isNum2)
            {
                double rs = num1 - num2;
                textBox3.Text = rs.ToString();
            }
            else
            {
                MessageBox.Show("Vui long nhap so hop le.");
                textBox3.Text = "Error";
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            double num1, num2;
            bool isNum1 = double.TryParse(textBox1.Text, out num1);
            bool isNum2 = double.TryParse(textBox2.Text, out num2);

            if (isNum1 && isNum2)
            {
                double rs = num1 * num2;
                textBox3.Text = rs.ToString();
            }
            else
            {
                MessageBox.Show("Vui long nhap so hop le.");
                textBox3.Text = "Error";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double num1, num2;
            bool isNum1 = double.TryParse(textBox1.Text, out num1);
            bool isNum2 = double.TryParse(textBox2.Text, out num2);

            if (isNum1 && isNum2)
            {
                if (num2 == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!");
                    textBox3.Text = "Lỗi chia cho 0";
                }
                else
                {
                    double rs = num1 / num2;
                    textBox3.Text = rs.ToString();
                }
                    
            }
            else
            {
                MessageBox.Show("Vui long nhap so hop le.");
                textBox3.Text = "Error";
            }
        }
    }
}
