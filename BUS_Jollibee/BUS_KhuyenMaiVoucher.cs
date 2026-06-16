using System;
using System.Collections.Generic;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_KhuyenMaiVoucher
    {
        private DAL_KhuyenMaiVoucher dal = new DAL_KhuyenMaiVoucher();

        public List<ET_KhuyenMai> LayDanhSachKhuyenMai()
        {
            return dal.LayDanhSachKhuyenMai();
        }

        public List<ET_KhuyenMai> TimKiemKhuyenMai(string tuKhoa, string loai, DateTime? tuNgay, DateTime? denNgay)
        {
            return dal.TimKiemKhuyenMai(tuKhoa, loai, tuNgay, denNgay);
        }

        public bool ThemKhuyenMai(ET_KhuyenMai et, out string thongBao)
        {
            if (!KiemTraKhuyenMai(et, out thongBao))
                return false;

            bool kq = dal.ThemKhuyenMai(et);
            thongBao = kq ? "Thêm khuyến mãi thành công" : "Thêm khuyến mãi thất bại";
            return kq;
        }

        public bool SuaKhuyenMai(ET_KhuyenMai et, out string thongBao)
        {
            if (et.MaKhuyenMai <= 0)
            {
                thongBao = "Vui lòng chọn khuyến mãi cần sửa";
                return false;
            }

            if (!KiemTraKhuyenMai(et, out thongBao))
                return false;

            bool kq = dal.SuaKhuyenMai(et);
            thongBao = kq ? "Sửa khuyến mãi thành công" : "Sửa khuyến mãi thất bại";
            return kq;
        }

        public bool XoaKhuyenMai(int maKhuyenMai, out string thongBao)
        {
            if (maKhuyenMai <= 0)
            {
                thongBao = "Vui lòng chọn khuyến mãi cần xóa";
                return false;
            }

            if (dal.KhuyenMaiDaCoVoucher(maKhuyenMai))
            {
                thongBao = "Không thể xóa vì khuyến mãi đã có voucher";
                return false;
            }

            bool kq = dal.XoaKhuyenMai(maKhuyenMai);
            thongBao = kq ? "Xóa khuyến mãi thành công" : "Xóa khuyến mãi thất bại";
            return kq;
        }

        private bool KiemTraKhuyenMai(ET_KhuyenMai et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenKhuyenMai))
            {
                thongBao = "Tên khuyến mãi không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.Loai))
            {
                thongBao = "Vui lòng chọn loại khuyến mãi";
                return false;
            }

            if (et.Loai == "TangMon")
            {
                thongBao = "Loại Tặng món chưa hỗ trợ trong bản demo.";
                return false;
            }

            if (et.Loai != "PhanTram" && et.Loai != "SoTien")
            {
                thongBao = "Loại khuyến mãi không hợp lệ";
                return false;
            }

            if (et.GiaTri < 0)
            {
                thongBao = "Giá trị khuyến mãi không được âm";
                return false;
            }

            if (et.Loai == "PhanTram" && et.GiaTri > 100)
            {
                thongBao = "Khuyến mãi phần trăm không được vượt quá 100%";
                return false;
            }

            if (et.NgayKetThuc < et.NgayBatDau)
            {
                thongBao = "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu";
                return false;
            }

            thongBao = "";
            return true;
        }

        // ================= VOUCHER =================

        public List<ET_KhuyenMai> LayKhuyenMaiChoCombo()
        {
            return dal.LayKhuyenMaiChoCombo();
        }

        public List<ET_Voucher> LayDanhSachVoucher()
        {
            return dal.LayDanhSachVoucher();
        }

        public List<ET_Voucher> TimKiemVoucher(string tuKhoa)
        {
            return dal.TimKiemVoucher(tuKhoa);
        }

        public ET_KhachHangShort TimKhachHangTheoSDT(string sdt)
        {
            return dal.TimKhachHangTheoSDT(sdt);
        }

        public string SinhCodeVoucher()
        {
            string code;

            do
            {
                code = "JB" + DateTime.Now.ToString("yyMMddHHmmss") +
                       new Random().Next(100, 999);
            }
            while (dal.KiemTraCodeTonTai(code));

            return code;
        }

        public bool ThemVoucher(ET_Voucher et, out string thongBao)
        {
            if (!KiemTraVoucher(et, true, out thongBao))
                return false;

            bool kq = dal.ThemVoucher(et);
            thongBao = kq ? "Thêm voucher thành công" : "Thêm voucher thất bại";
            return kq;
        }

        public bool SuaVoucher(ET_Voucher et, out string thongBao)
        {
            if (et.MaVoucher <= 0)
            {
                thongBao = "Vui lòng chọn voucher cần sửa";
                return false;
            }

            if (!KiemTraVoucher(et, false, out thongBao))
                return false;

            bool kq = dal.SuaVoucher(et);
            thongBao = kq ? "Sửa voucher thành công" : "Sửa voucher thất bại";
            return kq;
        }

        public bool XoaVoucher(int maVoucher, out string thongBao)
        {
            if (maVoucher <= 0)
            {
                thongBao = "Vui lòng chọn voucher cần xóa";
                return false;
            }

            if (dal.VoucherDaDuocDung(maVoucher))
            {
                thongBao = "Không thể xóa vì voucher đã được sử dụng";
                return false;
            }

            bool kq = dal.XoaVoucher(maVoucher);
            thongBao = kq ? "Xóa voucher thành công" : "Xóa voucher thất bại";
            return kq;
        }

        private bool KiemTraVoucher(ET_Voucher et, bool laThem, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.Code))
            {
                thongBao = "Code voucher không được rỗng";
                return false;
            }

            if (et.MaKhuyenMai <= 0)
            {
                thongBao = "Vui lòng chọn khuyến mãi giảm tổng đơn";
                return false;
            }

            if (!dal.KhuyenMaiDuocTaoVoucher(et.MaKhuyenMai))
            {
                thongBao = "Voucher chỉ được tạo từ khuyến mãi PhanTram hoặc SoTien còn hiệu lực.";
                return false;
            }

            if (et.SoLanDungToiDa <= 0)
            {
                thongBao = "Số lần dùng tối đa phải lớn hơn 0";
                return false;
            }

            if (et.SoLanDaDung < 0)
            {
                thongBao = "Số lần đã dùng không được âm";
                return false;
            }

            if (et.SoLanDaDung > et.SoLanDungToiDa)
            {
                thongBao = "Số lần đã dùng không được lớn hơn số lần tối đa";
                return false;
            }

            if (et.NgayHetHan < DateTime.Now.Date)
            {
                thongBao = "Ngày hết hạn không được nhỏ hơn ngày hiện tại";
                return false;
            }

            if (laThem && dal.KiemTraCodeTonTai(et.Code))
            {
                thongBao = "Code voucher đã tồn tại";
                return false;
            }

            thongBao = "";
            return true;
        }

        // ================= LỊCH SỬ VOUCHER =================

        public List<ET_LichSuVoucher> LayDanhSachLichSuVoucher()
        {
            try
            {
                return dal.LayDanhSachLichSuVoucher();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - LayDanhSachLichSuVoucher: " + ex.Message, ex);
            }
        }

        public List<ET_LichSuVoucher> TimKiemLichSuVoucher(string tuKhoa)
        {
            try
            {
                return dal.TimKiemLichSuVoucher(tuKhoa);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - TimKiemLichSuVoucher: " + ex.Message, ex);
            }
        }

        public List<ET_LichSuVoucher> LayLichSuTheoVoucher(int maVoucher)
        {
            try
            {
                return dal.LayLichSuTheoVoucher(maVoucher);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi BUS - LayLichSuTheoVoucher: " + ex.Message, ex);
            }
        }
    }
}
