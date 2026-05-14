namespace QuanLyBanAo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            SanPham = new TabPage();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtMaLoai = new TextBox();
            MaLoai = new Label();
            txtSoLuongTon = new TextBox();
            SoLuongTon = new Label();
            txtDonGia = new TextBox();
            DonGIa = new Label();
            txtMauSac = new TextBox();
            MauSac = new Label();
            txtSizeAo = new TextBox();
            label1 = new Label();
            SizeAo = new Label();
            txtTenSP = new TextBox();
            TenSP = new Label();
            txtMaSP = new TextBox();
            MaSP = new Label();
            dgvSanPham = new DataGridView();
            tpLoaiAo = new TabPage();
            dgvLoaiAo = new DataGridView();
            tpKhachHang = new TabPage();
            dgvKhachHang = new DataGridView();
            tpNhanVien = new TabPage();
            dgvNhanVien = new DataGridView();
            tpNhaCungCap = new TabPage();
            dgvNhaCungCap = new DataGridView();
            tpHoaDon = new TabPage();
            dgvHoaDon = new DataGridView();
            tpChiTietHoaDon = new TabPage();
            dgvChiTietHoaDon = new DataGridView();
            tabControl1.SuspendLayout();
            SanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            tpLoaiAo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiAo).BeginInit();
            tpKhachHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            tpNhanVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            tpNhaCungCap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhaCungCap).BeginInit();
            tpHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            tpChiTietHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(SanPham);
            tabControl1.Controls.Add(tpLoaiAo);
            tabControl1.Controls.Add(tpKhachHang);
            tabControl1.Controls.Add(tpNhanVien);
            tabControl1.Controls.Add(tpNhaCungCap);
            tabControl1.Controls.Add(tpHoaDon);
            tabControl1.Controls.Add(tpChiTietHoaDon);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(5, 6, 5, 6);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1300, 900);
            tabControl1.TabIndex = 0;
            // 
            // SanPham
            // 
            SanPham.Controls.Add(btnXoa);
            SanPham.Controls.Add(btnSua);
            SanPham.Controls.Add(btnThem);
            SanPham.Controls.Add(txtMaLoai);
            SanPham.Controls.Add(MaLoai);
            SanPham.Controls.Add(txtSoLuongTon);
            SanPham.Controls.Add(SoLuongTon);
            SanPham.Controls.Add(txtDonGia);
            SanPham.Controls.Add(DonGIa);
            SanPham.Controls.Add(txtMauSac);
            SanPham.Controls.Add(MauSac);
            SanPham.Controls.Add(txtSizeAo);
            SanPham.Controls.Add(label1);
            SanPham.Controls.Add(SizeAo);
            SanPham.Controls.Add(txtTenSP);
            SanPham.Controls.Add(TenSP);
            SanPham.Controls.Add(txtMaSP);
            SanPham.Controls.Add(MaSP);
            SanPham.Controls.Add(dgvSanPham);
            SanPham.Location = new Point(8, 46);
            SanPham.Margin = new Padding(5, 6, 5, 6);
            SanPham.Name = "SanPham";
            SanPham.Size = new Size(1284, 846);
            SanPham.TabIndex = 0;
            SanPham.Text = "Sản Phẩm";
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.IndianRed;
            btnXoa.Font = new Font("Book Antiqua", 13.875F, FontStyle.Bold);
            btnXoa.Location = new Point(579, 616);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(150, 46);
            btnXoa.TabIndex = 18;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Book Antiqua", 13.875F, FontStyle.Bold);
            btnSua.Location = new Point(279, 616);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(150, 46);
            btnSua.TabIndex = 17;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.Highlight;
            btnThem.Font = new Font("Book Antiqua", 13.875F, FontStyle.Bold);
            btnThem.Location = new Point(15, 616);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 46);
            btnThem.TabIndex = 16;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtMaLoai
            // 
            txtMaLoai.Location = new Point(1078, 484);
            txtMaLoai.Name = "txtMaLoai";
            txtMaLoai.Size = new Size(128, 39);
            txtMaLoai.TabIndex = 15;
            // 
            // MaLoai
            // 
            MaLoai.AutoSize = true;
            MaLoai.Location = new Point(1078, 449);
            MaLoai.Name = "MaLoai";
            MaLoai.Size = new Size(91, 32);
            MaLoai.TabIndex = 14;
            MaLoai.Text = "MaLoai";
            // 
            // txtSoLuongTon
            // 
            txtSoLuongTon.Location = new Point(911, 484);
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.Size = new Size(161, 39);
            txtSoLuongTon.TabIndex = 13;
            // 
            // SoLuongTon
            // 
            SoLuongTon.AutoSize = true;
            SoLuongTon.Location = new Point(908, 449);
            SoLuongTon.Name = "SoLuongTon";
            SoLuongTon.Size = new Size(147, 32);
            SoLuongTon.TabIndex = 12;
            SoLuongTon.Text = "SoLuongTon";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(705, 484);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(200, 39);
            txtDonGia.TabIndex = 11;
            // 
            // DonGIa
            // 
            DonGIa.AutoSize = true;
            DonGIa.Location = new Point(705, 449);
            DonGIa.Name = "DonGIa";
            DonGIa.Size = new Size(93, 32);
            DonGIa.TabIndex = 10;
            DonGIa.Text = "DonGIa";
            // 
            // txtMauSac
            // 
            txtMauSac.Location = new Point(495, 484);
            txtMauSac.Name = "txtMauSac";
            txtMauSac.Size = new Size(200, 39);
            txtMauSac.TabIndex = 9;
            // 
            // MauSac
            // 
            MauSac.AutoSize = true;
            MauSac.Location = new Point(495, 449);
            MauSac.Name = "MauSac";
            MauSac.Size = new Size(98, 32);
            MauSac.TabIndex = 8;
            MauSac.Text = "MauSac";
            // 
            // txtSizeAo
            // 
            txtSizeAo.Location = new Point(348, 484);
            txtSizeAo.Name = "txtSizeAo";
            txtSizeAo.Size = new Size(141, 39);
            txtSizeAo.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(343, 449);
            label1.Name = "label1";
            label1.Size = new Size(86, 32);
            label1.TabIndex = 6;
            label1.Text = "SizeAo";
            // 
            // SizeAo
            // 
            SizeAo.AutoSize = true;
            SizeAo.Location = new Point(355, 449);
            SizeAo.Name = "SizeAo";
            SizeAo.Size = new Size(0, 32);
            SizeAo.TabIndex = 5;
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(142, 484);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(200, 39);
            txtTenSP.TabIndex = 4;
            // 
            // TenSP
            // 
            TenSP.AutoSize = true;
            TenSP.Location = new Point(140, 449);
            TenSP.Name = "TenSP";
            TenSP.Size = new Size(78, 32);
            TenSP.TabIndex = 3;
            TenSP.Text = "TenSP";
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(0, 484);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(136, 39);
            txtMaSP.TabIndex = 2;
            // 
            // MaSP
            // 
            MaSP.AutoSize = true;
            MaSP.Location = new Point(4, 449);
            MaSP.Name = "MaSP";
            MaSP.Size = new Size(74, 32);
            MaSP.TabIndex = 1;
            MaSP.Text = "MaSP";
            MaSP.Click += label1_Click;
            // 
            // dgvSanPham
            // 
            dgvSanPham.ColumnHeadersHeight = 46;
            dgvSanPham.Location = new Point(0, 0);
            dgvSanPham.Margin = new Padding(5, 6, 5, 6);
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.RowHeadersWidth = 82;
            dgvSanPham.Size = new Size(1278, 422);
            dgvSanPham.TabIndex = 0;
            // 
            // tpLoaiAo
            // 
            tpLoaiAo.Controls.Add(dgvLoaiAo);
            tpLoaiAo.Location = new Point(8, 46);
            tpLoaiAo.Margin = new Padding(5, 6, 5, 6);
            tpLoaiAo.Name = "tpLoaiAo";
            tpLoaiAo.Size = new Size(1284, 846);
            tpLoaiAo.TabIndex = 1;
            tpLoaiAo.Text = "Loại Áo";
            // 
            // dgvLoaiAo
            // 
            dgvLoaiAo.ColumnHeadersHeight = 46;
            dgvLoaiAo.Dock = DockStyle.Fill;
            dgvLoaiAo.Location = new Point(0, 0);
            dgvLoaiAo.Margin = new Padding(5, 6, 5, 6);
            dgvLoaiAo.Name = "dgvLoaiAo";
            dgvLoaiAo.RowHeadersWidth = 82;
            dgvLoaiAo.Size = new Size(1284, 846);
            dgvLoaiAo.TabIndex = 0;
            // 
            // tpKhachHang
            // 
            tpKhachHang.Controls.Add(dgvKhachHang);
            tpKhachHang.Location = new Point(8, 46);
            tpKhachHang.Margin = new Padding(5, 6, 5, 6);
            tpKhachHang.Name = "tpKhachHang";
            tpKhachHang.Size = new Size(1284, 846);
            tpKhachHang.TabIndex = 2;
            tpKhachHang.Text = "Khách Hàng";
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.ColumnHeadersHeight = 46;
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.Location = new Point(0, 0);
            dgvKhachHang.Margin = new Padding(5, 6, 5, 6);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.RowHeadersWidth = 82;
            dgvKhachHang.Size = new Size(1284, 846);
            dgvKhachHang.TabIndex = 0;
            // 
            // tpNhanVien
            // 
            tpNhanVien.Controls.Add(dgvNhanVien);
            tpNhanVien.Location = new Point(8, 46);
            tpNhanVien.Margin = new Padding(5, 6, 5, 6);
            tpNhanVien.Name = "tpNhanVien";
            tpNhanVien.Size = new Size(1284, 846);
            tpNhanVien.TabIndex = 3;
            tpNhanVien.Text = "Nhân Viên";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.ColumnHeadersHeight = 46;
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.Location = new Point(0, 0);
            dgvNhanVien.Margin = new Padding(5, 6, 5, 6);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.RowHeadersWidth = 82;
            dgvNhanVien.Size = new Size(1284, 846);
            dgvNhanVien.TabIndex = 0;
            // 
            // tpNhaCungCap
            // 
            tpNhaCungCap.Controls.Add(dgvNhaCungCap);
            tpNhaCungCap.Location = new Point(8, 46);
            tpNhaCungCap.Margin = new Padding(5, 6, 5, 6);
            tpNhaCungCap.Name = "tpNhaCungCap";
            tpNhaCungCap.Size = new Size(1284, 846);
            tpNhaCungCap.TabIndex = 4;
            tpNhaCungCap.Text = "Nhà Cung Cấp";
            // 
            // dgvNhaCungCap
            // 
            dgvNhaCungCap.ColumnHeadersHeight = 46;
            dgvNhaCungCap.Dock = DockStyle.Fill;
            dgvNhaCungCap.Location = new Point(0, 0);
            dgvNhaCungCap.Margin = new Padding(5, 6, 5, 6);
            dgvNhaCungCap.Name = "dgvNhaCungCap";
            dgvNhaCungCap.RowHeadersWidth = 82;
            dgvNhaCungCap.Size = new Size(1284, 846);
            dgvNhaCungCap.TabIndex = 0;
            // 
            // tpHoaDon
            // 
            tpHoaDon.Controls.Add(dgvHoaDon);
            tpHoaDon.Location = new Point(8, 46);
            tpHoaDon.Margin = new Padding(5, 6, 5, 6);
            tpHoaDon.Name = "tpHoaDon";
            tpHoaDon.Size = new Size(1284, 846);
            tpHoaDon.TabIndex = 5;
            tpHoaDon.Text = "Hóa Đơn";
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.ColumnHeadersHeight = 46;
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.Location = new Point(0, 0);
            dgvHoaDon.Margin = new Padding(5, 6, 5, 6);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.RowHeadersWidth = 82;
            dgvHoaDon.Size = new Size(1284, 846);
            dgvHoaDon.TabIndex = 0;
            // 
            // tpChiTietHoaDon
            // 
            tpChiTietHoaDon.Controls.Add(dgvChiTietHoaDon);
            tpChiTietHoaDon.Location = new Point(8, 46);
            tpChiTietHoaDon.Margin = new Padding(5, 6, 5, 6);
            tpChiTietHoaDon.Name = "tpChiTietHoaDon";
            tpChiTietHoaDon.Size = new Size(1284, 846);
            tpChiTietHoaDon.TabIndex = 6;
            tpChiTietHoaDon.Text = "Chi Tiết Hóa Đơn";
            // 
            // dgvChiTietHoaDon
            // 
            dgvChiTietHoaDon.ColumnHeadersHeight = 46;
            dgvChiTietHoaDon.Dock = DockStyle.Fill;
            dgvChiTietHoaDon.Location = new Point(0, 0);
            dgvChiTietHoaDon.Margin = new Padding(5, 6, 5, 6);
            dgvChiTietHoaDon.Name = "dgvChiTietHoaDon";
            dgvChiTietHoaDon.RowHeadersWidth = 82;
            dgvChiTietHoaDon.Size = new Size(1284, 846);
            dgvChiTietHoaDon.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 900);
            Controls.Add(tabControl1);
            Margin = new Padding(5, 6, 5, 6);
            Name = "Form1";
            Text = "Hệ Thống Quản Lý Cửa Hàng Thời Trang";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            SanPham.ResumeLayout(false);
            SanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            tpLoaiAo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoaiAo).EndInit();
            tpKhachHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            tpNhanVien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            tpNhaCungCap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhaCungCap).EndInit();
            tpHoaDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            tpChiTietHoaDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage SanPham;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.TabPage tpLoaiAo;
        private System.Windows.Forms.DataGridView dgvLoaiAo;
        private System.Windows.Forms.TabPage tpKhachHang;
        private System.Windows.Forms.DataGridView dgvKhachHang;
        private System.Windows.Forms.TabPage tpNhanVien;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.TabPage tpNhaCungCap;
        private System.Windows.Forms.DataGridView dgvNhaCungCap;
        private System.Windows.Forms.TabPage tpHoaDon;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.TabPage tpChiTietHoaDon;
        private System.Windows.Forms.DataGridView dgvChiTietHoaDon;
        private Label MaSP;
        private TextBox txtMaSP;
        private Label TenSP;
        private Label SizeAo;
        private TextBox txtTenSP;
        private TextBox txtSizeAo;
        private Label label1;
        private Label SoLuongTon;
        private TextBox txtDonGia;
        private Label DonGIa;
        private TextBox txtMauSac;
        private Label MauSac;
        private TextBox txtSoLuongTon;
        private TextBox txtMaLoai;
        private Label MaLoai;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
    }
}