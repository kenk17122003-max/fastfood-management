USE QL_ChuoiJollibee_ver6;
GO

/*
    Seed du lieu mau demo cho cac module chinh.
    Chay sau:
    1. QL_ChuoiJollibee_ver6.sql
    2. 02_seed_tai_khoan_test.sql

    File nay co the chay lai nhieu lan; cac dong mau chinh duoc check theo ten/code.
*/

DECLARE @Today DATE = CAST(GETDATE() AS DATE);
DECLARE @Month INT = MONTH(GETDATE());
DECLARE @Year INT = YEAR(GETDATE());

IF NOT EXISTS (SELECT 1 FROM HangThanhVien WHERE TenHang = N'Bronze')
    INSERT INTO HangThanhVien (TenHang, DiemToiThieu, DiemToiDa, HeSoTichDiem) VALUES (N'Bronze', 0, 999, 1.0);

DECLARE @MaChiNhanh INT = (SELECT TOP 1 MaChiNhanh FROM ChiNhanh WHERE TenChiNhanh = N'Chi nhánh Test Jollibee' ORDER BY MaChiNhanh);
DECLARE @MaAdmin INT = (SELECT TOP 1 MaNhanVien FROM TaiKhoan WHERE TenDangNhap = 'admin');
DECLARE @MaQLCN INT = (SELECT TOP 1 MaNhanVien FROM TaiKhoan WHERE TenDangNhap = 'qlcn');
DECLARE @MaNV INT = (SELECT TOP 1 MaNhanVien FROM TaiKhoan WHERE TenDangNhap = 'nv');

IF @MaAdmin IS NULL
    SET @MaAdmin = (SELECT TOP 1 MaNhanVien FROM NhanVien WHERE Email = 'admin.test@jollibee.local');
IF @MaQLCN IS NULL
    SET @MaQLCN = (SELECT TOP 1 MaNhanVien FROM NhanVien WHERE Email = 'quanly.test@jollibee.local');
IF @MaNV IS NULL
    SET @MaNV = (SELECT TOP 1 MaNhanVien FROM NhanVien WHERE Email = 'nhanvien.test@jollibee.local');
DECLARE @MaHangBronze INT = (SELECT TOP 1 MaHang FROM HangThanhVien WHERE TenHang = N'Bronze');

IF NOT EXISTS (SELECT 1 FROM KhachHang WHERE DienThoai = '0988000001')
    INSERT INTO KhachHang (TenKhachHang, DienThoai, DiemTichLuy, MaHang, NgayDangKy)
    VALUES (N'Khách hàng Demo', '0988000001', 120, @MaHangBronze, @Today);

DECLARE @MaKhachHang INT = (SELECT MaKhachHang FROM KhachHang WHERE DienThoai = '0988000001');

-- Thực đơn
IF NOT EXISTS (SELECT 1 FROM DanhMucMonAn WHERE TenDanhMuc = N'Gà rán demo')
    INSERT INTO DanhMucMonAn (TenDanhMuc) VALUES (N'Gà rán demo');
IF NOT EXISTS (SELECT 1 FROM DanhMucMonAn WHERE TenDanhMuc = N'Mì Ý demo')
    INSERT INTO DanhMucMonAn (TenDanhMuc) VALUES (N'Mì Ý demo');
IF NOT EXISTS (SELECT 1 FROM DanhMucMonAn WHERE TenDanhMuc = N'Burger demo')
    INSERT INTO DanhMucMonAn (TenDanhMuc) VALUES (N'Burger demo');
IF NOT EXISTS (SELECT 1 FROM DanhMucMonAn WHERE TenDanhMuc = N'Thức uống demo')
    INSERT INTO DanhMucMonAn (TenDanhMuc) VALUES (N'Thức uống demo');
IF NOT EXISTS (SELECT 1 FROM DanhMucMonAn WHERE TenDanhMuc = N'Tráng miệng demo')
    INSERT INTO DanhMucMonAn (TenDanhMuc) VALUES (N'Tráng miệng demo');
IF NOT EXISTS (SELECT 1 FROM DanhMucMonAn WHERE TenDanhMuc = N'Cơm phần demo')
    INSERT INTO DanhMucMonAn (TenDanhMuc) VALUES (N'Cơm phần demo');
IF NOT EXISTS (SELECT 1 FROM DanhMucMonAn WHERE TenDanhMuc = N'Món phụ demo')
    INSERT INTO DanhMucMonAn (TenDanhMuc) VALUES (N'Món phụ demo');

