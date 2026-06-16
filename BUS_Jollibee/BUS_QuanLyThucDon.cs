using System;
using System.Collections.Generic;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_QuanLyThucDon
    {
        private readonly DAL_QuanLyThucDon dal = new DAL_QuanLyThucDon();

        public List<ET_DanhMucMonAn> LayDanhSachDanhMuc()
        {
            return dal.LayDanhSachDanhMuc();
        }

        public List<ET_DanhMucMonAn> TimKiemDanhMuc(string tuKhoa)
        {
            return dal.TimKiemDanhMuc(tuKhoa);
        }

        public bool ThemDanhMuc(ET_DanhMucMonAn et, out string thongBao)
        {
            if (!KiemTraDanhMuc(et, out thongBao))
                return false;

            if (dal.TrungTenDanhMuc(et.TenDanhMuc, 0))
            {
                thongBao = "Tên danh mục đã tồn tại";
                return false;
            }

            bool kq = dal.ThemDanhMuc(et);
            thongBao = kq ? "Thêm danh mục thành công" : "Thêm danh mục thất bại";
            return kq;
        }

        public bool SuaDanhMuc(ET_DanhMucMonAn et, out string thongBao)
        {
            if (et.MaDanhMuc <= 0)
            {
                thongBao = "Vui lòng chọn danh mục cần sửa";
                return false;
            }

            if (!KiemTraDanhMuc(et, out thongBao))
                return false;

            if (dal.TrungTenDanhMuc(et.TenDanhMuc, et.MaDanhMuc))
            {
                thongBao = "Tên danh mục đã tồn tại";
                return false;
            }

            bool kq = dal.SuaDanhMuc(et);
            thongBao = kq ? "Sửa danh mục thành công" : "Sửa danh mục thất bại";
            return kq;
        }

        public bool XoaDanhMuc(int maDanhMuc, out string thongBao)
        {
            if (maDanhMuc <= 0)
            {
                thongBao = "Vui lòng chọn danh mục cần xóa";
                return false;
            }

            if (dal.DanhMucDangCoMon(maDanhMuc))
            {
                thongBao = "Không thể xóa vì danh mục đang có món ăn";
                return false;
            }

            bool kq = dal.XoaDanhMuc(maDanhMuc);
            thongBao = kq ? "Xóa danh mục thành công" : "Xóa danh mục thất bại";
            return kq;
        }

        private bool KiemTraDanhMuc(ET_DanhMucMonAn et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenDanhMuc))
            {
                thongBao = "Tên danh mục không được rỗng";
                return false;
            }

            thongBao = "";
            return true;
        }

        public List<ET_MonAn> LayDanhSachMonAn()
        {
            return dal.LayDanhSachMonAn();
        }

        public List<ET_MonAn> TimKiemMonAn(string tuKhoa, int? maDanhMuc, string trangThai)
        {
            return dal.TimKiemMonAn(tuKhoa, maDanhMuc, trangThai);
        }

        public bool ThemMonAn(ET_MonAn et, out string thongBao)
        {
            if (!KiemTraMonAn(et, out thongBao))
                return false;

            if (dal.TrungTenMonAn(et.TenMon, 0))
            {
                thongBao = "Tên món ăn đã tồn tại";
                return false;
            }

            bool kq = dal.ThemMonAn(et);
            thongBao = kq ? "Thêm món ăn thành công" : "Thêm món ăn thất bại";
            return kq;
        }

        public bool SuaMonAn(ET_MonAn et, out string thongBao)
        {
            if (et.MaMon <= 0)
            {
                thongBao = "Vui lòng chọn món ăn cần sửa";
                return false;
            }

            if (!KiemTraMonAn(et, out thongBao))
                return false;

            if (dal.TrungTenMonAn(et.TenMon, et.MaMon))
            {
                thongBao = "Tên món ăn đã tồn tại";
                return false;
            }

            bool kq = dal.SuaMonAn(et);
            thongBao = kq ? "Sửa món ăn thành công" : "Sửa món ăn thất bại";
            return kq;
        }

        public bool XoaMonAn(int maMon, out string thongBao)
        {
            if (maMon <= 0)
            {
                thongBao = "Vui lòng chọn món ăn cần xóa";
                return false;
            }

            if (dal.MonAnDangDuocDung(maMon))
            {
                thongBao = "Không thể xóa vì món ăn đang được sử dụng";
                return false;
            }

            bool kq = dal.XoaMonAn(maMon);
            thongBao = kq ? "Xóa món ăn thành công" : "Xóa món ăn thất bại";
            return kq;
        }

        private bool KiemTraMonAn(ET_MonAn et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenMon))
            {
                thongBao = "Tên món ăn không được rỗng";
                return false;
            }

            if (et.GiaBan < 0)
            {
                thongBao = "Giá bán không được âm";
                return false;
            }

            thongBao = "";
            return true;
        }

        public List<ET_Combo> LayDanhSachCombo()
        {
            return dal.LayDanhSachCombo();
        }

        public List<ET_Combo> TimKiemCombo(string tuKhoa, string trangThai)
        {
            return dal.TimKiemCombo(tuKhoa, trangThai);
        }

        public bool ThemCombo(ET_Combo et, out string thongBao)
        {
            if (!KiemTraCombo(et, out thongBao))
                return false;

            if (dal.TrungTenCombo(et.TenCombo, 0))
            {
                thongBao = "Tên combo đã tồn tại";
                return false;
            }

            bool kq = dal.ThemCombo(et);
            thongBao = kq ? "Thêm combo thành công" : "Thêm combo thất bại";
            return kq;
        }

        public bool SuaCombo(ET_Combo et, out string thongBao)
        {
            if (et.MaCombo <= 0)
            {
                thongBao = "Vui lòng chọn combo cần sửa";
                return false;
            }

            if (!KiemTraCombo(et, out thongBao))
                return false;

            if (dal.TrungTenCombo(et.TenCombo, et.MaCombo))
            {
                thongBao = "Tên combo đã tồn tại";
                return false;
            }

            bool kq = dal.SuaCombo(et);
            thongBao = kq ? "Sửa combo thành công" : "Sửa combo thất bại";
            return kq;
        }

        public bool XoaCombo(int maCombo, out string thongBao)
        {
            if (maCombo <= 0)
            {
                thongBao = "Vui lòng chọn combo cần xóa";
                return false;
            }

            if (dal.ComboDangDuocDung(maCombo))
            {
                thongBao = "Không thể xóa vì combo đang được sử dụng";
                return false;
            }

            bool kq = dal.XoaCombo(maCombo);
            thongBao = kq ? "Xóa combo thành công" : "Xóa combo thất bại";
            return kq;
        }

        private bool KiemTraCombo(ET_Combo et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenCombo))
            {
                thongBao = "Tên combo không được rỗng";
                return false;
            }

            if (et.GiaCombo < 0)
            {
                thongBao = "Giá combo không được âm";
                return false;
            }

            thongBao = "";
            return true;
        }

        public List<ET_ChiTietCombo> LayChiTietCombo(int maCombo)
        {
            return dal.LayChiTietCombo(maCombo);
        }

        public bool LuuChiTietCombo(int maCombo, int maMon, int soLuong, out string thongBao)
        {
            if (maCombo <= 0)
            {
                thongBao = "Vui lòng chọn combo";
                return false;
            }

            if (maMon <= 0)
            {
                thongBao = "Vui lòng chọn món ăn";
                return false;
            }

            if (soLuong <= 0)
            {
                thongBao = "Số lượng phải lớn hơn 0";
                return false;
            }

            bool kq = dal.LuuChiTietCombo(maCombo, maMon, soLuong);
            thongBao = kq ? "Lưu chi tiết combo thành công" : "Lưu chi tiết combo thất bại";
            return kq;
        }

        public bool XoaChiTietCombo(int maCombo, int maMon, out string thongBao)
        {
            if (maCombo <= 0 || maMon <= 0)
            {
                thongBao = "Vui lòng chọn món trong combo cần xóa";
                return false;
            }

            bool kq = dal.XoaChiTietCombo(maCombo, maMon);
            thongBao = kq ? "Xóa món khỏi combo thành công" : "Xóa món khỏi combo thất bại";
            return kq;
        }

        public List<ET_ComboNhomTuyChon> LayNhomTuyChonTheoCombo(int maCombo)
        {
            return dal.LayNhomTuyChonTheoCombo(maCombo);
        }

        public bool LuuComboNhomTuyChon(int maCombo, int maNhom, out string thongBao)
        {
            if (maCombo <= 0)
            {
                thongBao = "Vui lòng chọn combo";
                return false;
            }

            if (maNhom <= 0)
            {
                thongBao = "Vui lòng chọn nhóm tùy chọn";
                return false;
            }

            bool kq = dal.LuuComboNhomTuyChon(maCombo, maNhom);
            thongBao = kq ? "Gắn nhóm tùy chọn cho combo thành công" : "Gắn nhóm tùy chọn thất bại";
            return kq;
        }

        public bool XoaComboNhomTuyChon(int maCombo, int maNhom, out string thongBao)
        {
            if (maCombo <= 0 || maNhom <= 0)
            {
                thongBao = "Vui lòng chọn nhóm tùy chọn cần gỡ khỏi combo";
                return false;
            }

            bool kq = dal.XoaComboNhomTuyChon(maCombo, maNhom);
            thongBao = kq ? "Gỡ nhóm tùy chọn khỏi combo thành công" : "Gỡ nhóm tùy chọn thất bại";
            return kq;
        }

        public List<ET_NhomTuyChon> LayDanhSachNhomTuyChon()
        {
            return dal.LayDanhSachNhomTuyChon();
        }

        public bool ThemNhomTuyChon(ET_NhomTuyChon et, out string thongBao)
        {
            if (!KiemTraNhomTuyChon(et, out thongBao))
                return false;

            bool kq = dal.ThemNhomTuyChon(et);
            thongBao = kq ? "Thêm nhóm tùy chọn thành công" : "Thêm nhóm tùy chọn thất bại";
            return kq;
        }

        public bool SuaNhomTuyChon(ET_NhomTuyChon et, out string thongBao)
        {
            if (et.MaNhom <= 0)
            {
                thongBao = "Vui lòng chọn nhóm tùy chọn cần sửa";
                return false;
            }

            if (!KiemTraNhomTuyChon(et, out thongBao))
                return false;

            bool kq = dal.SuaNhomTuyChon(et);
            thongBao = kq ? "Sửa nhóm tùy chọn thành công" : "Sửa nhóm tùy chọn thất bại";
            return kq;
        }

        public bool XoaNhomTuyChon(int maNhom, out string thongBao)
        {
            if (maNhom <= 0)
            {
                thongBao = "Vui lòng chọn nhóm tùy chọn cần xóa";
                return false;
            }

            if (dal.NhomTuyChonDangDuocDung(maNhom))
            {
                thongBao = "Không thể xóa vì nhóm tùy chọn đang được sử dụng";
                return false;
            }

            bool kq = dal.XoaNhomTuyChon(maNhom);
            thongBao = kq ? "Xóa nhóm tùy chọn thành công" : "Xóa nhóm tùy chọn thất bại";
            return kq;
        }

        private bool KiemTraNhomTuyChon(ET_NhomTuyChon et, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(et.TenNhom))
            {
                thongBao = "Tên nhóm tùy chọn không được rỗng";
                return false;
            }

            thongBao = "";
            return true;
        }

        public List<ET_TuyChon> LayDanhSachTuyChon(int? maNhom)
        {
            return dal.LayDanhSachTuyChon(maNhom);
        }

        public bool ThemTuyChon(ET_TuyChon et, out string thongBao)
        {
            if (!KiemTraTuyChon(et, out thongBao))
                return false;

            bool kq = dal.ThemTuyChon(et);
            thongBao = kq ? "Thêm tùy chọn thành công" : "Thêm tùy chọn thất bại";
            return kq;
        }

        public bool SuaTuyChon(ET_TuyChon et, out string thongBao)
        {
            if (et.MaTuyChon <= 0)
            {
                thongBao = "Vui lòng chọn tùy chọn cần sửa";
                return false;
            }

            if (!KiemTraTuyChon(et, out thongBao))
                return false;

            bool kq = dal.SuaTuyChon(et);
            thongBao = kq ? "Sửa tùy chọn thành công" : "Sửa tùy chọn thất bại";
            return kq;
        }

        public bool XoaTuyChon(int maTuyChon, out string thongBao)
        {
            if (maTuyChon <= 0)
            {
                thongBao = "Vui lòng chọn tùy chọn cần xóa";
                return false;
            }

            if (dal.TuyChonDangDuocDung(maTuyChon))
            {
                thongBao = "Không thể xóa vì tùy chọn đang được sử dụng";
                return false;
            }

            bool kq = dal.XoaTuyChon(maTuyChon);
            thongBao = kq ? "Xóa tùy chọn thành công" : "Xóa tùy chọn thất bại";
            return kq;
        }

        private bool KiemTraTuyChon(ET_TuyChon et, out string thongBao)
        {
            if (et.MaNhom <= 0)
            {
                thongBao = "Vui lòng chọn nhóm tùy chọn";
                return false;
            }

            if (string.IsNullOrWhiteSpace(et.TenTuyChon))
            {
                thongBao = "Tên tùy chọn không được rỗng";
                return false;
            }

            if (et.GiaBoSung < 0)
            {
                thongBao = "Giá bổ sung không được âm";
                return false;
            }

            thongBao = "";
            return true;
        }

        public List<ET_NguyenLieu> LayDanhSachNguyenLieu()
        {
            return dal.LayDanhSachNguyenLieu();
        }

        public List<ET_DinhMucNguyenLieu> LayDanhSachDinhMucNguyenLieu()
        {
            return dal.LayDanhSachDinhMucNguyenLieu();
        }

        public List<ET_DinhMucNguyenLieu> TimKiemDinhMucNguyenLieu(string tuKhoa, string loaiDoiTuong, int maMon, int maCombo, int maNguyenLieu)
        {
            return dal.TimKiemDinhMucNguyenLieu(tuKhoa, loaiDoiTuong, maMon, maCombo, maNguyenLieu);
        }

        public bool ThemDinhMucNguyenLieu(ET_DinhMucNguyenLieu et, out string thongBao)
        {
            if (!KiemTraDinhMucNguyenLieu(et, out thongBao))
                return false;

            if (dal.TrungDinhMucNguyenLieu(et))
            {
                thongBao = "Nguyên liệu này đã có định mức cho món/combo đã chọn";
                return false;
            }

            bool kq = dal.ThemDinhMucNguyenLieu(et);
            thongBao = kq ? "Thêm định mức nguyên liệu thành công" : "Thêm định mức nguyên liệu thất bại";
            return kq;
        }

        public bool SuaDinhMucNguyenLieu(ET_DinhMucNguyenLieu et, out string thongBao)
        {
            if (et.MaDinhMuc <= 0)
            {
                thongBao = "Vui lòng chọn định mức cần sửa";
                return false;
            }

            if (!KiemTraDinhMucNguyenLieu(et, out thongBao))
                return false;

            if (dal.TrungDinhMucNguyenLieu(et))
            {
                thongBao = "Nguyên liệu này đã có định mức cho món/combo đã chọn";
                return false;
            }

            bool kq = dal.SuaDinhMucNguyenLieu(et);
            thongBao = kq ? "Sửa định mức nguyên liệu thành công" : "Sửa định mức nguyên liệu thất bại";
            return kq;
        }

        public bool XoaDinhMucNguyenLieu(int maDinhMuc, out string thongBao)
        {
            if (maDinhMuc <= 0)
            {
                thongBao = "Vui lòng chọn định mức cần xóa";
                return false;
            }

            bool kq = dal.XoaDinhMucNguyenLieu(maDinhMuc);
            thongBao = kq ? "Xóa định mức nguyên liệu thành công" : "Xóa định mức nguyên liệu thất bại";
            return kq;
        }

        private bool KiemTraDinhMucNguyenLieu(ET_DinhMucNguyenLieu et, out string thongBao)
        {
            bool coMon = et.MaMon.HasValue && et.MaMon.Value > 0;
            bool coCombo = et.MaCombo.HasValue && et.MaCombo.Value > 0;

            if (coMon == coCombo)
            {
                thongBao = "Mỗi định mức phải chọn đúng một loại: món ăn hoặc combo";
                return false;
            }

            if (et.MaNguyenLieu <= 0)
            {
                thongBao = "Vui lòng chọn nguyên liệu";
                return false;
            }

            if (et.SoLuongTieuHao <= 0)
            {
                thongBao = "Số lượng tiêu hao phải lớn hơn 0";
                return false;
            }

            thongBao = "";
            return true;
        }
    }
}
