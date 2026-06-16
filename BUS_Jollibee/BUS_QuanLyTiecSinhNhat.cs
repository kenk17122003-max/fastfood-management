using System;
using System.Collections.Generic;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_QuanLyTiecSinhNhat
    {
        private readonly DAL_QuanLyTiecSinhNhat dal = new DAL_QuanLyTiecSinhNhat();

        public List<ET_ComboChiNhanh> LayDanhSachChiNhanh()
        {
            return dal.LayDanhSachChiNhanh();
        }

        public ET_KhachHang TimKhachHangTheoDienThoai(string dienThoai)
        {
            if (string.IsNullOrWhiteSpace(dienThoai))
                return null;

            return dal.TimKhachHangTheoDienThoai(dienThoai);
        }

        public List<ET_GoiTiecSinhNhat> LayDanhSachGoiTiec()
        {
            return dal.LayDanhSachGoiTiec();
        }

        public List<ET_GoiTiecSinhNhat> TimKiemGoiTiec(string tuKhoa)
        {
            return dal.TimKiemGoiTiec(tuKhoa);
        }

        public List<ET_LuaChonSanPhamDonHang> LayDanhSachSanPham(string loaiSanPham)
        {
            return dal.LayDanhSachSanPham(loaiSanPham);
        }

        public List<ET_ChiTietGoiTiecSinhNhat> LayChiTietGoiTiec(int maGoi)
        {
            if (maGoi <= 0)
                return new List<ET_ChiTietGoiTiecSinhNhat>();

            return dal.LayChiTietGoiTiec(maGoi);
        }

        public bool ThemGoiTiec(ET_GoiTiecSinhNhat et, out string thongBao)
        {
            if (!KiemTraGoiTiec(et, out thongBao))
                return false;

            if (dal.TrungTenGoi(et.TenGoi, 0))
            {
                thongBao = "Tên gói tiệc đã tồn tại";
                return false;
            }

            bool kq = dal.ThemGoiTiec(et);
            thongBao = kq ? "Thêm gói tiệc thành công" : "Thêm gói tiệc thất bại";
            return kq;
        }

        public bool SuaGoiTiec(ET_GoiTiecSinhNhat et, out string thongBao)
        {
            if (et.MaGoi <= 0)
            {
                thongBao = "Vui lòng chọn gói tiệc cần sửa";
                return false;
            }

            if (!KiemTraGoiTiec(et, out thongBao))
                return false;

            if (dal.TrungTenGoi(et.TenGoi, et.MaGoi))
            {
                thongBao = "Tên gói tiệc đã tồn tại";
                return false;
            }

            bool kq = dal.SuaGoiTiec(et);
            thongBao = kq ? "Sửa gói tiệc thành công" : "Sửa gói tiệc thất bại";
            return kq;
        }

        public bool XoaGoiTiec(int maGoi, out string thongBao)
        {
            if (maGoi <= 0)
            {
                thongBao = "Vui lòng chọn gói tiệc cần xóa";
                return false;
            }

            if (dal.GoiTiecDangDuocDung(maGoi))
            {
                thongBao = "Không thể xóa vì gói tiệc đang được dùng trong phiếu đặt tiệc";
                return false;
            }

            bool kq = dal.XoaGoiTiec(maGoi);
            thongBao = kq ? "Xóa gói tiệc thành công" : "Xóa gói tiệc thất bại";
            return kq;
        }

        public List<ET_PhieuDatTiecSinhNhat> LayDanhSachPhieuDatTiec()
        {
            return dal.LayDanhSachPhieuDatTiec();
        }

        public List<ET_PhieuDatTiecSinhNhat> TimKiemPhieuDatTiec(string tuKhoa, int maChiNhanh, string trangThai, DateTime? ngayToChuc)
        {
            return dal.TimKiemPhieuDatTiec(tuKhoa, maChiNhanh, trangThai, ngayToChuc);
        }

        public bool ThemPhieuDatTiec(ET_PhieuDatTiecSinhNhat et, out string thongBao)
        {
            if (!KiemTraPhieuDatTiec(et, true, out thongBao))
                return false;

            int maPhieu = dal.ThemPhieuDatTiec(et);
            bool kq = maPhieu > 0;
            thongBao = kq ? "Thêm phiếu đặt tiệc thành công. Mã phiếu: " + maPhieu : "Thêm phiếu đặt tiệc thất bại";
            return kq;
        }

        public bool SuaPhieuDatTiec(ET_PhieuDatTiecSinhNhat et, out string thongBao)
        {
            if (et.MaPhieuDatTiec <= 0)
            {
                thongBao = "Vui lòng chọn phiếu đặt tiệc cần sửa";
                return false;
            }

            if (!KiemTraPhieuDatTiec(et, false, out thongBao))
                return false;

            bool kq = dal.SuaPhieuDatTiec(et);
            thongBao = kq ? "Sửa phiếu đặt tiệc thành công" : "Sửa phiếu đặt tiệc thất bại";
            return kq;
        }

        public bool CapNhatTrangThaiPhieu(int maPhieuDatTiec, string trangThai, out string thongBao)
        {
            if (maPhieuDatTiec <= 0)
            {
                thongBao = "Vui lòng chọn phiếu đặt tiệc";
                return false;
            }

            if (!TrangThaiHopLe(trangThai))
            {
                thongBao = "Trạng thái phiếu không hợp lệ";
                return false;
            }

            bool kq = dal.CapNhatTrangThaiPhieu(maPhieuDatTiec, trangThai);
            thongBao = kq ? "Cập nhật trạng thái thành công" : "Cập nhật trạng thái thất bại";
            return kq;
        }

        public bool XoaPhieuDatTiec(int maPhieuDatTiec, string trangThai, out string thongBao)
        {
            if (maPhieuDatTiec <= 0)
            {
                thongBao = "Vui lòng chọn phiếu đặt tiệc cần xóa";
                return false;
            }

            if (trangThai == "DaDatCoc" || trangThai == "DaThanhToanDu" || trangThai == "HoanThanh")
            {
                thongBao = "Không thể xóa phiếu đã đặt cọc, đã thanh toán đủ hoặc đã hoàn thành. Hãy chuyển sang trạng thái Hủy nếu cần";
                return false;
            }

            if (dal.PhieuDatTiecCoDonHang(maPhieuDatTiec))
            {
                thongBao = "Không thể xóa vì phiếu đã liên kết với đơn hàng";
                return false;
            }

            bool kq = dal.XoaPhieuDatTiec(maPhieuDatTiec);
            thongBao = kq ? "Xóa phiếu đặt tiệc thành công" : "Xóa phiếu đặt tiệc thất bại";
            return kq;
        }

        private bool KiemTraGoiTiec(ET_GoiTiecSinhNhat et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenGoi))
            {
                thongBao = "Tên gói tiệc không được rỗng";
                return false;
            }

            if (et.GiaTrenMoiTreEm < 0)
            {
                thongBao = "Giá trên mỗi trẻ em không được âm";
                return false;
            }

            if (et.ChiTiet == null || et.ChiTiet.Count == 0)
            {
                thongBao = "Gói tiệc phải có ít nhất một món hoặc combo";
                return false;
            }

            bool coChiTietHopLe = false;
            foreach (ET_ChiTietGoiTiecSinhNhat item in et.ChiTiet)
            {
                if (item == null)
                    continue;

                if (item.LoaiSanPham != "Món ăn" && item.LoaiSanPham != "Combo")
                {
                    thongBao = "Loại sản phẩm trong gói không hợp lệ";
                    return false;
                }

                if (item.SoLuong <= 0)
                {
                    thongBao = "Số lượng món/combo trong gói phải lớn hơn 0";
                    return false;
                }

                if (item.LoaiSanPham == "Món ăn" && !item.MaMon.HasValue)
                {
                    thongBao = "Món ăn trong gói không hợp lệ";
                    return false;
                }

                if (item.LoaiSanPham == "Combo" && !item.MaCombo.HasValue)
                {
                    thongBao = "Combo trong gói không hợp lệ";
                    return false;
                }

                coChiTietHopLe = true;
            }

            if (!coChiTietHopLe)
            {
                thongBao = "Gói tiệc phải có ít nhất một món hoặc combo";
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool KiemTraPhieuDatTiec(ET_PhieuDatTiecSinhNhat et, bool laThem, out string thongBao)
        {
            if (et.MaChiNhanh <= 0)
            {
                thongBao = "Vui lòng chọn chi nhánh tổ chức";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.TenBe))
            {
                thongBao = "Tên bé không được rỗng";
                return false;
            }

            if (laThem && et.NgayToChuc.Date < DateTime.Today)
            {
                thongBao = "Ngày tổ chức không được nằm trong quá khứ";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.KhungGio))
            {
                thongBao = "Vui lòng nhập khung giờ tổ chức";
                return false;
            }

            if (et.SoLuongTre <= 0)
            {
                thongBao = "Số lượng trẻ phải lớn hơn 0";
                return false;
            }

            if (!et.MaGoiTiec.HasValue || et.MaGoiTiec.Value <= 0)
            {
                thongBao = "Vui lòng chọn gói tiệc";
                return false;
            }

            if (LayChiTietGoiTiec(et.MaGoiTiec.Value).Count == 0)
            {
                thongBao = "Gói tiệc đã chọn chưa khai báo món/combo";
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool TrangThaiHopLe(string trangThai)
        {
            return trangThai == "ChoXacNhan"
                || trangThai == "DaDatCoc"
                || trangThai == "DaThanhToanDu"
                || trangThai == "HoanThanh"
                || trangThai == "Huy";
        }
    }
}
