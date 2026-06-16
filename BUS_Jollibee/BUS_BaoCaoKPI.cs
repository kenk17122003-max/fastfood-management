using System;
using System.Collections.Generic;
using DAL_Jollibee;
using ET_Jollibee;

namespace BUS_Jollibee
{
    public class BUS_BaoCaoKPI
    {
        private readonly DAL_BaoCaoKPI dal = new DAL_BaoCaoKPI();

        public List<ET_ComboChiNhanh> LayDanhSachChiNhanh()
        {
            return dal.LayDanhSachChiNhanh();
        }

        public ET_BaoCaoTongQuan LayTongQuan(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ChuanHoaKhoangNgay(ref tuNgay, ref denNgay);
            return dal.LayTongQuan(tuNgay, denNgay, maChiNhanh);
        }

        public List<ET_DoanhThuTheoNgay> LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ChuanHoaKhoangNgay(ref tuNgay, ref denNgay);
            return dal.LayDoanhThuTheoNgay(tuNgay, denNgay, maChiNhanh);
        }

        public List<ET_BaoCaoChiNhanh> LayBaoCaoChiNhanh(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ChuanHoaKhoangNgay(ref tuNgay, ref denNgay);
            return dal.LayBaoCaoChiNhanh(tuNgay, denNgay, maChiNhanh);
        }

        public List<ET_ThongKeTrangThaiDonHang> LayThongKeTrangThai(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ChuanHoaKhoangNgay(ref tuNgay, ref denNgay);
            return dal.LayThongKeTrangThai(tuNgay, denNgay, maChiNhanh);
        }

        public List<ET_TopSanPhamBanChay> LayTopSanPham(DateTime tuNgay, DateTime denNgay, int maChiNhanh, int top)
        {
            ChuanHoaKhoangNgay(ref tuNgay, ref denNgay);
            return dal.LayTopSanPham(tuNgay, denNgay, maChiNhanh, top <= 0 ? 10 : top);
        }

        public List<ET_TonKhoCanhBao> LayTonKhoCanhBao(int maChiNhanh, decimal nguongCanhBao)
        {
            if (nguongCanhBao < 0)
                nguongCanhBao = 0;

            return dal.LayTonKhoCanhBao(maChiNhanh, nguongCanhBao);
        }

        public List<ET_ChiPhiVanHanhBaoCao> LayChiPhiVanHanh(DateTime tuNgay, DateTime denNgay, int maChiNhanh)
        {
            ChuanHoaKhoangNgay(ref tuNgay, ref denNgay);
            return dal.LayChiPhiVanHanh(tuNgay, denNgay, maChiNhanh);
        }

        public List<ET_NhatKyHeThong> LayNhatKyHeThong(DateTime tuNgay, DateTime denNgay, int maChiNhanh, string tuKhoa)
        {
            ChuanHoaKhoangNgay(ref tuNgay, ref denNgay);
            return dal.LayNhatKyHeThong(tuNgay, denNgay, maChiNhanh, tuKhoa);
        }

        private void ChuanHoaKhoangNgay(ref DateTime tuNgay, ref DateTime denNgay)
        {
            tuNgay = tuNgay.Date;
            denNgay = denNgay.Date;

            if (tuNgay > denNgay)
            {
                DateTime temp = tuNgay;
                tuNgay = denNgay;
                denNgay = temp;
            }
        }
    }
}
