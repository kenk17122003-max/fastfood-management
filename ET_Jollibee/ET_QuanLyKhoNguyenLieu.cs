using System;
using System.Collections.Generic;

namespace ET_Jollibee
{
    public class ET_NguyenLieu
    {
        public int MaNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public string Loai { get; set; }
        public string GhiChu { get; set; }
    }

    public class ET_KhoTong
    {
        public int MaKhoTong { get; set; }
        public string TenKho { get; set; }
        public string DiaChi { get; set; }
    }

    public class ET_TonKhoTong
    {
        public int MaKhoTong { get; set; }
        public string TenKho { get; set; }
        public int MaNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public string Loai { get; set; }
        public decimal SoLuongTon { get; set; }
    }

    public class ET_KhoChiNhanh
    {
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public int MaNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public string Loai { get; set; }
        public decimal SoLuongTon { get; set; }
    }

    public class ET_PhieuYeuCauNguyenLieu
    {
        public int MaPhieuYeuCau { get; set; }
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public DateTime NgayYeuCau { get; set; }
        public string TrangThai { get; set; }
        public List<ET_ChiTietYeuCauNguyenLieu> ChiTiet { get; set; }
    }

    public class ET_ChiTietYeuCauNguyenLieu
    {
        public int MaPhieuYeuCau { get; set; }
        public int MaNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public decimal SoLuongYeuCau { get; set; }
    }

    public class ET_PhieuXuatKho
    {
        public int MaPhieuXuat { get; set; }
        public int MaPhieuYeuCau { get; set; }
        public int MaDonHang { get; set; }
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public int MaKhoTong { get; set; }
        public string TenKho { get; set; }
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public DateTime NgayXuat { get; set; }
        public List<ET_ChiTietPhieuXuatKho> ChiTiet { get; set; }
    }

    public class ET_ChiTietPhieuXuatKho
    {
        public int MaPhieuXuat { get; set; }
        public int MaNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public decimal SoLuong { get; set; }
    }
}
