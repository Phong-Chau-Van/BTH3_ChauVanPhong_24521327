namespace Bai9
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grbTTSV = new System.Windows.Forms.GroupBox();
            this.lbMSSV = new System.Windows.Forms.Label();
            this.lbHoTen = new System.Windows.Forms.Label();
            this.lbChuyenNganh = new System.Windows.Forms.Label();
            this.lbGioitinh = new System.Windows.Forms.Label();
            this.lbChonMon = new System.Windows.Forms.Label();
            this.txtMSSV = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lstMonHocGoc = new System.Windows.Forms.ListBox();
            this.lstMonHocChon = new System.Windows.Forms.ListBox();
            this.btnChon = new System.Windows.Forms.Button();
            this.btnHuyChon = new System.Windows.Forms.Button();
            this.btnLuuThongTin = new System.Windows.Forms.Button();
            this.btnXoaChon = new System.Windows.Forms.Button();
            this.lvDanhSach = new System.Windows.Forms.ListView();
            this.cmbChuyenNganh = new System.Windows.Forms.ComboBox();
            this.colMSSV = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colHoTen = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChuyenNganh = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colGioiTinh = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSoMon = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.radNam = new System.Windows.Forms.RadioButton();
            this.radNu = new System.Windows.Forms.RadioButton();
            this.grbTTSV.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbTTSV
            // 
            this.grbTTSV.Controls.Add(this.radNu);
            this.grbTTSV.Controls.Add(this.radNam);
            this.grbTTSV.Controls.Add(this.cmbChuyenNganh);
            this.grbTTSV.Controls.Add(this.btnXoaChon);
            this.grbTTSV.Controls.Add(this.btnLuuThongTin);
            this.grbTTSV.Controls.Add(this.btnHuyChon);
            this.grbTTSV.Controls.Add(this.btnChon);
            this.grbTTSV.Controls.Add(this.lstMonHocChon);
            this.grbTTSV.Controls.Add(this.lstMonHocGoc);
            this.grbTTSV.Controls.Add(this.txtHoTen);
            this.grbTTSV.Controls.Add(this.txtMSSV);
            this.grbTTSV.Controls.Add(this.lbChonMon);
            this.grbTTSV.Controls.Add(this.lbGioitinh);
            this.grbTTSV.Controls.Add(this.lbChuyenNganh);
            this.grbTTSV.Controls.Add(this.lbHoTen);
            this.grbTTSV.Controls.Add(this.lbMSSV);
            this.grbTTSV.Location = new System.Drawing.Point(22, 12);
            this.grbTTSV.Name = "grbTTSV";
            this.grbTTSV.Size = new System.Drawing.Size(708, 306);
            this.grbTTSV.TabIndex = 0;
            this.grbTTSV.TabStop = false;
            this.grbTTSV.Text = "Thong tin sinh vien";
            // 
            // lbMSSV
            // 
            this.lbMSSV.AutoSize = true;
            this.lbMSSV.Location = new System.Drawing.Point(136, 21);
            this.lbMSSV.Name = "lbMSSV";
            this.lbMSSV.Size = new System.Drawing.Size(81, 16);
            this.lbMSSV.TabIndex = 0;
            this.lbMSSV.Text = "Ma sinh vien";
            // 
            // lbHoTen
            // 
            this.lbHoTen.AutoSize = true;
            this.lbHoTen.Location = new System.Drawing.Point(136, 49);
            this.lbHoTen.Name = "lbHoTen";
            this.lbHoTen.Size = new System.Drawing.Size(46, 16);
            this.lbHoTen.TabIndex = 1;
            this.lbHoTen.Text = "Ho ten";
            // 
            // lbChuyenNganh
            // 
            this.lbChuyenNganh.AutoSize = true;
            this.lbChuyenNganh.Location = new System.Drawing.Point(136, 74);
            this.lbChuyenNganh.Name = "lbChuyenNganh";
            this.lbChuyenNganh.Size = new System.Drawing.Size(92, 16);
            this.lbChuyenNganh.TabIndex = 2;
            this.lbChuyenNganh.Text = "Chuyen nganh";
            this.lbChuyenNganh.Click += new System.EventHandler(this.lbChuyenNganh_Click);
            // 
            // lbGioitinh
            // 
            this.lbGioitinh.AutoSize = true;
            this.lbGioitinh.Location = new System.Drawing.Point(136, 102);
            this.lbGioitinh.Name = "lbGioitinh";
            this.lbGioitinh.Size = new System.Drawing.Size(54, 16);
            this.lbGioitinh.TabIndex = 3;
            this.lbGioitinh.Text = "Gioi tinh";
            // 
            // lbChonMon
            // 
            this.lbChonMon.AutoSize = true;
            this.lbChonMon.Location = new System.Drawing.Point(136, 130);
            this.lbChonMon.Name = "lbChonMon";
            this.lbChonMon.Size = new System.Drawing.Size(171, 16);
            this.lbChonMon.TabIndex = 4;
            this.lbChonMon.Text = "Chon cac mon hoc tham gia";
            // 
            // txtMSSV
            // 
            this.txtMSSV.Location = new System.Drawing.Point(271, 15);
            this.txtMSSV.Name = "txtMSSV";
            this.txtMSSV.Size = new System.Drawing.Size(222, 22);
            this.txtMSSV.TabIndex = 5;
            this.txtMSSV.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(271, 43);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(222, 22);
            this.txtHoTen.TabIndex = 6;
            // 
            // lstMonHocGoc
            // 
            this.lstMonHocGoc.FormattingEnabled = true;
            this.lstMonHocGoc.ItemHeight = 16;
            this.lstMonHocGoc.Items.AddRange(new object[] {
            "Co So Du Lieu",
            "He Dieu Hanh",
            "Lap Trinh Truc Quan",
            "Nhap Mon Mang",
            "Thiet Ke Luan Ly So",
            "Kien Truc May Tinh"});
            this.lstMonHocGoc.Location = new System.Drawing.Point(139, 154);
            this.lstMonHocGoc.Name = "lstMonHocGoc";
            this.lstMonHocGoc.Size = new System.Drawing.Size(150, 84);
            this.lstMonHocGoc.TabIndex = 11;
            // 
            // lstMonHocChon
            // 
            this.lstMonHocChon.FormattingEnabled = true;
            this.lstMonHocChon.ItemHeight = 16;
            this.lstMonHocChon.Location = new System.Drawing.Point(373, 154);
            this.lstMonHocChon.Name = "lstMonHocChon";
            this.lstMonHocChon.Size = new System.Drawing.Size(152, 84);
            this.lstMonHocChon.TabIndex = 12;
            // 
            // btnChon
            // 
            this.btnChon.Location = new System.Drawing.Point(313, 169);
            this.btnChon.Name = "btnChon";
            this.btnChon.Size = new System.Drawing.Size(30, 25);
            this.btnChon.TabIndex = 13;
            this.btnChon.Text = ">";
            this.btnChon.UseVisualStyleBackColor = true;
            this.btnChon.Click += new System.EventHandler(this.btnChon_Click);
            // 
            // btnHuyChon
            // 
            this.btnHuyChon.Location = new System.Drawing.Point(313, 200);
            this.btnHuyChon.Name = "btnHuyChon";
            this.btnHuyChon.Size = new System.Drawing.Size(30, 25);
            this.btnHuyChon.TabIndex = 14;
            this.btnHuyChon.Text = "<";
            this.btnHuyChon.UseVisualStyleBackColor = true;
            this.btnHuyChon.Click += new System.EventHandler(this.btnHuyChon_Click);
            // 
            // btnLuuThongTin
            // 
            this.btnLuuThongTin.Location = new System.Drawing.Point(217, 244);
            this.btnLuuThongTin.Name = "btnLuuThongTin";
            this.btnLuuThongTin.Size = new System.Drawing.Size(115, 28);
            this.btnLuuThongTin.TabIndex = 15;
            this.btnLuuThongTin.Text = "Luu thong tin";
            this.btnLuuThongTin.UseVisualStyleBackColor = true;
            this.btnLuuThongTin.Click += new System.EventHandler(this.btnLuuThongTin_Click);
            // 
            // btnXoaChon
            // 
            this.btnXoaChon.Location = new System.Drawing.Point(338, 244);
            this.btnXoaChon.Name = "btnXoaChon";
            this.btnXoaChon.Size = new System.Drawing.Size(139, 28);
            this.btnXoaChon.TabIndex = 16;
            this.btnXoaChon.Text = "Xoa chon";
            this.btnXoaChon.UseVisualStyleBackColor = true;
            this.btnXoaChon.Click += new System.EventHandler(this.btnXoaChon_Click);
            // 
            // lvDanhSach
            // 
            this.lvDanhSach.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMSSV,
            this.colHoTen,
            this.colChuyenNganh,
            this.colGioiTinh,
            this.colSoMon});
            this.lvDanhSach.FullRowSelect = true;
            this.lvDanhSach.HideSelection = false;
            this.lvDanhSach.Location = new System.Drawing.Point(22, 324);
            this.lvDanhSach.Name = "lvDanhSach";
            this.lvDanhSach.Size = new System.Drawing.Size(708, 114);
            this.lvDanhSach.TabIndex = 1;
            this.lvDanhSach.UseCompatibleStateImageBehavior = false;
            this.lvDanhSach.View = System.Windows.Forms.View.Details;
            // 
            // cmbChuyenNganh
            // 
            this.cmbChuyenNganh.FormattingEnabled = true;
            this.cmbChuyenNganh.Items.AddRange(new object[] {
            "He Thong Thong Tin",
            "Ky Thuat Phan Mem",
            "An Toan Thong Tin",
            "Thiet Ke Vi Mach",
            "Ky Thuat May Tinh",
            "Khoa Hoc May Tinh",
            "Thuong Mai Dien Tu",
            "Truyen Thong Da Phuong Tien"});
            this.cmbChuyenNganh.Location = new System.Drawing.Point(271, 71);
            this.cmbChuyenNganh.Name = "cmbChuyenNganh";
            this.cmbChuyenNganh.Size = new System.Drawing.Size(222, 24);
            this.cmbChuyenNganh.TabIndex = 17;
            // 
            // colMSSV
            // 
            this.colMSSV.Text = "MSSV";
            this.colMSSV.Width = 97;
            // 
            // colHoTen
            // 
            this.colHoTen.Text = "Ho Ten";
            this.colHoTen.Width = 185;
            // 
            // colChuyenNganh
            // 
            this.colChuyenNganh.Text = "Chuyen Nganh";
            this.colChuyenNganh.Width = 185;
            // 
            // colGioiTinh
            // 
            this.colGioiTinh.Text = "Gioi Tinh";
            this.colGioiTinh.Width = 163;
            // 
            // colSoMon
            // 
            this.colSoMon.Text = "So Mon";
            // 
            // radNam
            // 
            this.radNam.AutoSize = true;
            this.radNam.Location = new System.Drawing.Point(271, 101);
            this.radNam.Name = "radNam";
            this.radNam.Size = new System.Drawing.Size(57, 20);
            this.radNam.TabIndex = 18;
            this.radNam.TabStop = true;
            this.radNam.Text = "Nam";
            this.radNam.UseVisualStyleBackColor = true;
            // 
            // radNu
            // 
            this.radNu.AutoSize = true;
            this.radNu.Location = new System.Drawing.Point(390, 102);
            this.radNu.Name = "radNu";
            this.radNu.Size = new System.Drawing.Size(45, 20);
            this.radNu.TabIndex = 19;
            this.radNu.TabStop = true;
            this.radNu.Text = "Nu";
            this.radNu.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lvDanhSach);
            this.Controls.Add(this.grbTTSV);
            this.Name = "Form1";
            this.Text = "Form1";
            this.grbTTSV.ResumeLayout(false);
            this.grbTTSV.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbTTSV;
        private System.Windows.Forms.Label lbChonMon;
        private System.Windows.Forms.Label lbGioitinh;
        private System.Windows.Forms.Label lbChuyenNganh;
        private System.Windows.Forms.Label lbHoTen;
        private System.Windows.Forms.Label lbMSSV;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtMSSV;
        private System.Windows.Forms.ListBox lstMonHocChon;
        private System.Windows.Forms.ListBox lstMonHocGoc;
        private System.Windows.Forms.Button btnXoaChon;
        private System.Windows.Forms.Button btnLuuThongTin;
        private System.Windows.Forms.Button btnHuyChon;
        private System.Windows.Forms.Button btnChon;
        private System.Windows.Forms.ListView lvDanhSach;
        private System.Windows.Forms.ComboBox cmbChuyenNganh;
        private System.Windows.Forms.ColumnHeader colMSSV;
        private System.Windows.Forms.ColumnHeader colHoTen;
        private System.Windows.Forms.ColumnHeader colChuyenNganh;
        private System.Windows.Forms.ColumnHeader colGioiTinh;
        private System.Windows.Forms.ColumnHeader colSoMon;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.RadioButton radNam;
    }
}