DECLARE @MaDanhMuc INT = (SELECT MaDanhMuc FROM DanhMucMonAn WHERE TenDanhMuc = N'Gà rán demo');
DECLARE @MaDanhMucMi INT = (SELECT MaDanhMuc FROM DanhMucMonAn WHERE TenDanhMuc = N'Mì Ý demo');
DECLARE @MaDanhMucBurger INT = (SELECT MaDanhMuc FROM DanhMucMonAn WHERE TenDanhMuc = N'Burger demo');
DECLARE @MaDanhMucNuoc INT = (SELECT MaDanhMuc FROM DanhMucMonAn WHERE TenDanhMuc = N'Thức uống demo');
DECLARE @MaDanhMucTrangMieng INT = (SELECT MaDanhMuc FROM DanhMucMonAn WHERE TenDanhMuc = N'Tráng miệng demo');
DECLARE @MaDanhMucCom INT = (SELECT MaDanhMuc FROM DanhMucMonAn WHERE TenDanhMuc = N'Cơm phần demo');
DECLARE @MaDanhMucMonPhu INT = (SELECT MaDanhMuc FROM DanhMucMonAn WHERE TenDanhMuc = N'Món phụ demo');

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Gà rán giòn Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Gà rán giòn Demo', @MaDanhMuc, 39000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Khoai tây chiên Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Khoai tây chiên Demo', @MaDanhMuc, 25000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Gà cay sốt mật ong Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Gà cay sốt mật ong Demo', @MaDanhMuc, 45000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Cánh gà BBQ Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Cánh gà BBQ Demo', @MaDanhMuc, 42000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Mì Ý sốt bò bằm Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Mì Ý sốt bò bằm Demo', @MaDanhMucMi, 36000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Mì Ý gà viên Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Mì Ý gà viên Demo', @MaDanhMucMi, 39000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Burger gà giòn Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Burger gà giòn Demo', @MaDanhMucBurger, 49000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Burger bò phô mai Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Burger bò phô mai Demo', @MaDanhMucBurger, 55000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Pepsi Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Pepsi Demo', @MaDanhMucNuoc, 15000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'7Up Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'7Up Demo', @MaDanhMucNuoc, 15000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Trà đào Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Trà đào Demo', @MaDanhMucNuoc, 18000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Kem ly Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Kem ly Demo', @MaDanhMucTrangMieng, 12000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Cơm gà sốt cay Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Cơm gà sốt cay Demo', @MaDanhMucCom, 49000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Cơm gà teriyaki Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Cơm gà teriyaki Demo', @MaDanhMucCom, 52000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Salad bắp cải Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Salad bắp cải Demo', @MaDanhMucMonPhu, 19000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Súp rau củ Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Súp rau củ Demo', @MaDanhMucMonPhu, 22000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Phô mai que Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Phô mai que Demo', @MaDanhMucMonPhu, 29000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Nước suối Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Nước suối Demo', @MaDanhMucNuoc, 10000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Milo Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Milo Demo', @MaDanhMucNuoc, 18000, 1);

IF NOT EXISTS (SELECT 1 FROM MonAn WHERE TenMon = N'Bánh trứng Demo')
    INSERT INTO MonAn (TenMon, MaDanhMuc, GiaBan, TrangThai)
    VALUES (N'Bánh trứng Demo', @MaDanhMucTrangMieng, 15000, 1);

DECLARE @MaMonGa INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Gà rán giòn Demo');
DECLARE @MaMonKhoai INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Khoai tây chiên Demo');
DECLARE @MaMonGaCay INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Gà cay sốt mật ong Demo');
DECLARE @MaMonCanhBBQ INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Cánh gà BBQ Demo');
DECLARE @MaMonMiBo INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Mì Ý sốt bò bằm Demo');
DECLARE @MaMonMiGa INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Mì Ý gà viên Demo');
DECLARE @MaMonBurgerGa INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Burger gà giòn Demo');
DECLARE @MaMonBurgerBo INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Burger bò phô mai Demo');
DECLARE @MaMonPepsi INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Pepsi Demo');
DECLARE @MaMon7Up INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'7Up Demo');
DECLARE @MaMonTraDao INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Trà đào Demo');
DECLARE @MaMonKem INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Kem ly Demo');
DECLARE @MaMonComGaCay INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Cơm gà sốt cay Demo');
DECLARE @MaMonComGaTeriyaki INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Cơm gà teriyaki Demo');
DECLARE @MaMonSalad INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Salad bắp cải Demo');
DECLARE @MaMonSup INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Súp rau củ Demo');
DECLARE @MaMonPhoMaiQue INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Phô mai que Demo');
DECLARE @MaMonNuocSuoi INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Nước suối Demo');
DECLARE @MaMonMilo INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Milo Demo');
DECLARE @MaMonBanhTrung INT = (SELECT MaMon FROM MonAn WHERE TenMon = N'Bánh trứng Demo');

IF NOT EXISTS (SELECT 1 FROM Combo WHERE TenCombo = N'Combo Demo 1 người')
    INSERT INTO Combo (TenCombo, GiaCombo, TrangThai)
    VALUES (N'Combo Demo 1 người', 59000, 1);

