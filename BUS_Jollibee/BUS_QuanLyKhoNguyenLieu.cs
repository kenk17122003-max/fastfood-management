using System.Collections.Generic;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_QuanLyKhoNguyenLieu
    {
        private readonly DAL_QuanLyKhoNguyenLieu dal = new DAL_QuanLyKhoNguyenLieu();

        public List<ET_NguyenLieu> LayDanhSachNguyenLieu()
        {
            return dal.LayDanhSachNguyenLieu();
        }

        public List<ET_NguyenLieu> TimKiemNguyenLieu(string tuKhoa, string loai, string donViTinh)
        {
            return dal.TimKiemNguyenLieu(tuKhoa, loai, donViTinh);
        }

        public List<string> LayDanhSachLoaiNguyenLieu()
        {
            return dal.LayDanhSachLoaiNguyenLieu();
        }

        public List<string> LayDanhSachDonViTinh()
        {
            return dal.LayDanhSachDonViTinh();
        }

        public bool ThemNguyenLieu(ET_NguyenLieu et, out string thongBao)
        {
            if (!KiemTraNguyenLieu(et, out thongBao))
                return false;

            if (dal.TrungTenNguyenLieu(et.TenNguyenLieu, 0))
            {
                thongBao = "Tên nguyên liệu đã tồn tại";
                return false;
            }

            bool kq = dal.ThemNguyenLieu(et);
            thongBao = kq ? "Thêm nguyên liệu thành công" : "Thêm nguyên liệu thất bại";
            return kq;
        }

        public bool SuaNguyenLieu(ET_NguyenLieu et, out string thongBao)
        {
            if (et.MaNguyenLieu <= 0)
            {
                thongBao = "Vui lòng chọn nguyên liệu cần sửa";
                return false;
            }

            if (!KiemTraNguyenLieu(et, out thongBao))
                return false;

            if (dal.TrungTenNguyenLieu(et.TenNguyenLieu, et.MaNguyenLieu))
            {
                thongBao = "Tên nguyên liệu đã tồn tại";
                return false;
            }

            bool kq = dal.SuaNguyenLieu(et);
            thongBao = kq ? "Sửa nguyên liệu thành công" : "Sửa nguyên liệu thất bại";
            return kq;
        }

        public bool XoaNguyenLieu(int maNguyenLieu, out string thongBao)
        {
            if (maNguyenLieu <= 0)
            {
                thongBao = "Vui lòng chọn nguyên liệu cần xóa";
                return false;
            }

            if (dal.NguyenLieuDangDuocDung(maNguyenLieu))
            {
                thongBao = "Không thể xóa vì nguyên liệu đang được sử dụng";
                return false;
            }

            bool kq = dal.XoaNguyenLieu(maNguyenLieu);
            thongBao = kq ? "Xóa nguyên liệu thành công" : "Xóa nguyên liệu thất bại";
            return kq;
        }

        public List<ET_KhoTong> LayDanhSachKhoTong()
        {
            return dal.LayDanhSachKhoTong();
        }

        public List<ET_KhoTong> TimKiemKhoTong(string tuKhoa)
        {
            return dal.TimKiemKhoTong(tuKhoa);
        }

        public bool ThemKhoTong(ET_KhoTong et, out string thongBao)
        {
            if (!KiemTraKhoTong(et, out thongBao))
                return false;

            if (dal.TrungTenKhoTong(et.TenKho, 0))
            {
                thongBao = "Tên kho tổng đã tồn tại";
                return false;
            }

            bool kq = dal.ThemKhoTong(et);
            thongBao = kq ? "Thêm kho tổng thành công" : "Thêm kho tổng thất bại";
            return kq;
        }

        public bool SuaKhoTong(ET_KhoTong et, out string thongBao)
        {
            if (et.MaKhoTong <= 0)
            {
                thongBao = "Vui lòng chọn kho tổng cần sửa";
                return false;
            }

            if (!KiemTraKhoTong(et, out thongBao))
                return false;

            if (dal.TrungTenKhoTong(et.TenKho, et.MaKhoTong))
            {
                thongBao = "Tên kho tổng đã tồn tại";
                return false;
            }

            bool kq = dal.SuaKhoTong(et);
            thongBao = kq ? "Sửa kho tổng thành công" : "Sửa kho tổng thất bại";
            return kq;
        }

        public bool XoaKhoTong(int maKhoTong, out string thongBao)
        {
            if (maKhoTong <= 0)
            {
                thongBao = "Vui lòng chọn kho tổng cần xóa";
                return false;
            }

            if (dal.KhoTongDangDuocDung(maKhoTong))
            {
                thongBao = "Không thể xóa vì kho tổng đang có phiếu nhập hoặc tồn kho";
                return false;
            }

            bool kq = dal.XoaKhoTong(maKhoTong);
            thongBao = kq ? "Xóa kho tổng thành công" : "Xóa kho tổng thất bại";
            return kq;
        }

        public List<ET_ComboNhanVien> LayDanhSachNhanVienNhapKho()
        {
            return dal.LayDanhSachNhanVienNhapKho();
        }

        public List<ET_ComboChiNhanh> LayDanhSachChiNhanhYeuCau()
        {
            return dal.LayDanhSachChiNhanhYeuCau();
        }

        public List<ET_TonKhoTong> LayDanhSachTonKhoTong()
        {
            return dal.LayDanhSachTonKhoTong();
        }

        public List<ET_TonKhoTong> TimKiemTonKhoTong(string tuKhoa, int maKhoTong, string loai, string donViTinh)
        {
            return dal.TimKiemTonKhoTong(tuKhoa, maKhoTong, loai, donViTinh);
        }

        public bool CongTonKhoTong(int maKhoTong, int maNguyenLieu, decimal soLuong, out string thongBao)
        {
            if (maKhoTong <= 0)
            {
                thongBao = "Vui lòng chọn kho tổng";
                return false;
            }

            if (maNguyenLieu <= 0)
            {
                thongBao = "Vui lòng chọn nguyên liệu";
                return false;
            }

            if (soLuong <= 0)
            {
                thongBao = "Số lượng cộng phải lớn hơn 0";
                return false;
            }

            bool kq = dal.CongTonKhoTong(maKhoTong, maNguyenLieu, soLuong);
            thongBao = kq ? "Cộng tồn kho tổng thành công" : "Cộng tồn kho tổng thất bại";
            return kq;
        }

        public List<ET_KhoChiNhanh> LayDanhSachKhoChiNhanh()
        {
            return dal.LayDanhSachKhoChiNhanh();
        }

        public List<ET_KhoChiNhanh> TimKiemKhoChiNhanh(string tuKhoa, int maChiNhanh, string loai, string donViTinh)
        {
            return dal.TimKiemKhoChiNhanh(tuKhoa, maChiNhanh, loai, donViTinh);
        }

        public List<ET_PhieuYeuCauNguyenLieu> LayDanhSachPhieuYeuCauNguyenLieu()
        {
            return dal.LayDanhSachPhieuYeuCauNguyenLieu();
        }

        public List<ET_PhieuYeuCauNguyenLieu> TimKiemPhieuYeuCauNguyenLieu(string tuKhoa, int maChiNhanh, string trangThai)
        {
            return dal.TimKiemPhieuYeuCauNguyenLieu(tuKhoa, maChiNhanh, trangThai);
        }

        public List<ET_ChiTietYeuCauNguyenLieu> LayChiTietPhieuYeuCauNguyenLieu(int maPhieuYeuCau)
        {
            return dal.LayChiTietPhieuYeuCauNguyenLieu(maPhieuYeuCau);
        }

        public bool ThemPhieuYeuCauNguyenLieu(ET_PhieuYeuCauNguyenLieu et, out string thongBao)
        {
            if (!KiemTraPhieuYeuCauNguyenLieu(et, out thongBao))
                return false;

            int maPhieuYeuCau = dal.ThemPhieuYeuCauNguyenLieu(et);
            bool kq = maPhieuYeuCau > 0;
            thongBao = kq ? "Thêm phiếu yêu cầu nguyên liệu thành công. Mã phiếu: " + maPhieuYeuCau : "Thêm phiếu yêu cầu nguyên liệu thất bại";
            return kq;
        }

        public bool HuyPhieuYeuCauNguyenLieu(int maPhieuYeuCau, out string thongBao)
        {
            if (maPhieuYeuCau <= 0)
            {
                thongBao = "Vui lòng chọn phiếu yêu cầu cần hủy";
                return false;
            }

            bool kq = dal.HuyPhieuYeuCauNguyenLieu(maPhieuYeuCau);
            thongBao = kq ? "Hủy phiếu yêu cầu thành công" : "Chỉ có thể hủy phiếu yêu cầu đang Chờ xử lý";
            return kq;
        }

        public List<ET_PhieuXuatKho> LayDanhSachPhieuXuatKho()
        {
            return dal.LayDanhSachPhieuXuatKho();
        }

        public List<ET_PhieuXuatKho> TimKiemPhieuXuatKho(string tuKhoa, int maChiNhanh, System.DateTime? tuNgay, System.DateTime? denNgay)
        {
            return dal.TimKiemPhieuXuatKho(tuKhoa, maChiNhanh, tuNgay, denNgay);
        }

        public List<ET_ChiTietPhieuXuatKho> LayChiTietPhieuXuatKho(int maPhieuXuat)
        {
            return dal.LayChiTietPhieuXuatKho(maPhieuXuat);
        }

        public bool TaoPhieuXuatKhoTuYeuCau(int maPhieuYeuCau, int maKhoTong, int maNhanVien, out string thongBao)
        {
            if (maPhieuYeuCau <= 0)
            {
                thongBao = "Vui lòng chọn phiếu yêu cầu cần xuất kho";
                return false;
            }

            if (maKhoTong <= 0)
            {
                thongBao = "Vui lòng chọn kho tổng xuất hàng";
                return false;
            }

            List<ET_ChiTietYeuCauNguyenLieu> chiTiet = dal.LayChiTietPhieuYeuCauNguyenLieu(maPhieuYeuCau);
            if (chiTiet == null || chiTiet.Count == 0)
            {
                thongBao = "Phiếu yêu cầu không có chi tiết nguyên liệu";
                return false;
            }

            string loiTonKho = dal.KiemTraTonKhoTongChoYeuCau(maPhieuYeuCau, maKhoTong);
            if (!string.IsNullOrWhiteSpace(loiTonKho))
            {
                thongBao = loiTonKho;
                return false;
            }

            int maPhieuXuat = dal.TaoPhieuXuatKhoTuYeuCau(maPhieuYeuCau, maKhoTong, maNhanVien);
            bool kq = maPhieuXuat > 0;
            thongBao = kq ? "Xuất kho thành công. Mã phiếu xuất: " + maPhieuXuat : "Chỉ có thể xuất kho cho phiếu yêu cầu đang Chờ xử lý";
            return kq;
        }

        private bool KiemTraNguyenLieu(ET_NguyenLieu et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenNguyenLieu))
            {
                thongBao = "Tên nguyên liệu không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.DonViTinh))
            {
                thongBao = "Đơn vị tính không được rỗng";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.Loai))
            {
                thongBao = "Loại nguyên liệu không được rỗng";
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool KiemTraKhoTong(ET_KhoTong et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenKho))
            {
                thongBao = "Tên kho tổng không được rỗng";
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool KiemTraPhieuYeuCauNguyenLieu(ET_PhieuYeuCauNguyenLieu et, out string thongBao)
        {
            if (et.MaChiNhanh <= 0)
            {
                thongBao = "Vui lòng chọn chi nhánh yêu cầu";
                return false;
            }

            if (et.ChiTiet == null || et.ChiTiet.Count == 0)
            {
                thongBao = "Phiếu yêu cầu phải có ít nhất một nguyên liệu";
                return false;
            }

            HashSet<int> nguyenLieuDaChon = new HashSet<int>();
            foreach (ET_ChiTietYeuCauNguyenLieu item in et.ChiTiet)
            {
                if (item.MaNguyenLieu <= 0)
                {
                    thongBao = "Chi tiết phiếu yêu cầu có nguyên liệu không hợp lệ";
                    return false;
                }

                if (item.SoLuongYeuCau <= 0)
                {
                    thongBao = "Số lượng yêu cầu phải lớn hơn 0";
                    return false;
                }

                if (nguyenLieuDaChon.Contains(item.MaNguyenLieu))
                {
                    thongBao = "Một nguyên liệu không được yêu cầu lặp lại trong cùng phiếu";
                    return false;
                }

                nguyenLieuDaChon.Add(item.MaNguyenLieu);
            }

            thongBao = "";
            return true;
        }
    }
}
