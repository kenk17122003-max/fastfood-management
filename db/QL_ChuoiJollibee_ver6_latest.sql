CREATE DATABASE QL_ChuoiJollibee_ver6;
GO
USE QL_ChuoiJollibee_ver6;
GO

-- ============================================================
--  1. HỆ THỐNG & NHÂN SỰ
-- ============================================================
CREATE TABLE ChiNhanh (
    MaChiNhanh  INT           IDENTITY PRIMARY KEY,
    TenChiNhanh NVARCHAR(100) NOT NULL,
    DiaChi      NVARCHAR(255),
    DienThoai   VARCHAR(15),
    LoaiMatBang NVARCHAR(50), -- V6: TTTM hoặc MatBangDan (Phục vụ tính chi phí)
    TrangThai   BIT           DEFAULT 1,
    NgayTao     DATETIME      DEFAULT GETDATE()
);

CREATE TABLE VaiTro (
    MaVaiTro  INT          IDENTITY PRIMARY KEY,
    TenVaiTro NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE NhanVien (
    MaNhanVien  INT           IDENTITY PRIMARY KEY,
    TenNhanVien NVARCHAR(100) NOT NULL,
    DienThoai   VARCHAR(15)   UNIQUE,
    Email       VARCHAR(100)  UNIQUE,
    MaVaiTro    INT           NOT NULL,
    Luong       DECIMAL(12,2) CHECK (Luong >= 0),
    NgayVaoLam  DATE          DEFAULT GETDATE(),
    TrangThai   BIT           DEFAULT 1,
    MaChiNhanh  INT           NOT NULL,
    FOREIGN KEY (MaChiNhanh) REFERENCES ChiNhanh(MaChiNhanh),
    FOREIGN KEY (MaVaiTro)   REFERENCES VaiTro(MaVaiTro)
);

CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50)  PRIMARY KEY,
    MatKhauHash VARCHAR(255) NOT NULL,
    MaNhanVien  INT          UNIQUE NOT NULL,
    MaVaiTro    INT          NOT NULL,
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaVaiTro)   REFERENCES VaiTro(MaVaiTro)
);

-- ============================================================
--  2. KHÁCH HÀNG & THÀNH VIÊN
-- ============================================================
CREATE TABLE HangThanhVien (
    MaHang       INT          IDENTITY PRIMARY KEY,
    TenHang      NVARCHAR(30) NOT NULL UNIQUE,
    DiemToiThieu INT          NOT NULL DEFAULT 0,
    DiemToiDa    INT          NULL,
    HeSoTichDiem DECIMAL(5,2) NOT NULL DEFAULT 1
);

INSERT INTO HangThanhVien (TenHang, DiemToiThieu, DiemToiDa, HeSoTichDiem) VALUES
    (N'Bronze',   0,     999,  1.0),
    (N'Silver',   1000,  4999, 1.2),
    (N'Gold',     5000,  9999, 1.5),
    (N'Platinum', 10000, NULL, 2.0);

CREATE TABLE KhachHang (
    MaKhachHang  INT          IDENTITY PRIMARY KEY,
    TenKhachHang NVARCHAR(100),
    DienThoai    VARCHAR(15)  UNIQUE NOT NULL,
    DiemTichLuy  INT          DEFAULT 0 CHECK (DiemTichLuy >= 0),
    MaHang       INT          DEFAULT 1,
    NgayDangKy   DATE         DEFAULT GETDATE(),
    FOREIGN KEY (MaHang) REFERENCES HangThanhVien(MaHang)
);

-- ============================================================
--  3. KHO TỔNG & KHO CHI NHÁNH (LUỒNG DEMO)
-- ============================================================

CREATE TABLE NguyenLieu (
    MaNguyenLieu  INT           IDENTITY PRIMARY KEY,
    TenNguyenLieu NVARCHAR(100) NOT NULL,
    DonViTinh     NVARCHAR(30)  NOT NULL,
    Loai          NVARCHAR(50)  NOT NULL, -- V6: ThucPham, DoSoChe, VatDung...
    GhiChu        NVARCHAR(255)
);

