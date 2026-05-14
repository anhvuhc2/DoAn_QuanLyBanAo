using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyBanAo
{
    public partial class Form1 : Form
    {
        string strCon = @"Data Source=.;Initial Catalog=QLBanAo;Integrated Security=True;TrustServerCertificate=True";

        string quyenHan = ""; // Tạo biến lưu chức vụ

        // Sửa lại hàm khởi tạo để nhận chức vụ
        public Form1(string chucVu)
        {
            InitializeComponent();
            quyenHan = chucVu;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            
            // PHÂN QUYỀN DỮ LIỆU
            // Nếu là Bán hàng thì khóa 3 nút Thêm, Sửa, Xóa
            if (quyenHan == "Bán hàng")
            {
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
            }
            else if (quyenHan == "Quản lý")
            {
                btnThem.Enabled = true;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            using (SqlConnection con = new SqlConnection(strCon))
            {
                try
                {
                    con.Open();
                    LoadToGrid("SELECT * FROM LoaiAo", dgvLoaiAo, con);
                    LoadToGrid("SELECT * FROM SanPham", dgvSanPham, con);
                    LoadToGrid("SELECT * FROM KhachHang", dgvKhachHang, con);
                    LoadToGrid("SELECT * FROM NhanVien", dgvNhanVien, con);
                    LoadToGrid("SELECT * FROM NhaCungCap", dgvNhaCungCap, con);
                    LoadToGrid("SELECT * FROM HoaDon", dgvHoaDon, con);
                    LoadToGrid("SELECT * FROM ChiTietHoaDon", dgvChiTietHoaDon, con);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối SQL: " + ex.Message);
                }
            }
            // Sau khi phân quyền xong mới kết nối CSDL và nạp bảng
            using (SqlConnection con = new SqlConnection(strCon))
            {
                try
                {
                    con.Open();
                    LoadToGrid("SELECT * FROM LoaiAo", dgvLoaiAo, con);
                    // ... (các dòng LoadToGrid khác của bạn giữ nguyên)
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối SQL: " + ex.Message);
                }
            }
        }
           
        

        void LoadToGrid(string sql, DataGridView dgv, SqlConnection con)
        {
            SqlDataAdapter sda = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dgv.DataSource = dt;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            {
                try
                {
                    con.Open();
                    // Câu lệnh INSERT sử dụng tham số (@)
                    string sqlInsert = "INSERT INTO SanPham (MaSP, TenSP, SizeAo, MauSac, DonGia, SoLuongTon, MaLoai) " +
                                       "VALUES (@MaSP, @TenSP, @SizeAo, @MauSac, @DonGia, @SoLuongTon, @MaLoai)";

                    SqlCommand cmd = new SqlCommand(sqlInsert, con);

                    // Gắn dữ liệu từ các ô TextBox vào tham số
                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text);
                    cmd.Parameters.AddWithValue("@SizeAo", txtSizeAo.Text);
                    cmd.Parameters.AddWithValue("@MauSac", txtMauSac.Text);
                    cmd.Parameters.AddWithValue("@DonGia", txtDonGia.Text);
                    cmd.Parameters.AddWithValue("@SoLuongTon", txtSoLuongTon.Text);
                    cmd.Parameters.AddWithValue("@MaLoai", txtMaLoai.Text); // Mã loại phải có sẵn trong bảng LoaiAo (vd: L01)

                    // Thực thi câu lệnh
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mấu chốt để dữ liệu TỰ ĐỘNG CHỚP LÊN BẢNG LƯỚI
                    LoadToGrid("SELECT * FROM SanPham", dgvSanPham, con);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Báo Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            {
                try
                {
                    con.Open();
                    // Câu lệnh UPDATE cập nhật theo MaSP
                    string sqlUpdate = "UPDATE SanPham SET TenSP=@TenSP, SizeAo=@SizeAo, MauSac=@MauSac, DonGia=@DonGia, SoLuongTon=@SoLuongTon, MaLoai=@MaLoai WHERE MaSP=@MaSP";

                    SqlCommand cmd = new SqlCommand(sqlUpdate, con);

                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text);
                    cmd.Parameters.AddWithValue("@SizeAo", txtSizeAo.Text);
                    cmd.Parameters.AddWithValue("@MauSac", txtMauSac.Text);
                    cmd.Parameters.AddWithValue("@DonGia", txtDonGia.Text);
                    cmd.Parameters.AddWithValue("@SoLuongTon", txtSoLuongTon.Text);
                    cmd.Parameters.AddWithValue("@MaLoai", txtMaLoai.Text);

                    int kq = cmd.ExecuteNonQuery(); // Trả về số dòng bị ảnh hưởng
                    if (kq > 0)
                    {
                        MessageBox.Show("Cập nhật thành công!", "Thông báo");
                        LoadToGrid("SELECT * FROM SanPham", dgvSanPham, con); // Refresh lại bảng
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy Mã SP này để sửa!", "Thông báo");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Báo Lỗi");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Hiện hộp thoại cảnh báo trước khi xóa
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(strCon))
                {
                    try
                    {
                        con.Open();
                        string sqlDelete = "DELETE FROM SanPham WHERE MaSP=@MaSP";
                        SqlCommand cmd = new SqlCommand(sqlDelete, con);

                        // Xóa thì chỉ cần biết mã SP là đủ
                        cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text);

                        int kq = cmd.ExecuteNonQuery();
                        if (kq > 0)
                        {
                            MessageBox.Show("Xóa thành công!", "Thông báo");
                            LoadToGrid("SELECT * FROM SanPham", dgvSanPham, con); // Refresh lại bảng
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy Mã SP này để xóa!", "Thông báo");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể xóa! Sản phẩm này có thể đã tồn tại trong Hóa Đơn.\nLỗi chi tiết: " + ex.Message, "Lỗi Ràng Buộc Khóa Ngoại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}