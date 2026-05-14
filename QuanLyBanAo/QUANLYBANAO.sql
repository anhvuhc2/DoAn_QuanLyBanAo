
-- 1. Tạo mới Database
CREATE DATABASE QLBanAo;
GO
USE QLBanAo;
GO
-- 2. Tạo các bảng
-- Tạo bảng Loại áo

CREATE TABLE LoaiAo (
    MaLoai VARCHAR(10) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

--Tạo bảng Nhà cung cấp
CREATE TABLE NhaCungCap (
    MaNCC VARCHAR(10) PRIMARY KEY,
    TenNCC NVARCHAR(100),
    DiaChi NVARCHAR(200),
    SoDienThoai VARCHAR(15)
);
-- Tạo bảng khách hàng
CREATE TABLE KhachHang (
    MaKH VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15),
    DiaChi NVARCHAR(200),
    Email VARCHAR(100) UNIQUE
);

--Tạo bảng Nhân viên
CREATE TABLE NhanVien (
    MaNV VARCHAR(10) PRIMARY KEY,
    HoTenNV NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(50),
    SoDienThoai VARCHAR(15)
);
-- Tạo bảng Sản phẩm
CREATE TABLE SanPham (
    MaSP VARCHAR(10) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    SizeAo VARCHAR(10),
    MauSac NVARCHAR(50),
    DonGia MONEY CHECK (DonGia > 0),
    SoLuongTon INT CHECK (SoLuongTon >= 0),
    MaLoai VARCHAR(10),
    FOREIGN KEY (MaLoai) REFERENCES LoaiAo(MaLoai)
);

