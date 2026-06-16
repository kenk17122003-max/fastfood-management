using System;

namespace ET_Jollibee
{
    public class ET_CaLam
    {
        public int MaCaLam { get; set; }
        public string TenCa { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public string LoaiCa { get; set; }
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public string KhungGio
        {
            get { return GioBatDau.ToString(@"hh\:mm") + " - " + GioKetThuc.ToString(@"hh\:mm"); }
        }
    }

    public class ET_PhanCongCa
    {
        public int MaPhanCong { get; set; }
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public int MaCaLam { get; set; }
        public string TenCa { get; set; }
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public DateTime NgayLamViec { get; set; }
        public DateTime? GioVaoThuc { get; set; }
        public DateTime? GioRaThuc { get; set; }
        public string TrangThai { get; set; }
    }

    public class ET_ChiPhiVanHanh
    {
        public int MaChiPhi { get; set; }
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal TienDien { get; set; }
        public decimal TienNuoc { get; set; }
        public decimal TienMatBang { get; set; }
        public decimal PhiBaoTriMayLanh { get; set; }
        public decimal PhiBaoTriBep { get; set; }
        public decimal PhiLocGioDau { get; set; }
        public decimal ChiPhiKhac { get; set; }
        public decimal TongChiPhi { get; set; }
        public string GhiChu { get; set; }
    }
}
