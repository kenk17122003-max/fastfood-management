using DAL_Jollibee;
using ET_Jollibee;
using System;
using System.Security.Cryptography;
using System.Text;

namespace BUS_Jollibee
{
    public class BUS_PhanQuyen
    {
        private readonly DAL_PhanQuyen dal = new DAL_PhanQuyen();

        public ET_NguoiDungDangNhap DangNhap(string tenDangNhap, string matKhau, out string thongBao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    thongBao = "Vui lòng nhập tên đăng nhập";
                    return null;
                }

                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    thongBao = "Vui lòng nhập mật khẩu";
                    return null;
                }

                string hash = HashMatKhau(matKhau);
                ET_NguoiDungDangNhap nguoiDung = dal.DangNhap(tenDangNhap.Trim(), hash);

                if (nguoiDung == null)
                {
                    thongBao = "Tên đăng nhập hoặc mật khẩu không đúng, hoặc nhân viên đã ngưng hoạt động";
                    return null;
                }

                thongBao = "Đăng nhập thành công";
                return nguoiDung;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - DangNhap: " + ex.Message, ex);
            }
        }

        public ET_NguoiDungDangNhap LayNguoiDungTheoTenDangNhap(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                return null;

            return dal.LayNguoiDungTheoTenDangNhap(tenDangNhap.Trim());
        }

        public ET_NguoiDungDangNhap LayNguoiDungTestMacDinh()
        {
            return dal.LayNguoiDungTestMacDinh();
        }

        public bool DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi, string xacNhanMatKhau, out string thongBao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    thongBao = "Không xác định được tài khoản hiện tại";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(matKhauCu))
                {
                    thongBao = "Vui lòng nhập mật khẩu hiện tại";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(matKhauMoi))
                {
                    thongBao = "Mật khẩu mới không được rỗng";
                    return false;
                }

                if (matKhauMoi.Length < 6)
                {
                    thongBao = "Mật khẩu mới phải từ 6 ký tự trở lên";
                    return false;
                }

                if (matKhauMoi != xacNhanMatKhau)
                {
                    thongBao = "Xác nhận mật khẩu mới không khớp";
                    return false;
                }

                if (matKhauCu == matKhauMoi)
                {
                    thongBao = "Mật khẩu mới phải khác mật khẩu hiện tại";
                    return false;
                }

                bool kq = dal.DoiMatKhau(tenDangNhap.Trim(), HashMatKhau(matKhauCu), HashMatKhau(matKhauMoi));
                thongBao = kq ? "Đổi mật khẩu thành công" : "Mật khẩu hiện tại không đúng";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - DoiMatKhau: " + ex.Message, ex);
            }
        }

        private string HashMatKhau(string matKhau)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(matKhau);
                byte[] hash = sha.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }
    }
}