CREATE TABLE KhoTong (
    MaKhoTong INT           IDENTITY PRIMARY KEY,
    TenKho    NVARCHAR(100) NOT NULL,
    DiaChi    NVARCHAR(255)
);

CREATE TABLE TonKhoTong (
    MaKhoTong    INT,
    MaNguyenLieu INT,
    SoLuongTon   DECIMAL(12,2) DEFAULT 0 CHECK (SoLuongTon >= 0),
    PRIMARY KEY (MaKhoTong, MaNguyenLieu),
    FOREIGN KEY (MaKhoTong)    REFERENCES KhoTong(MaKhoTong),
    FOREIGN KEY (MaNguyenLieu) REFERENCES NguyenLieu(MaNguyenLieu)
);

CREATE TABLE KhoChiNhanh (
    MaChiNhanh   INT NOT NULL,
    MaNguyenLieu INT NOT NULL,
    SoLuongTon   DECIMAL(12,2) DEFAULT 0 CHECK (SoLuongTon >= 0),
    PRIMARY KEY (MaChiNhanh, MaNguyenLieu),
    FOREIGN KEY (MaChiNhanh)   REFERENCES ChiNhanh(MaChiNhanh),
    FOREIGN KEY (MaNguyenLieu) REFERENCES NguyenLieu(MaNguyenLieu)
);

CREATE TABLE PhieuYeuCauNguyenLieu (
    MaPhieuYeuCau INT           IDENTITY PRIMARY KEY,
    MaChiNhanh    INT,
    NgayYeuCau    DATETIME      DEFAULT GETDATE(),
    TrangThai     NVARCHAR(50)  DEFAULT N'ChoDuyet',
    FOREIGN KEY (MaChiNhanh) REFERENCES ChiNhanh(MaChiNhanh)
);

CREATE TABLE ChiTietYeuCau (
    MaPhieuYeuCau INT,
    MaNguyenLieu  INT,
    SoLuongYeuCau DECIMAL(12,2) NOT NULL CHECK (SoLuongYeuCau > 0),
    PRIMARY KEY (MaPhieuYeuCau, MaNguyenLieu),
    FOREIGN KEY (MaPhieuYeuCau) REFERENCES PhieuYeuCauNguyenLieu(MaPhieuYeuCau),
    FOREIGN KEY (MaNguyenLieu)  REFERENCES NguyenLieu(MaNguyenLieu)
);

-- ============================================================
--  4. THỰC ĐƠN
-- ============================================================
CREATE TABLE DanhMucMonAn (
    MaDanhMuc  INT IDENTITY PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL
);

CREATE TABLE MonAn (
    MaMon     INT           IDENTITY PRIMARY KEY,
    TenMon    NVARCHAR(100) NOT NULL,
    MaDanhMuc INT           NULL,
    GiaBan    DECIMAL(12,2) NOT NULL CHECK (GiaBan >= 0),
    TrangThai BIT           DEFAULT 1,
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMucMonAn(MaDanhMuc)
);

CREATE TABLE Combo (
    MaCombo   INT           IDENTITY PRIMARY KEY,
    TenCombo  NVARCHAR(100) NOT NULL,
    GiaCombo  DECIMAL(12,2) NOT NULL CHECK (GiaCombo >= 0),
    TrangThai BIT           DEFAULT 1
);
    -- ============================================================
    -- THÊM CỘT HÌNH ẢNH (VARBINARY) VÀO BẢNG MÓN ĂN & COMBO
    -- ============================================================
    ALTER TABLE MonAn ADD HinhAnh VARBINARY(MAX) NULL;
    ALTER TABLE Combo ADD HinhAnh VARBINARY(MAX) NULL;
    GO

CREATE TABLE ChiTietCombo (
    MaCombo INT NOT NULL,
    MaMon   INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    PRIMARY KEY (MaCombo, MaMon),
    FOREIGN KEY (MaCombo) REFERENCES Combo(MaCombo),
    FOREIGN KEY (MaMon)   REFERENCES MonAn(MaMon)
);

