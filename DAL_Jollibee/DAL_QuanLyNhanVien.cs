using System;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_QuanLyNhanVien
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        public DAL_QuanLyNhanVien()
        {
            db = new Jollibee_DataDataContext();
        }

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
        }

        // ================= COMBO =================

        public List<ET_ComboChiNhanh> LayComboChiNhanh()
        {
            try
            {
                ResetDataContext();

                return db.ChiNhanhs
                    .Where(x => x.TrangThai == true)
                    .OrderBy(x => x.TenChiNhanh)
                    .Select(x => new ET_ComboChiNhanh
                    {
                        MaChiNhanh = x.MaChiNhanh,
                        TenChiNhanh = x.TenChiNhanh
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayComboChiNhanh: " + ex.Message, ex);
            }
        }

        public List<ET_ComboVaiTro> LayComboVaiTro()
        {
            try
            {
                ResetDataContext();

                return db.VaiTros
                    .OrderBy(x => x.TenVaiTro)
                    .Select(x => new ET_ComboVaiTro
                    {
                        MaVaiTro = x.MaVaiTro,
                        TenVaiTro = x.TenVaiTro
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayComboVaiTro: " + ex.Message, ex);
            }
        }

        public List<ET_ComboNhanVien> LayComboNhanVienChuaCoTaiKhoan()
        {
            try
            {
                ResetDataContext();

                var ds = from nv in db.NhanViens
                         where nv.TrangThai == true
                         && !db.TaiKhoans.Any(tk => tk.MaNhanVien == nv.MaNhanVien)
                         orderby nv.TenNhanVien
                         select new ET_ComboNhanVien
                         {
                             MaNhanVien = nv.MaNhanVien,
                             TenNhanVien = nv.TenNhanVien
                         };

                return ds.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayComboNhanVienChuaCoTaiKhoan: " + ex.Message, ex);
            }
        }

        // ================= TAB 1: NHÂN VIÊN =================

        public List<ET_NhanVienAdmin> LayDanhSachNhanVien()
        {
            try
            {
                ResetDataContext();

                var ds = from nv in db.NhanViens
                         join vt in db.VaiTros on nv.MaVaiTro equals vt.MaVaiTro
                         join cn in db.ChiNhanhs on nv.MaChiNhanh equals cn.MaChiNhanh
                         orderby nv.MaNhanVien descending
                         select new ET_NhanVienAdmin
                         {
                             MaNhanVien = nv.MaNhanVien,
                             TenNhanVien = nv.TenNhanVien,
                             DienThoai = nv.DienThoai,
                             Email = nv.Email,
                             MaVaiTro = nv.MaVaiTro,
                             TenVaiTro = vt.TenVaiTro,
                             Luong = nv.Luong ?? 0,
                             NgayVaoLam = nv.NgayVaoLam ?? DateTime.Now,
                             TrangThai = nv.TrangThai ?? true,
                             MaChiNhanh = nv.MaChiNhanh,
                             TenChiNhanh = cn.TenChiNhanh
                         };

                return ds.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayDanhSachNhanVien: " + ex.Message, ex);
            }
        }

        public List<ET_NhanVienAdmin> TimKiemNhanVien(string tuKhoa, int? maVaiTro, int? maChiNhanh, string trangThai)
        {
            try
            {
                var query = LayDanhSachNhanVien().AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    tuKhoa = tuKhoa.ToLower();

                    query = query.Where(x =>
                        x.TenNhanVien.ToLower().Contains(tuKhoa) ||
                        (x.DienThoai != null && x.DienThoai.Contains(tuKhoa)) ||
                        (x.Email != null && x.Email.ToLower().Contains(tuKhoa)));
                }

                if (maVaiTro.HasValue && maVaiTro.Value > 0)
                    query = query.Where(x => x.MaVaiTro == maVaiTro.Value);

                if (maChiNhanh.HasValue && maChiNhanh.Value > 0)
                    query = query.Where(x => x.MaChiNhanh == maChiNhanh.Value);

                if (trangThai == "Hoạt động")
                    query = query.Where(x => x.TrangThai == true);
                else if (trangThai == "Ngưng hoạt động")
                    query = query.Where(x => x.TrangThai == false);

                return query.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TimKiemNhanVien: " + ex.Message, ex);
            }
        }

        public bool ThemNhanVien(ET_NhanVienAdmin et)
        {
            try
            {
                ResetDataContext();

                NhanVien nv = new NhanVien
                {
                    TenNhanVien = et.TenNhanVien,
                    DienThoai = et.DienThoai,
                    Email = et.Email,
                    MaVaiTro = et.MaVaiTro,
                    Luong = et.Luong,
                    NgayVaoLam = et.NgayVaoLam,
                    TrangThai = et.TrangThai,
                    MaChiNhanh = et.MaChiNhanh
                };

                db.NhanViens.InsertOnSubmit(nv);
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - ThemNhanVien: " + ex.Message, ex);
            }
        }

        public bool SuaNhanVien(ET_NhanVienAdmin et)
        {
            try
            {
                ResetDataContext();

                NhanVien nv = db.NhanViens.FirstOrDefault(x => x.MaNhanVien == et.MaNhanVien);

                if (nv == null)
                    return false;

                nv.TenNhanVien = et.TenNhanVien;
                nv.DienThoai = et.DienThoai;
                nv.Email = et.Email;
                nv.MaVaiTro = et.MaVaiTro;
                nv.Luong = et.Luong;
                nv.NgayVaoLam = et.NgayVaoLam;
                nv.TrangThai = et.TrangThai;
                nv.MaChiNhanh = et.MaChiNhanh;

                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - SuaNhanVien: " + ex.Message, ex);
            }
        }

        public bool NgungHoatDongNhanVien(int maNhanVien)
        {
            try
            {
                ResetDataContext();

                NhanVien nv = db.NhanViens.FirstOrDefault(x => x.MaNhanVien == maNhanVien);

                if (nv == null)
                    return false;

                nv.TrangThai = false;
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - NgungHoatDongNhanVien: " + ex.Message, ex);
            }
        }

        public bool TrungDienThoai(string dienThoai, int maNhanVienBoQua)
        {
            try
            {
                ResetDataContext();

                return db.NhanViens.Any(x =>
                    x.DienThoai == dienThoai &&
                    x.MaNhanVien != maNhanVienBoQua);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TrungDienThoai: " + ex.Message, ex);
            }
        }

        public bool TrungEmail(string email, int maNhanVienBoQua)
        {
            try
            {
                ResetDataContext();

                return db.NhanViens.Any(x =>
                    x.Email == email &&
                    x.MaNhanVien != maNhanVienBoQua);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TrungEmail: " + ex.Message, ex);
            }
        }

        // ================= TAB 2: TÀI KHOẢN =================

        public List<ET_TaiKhoanAdmin> LayDanhSachTaiKhoan()
        {
            try
            {
                ResetDataContext();

                var ds = from tk in db.TaiKhoans
                         join nv in db.NhanViens on tk.MaNhanVien equals nv.MaNhanVien
                         join vt in db.VaiTros on tk.MaVaiTro equals vt.MaVaiTro
                         join cn in db.ChiNhanhs on nv.MaChiNhanh equals cn.MaChiNhanh
                         orderby tk.TenDangNhap
                         select new ET_TaiKhoanAdmin
                         {
                             TenDangNhap = tk.TenDangNhap,
                             MaNhanVien = nv.MaNhanVien,
                             TenNhanVien = nv.TenNhanVien,
                             MaVaiTro = vt.MaVaiTro,
                             TenVaiTro = vt.TenVaiTro,
                             MaChiNhanh = cn.MaChiNhanh,
                             TenChiNhanh = cn.TenChiNhanh,
                             TrangThaiNhanVien = nv.TrangThai ?? true
                         };

                return ds.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayDanhSachTaiKhoan: " + ex.Message, ex);
            }
        }

        public bool KiemTraTenDangNhapTonTai(string tenDangNhap)
        {
            try
            {
                ResetDataContext();
                return db.TaiKhoans.Any(x => x.TenDangNhap == tenDangNhap);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - KiemTraTenDangNhapTonTai: " + ex.Message, ex);
            }
        }

        public bool KiemTraNhanVienDaCoTaiKhoan(int maNhanVien)
        {
            try
            {
                ResetDataContext();
                return db.TaiKhoans.Any(x => x.MaNhanVien == maNhanVien);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - KiemTraNhanVienDaCoTaiKhoan: " + ex.Message, ex);
            }
        }

        public bool TaoTaiKhoan(string tenDangNhap, string matKhauHash, int maNhanVien, int maVaiTro)
        {
            try
            {
                ResetDataContext();

                TaiKhoan tk = new TaiKhoan
                {
                    TenDangNhap = tenDangNhap,
                    MatKhauHash = matKhauHash,
                    MaNhanVien = maNhanVien,
                    MaVaiTro = maVaiTro
                };

                db.TaiKhoans.InsertOnSubmit(tk);
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TaoTaiKhoan: " + ex.Message, ex);
            }
        }

        public bool SuaTaiKhoan(string tenDangNhap, int maVaiTro)
        {
            try
            {
                ResetDataContext();

                TaiKhoan tk = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == tenDangNhap);

                if (tk == null)
                    return false;

                tk.MaVaiTro = maVaiTro;

                NhanVien nv = db.NhanViens.FirstOrDefault(x => x.MaNhanVien == tk.MaNhanVien);
                if (nv != null)
                    nv.MaVaiTro = maVaiTro;

                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - SuaTaiKhoan: " + ex.Message, ex);
            }
        }

        public bool DatLaiMatKhau(string tenDangNhap, string matKhauHash)
        {
            try
            {
                ResetDataContext();

                TaiKhoan tk = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == tenDangNhap);

                if (tk == null)
                    return false;

                tk.MatKhauHash = matKhauHash;
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - DatLaiMatKhau: " + ex.Message, ex);
            }
        }

        public bool XoaTaiKhoan(string tenDangNhap)
        {
            try
            {
                ResetDataContext();

                TaiKhoan tk = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == tenDangNhap);

                if (tk == null)
                    return false;

                db.TaiKhoans.DeleteOnSubmit(tk);
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - XoaTaiKhoan: " + ex.Message, ex);
            }
        }
        //========================= QUẢN LÝ TÀI KHOẢN =========================
        public List<ET_TaiKhoanAdmin> TimKiemTaiKhoan(string tuKhoa, int? maVaiTro)
        {
            try
            {
                var query = LayDanhSachTaiKhoan().AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    tuKhoa = tuKhoa.ToLower();

                    query = query.Where(x =>
                        x.TenDangNhap.ToLower().Contains(tuKhoa) ||
                        x.TenNhanVien.ToLower().Contains(tuKhoa) ||
                        x.TenChiNhanh.ToLower().Contains(tuKhoa));
                }

                if (maVaiTro.HasValue && maVaiTro.Value > 0)
                    query = query.Where(x => x.MaVaiTro == maVaiTro.Value);

                return query.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TimKiemTaiKhoan: " + ex.Message, ex);
            }
        }
    }
}