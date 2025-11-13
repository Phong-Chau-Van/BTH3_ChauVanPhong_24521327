using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThemCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoTK.Text) ||
                string.IsNullOrWhiteSpace(txtTenKH.Text) ||
                string.IsNullOrWhiteSpace(txtDchi.Text) ||
                string.IsNullOrWhiteSpace(txtSoTien.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool flag = false;
            foreach (ListViewItem item in lvDanhSach.Items)
            {
                if(item.SubItems[1].Text == txtSoTK.Text)
                {
                    flag = true;
                    // Cập nhật thông tin tài khoản
                    item.SubItems[2].Text = txtTenKH.Text;
                    item.SubItems[3].Text = txtDchi.Text;
                    item.SubItems[4].Text = txtSoTien.Text;
                    MessageBox.Show("Cập nhật thông tin thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            if (!flag)
            {
                // Thêm tài khoản mới
                ListViewItem newItem = new ListViewItem((lvDanhSach.Items.Count + 1).ToString());
                newItem.SubItems.Add(txtSoTK.Text);
                newItem.SubItems.Add(txtTenKH.Text);
                newItem.SubItems.Add(txtDchi.Text);
                newItem.SubItems.Add(txtSoTien.Text);
                lvDanhSach.Items.Add(newItem);
                MessageBox.Show("Thêm tài khoản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            TinhTongtien();
            XoaTextBox();
        }

        private void XoaTextBox()
        {
            txtSoTK.Clear();
            txtSoTien.Clear();
            txtDchi.Clear();
            txtSoTien.Clear();
            txtTenKH.Clear();
        }
        private void TinhTongtien()
        {
            double sum = 0;
            foreach (ListViewItem item in lvDanhSach.Items)
                sum += int.Parse(item.SubItems[4].Text);
            txtTongTien.Text = sum.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoTK.Text))
            {
                MessageBox.Show("Vui long nhap so tai khoang muon xoa!");
            }
            bool flag = true;
            foreach(ListViewItem item in lvDanhSach.Items)
                if (item.SubItems[1].Text == txtSoTK.Text)
                {
                    flag = false;
                    lvDanhSach.Items.Remove(item);
                    MessageBox.Show("Xoa tai khoan thanh cong");
                    TinhTongtien();
                    XoaTextBox();
                    CapNhatLaiSoThuTu();
                }
            if (flag)
                MessageBox.Show("Khong tim thay so tai khoan can xoa");
        }

        private void CapNhatLaiSoThuTu()
        {
            for (int i = 0; i < lvDanhSach.Items.Count; i++)
            {
                // SubItems[0] là cột "STT"
                lvDanhSach.Items[i].SubItems[0].Text = (i + 1).ToString();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count > 0)
            {
                ListViewItem dongChon = lvDanhSach.SelectedItems[0];

                txtSoTK.Text = dongChon.SubItems[1].Text;
                txtTenKH.Text = dongChon.SubItems[2].Text;
                txtDchi.Text = dongChon.SubItems[3].Text;
                txtSoTien.Text = dongChon.SubItems[4].Text;
            }
        }
    }
}
