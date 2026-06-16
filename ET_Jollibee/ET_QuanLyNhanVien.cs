using System;

namespace ET_Jollibee
{
    public class ET_NhanVienAdmin
    {
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }

        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }

        public decimal Luong { get; set; }
        public DateTime NgayVaoLam { get; set; }

        public bool TrangThai { get; set; }
        public string TrangThaiText
        {
            get { return TrangThai ? "Hoạt động" : "Ngưng hoạt động"; }
        }

        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
    }

    public class ET_TaiKhoanAdmin
    {
        public string TenDangNhap { get; set; }

        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }

        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }

        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }

        public bool TrangThaiNhanVien { get; set; }
        public string TrangThaiNhanVienText
        {
            get { return TrangThaiNhanVien ? "Hoạt động" : "Ngưng hoạt động"; }
        }
    }

    public class ET_ComboNhanVien
    {
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
    }
}