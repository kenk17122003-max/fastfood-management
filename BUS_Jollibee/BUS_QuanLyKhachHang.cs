using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_QuanLyKhachHang
    {
        private readonly DAL_QuanLyKhachHang dal = new DAL_QuanLyKhachHang();

        public List<ET_HangThanhVien> LayDanhSachHangThanhVien()
        {
            return dal.LayDanhSachHangThanhVien();
        }

        public List<ET_HangThanhVien> TimKiemHangThanhVien(string tuKhoa)
        {
            return dal.TimKiemHangThanhVien(tuKhoa);
        }

        public bool ThemHangThanhVien(ET_HangThanhVien et, out string thongBao)
        {
            if (!KiemTraHangThanhVien(et, out thongBao))
                return false;

            if (dal.TrungTenHang(et.TenHang, 0))
            {
                thongBao = "Tên hạng thành viên đã tồn tại";
                return false;
            }

            if (dal.KhoangDiemBiTrung(et.DiemToiThieu, et.DiemToiDa, 0))
            {
                thongBao = "Khoảng điểm bị trùng với hạng thành viên khác";
                return false;
            }

            bool kq = dal.ThemHangThanhVien(et);
            thongBao = kq ? "Thêm hạng thành viên thành công" : "Thêm hạng thành viên thất bại";
            return kq;
        }

        public bool SuaHangThanhVien(ET_HangThanhVien et, out string thongBao)
        {
            if (et.MaHang <= 0)
            {
                thongBao = "Vui lòng chọn hạng thành viên cần sửa";
                return false;
            }

            if (!KiemTraHangThanhVien(et, out thongBao))
                return false;

            if (dal.TrungTenHang(et.TenHang, et.MaHang))
            {
                thongBao = "Tên hạng thành viên đã tồn tại";
                return false;
            }

            if (dal.KhoangDiemBiTrung(et.DiemToiThieu, et.DiemToiDa, et.MaHang))
            {
                thongBao = "Khoảng điểm bị trùng với hạng thành viên khác";
                return false;
            }

            bool kq = dal.SuaHangThanhVien(et);
            thongBao = kq ? "Sửa hạng thành viên thành công" : "Sửa hạng thành viên thất bại";
            return kq;
        }

        public bool XoaHangThanhVien(int maHang, out string thongBao)
        {
            if (maHang <= 0)
            {
                thongBao = "Vui lòng chọn hạng thành viên cần xóa";
                return false;
            }

            if (dal.HangDangDuocDung(maHang))
            {
                thongBao = "Không thể xóa vì hạng đang có khách hàng";
                return false;
            }

            bool kq = dal.XoaHangThanhVien(maHang);
            thongBao = kq ? "Xóa hạng thành viên thành công" : "Xóa hạng thành viên thất bại";
            return kq;
        }

        public List<ET_KhachHang> LayDanhSachKhachHang()
        {
            return dal.LayDanhSachKhachHang();
        }

        public List<ET_KhachHang> TimKiemKhachHang(string tuKhoa, int maHang)
        {
            return dal.TimKiemKhachHang(tuKhoa, maHang);
        }

        public bool ThemKhachHang(ET_KhachHang et, out string thongBao)
        {
            if (!KiemTraKhachHang(et, out thongBao))
                return false;

            if (dal.TrungDienThoai(et.DienThoai, 0))
            {
                thongBao = "Số điện thoại khách hàng đã tồn tại";
                return false;
            }

            bool kq = dal.ThemKhachHang(et);
            thongBao = kq ? "Thêm khách hàng thành công" : "Thêm khách hàng thất bại";
            return kq;
        }

        public bool SuaKhachHang(ET_KhachHang et, out string thongBao)
        {
            if (et.MaKhachHang <= 0)
            {
                thongBao = "Vui lòng chọn khách hàng cần sửa";
                return false;
            }

            if (!KiemTraKhachHang(et, out thongBao))
                return false;

            if (dal.TrungDienThoai(et.DienThoai, et.MaKhachHang))
            {
                thongBao = "Số điện thoại khách hàng đã tồn tại";
                return false;
            }

            bool kq = dal.SuaKhachHang(et);
            thongBao = kq ? "Sửa khách hàng thành công" : "Sửa khách hàng thất bại";
            return kq;
        }

        public bool XoaKhachHang(int maKhachHang, out string thongBao)
        {
            if (maKhachHang <= 0)
            {
                thongBao = "Vui lòng chọn khách hàng cần xóa";
                return false;
            }

            if (dal.KhachHangDangDuocDung(maKhachHang))
            {
                thongBao = "Không thể xóa vì khách hàng đã phát sinh đơn hàng, voucher, điểm hoặc đặt tiệc";
                return false;
            }

            bool kq = dal.XoaKhachHang(maKhachHang);
            thongBao = kq ? "Xóa khách hàng thành công" : "Xóa khách hàng thất bại";
            return kq;
        }

        public List<ET_LichSuDiemThanhVien> LayLichSuDiem(int? maKhachHang)
        {
            return dal.LayLichSuDiem(maKhachHang);
        }

        private bool KiemTraHangThanhVien(ET_HangThanhVien et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenHang))
            {
                thongBao = "Tên hạng không được rỗng";
                return false;
            }

            if (et.DiemToiThieu < 0)
            {
                thongBao = "Điểm tối thiểu không được âm";
                return false;
            }

            if (et.DiemToiDa.HasValue && et.DiemToiDa.Value < et.DiemToiThieu)
            {
                thongBao = "Điểm tối đa phải lớn hơn hoặc bằng điểm tối thiểu";
                return false;
            }

            if (et.HeSoTichDiem <= 0)
            {
                thongBao = "Hệ số tích điểm phải lớn hơn 0";
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool KiemTraKhachHang(ET_KhachHang et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenKhachHang))
            {
                thongBao = "Tên khách hàng không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.DienThoai))
            {
                thongBao = "Số điện thoại không được rỗng";
                return false;
            }

            string phone = et.DienThoai.Trim();
            if (phone.Length > 15 || !Regex.IsMatch(phone, @"^[0-9+\-\s]+$"))
            {
                thongBao = "Số điện thoại không hợp lệ";
                return false;
            }

            if (et.DiemTichLuy < 0)
            {
                thongBao = "Điểm tích lũy không được âm";
                return false;
            }

            thongBao = "";
            return true;
        }
    }
}
