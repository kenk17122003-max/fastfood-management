using System;

namespace ET_Jollibee
{
    public class ET_ChiNhanh
    {
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }
        public string LoaiMatBang { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }

        public string TrangThaiText
        {
            get
            {
                return TrangThai ? "Hoạt động" : "Ngưng hoạt động";
            }
        }
    }

    public class ET_NhanVienQuanLyChiNhanh
    {
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }

        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }

        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }

        public decimal Luong { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public bool TrangThai { get; set; }

        public string TrangThaiText
        {
            get
            {
                return TrangThai ? "Hoạt động" : "Ngưng hoạt động";
            }
        }
    }

    public class ET_ChiPhiMatBang
    {
        public int MaChiPhi { get; set; }

        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public string LoaiMatBang { get; set; }

        public int Thang { get; set; }
        public int Nam { get; set; }

        public decimal TienMatBang { get; set; }
        public decimal TienDien { get; set; }
        public decimal TienNuoc { get; set; }
        public decimal PhiBaoTriMayLanh { get; set; }
        public decimal PhiBaoTriBep { get; set; }
        public decimal PhiLocGioDau { get; set; }
        public decimal ChiPhiKhac { get; set; }

        public decimal TongChiPhi
        {
            get
            {
                return TienMatBang
                     + TienDien
                     + TienNuoc
                     + PhiBaoTriMayLanh
                     + PhiBaoTriBep
                     + PhiLocGioDau
                     + ChiPhiKhac;
            }
        }

        public string GhiChu { get; set; }
    }

    public class ET_ComboChiNhanh
    {
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
    }

    public class ET_ComboVaiTro
    {
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
    }
}