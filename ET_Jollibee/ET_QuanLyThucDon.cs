namespace ET_Jollibee
{
    public class ET_DanhMucMonAn
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; }
    }

    public class ET_MonAn
    {
        public int MaMon { get; set; }
        public string TenMon { get; set; }
        public int? MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; }
        public decimal GiaBan { get; set; }
        public bool TrangThai { get; set; }

        public string TrangThaiText
        {
            get { return TrangThai ? "Đang bán" : "Ngưng bán"; }
        }
    }

    public class ET_Combo
    {
        public int MaCombo { get; set; }
        public string TenCombo { get; set; }
        public decimal GiaCombo { get; set; }
        public bool TrangThai { get; set; }

        public string TrangThaiText
        {
            get { return TrangThai ? "Đang bán" : "Ngưng bán"; }
        }
    }

    public class ET_ChiTietCombo
    {
        public int MaCombo { get; set; }
        public int MaMon { get; set; }
        public string TenMon { get; set; }
        public int SoLuong { get; set; }
    }

    public class ET_ComboNhomTuyChon
    {
        public int MaCombo { get; set; }
        public int MaNhom { get; set; }
        public string TenNhom { get; set; }
        public bool BatBuoc { get; set; }
        public bool ChonNhieu { get; set; }

        public string BatBuocText
        {
            get { return BatBuoc ? "Bắt buộc" : "Không bắt buộc"; }
        }

        public string ChonNhieuText
        {
            get { return ChonNhieu ? "Chọn nhiều" : "Chọn một"; }
        }
    }

    public class ET_NhomTuyChon
    {
        public int MaNhom { get; set; }
        public string TenNhom { get; set; }
        public bool BatBuoc { get; set; }
        public bool ChonNhieu { get; set; }

        public string BatBuocText
        {
            get { return BatBuoc ? "Bắt buộc" : "Không bắt buộc"; }
        }

        public string ChonNhieuText
        {
            get { return ChonNhieu ? "Chọn nhiều" : "Chọn một"; }
        }
    }

    public class ET_TuyChon
    {
        public int MaTuyChon { get; set; }
        public int MaNhom { get; set; }
        public string TenNhom { get; set; }
        public string TenTuyChon { get; set; }
        public decimal GiaBoSung { get; set; }
    }

    public class ET_DinhMucNguyenLieu
    {
        public int MaDinhMuc { get; set; }
        public int? MaMon { get; set; }
        public string TenMon { get; set; }
        public int? MaCombo { get; set; }
        public string TenCombo { get; set; }
        public int MaNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }
        public decimal SoLuongTieuHao { get; set; }

        public string LoaiDoiTuong
        {
            get { return MaCombo.HasValue ? "Combo" : "Món ăn"; }
        }

        public string TenDoiTuong
        {
            get { return MaCombo.HasValue ? TenCombo : TenMon; }
        }
    }
}
