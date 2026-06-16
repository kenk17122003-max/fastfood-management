using System;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_QuanLyChiNhanh
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        public DAL_QuanLyChiNhanh()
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

        // ================= TAB 1: CHI NHÁNH =================

        public List<ET_ChiNhanh> LayDanhSachChiNhanh()
        {
            try
            {
                ResetDataContext();

                return db.ChiNhanhs
                    .OrderByDescending(x => x.MaChiNhanh)
                    .Select(x => new ET_ChiNhanh
                    {
                        MaChiNhanh = x.MaChiNhanh,
                        TenChiNhanh = x.TenChiNhanh,
                        DiaChi = x.DiaChi,
                        DienThoai = x.DienThoai,
                        LoaiMatBang = x.LoaiMatBang,
                        TrangThai = x.TrangThai ?? true,
                        NgayTao = x.NgayTao ?? DateTime.Now
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayDanhSachChiNhanh: " + ex.Message, ex);
            }
        }

        public List<ET_ChiNhanh> TimKiemChiNhanh(string tuKhoa, string loaiMatBang, string trangThai)
        {
            try
            {
                ResetDataContext();

                var query = db.ChiNhanhs.AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    query = query.Where(x =>
                        x.TenChiNhanh.Contains(tuKhoa) ||
                        x.DiaChi.Contains(tuKhoa) ||
                        x.DienThoai.Contains(tuKhoa));
                }

                if (!string.IsNullOrWhiteSpace(loaiMatBang) && loaiMatBang != "Tất cả")
                {
                    query = query.Where(x => x.LoaiMatBang == loaiMatBang);
                }

                if (trangThai == "Hoạt động")
                {
                    query = query.Where(x => x.TrangThai == true);
                }
                else if (trangThai == "Ngưng hoạt động")
                {
                    query = query.Where(x => x.TrangThai == false);
                }

                return query
                    .OrderByDescending(x => x.MaChiNhanh)
                    .Select(x => new ET_ChiNhanh
                    {
                        MaChiNhanh = x.MaChiNhanh,
                        TenChiNhanh = x.TenChiNhanh,
                        DiaChi = x.DiaChi,
                        DienThoai = x.DienThoai,
                        LoaiMatBang = x.LoaiMatBang,
                        TrangThai = x.TrangThai ?? true,
                        NgayTao = x.NgayTao ?? DateTime.Now
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TimKiemChiNhanh: " + ex.Message, ex);
            }
        }

        public bool ThemChiNhanh(ET_ChiNhanh et)
        {
            try
            {
                ResetDataContext();

                ChiNhanh cn = new ChiNhanh
                {
                    TenChiNhanh = et.TenChiNhanh,
                    DiaChi = et.DiaChi,
                    DienThoai = et.DienThoai,
                    LoaiMatBang = et.LoaiMatBang,
                    TrangThai = et.TrangThai,
                    NgayTao = DateTime.Now
                };

                db.ChiNhanhs.InsertOnSubmit(cn);
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - ThemChiNhanh: " + ex.Message, ex);
            }
        }

        public bool SuaChiNhanh(ET_ChiNhanh et)
        {
            try
            {
                ResetDataContext();

                ChiNhanh cn = db.ChiNhanhs.FirstOrDefault(x => x.MaChiNhanh == et.MaChiNhanh);

                if (cn == null)
                    return false;

                cn.TenChiNhanh = et.TenChiNhanh;
                cn.DiaChi = et.DiaChi;
                cn.DienThoai = et.DienThoai;
                cn.LoaiMatBang = et.LoaiMatBang;
                cn.TrangThai = et.TrangThai;

                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - SuaChiNhanh: " + ex.Message, ex);
            }
        }

        public bool NgungHoatDongChiNhanh(int maChiNhanh)
        {
            try
            {
                ResetDataContext();

                ChiNhanh cn = db.ChiNhanhs.FirstOrDefault(x => x.MaChiNhanh == maChiNhanh);

                if (cn == null)
                    return false;

                cn.TrangThai = false;
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - NgungHoatDongChiNhanh: " + ex.Message, ex);
            }
        }
        // ================= TAB 2: NHÂN VIÊN QUẢN LÝ CHI NHÁNH =================

        public List<ET_NhanVienQuanLyChiNhanh> LayDanhSachNhanVienQuanLy()
        {
            try
            {
                ResetDataContext();

                var ds = from nv in db.NhanViens
                         join vt in db.VaiTros on nv.MaVaiTro equals vt.MaVaiTro
                         join cn in db.ChiNhanhs on nv.MaChiNhanh equals cn.MaChiNhanh
                         orderby nv.MaNhanVien descending
                         select new ET_NhanVienQuanLyChiNhanh
                         {
                             MaNhanVien = nv.MaNhanVien,
                             TenNhanVien = nv.TenNhanVien,
                             DienThoai = nv.DienThoai,
                             Email = nv.Email,
                             MaVaiTro = nv.MaVaiTro,
                             TenVaiTro = vt.TenVaiTro,
                             MaChiNhanh = nv.MaChiNhanh,
                             TenChiNhanh = cn.TenChiNhanh,
                             Luong = nv.Luong ?? 0,
                             NgayVaoLam = nv.NgayVaoLam ?? DateTime.Now,
                             TrangThai = nv.TrangThai ?? true
                         };

                return ds.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayDanhSachNhanVienQuanLy: " + ex.Message, ex);
            }
        }

        public List<ET_NhanVienQuanLyChiNhanh> TimKiemNhanVienQuanLy(
            string tuKhoa,
            int? maChiNhanh,
            int? maVaiTro,
            string trangThai)
        {
            try
            {
                ResetDataContext();

                var query = from nv in db.NhanViens
                            join vt in db.VaiTros on nv.MaVaiTro equals vt.MaVaiTro
                            join cn in db.ChiNhanhs on nv.MaChiNhanh equals cn.MaChiNhanh
                            select new
                            {
                                nv,
                                vt,
                                cn
                            };

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    query = query.Where(x =>
                        x.nv.TenNhanVien.Contains(tuKhoa) ||
                        x.nv.DienThoai.Contains(tuKhoa) ||
                        x.nv.Email.Contains(tuKhoa));
                }

                if (maChiNhanh.HasValue && maChiNhanh.Value > 0)
                {
                    query = query.Where(x => x.nv.MaChiNhanh == maChiNhanh.Value);
                }

                if (maVaiTro.HasValue && maVaiTro.Value > 0)
                {
                    query = query.Where(x => x.nv.MaVaiTro == maVaiTro.Value);
                }

                if (trangThai == "Hoạt động")
                {
                    query = query.Where(x => x.nv.TrangThai == true);
                }
                else if (trangThai == "Ngưng hoạt động")
                {
                    query = query.Where(x => x.nv.TrangThai == false);
                }

                return query
                    .OrderByDescending(x => x.nv.MaNhanVien)
                    .Select(x => new ET_NhanVienQuanLyChiNhanh
                    {
                        MaNhanVien = x.nv.MaNhanVien,
                        TenNhanVien = x.nv.TenNhanVien,
                        DienThoai = x.nv.DienThoai,
                        Email = x.nv.Email,
                        MaVaiTro = x.nv.MaVaiTro,
                        TenVaiTro = x.vt.TenVaiTro,
                        MaChiNhanh = x.nv.MaChiNhanh,
                        TenChiNhanh = x.cn.TenChiNhanh,
                        Luong = x.nv.Luong ?? 0,
                        NgayVaoLam = x.nv.NgayVaoLam ?? DateTime.Now,
                        TrangThai = x.nv.TrangThai ?? true
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TimKiemNhanVienQuanLy: " + ex.Message, ex);
            }
        }

        public bool GanNhanVienQuanLyChiNhanh(int maNhanVien, int maChiNhanh, int maVaiTro)
        {
            try
            {
                ResetDataContext();

                NhanVien nv = db.NhanViens.FirstOrDefault(x => x.MaNhanVien == maNhanVien);

                if (nv == null)
                    return false;

                nv.MaChiNhanh = maChiNhanh;
                nv.MaVaiTro = maVaiTro;

                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - GanNhanVienQuanLyChiNhanh: " + ex.Message, ex);
            }
        }

        public string LayQuanLyHienTai(int maChiNhanh, int maVaiTro)
        {
            try
            {
                ResetDataContext();

                var ds = from nv in db.NhanViens
                         where nv.MaChiNhanh == maChiNhanh
                               && nv.MaVaiTro == maVaiTro
                               && nv.TrangThai == true
                         select nv.TenNhanVien;

                string ketQua = string.Join(", ", ds.ToList());

                if (string.IsNullOrWhiteSpace(ketQua))
                    return "Chưa có quản lý";

                return ketQua;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayQuanLyHienTai: " + ex.Message, ex);
            }
        }
        // ================= TAB 3: MẶT BẰNG / CHI PHÍ =================

        public List<ET_ChiPhiMatBang> LayDanhSachMatBang()
        {
            try
            {
                ResetDataContext();

                var ds = from cp in db.ChiPhiVanHanhs
                         join cn in db.ChiNhanhs on cp.MaChiNhanh equals cn.MaChiNhanh
                         orderby cp.Nam descending, cp.Thang descending
                         select new ET_ChiPhiMatBang
                         {
                             MaChiPhi = cp.MaChiPhi,
                             MaChiNhanh = cp.MaChiNhanh,
                             TenChiNhanh = cn.TenChiNhanh,
                             LoaiMatBang = cn.LoaiMatBang,
                             Thang = cp.Thang,
                             Nam = cp.Nam,
                             TienMatBang = cp.TienMatBang ?? 0,
                             TienDien = cp.TienDien ?? 0,
                             TienNuoc = cp.TienNuoc ?? 0,
                             PhiBaoTriMayLanh = cp.PhiBaoTriMayLanh ?? 0,
                             PhiBaoTriBep = cp.PhiBaoTriBep ?? 0,
                             PhiLocGioDau = cp.PhiLocGioDau ?? 0,
                             ChiPhiKhac = cp.ChiPhiKhac ?? 0,
                             GhiChu = cp.GhiChu
                         };

                return ds.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - LayDanhSachMatBang: " + ex.Message, ex);
            }
        }

        public List<ET_ChiPhiMatBang> TimKiemMatBang(int? maChiNhanh, string loaiMatBang, int thang, int nam)
        {
            try
            {
                var query = LayDanhSachMatBang().AsQueryable();

                if (maChiNhanh.HasValue && maChiNhanh.Value > 0)
                    query = query.Where(x => x.MaChiNhanh == maChiNhanh.Value);

                if (!string.IsNullOrWhiteSpace(loaiMatBang) && loaiMatBang != "Tất cả")
                    query = query.Where(x => x.LoaiMatBang == loaiMatBang);

                if (thang > 0)
                    query = query.Where(x => x.Thang == thang);

                if (nam > 0)
                    query = query.Where(x => x.Nam == nam);

                return query.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - TimKiemMatBang: " + ex.Message, ex);
            }
        }

        public bool ThemMatBang(ET_ChiPhiMatBang et)
        {
            try
            {
                ResetDataContext();

                ChiPhiVanHanh cp = new ChiPhiVanHanh
                {
                    MaChiNhanh = et.MaChiNhanh,
                    Thang = et.Thang,
                    Nam = et.Nam,
                    TienMatBang = et.TienMatBang,
                    TienDien = et.TienDien,
                    TienNuoc = et.TienNuoc,
                    PhiBaoTriMayLanh = et.PhiBaoTriMayLanh,
                    PhiBaoTriBep = et.PhiBaoTriBep,
                    PhiLocGioDau = et.PhiLocGioDau,
                    ChiPhiKhac = et.ChiPhiKhac,
                    GhiChu = et.GhiChu
                };

                db.ChiPhiVanHanhs.InsertOnSubmit(cp);

                ChiNhanh cn = db.ChiNhanhs.FirstOrDefault(x => x.MaChiNhanh == et.MaChiNhanh);
                if (cn != null)
                    cn.LoaiMatBang = et.LoaiMatBang;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - ThemMatBang: " + ex.Message, ex);
            }
        }

        public bool SuaMatBang(ET_ChiPhiMatBang et)
        {
            try
            {
                ResetDataContext();

                ChiPhiVanHanh cp = db.ChiPhiVanHanhs.FirstOrDefault(x => x.MaChiPhi == et.MaChiPhi);

                if (cp == null)
                    return false;

                cp.MaChiNhanh = et.MaChiNhanh;
                cp.Thang = et.Thang;
                cp.Nam = et.Nam;
                cp.TienMatBang = et.TienMatBang;
                cp.TienDien = et.TienDien;
                cp.TienNuoc = et.TienNuoc;
                cp.PhiBaoTriMayLanh = et.PhiBaoTriMayLanh;
                cp.PhiBaoTriBep = et.PhiBaoTriBep;
                cp.PhiLocGioDau = et.PhiLocGioDau;
                cp.ChiPhiKhac = et.ChiPhiKhac;
                cp.GhiChu = et.GhiChu;

                ChiNhanh cn = db.ChiNhanhs.FirstOrDefault(x => x.MaChiNhanh == et.MaChiNhanh);
                if (cn != null)
                    cn.LoaiMatBang = et.LoaiMatBang;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - SuaMatBang: " + ex.Message, ex);
            }
        }

        public bool XoaMatBang(int maChiPhi)
        {
            try
            {
                ResetDataContext();

                ChiPhiVanHanh cp = db.ChiPhiVanHanhs.FirstOrDefault(x => x.MaChiPhi == maChiPhi);

                if (cp == null)
                    return false;

                db.ChiPhiVanHanhs.DeleteOnSubmit(cp);
                db.SubmitChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - XoaMatBang: " + ex.Message, ex);
            }
        }

        public bool DaCoChiPhiThangNam(int maChiNhanh, int thang, int nam, int maChiPhiBoQua)
        {
            try
            {
                ResetDataContext();

                return db.ChiPhiVanHanhs.Any(x =>
                    x.MaChiNhanh == maChiNhanh &&
                    x.Thang == thang &&
                    x.Nam == nam &&
                    x.MaChiPhi != maChiPhiBoQua);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi DAL - DaCoChiPhiThangNam: " + ex.Message, ex);
            }
        }
    }
}