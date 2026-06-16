using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_QuanLyKhoNguyenLieu
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
        }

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

        public List<ET_NguyenLieu> TimKiemNguyenLieu(string tuKhoa, string loai, string donViTinh)
        {
            ResetDataContext();

            var query = db.NguyenLieus.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(x => x.TenNguyenLieu.Contains(tuKhoa)
                    || x.Loai.Contains(tuKhoa)
                    || x.DonViTinh.Contains(tuKhoa));
            }

            if (!string.IsNullOrWhiteSpace(loai) && loai != "Tất cả")
                query = query.Where(x => x.Loai == loai);

            if (!string.IsNullOrWhiteSpace(donViTinh) && donViTinh != "Tất cả")
                query = query.Where(x => x.DonViTinh == donViTinh);

            return query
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

        public List<string> LayDanhSachLoaiNguyenLieu()
        {
            ResetDataContext();

            return db.NguyenLieus
                .Where(x => x.Loai != null && x.Loai != "")
                .Select(x => x.Loai)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }

        public List<string> LayDanhSachDonViTinh()
        {
            ResetDataContext();

            return db.NguyenLieus
                .Where(x => x.DonViTinh != null && x.DonViTinh != "")
                .Select(x => x.DonViTinh)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }

        public bool ThemNguyenLieu(ET_NguyenLieu et)
        {
            ResetDataContext();

            db.NguyenLieus.InsertOnSubmit(new NguyenLieu
            {
                TenNguyenLieu = et.TenNguyenLieu,
                DonViTinh = et.DonViTinh,
                Loai = et.Loai,
                GhiChu = et.GhiChu
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaNguyenLieu(ET_NguyenLieu et)
        {
            ResetDataContext();

            NguyenLieu item = db.NguyenLieus.FirstOrDefault(x => x.MaNguyenLieu == et.MaNguyenLieu);
            if (item == null)
                return false;

            item.TenNguyenLieu = et.TenNguyenLieu;
            item.DonViTinh = et.DonViTinh;
            item.Loai = et.Loai;
            item.GhiChu = et.GhiChu;
            db.SubmitChanges();
            return true;
        }

        public bool XoaNguyenLieu(int maNguyenLieu)
        {
            ResetDataContext();

            NguyenLieu item = db.NguyenLieus.FirstOrDefault(x => x.MaNguyenLieu == maNguyenLieu);
            if (item == null)
                return false;

            db.NguyenLieus.DeleteOnSubmit(item);
            db.SubmitChanges();
            return true;
        }

        public bool TrungTenNguyenLieu(string tenNguyenLieu, int maNguyenLieuBoQua)
        {
            ResetDataContext();

            return db.NguyenLieus.Any(x => x.TenNguyenLieu == tenNguyenLieu && x.MaNguyenLieu != maNguyenLieuBoQua);
        }

        public bool NguyenLieuDangDuocDung(int maNguyenLieu)
        {
            ResetDataContext();

            return db.ChiTietPhieuXuats.Any(x => x.MaNguyenLieu == maNguyenLieu)
                || db.ChiTietYeuCaus.Any(x => x.MaNguyenLieu == maNguyenLieu)
                || db.DinhMucNguyenLieus.Any(x => x.MaNguyenLieu == maNguyenLieu)
                || db.KhoChiNhanhs.Any(x => x.MaNguyenLieu == maNguyenLieu)
                || db.TonKhoTongs.Any(x => x.MaNguyenLieu == maNguyenLieu);
        }

        public List<ET_KhoTong> LayDanhSachKhoTong()
        {
            ResetDataContext();

            return db.KhoTongs
                .OrderBy(x => x.TenKho)
                .Select(x => new ET_KhoTong
                {
                    MaKhoTong = x.MaKhoTong,
                    TenKho = x.TenKho,
                    DiaChi = x.DiaChi
                })
                .ToList();
        }

        public List<ET_KhoTong> TimKiemKhoTong(string tuKhoa)
        {
            ResetDataContext();

            var query = db.KhoTongs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(x => x.TenKho.Contains(tuKhoa)
                    || x.DiaChi.Contains(tuKhoa));
            }

            return query
                .OrderBy(x => x.TenKho)
                .Select(x => new ET_KhoTong
                {
                    MaKhoTong = x.MaKhoTong,
                    TenKho = x.TenKho,
                    DiaChi = x.DiaChi
                })
                .ToList();
        }

        public bool ThemKhoTong(ET_KhoTong et)
        {
            ResetDataContext();

            db.KhoTongs.InsertOnSubmit(new KhoTong
            {
                TenKho = et.TenKho,
                DiaChi = et.DiaChi
            });
            db.SubmitChanges();
            return true;
        }

        public bool SuaKhoTong(ET_KhoTong et)
        {
            ResetDataContext();

            KhoTong item = db.KhoTongs.FirstOrDefault(x => x.MaKhoTong == et.MaKhoTong);
            if (item == null)
                return false;

            item.TenKho = et.TenKho;
            item.DiaChi = et.DiaChi;
            db.SubmitChanges();
            return true;
        }

        public bool XoaKhoTong(int maKhoTong)
        {
            ResetDataContext();

            KhoTong item = db.KhoTongs.FirstOrDefault(x => x.MaKhoTong == maKhoTong);
            if (item == null)
                return false;

            db.KhoTongs.DeleteOnSubmit(item);
            db.SubmitChanges();
            return true;
        }

        public bool TrungTenKhoTong(string tenKho, int maKhoTongBoQua)
        {
            ResetDataContext();

            return db.KhoTongs.Any(x => x.TenKho == tenKho && x.MaKhoTong != maKhoTongBoQua);
        }

        public bool KhoTongDangDuocDung(int maKhoTong)
        {
            ResetDataContext();

            return db.TonKhoTongs.Any(x => x.MaKhoTong == maKhoTong);
        }

        public List<ET_ComboNhanVien> LayDanhSachNhanVienNhapKho()
        {
            ResetDataContext();

            return db.NhanViens
                .Where(x => x.TrangThai == null || x.TrangThai == true)
                .OrderBy(x => x.TenNhanVien)
                .Select(x => new ET_ComboNhanVien
                {
                    MaNhanVien = x.MaNhanVien,
                    TenNhanVien = x.TenNhanVien
                })
                .ToList();
        }

        public List<ET_ComboChiNhanh> LayDanhSachChiNhanhYeuCau()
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

        public List<ET_TonKhoTong> LayDanhSachTonKhoTong()
        {
            return TimKiemTonKhoTong("", 0, "Tất cả", "Tất cả");
        }

        public List<ET_TonKhoTong> TimKiemTonKhoTong(string tuKhoa, int maKhoTong, string loai, string donViTinh)
        {
            ResetDataContext();

            var query = db.TonKhoTongs.AsQueryable();

            if (maKhoTong > 0)
                query = query.Where(x => x.MaKhoTong == maKhoTong);

            List<ET_TonKhoTong> list = query
                .ToList()
                .Select(x => new ET_TonKhoTong
                {
                    MaKhoTong = x.MaKhoTong,
                    TenKho = x.KhoTong != null ? x.KhoTong.TenKho : "",
                    MaNguyenLieu = x.MaNguyenLieu,
                    TenNguyenLieu = x.NguyenLieu != null ? x.NguyenLieu.TenNguyenLieu : "",
                    DonViTinh = x.NguyenLieu != null ? x.NguyenLieu.DonViTinh : "",
                    Loai = x.NguyenLieu != null ? x.NguyenLieu.Loai : "",
                    SoLuongTon = x.SoLuongTon.GetValueOrDefault()
                })
                .ToList();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                list = list
                    .Where(x => (x.TenKho ?? "").Contains(tuKhoa)
                        || (x.TenNguyenLieu ?? "").Contains(tuKhoa)
                        || (x.Loai ?? "").Contains(tuKhoa)
                        || (x.DonViTinh ?? "").Contains(tuKhoa))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(loai) && loai != "Tất cả")
                list = list.Where(x => x.Loai == loai).ToList();

            if (!string.IsNullOrWhiteSpace(donViTinh) && donViTinh != "Tất cả")
                list = list.Where(x => x.DonViTinh == donViTinh).ToList();

            return list
                .OrderBy(x => x.TenKho)
                .ThenBy(x => x.TenNguyenLieu)
                .ToList();
        }

        public bool CongTonKhoTong(int maKhoTong, int maNguyenLieu, decimal soLuong)
        {
            ResetDataContext();

            CapNhatTonKhoTongNoiBo(maKhoTong, maNguyenLieu, soLuong);
            db.SubmitChanges();
            return true;
        }

        public List<ET_KhoChiNhanh> LayDanhSachKhoChiNhanh()
        {
            return TimKiemKhoChiNhanh("", 0, "Tất cả", "Tất cả");
        }

        public List<ET_KhoChiNhanh> TimKiemKhoChiNhanh(string tuKhoa, int maChiNhanh, string loai, string donViTinh)
        {
            ResetDataContext();

            var query = db.KhoChiNhanhs.AsQueryable();

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            List<ET_KhoChiNhanh> list = query
                .ToList()
                .Select(x => new ET_KhoChiNhanh
                {
                    MaChiNhanh = x.MaChiNhanh,
                    TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                    MaNguyenLieu = x.MaNguyenLieu,
                    TenNguyenLieu = x.NguyenLieu != null ? x.NguyenLieu.TenNguyenLieu : "",
                    DonViTinh = x.NguyenLieu != null ? x.NguyenLieu.DonViTinh : "",
                    Loai = x.NguyenLieu != null ? x.NguyenLieu.Loai : "",
                    SoLuongTon = x.SoLuongTon.GetValueOrDefault()
                })
                .ToList();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                list = list
                    .Where(x => (x.TenChiNhanh ?? "").Contains(tuKhoa)
                        || (x.TenNguyenLieu ?? "").Contains(tuKhoa)
                        || (x.Loai ?? "").Contains(tuKhoa)
                        || (x.DonViTinh ?? "").Contains(tuKhoa))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(loai) && loai != "Tất cả")
                list = list.Where(x => x.Loai == loai).ToList();

            if (!string.IsNullOrWhiteSpace(donViTinh) && donViTinh != "Tất cả")
                list = list.Where(x => x.DonViTinh == donViTinh).ToList();

            return list
                .OrderBy(x => x.TenChiNhanh)
                .ThenBy(x => x.TenNguyenLieu)
                .ToList();
        }

        public List<ET_PhieuYeuCauNguyenLieu> LayDanhSachPhieuYeuCauNguyenLieu()
        {
            ResetDataContext();

            return db.PhieuYeuCauNguyenLieus
                .OrderByDescending(x => x.NgayYeuCau)
                .ThenByDescending(x => x.MaPhieuYeuCau)
                .ToList()
                .Select(MapPhieuYeuCau)
                .ToList();
        }

        public List<ET_PhieuYeuCauNguyenLieu> TimKiemPhieuYeuCauNguyenLieu(string tuKhoa, int maChiNhanh, string trangThai)
        {
            ResetDataContext();

            var query = db.PhieuYeuCauNguyenLieus.AsQueryable();

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
                query = query.Where(x => x.TrangThai == trangThai);

            List<ET_PhieuYeuCauNguyenLieu> list = query
                .OrderByDescending(x => x.NgayYeuCau)
                .ThenByDescending(x => x.MaPhieuYeuCau)
                .ToList()
                .Select(MapPhieuYeuCau)
                .ToList();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return list;

            tuKhoa = tuKhoa.Trim();
            return list
                .Where(x => x.MaPhieuYeuCau.ToString().Contains(tuKhoa)
                    || (x.TenChiNhanh ?? "").Contains(tuKhoa)
                    || (x.TrangThai ?? "").Contains(tuKhoa))
                .ToList();
        }

        public List<ET_ChiTietYeuCauNguyenLieu> LayChiTietPhieuYeuCauNguyenLieu(int maPhieuYeuCau)
        {
            ResetDataContext();

            return db.ChiTietYeuCaus
                .Where(x => x.MaPhieuYeuCau == maPhieuYeuCau)
                .ToList()
                .Select(x => new ET_ChiTietYeuCauNguyenLieu
                {
                    MaPhieuYeuCau = x.MaPhieuYeuCau,
                    MaNguyenLieu = x.MaNguyenLieu,
                    TenNguyenLieu = x.NguyenLieu != null ? x.NguyenLieu.TenNguyenLieu : "",
                    DonViTinh = x.NguyenLieu != null ? x.NguyenLieu.DonViTinh : "",
                    SoLuongYeuCau = x.SoLuongYeuCau
                })
                .ToList();
        }

        public int ThemPhieuYeuCauNguyenLieu(ET_PhieuYeuCauNguyenLieu et)
        {
            ResetDataContext();

            PhieuYeuCauNguyenLieu phieu = new PhieuYeuCauNguyenLieu
            {
                MaChiNhanh = et.MaChiNhanh,
                NgayYeuCau = et.NgayYeuCau,
                TrangThai = "Chờ xử lý"
            };

            db.PhieuYeuCauNguyenLieus.InsertOnSubmit(phieu);
            db.SubmitChanges();

            foreach (ET_ChiTietYeuCauNguyenLieu detail in et.ChiTiet)
            {
                db.ChiTietYeuCaus.InsertOnSubmit(new ChiTietYeuCau
                {
                    MaPhieuYeuCau = phieu.MaPhieuYeuCau,
                    MaNguyenLieu = detail.MaNguyenLieu,
                    SoLuongYeuCau = detail.SoLuongYeuCau
                });
            }

            db.SubmitChanges();
            return phieu.MaPhieuYeuCau;
        }

        public bool HuyPhieuYeuCauNguyenLieu(int maPhieuYeuCau)
        {
            ResetDataContext();

            PhieuYeuCauNguyenLieu phieu = db.PhieuYeuCauNguyenLieus.FirstOrDefault(x => x.MaPhieuYeuCau == maPhieuYeuCau);
            if (phieu == null || phieu.TrangThai != "Chờ xử lý")
                return false;

            phieu.TrangThai = "Hủy";
            db.SubmitChanges();
            return true;
        }

        public List<ET_PhieuXuatKho> LayDanhSachPhieuXuatKho()
        {
            return TimKiemPhieuXuatKho("", 0, null, null);
        }

        public List<ET_PhieuXuatKho> TimKiemPhieuXuatKho(string tuKhoa, int maChiNhanh, DateTime? tuNgay, DateTime? denNgay)
        {
            ResetDataContext();

            var query = db.PhieuXuats.AsQueryable();

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            if (tuNgay.HasValue)
                query = query.Where(x => x.NgayXuat >= tuNgay.Value.Date);

            if (denNgay.HasValue)
                query = query.Where(x => x.NgayXuat < denNgay.Value.Date.AddDays(1));

            List<ET_PhieuXuatKho> list = query
                .OrderByDescending(x => x.NgayXuat)
                .ThenByDescending(x => x.MaPhieuXuat)
                .ToList()
                .Select(MapPhieuXuat)
                .ToList();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return list;

            tuKhoa = tuKhoa.Trim();
            return list
                .Where(x => x.MaPhieuXuat.ToString().Contains(tuKhoa)
                    || x.MaPhieuYeuCau.ToString().Contains(tuKhoa)
                    || (x.TenChiNhanh ?? "").Contains(tuKhoa)
                    || (x.TenKho ?? "").Contains(tuKhoa)
                    || (x.TenNhanVien ?? "").Contains(tuKhoa))
                .ToList();
        }

        public List<ET_ChiTietPhieuXuatKho> LayChiTietPhieuXuatKho(int maPhieuXuat)
        {
            ResetDataContext();

            return db.ChiTietPhieuXuats
                .Where(x => x.MaPhieuXuat == maPhieuXuat)
                .ToList()
                .Select(x => new ET_ChiTietPhieuXuatKho
                {
                    MaPhieuXuat = x.MaPhieuXuat,
                    MaNguyenLieu = x.MaNguyenLieu,
                    TenNguyenLieu = x.NguyenLieu != null ? x.NguyenLieu.TenNguyenLieu : "",
                    DonViTinh = x.NguyenLieu != null ? x.NguyenLieu.DonViTinh : "",
                    SoLuong = x.SoLuong
                })
                .ToList();
        }

        public int TaoPhieuXuatKhoTuYeuCau(int maPhieuYeuCau, int maKhoTong, int maNhanVien)
        {
            ResetDataContext();

            if (db.Connection.State != ConnectionState.Open)
                db.Connection.Open();

            using (DbTransaction transaction = db.Connection.BeginTransaction())
            {
                db.Transaction = transaction;
                try
                {
                    PhieuYeuCauNguyenLieu phieuYeuCau = db.PhieuYeuCauNguyenLieus.FirstOrDefault(x => x.MaPhieuYeuCau == maPhieuYeuCau);
                    if (phieuYeuCau == null || phieuYeuCau.TrangThai != "Chờ xử lý")
                        return 0;

                    List<ChiTietYeuCau> chiTietYeuCau = db.ChiTietYeuCaus
                        .Where(x => x.MaPhieuYeuCau == maPhieuYeuCau)
                        .ToList();

                    foreach (ChiTietYeuCau detail in chiTietYeuCau)
                    {
                        TonKhoTong tonKhoTong = db.TonKhoTongs.FirstOrDefault(x => x.MaKhoTong == maKhoTong && x.MaNguyenLieu == detail.MaNguyenLieu);
                        if (tonKhoTong == null || tonKhoTong.SoLuongTon.GetValueOrDefault() < detail.SoLuongYeuCau)
                            return 0;
                    }

                    DonHang donHangNoiBo = new DonHang
                    {
                        MaChiNhanh = phieuYeuCau.MaChiNhanh.GetValueOrDefault(),
                        MaNhanVien = maNhanVien > 0 ? (int?)maNhanVien : null,
                        NgayLap = DateTime.Now,
                        LoaiDonHang = "EatIn",
                        KenhDatHang = "TaiQuay",
                        GhiChuNhanDien = TaoGhiChuDonHangNoiBo(maPhieuYeuCau, maKhoTong),
                        TongTienGoc = 0,
                        GiamGia = 0,
                        TongThanhToan = 0,
                        TrangThaiDonHang = "HoanThanh",
                        TrangThaiThanhToan = "DaThanhToan",
                        DaDiemThuong = false
                    };

                    db.DonHangs.InsertOnSubmit(donHangNoiBo);
                    db.SubmitChanges();

                    PhieuXuat phieuXuat = new PhieuXuat
                    {
                        MaDonHang = donHangNoiBo.MaDonHang,
                        MaChiNhanh = phieuYeuCau.MaChiNhanh.GetValueOrDefault(),
                        NgayXuat = DateTime.Now,
                        MaNhanVien = maNhanVien > 0 ? (int?)maNhanVien : null
                    };

                    db.PhieuXuats.InsertOnSubmit(phieuXuat);
                    db.SubmitChanges();

                    foreach (ChiTietYeuCau detail in chiTietYeuCau)
                    {
                        db.ChiTietPhieuXuats.InsertOnSubmit(new ChiTietPhieuXuat
                        {
                            MaPhieuXuat = phieuXuat.MaPhieuXuat,
                            MaNguyenLieu = detail.MaNguyenLieu,
                            SoLuong = detail.SoLuongYeuCau
                        });

                        CapNhatTonKhoTongNoiBo(maKhoTong, detail.MaNguyenLieu, -detail.SoLuongYeuCau);
                        CongKhoChiNhanh(phieuYeuCau.MaChiNhanh.GetValueOrDefault(), detail.MaNguyenLieu, detail.SoLuongYeuCau);
                    }

                    phieuYeuCau.TrangThai = "Đã xuất";
                    db.SubmitChanges();
                    transaction.Commit();
                    return phieuXuat.MaPhieuXuat;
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

        public string KiemTraTonKhoTongChoYeuCau(int maPhieuYeuCau, int maKhoTong)
        {
            ResetDataContext();

            PhieuYeuCauNguyenLieu phieuYeuCau = db.PhieuYeuCauNguyenLieus.FirstOrDefault(x => x.MaPhieuYeuCau == maPhieuYeuCau);
            if (phieuYeuCau == null)
                return "Không tìm thấy phiếu yêu cầu";

            foreach (ChiTietYeuCau detail in db.ChiTietYeuCaus.Where(x => x.MaPhieuYeuCau == maPhieuYeuCau).ToList())
            {
                TonKhoTong tonKhoTong = db.TonKhoTongs.FirstOrDefault(x => x.MaKhoTong == maKhoTong && x.MaNguyenLieu == detail.MaNguyenLieu);
                decimal soLuongTon = tonKhoTong != null ? tonKhoTong.SoLuongTon.GetValueOrDefault() : 0;
                if (soLuongTon < detail.SoLuongYeuCau)
                {
                    string tenNguyenLieu = detail.NguyenLieu != null ? detail.NguyenLieu.TenNguyenLieu : "Mã " + detail.MaNguyenLieu;
                    return "Kho tổng không đủ " + tenNguyenLieu + ". Cần " + detail.SoLuongYeuCau.ToString("N2") + ", còn " + soLuongTon.ToString("N2");
                }
            }

            return "";
        }

        private ET_PhieuYeuCauNguyenLieu MapPhieuYeuCau(PhieuYeuCauNguyenLieu x)
        {
            return new ET_PhieuYeuCauNguyenLieu
            {
                MaPhieuYeuCau = x.MaPhieuYeuCau,
                MaChiNhanh = x.MaChiNhanh.GetValueOrDefault(),
                TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                NgayYeuCau = x.NgayYeuCau.GetValueOrDefault(),
                TrangThai = x.TrangThai
            };
        }

        private ET_PhieuXuatKho MapPhieuXuat(PhieuXuat x)
        {
            int maPhieuYeuCau = LayMaPhieuYeuCauTuDonHang(x.DonHang);
            int maKhoTong = LayMaKhoTongTuDonHang(x.DonHang);
            KhoTong khoTong = maKhoTong > 0 ? db.KhoTongs.FirstOrDefault(k => k.MaKhoTong == maKhoTong) : null;

            return new ET_PhieuXuatKho
            {
                MaPhieuXuat = x.MaPhieuXuat,
                MaPhieuYeuCau = maPhieuYeuCau,
                MaDonHang = x.MaDonHang,
                MaChiNhanh = x.MaChiNhanh,
                TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                MaKhoTong = maKhoTong,
                TenKho = khoTong != null ? khoTong.TenKho : "",
                MaNhanVien = x.MaNhanVien.GetValueOrDefault(),
                TenNhanVien = x.NhanVien != null ? x.NhanVien.TenNhanVien : "",
                NgayXuat = x.NgayXuat.GetValueOrDefault()
            };
        }

        private void CapNhatTonKhoTongNoiBo(int maKhoTong, int maNguyenLieu, decimal soLuong)
        {
            TonKhoTong ton = db.TonKhoTongs.FirstOrDefault(x => x.MaKhoTong == maKhoTong && x.MaNguyenLieu == maNguyenLieu);
            if (ton == null)
            {
                if (soLuong <= 0)
                    return;

                db.TonKhoTongs.InsertOnSubmit(new TonKhoTong
                {
                    MaKhoTong = maKhoTong,
                    MaNguyenLieu = maNguyenLieu,
                    SoLuongTon = soLuong
                });
                return;
            }

            ton.SoLuongTon = ton.SoLuongTon.GetValueOrDefault() + soLuong;
            if (ton.SoLuongTon.GetValueOrDefault() <= 0)
                db.TonKhoTongs.DeleteOnSubmit(ton);
        }

        private void CongKhoChiNhanh(int maChiNhanh, int maNguyenLieu, decimal soLuong)
        {
            KhoChiNhanh ton = db.KhoChiNhanhs.FirstOrDefault(x => x.MaChiNhanh == maChiNhanh && x.MaNguyenLieu == maNguyenLieu);
            if (ton == null)
            {
                if (soLuong <= 0)
                    return;

                db.KhoChiNhanhs.InsertOnSubmit(new KhoChiNhanh
                {
                    MaChiNhanh = maChiNhanh,
                    MaNguyenLieu = maNguyenLieu,
                    SoLuongTon = soLuong
                });
                return;
            }

            ton.SoLuongTon = ton.SoLuongTon.GetValueOrDefault() + soLuong;
            if (ton.SoLuongTon.GetValueOrDefault() <= 0)
                db.KhoChiNhanhs.DeleteOnSubmit(ton);
        }

        private static string TaoGhiChuDonHangNoiBo(int maPhieuYeuCau, int maKhoTong)
        {
            return "XuatKhoYC:" + maPhieuYeuCau + ";Kho:" + maKhoTong;
        }

        private static int LayMaPhieuYeuCauTuDonHang(DonHang donHang)
        {
            return LaySoTuGhiChu(donHang != null ? donHang.GhiChuNhanDien : "", "XuatKhoYC:");
        }

        private static int LayMaKhoTongTuDonHang(DonHang donHang)
        {
            return LaySoTuGhiChu(donHang != null ? donHang.GhiChuNhanDien : "", "Kho:");
        }

        private static int LaySoTuGhiChu(string ghiChu, string key)
        {
            if (string.IsNullOrWhiteSpace(ghiChu))
                return 0;

            int start = ghiChu.IndexOf(key);
            if (start < 0)
                return 0;

            start += key.Length;
            int end = ghiChu.IndexOf(';', start);
            string raw = end >= 0 ? ghiChu.Substring(start, end - start) : ghiChu.Substring(start);
            int value;
            return int.TryParse(raw, out value) ? value : 0;
        }
    }
}
