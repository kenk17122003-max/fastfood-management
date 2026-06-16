using System;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_QuanLyTiecSinhNhat
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        private class ChiTietGoiTiecRow
        {
            public int MaChiTietGoi { get; set; }
            public int MaGoi { get; set; }
            public string LoaiSanPham { get; set; }
            public int? MaMon { get; set; }
            public string TenMon { get; set; }
            public int? MaCombo { get; set; }
            public string TenCombo { get; set; }
            public int SoLuong { get; set; }
            public decimal GiaGoc { get; set; }
        }

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
        }

        private void EnsureChiTietGoiTiecTable()
        {
            db.ExecuteCommand(@"
IF OBJECT_ID(N'dbo.ChiTietGoiTiecSinhNhat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietGoiTiecSinhNhat (
        MaChiTietGoi INT IDENTITY PRIMARY KEY,
        MaGoi INT NOT NULL,
        LoaiSanPham NVARCHAR(20) NOT NULL,
        MaMon INT NULL,
        MaCombo INT NULL,
        SoLuong INT NOT NULL CONSTRAINT DF_ChiTietGoiTiecSinhNhat_SoLuong DEFAULT 1,
        CONSTRAINT CK_ChiTietGoiTiecSinhNhat_Loai CHECK (LoaiSanPham IN (N'Món ăn', N'Combo')),
        CONSTRAINT CK_ChiTietGoiTiecSinhNhat_MonOrCombo CHECK ((MaMon IS NOT NULL AND MaCombo IS NULL) OR (MaMon IS NULL AND MaCombo IS NOT NULL)),
        CONSTRAINT CK_ChiTietGoiTiecSinhNhat_SoLuong CHECK (SoLuong > 0),
        CONSTRAINT FK_ChiTietGoiTiecSinhNhat_Goi FOREIGN KEY (MaGoi) REFERENCES dbo.GoiTiecSinhNhat(MaGoi),
        CONSTRAINT FK_ChiTietGoiTiecSinhNhat_Mon FOREIGN KEY (MaMon) REFERENCES dbo.MonAn(MaMon),
        CONSTRAINT FK_ChiTietGoiTiecSinhNhat_Combo FOREIGN KEY (MaCombo) REFERENCES dbo.Combo(MaCombo)
    );
END");
        }

        private void EnsureTrangThaiTiecConstraint()
        {
            db.ExecuteCommand(@"
IF NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints cc
    JOIN sys.tables t ON cc.parent_object_id = t.object_id
    WHERE t.name = N'PhieuDatTiecSinhNhat'
      AND cc.definition LIKE N'%ChoXacNhan%'
      AND cc.definition LIKE N'%DaDatCoc%'
      AND cc.definition LIKE N'%DaThanhToanDu%'
      AND cc.definition LIKE N'%HoanThanh%'
      AND cc.definition LIKE N'%Huy%'
)
BEGIN
    DECLARE @sql NVARCHAR(MAX) = N'';

    SELECT @sql = @sql + N'ALTER TABLE dbo.PhieuDatTiecSinhNhat DROP CONSTRAINT ' + QUOTENAME(cc.name) + N';'
    FROM sys.check_constraints cc
    JOIN sys.tables t ON cc.parent_object_id = t.object_id
    LEFT JOIN sys.columns c ON c.object_id = cc.parent_object_id AND c.column_id = cc.parent_column_id
    WHERE t.name = N'PhieuDatTiecSinhNhat'
      AND (
            c.name = N'TrangThai'
            OR cc.definition LIKE N'%TrangThai%'
            OR cc.definition LIKE N'%ChoXacNhan%'
            OR cc.definition LIKE N'%DaDatCoc%'
            OR cc.definition LIKE N'%HoanThanh%'
            OR cc.definition LIKE N'%Huy%'
          );

    IF LEN(@sql) > 0
        EXEC sp_executesql @sql;

    ALTER TABLE dbo.PhieuDatTiecSinhNhat
    ADD CONSTRAINT CK_PhieuDatTiecSinhNhat_TrangThai
    CHECK (TrangThai IN (N'ChoXacNhan', N'DaDatCoc', N'DaThanhToanDu', N'HoanThanh', N'Huy'));
END");
        }

        public List<ET_ComboChiNhanh> LayDanhSachChiNhanh()
        {
            ResetDataContext();
            return db.ChiNhanhs
                .Where(x => !x.TrangThai.HasValue || x.TrangThai.Value)
                .OrderBy(x => x.TenChiNhanh)
                .Select(x => new ET_ComboChiNhanh
                {
                    MaChiNhanh = x.MaChiNhanh,
                    TenChiNhanh = x.TenChiNhanh
                })
                .ToList();
        }

        public ET_KhachHang TimKhachHangTheoDienThoai(string dienThoai)
        {
            ResetDataContext();
            string phone = (dienThoai ?? "").Trim();
            KhachHang khachHang = db.KhachHangs.FirstOrDefault(x => x.DienThoai == phone);
            if (khachHang == null)
                return null;

            return new ET_KhachHang
            {
                MaKhachHang = khachHang.MaKhachHang,
                TenKhachHang = khachHang.TenKhachHang,
                DienThoai = khachHang.DienThoai,
                DiemTichLuy = khachHang.DiemTichLuy.GetValueOrDefault(),
                MaHang = khachHang.MaHang,
                TenHang = khachHang.HangThanhVien != null ? khachHang.HangThanhVien.TenHang : "",
                NgayDangKy = khachHang.NgayDangKy
            };
        }

        public List<ET_GoiTiecSinhNhat> LayDanhSachGoiTiec()
        {
            ResetDataContext();
            EnsureChiTietGoiTiecTable();
            EnsureTrangThaiTiecConstraint();
            return db.GoiTiecSinhNhats
                .OrderBy(x => x.GiaTrenMoiTreEm)
                .ThenBy(x => x.TenGoi)
                .Select(MapGoiTiec)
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

        public List<ET_ChiTietGoiTiecSinhNhat> LayChiTietGoiTiec(int maGoi)
        {
            ResetDataContext();
            EnsureChiTietGoiTiecTable();

            List<ChiTietGoiTiecRow> rows = db.ExecuteQuery<ChiTietGoiTiecRow>(@"
SELECT
    ct.MaChiTietGoi,
    ct.MaGoi,
    ct.LoaiSanPham,
    ct.MaMon,
    m.TenMon,
    ct.MaCombo,
    c.TenCombo,
    ct.SoLuong,
    CASE WHEN ct.MaCombo IS NOT NULL THEN ISNULL(c.GiaCombo, 0) ELSE ISNULL(m.GiaBan, 0) END AS GiaGoc
FROM dbo.ChiTietGoiTiecSinhNhat ct
LEFT JOIN dbo.MonAn m ON ct.MaMon = m.MaMon
LEFT JOIN dbo.Combo c ON ct.MaCombo = c.MaCombo
WHERE ct.MaGoi = {0}
ORDER BY ct.MaChiTietGoi", maGoi).ToList();

            return rows.Select(x => new ET_ChiTietGoiTiecSinhNhat
            {
                MaChiTietGoi = x.MaChiTietGoi,
                MaGoi = x.MaGoi,
                LoaiSanPham = x.LoaiSanPham,
                MaMon = x.MaMon,
                TenMon = x.TenMon,
                MaCombo = x.MaCombo,
                TenCombo = x.TenCombo,
                SoLuong = x.SoLuong,
                GiaGoc = x.GiaGoc
            }).ToList();
        }

        public bool LuuChiTietGoiTiec(int maGoi, IEnumerable<ET_ChiTietGoiTiecSinhNhat> chiTiet)
        {
            ResetDataContext();
            EnsureChiTietGoiTiecTable();

            db.ExecuteCommand("DELETE FROM dbo.ChiTietGoiTiecSinhNhat WHERE MaGoi = {0}", maGoi);

            foreach (ET_ChiTietGoiTiecSinhNhat item in chiTiet ?? Enumerable.Empty<ET_ChiTietGoiTiecSinhNhat>())
            {
                if (item == null || item.SoLuong <= 0)
                    continue;

                string loai = item.LoaiSanPham == "Combo" ? "Combo" : "Món ăn";
                int maSanPham = item.MaSanPham;
                int? maMon = loai == "Món ăn" ? (item.MaMon ?? (maSanPham > 0 ? (int?)maSanPham : null)) : null;
                int? maCombo = loai == "Combo" ? (item.MaCombo ?? (maSanPham > 0 ? (int?)maSanPham : null)) : null;

                if (!maMon.HasValue && !maCombo.HasValue)
                    continue;

                db.ExecuteCommand(@"
INSERT INTO dbo.ChiTietGoiTiecSinhNhat (MaGoi, LoaiSanPham, MaMon, MaCombo, SoLuong)
VALUES ({0}, {1}, {2}, {3}, {4})",
                    maGoi,
                    loai,
                    maMon,
                    maCombo,
                    item.SoLuong);
            }

            return true;
        }

        public List<ET_GoiTiecSinhNhat> TimKiemGoiTiec(string tuKhoa)
        {
            List<ET_GoiTiecSinhNhat> list = LayDanhSachGoiTiec();
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return list;

            string keyword = tuKhoa.Trim().ToLowerInvariant();
            return list.Where(x =>
                x.MaGoi.ToString().Contains(keyword) ||
                (x.TenGoi ?? "").ToLowerInvariant().Contains(keyword) ||
                (x.MoTa ?? "").ToLowerInvariant().Contains(keyword)).ToList();
        }

        public bool TrungTenGoi(string tenGoi, int maGoi)
        {
            ResetDataContext();
            string name = (tenGoi ?? "").Trim();
            return db.GoiTiecSinhNhats.Any(x => x.TenGoi == name && x.MaGoi != maGoi);
        }

        public bool ThemGoiTiec(ET_GoiTiecSinhNhat et)
        {
            ResetDataContext();
            EnsureChiTietGoiTiecTable();
            GoiTiecSinhNhat goi = new GoiTiecSinhNhat
            {
                TenGoi = et.TenGoi.Trim(),
                GiaTrenMoiTreEm = et.GiaTrenMoiTreEm,
                MoTa = et.MoTa
            };

            db.GoiTiecSinhNhats.InsertOnSubmit(goi);
            db.SubmitChanges();
            LuuChiTietGoiTiec(goi.MaGoi, et.ChiTiet);
            return true;
        }

        public bool SuaGoiTiec(ET_GoiTiecSinhNhat et)
        {
            ResetDataContext();
            GoiTiecSinhNhat goi = db.GoiTiecSinhNhats.FirstOrDefault(x => x.MaGoi == et.MaGoi);
            if (goi == null)
                return false;

            goi.TenGoi = et.TenGoi.Trim();
            goi.GiaTrenMoiTreEm = et.GiaTrenMoiTreEm;
            goi.MoTa = et.MoTa;
            db.SubmitChanges();
            LuuChiTietGoiTiec(et.MaGoi, et.ChiTiet);
            return true;
        }

        public bool XoaGoiTiec(int maGoi)
        {
            ResetDataContext();
            GoiTiecSinhNhat goi = db.GoiTiecSinhNhats.FirstOrDefault(x => x.MaGoi == maGoi);
            if (goi == null)
                return false;

            EnsureChiTietGoiTiecTable();
            db.ExecuteCommand("DELETE FROM dbo.ChiTietGoiTiecSinhNhat WHERE MaGoi = {0}", maGoi);
            db.GoiTiecSinhNhats.DeleteOnSubmit(goi);
            db.SubmitChanges();
            return true;
        }

        public bool GoiTiecDangDuocDung(int maGoi)
        {
            ResetDataContext();
            return db.PhieuDatTiecSinhNhats.Any(x => x.MaGoiTiec == maGoi);
        }

        public List<ET_PhieuDatTiecSinhNhat> LayDanhSachPhieuDatTiec()
        {
            ResetDataContext();
            EnsureTrangThaiTiecConstraint();
            return db.PhieuDatTiecSinhNhats
                .OrderByDescending(x => x.NgayToChuc)
                .ThenByDescending(x => x.MaPhieuDatTiec)
                .Select(MapPhieuDatTiec)
                .ToList();
        }

        public List<ET_PhieuDatTiecSinhNhat> TimKiemPhieuDatTiec(string tuKhoa, int maChiNhanh, string trangThai, DateTime? ngayToChuc)
        {
            List<ET_PhieuDatTiecSinhNhat> list = LayDanhSachPhieuDatTiec();

            if (maChiNhanh > 0)
                list = list.Where(x => x.MaChiNhanh == maChiNhanh).ToList();

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
                list = list.Where(x => x.TrangThai == trangThai).ToList();

            if (ngayToChuc.HasValue)
                list = list.Where(x => x.NgayToChuc.Date == ngayToChuc.Value.Date).ToList();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string keyword = tuKhoa.Trim().ToLowerInvariant();
                list = list.Where(x =>
                    x.MaPhieuDatTiec.ToString().Contains(keyword) ||
                    (x.TenBe ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.TenKhachHang ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.DienThoaiKhachHang ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.TenGoi ?? "").ToLowerInvariant().Contains(keyword)).ToList();
            }

            return list;
        }

        public int ThemPhieuDatTiec(ET_PhieuDatTiecSinhNhat et)
        {
            ResetDataContext();
            EnsureTrangThaiTiecConstraint();
            PhieuDatTiecSinhNhat phieu = new PhieuDatTiecSinhNhat
            {
                MaChiNhanh = et.MaChiNhanh,
                MaKhachHang = et.MaKhachHang,
                TenBe = et.TenBe.Trim(),
                NgayToChuc = et.NgayToChuc.Date,
                KhungGio = et.KhungGio,
                SoLuongTre = et.SoLuongTre,
                MaGoiTiec = et.MaGoiTiec,
                CoSuDungPhongRieng = et.CoSuDungPhongRieng,
                GhiChu = et.GhiChu,
                TrangThai = "ChoXacNhan"
            };

            db.PhieuDatTiecSinhNhats.InsertOnSubmit(phieu);
            db.SubmitChanges();
            return phieu.MaPhieuDatTiec;
        }

        public bool SuaPhieuDatTiec(ET_PhieuDatTiecSinhNhat et)
        {
            ResetDataContext();
            PhieuDatTiecSinhNhat phieu = db.PhieuDatTiecSinhNhats.FirstOrDefault(x => x.MaPhieuDatTiec == et.MaPhieuDatTiec);
            if (phieu == null)
                return false;

            phieu.MaChiNhanh = et.MaChiNhanh;
            phieu.MaKhachHang = et.MaKhachHang;
            phieu.TenBe = et.TenBe.Trim();
            phieu.NgayToChuc = et.NgayToChuc.Date;
            phieu.KhungGio = et.KhungGio;
            phieu.SoLuongTre = et.SoLuongTre;
            phieu.MaGoiTiec = et.MaGoiTiec;
            phieu.CoSuDungPhongRieng = et.CoSuDungPhongRieng;
            phieu.GhiChu = et.GhiChu;
            db.SubmitChanges();
            return true;
        }

        public bool CapNhatTrangThaiPhieu(int maPhieuDatTiec, string trangThai)
        {
            ResetDataContext();
            PhieuDatTiecSinhNhat phieu = db.PhieuDatTiecSinhNhats.FirstOrDefault(x => x.MaPhieuDatTiec == maPhieuDatTiec);
            if (phieu == null)
                return false;

            phieu.TrangThai = trangThai;
            db.SubmitChanges();
            return true;
        }

        public bool XoaPhieuDatTiec(int maPhieuDatTiec)
        {
            ResetDataContext();
            PhieuDatTiecSinhNhat phieu = db.PhieuDatTiecSinhNhats.FirstOrDefault(x => x.MaPhieuDatTiec == maPhieuDatTiec);
            if (phieu == null)
                return false;

            db.PhieuDatTiecSinhNhats.DeleteOnSubmit(phieu);
            db.SubmitChanges();
            return true;
        }

        public bool PhieuDatTiecCoDonHang(int maPhieuDatTiec)
        {
            ResetDataContext();
            return db.DonHangs.Any(x => x.MaPhieuDatTiec == maPhieuDatTiec);
        }

        private static ET_GoiTiecSinhNhat MapGoiTiec(GoiTiecSinhNhat x)
        {
            return new ET_GoiTiecSinhNhat
            {
                MaGoi = x.MaGoi,
                TenGoi = x.TenGoi,
                GiaTrenMoiTreEm = x.GiaTrenMoiTreEm.GetValueOrDefault(),
                MoTa = x.MoTa
            };
        }

        private static ET_PhieuDatTiecSinhNhat MapPhieuDatTiec(PhieuDatTiecSinhNhat x)
        {
            GoiTiecSinhNhat goi = x.GoiTiecSinhNhat;
            KhachHang khachHang = x.KhachHang;
            int soLuongTre = x.SoLuongTre.GetValueOrDefault();
            decimal gia = goi != null ? goi.GiaTrenMoiTreEm.GetValueOrDefault() : 0;

            return new ET_PhieuDatTiecSinhNhat
            {
                MaPhieuDatTiec = x.MaPhieuDatTiec,
                MaChiNhanh = x.MaChiNhanh,
                TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                MaKhachHang = x.MaKhachHang,
                TenKhachHang = khachHang != null ? khachHang.TenKhachHang : "",
                DienThoaiKhachHang = khachHang != null ? khachHang.DienThoai : "",
                TenBe = x.TenBe,
                NgayToChuc = x.NgayToChuc,
                KhungGio = x.KhungGio,
                SoLuongTre = soLuongTre,
                MaGoiTiec = x.MaGoiTiec,
                TenGoi = goi != null ? goi.TenGoi : "",
                GiaTrenMoiTreEm = gia,
                TongTienDuKien = gia * soLuongTre,
                CoSuDungPhongRieng = x.CoSuDungPhongRieng.GetValueOrDefault(),
                GhiChu = x.GhiChu,
                TrangThai = x.TrangThai
            };
        }
    }
}
