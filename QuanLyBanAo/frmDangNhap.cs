using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyBanAo
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string strCon = @"Data Source=.;Initial Catalog=QLBanAo;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection con = new SqlConnection(strCon))
            {
                try
                {
                    con.Open();
                    // Truy vấn lấy Chức vụ dựa vào Mã NV và Số điện thoại (dùng làm mật khẩu)
                    string sql = "SELECT ChucVu FROM NhanVien WHERE MaNV = @MaNV AND SoDienThoai = @SDT";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@MaNV", txtTaiKhoan.Text);
                    cmd.Parameters.AddWithValue("@SDT", txtMatKhau.Text);

                    // Thực thi và lấy kết quả Chức vụ
                    object kq = cmd.ExecuteScalar();

                    if (kq != null) // Nếu tìm thấy nhân viên
                    {
                        string chucVu = kq.ToString();
                        MessageBox.Show("Đăng nhập thành công với quyền: " + chucVu, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Mở Form1 và truyền chức vụ sang
                        Form1 frm = new Form1(chucVu);
                        frm.Show();

                        // Ẩn form đăng nhập đi
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message);
                }
            }
        }
    }
}
