using System;
using System.Collections.Generic;
using System.Linq;

namespace ET_Jollibee
{
    public class ET_DonHang
    {
        public int MaDonHang { get; set; }
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public int? MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string DienThoaiKhachHang { get; set; }
        public int? MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public int? MaCaLam { get; set; }
        public string TenCa { get; set; }
        public int? MaKhuyenMai { get; set; }
        public string TenKhuyenMai { get; set; }
        public int? MaVoucher { get; set; }
        public string CodeVoucher { get; set; }
        public int? MaPhieuDatTiec { get; set; }
        public string TenBeDatTiec { get; set; }
        public int? MaTongDaiVien { get; set; }
        public string TenTongDaiVien { get; set; }
        public DateTime? NgayLap { get; set; }
        public string LoaiDonHang { get; set; }
        public string KenhDatHang { get; set; }
        public string GhiChuNhanDien { get; set; }
        public string SDTGiaoHang { get; set; }
        public string DiaChiGiaoHang { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TongThanhToan { get; set; }
        public string TrangThaiDonHang { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public bool DaDiemThuong { get; set; }
        public List<ET_ChiTietDonHang> ChiTiet { get; set; }
    }

    public class ET_ChiTietDonHang
    {
        public int MaChiTiet { get; set; }
        public int MaDonHang { get; set; }
        public int? MaMon { get; set; }
        public string TenMon { get; set; }
        public int? MaCombo { get; set; }
        public string TenCombo { get; set; }
        public string LoaiSanPham { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
        public List<int> MaTuyChon { get; set; }
        public string TenTuyChonText { get; set; }

        public ET_ChiTietDonHang()
        {
            MaTuyChon = new List<int>();
        }

        public void CapNhatTenSanPham()
        {
            LoaiSanPham = MaCombo.HasValue ? "Combo" : "Món ăn";
            TenSanPham = MaCombo.HasValue ? TenCombo : TenMon;
            if (MaTuyChon == null)
                MaTuyChon = new List<int>();
        }
    }

    public class ET_LuaChonSanPhamDonHang
    {
        public string LoaiSanPham { get; set; }
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public decimal GiaBan { get; set; }
        public bool TrangThai { get; set; }

        public string HienThi
        {
            get { return TenSanPham + " - " + GiaBan.ToString("N0"); }
        }
    }

    public class ET_TuyChonDonHang
    {
        public int MaTuyChon { get; set; }
        public int MaNhom { get; set; }
        public string TenNhom { get; set; }
        public string TenTuyChon { get; set; }
        public decimal GiaBoSung { get; set; }

        public string HienThi
        {
            get { return TenTuyChon + " (" + TenNhom + ") +" + GiaBoSung.ToString("N0"); }
        }
    }

    public class ET_ThanhToan
    {
        public int MaThanhToan { get; set; }
        public int MaDonHang { get; set; }
        public string PhuongThuc { get; set; }
        public decimal SoTien { get; set; }
        public DateTime? ThoiGian { get; set; }
        public string TrangThai { get; set; }
    }

    public class ET_NhuCauNguyenLieuDonHang
    {
        public int MaNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public decimal SoLuongCan { get; set; }
        public decimal SoLuongTon { get; set; }

        public decimal SoLuongThieu
        {
            get { return Math.Max(0, SoLuongCan - SoLuongTon); }
        }

        public string TrangThaiTon
        {
            get { return SoLuongThieu > 0 ? "Thiếu" : "Đủ"; }
        }
    }

    public class ET_HoaDonBanHang
    {
        public int MaDonHang { get; set; }
        public DateTime? NgayLap { get; set; }
        public string TenChiNhanh { get; set; }
        public string TenNhanVien { get; set; }
        public string TenKhachHang { get; set; }
        public string DienThoaiKhachHang { get; set; }
        public string LoaiDonHang { get; set; }
        public string KenhDatHang { get; set; }
        public string GhiChuNhanDien { get; set; }
        public string SDTGiaoHang { get; set; }
        public string DiaChiGiaoHang { get; set; }
        public int? MaPhieuDatTiec { get; set; }
        public string TenBeDatTiec { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TongThanhToan { get; set; }
        public decimal TongDaThanhToan { get; set; }
        public decimal ConLai { get; set; }
        public string TrangThaiDonHang { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public List<ET_ChiTietHoaDonBanHang> ChiTiet { get; set; }
        public List<ET_ThanhToan> ThanhToan { get; set; }

        public ET_HoaDonBanHang()
        {
            ChiTiet = new List<ET_ChiTietHoaDonBanHang>();
            ThanhToan = new List<ET_ThanhToan>();
        }
    }

    public class ET_ChiTietHoaDonBanHang
    {
        public int STT { get; set; }
        public string LoaiSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string TuyChon { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class ET_LichSuThaoTacDonHang
    {
        public int MaLichSu { get; set; }
        public int MaDonHang { get; set; }
        public string LoaiThaoTac { get; set; }
        public string NoiDung { get; set; }
        public int? MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public DateTime? ThoiGian { get; set; }
    }
}
