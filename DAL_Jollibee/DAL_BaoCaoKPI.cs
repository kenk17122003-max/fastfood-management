using System;
using System.Collections.Generic;
using System.Linq;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_BaoCaoKPI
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
                .Where(x => x.TrangThai == null || x.TrangThai == true)
                .OrderBy(x => x.TenChiNhanh)
                .Select(x => new ET_ComboChiNhanh
                {
                    MaChiNhanh = x.MaChiNhanh,
                    TenChiNhanh = x.TenChiNhanh
                })
                .ToList();
        }

        public ET_BaoCaoTongQuan LayTongQuan(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ResetDataContext();
            DateTime from = tuNgay.Date;
            DateTime to = denNgay.Date.AddDays(1);

            var donHang = LocDonHang(from, to, maChiNhanh).ToList();
            var thanhToan = LocThanhToan(from, to, maChiNhanh).ToList();

            return new ET_BaoCaoTongQuan
            {
                DoanhThu = thanhToan.Sum(x => x.SoTien),
                ChiPhiVanHanh = TongChiPhiVanHanh(tuNgay, denNgay, maChiNhanh),
                SoDon = donHang.Count,
                SoDonHoanThanh = donHang.Count(x => x.TrangThaiDonHang == "HoanThanh"),
                SoDonHuy = donHang.Count(x => x.TrangThaiDonHang == "Huy")
            };
        }

        public List<ET_DoanhThuTheoNgay> LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ResetDataContext();
            DateTime from = tuNgay.Date;
            DateTime to = denNgay.Date.AddDays(1);

            List<ThanhToan> thanhToan = LocThanhToan(from, to, maChiNhanh).ToList();
            return thanhToan
                .Where(x => x.ThoiGian.HasValue)
                .GroupBy(x => x.ThoiGian.Value.Date)
                .Select(x => new ET_DoanhThuTheoNgay
                {
                    Ngay = x.Key,
                    SoDon = x.Select(y => y.MaDonHang).Distinct().Count(),
                    DoanhThu = x.Sum(y => y.SoTien)
                })
                .OrderBy(x => x.Ngay)
                .ToList();
        }

        public List<ET_BaoCaoChiNhanh> LayBaoCaoChiNhanh(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ResetDataContext();
            DateTime from = tuNgay.Date;
            DateTime to = denNgay.Date.AddDays(1);
            int thang = tuNgay.Month;
            int nam = tuNgay.Year;

            var thanhToanTheoChiNhanh = LocThanhToan(from, to, maChiNhanh)
                .ToList()
                .GroupBy(x => x.DonHang.MaChiNhanh)
                .ToDictionary(x => x.Key, x => new
                {
                    SoDon = x.Select(y => y.MaDonHang).Distinct().Count(),
                    DoanhThu = x.Sum(y => y.SoTien)
                });

            var chiNhanhQuery = db.ChiNhanhs.AsQueryable();
            if (maChiNhanh > 0)
                chiNhanhQuery = chiNhanhQuery.Where(x => x.MaChiNhanh == maChiNhanh);

            List<ET_BaoCaoChiNhanh> result = chiNhanhQuery
                .OrderBy(x => x.TenChiNhanh)
                .ToList()
                .Select(x =>
                {
                    decimal doanhThu = thanhToanTheoChiNhanh.ContainsKey(x.MaChiNhanh) ? thanhToanTheoChiNhanh[x.MaChiNhanh].DoanhThu : 0;
                    int soDon = thanhToanTheoChiNhanh.ContainsKey(x.MaChiNhanh) ? thanhToanTheoChiNhanh[x.MaChiNhanh].SoDon : 0;
                    KPI_ChiNhanh kpi = db.KPI_ChiNhanhs.FirstOrDefault(k => k.MaChiNhanh == x.MaChiNhanh && k.Thang == thang && k.Nam == nam);
                    decimal chiPhi = TongChiPhiVanHanh(tuNgay, denNgay, x.MaChiNhanh);

                    return new ET_BaoCaoChiNhanh
                    {
                        MaChiNhanh = x.MaChiNhanh,
                        TenChiNhanh = x.TenChiNhanh,
                        SoDon = soDon,
                        DoanhThu = doanhThu,
                        ChiPhiVanHanh = chiPhi,
                        ChiTieuDoanhThu = kpi != null ? kpi.ChiTieuDoanhThu : 0
                    };
                })
                .OrderByDescending(x => x.DoanhThu)
                .ToList();

            int rank = 1;
            foreach (ET_BaoCaoChiNhanh item in result)
            {
                item.XepHang = rank++;
            }

            return result;
        }

        public List<ET_ChiPhiVanHanhBaoCao> LayChiPhiVanHanh(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ResetDataContext();
            DateTime from = tuNgay.Date;
            DateTime to = denNgay.Date;

            return LocChiPhiVanHanh(from, to, maChiNhanh)
                .OrderByDescending(x => x.Nam)
                .ThenByDescending(x => x.Thang)
                .ThenBy(x => x.ChiNhanh.TenChiNhanh)
                .ToList()
                .Select(x => new ET_ChiPhiVanHanhBaoCao
                {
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
                })
                .ToList();
        }

        public List<ET_ThongKeTrangThaiDonHang> LayThongKeTrangThai(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ResetDataContext();
            DateTime from = tuNgay.Date;
            DateTime to = denNgay.Date.AddDays(1);

            return LocDonHang(from, to, maChiNhanh)
                .ToList()
                .GroupBy(x => x.TrangThaiDonHang)
                .Select(x => new ET_ThongKeTrangThaiDonHang
                {
                    TrangThaiDonHang = x.Key,
                    SoDon = x.Count(),
                    TongThanhToan = x.Sum(y => y.TongThanhToan ?? 0)
                })
                .OrderByDescending(x => x.SoDon)
                .ToList();
        }

        public List<ET_TopSanPhamBanChay> LayTopSanPham(DateTime tuNgay, DateTime denNgay, int maChiNhanh, int top)
        {
            ResetDataContext();
            DateTime from = tuNgay.Date;
            DateTime to = denNgay.Date.AddDays(1);
            top = top <= 0 ? 10 : top;

            List<ChiTietDonHang> chiTiet = db.ChiTietDonHangs
                .Where(x => x.DonHang.NgayLap >= from
                    && x.DonHang.NgayLap < to
                    && x.DonHang.TrangThaiDonHang != "Huy"
                    && x.DonHang.TrangThaiThanhToan == "DaThanhToan")
                .Where(x => maChiNhanh <= 0 || x.DonHang.MaChiNhanh == maChiNhanh)
                .ToList();

            return chiTiet
                .GroupBy(x => new
                {
                    LoaiSanPham = x.MaCombo.HasValue ? "Combo" : "Món ăn",
                    TenSanPham = x.MaCombo.HasValue
                        ? (x.Combo != null ? x.Combo.TenCombo : "Combo #" + x.MaCombo.Value)
                        : (x.MonAn != null ? x.MonAn.TenMon : "Món #" + x.MaMon.GetValueOrDefault())
                })
                .Select(x => new ET_TopSanPhamBanChay
                {
                    LoaiSanPham = x.Key.LoaiSanPham,
                    TenSanPham = x.Key.TenSanPham,
                    SoLuongBan = x.Sum(y => y.SoLuong),
                    DoanhThu = x.Sum(y => y.ThanhTien)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .ThenByDescending(x => x.DoanhThu)
                .Take(top)
                .ToList();
        }

        public List<ET_TonKhoCanhBao> LayTonKhoCanhBao(int maChiNhanh, decimal nguongCanhBao)
        {
            ResetDataContext();

            return db.KhoChiNhanhs
                .Where(x => maChiNhanh <= 0 || x.MaChiNhanh == maChiNhanh)
                .Where(x => (x.SoLuongTon ?? 0) <= nguongCanhBao)
                .ToList()
                .Select(x => new ET_TonKhoCanhBao
                {
                    TenChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                    TenNguyenLieu = x.NguyenLieu != null ? x.NguyenLieu.TenNguyenLieu : "",
                    DonViTinh = x.NguyenLieu != null ? x.NguyenLieu.DonViTinh : "",
                    Loai = x.NguyenLieu != null ? x.NguyenLieu.Loai : "",
                    SoLuongTon = x.SoLuongTon ?? 0,
                    MucCanhBao = (x.SoLuongTon ?? 0) <= 0 ? "Hết" : "Thấp"
                })
                .OrderBy(x => x.SoLuongTon)
                .ThenBy(x => x.TenChiNhanh)
                .ThenBy(x => x.TenNguyenLieu)
                .ToList();
        }

        public List<ET_NhatKyHeThong> LayNhatKyHeThong(DateTime tuNgay, DateTime denNgay, int maChiNhanh, string tuKhoa)
        {
            ResetDataContext();
            DateTime from = tuNgay.Date;
            DateTime to = denNgay.Date.AddDays(1);
            string keyword = (tuKhoa ?? "").Trim().ToLowerInvariant();

            List<ET_NhatKyHeThong> result = new List<ET_NhatKyHeThong>();

            result.AddRange(db.DonHangs
                .Where(x => x.NgayLap >= from && x.NgayLap < to)
                .Where(x => maChiNhanh <= 0 || x.MaChiNhanh == maChiNhanh)
                .ToList()
                .Select(x => new ET_NhatKyHeThong
                {
                    ThoiGian = x.NgayLap.GetValueOrDefault(),
                    PhanHe = "Đơn hàng",
                    HanhDong = "Tạo/cập nhật đơn",
                    DoiTuong = "Đơn #" + x.MaDonHang,
                    NguoiThucHien = x.NhanVien != null ? x.NhanVien.TenNhanVien : "",
                    ChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                    NoiDung = "Trạng thái: " + x.TrangThaiDonHang + ", thanh toán: " + x.TrangThaiThanhToan + ", tổng: " + (x.TongThanhToan ?? 0).ToString("N0")
                }));

            result.AddRange(db.ThanhToans
                .Where(x => x.ThoiGian >= from && x.ThoiGian < to)
                .Where(x => maChiNhanh <= 0 || x.DonHang.MaChiNhanh == maChiNhanh)
                .ToList()
                .Select(x => new ET_NhatKyHeThong
                {
                    ThoiGian = x.ThoiGian.GetValueOrDefault(),
                    PhanHe = "Thanh toán",
                    HanhDong = "Ghi nhận thanh toán",
                    DoiTuong = "Thanh toán #" + x.MaThanhToan,
                    NguoiThucHien = x.DonHang != null && x.DonHang.NhanVien != null ? x.DonHang.NhanVien.TenNhanVien : "",
                    ChiNhanh = x.DonHang != null && x.DonHang.ChiNhanh != null ? x.DonHang.ChiNhanh.TenChiNhanh : "",
                    NoiDung = "Đơn #" + x.MaDonHang + ", " + x.PhuongThuc + ", số tiền: " + x.SoTien.ToString("N0") + ", trạng thái: " + x.TrangThai
                }));

            result.AddRange(db.PhieuYeuCauNguyenLieus
                .Where(x => x.NgayYeuCau >= from && x.NgayYeuCau < to)
                .Where(x => maChiNhanh <= 0 || x.MaChiNhanh == maChiNhanh)
                .ToList()
                .Select(x => new ET_NhatKyHeThong
                {
                    ThoiGian = x.NgayYeuCau.GetValueOrDefault(),
                    PhanHe = "Kho chi nhánh",
                    HanhDong = "Yêu cầu nguyên liệu",
                    DoiTuong = "Yêu cầu #" + x.MaPhieuYeuCau,
                    NguoiThucHien = "",
                    ChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                    NoiDung = "Trạng thái: " + x.TrangThai
                }));

            result.AddRange(db.PhieuXuats
                .Where(x => x.NgayXuat >= from && x.NgayXuat < to)
                .Where(x => maChiNhanh <= 0 || x.MaChiNhanh == maChiNhanh)
                .ToList()
                .Select(x => new ET_NhatKyHeThong
                {
                    ThoiGian = x.NgayXuat.GetValueOrDefault(),
                    PhanHe = "Kho tổng",
                    HanhDong = "Xuất kho",
                    DoiTuong = "Phiếu xuất #" + x.MaPhieuXuat,
                    NguoiThucHien = x.NhanVien != null ? x.NhanVien.TenNhanVien : "",
                    ChiNhanh = x.ChiNhanh != null ? x.ChiNhanh.TenChiNhanh : "",
                    NoiDung = "Đơn liên quan #" + x.MaDonHang
                }));

            result.AddRange(db.LichSuDiems
                .Where(x => x.NgayThayDoi >= from && x.NgayThayDoi < to)
                .ToList()
                .Select(x => new ET_NhatKyHeThong
                {
                    ThoiGian = x.NgayThayDoi.GetValueOrDefault(),
                    PhanHe = "Khách hàng",
                    HanhDong = x.LoaiThayDoi,
                    DoiTuong = "Khách hàng #" + x.MaKhachHang,
                    NguoiThucHien = "",
                    ChiNhanh = "",
                    NoiDung = "Điểm thay đổi: " + x.SoDiem + ", trước: " + x.DiemTruoc + ", sau: " + x.DiemSau
                }));

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                result = result
                    .Where(x => ContainsKeyword(x.PhanHe, keyword)
                        || ContainsKeyword(x.HanhDong, keyword)
                        || ContainsKeyword(x.DoiTuong, keyword)
                        || ContainsKeyword(x.NguoiThucHien, keyword)
                        || ContainsKeyword(x.ChiNhanh, keyword)
                        || ContainsKeyword(x.NoiDung, keyword))
                    .ToList();
            }

            return result
                .OrderByDescending(x => x.ThoiGian)
                .ThenBy(x => x.PhanHe)
                .Take(500)
                .ToList();
        }

        private IQueryable<DonHang> LocDonHang(DateTime from, DateTime to, int maChiNhanh)
        {
            var query = db.DonHangs
                .Where(x => x.NgayLap >= from && x.NgayLap < to);

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            return query;
        }

        private bool ContainsKeyword(string value, string keyword)
        {
            return (value ?? "").ToLowerInvariant().Contains(keyword);
        }

        private IQueryable<ThanhToan> LocThanhToan(DateTime from, DateTime to, int maChiNhanh)
        {
            var query = db.ThanhToans
                .Where(x => x.TrangThai == "ThanhCong"
                    && x.ThoiGian >= from
                    && x.ThoiGian < to
                    && x.DonHang.TrangThaiDonHang != "Huy");

            if (maChiNhanh > 0)
                query = query.Where(x => x.DonHang.MaChiNhanh == maChiNhanh);

            return query;
        }

        private decimal TongChiPhiVanHanh(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            DateTime from = tuNgay.Date;
            DateTime to = denNgay.Date;
            return LocChiPhiVanHanh(from, to, maChiNhanh).ToList().Sum(x => x.TongChiPhi.GetValueOrDefault());
        }

        private IQueryable<ChiPhiVanHanh> LocChiPhiVanHanh(DateTime from, DateTime to, int maChiNhanh)
        {
            int startMonth = from.Year * 12 + from.Month;
            int endMonth = to.Year * 12 + to.Month;

            var query = db.ChiPhiVanHanhs
                .Where(x => (x.Nam * 12 + x.Thang) >= startMonth
                    && (x.Nam * 12 + x.Thang) <= endMonth);

            if (maChiNhanh > 0)
                query = query.Where(x => x.MaChiNhanh == maChiNhanh);

            return query;
        }
    }
}