IF NOT EXISTS (SELECT 1 FROM Combo WHERE TenCombo = N'Combo Gà Giòn Demo')
    INSERT INTO Combo (TenCombo, GiaCombo, TrangThai)
    VALUES (N'Combo Gà Giòn Demo', 75000, 1);

IF NOT EXISTS (SELECT 1 FROM Combo WHERE TenCombo = N'Combo Burger Demo')
    INSERT INTO Combo (TenCombo, GiaCombo, TrangThai)
    VALUES (N'Combo Burger Demo', 79000, 1);

IF NOT EXISTS (SELECT 1 FROM Combo WHERE TenCombo = N'Combo Gia Đình Demo')
    INSERT INTO Combo (TenCombo, GiaCombo, TrangThai)
    VALUES (N'Combo Gia Đình Demo', 199000, 1);

IF NOT EXISTS (SELECT 1 FROM Combo WHERE TenCombo = N'Combo Tiệc Nhỏ Demo')
    INSERT INTO Combo (TenCombo, GiaCombo, TrangThai)
    VALUES (N'Combo Tiệc Nhỏ Demo', 299000, 1);

IF NOT EXISTS (SELECT 1 FROM Combo WHERE TenCombo = N'Combo Cơm Gà Demo')
    INSERT INTO Combo (TenCombo, GiaCombo, TrangThai)
    VALUES (N'Combo Cơm Gà Demo', 79000, 1);

IF NOT EXISTS (SELECT 1 FROM Combo WHERE TenCombo = N'Combo Bé Vui Demo')
    INSERT INTO Combo (TenCombo, GiaCombo, TrangThai)
    VALUES (N'Combo Bé Vui Demo', 99000, 1);

IF NOT EXISTS (SELECT 1 FROM Combo WHERE TenCombo = N'Combo Trưa Văn Phòng Demo')
    INSERT INTO Combo (TenCombo, GiaCombo, TrangThai)
    VALUES (N'Combo Trưa Văn Phòng Demo', 89000, 1);

DECLARE @MaCombo INT = (SELECT MaCombo FROM Combo WHERE TenCombo = N'Combo Demo 1 người');
DECLARE @MaComboGaGion INT = (SELECT MaCombo FROM Combo WHERE TenCombo = N'Combo Gà Giòn Demo');
DECLARE @MaComboBurger INT = (SELECT MaCombo FROM Combo WHERE TenCombo = N'Combo Burger Demo');
DECLARE @MaComboGiaDinh INT = (SELECT MaCombo FROM Combo WHERE TenCombo = N'Combo Gia Đình Demo');
DECLARE @MaComboTiecNho INT = (SELECT MaCombo FROM Combo WHERE TenCombo = N'Combo Tiệc Nhỏ Demo');
DECLARE @MaComboComGa INT = (SELECT MaCombo FROM Combo WHERE TenCombo = N'Combo Cơm Gà Demo');
DECLARE @MaComboBeVui INT = (SELECT MaCombo FROM Combo WHERE TenCombo = N'Combo Bé Vui Demo');
DECLARE @MaComboTruaVP INT = (SELECT MaCombo FROM Combo WHERE TenCombo = N'Combo Trưa Văn Phòng Demo');

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaCombo AND MaMon = @MaMonGa)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaCombo, @MaMonGa, 1);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaCombo AND MaMon = @MaMonKhoai)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaCombo, @MaMonKhoai, 1);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaCombo AND MaMon = @MaMonPepsi)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaCombo, @MaMonPepsi, 1);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboGaGion AND MaMon = @MaMonGaCay)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboGaGion, @MaMonGaCay, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboGaGion AND MaMon = @MaMonKhoai)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboGaGion, @MaMonKhoai, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboGaGion AND MaMon = @MaMonTraDao)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboGaGion, @MaMonTraDao, 1);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboBurger AND MaMon = @MaMonBurgerGa)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboBurger, @MaMonBurgerGa, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboBurger AND MaMon = @MaMonKhoai)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboBurger, @MaMonKhoai, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboBurger AND MaMon = @MaMon7Up)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboBurger, @MaMon7Up, 1);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboGiaDinh AND MaMon = @MaMonGa)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboGiaDinh, @MaMonGa, 2);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboGiaDinh AND MaMon = @MaMonCanhBBQ)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboGiaDinh, @MaMonCanhBBQ, 2);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboGiaDinh AND MaMon = @MaMonMiBo)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboGiaDinh, @MaMonMiBo, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboGiaDinh AND MaMon = @MaMonKhoai)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboGiaDinh, @MaMonKhoai, 2);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboGiaDinh AND MaMon = @MaMonPepsi)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboGiaDinh, @MaMonPepsi, 4);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboTiecNho AND MaMon = @MaMonGa)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboTiecNho, @MaMonGa, 4);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboTiecNho AND MaMon = @MaMonMiGa)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboTiecNho, @MaMonMiGa, 2);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboTiecNho AND MaMon = @MaMonBurgerBo)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboTiecNho, @MaMonBurgerBo, 2);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboTiecNho AND MaMon = @MaMonKhoai)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboTiecNho, @MaMonKhoai, 3);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboTiecNho AND MaMon = @MaMonKem)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboTiecNho, @MaMonKem, 5);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboComGa AND MaMon = @MaMonComGaCay)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboComGa, @MaMonComGaCay, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboComGa AND MaMon = @MaMonSalad)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboComGa, @MaMonSalad, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboComGa AND MaMon = @MaMonNuocSuoi)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboComGa, @MaMonNuocSuoi, 1);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboBeVui AND MaMon = @MaMonBurgerGa)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboBeVui, @MaMonBurgerGa, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboBeVui AND MaMon = @MaMonPhoMaiQue)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboBeVui, @MaMonPhoMaiQue, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboBeVui AND MaMon = @MaMonMilo)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboBeVui, @MaMonMilo, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboBeVui AND MaMon = @MaMonKem)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboBeVui, @MaMonKem, 1);

IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboTruaVP AND MaMon = @MaMonComGaTeriyaki)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboTruaVP, @MaMonComGaTeriyaki, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboTruaVP AND MaMon = @MaMonSup)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboTruaVP, @MaMonSup, 1);
IF NOT EXISTS (SELECT 1 FROM ChiTietCombo WHERE MaCombo = @MaComboTruaVP AND MaMon = @MaMonNuocSuoi)
    INSERT INTO ChiTietCombo (MaCombo, MaMon, SoLuong) VALUES (@MaComboTruaVP, @MaMonNuocSuoi, 1);

IF NOT EXISTS (SELECT 1 FROM NhomTuyChon WHERE TenNhom = N'Sốt demo')
    INSERT INTO NhomTuyChon (TenNhom, BatBuoc, ChonNhieu) VALUES (N'Sốt demo', 0, 1);

DECLARE @MaNhom INT = (SELECT MaNhom FROM NhomTuyChon WHERE TenNhom = N'Sốt demo');

IF NOT EXISTS (SELECT 1 FROM TuyChon WHERE MaNhom = @MaNhom AND TenTuyChon = N'Sốt cay demo')
    INSERT INTO TuyChon (MaNhom, TenTuyChon, GiaBoSung) VALUES (@MaNhom, N'Sốt cay demo', 3000);

IF NOT EXISTS (SELECT 1 FROM TuyChon WHERE MaNhom = @MaNhom AND TenTuyChon = N'Sốt phô mai demo')
    INSERT INTO TuyChon (MaNhom, TenTuyChon, GiaBoSung) VALUES (@MaNhom, N'Sốt phô mai demo', 5000);

IF NOT EXISTS (SELECT 1 FROM NhomTuyChon WHERE TenNhom = N'Nâng size nước demo')
    INSERT INTO NhomTuyChon (TenNhom, BatBuoc, ChonNhieu) VALUES (N'Nâng size nước demo', 0, 0);

DECLARE @MaNhomSizeNuoc INT = (SELECT MaNhom FROM NhomTuyChon WHERE TenNhom = N'Nâng size nước demo');

IF NOT EXISTS (SELECT 1 FROM TuyChon WHERE MaNhom = @MaNhomSizeNuoc AND TenTuyChon = N'Nước size lớn demo')
    INSERT INTO TuyChon (MaNhom, TenTuyChon, GiaBoSung) VALUES (@MaNhomSizeNuoc, N'Nước size lớn demo', 7000);

DECLARE @MaTuyChon INT = (SELECT MaTuyChon FROM TuyChon WHERE MaNhom = @MaNhom AND TenTuyChon = N'Sốt cay demo');

IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaCombo AND MaNhom = @MaNhom)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaCombo, @MaNhom);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboGaGion AND MaNhom = @MaNhom)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboGaGion, @MaNhom);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboBurger AND MaNhom = @MaNhom)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboBurger, @MaNhom);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboGiaDinh AND MaNhom = @MaNhom)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboGiaDinh, @MaNhom);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboTiecNho AND MaNhom = @MaNhom)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboTiecNho, @MaNhom);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboComGa AND MaNhom = @MaNhom)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboComGa, @MaNhom);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboBeVui AND MaNhom = @MaNhom)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboBeVui, @MaNhom);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboTruaVP AND MaNhom = @MaNhom)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboTruaVP, @MaNhom);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaCombo AND MaNhom = @MaNhomSizeNuoc)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaCombo, @MaNhomSizeNuoc);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboGaGion AND MaNhom = @MaNhomSizeNuoc)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboGaGion, @MaNhomSizeNuoc);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboBurger AND MaNhom = @MaNhomSizeNuoc)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboBurger, @MaNhomSizeNuoc);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboComGa AND MaNhom = @MaNhomSizeNuoc)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboComGa, @MaNhomSizeNuoc);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboBeVui AND MaNhom = @MaNhomSizeNuoc)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboBeVui, @MaNhomSizeNuoc);
IF NOT EXISTS (SELECT 1 FROM ComboNhomTuyChon WHERE MaCombo = @MaComboTruaVP AND MaNhom = @MaNhomSizeNuoc)
    INSERT INTO ComboNhomTuyChon (MaCombo, MaNhom) VALUES (@MaComboTruaVP, @MaNhomSizeNuoc);

