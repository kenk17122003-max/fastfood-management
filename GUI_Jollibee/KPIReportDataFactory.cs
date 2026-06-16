using System;
using System.Collections.Generic;
using System.Data;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public static class KPIReportDataFactory
    {
        public const string DataSetName = "KPIReportDataSet";

        public static DataSet Create(
            DateTime tuNgay,
            DateTime denNgay,
            int maChiNhanh,
            decimal nguongTon,
            int topSanPham)
        {
            BUS_BaoCaoKPI bus = new BUS_BaoCaoKPI();
            DataSet dataSet = CreateSchema();

            string tenChiNhanh = GetTenChiNhanh(bus, maChiNhanh);
            ET_BaoCaoTongQuan tongQuan = bus.LayTongQuan(tuNgay, denNgay, maChiNhanh);
            AddTongQuan(dataSet.Tables["BaoCaoTongQuan"], tuNgay, denNgay, tenChiNhanh, tongQuan);
            AddDoanhThuNgay(dataSet.Tables["DoanhThuNgay"], bus.LayDoanhThuTheoNgay(tuNgay, denNgay, maChiNhanh));
            AddKPIChiNhanh(dataSet.Tables["KPIChiNhanh"], bus.LayBaoCaoChiNhanh(tuNgay, denNgay, maChiNhanh));
            AddChiPhiVanHanh(dataSet.Tables["ChiPhiVanHanh"], bus.LayChiPhiVanHanh(tuNgay, denNgay, maChiNhanh));
            AddTopSanPham(dataSet.Tables["TopSanPham"], bus.LayTopSanPham(tuNgay, denNgay, maChiNhanh, topSanPham));
            AddTonKhoCanhBao(dataSet.Tables["TonKhoCanhBao"], bus.LayTonKhoCanhBao(maChiNhanh, nguongTon));

            return dataSet;
        }

        public static DataSet CreateSchema()
        {
            DataSet dataSet = new DataSet(DataSetName);
            dataSet.Tables.Add(CreateBaoCaoTongQuanTable());
            dataSet.Tables.Add(CreateDoanhThuNgayTable());
            dataSet.Tables.Add(CreateKPIChiNhanhTable());
            dataSet.Tables.Add(CreateChiPhiVanHanhTable());
            dataSet.Tables.Add(CreateTopSanPhamTable());
            dataSet.Tables.Add(CreateTonKhoCanhBaoTable());
            return dataSet;
        }

        private static DataTable CreateBaoCaoTongQuanTable()
        {
            DataTable table = new DataTable("BaoCaoTongQuan");
            table.Columns.Add("TuNgay", typeof(DateTime));
            table.Columns.Add("DenNgay", typeof(DateTime));
            table.Columns.Add("TenChiNhanh", typeof(string));
            table.Columns.Add("DoanhThu", typeof(decimal));
            table.Columns.Add("ChiPhiVanHanh", typeof(decimal));
            table.Columns.Add("LoiNhuanTamTinh", typeof(decimal));
            table.Columns.Add("SoDon", typeof(int));
            table.Columns.Add("SoDonHoanThanh", typeof(int));
            table.Columns.Add("SoDonHuy", typeof(int));
            table.Columns.Add("GiaTriDonTrungBinh", typeof(decimal));
            table.Columns.Add("ThoiGianIn", typeof(DateTime));
            return table;
        }

        private static DataTable CreateDoanhThuNgayTable()
        {
            DataTable table = new DataTable("DoanhThuNgay");
            table.Columns.Add("Ngay", typeof(DateTime));
            table.Columns.Add("SoDon", typeof(int));
            table.Columns.Add("DoanhThu", typeof(decimal));
            return table;
        }

        private static DataTable CreateKPIChiNhanhTable()
        {
            DataTable table = new DataTable("KPIChiNhanh");
            table.Columns.Add("MaChiNhanh", typeof(int));
            table.Columns.Add("TenChiNhanh", typeof(string));
            table.Columns.Add("XepHang", typeof(int));
            table.Columns.Add("SoDon", typeof(int));
            table.Columns.Add("DoanhThu", typeof(decimal));
            table.Columns.Add("ChiPhiVanHanh", typeof(decimal));
            table.Columns.Add("LoiNhuanTamTinh", typeof(decimal));
            table.Columns.Add("ChiTieuDoanhThu", typeof(decimal));
            table.Columns.Add("TyLeDat", typeof(decimal));
            table.Columns.Add("TrangThaiKPI", typeof(string));
            table.Columns.Add("DoanhThuTrungBinhDon", typeof(decimal));
            return table;
        }

        private static DataTable CreateChiPhiVanHanhTable()
        {
            DataTable table = new DataTable("ChiPhiVanHanh");
            table.Columns.Add("MaChiNhanh", typeof(int));
            table.Columns.Add("TenChiNhanh", typeof(string));
            table.Columns.Add("Thang", typeof(int));
            table.Columns.Add("Nam", typeof(int));
            table.Columns.Add("TienDien", typeof(decimal));
            table.Columns.Add("TienNuoc", typeof(decimal));
            table.Columns.Add("TienMatBang", typeof(decimal));
            table.Columns.Add("PhiBaoTriMayLanh", typeof(decimal));
            table.Columns.Add("PhiBaoTriBep", typeof(decimal));
            table.Columns.Add("PhiLocGioDau", typeof(decimal));
            table.Columns.Add("ChiPhiKhac", typeof(decimal));
            table.Columns.Add("TongChiPhi", typeof(decimal));
            table.Columns.Add("GhiChu", typeof(string));
            return table;
        }

        private static DataTable CreateTopSanPhamTable()
        {
            DataTable table = new DataTable("TopSanPham");
            table.Columns.Add("LoaiSanPham", typeof(string));
            table.Columns.Add("TenSanPham", typeof(string));
            table.Columns.Add("SoLuongBan", typeof(int));
            table.Columns.Add("DoanhThu", typeof(decimal));
            return table;
        }

        private static DataTable CreateTonKhoCanhBaoTable()
        {
            DataTable table = new DataTable("TonKhoCanhBao");
            table.Columns.Add("TenChiNhanh", typeof(string));
            table.Columns.Add("TenNguyenLieu", typeof(string));
            table.Columns.Add("DonViTinh", typeof(string));
            table.Columns.Add("Loai", typeof(string));
            table.Columns.Add("SoLuongTon", typeof(decimal));
            table.Columns.Add("MucCanhBao", typeof(string));
            return table;
        }

        private static string GetTenChiNhanh(BUS_BaoCaoKPI bus, int maChiNhanh)
        {
            if (maChiNhanh <= 0)
                return "Tất cả chi nhánh";

            foreach (ET_ComboChiNhanh item in bus.LayDanhSachChiNhanh())
            {
                if (item.MaChiNhanh == maChiNhanh)
                    return item.TenChiNhanh;
            }

            return "Chi nhánh #" + maChiNhanh;
        }

        private static void AddTongQuan(DataTable table, DateTime tuNgay, DateTime denNgay, string tenChiNhanh, ET_BaoCaoTongQuan item)
        {
            table.Rows.Add(
                tuNgay.Date,
                denNgay.Date,
                tenChiNhanh,
                item.DoanhThu,
                item.ChiPhiVanHanh,
                item.LoiNhuanTamTinh,
                item.SoDon,
                item.SoDonHoanThanh,
                item.SoDonHuy,
                item.GiaTriDonTrungBinh,
                DateTime.Now);
        }

        private static void AddDoanhThuNgay(DataTable table, IEnumerable<ET_DoanhThuTheoNgay> items)
        {
            foreach (ET_DoanhThuTheoNgay item in items)
                table.Rows.Add(item.Ngay, item.SoDon, item.DoanhThu);
        }

        private static void AddKPIChiNhanh(DataTable table, IEnumerable<ET_BaoCaoChiNhanh> items)
        {
            foreach (ET_BaoCaoChiNhanh item in items)
            {
                table.Rows.Add(
                    item.MaChiNhanh,
                    item.TenChiNhanh,
                    item.XepHang,
                    item.SoDon,
                    item.DoanhThu,
                    item.ChiPhiVanHanh,
                    item.LoiNhuanTamTinh,
                    item.ChiTieuDoanhThu,
                    item.TyLeDat,
                    item.TrangThaiKPI,
                    item.DoanhThuTrungBinhDon);
            }
        }

        private static void AddChiPhiVanHanh(DataTable table, IEnumerable<ET_ChiPhiVanHanhBaoCao> items)
        {
            foreach (ET_ChiPhiVanHanhBaoCao item in items)
            {
                table.Rows.Add(
                    item.MaChiNhanh,
                    item.TenChiNhanh,
                    item.Thang,
                    item.Nam,
                    item.TienDien,
                    item.TienNuoc,
                    item.TienMatBang,
                    item.PhiBaoTriMayLanh,
                    item.PhiBaoTriBep,
                    item.PhiLocGioDau,
                    item.ChiPhiKhac,
                    item.TongChiPhi,
                    item.GhiChu ?? "");
            }
        }

        private static void AddTopSanPham(DataTable table, IEnumerable<ET_TopSanPhamBanChay> items)
        {
            foreach (ET_TopSanPhamBanChay item in items)
                table.Rows.Add(item.LoaiSanPham, item.TenSanPham, item.SoLuongBan, item.DoanhThu);
        }

        private static void AddTonKhoCanhBao(DataTable table, IEnumerable<ET_TonKhoCanhBao> items)
        {
            foreach (ET_TonKhoCanhBao item in items)
            {
                table.Rows.Add(
                    item.TenChiNhanh,
                    item.TenNguyenLieu,
                    item.DonViTinh,
                    item.Loai,
                    item.SoLuongTon,
                    item.MucCanhBao);
            }
        }
    }
}