CREATE TABLE NhomTuyChon (
    MaNhom    INT           IDENTITY PRIMARY KEY,
    TenNhom   NVARCHAR(100) NOT NULL,
    BatBuoc   BIT           DEFAULT 0,
    ChonNhieu BIT           DEFAULT 0
);

CREATE TABLE TuyChon (
    MaTuyChon  INT           IDENTITY PRIMARY KEY,
    MaNhom     INT           NOT NULL,
    TenTuyChon NVARCHAR(100) NOT NULL,
    GiaBoSung  DECIMAL(12,2) DEFAULT 0 CHECK (GiaBoSung >= 0),
    FOREIGN KEY (MaNhom) REFERENCES NhomTuyChon(MaNhom)
);

CREATE TABLE ComboNhomTuyChon (
    MaCombo INT NOT NULL,
    MaNhom  INT NOT NULL,
    PRIMARY KEY (MaCombo, MaNhom),
    FOREIGN KEY (MaCombo) REFERENCES Combo(MaCombo),
    FOREIGN KEY (MaNhom)  REFERENCES NhomTuyChon(MaNhom)
);

CREATE TABLE DinhMucNguyenLieu (
    MaDinhMuc      INT           IDENTITY PRIMARY KEY,
    MaMon          INT           NULL,
    MaCombo        INT           NULL,
    MaNguyenLieu   INT           NOT NULL,
    SoLuongTieuHao DECIMAL(12,4) NOT NULL CHECK (SoLuongTieuHao > 0),
    CONSTRAINT CHK_DinhMuc_MonOrCombo CHECK ((MaMon IS NOT NULL AND MaCombo IS NULL) OR (MaMon IS NULL AND MaCombo IS NOT NULL)),
    FOREIGN KEY (MaMon)        REFERENCES MonAn(MaMon),
    FOREIGN KEY (MaCombo)      REFERENCES Combo(MaCombo),
    FOREIGN KEY (MaNguyenLieu) REFERENCES NguyenLieu(MaNguyenLieu)
);
GO
USE QL_ChuoiJollibee_ver6;
GO

-- ============================================================
--  5. CA LÀM & KHUYẾN MÃI
-- ============================================================
CREATE TABLE CaLam (
    MaCaLam    INT          IDENTITY PRIMARY KEY,
    TenCa      NVARCHAR(30) NOT NULL,
    GioBatDau  TIME         NOT NULL,
    GioKetThuc TIME         NOT NULL,
    LoaiCa     NVARCHAR(20) NOT NULL DEFAULT N'FullTime'
               CONSTRAINT CHK_LoaiCa CHECK (LoaiCa IN (N'FullTime', N'PartTime')),
    MaChiNhanh INT          NOT NULL,
    FOREIGN KEY (MaChiNhanh) REFERENCES ChiNhanh(MaChiNhanh)
);

CREATE TABLE BangPhanCong (
    MaPhanCong  INT      IDENTITY PRIMARY KEY,
    MaNhanVien  INT      NOT NULL,
    MaCaLam     INT      NOT NULL,
    NgayLamViec DATE     NOT NULL,
    GioVaoThuc  DATETIME NULL,
    GioRaThuc   DATETIME NULL,
    TrangThai   NVARCHAR(20) DEFAULT N'KeDat',
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaCaLam)    REFERENCES CaLam(MaCaLam)
);

CREATE TABLE KhuyenMai (
    MaKhuyenMai  INT           IDENTITY PRIMARY KEY,
    TenKhuyenMai NVARCHAR(100) NOT NULL,
    Loai         NVARCHAR(20)  NOT NULL CHECK (Loai IN (N'PhanTram', N'SoTien')),
    GiaTri       DECIMAL(12,2) NOT NULL CHECK (GiaTri >= 0),
    NgayBatDau   DATETIME      NOT NULL,
    NgayKetThuc  DATETIME      NOT NULL
);

