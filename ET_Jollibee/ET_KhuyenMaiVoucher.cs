using System;

namespace ET_Jollibee
{
    public class ET_KhuyenMai
    {
        public int MaKhuyenMai { get; set; }
        public string TenKhuyenMai { get; set; }
        public string Loai { get; set; }
        public decimal GiaTri { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public bool ConHieuLuc
        {
            get
            {
                DateTime now = DateTime.Now;
                return NgayBatDau <= now && NgayKetThuc >= now;
            }
        }

        public string TrangThai
        {
            get
            {
                return ConHieuLuc ? "Đang chạy" : "Hết hạn";
            }
        }
    }

    public class ET_Voucher
    {
        public int MaVoucher { get; set; }
        public string Code { get; set; }
        public int MaKhuyenMai { get; set; }
        public string TenKhuyenMai { get; set; }

        public int? MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string DienThoaiKhachHang { get; set; }

        public int SoLanDungToiDa { get; set; }
        public int SoLanDaDung { get; set; }
        public DateTime NgayHetHan { get; set; }

        public bool HopLe
        {
            get
            {
                return NgayHetHan >= DateTime.Now &&
                       SoLanDaDung < SoLanDungToiDa;
            }
        }

        public string TrangThai
        {
            get
            {
                return HopLe ? "Hợp lệ" : "Vô hiệu";
            }
        }
    }

    public class ET_LichSuVoucher
    {
        public int MaLichSu { get; set; }
        public int MaVoucher { get; set; }
        public string CodeVoucher { get; set; }
        public string TenKhuyenMai { get; set; }
        public int MaDonHang { get; set; }
        public DateTime ThoiGian { get; set; }
    }

    public class ET_KhachHangShort
    {
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string DienThoai { get; set; }
    }

    public class ET_ThongKeKhuyenMaiVoucher
    {
        public int TongKhuyenMai { get; set; }
        public int KhuyenMaiDangChay { get; set; }
        public int TongVoucher { get; set; }
        public int VoucherConHan { get; set; }
    }
}