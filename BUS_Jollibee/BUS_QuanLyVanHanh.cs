using System;
using System.Collections.Generic;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_QuanLyVanHanh
    {
        private readonly DAL_QuanLyVanHanh dal = new DAL_QuanLyVanHanh();

        public List<ET_ComboChiNhanh> LayDanhSachChiNhanh()
        {
            return dal.LayDanhSachChiNhanh();
        }

        public List<ET_ComboNhanVien> LayNhanVienTheoChiNhanh(int maChiNhanh)
        {
            return dal.LayNhanVienTheoChiNhanh(maChiNhanh);
        }

        public List<ET_CaLam> TimKiemCaLam(string tuKhoa, int maChiNhanh, string loaiCa)
        {
            return dal.TimKiemCaLam(tuKhoa, maChiNhanh, loaiCa);
        }

        public bool ThemCaLam(ET_CaLam et, out string thongBao)
        {
            if (!KiemTraCaLam(et, out thongBao))
                return false;

            if (dal.TrungCaLam(et.TenCa, et.MaChiNhanh, 0))
            {
                thongBao = "Tên ca làm đã tồn tại trong chi nhánh này";
                return false;
            }

            bool kq = dal.ThemCaLam(et);
            thongBao = kq ? "Thêm ca làm thành công" : "Thêm ca làm thất bại";
            return kq;
        }

        public bool SuaCaLam(ET_CaLam et, out string thongBao)
        {
            if (et.MaCaLam <= 0)
            {
                thongBao = "Vui lòng chọn ca làm cần sửa";
                return false;
            }

            if (!KiemTraCaLam(et, out thongBao))
                return false;

            if (dal.TrungCaLam(et.TenCa, et.MaChiNhanh, et.MaCaLam))
            {
                thongBao = "Tên ca làm đã tồn tại trong chi nhánh này";
                return false;
            }

            bool kq = dal.SuaCaLam(et);
            thongBao = kq ? "Sửa ca làm thành công" : "Sửa ca làm thất bại";
            return kq;
        }

        public bool XoaCaLam(int maCaLam, out string thongBao)
        {
            if (maCaLam <= 0)
            {
                thongBao = "Vui lòng chọn ca làm cần xóa";
                return false;
            }

            if (dal.CaLamDangDuocDung(maCaLam))
            {
                thongBao = "Không thể xóa vì ca làm đã được phân công hoặc gắn với đơn hàng";
                return false;
            }

            bool kq = dal.XoaCaLam(maCaLam);
            thongBao = kq ? "Xóa ca làm thành công" : "Xóa ca làm thất bại";
            return kq;
        }

        public List<ET_PhanCongCa> TimKiemPhanCong(string tuKhoa, int maChiNhanh, int maCaLam, string trangThai, DateTime? ngayLam)
        {
            return dal.TimKiemPhanCong(tuKhoa, maChiNhanh, maCaLam, trangThai, ngayLam);
        }

        public bool ThemPhanCong(ET_PhanCongCa et, out string thongBao)
        {
            if (!KiemTraPhanCong(et, out thongBao))
                return false;

            if (dal.TrungPhanCong(et.MaNhanVien, et.MaCaLam, et.NgayLamViec, 0))
            {
                thongBao = "Nhân viên đã được phân công ca này trong ngày đã chọn";
                return false;
            }

            bool kq = dal.ThemPhanCong(et);
            thongBao = kq ? "Thêm phân công thành công" : "Thêm phân công thất bại";
            return kq;
        }

        public bool SuaPhanCong(ET_PhanCongCa et, out string thongBao)
        {
            if (et.MaPhanCong <= 0)
            {
                thongBao = "Vui lòng chọn phân công cần sửa";
                return false;
            }

            if (!KiemTraPhanCong(et, out thongBao))
                return false;

            if (dal.TrungPhanCong(et.MaNhanVien, et.MaCaLam, et.NgayLamViec, et.MaPhanCong))
            {
                thongBao = "Nhân viên đã được phân công ca này trong ngày đã chọn";
                return false;
            }

            bool kq = dal.SuaPhanCong(et);
            thongBao = kq ? "Sửa phân công thành công" : "Sửa phân công thất bại";
            return kq;
        }

        public bool XoaPhanCong(int maPhanCong, out string thongBao)
        {
            if (maPhanCong <= 0)
            {
                thongBao = "Vui lòng chọn phân công cần xóa";
                return false;
            }

            bool kq = dal.XoaPhanCong(maPhanCong);
            thongBao = kq ? "Xóa phân công thành công" : "Xóa phân công thất bại";
            return kq;
        }

        public List<ET_ChiPhiVanHanh> TimKiemChiPhi(int maChiNhanh, int thang, int nam, string tuKhoa)
        {
            return dal.TimKiemChiPhi(maChiNhanh, thang, nam, tuKhoa);
        }

        public bool ThemChiPhi(ET_ChiPhiVanHanh et, out string thongBao)
        {
            if (!KiemTraChiPhi(et, out thongBao))
                return false;

            if (dal.TrungChiPhiThang(et.MaChiNhanh, et.Thang, et.Nam, 0))
            {
                thongBao = "Chi nhánh này đã có chi phí vận hành cho tháng/năm đã chọn";
                return false;
            }

            bool kq = dal.ThemChiPhi(et);
            thongBao = kq ? "Thêm chi phí vận hành thành công" : "Thêm chi phí vận hành thất bại";
            return kq;
        }

        public bool SuaChiPhi(ET_ChiPhiVanHanh et, out string thongBao)
        {
            if (et.MaChiPhi <= 0)
            {
                thongBao = "Vui lòng chọn chi phí cần sửa";
                return false;
            }

            if (!KiemTraChiPhi(et, out thongBao))
                return false;

            if (dal.TrungChiPhiThang(et.MaChiNhanh, et.Thang, et.Nam, et.MaChiPhi))
            {
                thongBao = "Chi nhánh này đã có chi phí vận hành cho tháng/năm đã chọn";
                return false;
            }

            bool kq = dal.SuaChiPhi(et);
            thongBao = kq ? "Sửa chi phí vận hành thành công" : "Sửa chi phí vận hành thất bại";
            return kq;
        }

        public bool XoaChiPhi(int maChiPhi, out string thongBao)
        {
            if (maChiPhi <= 0)
            {
                thongBao = "Vui lòng chọn chi phí cần xóa";
                return false;
            }

            bool kq = dal.XoaChiPhi(maChiPhi);
            thongBao = kq ? "Xóa chi phí vận hành thành công" : "Xóa chi phí vận hành thất bại";
            return kq;
        }

        private bool KiemTraCaLam(ET_CaLam et, out string thongBao)
        {
            if (et.MaChiNhanh <= 0)
            {
                thongBao = "Vui lòng chọn chi nhánh";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.TenCa))
            {
                thongBao = "Tên ca không được rỗng";
                return false;
            }

            if (et.GioBatDau == et.GioKetThuc)
            {
                thongBao = "Giờ bắt đầu và kết thúc không được trùng nhau";
                return false;
            }

            if (et.LoaiCa != "FullTime" && et.LoaiCa != "PartTime")
            {
                thongBao = "Loại ca chỉ được là FullTime hoặc PartTime";
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool KiemTraPhanCong(ET_PhanCongCa et, out string thongBao)
        {
            if (et.MaNhanVien <= 0)
            {
                thongBao = "Vui lòng chọn nhân viên";
                return false;
            }

            if (et.MaCaLam <= 0)
            {
                thongBao = "Vui lòng chọn ca làm";
                return false;
            }

            if (!TrangThaiPhanCongHopLe(et.TrangThai))
            {
                thongBao = "Trạng thái phân công không hợp lệ";
                return false;
            }

            if (et.GioVaoThuc.HasValue && et.GioRaThuc.HasValue && et.GioRaThuc.Value <= et.GioVaoThuc.Value)
            {
                thongBao = "Giờ ra thực tế phải sau giờ vào thực tế";
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool KiemTraChiPhi(ET_ChiPhiVanHanh et, out string thongBao)
        {
            if (et.MaChiNhanh <= 0)
            {
                thongBao = "Vui lòng chọn chi nhánh";
                return false;
            }

            if (et.Thang < 1 || et.Thang > 12)
            {
                thongBao = "Tháng phải từ 1 đến 12";
                return false;
            }

            if (et.Nam < 2000 || et.Nam > 2100)
            {
                thongBao = "Năm không hợp lệ";
                return false;
            }

            if (et.TienDien < 0 || et.TienNuoc < 0 || et.TienMatBang < 0
                || et.PhiBaoTriMayLanh < 0 || et.PhiBaoTriBep < 0
                || et.PhiLocGioDau < 0 || et.ChiPhiKhac < 0)
            {
                thongBao = "Các khoản chi phí không được âm";
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool TrangThaiPhanCongHopLe(string trangThai)
        {
            return trangThai == "Đã phân công"
                || trangThai == "Đã vào ca"
                || trangThai == "Hoàn thành"
                || trangThai == "Vắng"
                || trangThai == "Hủy";
        }
    }
}