-- Kho và nguyên liệu
IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Thịt gà demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Thịt gà demo', N'kg', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Khoai tây demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Khoai tây demo', N'kg', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Mì spaghetti demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Mì spaghetti demo', N'kg', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Sốt bò bằm demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Sốt bò bằm demo', N'kg', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Bánh burger demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Bánh burger demo', N'cái', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Thịt bò xay demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Thịt bò xay demo', N'kg', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Nước ngọt demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Nước ngọt demo', N'ly', N'Đồ uống', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Trà đào nguyên liệu demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Trà đào nguyên liệu demo', N'ly', N'Đồ uống', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Kem demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Kem demo', N'kg', N'Tráng miệng', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Gạo demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Gạo demo', N'kg', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Rau củ demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Rau củ demo', N'kg', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Phô mai demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Phô mai demo', N'kg', N'Thực phẩm', N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM NguyenLieu WHERE TenNguyenLieu = N'Gia vị demo')
    INSERT INTO NguyenLieu (TenNguyenLieu, DonViTinh, Loai, GhiChu) VALUES (N'Gia vị demo', N'kg', N'Gia vị', N'Dữ liệu mẫu');

DECLARE @MaGaNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Thịt gà demo');
DECLARE @MaKhoaiNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Khoai tây demo');
DECLARE @MaMiNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Mì spaghetti demo');
DECLARE @MaSotBoNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Sốt bò bằm demo');
DECLARE @MaBanhBurgerNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Bánh burger demo');
DECLARE @MaBoNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Thịt bò xay demo');
DECLARE @MaNuocNgotNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Nước ngọt demo');
DECLARE @MaTraDaoNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Trà đào nguyên liệu demo');
DECLARE @MaKemNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Kem demo');
DECLARE @MaGaoNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Gạo demo');
DECLARE @MaRauCuNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Rau củ demo');
DECLARE @MaPhoMaiNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Phô mai demo');
DECLARE @MaGiaViNL INT = (SELECT MaNguyenLieu FROM NguyenLieu WHERE TenNguyenLieu = N'Gia vị demo');

IF NOT EXISTS (SELECT 1 FROM KhoTong WHERE TenKho = N'Kho tổng Demo')
    INSERT INTO KhoTong (TenKho, DiaChi) VALUES (N'Kho tổng Demo', N'Kho mẫu toàn chuỗi');

DECLARE @MaKhoTong INT = (SELECT MaKhoTong FROM KhoTong WHERE TenKho = N'Kho tổng Demo');

IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaGaNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaGaNL, 100);

IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaKhoaiNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaKhoaiNL, 80);

IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaMiNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaMiNL, 60);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaSotBoNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaSotBoNL, 45);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaBanhBurgerNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaBanhBurgerNL, 120);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaBoNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaBoNL, 40);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaNuocNgotNL, 300);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaTraDaoNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaTraDaoNL, 150);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaKemNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaKemNL, 35);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaGaoNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaGaoNL, 80);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaRauCuNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaRauCuNL, 50);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaPhoMaiNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaPhoMaiNL, 25);
IF NOT EXISTS (SELECT 1 FROM TonKhoTong WHERE MaKhoTong = @MaKhoTong AND MaNguyenLieu = @MaGiaViNL)
    INSERT INTO TonKhoTong (MaKhoTong, MaNguyenLieu, SoLuongTon) VALUES (@MaKhoTong, @MaGiaViNL, 20);

IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaGaNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaGaNL, 30);

IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaKhoaiNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaKhoaiNL, 25);

IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaMiNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaMiNL, 15);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaSotBoNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaSotBoNL, 12);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaBanhBurgerNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaBanhBurgerNL, 35);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaBoNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaBoNL, 10);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaNuocNgotNL, 90);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaTraDaoNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaTraDaoNL, 40);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaKemNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaKemNL, 12);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaGaoNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaGaoNL, 20);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaRauCuNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaRauCuNL, 16);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaPhoMaiNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaPhoMaiNL, 8);
IF NOT EXISTS (SELECT 1 FROM KhoChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND MaNguyenLieu = @MaGiaViNL)
    INSERT INTO KhoChiNhanh (MaChiNhanh, MaNguyenLieu, SoLuongTon) VALUES (@MaChiNhanh, @MaGiaViNL, 8);

IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonGa AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonGa, NULL, @MaGaNL, 0.25);

IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonKhoai AND MaNguyenLieu = @MaKhoaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonKhoai, NULL, @MaKhoaiNL, 0.20);

IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaCombo AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaCombo, @MaGaNL, 0.25);

IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaCombo AND MaNguyenLieu = @MaKhoaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaCombo, @MaKhoaiNL, 0.20);

IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonGaCay AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonGaCay, NULL, @MaGaNL, 0.28);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonGaCay AND MaNguyenLieu = @MaGiaViNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonGaCay, NULL, @MaGiaViNL, 0.02);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonCanhBBQ AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonCanhBBQ, NULL, @MaGaNL, 0.22);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonCanhBBQ AND MaNguyenLieu = @MaGiaViNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonCanhBBQ, NULL, @MaGiaViNL, 0.02);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonMiBo AND MaNguyenLieu = @MaMiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonMiBo, NULL, @MaMiNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonMiBo AND MaNguyenLieu = @MaSotBoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonMiBo, NULL, @MaSotBoNL, 0.12);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonMiGa AND MaNguyenLieu = @MaMiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonMiGa, NULL, @MaMiNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonMiGa AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonMiGa, NULL, @MaGaNL, 0.12);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonBurgerGa AND MaNguyenLieu = @MaBanhBurgerNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonBurgerGa, NULL, @MaBanhBurgerNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonBurgerGa AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonBurgerGa, NULL, @MaGaNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonBurgerBo AND MaNguyenLieu = @MaBanhBurgerNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonBurgerBo, NULL, @MaBanhBurgerNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonBurgerBo AND MaNguyenLieu = @MaBoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonBurgerBo, NULL, @MaBoNL, 0.16);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonBurgerBo AND MaNguyenLieu = @MaPhoMaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonBurgerBo, NULL, @MaPhoMaiNL, 0.03);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonPepsi AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonPepsi, NULL, @MaNuocNgotNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMon7Up AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMon7Up, NULL, @MaNuocNgotNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonTraDao AND MaNguyenLieu = @MaTraDaoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonTraDao, NULL, @MaTraDaoNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonKem AND MaNguyenLieu = @MaKemNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonKem, NULL, @MaKemNL, 0.12);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonComGaCay AND MaNguyenLieu = @MaGaoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonComGaCay, NULL, @MaGaoNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonComGaCay AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonComGaCay, NULL, @MaGaNL, 0.22);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonComGaTeriyaki AND MaNguyenLieu = @MaGaoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonComGaTeriyaki, NULL, @MaGaoNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonComGaTeriyaki AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonComGaTeriyaki, NULL, @MaGaNL, 0.22);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonSalad AND MaNguyenLieu = @MaRauCuNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonSalad, NULL, @MaRauCuNL, 0.12);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonSup AND MaNguyenLieu = @MaRauCuNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonSup, NULL, @MaRauCuNL, 0.15);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonPhoMaiQue AND MaNguyenLieu = @MaPhoMaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonPhoMaiQue, NULL, @MaPhoMaiNL, 0.10);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonNuocSuoi AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonNuocSuoi, NULL, @MaNuocNgotNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonMilo AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonMilo, NULL, @MaNuocNgotNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaMon = @MaMonBanhTrung AND MaNguyenLieu = @MaGiaViNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (@MaMonBanhTrung, NULL, @MaGiaViNL, 0.05);

IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaCombo AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaCombo, @MaNuocNgotNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboGaGion AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboGaGion, @MaGaNL, 0.28);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboGaGion AND MaNguyenLieu = @MaKhoaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboGaGion, @MaKhoaiNL, 0.20);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboGaGion AND MaNguyenLieu = @MaTraDaoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboGaGion, @MaTraDaoNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBurger AND MaNguyenLieu = @MaBanhBurgerNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBurger, @MaBanhBurgerNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBurger AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBurger, @MaGaNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBurger AND MaNguyenLieu = @MaKhoaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBurger, @MaKhoaiNL, 0.20);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBurger AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBurger, @MaNuocNgotNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboGiaDinh AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboGiaDinh, @MaGaNL, 0.94);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboGiaDinh AND MaNguyenLieu = @MaMiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboGiaDinh, @MaMiNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboGiaDinh AND MaNguyenLieu = @MaKhoaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboGiaDinh, @MaKhoaiNL, 0.40);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboGiaDinh AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboGiaDinh, @MaNuocNgotNL, 4);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTiecNho AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTiecNho, @MaGaNL, 1.24);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTiecNho AND MaNguyenLieu = @MaMiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTiecNho, @MaMiNL, 0.36);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTiecNho AND MaNguyenLieu = @MaBoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTiecNho, @MaBoNL, 0.32);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTiecNho AND MaNguyenLieu = @MaKhoaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTiecNho, @MaKhoaiNL, 0.60);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTiecNho AND MaNguyenLieu = @MaKemNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTiecNho, @MaKemNL, 0.60);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboComGa AND MaNguyenLieu = @MaGaoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboComGa, @MaGaoNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboComGa AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboComGa, @MaGaNL, 0.22);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboComGa AND MaNguyenLieu = @MaRauCuNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboComGa, @MaRauCuNL, 0.12);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboComGa AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboComGa, @MaNuocNgotNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBeVui AND MaNguyenLieu = @MaBanhBurgerNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBeVui, @MaBanhBurgerNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBeVui AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBeVui, @MaGaNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBeVui AND MaNguyenLieu = @MaPhoMaiNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBeVui, @MaPhoMaiNL, 0.10);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBeVui AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBeVui, @MaNuocNgotNL, 1);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboBeVui AND MaNguyenLieu = @MaKemNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboBeVui, @MaKemNL, 0.12);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTruaVP AND MaNguyenLieu = @MaGaoNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTruaVP, @MaGaoNL, 0.18);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTruaVP AND MaNguyenLieu = @MaGaNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTruaVP, @MaGaNL, 0.22);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTruaVP AND MaNguyenLieu = @MaRauCuNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTruaVP, @MaRauCuNL, 0.15);
IF NOT EXISTS (SELECT 1 FROM DinhMucNguyenLieu WHERE MaCombo = @MaComboTruaVP AND MaNguyenLieu = @MaNuocNgotNL)
    INSERT INTO DinhMucNguyenLieu (MaMon, MaCombo, MaNguyenLieu, SoLuongTieuHao) VALUES (NULL, @MaComboTruaVP, @MaNuocNgotNL, 1);

IF NOT EXISTS (SELECT 1 FROM PhieuYeuCauNguyenLieu WHERE MaChiNhanh = @MaChiNhanh AND TrangThai = N'Chờ xử lý')
BEGIN
    INSERT INTO PhieuYeuCauNguyenLieu (MaChiNhanh, NgayYeuCau, TrangThai) VALUES (@MaChiNhanh, GETDATE(), N'Chờ xử lý');
    DECLARE @MaPhieuYeuCau INT = SCOPE_IDENTITY();
    INSERT INTO ChiTietYeuCau (MaPhieuYeuCau, MaNguyenLieu, SoLuongYeuCau) VALUES (@MaPhieuYeuCau, @MaGaNL, 5);
END

-- Tiệc sinh nhật
IF NOT EXISTS (SELECT 1 FROM GoiTiecSinhNhat WHERE TenGoi = N'Gói sinh nhật Demo')
    INSERT INTO GoiTiecSinhNhat (TenGoi, GiaTrenMoiTreEm, MoTa) VALUES (N'Gói sinh nhật Demo', 79000, N'Gói mẫu để test đặt tiệc');

DECLARE @MaGoiTiec INT = (SELECT MaGoi FROM GoiTiecSinhNhat WHERE TenGoi = N'Gói sinh nhật Demo');

IF NOT EXISTS (SELECT 1 FROM ChiTietGoiTiecSinhNhat WHERE MaGoi = @MaGoiTiec)
BEGIN
    INSERT INTO ChiTietGoiTiecSinhNhat (MaGoi, LoaiSanPham, MaMon, MaCombo, SoLuong)
    VALUES (@MaGoiTiec, N'Combo', NULL, @MaComboBeVui, 1);

    INSERT INTO ChiTietGoiTiecSinhNhat (MaGoi, LoaiSanPham, MaMon, MaCombo, SoLuong)
    VALUES (@MaGoiTiec, N'Món ăn', @MaMonKem, NULL, 1);
END

IF NOT EXISTS (SELECT 1 FROM PhieuDatTiecSinhNhat WHERE TenBe = N'Bé Demo')
    INSERT INTO PhieuDatTiecSinhNhat (MaChiNhanh, MaKhachHang, TenBe, NgayToChuc, KhungGio, SoLuongTre, MaGoiTiec, CoSuDungPhongRieng, GhiChu, TrangThai)
    VALUES (@MaChiNhanh, @MaKhachHang, N'Bé Demo', DATEADD(DAY, 7, @Today), N'17:00 - 19:00', 10, @MaGoiTiec, 1, N'Dữ liệu mẫu', N'ChoXacNhan');

DECLARE @MaPhieuTiec INT = (SELECT MaPhieuDatTiec FROM PhieuDatTiecSinhNhat WHERE TenBe = N'Bé Demo');