CREATE TABLE MaVoucher (
    MaVoucher      INT          IDENTITY PRIMARY KEY,
    Code           VARCHAR(30)  UNIQUE NOT NULL,
    MaKhuyenMai    INT          NOT NULL,
    MaKhachHang    INT          NULL,
    SoLanDungToiDa INT          NOT NULL DEFAULT 1,
    SoLanDaDung    INT          NOT NULL DEFAULT 0,
    NgayHetHan     DATETIME     NOT NULL,
    FOREIGN KEY (MaKhuyenMai) REFERENCES KhuyenMai(MaKhuyenMai),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang)
);

CREATE TABLE LichSuDungVoucher (
    MaLichSu  INT      IDENTITY PRIMARY KEY,
    MaVoucher INT      NOT NULL,
    MaDonHang INT      NOT NULL, -- FK sẽ add sau
    ThoiGian  DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaVoucher) REFERENCES MaVoucher(MaVoucher)
);

-- ============================================================
--  6. ĐẶT TIỆC SINH NHẬT (THAY THẾ ĐẶT BÀN CŨ)
-- ============================================================
CREATE TABLE GoiTiecSinhNhat (
    MaGoi           INT           IDENTITY PRIMARY KEY,
    TenGoi          NVARCHAR(100) NOT NULL,
    GiaTrenMoiTreEm DECIMAL(12,2),
    MoTa            NVARCHAR(500)
);

CREATE TABLE ChiTietGoiTiecSinhNhat (
    MaChiTietGoi INT IDENTITY PRIMARY KEY,
    MaGoi        INT          NOT NULL,
    LoaiSanPham  NVARCHAR(20) NOT NULL CHECK (LoaiSanPham IN (N'Món ăn', N'Combo')),
    MaMon        INT          NULL,
    MaCombo      INT          NULL,
    SoLuong      INT          NOT NULL DEFAULT 1 CHECK (SoLuong > 0),
    CONSTRAINT CHK_ChiTietGoiTiec_MonOrCombo CHECK ((MaMon IS NOT NULL AND MaCombo IS NULL) OR (MaMon IS NULL AND MaCombo IS NOT NULL)),
    FOREIGN KEY (MaGoi)   REFERENCES GoiTiecSinhNhat(MaGoi),
    FOREIGN KEY (MaMon)   REFERENCES MonAn(MaMon),
    FOREIGN KEY (MaCombo) REFERENCES Combo(MaCombo)
);

CREATE TABLE PhieuDatTiecSinhNhat (
    MaPhieuDatTiec     INT           IDENTITY PRIMARY KEY,
    MaChiNhanh         INT           NOT NULL,
    MaKhachHang        INT           NULL,
    TenBe              NVARCHAR(100) NOT NULL,
    NgayToChuc         DATE          NOT NULL,
    KhungGio           NVARCHAR(50),
    SoLuongTre         INT           DEFAULT 0,
    MaGoiTiec          INT,
    CoSuDungPhongRieng BIT           DEFAULT 0,
    GhiChu             NVARCHAR(500),
    TrangThai          NVARCHAR(50)  DEFAULT N'ChoXacNhan' 
                       CHECK (TrangThai IN (N'ChoXacNhan', N'DaDatCoc', N'DaThanhToanDu', N'HoanThanh', N'Huy')),
    FOREIGN KEY (MaChiNhanh) REFERENCES ChiNhanh(MaChiNhanh),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    FOREIGN KEY (MaGoiTiec)  REFERENCES GoiTiecSinhNhat(MaGoi)
);

