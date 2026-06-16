using System;

namespace ET_Jollibee
{
    public class ET_BaoCaoTongQuan
    {
        public decimal DoanhThu { get; set; }
        public decimal ChiPhiVanHanh { get; set; }
        public int SoDon { get; set; }
        public int SoDonHoanThanh { get; set; }
        public int SoDonHuy { get; set; }
        public decimal LoiNhuanTamTinh
        {
            get { return DoanhThu - ChiPhiVanHanh; }
        }
        public decimal GiaTriDonTrungBinh
        {
            get { return SoDonHoanThanh > 0 ? DoanhThu / SoDonHoanThanh : 0; }
        }
    }

    public class ET_DoanhThuTheoNgay
    {
        public DateTime Ngay { get; set; }
        public int SoDon { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class ET_BaoCaoChiNhanh
    {
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public int XepHang { get; set; }
        public int SoDon { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal ChiPhiVanHanh { get; set; }
        public decimal LoiNhuanTamTinh
        {
            get { return DoanhThu - ChiPhiVanHanh; }
        }
        public decimal ChiTieuDoanhThu { get; set; }
        public decimal TyLeDat
        {
            get { return ChiTieuDoanhThu > 0 ? Math.Round(DoanhThu * 100 / ChiTieuDoanhThu, 2) : 0; }
        }
        public string TrangThaiKPI
        {
            get
            {
                if (ChiTieuDoanhThu <= 0)
                    return "Chưa đặt KPI";

                return TyLeDat >= 100 ? "Đạt" : "Chưa đạt";
            }
        }
        public decimal DoanhThuTrungBinhDon
        {
            get { return SoDon > 0 ? DoanhThu / SoDon : 0; }
        }
    }

    public class ET_ThongKeTrangThaiDonHang
    {
        public string TrangThaiDonHang { get; set; }
        public int SoDon { get; set; }
        public decimal TongThanhToan { get; set; }
    }

    public class ET_TopSanPhamBanChay
    {
        public string LoaiSanPham { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class ET_TonKhoCanhBao
    {
        public string TenChiNhanh { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public string Loai { get; set; }
        public decimal SoLuongTon { get; set; }
        public string MucCanhBao { get; set; }
    }

    public class ET_ChiPhiVanHanhBaoCao
    {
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

    public class ET_NhatKyHeThong
    {
        public DateTime ThoiGian { get; set; }
        public string PhanHe { get; set; }
        public string HanhDong { get; set; }
        public string DoiTuong { get; set; }
        public string NguoiThucHien { get; set; }
        public string ChiNhanh { get; set; }
        public string NoiDung { get; set; }
    }
}