-- Vận hành
IF NOT EXISTS (SELECT 1 FROM CaLam WHERE TenCa = N'Ca sáng Demo' AND MaChiNhanh = @MaChiNhanh)
    INSERT INTO CaLam (TenCa, GioBatDau, GioKetThuc, LoaiCa, MaChiNhanh) VALUES (N'Ca sáng Demo', '08:00', '14:00', N'FullTime', @MaChiNhanh);

DECLARE @MaCaLam INT = (SELECT MaCaLam FROM CaLam WHERE TenCa = N'Ca sáng Demo' AND MaChiNhanh = @MaChiNhanh);

IF NOT EXISTS (SELECT 1 FROM BangPhanCong WHERE MaNhanVien = @MaNV AND MaCaLam = @MaCaLam AND NgayLamViec = @Today)
    INSERT INTO BangPhanCong (MaNhanVien, MaCaLam, NgayLamViec, TrangThai) VALUES (@MaNV, @MaCaLam, @Today, N'Đã phân công');

IF NOT EXISTS (SELECT 1 FROM ChiPhiVanHanh WHERE MaChiNhanh = @MaChiNhanh AND Thang = @Month AND Nam = @Year)
    INSERT INTO ChiPhiVanHanh (MaChiNhanh, Thang, Nam, TienDien, TienNuoc, TienMatBang, PhiBaoTriMayLanh, PhiBaoTriBep, PhiLocGioDau, ChiPhiKhac, GhiChu)
    VALUES (@MaChiNhanh, @Month, @Year, 2000000, 1000000, 15000000, 500000, 300000, 200000, 400000, N'Dữ liệu mẫu');

IF NOT EXISTS (SELECT 1 FROM KPI_ChiNhanh WHERE MaChiNhanh = @MaChiNhanh AND Thang = @Month AND Nam = @Year)
    INSERT INTO KPI_ChiNhanh (MaChiNhanh, Thang, Nam, ChiTieuDoanhThu, DoanhThuThucTe)
    VALUES (@MaChiNhanh, @Month, @Year, 100000000, 0);

-- Khuyến mãi và voucher
IF NOT EXISTS (SELECT 1 FROM KhuyenMai WHERE TenKhuyenMai = N'Khuyến mãi Demo')
    INSERT INTO KhuyenMai (TenKhuyenMai, Loai, GiaTri, NgayBatDau, NgayKetThuc)
    VALUES (N'Khuyến mãi Demo', N'SoTien', 10000, DATEADD(DAY, -1, @Today), DATEADD(DAY, 30, @Today));

DECLARE @MaKhuyenMai INT = (SELECT MaKhuyenMai FROM KhuyenMai WHERE TenKhuyenMai = N'Khuyến mãi Demo');

IF NOT EXISTS (SELECT 1 FROM MaVoucher WHERE Code = 'DEMO10K')
    INSERT INTO MaVoucher (Code, MaKhuyenMai, MaKhachHang, SoLanDungToiDa, SoLanDaDung, NgayHetHan)
    VALUES ('DEMO10K', @MaKhuyenMai, @MaKhachHang, 5, 0, DATEADD(DAY, 30, @Today));

-- Đơn hàng và thanh toán mẫu
IF NOT EXISTS (SELECT 1 FROM DonHang WHERE GhiChuNhanDien = N'Don hang demo seed')
BEGIN
    INSERT INTO DonHang (MaChiNhanh, MaKhachHang, MaNhanVien, MaPhieuDatTiec, MaCaLam, LoaiDonHang, KenhDatHang, GhiChuNhanDien, TongTienGoc, GiamGia, TongThanhToan, TrangThaiDonHang, TrangThaiThanhToan, DaDiemThuong)
    VALUES (@MaChiNhanh, @MaKhachHang, @MaNV, @MaPhieuTiec, @MaCaLam, N'EatIn', N'TaiQuay', N'Don hang demo seed', 42000, 0, 42000, N'ChoDuyet', N'ChoThanhToan', 0);

    DECLARE @MaDonHang INT = SCOPE_IDENTITY();
    INSERT INTO ChiTietDonHang (MaDonHang, MaMon, MaCombo, SoLuong, DonGia, ThanhTien)
    VALUES (@MaDonHang, @MaMonGa, NULL, 1, 39000, 39000);

    DECLARE @MaChiTiet INT = SCOPE_IDENTITY();
    INSERT INTO ChiTietDonHang_TuyChon (MaChiTiet, MaTuyChon) VALUES (@MaChiTiet, @MaTuyChon);

    INSERT INTO ThanhToan (MaDonHang, PhuongThuc, SoTien, TrangThai) VALUES (@MaDonHang, N'TienMat', 20000, N'ThanhCong');
END

SELECT N'Đã seed dữ liệu mẫu demo' AS KetQua;
GO
