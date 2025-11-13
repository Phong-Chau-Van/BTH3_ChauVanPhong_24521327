using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai6
{
    public partial class Form1 : Form
    {
        double operand1 = 0;    
        string operation = "";    
        bool isNewEntry = true;
        double memoryValue = 0;
        public Form1()
        {
            InitializeComponent();
            txtDisplay.Text = "0";
        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string so = button.Text;
            if (this.isNewEntry == true)
            {
                txtDisplay.Text = so;
                this.isNewEntry = false; 
            }
            else
            {
                if (txtDisplay.Text == "0")
                {
                    txtDisplay.Text = so;
                }
                else
                {
                    txtDisplay.Text = txtDisplay.Text + so;
                }
            }
        }

        private void operatorButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            this.operand1 = double.Parse(txtDisplay.Text);
            this.operation = button.Text;
            this.isNewEntry = true;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            double operand2 = double.Parse(txtDisplay.Text);
            double result = 0;
            switch (this.operation)
            {
                case "+":
                    result = this.operand1 + operand2;
                    break;
                case "-":
                    result = this.operand1 - operand2;
                    break;
                case "*":
                    result = this.operand1 * operand2;
                    break;
                case "/":
                    if (operand2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero!");
                        result = 0; 
                    }
                    else
                    {
                        result = this.operand1 / operand2;
                    }
                    break;
            }


            txtDisplay.Text = result.ToString();
            this.operand1 = 0;
            this.operation = "";
            this.isNewEntry = true;
        
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            this.operand1 = 0;
            this.operation = "";
            this.isNewEntry = true;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            this.isNewEntry = true;
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double currentValue = double.Parse(txtDisplay.Text);
            if (currentValue >= 0)
            {
                double result = Math.Sqrt(currentValue);
                txtDisplay.Text = result.ToString();
                this.isNewEntry = true; 
            }
            else
            {
                txtDisplay.Text = "Error";
            }
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            double currentValue = double.Parse(txtDisplay.Text);
            currentValue = -currentValue; 
            txtDisplay.Text = currentValue.ToString();
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (this.isNewEntry)
            {
                txtDisplay.Text = "0.";
                this.isNewEntry = false;
            }
            else if (txtDisplay.Text.Contains(".") == false)
            {
                txtDisplay.Text = txtDisplay.Text + ".";
            }
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (!this.isNewEntry)
            {
                if (txtDisplay.Text.Length > 1)
                {
                    txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
                }
                else
                {
                    // Nếu chỉ còn 1 số (hoặc dấu "-"), reset về "0"
                    txtDisplay.Text = "0";
                    this.isNewEntry = true;
                }
            }
        }

        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            double currentValue = double.Parse(txtDisplay.Text);

            if (currentValue == 0)
            {
                txtDisplay.Text = "Khong the chia cho 0";
            }
            else
            {
                double result = 1.0 / currentValue;
                txtDisplay.Text = result.ToString();
            }
            this.isNewEntry = true;
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.operation))
            {
                double percentValue = double.Parse(txtDisplay.Text);

                double result = (this.operand1 * percentValue) / 100.0;

                txtDisplay.Text = result.ToString();

            }
        }

        private void btnMS_Click(object sender, EventArgs e)
        {
            this.memoryValue = double.Parse(txtDisplay.Text);

            this.isNewEntry = true;
        }

        private void btnMplus_Click(object sender, EventArgs e)
        {
            this.memoryValue += double.Parse(txtDisplay.Text);

            this.isNewEntry = true;
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = this.memoryValue.ToString();

            this.isNewEntry = true;
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            this.memoryValue = 0;
        }
    }
}
