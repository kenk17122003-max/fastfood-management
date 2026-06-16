using System;
using System.Linq;
using System.Text;
using ET_Jollibee;

namespace DAL_Jollibee
{
    public class DAL_PhanQuyen
    {
        private Jollibee_DataDataContext db = new Jollibee_DataDataContext();

        private void ResetDataContext()
        {
            db = new Jollibee_DataDataContext();
        }

        public ET_NguoiDungDangNhap LayNguoiDungTheoTenDangNhap(string tenDangNhap)
        {
            ResetDataContext();

            TaiKhoan taiKhoan = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == tenDangNhap);
            return taiKhoan == null ? null : MapNguoiDung(taiKhoan);
        }

        public ET_NguoiDungDangNhap DangNhap(string tenDangNhap, string matKhauHash)
        {
            ResetDataContext();

            TaiKhoan taiKhoan = db.TaiKhoans.FirstOrDefault(x =>
                x.TenDangNhap == tenDangNhap &&
                x.MatKhauHash == matKhauHash);

            if (taiKhoan == null)
                return null;

            NhanVien nhanVien = taiKhoan.NhanVien;
            if (nhanVien != null && nhanVien.TrangThai.HasValue && !nhanVien.TrangThai.Value)
                return null;

            return MapNguoiDung(taiKhoan);
        }

        public bool DoiMatKhau(string tenDangNhap, string matKhauCuHash, string matKhauMoiHash)
        {
            ResetDataContext();

            TaiKhoan taiKhoan = db.TaiKhoans.FirstOrDefault(x =>
                x.TenDangNhap == tenDangNhap &&
                x.MatKhauHash == matKhauCuHash);

            if (taiKhoan == null)
                return false;

            taiKhoan.MatKhauHash = matKhauMoiHash;
            db.SubmitChanges();
            return true;
        }

        public ET_NguoiDungDangNhap LayNguoiDungTestMacDinh()
        {
            ResetDataContext();

            TaiKhoan admin = db.TaiKhoans
                .ToList()
                .FirstOrDefault(x => PhanNhomVaiTro(x.VaiTro != null ? x.VaiTro.TenVaiTro : "") == "Admin");

            if (admin != null)
                return MapNguoiDung(admin);

            TaiKhoan first = db.TaiKhoans.FirstOrDefault();
            return first == null ? null : MapNguoiDung(first);
        }

        private ET_NguoiDungDangNhap MapNguoiDung(TaiKhoan taiKhoan)
        {
            NhanVien nhanVien = taiKhoan.NhanVien;
            VaiTro vaiTro = taiKhoan.VaiTro;
            ChiNhanh chiNhanh = nhanVien != null ? nhanVien.ChiNhanh : null;
            string tenVaiTro = vaiTro != null ? vaiTro.TenVaiTro : "";

            return new ET_NguoiDungDangNhap
            {
                TenDangNhap = taiKhoan.TenDangNhap,
                MaNhanVien = nhanVien != null ? nhanVien.MaNhanVien : 0,
                TenNhanVien = nhanVien != null ? nhanVien.TenNhanVien : "",
                MaVaiTro = vaiTro != null ? vaiTro.MaVaiTro : taiKhoan.MaVaiTro,
                TenVaiTro = tenVaiTro,
                NhomVaiTro = PhanNhomVaiTro(tenVaiTro),
                MaChiNhanh = nhanVien != null ? nhanVien.MaChiNhanh : 0,
                TenChiNhanh = chiNhanh != null ? chiNhanh.TenChiNhanh : ""
            };
        }

        private string PhanNhomVaiTro(string tenVaiTro)
        {
            string normalized = RemoveDiacritics(tenVaiTro ?? "").ToLowerInvariant();

            if (normalized.Contains("admin") || normalized.Contains("quan tri"))
                return "Admin";

            if (normalized.Contains("quan ly") || normalized.Contains("manager"))
                return "QuanLyChiNhanh";

            return "NhanVien";
        }

        private string RemoveDiacritics(string text)
        {
            string normalized = text.Normalize(NormalizationForm.FormD);
            StringBuilder builder = new StringBuilder();

            foreach (char ch in normalized)
            {
                System.Globalization.UnicodeCategory category = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch);
                if (category != System.Globalization.UnicodeCategory.NonSpacingMark)
                    builder.Append(ch);
            }

            return builder.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D');
        }
    }
}
