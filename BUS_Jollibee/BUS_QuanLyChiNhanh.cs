using System;
using System.Collections.Generic;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_QuanLyChiNhanh
    {
        private DAL_QuanLyChiNhanh dal = new DAL_QuanLyChiNhanh();

        // ================= COMBO =================

        public List<ET_ComboChiNhanh> LayComboChiNhanh()
        {
            try
            {
                return dal.LayComboChiNhanh();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - LayComboChiNhanh: " + ex.Message, ex);
            }
        }

        public List<ET_ComboVaiTro> LayComboVaiTro()
        {
            try
            {
                return dal.LayComboVaiTro();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - LayComboVaiTro: " + ex.Message, ex);
            }
        }

        // ================= TAB 1: CHI NHÁNH =================

        public List<ET_ChiNhanh> LayDanhSachChiNhanh()
        {
            try
            {
                return dal.LayDanhSachChiNhanh();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - LayDanhSachChiNhanh: " + ex.Message, ex);
            }
        }

        public List<ET_ChiNhanh> TimKiemChiNhanh(string tuKhoa, string loaiMatBang, string trangThai)
        {
            try
            {
                return dal.TimKiemChiNhanh(tuKhoa, loaiMatBang, trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - TimKiemChiNhanh: " + ex.Message, ex);
            }
        }

        public bool ThemChiNhanh(ET_ChiNhanh et, out string thongBao)
        {
            try
            {
                if (!KiemTraChiNhanh(et, out thongBao))
                    return false;

                bool kq = dal.ThemChiNhanh(et);
                thongBao = kq ? "Thêm chi nhánh thành công" : "Thêm chi nhánh thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - ThemChiNhanh: " + ex.Message, ex);
            }
        }

        public bool SuaChiNhanh(ET_ChiNhanh et, out string thongBao)
        {
            try
            {
                if (et.MaChiNhanh <= 0)
                {
                    thongBao = "Vui lòng chọn chi nhánh cần sửa";
                    return false;
                }

                if (!KiemTraChiNhanh(et, out thongBao))
                    return false;

                bool kq = dal.SuaChiNhanh(et);
                thongBao = kq ? "Sửa chi nhánh thành công" : "Sửa chi nhánh thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - SuaChiNhanh: " + ex.Message, ex);
            }
        }

        public bool NgungHoatDongChiNhanh(int maChiNhanh, out string thongBao)
        {
            try
            {
                if (maChiNhanh <= 0)
                {
                    thongBao = "Vui lòng chọn chi nhánh cần ngưng hoạt động";
                    return false;
                }

                bool kq = dal.NgungHoatDongChiNhanh(maChiNhanh);
                thongBao = kq ? "Đã ngưng hoạt động chi nhánh" : "Ngưng hoạt động thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - NgungHoatDongChiNhanh: " + ex.Message, ex);
            }
        }

        private bool KiemTraChiNhanh(ET_ChiNhanh et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenChiNhanh))
            {
                thongBao = "Tên chi nhánh không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.DiaChi))
            {
                thongBao = "Địa chỉ không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.DienThoai))
            {
                thongBao = "Điện thoại không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.LoaiMatBang))
            {
                thongBao = "Vui lòng chọn loại mặt bằng";
                return false;
            }

            if (et.LoaiMatBang != "TTTM" && et.LoaiMatBang != "MatBangDan")
            {
                thongBao = "Loại mặt bằng chỉ được là TTTM hoặc MatBangDan";
                return false;
            }

            thongBao = "";
            return true;
        }
        // ================= TAB 2: NHÂN VIÊN QUẢN LÝ CHI NHÁNH =================

        public List<ET_NhanVienQuanLyChiNhanh> LayDanhSachNhanVienQuanLy()
        {
            try
            {
                return dal.LayDanhSachNhanVienQuanLy();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - LayDanhSachNhanVienQuanLy: " + ex.Message, ex);
            }
        }

        public List<ET_NhanVienQuanLyChiNhanh> TimKiemNhanVienQuanLy(
            string tuKhoa,
            int? maChiNhanh,
            int? maVaiTro,
            string trangThai)
        {
            try
            {
                return dal.TimKiemNhanVienQuanLy(tuKhoa, maChiNhanh, maVaiTro, trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - TimKiemNhanVienQuanLy: " + ex.Message, ex);
            }
        }

        public bool GanNhanVienQuanLyChiNhanh(
            int maNhanVien,
            int maChiNhanh,
            int maVaiTro,
            out string thongBao)
        {
            try
            {
                if (maNhanVien <= 0)
                {
                    thongBao = "Vui lòng chọn nhân viên";
                    return false;
                }

                if (maChiNhanh <= 0)
                {
                    thongBao = "Vui lòng chọn chi nhánh cần gán";
                    return false;
                }

                if (maVaiTro <= 0)
                {
                    thongBao = "Vui lòng chọn vai trò quản lý";
                    return false;
                }

                bool kq = dal.GanNhanVienQuanLyChiNhanh(maNhanVien, maChiNhanh, maVaiTro);

                thongBao = kq ? "Gán quản lý chi nhánh thành công" : "Gán quản lý thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - GanNhanVienQuanLyChiNhanh: " + ex.Message, ex);
            }
        }

        public string LayQuanLyHienTai(int maChiNhanh, int maVaiTro)
        {
            try
            {
                if (maChiNhanh <= 0 || maVaiTro <= 0)
                    return "Chưa chọn chi nhánh hoặc vai trò";

                return dal.LayQuanLyHienTai(maChiNhanh, maVaiTro);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - LayQuanLyHienTai: " + ex.Message, ex);
            }
        }
        // ================= TAB 3: MẶT BẰNG / CHI PHÍ =================

        public List<ET_ChiPhiMatBang> LayDanhSachMatBang()
        {
            try
            {
                return dal.LayDanhSachMatBang();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - LayDanhSachMatBang: " + ex.Message, ex);
            }
        }

        public List<ET_ChiPhiMatBang> TimKiemMatBang(int? maChiNhanh, string loaiMatBang, int thang, int nam)
        {
            try
            {
                return dal.TimKiemMatBang(maChiNhanh, loaiMatBang, thang, nam);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - TimKiemMatBang: " + ex.Message, ex);
            }
        }

        public bool ThemMatBang(ET_ChiPhiMatBang et, out string thongBao)
        {
            try
            {
                if (!KiemTraMatBang(et, out thongBao))
                    return false;

                if (dal.DaCoChiPhiThangNam(et.MaChiNhanh, et.Thang, et.Nam, 0))
                {
                    thongBao = "Chi nhánh này đã có chi phí trong tháng/năm này";
                    return false;
                }

                bool kq = dal.ThemMatBang(et);
                thongBao = kq ? "Thêm chi phí mặt bằng thành công" : "Thêm thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - ThemMatBang: " + ex.Message, ex);
            }
        }

        public bool SuaMatBang(ET_ChiPhiMatBang et, out string thongBao)
        {
            try
            {
                if (et.MaChiPhi <= 0)
                {
                    thongBao = "Vui lòng chọn dòng chi phí cần sửa";
                    return false;
                }

                if (!KiemTraMatBang(et, out thongBao))
                    return false;

                if (dal.DaCoChiPhiThangNam(et.MaChiNhanh, et.Thang, et.Nam, et.MaChiPhi))
                {
                    thongBao = "Chi nhánh này đã có chi phí trong tháng/năm này";
                    return false;
                }

                bool kq = dal.SuaMatBang(et);
                thongBao = kq ? "Sửa chi phí mặt bằng thành công" : "Sửa thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - SuaMatBang: " + ex.Message, ex);
            }
        }

        public bool XoaMatBang(int maChiPhi, out string thongBao)
        {
            try
            {
                if (maChiPhi <= 0)
                {
                    thongBao = "Vui lòng chọn dòng chi phí cần xóa";
                    return false;
                }

                bool kq = dal.XoaMatBang(maChiPhi);
                thongBao = kq ? "Xóa chi phí mặt bằng thành công" : "Xóa thất bại";
                return kq;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - XoaMatBang: " + ex.Message, ex);
            }
        }

        private bool KiemTraMatBang(ET_ChiPhiMatBang et, out string thongBao)
        {
            if (et.MaChiNhanh <= 0)
            {
                thongBao = "Vui lòng chọn chi nhánh";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.LoaiMatBang))
            {
                thongBao = "Vui lòng chọn loại mặt bằng";
                return false;
            }

            if (et.LoaiMatBang != "TTTM" && et.LoaiMatBang != "MatBangDan")
            {
                thongBao = "Loại mặt bằng chỉ được là TTTM hoặc MatBangDan";
                return false;
            }

            if (et.Thang < 1 || et.Thang > 12)
            {
                thongBao = "Tháng phải từ 1 đến 12";
                return false;
            }

            if (et.Nam < 2000)
            {
                thongBao = "Năm không hợp lệ";
                return false;
            }

            if (et.TienMatBang < 0 || et.TienDien < 0 || et.TienNuoc < 0 ||
                et.PhiBaoTriMayLanh < 0 || et.PhiBaoTriBep < 0 ||
                et.PhiLocGioDau < 0 || et.ChiPhiKhac < 0)
            {
                thongBao = "Các khoản chi phí không được âm";
                return false;
            }

            thongBao = "";
            return true;
        }
    }
}