--Tạo bảng Hóa đơn
CREATE TABLE HoaDon (
    MaHD VARCHAR(10) PRIMARY KEY,
    NgayLap DATETIME DEFAULT GETDATE(),
    MaKH VARCHAR(10),
    MaNV VARCHAR(10),
    TongTien MONEY,
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- Tạo bảng Chi tiết Hóa đơn
CREATE TABLE ChiTietHoaDon (
    MaHD VARCHAR(10),
    MaSP VARCHAR(10),
    SoLuong INT CHECK (SoLuong > 0),
    DonGia MONEY,
    PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

-- 3. CHÈN DỮ LIỆU MẪU (Theo đúng thứ tự cha -> con)

-- Nhóm 1: Các bảng danh mục gốc
INSERT INTO LoaiAo VALUES ('L01', N'Áo Thun'), ('L02', N'Áo Sơ Mi'), ('L03', N'Áo Khoác'), ('L04', N'Áo Polo'), ('L05', N'Áo Hoodie');

INSERT INTO NhaCungCap VALUES ('NCC01', N'Xưởng HN', N'Hà Nội', '0912345678'), ('NCC02', N'Kho SG', N'TP.HCM', '0988776655'), ('NCC03', N'Dệt May Việt', N'Bình Dương', '0243334455'), ('NCC04', N'Thời Trang XK', N'Đà Nẵng', '0905123456'), ('NCC05', N'Xưởng Polo', N'Hà Nội', '0944556677');

INSERT INTO KhachHang VALUES ('KH01', N'Nguyễn Văn An', '0331234567', N'Hà Nội', 'an@gmail.com'), ('KH02', N'Lê Thị Bình', '0352223334', N'TP.HCM', 'binh@gmail.com'), ('KH03', N'Trần Minh Cường', '0912000111', N'Đà Nẵng', 'cuong@yahoo.com'), ('KH04', N'Phạm Thu Hà', '0987654321', N'Nghệ An', 'ha@hotmail.com'), ('KH05', N'Hoàng Anh Tuấn', '0909112233', N'Đồng Nai', 'tuan@gmail.com');

INSERT INTO NhanVien VALUES ('NV01', N'Nguyễn Thị Lan', N'Quản lý', '0966111222'), ('NV02', N'Trần Văn Hùng', N'Bán hàng', '0977333444'), ('NV03', N'Lê Thu Thủy', N'Bán hàng', '0988555666'), ('NV04', N'Đặng Minh Đức', N'Kho', '0911777888'), ('NV05', N'Vũ Phương Thảo', N'Bán hàng', '0944999000');

-- Nhóm 2: Bảng Sản phẩm
INSERT INTO SanPham VALUES ('SP01', N'Áo thun Basic', 'M', N'Trắng', 150000, 50, 'L01'), ('SP02', N'Áo sơ mi Oxford', 'L', N'Xanh', 350000, 30, 'L02'), ('SP03', N'Áo khoác Bomber', 'XL', N'Đen', 550000, 15, 'L03'), ('SP04', N'Áo Polo Sport', 'M', N'Navy', 250000, 40, 'L04'), ('SP05', N'Áo Hoodie Unisex', 'L', N'Xám', 420000, 20, 'L05');

-- Nhóm 3: Bảng Hóa đơn và Chi tiết
INSERT INTO HoaDon VALUES ('HD01', '2024-05-10', 'KH01', 'NV02', 500000), ('HD02', '2024-05-11', 'KH02', 'NV03', 350000), ('HD03', '2024-05-11', 'KH03', 'NV02', 800000), ('HD04', '2024-05-12', 'KH04', 'NV05', 150000), ('HD05', '2024-05-12', 'KH05', 'NV03', 420000);

INSERT INTO ChiTietHoaDon VALUES ('HD01', 'SP01', 1, 150000), ('HD01', 'SP02', 1, 350000), ('HD02', 'SP02', 1, 350000), ('HD03', 'SP03', 1, 550000), ('HD03', 'SP04', 1, 250000), ('HD04', 'SP01', 1, 150000), ('HD05', 'SP05', 1, 420000);
GO

-- Kiểm tra dữ liệu sau khi tạo
SELECT * FROM SanPham;
SELECT * FROM HoaDon;
-- Thêm ràng buộc UNIQUE cho Số điện thoại khách hàng
ALTER TABLE KhachHang ADD CONSTRAINT UQ_KhachHang_SDT UNIQUE (SoDienThoai);

-- Thêm ràng buộc UNIQUE cho Số điện thoại nhân viên
ALTER TABLE NhanVien ADD CONSTRAINT UQ_NhanVien_SDT UNIQUE (SoDienThoai);
-- Các câu lệnh truy vấn
-- LỆNH THÊM
INSERT INTO KhachHang (MaKH, HoTen, SoDienThoai, DiaChi, Email)
VALUES ('KH06', N'Đặng Văn Lâm', '0912999888', N'TP. Thủ Đức, HCM', 'lamdv@gmail.com');

-- Thêm một sản phẩm mới vào kho
INSERT INTO SanPham (MaSP, TenSP, SizeAo, MauSac, DonGia, SoLuongTon, MaLoai)
VALUES ('SP06', N'Áo Hoodie Limited', 'XL', N'Vàng Gold', 650000, 10, 'L05');

-- LỆNH SỬA
UPDATE KhachHang
SET DiaChi = N'Quận Hoàn Kiếm, Hà Nội', SoDienThoai = '0339998888'
WHERE MaKH = 'KH01';

-- Tăng giá toàn bộ sản phẩm thuộc loại 'Áo Thun' (L01) lên 10% do chi phí vải tăng
UPDATE SanPham
SET DonGia = DonGia * 1.1
WHERE MaLoai = 'L01';

-- Cập nhật số lượng tồn kho sau khi nhập thêm hàng
UPDATE SanPham
SET SoLuongTon = SoLuongTon + 20
WHERE MaSP = 'SP02';
-- Lệnh xóa
-- Xóa một chi tiết hóa đơn cụ thể (Sản phẩm SP01 trong hóa đơn HD01)
DELETE FROM ChiTietHoaDon 
WHERE MaHD = 'HD01' AND MaSP = 'SP01';

-- Xóa một khách hàng chưa từng mua hàng (Không có ràng buộc khóa ngoại)
DELETE FROM KhachHang 
WHERE MaKH = 'KH06';

--Trigger tự động cập nhật kho
CREATE TRIGGER trg_GiamSoLuong
ON ChiTietHoaDon
AFTER INSERT
AS
BEGIN
    UPDATE SanPham
    SET SoLuongTon = SoLuongTon - i.SoLuong
    FROM SanPham sp
    JOIN inserted i ON sp.MaSP = i.MaSP
END
-- Procedure "Tính tổng doanh thu của một nhân viên trong một khoảng thời gian".
CREATE PROCEDURE sp_DoanhThuNhanVien
    @MaNV VARCHAR(10),
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
 -- Truy vấn tính tổng tiền từ bảng HoaDon dựa trên mã nhân viên và khoảng thời gian
    SELECT 
        nv.MaNV, 
        nv.HoTenNV, 
        SUM(hd.TongTien) AS TongDoanhThu
    FROM NhanVien nv
    JOIN HoaDon hd ON nv.MaNV = hd.MaNV
    WHERE nv.MaNV = @MaNV 
      AND hd.NgayLap BETWEEN @TuNgay AND @DenNgay
    GROUP BY nv.MaNV, nv.HoTenNV;
END;
GO
--Transaction quy trình thanh toán hóa đơn. Quy trình này phải đảm bảo: hoặc là tất cả các bước (tạo hóa đơn, thêm chi tiết, cập nhật tổng tiền) đều thành công, hoặc là không có bước nào được thực hiện nếu xảy ra lỗi.
BEGIN TRANSACTION;
BEGIN TRY
    -- 1. Tạo hóa đơn mới
    INSERT INTO HoaDon (MaHD, NgayLap, MaKH, MaNV, TongTien)
    VALUES ('HD06', GETDATE(), 'KH01', 'NV02', 0);

    -- 2. Thêm sản phẩm vào chi tiết hóa đơn (Ví dụ mua 1 Áo thun SP01 giá 150.000)
    INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia)
    VALUES ('HD06', 'SP01', 1, 150000);

    -- 3. Cập nhật lại tổng tiền cho bảng HoaDon
    UPDATE HoaDon
    SET TongTien = (SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = 'HD06')
    WHERE MaHD = 'HD06';

    -- Nếu mọi thứ ổn thỏa, lưu vĩnh viễn các thay đổi
    COMMIT TRANSACTION;
    PRINT N'Thanh toán hóa đơn thành công!';
END TRY
BEGIN CATCH
    -- Nếu có bất kỳ lỗi nào (sai mã SP, hết hàng...), hủy bỏ toàn bộ quá trình
    ROLLBACK TRANSACTION;
    PRINT N'Lỗi hệ thống: Quy trình thanh toán bị hủy bỏ để đảm bảo an toàn dữ liệu.';
END CATCH

--test dữ liệu động
INSERT INTO SanPham (MaSP, TenSP, SizeAo, MauSac, DonGia, SoLuongTon, MaLoai)
VALUES ('SP07', N'Áo thun Polo cao cấp', 'L', N'Trắng', 250000, 20, 'L04');

DELETE FROM SanPham WHERE MaSP = 'SP10';