using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai7
{
    public partial class Form1 : Form
    {
        const int Gia_Lo_A = 5000;
        const int Gia_Lo_B = 6500;
        const int Gia_Lo_C = 8000;
        public Form1()
        {
            InitializeComponent();
            
        }

        private void ghe_Click(dynamic sender, EventArgs e)
        {
            var btn = sender as Button; 
            if (btn == null) return;

            if (btn.BackColor == Color.Blue)
            {
                btn.BackColor = Color.White;
            }
            else if (btn.BackColor == Color.White)
            {
                btn.BackColor = Color.Blue;
            }
            else if (btn.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế đã được đặt, vui lòng chọn ghế khác");
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            double Thanh_Tien = 0;
            foreach (Control ctrl in this.Controls)
            {
                var btn = ctrl as Button;
                if (btn != null && btn.BackColor == Color.Blue)
                {
                   btn.BackColor = Color.Yellow; 
                   if (int.Parse(btn.Text) >=1 && int.Parse(btn.Text) <= 5)
                   {
                       Thanh_Tien += Gia_Lo_A;
                   }
                   else if (int.Parse(btn.Text) >= 6 && int.Parse(btn.Text) <= 10)
                   {
                       Thanh_Tien += Gia_Lo_B;
                   }
                   else  Thanh_Tien += Gia_Lo_C;
                   
                }
            }
            txtThanhTien.Text = Thanh_Tien.ToString();

        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            foreach(Control ctrl in this.Controls)
            {
                var btn = ctrl as Button;
                if (btn != null && btn.BackColor == Color.Blue)
                {
                    btn.BackColor = Color.White; 
                }
            }
            txtThanhTien.Text = "0";
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
