using System;
using System.Collections.Generic;

namespace ET_Jollibee
{
    public class ET_GoiTiecSinhNhat
    {
        public int MaGoi { get; set; }
        public string TenGoi { get; set; }
        public decimal GiaTrenMoiTreEm { get; set; }
        public string MoTa { get; set; }
        public List<ET_ChiTietGoiTiecSinhNhat> ChiTiet { get; set; }

        public ET_GoiTiecSinhNhat()
        {
            ChiTiet = new List<ET_ChiTietGoiTiecSinhNhat>();
        }
    }

    public class ET_ChiTietGoiTiecSinhNhat
    {
        public int MaChiTietGoi { get; set; }
        public int MaGoi { get; set; }
        public string LoaiSanPham { get; set; }
        public int? MaMon { get; set; }
        public string TenMon { get; set; }
        public int? MaCombo { get; set; }
        public string TenCombo { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaGoc { get; set; }

        public int MaSanPham
        {
            get { return MaCombo.HasValue ? MaCombo.Value : MaMon.GetValueOrDefault(); }
            set
            {
                if (LoaiSanPham == "Combo")
                {
                    MaCombo = value > 0 ? (int?)value : null;
                    MaMon = null;
                }
                else
                {
                    MaMon = value > 0 ? (int?)value : null;
                    MaCombo = null;
                }
            }
        }

        public string TenSanPham
        {
            get { return MaCombo.HasValue ? TenCombo : TenMon; }
            set
            {
                if (LoaiSanPham == "Combo" || MaCombo.HasValue)
                    TenCombo = value;
                else
                    TenMon = value;
            }
        }

        public string HienThi
        {
            get { return LoaiSanPham + " - " + TenSanPham + " x" + SoLuong; }
        }
    }

    public class ET_PhieuDatTiecSinhNhat
    {
        public int MaPhieuDatTiec { get; set; }
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }
        public int? MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string DienThoaiKhachHang { get; set; }
        public string TenBe { get; set; }
        public DateTime NgayToChuc { get; set; }
        public string KhungGio { get; set; }
        public int SoLuongTre { get; set; }
        public int? MaGoiTiec { get; set; }
        public string TenGoi { get; set; }
        public decimal GiaTrenMoiTreEm { get; set; }
        public decimal TongTienDuKien { get; set; }
        public bool CoSuDungPhongRieng { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; }

        public string HienThi
        {
            get
            {
                if (MaPhieuDatTiec <= 0)
                    return string.IsNullOrWhiteSpace(TenBe) ? "Chọn phiếu đặt tiệc" : TenBe;

                string ten = string.IsNullOrWhiteSpace(TenBe) ? "Phiếu #" + MaPhieuDatTiec : TenBe;
                return "#" + MaPhieuDatTiec + " - " + ten + " - " + NgayToChuc.ToString("dd/MM/yyyy");
            }
        }
    }
}
