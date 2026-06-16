using System;
using System.Collections.Generic;
using System.Linq;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_QuanLyDonHang
    {
        public static readonly string[] LoaiDonHangHopLe = { "EatIn", "TakeAway", "Delivery" };
        public static readonly string[] KenhDatHangHopLe = { "TaiQuay", "Hotline" };
        public static readonly string[] TrangThaiDonHangHopLe = { "ChoDuyet", "DangLam", "SanSang", "DangGiao", "HoanThanh", "Huy" };
        public static readonly string[] PhuongThucThanhToanHopLe = { "TienMat", "ChuyenKhoan", "The" };

        private readonly DAL_QuanLyDonHang dal = new DAL_QuanLyDonHang();

        public List<ET_ComboChiNhanh> LayDanhSachChiNhanh()
        {
            return dal.LayDanhSachChiNhanh();
        }

        public List<ET_ComboNhanVien> LayDanhSachNhanVien(int? maChiNhanh)
        {
            return dal.LayDanhSachNhanVien(maChiNhanh);
        }

        public List<ET_CaLam> LayDanhSachCaLam(int? maChiNhanh)
        {
            return dal.LayDanhSachCaLam(maChiNhanh);
        }

        public List<ET_ComboKhachHang> LayDanhSachKhachHang()
        {
            return dal.LayDanhSachKhachHang();
        }

        public List<ET_PhieuDatTiecSinhNhat> LayPhieuDatTiecTheoChiNhanh(int? maChiNhanh)
        {
            return dal.LayPhieuDatTiecTheoChiNhanh(maChiNhanh);
        }

        public List<ET_LuaChonSanPhamDonHang> LayDanhSachSanPham(string loaiSanPham)
        {
            return dal.LayDanhSachSanPham(loaiSanPham);
        }

        public List<ET_TuyChonDonHang> LayDanhSachTuyChon()
        {
            return dal.LayDanhSachTuyChon();
        }

        public List<ET_KhuyenMai> LayKhuyenMaiConHieuLuc()
        {
            return dal.LayKhuyenMaiConHieuLuc();
        }

        public List<ET_Voucher> LayVoucherHopLe()
        {
            return dal.LayVoucherHopLe();
        }

        public List<ET_DonHang> LayDanhSachDonHang()
        {
            return dal.LayDanhSachDonHang();
        }

        public List<ET_DonHang> TimKiemDonHang(string tuKhoa, int maChiNhanh, string trangThai, string loaiDonHang, string kenhDatHang, DateTime? tuNgay, DateTime? denNgay, int maNhanVien = 0, int maCaLam = 0)
        {
            return dal.TimKiemDonHang(tuKhoa, maChiNhanh, trangThai, loaiDonHang, kenhDatHang, tuNgay, denNgay, maNhanVien, maCaLam);
        }

        public List<ET_ChiTietDonHang> LayChiTietDonHang(int maDonHang)
        {
            return dal.LayChiTietDonHang(maDonHang);
        }

        public ET_DonHang LayDonHangTheoMa(int maDonHang)
        {
            return dal.LayDonHangTheoMa(maDonHang);
        }

        public ET_HoaDonBanHang LayHoaDonBanHang(int maDonHang)
        {
            if (maDonHang <= 0)
                return null;

            return dal.LayHoaDonBanHang(maDonHang);
        }

        public ET_DonHang LayDonHangTheoPhieuDatTiec(int maPhieuDatTiec)
        {
            if (maPhieuDatTiec <= 0)
                return null;

            return dal.LayDonHangTheoPhieuDatTiec(maPhieuDatTiec);
        }

        public List<ET_ThanhToan> LayThanhToanTheoDonHang(int maDonHang)
        {
            if (maDonHang <= 0)
                return new List<ET_ThanhToan>();

            return dal.LayThanhToanTheoDonHang(maDonHang);
        }

        public decimal TinhTongDaThanhToan(int maDonHang)
        {
            if (maDonHang <= 0)
                return 0;

            return dal.TinhTongDaThanhToan(maDonHang);
        }

        public List<ET_NhuCauNguyenLieuDonHang> TinhNhuCauNguyenLieu(int maDonHang)
        {
            if (maDonHang <= 0)
                return new List<ET_NhuCauNguyenLieuDonHang>();

            return dal.TinhNhuCauNguyenLieu(maDonHang);
        }

        public List<ET_LichSuThaoTacDonHang> LayLichSuThaoTacDonHang(int maDonHang)
        {
            if (maDonHang <= 0)
                return new List<ET_LichSuThaoTacDonHang>();

            return dal.LayLichSuThaoTacDonHang(maDonHang);
        }

        public void GhiLichSuInHoaDon(int maDonHang, int? maNhanVien)
        {
            if (maDonHang <= 0)
                return;

            dal.GhiLichSuThaoTacDonHang(maDonHang, "InHoaDon", "In lại hóa đơn", maNhanVien);
        }

        public bool TaoChiTietTam(string loaiSanPham, int maSanPham, int soLuong, IEnumerable<int> maTuyChon, out ET_ChiTietDonHang chiTiet, out string thongBao)
        {
            chiTiet = null;

            if (loaiSanPham != "Món ăn" && loaiSanPham != "Combo")
            {
                thongBao = "Vui lòng chọn loại sản phẩm";
                return false;
            }

            if (maSanPham <= 0)
            {
                thongBao = "Vui lòng chọn món ăn hoặc combo";
                return false;
            }

            if (soLuong <= 0)
            {
                thongBao = "Số lượng phải lớn hơn 0";
                return false;
            }

            ET_LuaChonSanPhamDonHang sanPham = dal.LaySanPham(loaiSanPham, maSanPham);
            if (sanPham == null)
            {
                thongBao = "Không tìm thấy sản phẩm đã chọn";
                return false;
            }

            if (!sanPham.TrangThai)
            {
                thongBao = "Sản phẩm đã ngưng bán";
                return false;
            }

            List<int> dsMaTuyChon = loaiSanPham == "Món ăn" && maTuyChon != null
                ? maTuyChon.Where(x => x > 0).Distinct().ToList()
                : new List<int>();

            List<ET_TuyChonDonHang> tuyChon = dal.LayTuyChonTheoDanhSach(dsMaTuyChon);
            decimal donGia = sanPham.GiaBan + tuyChon.Sum(x => x.GiaBoSung);

            chiTiet = new ET_ChiTietDonHang
            {
                MaMon = loaiSanPham == "Món ăn" ? (int?)maSanPham : null,
                TenMon = loaiSanPham == "Món ăn" ? sanPham.TenSanPham : "",
                MaCombo = loaiSanPham == "Combo" ? (int?)maSanPham : null,
                TenCombo = loaiSanPham == "Combo" ? sanPham.TenSanPham : "",
                SoLuong = soLuong,
                DonGia = donGia,
                ThanhTien = donGia * soLuong,
                MaTuyChon = dsMaTuyChon,
                TenTuyChonText = string.Join(", ", tuyChon.Select(x => x.TenTuyChon))
            };
            chiTiet.CapNhatTenSanPham();

            thongBao = "";
            return true;
        }

        public bool TaoDonHang(ET_DonHang et, out int maDonHang, out string thongBao)
        {
            maDonHang = 0;

            if (!KiemTraDonHang(et, out thongBao))
                return false;

            maDonHang = dal.TaoDonHang(et);
            bool kq = maDonHang > 0;
            thongBao = kq ? "Tạo đơn hàng thành công. Mã đơn: " + maDonHang : "Tạo đơn hàng thất bại";
            return kq;
        }

        public bool ChotDonHangPOS(ET_DonHang et, string phuongThuc, decimal soTien, out int maDonHang, out string thongBao)
        {
            maDonHang = 0;

            if (!KiemTraDonHang(et, out thongBao))
                return false;

            if (et.LoaiDonHang != "EatIn" && et.LoaiDonHang != "TakeAway")
            {
                thongBao = "Chỉ đơn EatIn/TakeAway được chốt nhanh tại POS. Delivery hoặc tiệc cần lưu để xử lý sau.";
                return false;
            }

            if (et.MaPhieuDatTiec.HasValue && et.MaPhieuDatTiec.Value > 0)
            {
                thongBao = "Đơn liên kết phiếu tiệc cần lưu để xử lý theo luồng tiệc.";
                return false;
            }

            if (!PhuongThucThanhToanHopLe.Contains(phuongThuc))
            {
                thongBao = "Phương thức thanh toán không hợp lệ";
                return false;
            }

            if (soTien < 0)
            {
                thongBao = "Số tiền thanh toán không hợp lệ";
                return false;
            }

            string loi;
            maDonHang = dal.ChotDonHangPOS(et, phuongThuc, soTien, out loi);
            bool kq = maDonHang > 0;
            thongBao = kq
                ? "Chốt đơn POS thành công. Mã đơn: " + maDonHang
                : (string.IsNullOrWhiteSpace(loi) ? "Chốt đơn POS thất bại" : loi);
            return kq;
        }

        public bool CapNhatTrangThaiDonHang(int maDonHang, string trangThai, out string thongBao)
        {
            if (maDonHang <= 0)
            {
                thongBao = "Vui lòng chọn đơn hàng";
                return false;
            }

            if (!TrangThaiDonHangHopLe.Contains(trangThai))
            {
                thongBao = "Trạng thái đơn hàng không hợp lệ";
                return false;
            }

            ET_DonHang donHang = dal.LayDonHangTheoMa(maDonHang);
            if (donHang == null)
            {
                thongBao = "Không tìm thấy đơn hàng";
                return false;
            }

            if (donHang.TrangThaiDonHang == "HoanThanh" && trangThai != "HoanThanh")
            {
                thongBao = "Đơn đã hoàn tất, không thể đổi trạng thái trong bước này";
                return false;
            }

            if (trangThai == "Huy"
                && (donHang.TrangThaiThanhToan == "DaThanhToan" || dal.DonHangDaCoThanhToan(maDonHang)))
            {
                thongBao = "Đơn đã có thanh toán, không thể hủy trong bước này";
                return false;
            }

            if (trangThai == "HoanThanh")
            {
                string loiHoanThanh = dal.KiemTraCoTheHoanThanhVaTruKho(maDonHang);
                if (!string.IsNullOrWhiteSpace(loiHoanThanh))
                {
                    thongBao = loiHoanThanh;
                    return false;
                }

                bool hoanThanh = dal.HoanThanhDonHangVaTruKho(maDonHang);
                thongBao = hoanThanh
                    ? "Hoàn tất đơn và trừ kho chi nhánh thành công"
                    : "Hoàn tất đơn thất bại";
                return hoanThanh;
            }

            bool kq = dal.CapNhatTrangThaiDonHang(maDonHang, trangThai);
            thongBao = kq ? "Cập nhật trạng thái thành công" : "Cập nhật trạng thái thất bại";
            return kq;
        }

        public bool HuyDonHang(int maDonHang, out string thongBao)
        {
            return CapNhatTrangThaiDonHang(maDonHang, "Huy", out thongBao);
        }

        public bool TaoThanhToan(ET_ThanhToan et, out int maThanhToan, out string thongBao)
        {
            maThanhToan = 0;

            if (!KiemTraThanhToan(et, out thongBao))
                return false;

            maThanhToan = dal.TaoThanhToan(et);
            bool kq = maThanhToan > 0;
            thongBao = kq ? "Thanh toán thành công" : "Thanh toán thất bại";
            return kq;
        }

        private bool KiemTraThanhToan(ET_ThanhToan et, out string thongBao)
        {
            if (et == null)
            {
                thongBao = "Dữ liệu thanh toán không hợp lệ";
                return false;
            }

            if (et.MaDonHang <= 0)
            {
                thongBao = "Vui lòng chọn đơn hàng cần thanh toán";
                return false;
            }

            ET_DonHang donHang = dal.LayDonHangTheoMa(et.MaDonHang);
            if (donHang == null)
            {
                thongBao = "Không tìm thấy đơn hàng";
                return false;
            }

            if (donHang.TrangThaiDonHang == "Huy")
            {
                thongBao = "Không thể thanh toán đơn đã hủy";
                return false;
            }

            if (donHang.TrangThaiThanhToan == "DaThanhToan")
            {
                thongBao = "Đơn hàng đã thanh toán đủ";
                return false;
            }

            if (!PhuongThucThanhToanHopLe.Contains(et.PhuongThuc))
            {
                thongBao = "Phương thức thanh toán không hợp lệ";
                return false;
            }

            if (et.SoTien <= 0)
            {
                thongBao = "Số tiền thanh toán phải lớn hơn 0";
                return false;
            }

            decimal conLai = donHang.TongThanhToan - dal.TinhTongDaThanhToan(et.MaDonHang);
            if (conLai <= 0)
            {
                thongBao = "Đơn hàng đã thanh toán đủ";
                return false;
            }

            if (et.SoTien > conLai)
            {
                thongBao = "Số tiền thanh toán không được vượt quá số tiền còn lại";
                return false;
            }

            et.TrangThai = "ThanhCong";
            thongBao = "";
            return true;
        }

        public decimal TinhGiamGiaKhuyenMai(int maKhuyenMai, decimal tongTienGoc)
        {
            if (maKhuyenMai <= 0 || tongTienGoc <= 0)
                return 0;

            return dal.TinhGiamGiaKhuyenMai(maKhuyenMai, tongTienGoc);
        }

        public decimal TinhGiamGiaVoucher(int maVoucher, decimal tongTienGoc)
        {
            if (maVoucher <= 0 || tongTienGoc <= 0)
                return 0;

            return dal.TinhGiamGiaVoucher(maVoucher, tongTienGoc);
        }

        private bool KiemTraDonHang(ET_DonHang et, out string thongBao)
        {
            if (et == null)
            {
                thongBao = "Dữ liệu đơn hàng không hợp lệ";
                return false;
            }

            if (et.MaChiNhanh <= 0)
            {
                thongBao = "Vui lòng chọn chi nhánh";
                return false;
            }

            if (!LoaiDonHangHopLe.Contains(et.LoaiDonHang))
            {
                thongBao = "Loại đơn hàng không hợp lệ";
                return false;
            }

            if (!KenhDatHangHopLe.Contains(et.KenhDatHang))
            {
                thongBao = "Kênh đặt hàng không hợp lệ";
                return false;
            }

            if (et.MaKhuyenMai.HasValue && et.MaKhuyenMai.Value > 0
                && et.MaVoucher.HasValue && et.MaVoucher.Value > 0)
            {
                thongBao = "Mỗi đơn chỉ được chọn khuyến mãi hoặc voucher, không áp dụng đồng thời.";
                return false;
            }

            if (et.KenhDatHang == "Hotline")
            {
                if (!et.MaTongDaiVien.HasValue || et.MaTongDaiVien.Value <= 0)
                {
                    thongBao = "Đơn Hotline phải chọn tổng đài viên";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(et.SDTGiaoHang))
                {
                    thongBao = "Đơn Hotline phải có số điện thoại giao hàng";
                    return false;
                }
            }

            if (et.LoaiDonHang == "Delivery")
            {
                if (string.IsNullOrWhiteSpace(et.SDTGiaoHang) || string.IsNullOrWhiteSpace(et.DiaChiGiaoHang))
                {
                    thongBao = "Đơn Delivery phải có số điện thoại và địa chỉ giao hàng";
                    return false;
                }
            }

            if (et.ChiTiet == null || et.ChiTiet.Count == 0)
            {
                thongBao = "Đơn hàng phải có ít nhất một dòng chi tiết";
                return false;
            }

            foreach (ET_ChiTietDonHang detail in et.ChiTiet)
            {
                bool coMon = detail.MaMon.HasValue && detail.MaMon.Value > 0;
                bool coCombo = detail.MaCombo.HasValue && detail.MaCombo.Value > 0;

                if (coMon == coCombo)
                {
                    thongBao = "Mỗi dòng chi tiết phải chọn đúng một loại: món ăn hoặc combo";
                    return false;
                }

                if (detail.SoLuong <= 0)
                {
                    thongBao = "Số lượng món/combo phải lớn hơn 0";
                    return false;
                }

                if (detail.DonGia < 0 || detail.ThanhTien < 0)
                {
                    thongBao = "Đơn giá và thành tiền không được âm";
                    return false;
                }
            }

            et.GiamGia = 0;
            et.TongTienGoc = et.ChiTiet.Sum(x => x.ThanhTien);
            et.TongThanhToan = et.TongTienGoc;
            et.TrangThaiDonHang = "ChoDuyet";
            et.TrangThaiThanhToan = "ChoThanhToan";
            et.DaDiemThuong = false;

            thongBao = "";
            return true;
        }
    }
}
