using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_QuanLyDonHang
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
        }

        private void EnsureLichSuThaoTacDonHangTable()
        {
            db.ExecuteCommand(@"
IF OBJECT_ID(N'dbo.LichSuThaoTacDonHang', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LichSuThaoTacDonHang
    (
        MaLichSu INT IDENTITY PRIMARY KEY,
        MaDonHang INT NOT NULL,
        LoaiThaoTac NVARCHAR(50) NOT NULL,
        NoiDung NVARCHAR(500) NULL,
        MaNhanVien INT NULL,
        ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (MaDonHang) REFERENCES dbo.DonHang(MaDonHang),
        FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien)
    )
END");
        }

        public List<ET_LichSuThaoTacDonHang> LayLichSuThaoTacDonHang(int maDonHang)
        {
            ResetDataContext();
            EnsureLichSuThaoTacDonHangTable();

            return db.ExecuteQuery<ET_LichSuThaoTacDonHang>(@"
SELECT ls.MaLichSu,
       ls.MaDonHang,
       ls.LoaiThaoTac,
       ls.NoiDung,
       ls.MaNhanVien,
       ISNULL(nv.TenNhanVien, N'Hệ thống') AS TenNhanVien,
       ls.ThoiGian
FROM dbo.LichSuThaoTacDonHang ls
LEFT JOIN dbo.NhanVien nv ON nv.MaNhanVien = ls.MaNhanVien
WHERE ls.MaDonHang = {0}
ORDER BY ls.ThoiGian DESC, ls.MaLichSu DESC", maDonHang).ToList();
        }

        public void GhiLichSuThaoTacDonHang(int maDonHang, string loaiThaoTac, string noiDung, int? maNhanVien)
        {
            ResetDataContext();
            EnsureLichSuThaoTacDonHangTable();
            GhiLichSuThaoTacTrongContext(maDonHang, loaiThaoTac, noiDung, maNhanVien);
            db.SubmitChanges();
        }

        private void GhiLichSuThaoTacTrongContext(int maDonHang, string loaiThaoTac, string noiDung, int? maNhanVien)
        {
            EnsureLichSuThaoTacDonHangTable();
            db.ExecuteCommand(@"
INSERT INTO dbo.LichSuThaoTacDonHang (MaDonHang, LoaiThaoTac, NoiDung, MaNhanVien, ThoiGian)
VALUES ({0}, {1}, {2}, {3}, GETDATE())",
                maDonHang,
                loaiThaoTac ?? "",
                noiDung ?? "",
                maNhanVien.HasValue && maNhanVien.Value > 0 ? (object)maNhanVien.Value : DBNull.Value);
        }

        public List<ET_ComboChiNhanh> LayDanhSachChiNhanh()
        {
            ResetDataContext();

            return db.ChiNhanhs
                .Where(x => x.TrangThai == null || x.TrangThai == true)
                .OrderBy(x => x.TenChiNhanh)
                .Select(x => new ET_ComboChiNhanh
                {
                    MaChiNhanh = x.MaChiNhanh,
                    TenChiNhanh = x.TenChiNhanh
                })
                .ToList();
        }

        public List<ET_ComboNhanVien> LayDanhSachNhanVien(int? maChiNhanh)
        {
            ResetDataContext();

            var query = db.NhanViens.AsQueryable();

            if (maChiNhanh.HasValue && maChiNhanh.Value > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh.Value);

            return query
                .Where(x => x.TrangThai == null || x.TrangThai == true)
                .OrderBy(x => x.TenNhanVien)
                .Select(x => new ET_ComboNhanVien
                {
                    MaNhanVien = x.MaNhanVien,
                    TenNhanVien = x.TenNhanVien
                })
                .ToList();
        }

        public List<ET_CaLam> LayDanhSachCaLam(int? maChiNhanh)
        {
            ResetDataContext();

            var query = db.CaLams.AsQueryable();

            if (maChiNhanh.HasValue && maChiNhanh.Value > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh.Value);

            return query
                .OrderBy(x => x.GioBatDau)
                .ThenBy(x => x.TenCa)
                .Select(x => new ET_CaLam
                {
                    MaCaLam = x.MaCaLam,
                    TenCa = x.TenCa,
                    GioBatDau = x.GioBatDau,
                    GioKetThuc = x.GioKetThuc,
                    LoaiCa = x.LoaiCa,
                    MaChiNhanh = x.MaChiNhanh,
                    TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : ""
                })
                .ToList();
        }

        public List<ET_ComboKhachHang> LayDanhSachKhachHang()
        {
            ResetDataContext();

            return db.KhachHangs
                .OrderBy(x => x.TenKhachHang)
                .ThenBy(x => x.DienThoai)
                .ToList()
                .Select(x => new ET_ComboKhachHang
                {
                    MaKhachHang = x.MaKhachHang,
                    TenKhachHang = string.IsNullOrWhiteSpace(x.TenKhachHang) ? "Khách #" + x.MaKhachHang : x.TenKhachHang,
                    DienThoai = x.DienThoai
                })
                .ToList();
        }

        public List<ET_PhieuDatTiecSinhNhat> LayPhieuDatTiecTheoChiNhanh(int? maChiNhanh)
        {
            ResetDataContext();

            var query = db.PhieuDatTiecSinhNhats.AsQueryable();

            if (maChiNhanh.HasValue && maChiNhanh.Value > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh.Value);

            return query
                .Where(x => x.TrangThai != "Huy")
                .OrderByDescending(x => x.NgayToChuc)
                .ThenByDescending(x => x.MaPhieuDatTiec)
                .Take(200)
                .ToList()
                .Select(x => new ET_PhieuDatTiecSinhNhat
                {
                    MaPhieuDatTiec = x.MaPhieuDatTiec,
                    MaChiNhanh = x.MaChiNhanh,
                    TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                    MaKhachHang = x.MaKhachHang,
                    TenKhachHang = x.KhachHang != null ? x.KhachHang.TenKhachHang : "",
                    DienThoaiKhachHang = x.KhachHang != null ? x.KhachHang.DienThoai : "",
                    TenBe = x.TenBe,
                    NgayToChuc = x.NgayToChuc,
                    KhungGio = x.KhungGio,
                    SoLuongTre = x.SoLuongTre.GetValueOrDefault(),
                    MaGoiTiec = x.MaGoiTiec,
                    TenGoi = x.GoiTiecSinhNhat != null ? x.GoiTiecSinhNhat.TenGoi : "",
                    CoSuDungPhongRieng = x.CoSuDungPhongRieng.GetValueOrDefault(),
                    GhiChu = x.GhiChu,
                    TrangThai = x.TrangThai
                })
                .ToList();
        }

        public List<ET_LuaChonSanPhamDonHang> LayDanhSachSanPham(string loaiSanPham)
        {
            ResetDataContext();

            if (loaiSanPham == "Combo")
            {
                return db.Combos
                    .Where(x => x.TrangThai == null || x.TrangThai == true)
                    .OrderBy(x => x.TenCombo)
                    .Select(x => new ET_LuaChonSanPhamDonHang
                    {
                        LoaiSanPham = "Combo",
                        MaSanPham = x.MaCombo,
                        TenSanPham = x.TenCombo,
                        GiaBan = x.GiaCombo,
                        TrangThai = x.TrangThai ?? true
                    })
                    .ToList();
            }

            return db.MonAns
                .Where(x => x.TrangThai == null || x.TrangThai == true)
                .OrderBy(x => x.TenMon)
                .Select(x => new ET_LuaChonSanPhamDonHang
                {
                    LoaiSanPham = "Món ăn",
                    MaSanPham = x.MaMon,
                    TenSanPham = x.TenMon,
                    GiaBan = x.GiaBan,
                    TrangThai = x.TrangThai ?? true
                })
                .ToList();
        }

        public List<ET_TuyChonDonHang> LayDanhSachTuyChon()
        {
            ResetDataContext();

            return (from tc in db.TuyChons
                    join nhom in db.NhomTuyChons on tc.MaNhom equals nhom.MaNhom
                    orderby nhom.TenNhom, tc.TenTuyChon
                    select new ET_TuyChonDonHang
                    {
                        MaTuyChon = tc.MaTuyChon,
                        MaNhom = tc.MaNhom,
                        TenNhom = nhom.TenNhom,
                        TenTuyChon = tc.TenTuyChon,
                        GiaBoSung = tc.GiaBoSung ?? 0
                    })
                .ToList();
        }

        public List<ET_KhuyenMai> LayKhuyenMaiConHieuLuc()
        {
            ResetDataContext();
            DateTime now = DateTime.Now;

            return db.KhuyenMais
                .Where(x => x.NgayBatDau <= now
                    && x.NgayKetThuc >= now
                    && (x.Loai == "PhanTram" || x.Loai == "SoTien"))
                .OrderBy(x => x.TenKhuyenMai)
                .Select(x => new ET_KhuyenMai
                {
                    MaKhuyenMai = x.MaKhuyenMai,
                    TenKhuyenMai = x.TenKhuyenMai,
                    Loai = x.Loai,
                    GiaTri = x.GiaTri,
                    NgayBatDau = x.NgayBatDau,
                    NgayKetThuc = x.NgayKetThuc
                })
                .ToList();
        }

        public List<ET_Voucher> LayVoucherHopLe()
        {
            ResetDataContext();
            DateTime now = DateTime.Now;

            return (from v in db.MaVouchers
                    join km in db.KhuyenMais on v.MaKhuyenMai equals km.MaKhuyenMai
                    join kh in db.KhachHangs on v.MaKhachHang equals kh.MaKhachHang into khJoin
                    from kh in khJoin.DefaultIfEmpty()
                    where v.NgayHetHan >= now
                        && v.SoLanDaDung < v.SoLanDungToiDa
                        && km.NgayBatDau <= now
                        && km.NgayKetThuc >= now
                        && (km.Loai == "PhanTram" || km.Loai == "SoTien")
                    orderby v.Code
                    select new ET_Voucher
                    {
                        MaVoucher = v.MaVoucher1,
                        Code = v.Code,
                        MaKhuyenMai = v.MaKhuyenMai,
                        TenKhuyenMai = km.TenKhuyenMai,
                        MaKhachHang = v.MaKhachHang,
                        TenKhachHang = kh == null ? "" : kh.TenKhachHang,
                        DienThoaiKhachHang = kh == null ? "" : kh.DienThoai,
                        SoLanDungToiDa = v.SoLanDungToiDa,
                        SoLanDaDung = v.SoLanDaDung,
                        NgayHetHan = v.NgayHetHan
                    })
                .ToList();
        }

        public ET_LuaChonSanPhamDonHang LaySanPham(string loaiSanPham, int maSanPham)
        {
            ResetDataContext();

            if (loaiSanPham == "Combo")
            {
                return db.Combos
                    .Where(x => x.MaCombo == maSanPham)
                    .Select(x => new ET_LuaChonSanPhamDonHang
                    {
                        LoaiSanPham = "Combo",
                        MaSanPham = x.MaCombo,
                        TenSanPham = x.TenCombo,
                        GiaBan = x.GiaCombo,
                        TrangThai = x.TrangThai ?? true
                    })
                    .FirstOrDefault();
            }

            return db.MonAns
                .Where(x => x.MaMon == maSanPham)
                .Select(x => new ET_LuaChonSanPhamDonHang
                {
                    LoaiSanPham = "Món ăn",
                    MaSanPham = x.MaMon,
                    TenSanPham = x.TenMon,
                    GiaBan = x.GiaBan,
                    TrangThai = x.TrangThai ?? true
                })
                .FirstOrDefault();
        }

        public List<ET_TuyChonDonHang> LayTuyChonTheoDanhSach(List<int> maTuyChon)
        {
            ResetDataContext();

            if (maTuyChon == null || maTuyChon.Count == 0)
                return new List<ET_TuyChonDonHang>();

            return (from tc in db.TuyChons
                    join nhom in db.NhomTuyChons on tc.MaNhom equals nhom.MaNhom
                    where maTuyChon.Contains(tc.MaTuyChon)
                    orderby nhom.TenNhom, tc.TenTuyChon
                    select new ET_TuyChonDonHang
                    {
                        MaTuyChon = tc.MaTuyChon,
                        MaNhom = tc.MaNhom,
                        TenNhom = nhom.TenNhom,
                        TenTuyChon = tc.TenTuyChon,
                        GiaBoSung = tc.GiaBoSung ?? 0
                    })
                .ToList();
        }

        public List<ET_DonHang> LayDanhSachDonHang()
        {
            return TimKiemDonHang("", 0, "Tất cả", "Tất cả", "Tất cả", null, null);
        }

        public List<ET_DonHang> TimKiemDonHang(string tuKhoa, int maChiNhanh, string trangThai, string loaiDonHang, string kenhDatHang, DateTime? tuNgay, DateTime? denNgay, int maNhanVien = 0, int maCaLam = 0)
        {
            ResetDataContext();

            var query = db.DonHangs.AsQueryable();

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            if (maNhanVien > 0)
                query = query.Where(x => x.MaNhanVien == maNhanVien);

            if (maCaLam > 0)
                query = query.Where(x => x.MaCaLam == maCaLam);

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
                query = query.Where(x => x.TrangThaiDonHang == trangThai);

            if (!string.IsNullOrWhiteSpace(loaiDonHang) && loaiDonHang != "Tất cả")
                query = query.Where(x => x.LoaiDonHang == loaiDonHang);

            if (!string.IsNullOrWhiteSpace(kenhDatHang) && kenhDatHang != "Tất cả")
                query = query.Where(x => x.KenhDatHang == kenhDatHang);

            if (tuNgay.HasValue)
                query = query.Where(x => x.NgayLap >= tuNgay.Value.Date);

            if (denNgay.HasValue)
            {
                DateTime denNgayKetThuc = denNgay.Value.Date.AddDays(1);
                query = query.Where(x => x.NgayLap < denNgayKetThuc);
            }

            List<ET_DonHang> list = query
                .OrderByDescending(x => x.MaDonHang)
                .Take(300)
                .ToList()
                .Select(MapDonHang)
                .ToList();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                list = list
                    .Where(x => x.MaDonHang.ToString().Contains(tuKhoa)
                        || (x.TenChiNhanh ?? "").Contains(tuKhoa)
                        || (x.TenKhachHang ?? "").Contains(tuKhoa)
                        || (x.DienThoaiKhachHang ?? "").Contains(tuKhoa)
                        || (x.TenNhanVien ?? "").Contains(tuKhoa)
                        || (x.TenCa ?? "").Contains(tuKhoa)
                        || (x.TenBeDatTiec ?? "").Contains(tuKhoa)
                        || (x.TenTongDaiVien ?? "").Contains(tuKhoa)
                        || (x.GhiChuNhanDien ?? "").Contains(tuKhoa)
                        || (x.SDTGiaoHang ?? "").Contains(tuKhoa)
                        || (x.DiaChiGiaoHang ?? "").Contains(tuKhoa))
                    .ToList();
            }

            return list;
        }

        public List<ET_ChiTietDonHang> LayChiTietDonHang(int maDonHang)
        {
            ResetDataContext();

            return db.ChiTietDonHangs
                .Where(x => x.MaDonHang == maDonHang)
                .OrderBy(x => x.MaChiTiet)
                .ToList()
                .Select(MapChiTietDonHang)
                .ToList();
        }

        public ET_DonHang LayDonHangTheoMa(int maDonHang)
        {
            ResetDataContext();

            DonHang donHang = db.DonHangs.FirstOrDefault(x => x.MaDonHang == maDonHang);
            return donHang == null ? null : MapDonHang(donHang);
        }

        public ET_HoaDonBanHang LayHoaDonBanHang(int maDonHang)
        {
            ResetDataContext();

            DonHang donHang = db.DonHangs.FirstOrDefault(x => x.MaDonHang == maDonHang);
            if (donHang == null)
                return null;

            List<ET_ChiTietDonHang> chiTietDonHang = db.ChiTietDonHangs
                .Where(x => x.MaDonHang == maDonHang)
                .OrderBy(x => x.MaChiTiet)
                .ToList()
                .Select(MapChiTietDonHang)
                .ToList();

            List<ET_ThanhToan> thanhToan = db.ThanhToans
                .Where(x => x.MaDonHang == maDonHang)
                .OrderBy(x => x.ThoiGian)
                .ThenBy(x => x.MaThanhToan)
                .Select(x => new ET_ThanhToan
                {
                    MaThanhToan = x.MaThanhToan,
                    MaDonHang = x.MaDonHang,
                    PhuongThuc = x.PhuongThuc,
                    SoTien = x.SoTien,
                    ThoiGian = x.ThoiGian,
                    TrangThai = x.TrangThai
                })
                .ToList();

            decimal tongDaThanhToan = thanhToan
                .Where(x => x.TrangThai == "ThanhCong")
                .Sum(x => x.SoTien);

            ET_HoaDonBanHang hoaDon = new ET_HoaDonBanHang
            {
                MaDonHang = donHang.MaDonHang,
                NgayLap = donHang.NgayLap,
                TenChiNhanh = donHang.ChiNhanh != null ? donHang.ChiNhanh.TenChiNhanh : "",
                TenNhanVien = donHang.NhanVien != null ? donHang.NhanVien.TenNhanVien : "",
                TenKhachHang = donHang.KhachHang != null ? donHang.KhachHang.TenKhachHang : "Khách lẻ",
                DienThoaiKhachHang = donHang.KhachHang != null ? donHang.KhachHang.DienThoai : "",
                LoaiDonHang = donHang.LoaiDonHang,
                KenhDatHang = donHang.KenhDatHang,
                GhiChuNhanDien = donHang.GhiChuNhanDien,
                SDTGiaoHang = donHang.SDTGiaoHang,
                DiaChiGiaoHang = donHang.DiaChiGiaoHang,
                MaPhieuDatTiec = donHang.MaPhieuDatTiec,
                TenBeDatTiec = donHang.PhieuDatTiecSinhNhat != null ? donHang.PhieuDatTiecSinhNhat.TenBe : "",
                TongTienGoc = donHang.TongTienGoc ?? 0,
                GiamGia = donHang.GiamGia ?? 0,
                TongThanhToan = donHang.TongThanhToan ?? 0,
                TongDaThanhToan = tongDaThanhToan,
                ConLai = Math.Max(0, (donHang.TongThanhToan ?? 0) - tongDaThanhToan),
                TrangThaiDonHang = donHang.TrangThaiDonHang,
                TrangThaiThanhToan = donHang.TrangThaiThanhToan,
                ThanhToan = thanhToan
            };

            int stt = 1;
            hoaDon.ChiTiet = chiTietDonHang
                .Select(x => new ET_ChiTietHoaDonBanHang
                {
                    STT = stt++,
                    LoaiSanPham = x.LoaiSanPham,
                    TenSanPham = x.TenSanPham,
                    TuyChon = x.TenTuyChonText,
                    SoLuong = x.SoLuong,
                    DonGia = x.DonGia,
                    ThanhTien = x.ThanhTien
                })
                .ToList();

            return hoaDon;
        }

        public ET_DonHang LayDonHangTheoPhieuDatTiec(int maPhieuDatTiec)
        {
            ResetDataContext();

            DonHang donHang = db.DonHangs
                .Where(x => x.MaPhieuDatTiec == maPhieuDatTiec && x.TrangThaiDonHang != "Huy")
                .OrderByDescending(x => x.MaDonHang)
                .FirstOrDefault();

            return donHang == null ? null : MapDonHang(donHang);
        }

        public List<ET_ThanhToan> LayThanhToanTheoDonHang(int maDonHang)
        {
            ResetDataContext();

            return db.ThanhToans
                .Where(x => x.MaDonHang == maDonHang)
                .OrderByDescending(x => x.ThoiGian)
                .ThenByDescending(x => x.MaThanhToan)
                .Select(x => new ET_ThanhToan
                {
                    MaThanhToan = x.MaThanhToan,
                    MaDonHang = x.MaDonHang,
                    PhuongThuc = x.PhuongThuc,
                    SoTien = x.SoTien,
                    ThoiGian = x.ThoiGian,
                    TrangThai = x.TrangThai
                })
                .ToList();
        }

        public decimal TinhTongDaThanhToan(int maDonHang)
        {
            ResetDataContext();

            return db.ThanhToans
                .Where(x => x.MaDonHang == maDonHang && x.TrangThai == "ThanhCong")
                .Select(x => (decimal?)x.SoTien)
                .Sum() ?? 0;
        }

        public List<ET_NhuCauNguyenLieuDonHang> TinhNhuCauNguyenLieu(int maDonHang)
        {
            ResetDataContext();

            DonHang donHang = db.DonHangs.FirstOrDefault(x => x.MaDonHang == maDonHang);
            if (donHang == null)
                return new List<ET_NhuCauNguyenLieuDonHang>();

            return MapNhuCauNguyenLieu(donHang, TinhNhuCauNguyenLieuRaw(donHang));
        }

        public string KiemTraCoTheHoanThanhVaTruKho(int maDonHang)
        {
            ResetDataContext();

            DonHang donHang = db.DonHangs.FirstOrDefault(x => x.MaDonHang == maDonHang);
            if (donHang == null)
                return "Không tìm thấy đơn hàng";

            return KiemTraCoTheHoanThanhTrongContext(donHang);
        }

        public decimal TinhGiamGiaKhuyenMai(int maKhuyenMai, decimal tongTienGoc)
        {
            ResetDataContext();

            KhuyenMai khuyenMai = db.KhuyenMais.FirstOrDefault(x => x.MaKhuyenMai == maKhuyenMai);
            return khuyenMai == null ? 0 : TinhGiamGia(khuyenMai, tongTienGoc);
        }

        public decimal TinhGiamGiaVoucher(int maVoucher, decimal tongTienGoc)
        {
            ResetDataContext();

            MaVoucher voucher = db.MaVouchers.FirstOrDefault(x => x.MaVoucher1 == maVoucher);
            return voucher == null || voucher.KhuyenMai == null ? 0 : TinhGiamGia(voucher.KhuyenMai, tongTienGoc);
        }

        public int TaoDonHang(ET_DonHang et)
        {
            ResetDataContext();
            EnsureLichSuThaoTacDonHangTable();

            if (db.Connection.State != ConnectionState.Open)
                db.Connection.Open();

            using (DbTransaction transaction = db.Connection.BeginTransaction())
            {
                db.Transaction = transaction;
                try
                {
                    decimal tongTienGoc = et.ChiTiet.Sum(x => x.ThanhTien);

                    DonHang donHang = new DonHang
                    {
                        MaChiNhanh = et.MaChiNhanh,
                        MaKhachHang = et.MaKhachHang,
                        MaPhieuDatTiec = et.MaPhieuDatTiec,
                        MaNhanVien = et.MaNhanVien,
                        MaCaLam = et.MaCaLam,
                        NgayLap = DateTime.Now,
                        LoaiDonHang = et.LoaiDonHang,
                        KenhDatHang = et.KenhDatHang,
                        GhiChuNhanDien = et.GhiChuNhanDien,
                        MaTongDaiVien = et.MaTongDaiVien,
                        SDTGiaoHang = et.SDTGiaoHang,
                        DiaChiGiaoHang = et.DiaChiGiaoHang,
                        TongTienGoc = tongTienGoc,
                        GiamGia = 0,
                        TongThanhToan = tongTienGoc,
                        TrangThaiDonHang = "ChoDuyet",
                        TrangThaiThanhToan = "ChoThanhToan",
                        DaDiemThuong = false
                    };

                    db.DonHangs.InsertOnSubmit(donHang);
                    db.SubmitChanges();

                    foreach (ET_ChiTietDonHang detail in et.ChiTiet)
                    {
                        ChiTietDonHang chiTiet = new ChiTietDonHang
                        {
                            MaDonHang = donHang.MaDonHang,
                            MaMon = detail.MaMon,
                            MaCombo = detail.MaCombo,
                            SoLuong = detail.SoLuong,
                            DonGia = detail.DonGia,
                            ThanhTien = detail.ThanhTien
                        };

                        db.ChiTietDonHangs.InsertOnSubmit(chiTiet);
                        db.SubmitChanges();

                        if (detail.MaMon.HasValue && detail.MaTuyChon != null)
                        {
                            foreach (int maTuyChon in detail.MaTuyChon.Distinct())
                            {
                                db.ChiTietDonHang_TuyChons.InsertOnSubmit(new ChiTietDonHang_TuyChon
                                {
                                    MaChiTiet = chiTiet.MaChiTiet,
                                    MaTuyChon = maTuyChon
                                });
                            }
                        }
                    }

                    db.SubmitChanges();
                    GhiLichSuThaoTacTrongContext(donHang.MaDonHang, "TaoDon", "Tạo đơn hàng", donHang.MaNhanVien);
                    transaction.Commit();
                    return donHang.MaDonHang;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    db.Transaction = null;
                    db.Connection.Close();
                }
            }
        }

        public int ChotDonHangPOS(ET_DonHang et, string phuongThuc, decimal soTien, out string loi)
        {
            ResetDataContext();
            EnsureLichSuThaoTacDonHangTable();
            loi = "";

            if (db.Connection.State != ConnectionState.Open)
                db.Connection.Open();

            using (DbTransaction transaction = db.Connection.BeginTransaction())
            {
                db.Transaction = transaction;
                try
                {
                    decimal tongTienGoc = et.ChiTiet.Sum(x => x.ThanhTien);
                    decimal giamGia = 0;
                    int? maKhuyenMai = null;
                    int? maVoucher = null;

                    if (et.MaVoucher.HasValue && et.MaVoucher.Value > 0)
                    {
                        MaVoucher voucher = db.MaVouchers.FirstOrDefault(x => x.MaVoucher1 == et.MaVoucher.Value);
                        DateTime now = DateTime.Now;
                        if (voucher == null
                            || voucher.KhuyenMai == null
                            || voucher.NgayHetHan < now
                            || voucher.SoLanDaDung >= voucher.SoLanDungToiDa
                            || voucher.KhuyenMai.NgayBatDau > now
                            || voucher.KhuyenMai.NgayKetThuc < now
                            || (voucher.KhuyenMai.Loai != "PhanTram" && voucher.KhuyenMai.Loai != "SoTien"))
                        {
                            transaction.Rollback();
                            loi = "Voucher không hợp lệ, hết hạn hoặc đã hết lượt dùng";
                            return 0;
                        }

                        giamGia = TinhGiamGia(voucher.KhuyenMai, tongTienGoc);
                        maKhuyenMai = voucher.MaKhuyenMai;
                        maVoucher = voucher.MaVoucher1;
                        voucher.SoLanDaDung += 1;
                    }
                    else if (et.MaKhuyenMai.HasValue && et.MaKhuyenMai.Value > 0)
                    {
                        KhuyenMai khuyenMai = db.KhuyenMais.FirstOrDefault(x => x.MaKhuyenMai == et.MaKhuyenMai.Value);
                        DateTime now = DateTime.Now;
                        if (khuyenMai == null
                            || khuyenMai.NgayBatDau > now
                            || khuyenMai.NgayKetThuc < now
                            || (khuyenMai.Loai != "PhanTram" && khuyenMai.Loai != "SoTien"))
                        {
                            transaction.Rollback();
                            loi = "Khuyến mãi không hợp lệ hoặc đã hết hạn";
                            return 0;
                        }

                        giamGia = TinhGiamGia(khuyenMai, tongTienGoc);
                        maKhuyenMai = khuyenMai.MaKhuyenMai;
                    }

                    decimal tongThanhToan = Math.Max(0, tongTienGoc - giamGia);
                    if (soTien != tongThanhToan)
                    {
                        transaction.Rollback();
                        loi = "POS nhanh chỉ chốt khi thanh toán đủ số tiền còn lại";
                        return 0;
                    }

                    DonHang donHang = new DonHang
                    {
                        MaChiNhanh = et.MaChiNhanh,
                        MaKhachHang = et.MaKhachHang,
                        MaPhieuDatTiec = et.MaPhieuDatTiec,
                        MaNhanVien = et.MaNhanVien,
                        MaCaLam = et.MaCaLam,
                        NgayLap = DateTime.Now,
                        LoaiDonHang = et.LoaiDonHang,
                        KenhDatHang = et.KenhDatHang,
                        GhiChuNhanDien = et.GhiChuNhanDien,
                        MaTongDaiVien = et.MaTongDaiVien,
                        SDTGiaoHang = et.SDTGiaoHang,
                        DiaChiGiaoHang = et.DiaChiGiaoHang,
                        TongTienGoc = tongTienGoc,
                        GiamGia = giamGia,
                        TongThanhToan = tongThanhToan,
                        MaKhuyenMai = maKhuyenMai,
                        MaVoucher = maVoucher,
                        TrangThaiDonHang = "ChoDuyet",
                        TrangThaiThanhToan = "DaThanhToan",
                        DaDiemThuong = false
                    };

                    db.DonHangs.InsertOnSubmit(donHang);
                    db.SubmitChanges();

                    foreach (ET_ChiTietDonHang detail in et.ChiTiet)
                    {
                        ChiTietDonHang chiTiet = new ChiTietDonHang
                        {
                            MaDonHang = donHang.MaDonHang,
                            MaMon = detail.MaMon,
                            MaCombo = detail.MaCombo,
                            SoLuong = detail.SoLuong,
                            DonGia = detail.DonGia,
                            ThanhTien = detail.ThanhTien
                        };

                        db.ChiTietDonHangs.InsertOnSubmit(chiTiet);
                        db.SubmitChanges();

                        if (detail.MaMon.HasValue && detail.MaTuyChon != null)
                        {
                            foreach (int maTuyChon in detail.MaTuyChon.Distinct())
                            {
                                db.ChiTietDonHang_TuyChons.InsertOnSubmit(new ChiTietDonHang_TuyChon
                                {
                                    MaChiTiet = chiTiet.MaChiTiet,
                                    MaTuyChon = maTuyChon
                                });
                            }
                        }
                    }

                    if (maVoucher.HasValue)
                    {
                        db.LichSuDungVouchers.InsertOnSubmit(new LichSuDungVoucher
                        {
                            MaDonHang = donHang.MaDonHang,
                            MaVoucher = maVoucher.Value,
                            ThoiGian = DateTime.Now
                        });
                    }

                    db.ThanhToans.InsertOnSubmit(new ThanhToan
                    {
                        MaDonHang = donHang.MaDonHang,
                        PhuongThuc = phuongThuc,
                        SoTien = soTien,
                        ThoiGian = DateTime.Now,
                        TrangThai = "ThanhCong"
                    });
                    db.SubmitChanges();
                    GhiLichSuThaoTacTrongContext(donHang.MaDonHang, "TaoDon", "Tạo đơn POS nhanh", donHang.MaNhanVien);
                    GhiLichSuThaoTacTrongContext(donHang.MaDonHang, "ThanhToan", "Thanh toán " + soTien.ToString("N0") + " bằng " + phuongThuc, donHang.MaNhanVien);

                    string loiHoanThanh = KiemTraCoTheHoanThanhTrongContext(donHang);
                    if (!string.IsNullOrWhiteSpace(loiHoanThanh))
                    {
                        transaction.Rollback();
                        loi = loiHoanThanh;
                        return 0;
                    }

                    List<NhuCauNguyenLieuRaw> nhuCau = TinhNhuCauNguyenLieuRaw(donHang);
                    PhieuXuat phieuXuat = new PhieuXuat
                    {
                        MaDonHang = donHang.MaDonHang,
                        MaChiNhanh = donHang.MaChiNhanh,
                        MaNhanVien = donHang.MaNhanVien,
                        NgayXuat = DateTime.Now
                    };
                    db.PhieuXuats.InsertOnSubmit(phieuXuat);

                    foreach (NhuCauNguyenLieuRaw item in nhuCau)
                    {
                        KhoChiNhanh kho = db.KhoChiNhanhs.FirstOrDefault(x =>
                            x.MaChiNhanh == donHang.MaChiNhanh
                            && x.MaNguyenLieu == item.MaNguyenLieu);

                        if (kho == null)
                        {
                            transaction.Rollback();
                            loi = "Không đủ tồn kho chi nhánh";
                            return 0;
                        }

                        kho.SoLuongTon = (kho.SoLuongTon ?? 0) - item.SoLuongCan;
                        phieuXuat.ChiTietPhieuXuats.Add(new ChiTietPhieuXuat
                        {
                            MaNguyenLieu = item.MaNguyenLieu,
                            SoLuong = item.SoLuongCan
                        });
                    }

                    donHang.TrangThaiDonHang = "HoanThanh";
                    TichDiemThanhVien(donHang);
                    GhiLichSuThaoTacTrongContext(donHang.MaDonHang, "HoanThanh", "Hoàn tất đơn POS và trừ kho chi nhánh", donHang.MaNhanVien);
                    db.SubmitChanges();

                    transaction.Commit();
                    return donHang.MaDonHang;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    db.Transaction = null;
                    db.Connection.Close();
                }
            }
        }

        public bool CapNhatTrangThaiDonHang(int maDonHang, string trangThai)
        {
            ResetDataContext();
            EnsureLichSuThaoTacDonHangTable();

            DonHang donHang = db.DonHangs.FirstOrDefault(x => x.MaDonHang == maDonHang);
            if (donHang == null)
                return false;

            string trangThaiCu = donHang.TrangThaiDonHang;
            donHang.TrangThaiDonHang = trangThai;
            GhiLichSuThaoTacTrongContext(maDonHang, trangThai == "Huy" ? "HuyDon" : "DoiTrangThai", "Đổi trạng thái từ " + trangThaiCu + " sang " + trangThai, donHang.MaNhanVien);
            db.SubmitChanges();
            return true;
        }

        public bool HoanThanhDonHangVaTruKho(int maDonHang)
        {
            ResetDataContext();
            EnsureLichSuThaoTacDonHangTable();

            if (db.Connection.State != ConnectionState.Open)
                db.Connection.Open();

            using (DbTransaction transaction = db.Connection.BeginTransaction())
            {
                db.Transaction = transaction;
                try
                {
                    DonHang donHang = db.DonHangs.FirstOrDefault(x => x.MaDonHang == maDonHang);
                    if (donHang == null)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    if (donHang.TrangThaiDonHang == "HoanThanh")
                    {
                        transaction.Commit();
                        return true;
                    }

                    if (!string.IsNullOrWhiteSpace(KiemTraCoTheHoanThanhTrongContext(donHang)))
                    {
                        transaction.Rollback();
                        return false;
                    }

                    List<NhuCauNguyenLieuRaw> nhuCau = TinhNhuCauNguyenLieuRaw(donHang);
                    PhieuXuat phieuXuat = db.PhieuXuats.FirstOrDefault(x => x.MaDonHang == donHang.MaDonHang);
                    if (phieuXuat == null)
                    {
                        phieuXuat = new PhieuXuat
                        {
                            MaDonHang = donHang.MaDonHang,
                            MaChiNhanh = donHang.MaChiNhanh,
                            MaNhanVien = donHang.MaNhanVien,
                            NgayXuat = DateTime.Now
                        };
                        db.PhieuXuats.InsertOnSubmit(phieuXuat);
                    }

                    foreach (NhuCauNguyenLieuRaw item in nhuCau)
                    {
                        KhoChiNhanh kho = db.KhoChiNhanhs.FirstOrDefault(x =>
                            x.MaChiNhanh == donHang.MaChiNhanh
                            && x.MaNguyenLieu == item.MaNguyenLieu);

                        if (kho == null)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        kho.SoLuongTon = (kho.SoLuongTon ?? 0) - item.SoLuongCan;

                        ChiTietPhieuXuat chiTietPhieuXuat = phieuXuat.ChiTietPhieuXuats
                            .FirstOrDefault(x => x.MaNguyenLieu == item.MaNguyenLieu);
                        if (chiTietPhieuXuat == null)
                        {
                            phieuXuat.ChiTietPhieuXuats.Add(new ChiTietPhieuXuat
                            {
                                MaNguyenLieu = item.MaNguyenLieu,
                                SoLuong = item.SoLuongCan
                            });
                        }
                        else
                        {
                            chiTietPhieuXuat.SoLuong = item.SoLuongCan;
                        }
                    }

                    donHang.TrangThaiDonHang = "HoanThanh";
                    TichDiemThanhVien(donHang);
                    GhiLichSuThaoTacTrongContext(donHang.MaDonHang, "HoanThanh", "Hoàn tất đơn và trừ kho chi nhánh", donHang.MaNhanVien);
                    db.SubmitChanges();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    db.Transaction = null;
                    db.Connection.Close();
                }
            }
        }

        private void TichDiemThanhVien(DonHang donHang)
        {
            if (!donHang.MaKhachHang.HasValue || (donHang.DaDiemThuong ?? false))
                return;

            KhachHang khachHang = db.KhachHangs.FirstOrDefault(x => x.MaKhachHang == donHang.MaKhachHang.Value);
            if (khachHang == null)
                return;

            decimal tongThanhToan = donHang.TongThanhToan ?? 0;
            decimal heSo = khachHang.HangThanhVien != null ? khachHang.HangThanhVien.HeSoTichDiem : 1m;
            int diemThem = (int)Math.Floor((tongThanhToan / 10000m) * heSo);
            int diemTruoc = khachHang.DiemTichLuy.GetValueOrDefault();
            int diemSau = diemTruoc + Math.Max(0, diemThem);

            if (diemThem > 0)
            {
                khachHang.DiemTichLuy = diemSau;
                khachHang.MaHang = LayMaHangTheoDiem(diemSau);
                db.LichSuDiems.InsertOnSubmit(new LichSuDiem
                {
                    MaKhachHang = khachHang.MaKhachHang,
                    MaDonHang = donHang.MaDonHang,
                    LoaiThayDoi = "TichDiem",
                    SoDiem = diemThem,
                    DiemTruoc = diemTruoc,
                    DiemSau = diemSau,
                    NgayThayDoi = DateTime.Now
                });
            }

            donHang.DaDiemThuong = true;
        }

        private int? LayMaHangTheoDiem(int diem)
        {
            HangThanhVien hang = db.HangThanhViens
                .Where(x => x.DiemToiThieu <= diem && (!x.DiemToiDa.HasValue || diem <= x.DiemToiDa.Value))
                .OrderByDescending(x => x.DiemToiThieu)
                .FirstOrDefault();
            return hang != null ? (int?)hang.MaHang : null;
        }

        public bool DonHangDaCoThanhToan(int maDonHang)
        {
            ResetDataContext();
            return db.ThanhToans.Any(x => x.MaDonHang == maDonHang);
        }

        public int TaoThanhToan(ET_ThanhToan et)
        {
            ResetDataContext();
            EnsureLichSuThaoTacDonHangTable();

            if (db.Connection.State != ConnectionState.Open)
                db.Connection.Open();

            using (DbTransaction transaction = db.Connection.BeginTransaction())
            {
                db.Transaction = transaction;
                try
                {
                    DonHang donHang = db.DonHangs.FirstOrDefault(x => x.MaDonHang == et.MaDonHang);
                    if (donHang == null || donHang.TrangThaiDonHang == "Huy")
                        return 0;

                    ThanhToan thanhToan = new ThanhToan
                    {
                        MaDonHang = et.MaDonHang,
                        PhuongThuc = et.PhuongThuc,
                        SoTien = et.SoTien,
                        ThoiGian = DateTime.Now,
                        TrangThai = "ThanhCong"
                    };

                    db.ThanhToans.InsertOnSubmit(thanhToan);
                    db.SubmitChanges();

                    decimal tongDaThanhToan = db.ThanhToans
                        .Where(x => x.MaDonHang == et.MaDonHang && x.TrangThai == "ThanhCong")
                        .Select(x => (decimal?)x.SoTien)
                        .Sum() ?? 0;

                    decimal tongCanThanhToan = donHang.TongThanhToan ?? 0;
                    donHang.TrangThaiThanhToan = tongDaThanhToan >= tongCanThanhToan ? "DaThanhToan" : "ChoThanhToan";
                    GhiLichSuThaoTacTrongContext(donHang.MaDonHang, "ThanhToan", "Thanh toán " + et.SoTien.ToString("N0") + " bằng " + et.PhuongThuc, donHang.MaNhanVien);
                    if (donHang.TrangThaiThanhToan == "DaThanhToan")
                        GhiLichSuThaoTacTrongContext(donHang.MaDonHang, "DaThanhToan", "Đơn đã thanh toán đủ", donHang.MaNhanVien);
                    db.SubmitChanges();

                    transaction.Commit();
                    return thanhToan.MaThanhToan;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    db.Transaction = null;
                    db.Connection.Close();
                }
            }
        }

        private ET_DonHang MapDonHang(DonHang item)
        {
            return new ET_DonHang
            {
                MaDonHang = item.MaDonHang,
                MaChiNhanh = item.MaChiNhanh,
                TenChiNhanh = item.ChiNhanh != null ? item.ChiNhanh.TenChiNhanh : "",
                MaKhachHang = item.MaKhachHang,
                TenKhachHang = item.KhachHang != null ? item.KhachHang.TenKhachHang : "",
                DienThoaiKhachHang = item.KhachHang != null ? item.KhachHang.DienThoai : "",
                MaNhanVien = item.MaNhanVien,
                TenNhanVien = item.NhanVien != null ? item.NhanVien.TenNhanVien : "",
                MaCaLam = item.MaCaLam,
                TenCa = item.CaLam != null ? item.CaLam.TenCa : "",
                MaKhuyenMai = item.MaKhuyenMai,
                TenKhuyenMai = item.KhuyenMai != null ? item.KhuyenMai.TenKhuyenMai : "",
                MaVoucher = item.MaVoucher,
                CodeVoucher = item.MaVoucher1 != null ? item.MaVoucher1.Code : "",
                MaPhieuDatTiec = item.MaPhieuDatTiec,
                TenBeDatTiec = item.PhieuDatTiecSinhNhat != null ? item.PhieuDatTiecSinhNhat.TenBe : "",
                MaTongDaiVien = item.MaTongDaiVien,
                TenTongDaiVien = item.NhanVien1 != null ? item.NhanVien1.TenNhanVien : "",
                NgayLap = item.NgayLap,
                LoaiDonHang = item.LoaiDonHang,
                KenhDatHang = item.KenhDatHang,
                GhiChuNhanDien = item.GhiChuNhanDien,
                SDTGiaoHang = item.SDTGiaoHang,
                DiaChiGiaoHang = item.DiaChiGiaoHang,
                TongTienGoc = item.TongTienGoc ?? 0,
                GiamGia = item.GiamGia ?? 0,
                TongThanhToan = item.TongThanhToan ?? 0,
                TrangThaiDonHang = item.TrangThaiDonHang,
                TrangThaiThanhToan = item.TrangThaiThanhToan,
                DaDiemThuong = item.DaDiemThuong ?? false
            };
        }

        private ET_ChiTietDonHang MapChiTietDonHang(ChiTietDonHang item)
        {
            List<ET_TuyChonDonHang> tuyChon = item.ChiTietDonHang_TuyChons
                .Select(x => x.TuyChon)
                .Where(x => x != null)
                .Select(x => new ET_TuyChonDonHang
                {
                    MaTuyChon = x.MaTuyChon,
                    MaNhom = x.MaNhom,
                    TenNhom = x.NhomTuyChon != null ? x.NhomTuyChon.TenNhom : "",
                    TenTuyChon = x.TenTuyChon,
                    GiaBoSung = x.GiaBoSung ?? 0
                })
                .OrderBy(x => x.TenNhom)
                .ThenBy(x => x.TenTuyChon)
                .ToList();

            ET_ChiTietDonHang et = new ET_ChiTietDonHang
            {
                MaChiTiet = item.MaChiTiet,
                MaDonHang = item.MaDonHang,
                MaMon = item.MaMon,
                TenMon = item.MonAn != null ? item.MonAn.TenMon : "",
                MaCombo = item.MaCombo,
                TenCombo = item.Combo != null ? item.Combo.TenCombo : "",
                SoLuong = item.SoLuong,
                DonGia = item.DonGia,
                ThanhTien = item.ThanhTien,
                MaTuyChon = tuyChon.Select(x => x.MaTuyChon).ToList(),
                TenTuyChonText = string.Join(", ", tuyChon.Select(x => x.TenTuyChon))
            };

            et.CapNhatTenSanPham();
            return et;
        }

        private string KiemTraCoTheHoanThanhTrongContext(DonHang donHang)
        {
            if (donHang.TrangThaiDonHang == "HoanThanh")
                return "";

            if (donHang.TrangThaiDonHang == "Huy")
                return "Không thể hoàn tất đơn đã hủy";

            if (donHang.TrangThaiThanhToan != "DaThanhToan")
                return "Chỉ hoàn tất đơn đã thanh toán đủ";

            List<ChiTietDonHang> chiTietDonHang = LayChiTietDonHangTrongContext(donHang);
            if (!chiTietDonHang.Any())
                return "Đơn hàng chưa có chi tiết";

            List<string> thieuDinhMuc = LaySanPhamThieuDinhMuc(donHang);
            if (thieuDinhMuc.Count > 0)
                return "Thiếu định mức nguyên liệu cho: " + string.Join(", ", thieuDinhMuc);

            List<ET_NhuCauNguyenLieuDonHang> nhuCau = MapNhuCauNguyenLieu(donHang, TinhNhuCauNguyenLieuRaw(donHang));
            List<string> thieuTon = nhuCau
                .Where(x => x.SoLuongThieu > 0)
                .Select(x => x.TenNguyenLieu + " thiếu " + FormatQuantity(x.SoLuongThieu) + " " + x.DonViTinh)
                .ToList();

            if (thieuTon.Count > 0)
                return "Không đủ tồn kho chi nhánh: " + string.Join("; ", thieuTon);

            return "";
        }

        private List<ChiTietDonHang> LayChiTietDonHangTrongContext(DonHang donHang)
        {
            if (donHang == null || donHang.MaDonHang <= 0)
                return new List<ChiTietDonHang>();

            return db.ChiTietDonHangs
                .Where(x => x.MaDonHang == donHang.MaDonHang)
                .ToList();
        }

        private List<string> LaySanPhamThieuDinhMuc(DonHang donHang)
        {
            List<string> result = new List<string>();

            foreach (ChiTietDonHang detail in LayChiTietDonHangTrongContext(donHang))
            {
                if (detail.MaMon.HasValue)
                {
                    bool coDinhMuc = db.DinhMucNguyenLieus.Any(x => x.MaMon == detail.MaMon.Value);
                    if (!coDinhMuc)
                        result.Add(detail.MonAn != null ? detail.MonAn.TenMon : "Món #" + detail.MaMon.Value);
                }
                else if (detail.MaCombo.HasValue)
                {
                    bool coDinhMuc = db.DinhMucNguyenLieus.Any(x => x.MaCombo == detail.MaCombo.Value);
                    if (!coDinhMuc)
                        result.Add(detail.Combo != null ? detail.Combo.TenCombo : "Combo #" + detail.MaCombo.Value);
                }
            }

            return result.Distinct().ToList();
        }

        private List<NhuCauNguyenLieuRaw> TinhNhuCauNguyenLieuRaw(DonHang donHang)
        {
            List<NhuCauNguyenLieuRaw> raw = new List<NhuCauNguyenLieuRaw>();

            foreach (ChiTietDonHang detail in LayChiTietDonHangTrongContext(donHang))
            {
                IEnumerable<DinhMucNguyenLieu> dinhMuc = detail.MaCombo.HasValue
                    ? db.DinhMucNguyenLieus.Where(x => x.MaCombo == detail.MaCombo.Value)
                    : db.DinhMucNguyenLieus.Where(x => detail.MaMon.HasValue && x.MaMon == detail.MaMon.Value);

                foreach (DinhMucNguyenLieu item in dinhMuc)
                {
                    raw.Add(new NhuCauNguyenLieuRaw
                    {
                        MaNguyenLieu = item.MaNguyenLieu,
                        SoLuongCan = detail.SoLuong * item.SoLuongTieuHao
                    });
                }
            }

            return raw
                .GroupBy(x => x.MaNguyenLieu)
                .Select(x => new NhuCauNguyenLieuRaw
                {
                    MaNguyenLieu = x.Key,
                    SoLuongCan = x.Sum(y => y.SoLuongCan)
                })
                .ToList();
        }

        private List<ET_NhuCauNguyenLieuDonHang> MapNhuCauNguyenLieu(DonHang donHang, List<NhuCauNguyenLieuRaw> raw)
        {
            List<ET_NhuCauNguyenLieuDonHang> result = new List<ET_NhuCauNguyenLieuDonHang>();

            foreach (NhuCauNguyenLieuRaw item in raw)
            {
                NguyenLieu nguyenLieu = db.NguyenLieus.FirstOrDefault(x => x.MaNguyenLieu == item.MaNguyenLieu);
                KhoChiNhanh kho = db.KhoChiNhanhs.FirstOrDefault(x =>
                    x.MaChiNhanh == donHang.MaChiNhanh
                    && x.MaNguyenLieu == item.MaNguyenLieu);

                result.Add(new ET_NhuCauNguyenLieuDonHang
                {
                    MaNguyenLieu = item.MaNguyenLieu,
                    TenNguyenLieu = nguyenLieu != null ? nguyenLieu.TenNguyenLieu : "Nguyên liệu #" + item.MaNguyenLieu,
                    DonViTinh = nguyenLieu != null ? nguyenLieu.DonViTinh : "",
                    SoLuongCan = item.SoLuongCan,
                    SoLuongTon = kho != null ? (kho.SoLuongTon ?? 0) : 0
                });
            }

            return result.OrderBy(x => x.TenNguyenLieu).ToList();
        }

        private string FormatQuantity(decimal value)
        {
            return value.ToString("0.##");
        }

        private class NhuCauNguyenLieuRaw
        {
            public int MaNguyenLieu { get; set; }
            public decimal SoLuongCan { get; set; }
        }

        private decimal TinhGiamGia(KhuyenMai khuyenMai, decimal tongTienGoc)
        {
            if (khuyenMai == null || tongTienGoc <= 0)
                return 0;

            if (khuyenMai.Loai == "PhanTram")
                return Math.Min(tongTienGoc, Math.Round(tongTienGoc * khuyenMai.GiaTri / 100, 2));

            if (khuyenMai.Loai == "SoTien")
                return Math.Min(tongTienGoc, khuyenMai.GiaTri);

            return 0;
        }
    }
}
