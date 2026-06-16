using System;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_QuanLyKhachHang
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
        }

        public List<ET_HangThanhVien> LayDanhSachHangThanhVien()
        {
            ResetDataContext();
            return db.HangThanhViens
                .OrderBy(x => x.DiemToiThieu)
                .Select(MapHangThanhVien)
                .ToList();
        }

        public List<ET_HangThanhVien> TimKiemHangThanhVien(string tuKhoa)
        {
            var list = LayDanhSachHangThanhVien();
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return list;

            string keyword = tuKhoa.Trim().ToLowerInvariant();
            return list.Where(x =>
                x.MaHang.ToString().Contains(keyword) ||
                (x.TenHang ?? "").ToLowerInvariant().Contains(keyword)).ToList();
        }

        public bool TrungTenHang(string tenHang, int maHang)
        {
            ResetDataContext();
            string name = (tenHang ?? "").Trim();
            return db.HangThanhViens.Any(x => x.TenHang == name && x.MaHang != maHang);
        }

        public bool KhoangDiemBiTrung(int diemToiThieu, int? diemToiDa, int maHang)
        {
            ResetDataContext();
            int max = diemToiDa ?? int.MaxValue;
            return db.HangThanhViens.Any(x =>
                x.MaHang != maHang &&
                diemToiThieu <= (x.DiemToiDa ?? int.MaxValue) &&
                x.DiemToiThieu <= max);
        }

        public bool ThemHangThanhVien(ET_HangThanhVien et)
        {
            ResetDataContext();
            db.HangThanhViens.InsertOnSubmit(new HangThanhVien
            {
                TenHang = et.TenHang.Trim(),
                DiemToiThieu = et.DiemToiThieu,
                DiemToiDa = et.DiemToiDa,
                HeSoTichDiem = et.HeSoTichDiem
            });

            db.SubmitChanges();
            return true;
        }

        public bool SuaHangThanhVien(ET_HangThanhVien et)
        {
            ResetDataContext();
            HangThanhVien hang = db.HangThanhViens.FirstOrDefault(x => x.MaHang == et.MaHang);
            if (hang == null)
                return false;

            hang.TenHang = et.TenHang.Trim();
            hang.DiemToiThieu = et.DiemToiThieu;
            hang.DiemToiDa = et.DiemToiDa;
            hang.HeSoTichDiem = et.HeSoTichDiem;
            db.SubmitChanges();
            CapNhatHangChoTatCaKhachHang();
            return true;
        }

        public bool XoaHangThanhVien(int maHang)
        {
            ResetDataContext();
            HangThanhVien hang = db.HangThanhViens.FirstOrDefault(x => x.MaHang == maHang);
            if (hang == null)
                return false;

            db.HangThanhViens.DeleteOnSubmit(hang);
            db.SubmitChanges();
            return true;
        }

        public bool HangDangDuocDung(int maHang)
        {
            ResetDataContext();
            return db.KhachHangs.Any(x => x.MaHang == maHang);
        }

        public List<ET_KhachHang> LayDanhSachKhachHang()
        {
            ResetDataContext();
            return db.KhachHangs
                .OrderByDescending(x => x.NgayDangKy)
                .ThenByDescending(x => x.MaKhachHang)
                .Select(MapKhachHang)
                .ToList();
        }

        public List<ET_KhachHang> TimKiemKhachHang(string tuKhoa, int maHang)
        {
            List<ET_KhachHang> list = LayDanhSachKhachHang();

            if (maHang > 0)
                list = list.Where(x => x.MaHang == maHang).ToList();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string keyword = tuKhoa.Trim().ToLowerInvariant();
                list = list.Where(x =>
                    x.MaKhachHang.ToString().Contains(keyword) ||
                    (x.TenKhachHang ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.DienThoai ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.TenHang ?? "").ToLowerInvariant().Contains(keyword)).ToList();
            }

            return list;
        }

        public bool TrungDienThoai(string dienThoai, int maKhachHang)
        {
            ResetDataContext();
            string phone = (dienThoai ?? "").Trim();
            return db.KhachHangs.Any(x => x.DienThoai == phone && x.MaKhachHang != maKhachHang);
        }

        public bool ThemKhachHang(ET_KhachHang et)
        {
            ResetDataContext();
            int diem = Math.Max(0, et.DiemTichLuy);
            db.KhachHangs.InsertOnSubmit(new KhachHang
            {
                TenKhachHang = et.TenKhachHang.Trim(),
                DienThoai = et.DienThoai.Trim(),
                DiemTichLuy = diem,
                MaHang = LayMaHangTheoDiemNoReset(diem),
                NgayDangKy = et.NgayDangKy ?? DateTime.Today
            });

            db.SubmitChanges();
            return true;
        }

        public bool SuaKhachHang(ET_KhachHang et)
        {
            ResetDataContext();
            KhachHang khachHang = db.KhachHangs.FirstOrDefault(x => x.MaKhachHang == et.MaKhachHang);
            if (khachHang == null)
                return false;

            int diemCu = khachHang.DiemTichLuy.GetValueOrDefault();
            int diemMoi = Math.Max(0, et.DiemTichLuy);

            khachHang.TenKhachHang = et.TenKhachHang.Trim();
            khachHang.DienThoai = et.DienThoai.Trim();
            khachHang.DiemTichLuy = diemMoi;
            khachHang.MaHang = LayMaHangTheoDiemNoReset(diemMoi);
            khachHang.NgayDangKy = et.NgayDangKy ?? khachHang.NgayDangKy ?? DateTime.Today;

            if (diemCu != diemMoi)
            {
                db.LichSuDiems.InsertOnSubmit(new LichSuDiem
                {
                    MaKhachHang = et.MaKhachHang,
                    MaDonHang = null,
                    LoaiThayDoi = "DieuChinh",
                    SoDiem = diemMoi - diemCu,
                    DiemTruoc = diemCu,
                    DiemSau = diemMoi,
                    NgayThayDoi = DateTime.Now
                });
            }

            db.SubmitChanges();
            return true;
        }

        public bool XoaKhachHang(int maKhachHang)
        {
            ResetDataContext();
            KhachHang khachHang = db.KhachHangs.FirstOrDefault(x => x.MaKhachHang == maKhachHang);
            if (khachHang == null)
                return false;

            db.KhachHangs.DeleteOnSubmit(khachHang);
            db.SubmitChanges();
            return true;
        }

        public bool KhachHangDangDuocDung(int maKhachHang)
        {
            ResetDataContext();
            return db.DonHangs.Any(x => x.MaKhachHang == maKhachHang)
                || db.MaVouchers.Any(x => x.MaKhachHang == maKhachHang)
                || db.LichSuDiems.Any(x => x.MaKhachHang == maKhachHang)
                || db.PhieuDatTiecSinhNhats.Any(x => x.MaKhachHang == maKhachHang);
        }

        public List<ET_LichSuDiemThanhVien> LayLichSuDiem(int? maKhachHang)
        {
            ResetDataContext();
            var query = db.LichSuDiems.AsQueryable();
            if (maKhachHang.HasValue && maKhachHang.Value > 0)
                query = query.Where(x => x.MaKhachHang == maKhachHang.Value);

            return query
                .OrderByDescending(x => x.NgayThayDoi)
                .ThenByDescending(x => x.MaLichSu)
                .Select(MapLichSuDiem)
                .ToList();
        }

        private int? LayMaHangTheoDiemNoReset(int diem)
        {
            HangThanhVien hang = db.HangThanhViens
                .Where(x => x.DiemToiThieu <= diem && (!x.DiemToiDa.HasValue || diem <= x.DiemToiDa.Value))
                .OrderByDescending(x => x.DiemToiThieu)
                .FirstOrDefault();

            return hang != null ? (int?)hang.MaHang : null;
        }

        private void CapNhatHangChoTatCaKhachHang()
        {
            ResetDataContext();
            foreach (KhachHang khachHang in db.KhachHangs.ToList())
            {
                khachHang.MaHang = LayMaHangTheoDiemNoReset(khachHang.DiemTichLuy.GetValueOrDefault());
            }

            db.SubmitChanges();
        }

        private static ET_HangThanhVien MapHangThanhVien(HangThanhVien x)
        {
            return new ET_HangThanhVien
            {
                MaHang = x.MaHang,
                TenHang = x.TenHang,
                DiemToiThieu = x.DiemToiThieu,
                DiemToiDa = x.DiemToiDa,
                HeSoTichDiem = x.HeSoTichDiem
            };
        }

        private static ET_KhachHang MapKhachHang(KhachHang x)
        {
            return new ET_KhachHang
            {
                MaKhachHang = x.MaKhachHang,
                TenKhachHang = x.TenKhachHang,
                DienThoai = x.DienThoai,
                DiemTichLuy = x.DiemTichLuy.GetValueOrDefault(),
                MaHang = x.MaHang,
                TenHang = x.HangThanhVien != null ? x.HangThanhVien.TenHang : "",
                NgayDangKy = x.NgayDangKy
            };
        }

        private static ET_LichSuDiemThanhVien MapLichSuDiem(LichSuDiem x)
        {
            KhachHang khachHang = x.KhachHang;
            return new ET_LichSuDiemThanhVien
            {
                MaLichSu = x.MaLichSu,
                MaKhachHang = x.MaKhachHang,
                TenKhachHang = khachHang != null ? khachHang.TenKhachHang : "",
                DienThoai = khachHang != null ? khachHang.DienThoai : "",
                MaDonHang = x.MaDonHang,
                LoaiThayDoi = x.LoaiThayDoi,
                SoDiem = x.SoDiem,
                DiemTruoc = x.DiemTruoc,
                DiemSau = x.DiemSau,
                NgayThayDoi = x.NgayThayDoi
            };
        }
    }
}
