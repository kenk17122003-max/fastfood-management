namespace ET_Jollibee
{
    public class ET_NguoiDungDangNhap
    {
        public string TenDangNhap { get; set; }
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
        public string NhomVaiTro { get; set; }
        public int MaChiNhanh { get; set; }
        public string TenChiNhanh { get; set; }

        public bool LaAdmin
        {
            get { return NhomVaiTro == "Admin"; }
        }

        public bool LaQuanLyChiNhanh
        {
            get { return NhomVaiTro == "QuanLyChiNhanh"; }
        }

        public bool LaNhanVien
        {
            get { return NhomVaiTro == "NhanVien"; }
        }
    }
}
