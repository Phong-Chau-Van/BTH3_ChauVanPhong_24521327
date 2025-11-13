using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void lbChuyenNganh_Click(object sender, EventArgs e)
        {
        }

        private void btnXoaChon_Click(object sender, EventArgs e)
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            foreach (var item in lstMonHocChon.Items)
            {
                lstMonHocGoc.Items.Add(item);
            }
            lstMonHocChon.Items.Clear();
            txtMSSV.Focus();
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            if (lstMonHocGoc.SelectedItem != null)
            {
                object selectedMon = lstMonHocGoc.SelectedItem;

                lstMonHocChon.Items.Add(selectedMon);

                lstMonHocGoc.Items.Remove(selectedMon);
            }
        }

        private void btnHuyChon_Click(object sender, EventArgs e)
        {
            if (lstMonHocChon.SelectedItem != null)
            {
                object selectedMon = lstMonHocChon.SelectedItem;
                lstMonHocGoc.Items.Add(selectedMon);
                lstMonHocChon.Items.Remove(selectedMon);
            }
        }

        private void btnLuuThongTin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
        string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ MSSV và Họ Tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            string mssv = txtMSSV.Text;
            string hoTen = txtHoTen.Text;
            string chuyenNganh = cmbChuyenNganh.SelectedItem.ToString();
            string gioiTinh = "";
            if (radNam.Checked)
            {
                gioiTinh = "Nam";
            }
            else if (radNu.Checked)
            {
                gioiTinh = "Nữ";
            }
            string soMon = lstMonHocChon.Items.Count.ToString();
            string[] rowData = { mssv, hoTen, chuyenNganh, gioiTinh, soMon };
            ListViewItem item = new ListViewItem(rowData);
            lvDanhSach.Items.Add(item);
            btnXoaChon_Click(sender, e);
            radNam.Checked = false;
            radNu.Checked = false;
            cmbChuyenNganh.SelectedIndex = -1;
        }

        
    }
}
