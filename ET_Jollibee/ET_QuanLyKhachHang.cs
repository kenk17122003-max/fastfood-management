using System;

namespace ET_Jollibee
{
    public class ET_HangThanhVien
    {
        public int MaHang { get; set; }
        public string TenHang { get; set; }
        public int DiemToiThieu { get; set; }
        public int? DiemToiDa { get; set; }
        public decimal HeSoTichDiem { get; set; }
    }

    public class ET_KhachHang
    {
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string DienThoai { get; set; }
        public int DiemTichLuy { get; set; }
        public int? MaHang { get; set; }
        public string TenHang { get; set; }
        public DateTime? NgayDangKy { get; set; }
    }

    public class ET_ComboKhachHang
    {
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string DienThoai { get; set; }

        public string HienThi
        {
            get { return string.IsNullOrWhiteSpace(DienThoai) ? TenKhachHang : TenKhachHang + " - " + DienThoai; }
        }
    }

    public class ET_LichSuDiemThanhVien
    {
        public int MaLichSu { get; set; }
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string DienThoai { get; set; }
        public int? MaDonHang { get; set; }
        public string LoaiThayDoi { get; set; }
        public int SoDiem { get; set; }
        public int DiemTruoc { get; set; }
        public int DiemSau { get; set; }
        public DateTime? NgayThayDoi { get; set; }
    }
}
