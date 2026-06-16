using System;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_QuanLyThucDon
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
        }

        // ================= DANH MỤC =================

        public List<ET_DanhMucMonAn> LayDanhSachDanhMuc()
        {
            ResetDataContext();

            return db.DanhMucMonAns
                .OrderBy(x => x.TenDanhMuc)
                .Select(x => new ET_DanhMucMonAn
                {
                    MaDanhMuc = x.MaDanhMuc,
                    TenDanhMuc = x.TenDanhMuc
                })
                .ToList();
        }

        public List<ET_DanhMucMonAn> TimKiemDanhMuc(string tuKhoa)
        {
            ResetDataContext();

            var query = db.DanhMucMonAns.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(x => x.TenDanhMuc.Contains(tuKhoa));

            return query
                .OrderBy(x => x.TenDanhMuc)
                .Select(x => new ET_DanhMucMonAn
                {
                    MaDanhMuc = x.MaDanhMuc,
                    TenDanhMuc = x.TenDanhMuc
                })
                .ToList();
        }

        public bool ThemDanhMuc(ET_DanhMucMonAn et)
        {
            ResetDataContext();

            db.DanhMucMonAns.InsertOnSubmit(new DanhMucMonAn
            {
                TenDanhMuc = et.TenDanhMuc
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaDanhMuc(ET_DanhMucMonAn et)
        {
            ResetDataContext();

            DanhMucMonAn dm = db.DanhMucMonAns.FirstOrDefault(x => x.MaDanhMuc == et.MaDanhMuc);
            if (dm == null)
                return false;

            dm.TenDanhMuc = et.TenDanhMuc;
            db.SubmitChanges();
            return true;
        }

        public bool XoaDanhMuc(int maDanhMuc)
        {
            ResetDataContext();

            DanhMucMonAn dm = db.DanhMucMonAns.FirstOrDefault(x => x.MaDanhMuc == maDanhMuc);
            if (dm == null)
                return false;

            db.DanhMucMonAns.DeleteOnSubmit(dm);
            db.SubmitChanges();
            return true;
        }

        public bool DanhMucDangCoMon(int maDanhMuc)
        {
            ResetDataContext();
            return db.MonAns.Any(x => x.MaDanhMuc == maDanhMuc);
        }

        public bool TrungTenDanhMuc(string tenDanhMuc, int maDanhMucBoQua)
        {
            ResetDataContext();
            return db.DanhMucMonAns.Any(x => x.TenDanhMuc == tenDanhMuc && x.MaDanhMuc != maDanhMucBoQua);
        }

        // ================= MÓN ĂN =================

        public List<ET_MonAn> LayDanhSachMonAn()
        {
            ResetDataContext();

            var query = from mon in db.MonAns
                        join dm in db.DanhMucMonAns on mon.MaDanhMuc equals dm.MaDanhMuc into dmJoin
                        from dm in dmJoin.DefaultIfEmpty()
                        select new { mon, dm };

            return query
                .OrderByDescending(x => x.mon.MaMon)
                .Select(x => new ET_MonAn
                {
                    MaMon = x.mon.MaMon,
                    TenMon = x.mon.TenMon,
                    MaDanhMuc = x.mon.MaDanhMuc,
                    TenDanhMuc = x.dm == null ? "" : x.dm.TenDanhMuc,
                    GiaBan = x.mon.GiaBan,
                    TrangThai = x.mon.TrangThai ?? true
                })
                .ToList();
        }

        public List<ET_MonAn> TimKiemMonAn(string tuKhoa, int? maDanhMuc, string trangThai)
        {
            ResetDataContext();
            var query = from mon in db.MonAns
                        join dm in db.DanhMucMonAns on mon.MaDanhMuc equals dm.MaDanhMuc into dmJoin
                        from dm in dmJoin.DefaultIfEmpty()
                        select new { mon, dm };

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(x => x.mon.TenMon.Contains(tuKhoa));

            if (maDanhMuc.HasValue && maDanhMuc.Value > 0)
                query = query.Where(x => x.mon.MaDanhMuc == maDanhMuc.Value);

            if (trangThai == "Đang bán")
                query = query.Where(x => x.mon.TrangThai == true);
            else if (trangThai == "Ngưng bán")
                query = query.Where(x => x.mon.TrangThai == false);

            return query
                .OrderByDescending(x => x.mon.MaMon)
                .Select(x => new ET_MonAn
                {
                    MaMon = x.mon.MaMon,
                    TenMon = x.mon.TenMon,
                    MaDanhMuc = x.mon.MaDanhMuc,
                    TenDanhMuc = x.dm == null ? "" : x.dm.TenDanhMuc,
                    GiaBan = x.mon.GiaBan,
                    TrangThai = x.mon.TrangThai ?? true
                })
                .ToList();
        }

        public bool ThemMonAn(ET_MonAn et)
        {
            ResetDataContext();

            db.MonAns.InsertOnSubmit(new MonAn
            {
                TenMon = et.TenMon,
                MaDanhMuc = et.MaDanhMuc,
                GiaBan = et.GiaBan,
                TrangThai = et.TrangThai
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaMonAn(ET_MonAn et)
        {
            ResetDataContext();

            MonAn mon = db.MonAns.FirstOrDefault(x => x.MaMon == et.MaMon);
            if (mon == null)
                return false;

            mon.TenMon = et.TenMon;
            mon.MaDanhMuc = et.MaDanhMuc;
            mon.GiaBan = et.GiaBan;
            mon.TrangThai = et.TrangThai;
            db.SubmitChanges();
            return true;
        }

        public bool XoaMonAn(int maMon)
        {
            ResetDataContext();

            MonAn mon = db.MonAns.FirstOrDefault(x => x.MaMon == maMon);
            if (mon == null)
                return false;

            db.MonAns.DeleteOnSubmit(mon);
            db.SubmitChanges();
            return true;
        }

        public bool MonAnDangDuocDung(int maMon)
        {
            ResetDataContext();
            return db.ChiTietCombos.Any(x => x.MaMon == maMon)
                || db.ChiTietDonHangs.Any(x => x.MaMon == maMon)
                || db.DinhMucNguyenLieus.Any(x => x.MaMon == maMon);
        }

        public bool TrungTenMonAn(string tenMon, int maMonBoQua)
        {
            ResetDataContext();
            return db.MonAns.Any(x => x.TenMon == tenMon && x.MaMon != maMonBoQua);
        }

        // ================= COMBO =================

        public List<ET_Combo> LayDanhSachCombo()
        {
            ResetDataContext();
            return db.Combos
                .OrderByDescending(x => x.MaCombo)
                .Select(x => new ET_Combo
                {
                    MaCombo = x.MaCombo,
                    TenCombo = x.TenCombo,
                    GiaCombo = x.GiaCombo,
                    TrangThai = x.TrangThai ?? true
                })
                .ToList();
        }

        public List<ET_Combo> TimKiemCombo(string tuKhoa, string trangThai)
        {
            ResetDataContext();
            var query = db.Combos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(x => x.TenCombo.Contains(tuKhoa));

            if (trangThai == "Đang bán")
                query = query.Where(x => x.TrangThai == true);
            else if (trangThai == "Ngưng bán")
                query = query.Where(x => x.TrangThai == false);

            return query
                .OrderByDescending(x => x.MaCombo)
                .Select(x => new ET_Combo
                {
                    MaCombo = x.MaCombo,
                    TenCombo = x.TenCombo,
                    GiaCombo = x.GiaCombo,
                    TrangThai = x.TrangThai ?? true
                })
                .ToList();
        }

        public bool ThemCombo(ET_Combo et)
        {
            ResetDataContext();

            db.Combos.InsertOnSubmit(new Combo
            {
                TenCombo = et.TenCombo,
                GiaCombo = et.GiaCombo,
                TrangThai = et.TrangThai
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaCombo(ET_Combo et)
        {
            ResetDataContext();

            Combo combo = db.Combos.FirstOrDefault(x => x.MaCombo == et.MaCombo);
            if (combo == null)
                return false;

            combo.TenCombo = et.TenCombo;
            combo.GiaCombo = et.GiaCombo;
            combo.TrangThai = et.TrangThai;
            db.SubmitChanges();
            return true;
        }

        public bool XoaCombo(int maCombo)
        {
            ResetDataContext();

            Combo combo = db.Combos.FirstOrDefault(x => x.MaCombo == maCombo);
            if (combo == null)
                return false;

            db.Combos.DeleteOnSubmit(combo);
            db.SubmitChanges();
            return true;
        }

        public bool ComboDangDuocDung(int maCombo)
        {
            ResetDataContext();
            return db.ChiTietDonHangs.Any(x => x.MaCombo == maCombo)
                || db.DinhMucNguyenLieus.Any(x => x.MaCombo == maCombo)
                || db.ChiTietCombos.Any(x => x.MaCombo == maCombo)
                || db.ComboNhomTuyChons.Any(x => x.MaCombo == maCombo);
        }

        public bool TrungTenCombo(string tenCombo, int maComboBoQua)
        {
            ResetDataContext();
            return db.Combos.Any(x => x.TenCombo == tenCombo && x.MaCombo != maComboBoQua);
        }

        public List<ET_ChiTietCombo> LayChiTietCombo(int maCombo)
        {
            ResetDataContext();

            var ds = from ct in db.ChiTietCombos
                     join mon in db.MonAns on ct.MaMon equals mon.MaMon
                     where ct.MaCombo == maCombo
                     orderby mon.TenMon
                     select new ET_ChiTietCombo
                     {
                         MaCombo = ct.MaCombo,
                         MaMon = ct.MaMon,
                         TenMon = mon.TenMon,
                         SoLuong = ct.SoLuong
                     };

            return ds.ToList();
        }

        public bool LuuChiTietCombo(int maCombo, int maMon, int soLuong)
        {
            ResetDataContext();

            ChiTietCombo ct = db.ChiTietCombos.FirstOrDefault(x => x.MaCombo == maCombo && x.MaMon == maMon);
            if (ct == null)
            {
                db.ChiTietCombos.InsertOnSubmit(new ChiTietCombo
                {
                    MaCombo = maCombo,
                    MaMon = maMon,
                    SoLuong = soLuong
                });
            }
            else
            {
                ct.SoLuong = soLuong;
            }

            db.SubmitChanges();
            return true;
        }

        public bool XoaChiTietCombo(int maCombo, int maMon)
        {
            ResetDataContext();

            ChiTietCombo ct = db.ChiTietCombos.FirstOrDefault(x => x.MaCombo == maCombo && x.MaMon == maMon);
            if (ct == null)
                return false;

            db.ChiTietCombos.DeleteOnSubmit(ct);
            db.SubmitChanges();
            return true;
        }

        public List<ET_ComboNhomTuyChon> LayNhomTuyChonTheoCombo(int maCombo)
        {
            ResetDataContext();

            var ds = from cn in db.ComboNhomTuyChons
                     join nhom in db.NhomTuyChons on cn.MaNhom equals nhom.MaNhom
                     where cn.MaCombo == maCombo
                     orderby nhom.TenNhom
                     select new ET_ComboNhomTuyChon
                     {
                         MaCombo = cn.MaCombo,
                         MaNhom = cn.MaNhom,
                         TenNhom = nhom.TenNhom,
                         BatBuoc = nhom.BatBuoc ?? false,
                         ChonNhieu = nhom.ChonNhieu ?? false
                     };

            return ds.ToList();
        }

        public bool LuuComboNhomTuyChon(int maCombo, int maNhom)
        {
            ResetDataContext();

            bool daTonTai = db.ComboNhomTuyChons.Any(x => x.MaCombo == maCombo && x.MaNhom == maNhom);
            if (daTonTai)
                return true;

            db.ComboNhomTuyChons.InsertOnSubmit(new ComboNhomTuyChon
            {
                MaCombo = maCombo,
                MaNhom = maNhom
            });
            db.SubmitChanges();
            return true;
        }

        public bool XoaComboNhomTuyChon(int maCombo, int maNhom)
        {
            ResetDataContext();

            ComboNhomTuyChon item = db.ComboNhomTuyChons.FirstOrDefault(x => x.MaCombo == maCombo && x.MaNhom == maNhom);
            if (item == null)
                return false;

            db.ComboNhomTuyChons.DeleteOnSubmit(item);
            db.SubmitChanges();
            return true;
        }

        // ================= TÙY CHỌN =================

        public List<ET_NhomTuyChon> LayDanhSachNhomTuyChon()
        {
            ResetDataContext();

            return db.NhomTuyChons
                .OrderBy(x => x.TenNhom)
                .Select(x => new ET_NhomTuyChon
                {
                    MaNhom = x.MaNhom,
                    TenNhom = x.TenNhom,
                    BatBuoc = x.BatBuoc ?? false,
                    ChonNhieu = x.ChonNhieu ?? false
                })
                .ToList();
        }

        public bool ThemNhomTuyChon(ET_NhomTuyChon et)
        {
            ResetDataContext();

            db.NhomTuyChons.InsertOnSubmit(new NhomTuyChon
            {
                TenNhom = et.TenNhom,
                BatBuoc = et.BatBuoc,
                ChonNhieu = et.ChonNhieu
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaNhomTuyChon(ET_NhomTuyChon et)
        {
            ResetDataContext();

            NhomTuyChon nhom = db.NhomTuyChons.FirstOrDefault(x => x.MaNhom == et.MaNhom);
            if (nhom == null)
                return false;

            nhom.TenNhom = et.TenNhom;
            nhom.BatBuoc = et.BatBuoc;
            nhom.ChonNhieu = et.ChonNhieu;
            db.SubmitChanges();
            return true;
        }

        public bool XoaNhomTuyChon(int maNhom)
        {
            ResetDataContext();

            NhomTuyChon nhom = db.NhomTuyChons.FirstOrDefault(x => x.MaNhom == maNhom);
            if (nhom == null)
                return false;

            db.NhomTuyChons.DeleteOnSubmit(nhom);
            db.SubmitChanges();
            return true;
        }

        public bool NhomTuyChonDangDuocDung(int maNhom)
        {
            ResetDataContext();
            return db.TuyChons.Any(x => x.MaNhom == maNhom)
                || db.ComboNhomTuyChons.Any(x => x.MaNhom == maNhom);
        }

        public List<ET_TuyChon> LayDanhSachTuyChon(int? maNhom)
        {
            ResetDataContext();

            var query = from tc in db.TuyChons
                        join nhom in db.NhomTuyChons on tc.MaNhom equals nhom.MaNhom
                        select new { tc, nhom };

            if (maNhom.HasValue && maNhom.Value > 0)
                query = query.Where(x => x.tc.MaNhom == maNhom.Value);

            return query
                .OrderBy(x => x.nhom.TenNhom)
                .ThenBy(x => x.tc.TenTuyChon)
                .Select(x => new ET_TuyChon
                {
                    MaTuyChon = x.tc.MaTuyChon,
                    MaNhom = x.tc.MaNhom,
                    TenNhom = x.nhom.TenNhom,
                    TenTuyChon = x.tc.TenTuyChon,
                    GiaBoSung = x.tc.GiaBoSung ?? 0
                })
                .ToList();
        }

        public bool ThemTuyChon(ET_TuyChon et)
        {
            ResetDataContext();

            db.TuyChons.InsertOnSubmit(new TuyChon
            {
                MaNhom = et.MaNhom,
                TenTuyChon = et.TenTuyChon,
                GiaBoSung = et.GiaBoSung
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaTuyChon(ET_TuyChon et)
        {
            ResetDataContext();

            TuyChon tc = db.TuyChons.FirstOrDefault(x => x.MaTuyChon == et.MaTuyChon);
            if (tc == null)
                return false;

            tc.MaNhom = et.MaNhom;
            tc.TenTuyChon = et.TenTuyChon;
            tc.GiaBoSung = et.GiaBoSung;
            db.SubmitChanges();
            return true;
        }

        public bool XoaTuyChon(int maTuyChon)
        {
            ResetDataContext();

            TuyChon tc = db.TuyChons.FirstOrDefault(x => x.MaTuyChon == maTuyChon);
            if (tc == null)
                return false;

            db.TuyChons.DeleteOnSubmit(tc);
            db.SubmitChanges();
            return true;
        }

        public bool TuyChonDangDuocDung(int maTuyChon)
        {
            ResetDataContext();
            return db.ChiTietDonHang_TuyChons.Any(x => x.MaTuyChon == maTuyChon);
        }

        // ================= ĐỊNH MỨC NGUYÊN LIỆU =================

        public List<ET_NguyenLieu> LayDanhSachNguyenLieu()
        {
            ResetDataContext();

            return db.NguyenLieus
                .OrderBy(x => x.TenNguyenLieu)
                .Select(x => new ET_NguyenLieu
                {
                    MaNguyenLieu = x.MaNguyenLieu,
                    TenNguyenLieu = x.TenNguyenLieu,
                    DonViTinh = x.DonViTinh,
                    Loai = x.Loai,
                    GhiChu = x.GhiChu
                })
                .ToList();
        }

        public List<ET_DinhMucNguyenLieu> LayDanhSachDinhMucNguyenLieu()
        {
            return TimKiemDinhMucNguyenLieu("", "Tất cả", 0, 0, 0);
        }

        public List<ET_DinhMucNguyenLieu> TimKiemDinhMucNguyenLieu(string tuKhoa, string loaiDoiTuong, int maMon, int maCombo, int maNguyenLieu)
        {
            ResetDataContext();

            var query = db.DinhMucNguyenLieus.AsQueryable();

            if (loaiDoiTuong == "Món ăn")
                query = query.Where(x => x.MaMon != null);
            else if (loaiDoiTuong == "Combo")
                query = query.Where(x => x.MaCombo != null);

            if (maMon > 0)
                query = query.Where(x => x.MaMon == maMon);

            if (maCombo > 0)
                query = query.Where(x => x.MaCombo == maCombo);

            if (maNguyenLieu > 0)
                query = query.Where(x => x.MaNguyenLieu == maNguyenLieu);

            List<ET_DinhMucNguyenLieu> list = query
                .ToList()
                .Select(MapDinhMuc)
                .ToList();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                list = list
                    .Where(x => (x.TenDoiTuong ?? "").Contains(tuKhoa)
                        || (x.TenNguyenLieu ?? "").Contains(tuKhoa)
                        || (x.DonViTinh ?? "").Contains(tuKhoa)
                        || x.MaDinhMuc.ToString().Contains(tuKhoa))
                    .ToList();
            }

            return list
                .OrderBy(x => x.LoaiDoiTuong)
                .ThenBy(x => x.TenDoiTuong)
                .ThenBy(x => x.TenNguyenLieu)
                .ToList();
        }

        public bool ThemDinhMucNguyenLieu(ET_DinhMucNguyenLieu et)
        {
            ResetDataContext();

            db.DinhMucNguyenLieus.InsertOnSubmit(new DinhMucNguyenLieu
            {
                MaMon = et.MaMon,
                MaCombo = et.MaCombo,
                MaNguyenLieu = et.MaNguyenLieu,
                SoLuongTieuHao = et.SoLuongTieuHao
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaDinhMucNguyenLieu(ET_DinhMucNguyenLieu et)
        {
            ResetDataContext();

            DinhMucNguyenLieu item = db.DinhMucNguyenLieus.FirstOrDefault(x => x.MaDinhMuc == et.MaDinhMuc);
            if (item == null)
                return false;

            item.MaMon = et.MaMon;
            item.MaCombo = et.MaCombo;
            item.MaNguyenLieu = et.MaNguyenLieu;
            item.SoLuongTieuHao = et.SoLuongTieuHao;
            db.SubmitChanges();
            return true;
        }

        public bool XoaDinhMucNguyenLieu(int maDinhMuc)
        {
            ResetDataContext();

            DinhMucNguyenLieu item = db.DinhMucNguyenLieus.FirstOrDefault(x => x.MaDinhMuc == maDinhMuc);
            if (item == null)
                return false;

            db.DinhMucNguyenLieus.DeleteOnSubmit(item);
            db.SubmitChanges();
            return true;
        }

        public bool TrungDinhMucNguyenLieu(ET_DinhMucNguyenLieu et)
        {
            ResetDataContext();

            if (et.MaMon.HasValue)
            {
                return db.DinhMucNguyenLieus.Any(x =>
                    x.MaDinhMuc != et.MaDinhMuc
                    && x.MaNguyenLieu == et.MaNguyenLieu
                    && x.MaMon == et.MaMon
                    && x.MaCombo == null);
            }

            if (et.MaCombo.HasValue)
            {
                return db.DinhMucNguyenLieus.Any(x =>
                    x.MaDinhMuc != et.MaDinhMuc
                    && x.MaNguyenLieu == et.MaNguyenLieu
                    && x.MaCombo == et.MaCombo
                    && x.MaMon == null);
            }

            return false;
        }

        private ET_DinhMucNguyenLieu MapDinhMuc(DinhMucNguyenLieu item)
        {
            return new ET_DinhMucNguyenLieu
            {
                MaDinhMuc = item.MaDinhMuc,
                MaMon = item.MaMon,
                TenMon = item.MonAn != null ? item.MonAn.TenMon : "",
                MaCombo = item.MaCombo,
                TenCombo = item.Combo != null ? item.Combo.TenCombo : "",
                MaNguyenLieu = item.MaNguyenLieu,
                TenNguyenLieu = item.NguyenLieu != null ? item.NguyenLieu.TenNguyenLieu : "",
                DonViTinh = item.NguyenLieu != null ? item.NguyenLieu.DonViTinh : "",
                SoLuongTieuHao = item.SoLuongTieuHao
            };
        }
    }
}
