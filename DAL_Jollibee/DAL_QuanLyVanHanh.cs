using System;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_QuanLyVanHanh
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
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

        public List<ET_ComboNhanVien> LayNhanVienTheoChiNhanh(int maChiNhanh)
        {
            ResetDataContext();
            return db.NhanViens
                .Where(x => (!x.TrangThai.HasValue || x.TrangThai.Value)
                    && (maChiNhanh <= 0 || x.MaChiNhanh == maChiNhanh))
                .OrderBy(x => x.TenNhanVien)
                .Select(x => new ET_ComboNhanVien
                {
                    MaNhanVien = x.MaNhanVien,
                    TenNhanVien = x.TenNhanVien
                })
                .ToList();
        }

        public List<ET_CaLam> LayDanhSachCaLam()
        {
            ResetDataContext();
            return db.CaLams
                .OrderBy(x => x.ChiNhanh.TenChiNhanh)
                .ThenBy(x => x.GioBatDau)
                .ToList()
                .Select(MapCaLam)
                .ToList();
        }

        public List<ET_CaLam> TimKiemCaLam(string tuKhoa, int maChiNhanh, string loaiCa)
        {
            IEnumerable<ET_CaLam> query = LayDanhSachCaLam();

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            if (!string.IsNullOrWhiteSpace(loaiCa) && loaiCa != "Tất cả")
                query = query.Where(x => x.LoaiCa == loaiCa);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string keyword = tuKhoa.Trim().ToLowerInvariant();
                query = query.Where(x =>
                    x.MaCaLam.ToString().Contains(keyword) ||
                    (x.TenCa ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.TenChiNhanh ?? "").ToLowerInvariant().Contains(keyword));
            }

            return query.ToList();
        }

        public bool TrungCaLam(string tenCa, int maChiNhanh, int maCaBoQua)
        {
            ResetDataContext();
            string name = (tenCa ?? "").Trim();
            return db.CaLams.Any(x => x.MaChiNhanh == maChiNhanh
                && x.TenCa == name
                && x.MaCaLam != maCaBoQua);
        }

        public bool ThemCaLam(ET_CaLam et)
        {
            ResetDataContext();
            db.CaLams.InsertOnSubmit(new CaLam
            {
                TenCa = et.TenCa.Trim(),
                GioBatDau = et.GioBatDau,
                GioKetThuc = et.GioKetThuc,
                LoaiCa = et.LoaiCa,
                MaChiNhanh = et.MaChiNhanh
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaCaLam(ET_CaLam et)
        {
            ResetDataContext();
            CaLam ca = db.CaLams.FirstOrDefault(x => x.MaCaLam == et.MaCaLam);
            if (ca == null)
                return false;

            ca.TenCa = et.TenCa.Trim();
            ca.GioBatDau = et.GioBatDau;
            ca.GioKetThuc = et.GioKetThuc;
            ca.LoaiCa = et.LoaiCa;
            ca.MaChiNhanh = et.MaChiNhanh;
            db.SubmitChanges();
            return true;
        }

        public bool XoaCaLam(int maCaLam)
        {
            ResetDataContext();
            CaLam ca = db.CaLams.FirstOrDefault(x => x.MaCaLam == maCaLam);
            if (ca == null)
                return false;

            db.CaLams.DeleteOnSubmit(ca);
            db.SubmitChanges();
            return true;
        }

        public bool CaLamDangDuocDung(int maCaLam)
        {
            ResetDataContext();
            return db.BangPhanCongs.Any(x => x.MaCaLam == maCaLam)
                || db.DonHangs.Any(x => x.MaCaLam == maCaLam);
        }

        public List<ET_PhanCongCa> LayDanhSachPhanCong()
        {
            ResetDataContext();
            return db.BangPhanCongs
                .OrderByDescending(x => x.NgayLamViec)
                .ThenBy(x => x.CaLam.GioBatDau)
                .ToList()
                .Select(MapPhanCong)
                .ToList();
        }

        public List<ET_PhanCongCa> TimKiemPhanCong(string tuKhoa, int maChiNhanh, int maCaLam, string trangThai, DateTime? ngayLam)
        {
            IEnumerable<ET_PhanCongCa> query = LayDanhSachPhanCong();

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            if (maCaLam > 0)
                query = query.Where(x => x.MaCaLam == maCaLam);

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
                query = query.Where(x => x.TrangThai == trangThai);

            if (ngayLam.HasValue)
                query = query.Where(x => x.NgayLamViec.Date == ngayLam.Value.Date);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string keyword = tuKhoa.Trim().ToLowerInvariant();
                query = query.Where(x =>
                    x.MaPhanCong.ToString().Contains(keyword) ||
                    (x.TenNhanVien ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.TenCa ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.TenChiNhanh ?? "").ToLowerInvariant().Contains(keyword));
            }

            return query.ToList();
        }

        public bool TrungPhanCong(int maNhanVien, int maCaLam, DateTime ngayLam, int maPhanCongBoQua)
        {
            ResetDataContext();
            DateTime ngay = ngayLam.Date;
            return db.BangPhanCongs.Any(x => x.MaNhanVien == maNhanVien
                && x.MaCaLam == maCaLam
                && x.NgayLamViec == ngay
                && x.MaPhanCong != maPhanCongBoQua);
        }

        public bool ThemPhanCong(ET_PhanCongCa et)
        {
            ResetDataContext();
            db.BangPhanCongs.InsertOnSubmit(new BangPhanCong
            {
                MaNhanVien = et.MaNhanVien,
                MaCaLam = et.MaCaLam,
                NgayLamViec = et.NgayLamViec.Date,
                GioVaoThuc = et.GioVaoThuc,
                GioRaThuc = et.GioRaThuc,
                TrangThai = et.TrangThai
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaPhanCong(ET_PhanCongCa et)
        {
            ResetDataContext();
            BangPhanCong pc = db.BangPhanCongs.FirstOrDefault(x => x.MaPhanCong == et.MaPhanCong);
            if (pc == null)
                return false;

            pc.MaNhanVien = et.MaNhanVien;
            pc.MaCaLam = et.MaCaLam;
            pc.NgayLamViec = et.NgayLamViec.Date;
            pc.GioVaoThuc = et.GioVaoThuc;
            pc.GioRaThuc = et.GioRaThuc;
            pc.TrangThai = et.TrangThai;
            db.SubmitChanges();
            return true;
        }

        public bool XoaPhanCong(int maPhanCong)
        {
            ResetDataContext();
            BangPhanCong pc = db.BangPhanCongs.FirstOrDefault(x => x.MaPhanCong == maPhanCong);
            if (pc == null)
                return false;

            db.BangPhanCongs.DeleteOnSubmit(pc);
            db.SubmitChanges();
            return true;
        }

        public List<ET_ChiPhiVanHanh> LayDanhSachChiPhi()
        {
            ResetDataContext();
            return db.ChiPhiVanHanhs
                .OrderByDescending(x => x.Nam)
                .ThenByDescending(x => x.Thang)
                .ThenBy(x => x.ChiNhanh.TenChiNhanh)
                .ToList()
                .Select(MapChiPhi)
                .ToList();
        }

        public List<ET_ChiPhiVanHanh> TimKiemChiPhi(int maChiNhanh, int thang, int nam, string tuKhoa)
        {
            IEnumerable<ET_ChiPhiVanHanh> query = LayDanhSachChiPhi();

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            if (thang > 0)
                query = query.Where(x => x.Thang == thang);

            if (nam > 0)
                query = query.Where(x => x.Nam == nam);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string keyword = tuKhoa.Trim().ToLowerInvariant();
                query = query.Where(x =>
                    x.MaChiPhi.ToString().Contains(keyword) ||
                    (x.TenChiNhanh ?? "").ToLowerInvariant().Contains(keyword) ||
                    (x.GhiChu ?? "").ToLowerInvariant().Contains(keyword));
            }

            return query.ToList();
        }

        public bool TrungChiPhiThang(int maChiNhanh, int thang, int nam, int maChiPhiBoQua)
        {
            ResetDataContext();
            return db.ChiPhiVanHanhs.Any(x => x.MaChiNhanh == maChiNhanh
                && x.Thang == thang
                && x.Nam == nam
                && x.MaChiPhi != maChiPhiBoQua);
        }

        public bool ThemChiPhi(ET_ChiPhiVanHanh et)
        {
            ResetDataContext();
            db.ChiPhiVanHanhs.InsertOnSubmit(new ChiPhiVanHanh
            {
                MaChiNhanh = et.MaChiNhanh,
                Thang = et.Thang,
                Nam = et.Nam,
                TienDien = et.TienDien,
                TienNuoc = et.TienNuoc,
                TienMatBang = et.TienMatBang,
                PhiBaoTriMayLanh = et.PhiBaoTriMayLanh,
                PhiBaoTriBep = et.PhiBaoTriBep,
                PhiLocGioDau = et.PhiLocGioDau,
                ChiPhiKhac = et.ChiPhiKhac,
                GhiChu = et.GhiChu
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaChiPhi(ET_ChiPhiVanHanh et)
        {
            ResetDataContext();
            ChiPhiVanHanh cp = db.ChiPhiVanHanhs.FirstOrDefault(x => x.MaChiPhi == et.MaChiPhi);
            if (cp == null)
                return false;

            cp.MaChiNhanh = et.MaChiNhanh;
            cp.Thang = et.Thang;
            cp.Nam = et.Nam;
            cp.TienDien = et.TienDien;
            cp.TienNuoc = et.TienNuoc;
            cp.TienMatBang = et.TienMatBang;
            cp.PhiBaoTriMayLanh = et.PhiBaoTriMayLanh;
            cp.PhiBaoTriBep = et.PhiBaoTriBep;
            cp.PhiLocGioDau = et.PhiLocGioDau;
            cp.ChiPhiKhac = et.ChiPhiKhac;
            cp.GhiChu = et.GhiChu;
            db.SubmitChanges();
            return true;
        }

        public bool XoaChiPhi(int maChiPhi)
        {
            ResetDataContext();
            ChiPhiVanHanh cp = db.ChiPhiVanHanhs.FirstOrDefault(x => x.MaChiPhi == maChiPhi);
            if (cp == null)
                return false;

            db.ChiPhiVanHanhs.DeleteOnSubmit(cp);
            db.SubmitChanges();
            return true;
        }

        private static ET_CaLam MapCaLam(CaLam x)
        {
            return new ET_CaLam
            {
                MaCaLam = x.MaCaLam,
                TenCa = x.TenCa,
                GioBatDau = x.GioBatDau,
                GioKetThuc = x.GioKetThuc,
                LoaiCa = x.LoaiCa,
                MaChiNhanh = x.MaChiNhanh,
                TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : ""
            };
        }

        private static ET_PhanCongCa MapPhanCong(BangPhanCong x)
        {
            CaLam ca = x.CaLam;
            NhanVien nv = x.NhanVien;
            ChiNhanh cn = ca != null ? ca.ChiNhanh : null;
            return new ET_PhanCongCa
            {
                MaPhanCong = x.MaPhanCong,
                MaNhanVien = x.MaNhanVien,
                TenNhanVien = nv != null ? nv.TenNhanVien : "",
                MaCaLam = x.MaCaLam,
                TenCa = ca != null ? ca.TenCa : "",
                MaChiNhanh = ca != null ? ca.MaChiNhanh : 0,
                TenChiNhanh = cn != null ? cn.TenChiNhanh : "",
                NgayLamViec = x.NgayLamViec,
                GioVaoThuc = x.GioVaoThuc,
                GioRaThuc = x.GioRaThuc,
                TrangThai = x.TrangThai
            };
        }

        private static ET_ChiPhiVanHanh MapChiPhi(ChiPhiVanHanh x)
        {
            return new ET_ChiPhiVanHanh
            {
                MaChiPhi = x.MaChiPhi,
                MaChiNhanh = x.MaChiNhanh,
                TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                Thang = x.Thang,
                Nam = x.Nam,
                TienDien = x.TienDien.GetValueOrDefault(),
                TienNuoc = x.TienNuoc.GetValueOrDefault(),
                TienMatBang = x.TienMatBang.GetValueOrDefault(),
                PhiBaoTriMayLanh = x.PhiBaoTriMayLanh.GetValueOrDefault(),
                PhiBaoTriBep = x.PhiBaoTriBep.GetValueOrDefault(),
                PhiLocGioDau = x.PhiLocGioDau.GetValueOrDefault(),
                ChiPhiKhac = x.ChiPhiKhac.GetValueOrDefault(),
                TongChiPhi = x.TongChiPhi.GetValueOrDefault(),
                GhiChu = x.GhiChu
            };
        }
    }
}