-- ============================================================
--  7. ĐƠN HÀNG & THANH TOÁN (V6 LUỒNG MỚI)
-- ============================================================
CREATE TABLE DonHang (
    MaDonHang          INT           IDENTITY PRIMARY KEY,
    MaChiNhanh         INT           NOT NULL,
    MaKhachHang        INT           NULL,
    MaKhuyenMai        INT           NULL,
    MaVoucher          INT           NULL,
    MaNhanVien         INT           NULL,         
    MaPhieuDatTiec     INT           NULL, -- V6: Liên kết tiệc sinh nhật
    MaCaLam            INT           NULL,
    NgayLap            DATETIME      DEFAULT GETDATE(),

    LoaiDonHang        NVARCHAR(20)  NOT NULL DEFAULT N'EatIn' CHECK (LoaiDonHang IN (N'EatIn', N'TakeAway', N'Delivery')),
    KenhDatHang        NVARCHAR(20)  NOT NULL DEFAULT N'TaiQuay' CHECK (KenhDatHang IN (N'TaiQuay', N'Hotline')), -- V6: Đã bỏ App
    
    GhiChuNhanDien     NVARCHAR(100) NULL, -- V6: Dùng ghi chú tên thay vì SoBan, SoBuzzer

    MaTongDaiVien      INT           NULL,
    SDTGiaoHang        VARCHAR(15)   NULL,
    DiaChiGiaoHang     NVARCHAR(255) NULL,

    TongTienGoc        DECIMAL(12,2) DEFAULT 0 CHECK (TongTienGoc >= 0),
    GiamGia            DECIMAL(12,2) DEFAULT 0 CHECK (GiamGia >= 0),
    TongThanhToan      DECIMAL(12,2) DEFAULT 0 CHECK (TongThanhToan >= 0),

    TrangThaiDonHang   NVARCHAR(30)  NOT NULL DEFAULT N'ChoDuyet' CHECK (TrangThaiDonHang IN (N'ChoDuyet', N'DangLam', N'SanSang', N'DangGiao', N'HoanThanh', N'Huy')),
    TrangThaiThanhToan NVARCHAR(30)  NOT NULL DEFAULT N'ChoThanhToan' CHECK (TrangThaiThanhToan IN (N'ChoThanhToan', N'DaThanhToan', N'HoanTien')),

    DaDiemThuong       BIT           DEFAULT 0,
    
    CONSTRAINT CHK_Hotline CHECK (KenhDatHang <> N'Hotline' OR (MaTongDaiVien IS NOT NULL AND SDTGiaoHang IS NOT NULL)),
    
    FOREIGN KEY (MaChiNhanh)     REFERENCES ChiNhanh(MaChiNhanh),
    FOREIGN KEY (MaKhachHang)    REFERENCES KhachHang(MaKhachHang),
    FOREIGN KEY (MaKhuyenMai)    REFERENCES KhuyenMai(MaKhuyenMai),
    FOREIGN KEY (MaVoucher)      REFERENCES MaVoucher(MaVoucher),
    FOREIGN KEY (MaNhanVien)     REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaTongDaiVien)  REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaPhieuDatTiec) REFERENCES PhieuDatTiecSinhNhat(MaPhieuDatTiec),
    FOREIGN KEY (MaCaLam)        REFERENCES CaLam(MaCaLam)
);

-- Bổ sung khóa ngoại cho các bảng phụ thuộc
ALTER TABLE LichSuDungVoucher ADD FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang);

CREATE TABLE ChiTietDonHang (
    MaChiTiet INT IDENTITY PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaMon     INT NULL,
    MaCombo   INT NULL,
    SoLuong   INT NOT NULL CHECK (SoLuong > 0),
    DonGia    DECIMAL(12,2) NOT NULL,
    ThanhTien DECIMAL(12,2) NOT NULL,
    CONSTRAINT CHK_MonOrCombo CHECK ((MaMon IS NOT NULL AND MaCombo IS NULL) OR (MaMon IS NULL AND MaCombo IS NOT NULL)),
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaMon)     REFERENCES MonAn(MaMon),
    FOREIGN KEY (MaCombo)   REFERENCES Combo(MaCombo)
);

CREATE TABLE ChiTietDonHang_TuyChon (
    MaChiTiet INT NOT NULL,
    MaTuyChon INT NOT NULL,
    PRIMARY KEY (MaChiTiet, MaTuyChon),
    FOREIGN KEY (MaChiTiet) REFERENCES ChiTietDonHang(MaChiTiet),
    FOREIGN KEY (MaTuyChon) REFERENCES TuyChon(MaTuyChon)
);

