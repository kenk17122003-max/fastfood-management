USE QL_ChuoiJollibee_ver6;
GO

/*
    Seed 3 tai khoan test cho do an Jollibee.

    Mat khau chung: 123456
    Hash SHA-256: 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92

    Tai khoan:
    - admin / 123456  : Quan tri he thong
    - qlcn  / 123456  : Quan ly chi nhanh
    - nv    / 123456  : Nhan vien
*/

DECLARE @Hash123456 VARCHAR(255) = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';

IF EXISTS (SELECT 1 FROM VaiTro WHERE TenVaiTro = N'Admin')
    UPDATE VaiTro SET TenVaiTro = N'Quản trị hệ thống' WHERE TenVaiTro = N'Admin';

IF NOT EXISTS (SELECT 1 FROM VaiTro WHERE TenVaiTro = N'Quản trị hệ thống')
    INSERT INTO VaiTro (TenVaiTro) VALUES (N'Quản trị hệ thống');

IF NOT EXISTS (SELECT 1 FROM VaiTro WHERE TenVaiTro = N'Quản lý chi nhánh')
    INSERT INTO VaiTro (TenVaiTro) VALUES (N'Quản lý chi nhánh');

IF NOT EXISTS (SELECT 1 FROM VaiTro WHERE TenVaiTro = N'Nhân viên')
    INSERT INTO VaiTro (TenVaiTro) VALUES (N'Nhân viên');

DECLARE @MaVaiTroAdmin INT = (SELECT MaVaiTro FROM VaiTro WHERE TenVaiTro = N'Quản trị hệ thống');
DECLARE @MaVaiTroQuanLy INT = (SELECT MaVaiTro FROM VaiTro WHERE TenVaiTro = N'Quản lý chi nhánh');
DECLARE @MaVaiTroNhanVien INT = (SELECT MaVaiTro FROM VaiTro WHERE TenVaiTro = N'Nhân viên');

IF NOT EXISTS (SELECT 1 FROM ChiNhanh WHERE TenChiNhanh = N'Chi nhánh Test Jollibee')
BEGIN
    INSERT INTO ChiNhanh (TenChiNhanh, DiaChi, DienThoai, LoaiMatBang, TrangThai)
    VALUES (N'Chi nhánh Test Jollibee', N'Dữ liệu test', '0900000000', N'Test', 1);
END

DECLARE @MaChiNhanhTest INT = (
    SELECT TOP 1 MaChiNhanh
    FROM ChiNhanh
    WHERE TenChiNhanh = N'Chi nhánh Test Jollibee'
    ORDER BY MaChiNhanh
);

IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE Email = 'admin.test@jollibee.local')
BEGIN
    INSERT INTO NhanVien (TenNhanVien, DienThoai, Email, MaVaiTro, Luong, NgayVaoLam, TrangThai, MaChiNhanh)
    VALUES (N'Admin Test', '0910000001', 'admin.test@jollibee.local', @MaVaiTroAdmin, 0, GETDATE(), 1, @MaChiNhanhTest);
END

IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE Email = 'quanly.test@jollibee.local')
BEGIN
    INSERT INTO NhanVien (TenNhanVien, DienThoai, Email, MaVaiTro, Luong, NgayVaoLam, TrangThai, MaChiNhanh)
    VALUES (N'Quản lý Test', '0910000002', 'quanly.test@jollibee.local', @MaVaiTroQuanLy, 0, GETDATE(), 1, @MaChiNhanhTest);
END

IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE Email = 'nhanvien.test@jollibee.local')
BEGIN
    INSERT INTO NhanVien (TenNhanVien, DienThoai, Email, MaVaiTro, Luong, NgayVaoLam, TrangThai, MaChiNhanh)
    VALUES (N'Nhân viên Test', '0910000003', 'nhanvien.test@jollibee.local', @MaVaiTroNhanVien, 0, GETDATE(), 1, @MaChiNhanhTest);
END

DECLARE @MaNhanVienAdmin INT = (SELECT MaNhanVien FROM NhanVien WHERE Email = 'admin.test@jollibee.local');
DECLARE @MaNhanVienQuanLy INT = (SELECT MaNhanVien FROM NhanVien WHERE Email = 'quanly.test@jollibee.local');
DECLARE @MaNhanVienNhanVien INT = (SELECT MaNhanVien FROM NhanVien WHERE Email = 'nhanvien.test@jollibee.local');

IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = 'admin')
    UPDATE TaiKhoan SET MatKhauHash = @Hash123456, MaNhanVien = @MaNhanVienAdmin, MaVaiTro = @MaVaiTroAdmin WHERE TenDangNhap = 'admin';
ELSE
    INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, MaNhanVien, MaVaiTro)
    VALUES ('admin', @Hash123456, @MaNhanVienAdmin, @MaVaiTroAdmin);

IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = 'qlcn')
    UPDATE TaiKhoan SET MatKhauHash = @Hash123456, MaNhanVien = @MaNhanVienQuanLy, MaVaiTro = @MaVaiTroQuanLy WHERE TenDangNhap = 'qlcn';
ELSE
    INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, MaNhanVien, MaVaiTro)
    VALUES ('qlcn', @Hash123456, @MaNhanVienQuanLy, @MaVaiTroQuanLy);

IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = 'nv')
    UPDATE TaiKhoan SET MatKhauHash = @Hash123456, MaNhanVien = @MaNhanVienNhanVien, MaVaiTro = @MaVaiTroNhanVien WHERE TenDangNhap = 'nv';
ELSE
    INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, MaNhanVien, MaVaiTro)
    VALUES ('nv', @Hash123456, @MaNhanVienNhanVien, @MaVaiTroNhanVien);

SELECT
    tk.TenDangNhap,
    N'123456' AS MatKhau,
    nv.TenNhanVien,
    vt.TenVaiTro,
    cn.TenChiNhanh
FROM TaiKhoan tk
JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
JOIN VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
JOIN ChiNhanh cn ON nv.MaChiNhanh = cn.MaChiNhanh
WHERE tk.TenDangNhap IN ('admin', 'qlcn', 'nv')
ORDER BY tk.TenDangNhap;
GO
