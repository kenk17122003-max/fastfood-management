using System;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_KhuyenMaiVoucher
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        public DAL_KhuyenMaiVoucher()
        {
            db = new Jollibee_DataDataContext();
        }

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
        }

        // Lấy danh sách khuyến mãi
        public List<ET_KhuyenMai> LayDanhSachKhuyenMai()
        {
            ResetDataContext();

            var ds = from km in db.KhuyenMais
                     orderby km.MaKhuyenMai descending
                     select new ET_KhuyenMai
                     {
                         MaKhuyenMai = km.MaKhuyenMai,
                         TenKhuyenMai = km.TenKhuyenMai,
                         Loai = km.Loai,
                         GiaTri = km.GiaTri,
                         NgayBatDau = km.NgayBatDau,
                         NgayKetThuc = km.NgayKetThuc
                     };

            return ds.ToList();
        }

        // Tìm kiếm khuyến mãi
        public List<ET_KhuyenMai> TimKiemKhuyenMai(string tuKhoa, string loai, DateTime? tuNgay, DateTime? denNgay)
        {
            ResetDataContext();

            var query = db.KhuyenMais.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(km => km.TenKhuyenMai.Contains(tuKhoa));
            }

            if (!string.IsNullOrWhiteSpace(loai) && loai != "Tất cả")
            {
                query = query.Where(km => km.Loai == loai);
            }

            if (tuNgay.HasValue)
            {
                query = query.Where(km => km.NgayBatDau >= tuNgay.Value);
            }

            if (denNgay.HasValue)
            {
                query = query.Where(km => km.NgayKetThuc <= denNgay.Value);
            }

            return query
                .OrderByDescending(km => km.MaKhuyenMai)
                .Select(km => new ET_KhuyenMai
                {
                    MaKhuyenMai = km.MaKhuyenMai,
                    TenKhuyenMai = km.TenKhuyenMai,
                    Loai = km.Loai,
                    GiaTri = km.GiaTri,
                    NgayBatDau = km.NgayBatDau,
                    NgayKetThuc = km.NgayKetThuc
                })
                .ToList();
        }

        // Thêm khuyến mãi
        public bool ThemKhuyenMai(ET_KhuyenMai et)
        {
            ResetDataContext();

            KhuyenMai km = new KhuyenMai
            {
                TenKhuyenMai = et.TenKhuyenMai,
                Loai = et.Loai,
                GiaTri = et.GiaTri,
                NgayBatDau = et.NgayBatDau,
                NgayKetThuc = et.NgayKetThuc
            };

            db.KhuyenMais.InsertOnSubmit(km);
            db.SubmitChanges();

            return true;
        }

        // Sửa khuyến mãi
        public bool SuaKhuyenMai(ET_KhuyenMai et)
        {
            ResetDataContext();

            KhuyenMai km = db.KhuyenMais
                .FirstOrDefault(x => x.MaKhuyenMai == et.MaKhuyenMai);

            if (km == null)
                return false;

            km.TenKhuyenMai = et.TenKhuyenMai;
            km.Loai = et.Loai;
            km.GiaTri = et.GiaTri;
            km.NgayBatDau = et.NgayBatDau;
            km.NgayKetThuc = et.NgayKetThuc;

            db.SubmitChanges();

            return true;
        }

        // Xóa khuyến mãi
        public bool XoaKhuyenMai(int maKhuyenMai)
        {
            ResetDataContext();

            KhuyenMai km = db.KhuyenMais
                .FirstOrDefault(x => x.MaKhuyenMai == maKhuyenMai);

            if (km == null)
                return false;

            db.KhuyenMais.DeleteOnSubmit(km);
            db.SubmitChanges();

            return true;
        }

        // Kiểm tra khuyến mãi đã có voucher chưa
        public bool KhuyenMaiDaCoVoucher(int maKhuyenMai)
        {
            ResetDataContext();

            return db.MaVouchers.Any(v => v.MaKhuyenMai == maKhuyenMai);
        }
        // ================= VOUCHER =================

        public List<ET_KhuyenMai> LayKhuyenMaiChoCombo()
        {
            try
            {
                ResetDataContext();

                DateTime today = DateTime.Now.Date;
                DateTime tomorrow = today.AddDays(1);

                var ds = db.KhuyenMais
                    .Where(km =>
                        (km.Loai == "PhanTram" || km.Loai == "SoTien") &&
                        km.NgayBatDau < tomorrow &&
                        km.NgayKetThuc >= today)
                    .OrderByDescending(km => km.MaKhuyenMai)
                    .Select(km => new ET_KhuyenMai
                    {
                        MaKhuyenMai = km.MaKhuyenMai,
                        TenKhuyenMai = km.TenKhuyenMai,
                        Loai = km.Loai,
                        GiaTri = km.GiaTri,
                        NgayBatDau = km.NgayBatDau,
                        NgayKetThuc = km.NgayKetThuc
                    })
                    .ToList();

                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayKhuyenMaiChoCombo: " + ex.Message, ex);
            }
        }

        public bool KhuyenMaiDuocTaoVoucher(int maKhuyenMai)
        {
            try
            {
                ResetDataContext();
                DateTime today = DateTime.Now.Date;
                DateTime tomorrow = today.AddDays(1);

                return db.KhuyenMais.Any(km =>
                    km.MaKhuyenMai == maKhuyenMai &&
                    (km.Loai == "PhanTram" || km.Loai == "SoTien") &&
                    km.NgayBatDau < tomorrow &&
                    km.NgayKetThuc >= today);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - KhuyenMaiDuocTaoVoucher: " + ex.Message, ex);
            }
        }

        public List<ET_Voucher> LayDanhSachVoucher()
        {
            try
            {
                ResetDataContext();

                var ds = from v in db.MaVouchers
                         join km in db.KhuyenMais on v.MaKhuyenMai equals km.MaKhuyenMai
                         join kh in db.KhachHangs on v.MaKhachHang equals kh.MaKhachHang into khJoin
                         from kh in khJoin.DefaultIfEmpty()
                         orderby v.MaVoucher1 descending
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
                         };

                return ds.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayDanhSachVoucher: " + ex.Message, ex);
            }
        }

        public List<ET_Voucher> TimKiemVoucher(string tuKhoa)
        {
            try
            {
                var ds = LayDanhSachVoucher();

                if (string.IsNullOrWhiteSpace(tuKhoa))
                    return ds;

                tuKhoa = tuKhoa.ToLower();

                return ds.Where(v =>
                    v.Code.ToLower().Contains(tuKhoa) ||
                    v.TenKhuyenMai.ToLower().Contains(tuKhoa) ||
                    (v.TenKhachHang != null && v.TenKhachHang.ToLower().Contains(tuKhoa)) ||
                    (v.DienThoaiKhachHang != null && v.DienThoaiKhachHang.Contains(tuKhoa))
                ).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TimKiemVoucher: " + ex.Message, ex);
            }
        }

        public ET_KhachHangShort TimKhachHangTheoSDT(string sdt)
        {
            try
            {
                ResetDataContext();

                var kh = db.KhachHangs.FirstOrDefault(x => x.DienThoai == sdt);

                if (kh == null)
                    return null;

                return new ET_KhachHangShort
                {
                    MaKhachHang = kh.MaKhachHang,
                    TenKhachHang = kh.TenKhachHang,
                    DienThoai = kh.DienThoai
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TimKhachHangTheoSDT: " + ex.Message, ex);
            }
        }

        public bool KiemTraCodeTonTai(string code)
        {
            try
            {
                ResetDataContext();
                return db.MaVouchers.Any(v => v.Code == code);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - KiemTraCodeTonTai: " + ex.Message, ex);
            }
        }

        public bool ThemVoucher(ET_Voucher et)
        {
            try
            {
                ResetDataContext();

                MaVoucher v = new MaVoucher
                {
                    Code = et.Code,
                    MaKhuyenMai = et.MaKhuyenMai,
                    MaKhachHang = et.MaKhachHang,
                    SoLanDungToiDa = et.SoLanDungToiDa,
                    SoLanDaDung = et.SoLanDaDung,
                    NgayHetHan = et.NgayHetHan
                };

                db.MaVouchers.InsertOnSubmit(v);
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - ThemVoucher: " + ex.Message, ex);
            }
        }

        public bool SuaVoucher(ET_Voucher et)
        {
            try
            {
                ResetDataContext();

                MaVoucher v = db.MaVouchers.FirstOrDefault(x => x.MaVoucher1 == et.MaVoucher);

                if (v == null)
                    return false;

                v.Code = et.Code;
                v.MaKhuyenMai = et.MaKhuyenMai;
                v.MaKhachHang = et.MaKhachHang;
                v.SoLanDungToiDa = et.SoLanDungToiDa;
                v.SoLanDaDung = et.SoLanDaDung;
                v.NgayHetHan = et.NgayHetHan;

                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - SuaVoucher: " + ex.Message, ex);
            }
        }

        public bool XoaVoucher(int maVoucher)
        {
            try
            {
                ResetDataContext();

                MaVoucher v = db.MaVouchers.FirstOrDefault(x => x.MaVoucher1 == maVoucher);

                if (v == null)
                    return false;

                db.MaVouchers.DeleteOnSubmit(v);
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - XoaVoucher: " + ex.Message, ex);
            }
        }

        public bool VoucherDaDuocDung(int maVoucher)
        {
            try
            {
                ResetDataContext();

                bool coLichSu = db.LichSuDungVouchers.Any(x => x.MaVoucher == maVoucher);
                bool daDung = db.MaVouchers.Any(x => x.MaVoucher1 == maVoucher && x.SoLanDaDung > 0);

                return coLichSu || daDung;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - VoucherDaDuocDung: " + ex.Message, ex);
            }
        }
        // ================= LỊCH SỬ VOUCHER =================

        public List<ET_LichSuVoucher> LayDanhSachLichSuVoucher()
        {
            try
            {
                ResetDataContext();

                var ds = from ls in db.LichSuDungVouchers
                         join v in db.MaVouchers on ls.MaVoucher equals v.MaVoucher1
                         join km in db.KhuyenMais on v.MaKhuyenMai equals km.MaKhuyenMai
                         orderby ls.ThoiGian descending
                         select new ET_LichSuVoucher
                         {
                             MaLichSu = ls.MaLichSu,
                             MaVoucher = ls.MaVoucher,
                             CodeVoucher = v.Code,
                             TenKhuyenMai = km.TenKhuyenMai,
                             MaDonHang = ls.MaDonHang,
                             ThoiGian = (DateTime)ls.ThoiGian
                         };

                return ds.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayDanhSachLichSuVoucher: " + ex.Message, ex);
            }
        }

        public List<ET_LichSuVoucher> TimKiemLichSuVoucher(string tuKhoa)
        {
            try
            {
                var ds = LayDanhSachLichSuVoucher();

                if (string.IsNullOrWhiteSpace(tuKhoa))
                    return ds;

                tuKhoa = tuKhoa.ToLower();

                return ds.Where(x =>
                    x.CodeVoucher.ToLower().Contains(tuKhoa) ||
                    x.TenKhuyenMai.ToLower().Contains(tuKhoa) ||
                    x.MaDonHang.ToString().Contains(tuKhoa) ||
                    x.MaLichSu.ToString().Contains(tuKhoa)
                ).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TimKiemLichSuVoucher: " + ex.Message, ex);
            }
        }
        public List<ET_LichSuVoucher> LayLichSuTheoVoucher(int maVoucher)
        {
            try
            {
                ResetDataContext();

                var ds = from ls in db.LichSuDungVouchers
                         join v in db.MaVouchers on ls.MaVoucher equals v.MaVoucher1
                         join km in db.KhuyenMais on v.MaKhuyenMai equals km.MaKhuyenMai
                         where ls.MaVoucher == maVoucher
                         orderby ls.ThoiGian descending
                         select new ET_LichSuVoucher
                         {
                             MaLichSu = ls.MaLichSu,
                             MaVoucher = ls.MaVoucher,
                             CodeVoucher = v.Code,
                             TenKhuyenMai = km.TenKhuyenMai,
                             MaDonHang = ls.MaDonHang,
                             ThoiGian = (DateTime)ls.ThoiGian
                         };

                return ds.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayLichSuTheoVoucher: " + ex.Message, ex);
            }
        }
    }
}