CREATE TABLE PhieuXuat (
    MaPhieuXuat INT      IDENTITY PRIMARY KEY,
    MaDonHang   INT      NOT NULL,
    MaChiNhanh  INT      NOT NULL,
    NgayXuat    DATETIME DEFAULT GETDATE(),
    MaNhanVien  INT      NULL,
    FOREIGN KEY (MaDonHang)  REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaChiNhanh) REFERENCES ChiNhanh(MaChiNhanh),
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE ChiTietPhieuXuat (
    MaPhieuXuat  INT           NOT NULL,
    MaNguyenLieu INT           NOT NULL,
    SoLuong      DECIMAL(12,4) NOT NULL CHECK (SoLuong > 0),
    PRIMARY KEY (MaPhieuXuat, MaNguyenLieu),
    FOREIGN KEY (MaPhieuXuat)  REFERENCES PhieuXuat(MaPhieuXuat),
    FOREIGN KEY (MaNguyenLieu) REFERENCES NguyenLieu(MaNguyenLieu)
);

CREATE TABLE ThanhToan (
    MaThanhToan INT IDENTITY PRIMARY KEY,
    MaDonHang   INT NOT NULL,
    PhuongThuc  NVARCHAR(30) NOT NULL,
    SoTien      DECIMAL(12,2) NOT NULL CHECK (SoTien > 0),
    ThoiGian    DATETIME DEFAULT GETDATE(),
    TrangThai   NVARCHAR(20) DEFAULT N'ThanhCong',
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang)
);

CREATE TABLE LichSuThaoTacDonHang (
    MaLichSu    INT IDENTITY PRIMARY KEY,
    MaDonHang   INT NOT NULL,
    LoaiThaoTac NVARCHAR(50) NOT NULL,
    NoiDung     NVARCHAR(500) NULL,
    MaNhanVien  INT NULL,
    ThoiGian    DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

-- ============================================================
--  8. CHI PHÍ VẬN HÀNH (V6), LỊCH SỬ VÀ KPI
-- ============================================================
CREATE TABLE ChiPhiVanHanh (
    MaChiPhi         INT           IDENTITY PRIMARY KEY,
    MaChiNhanh       INT           NOT NULL,
    Thang            INT           NOT NULL,
    Nam              INT           NOT NULL,
    TienDien         DECIMAL(15,2) DEFAULT 0,
    TienNuoc         DECIMAL(15,2) DEFAULT 0,
    TienMatBang      DECIMAL(15,2) DEFAULT 0,
    PhiBaoTriMayLanh DECIMAL(15,2) DEFAULT 0,
    PhiBaoTriBep     DECIMAL(15,2) DEFAULT 0,
    PhiLocGioDau     DECIMAL(15,2) DEFAULT 0,
    ChiPhiKhac       DECIMAL(15,2) DEFAULT 0,
    TongChiPhi       AS (TienDien + TienNuoc + TienMatBang + PhiBaoTriMayLanh + PhiBaoTriBep + PhiLocGioDau + ChiPhiKhac),
    GhiChu           NVARCHAR(500),
    FOREIGN KEY (MaChiNhanh) REFERENCES ChiNhanh(MaChiNhanh)
);

CREATE TABLE LichSuDiem (
    MaLichSu    INT IDENTITY PRIMARY KEY,
    MaKhachHang INT NOT NULL,
    MaDonHang   INT NULL,
    LoaiThayDoi NVARCHAR(20) NOT NULL,
    SoDiem      INT NOT NULL,
    DiemTruoc   INT NOT NULL,
    DiemSau     INT NOT NULL,
    NgayThayDoi DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    FOREIGN KEY (MaDonHang)   REFERENCES DonHang(MaDonHang)
);

CREATE TABLE KPI_ChiNhanh (
    MaKPI           INT IDENTITY PRIMARY KEY,
    MaChiNhanh      INT NOT NULL,
    Thang           TINYINT NOT NULL,
    Nam             SMALLINT NOT NULL,
    ChiTieuDoanhThu DECIMAL(15,2) NOT NULL,
    DoanhThuThucTe  DECIMAL(15,2) DEFAULT 0,
    FOREIGN KEY (MaChiNhanh) REFERENCES ChiNhanh(MaChiNhanh)
);
GO
