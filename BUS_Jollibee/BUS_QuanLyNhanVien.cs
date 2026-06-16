using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_QuanLyNhanVien
    {
        private DAL_QuanLyNhanVien dal = new DAL_QuanLyNhanVien();

        // ================= COMBO =================

        public List<ET_ComboChiNhanh> LayComboChiNhanh()
        {
            return dal.LayComboChiNhanh();
        }

        public List<ET_ComboVaiTro> LayComboVaiTro()
        {
            return dal.LayComboVaiTro();
        }

        public List<ET_ComboNhanVien> LayComboNhanVienChuaCoTaiKhoan()
        {
            return dal.LayComboNhanVienChuaCoTaiKhoan();
        }

        // ================= NHÂN VIÊN =================

        public List<ET_NhanVienAdmin> LayDanhSachNhanVien()
        {
            return dal.LayDanhSachNhanVien();
        }

        public List<ET_NhanVienAdmin> TimKiemNhanVien(string tuKhoa, int? maVaiTro, int? maChiNhanh, string trangThai)
        {
            return dal.TimKiemNhanVien(tuKhoa, maVaiTro, maChiNhanh, trangThai);
        }

        public bool ThemNhanVien(ET_NhanVienAdmin et, out string thongBao)
        {
            try
            {
                if (!KiemTraNhanVien(et, true, out thongBao))
                    return false;

                bool kq = dal.ThemNhanVien(et);
                thongBao = kq ? "Thêm nhân viên thành công" : "Thêm nhân viên thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - ThemNhanVien: " + ex.Message, ex);
            }
        }

        public bool SuaNhanVien(ET_NhanVienAdmin et, out string thongBao)
        {
            try
            {
                if (et.MaNhanVien <= 0)
                {
                    thongBao = "Vui lòng chọn nhân viên cần sửa";
                    return false;
                }

                if (!KiemTraNhanVien(et, false, out thongBao))
                    return false;

                bool kq = dal.SuaNhanVien(et);
                thongBao = kq ? "Sửa nhân viên thành công" : "Sửa nhân viên thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - SuaNhanVien: " + ex.Message, ex);
            }
        }

        public bool NgungHoatDongNhanVien(int maNhanVien, out string thongBao)
        {
            try
            {
                if (maNhanVien <= 0)
                {
                    thongBao = "Vui lòng chọn nhân viên cần ngưng hoạt động";
                    return false;
                }

                bool kq = dal.NgungHoatDongNhanVien(maNhanVien);
                thongBao = kq ? "Đã ngưng hoạt động nhân viên" : "Ngưng hoạt động thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - NgungHoatDongNhanVien: " + ex.Message, ex);
            }
        }

        private bool KiemTraNhanVien(ET_NhanVienAdmin et, bool laThem, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenNhanVien))
            {
                thongBao = "Tên nhân viên không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.DienThoai))
            {
                thongBao = "Điện thoại không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.Email))
            {
                thongBao = "Email không được rỗng";
                return false;
            }

            if (et.MaVaiTro <= 0)
            {
                thongBao = "Vui lòng chọn vai trò";
                return false;
            }

            if (et.MaChiNhanh <= 0)
            {
                thongBao = "Vui lòng chọn chi nhánh";
                return false;
            }

            if (et.Luong < 0)
            {
                thongBao = "Lương không được âm";
                return false;
            }

            if (dal.TrungDienThoai(et.DienThoai, et.MaNhanVien))
            {
                thongBao = "Số điện thoại đã tồn tại";
                return false;
            }

            if (dal.TrungEmail(et.Email, et.MaNhanVien))
            {
                thongBao = "Email đã tồn tại";
                return false;
            }

            thongBao = "";
            return true;
        }

        // ================= TÀI KHOẢN =================

        public List<ET_TaiKhoanAdmin> LayDanhSachTaiKhoan()
        {
            return dal.LayDanhSachTaiKhoan();
        }

        public bool TaoTaiKhoan(string tenDangNhap, string matKhau, string xacNhanMatKhau,
                                int maNhanVien, int maVaiTro, out string thongBao)
        {
            try
            {
                if (!KiemTraTaiKhoan(tenDangNhap, matKhau, xacNhanMatKhau, maNhanVien, maVaiTro, true, out thongBao))
                    return false;

                string hash = HashMatKhau(matKhau);

                bool kq = dal.TaoTaiKhoan(tenDangNhap, hash, maNhanVien, maVaiTro);
                thongBao = kq ? "Tạo tài khoản thành công" : "Tạo tài khoản thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - TaoTaiKhoan: " + ex.Message, ex);
            }
        }

        public bool SuaTaiKhoan(string tenDangNhap, int maVaiTro, out string thongBao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    thongBao = "Vui lòng chọn tài khoản cần sửa";
                    return false;
                }

                if (maVaiTro <= 0)
                {
                    thongBao = "Vui lòng chọn vai trò";
                    return false;
                }

                bool kq = dal.SuaTaiKhoan(tenDangNhap, maVaiTro);
                thongBao = kq ? "Sửa tài khoản thành công" : "Sửa tài khoản thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - SuaTaiKhoan: " + ex.Message, ex);
            }
        }

        public bool DatLaiMatKhau(string tenDangNhap, string matKhau, string xacNhanMatKhau, out string thongBao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    thongBao = "Vui lòng chọn tài khoản cần đặt lại mật khẩu";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    thongBao = "Mật khẩu không được rỗng";
                    return false;
                }

                if (matKhau.Length < 6)
                {
                    thongBao = "Mật khẩu phải từ 6 ký tự trở lên";
                    return false;
                }

                if (matKhau != xacNhanMatKhau)
                {
                    thongBao = "Xác nhận mật khẩu không khớp";
                    return false;
                }

                string hash = HashMatKhau(matKhau);

                bool kq = dal.DatLaiMatKhau(tenDangNhap, hash);
                thongBao = kq ? "Đặt lại mật khẩu thành công" : "Đặt lại mật khẩu thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - DatLaiMatKhau: " + ex.Message, ex);
            }
        }

        public bool XoaTaiKhoan(string tenDangNhap, out string thongBao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    thongBao = "Vui lòng chọn tài khoản cần xóa";
                    return false;
                }

                bool kq = dal.XoaTaiKhoan(tenDangNhap);
                thongBao = kq ? "Xóa tài khoản thành công" : "Xóa tài khoản thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - XoaTaiKhoan: " + ex.Message, ex);
            }
        }

        private bool KiemTraTaiKhoan(string tenDangNhap, string matKhau, string xacNhanMatKhau,
                                     int maNhanVien, int maVaiTro, bool laThem, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                thongBao = "Tên đăng nhập không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                thongBao = "Mật khẩu không được rỗng";
                return false;
            }

            if (matKhau.Length < 6)
            {
                thongBao = "Mật khẩu phải từ 6 ký tự trở lên";
                return false;
            }

            if (matKhau != xacNhanMatKhau)
            {
                thongBao = "Xác nhận mật khẩu không khớp";
                return false;
            }

            if (maNhanVien <= 0)
            {
                thongBao = "Vui lòng chọn nhân viên";
                return false;
            }

            if (maVaiTro <= 0)
            {
                thongBao = "Vui lòng chọn vai trò";
                return false;
            }

            if (laThem && dal.KiemTraTenDangNhapTonTai(tenDangNhap))
            {
                thongBao = "Tên đăng nhập đã tồn tại";
                return false;
            }

            if (laThem && dal.KiemTraNhanVienDaCoTaiKhoan(maNhanVien))
            {
                thongBao = "Nhân viên này đã có tài khoản";
                return false;
            }

            thongBao = "";
            return true;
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
        public List<ET_TaiKhoanAdmin> TimKiemTaiKhoan(string tuKhoa, int? maVaiTro)
        {
            try
            {
                return dal.TimKiemTaiKhoan(tuKhoa, maVaiTro);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - TimKiemTaiKhoan: " + ex.Message, ex);
            }
        }
    }
}