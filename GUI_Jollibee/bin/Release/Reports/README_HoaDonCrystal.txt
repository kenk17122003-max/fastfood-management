Crystal Report hoa don ban hang
================================

Trang thai hien tai
-------------------
App da co:
  - frmInHoaDonCrystal de load report.
  - HoaDonBanHangDataSet.xsd de lam nguon du lieu thiet ke.
  - Fallback preview tam khi chua co file .rpt.

File report that su can tao trong Visual Studio:
  HoaDonBanHang.rpt

Duong dan dung de app tu load:
  GUI_Jollibee\Reports\HoaDonBanHang.rpt

Nguon du lieu de thiet ke report:
  GUI_Jollibee\Reports\HoaDonBanHangDataSet.xsd

Ten bang/cot app se do du lieu vao report:

1. HoaDon
   MaDonHang, NgayLap, TenChiNhanh, TenNhanVien,
   TenKhachHang, DienThoaiKhachHang,
   LoaiDonHang, KenhDatHang, GhiChuNhanDien,
   SDTGiaoHang, DiaChiGiaoHang,
   MaPhieuDatTiec, TenBeDatTiec,
   TongTienGoc, GiamGia, TongThanhToan,
   TongDaThanhToan, ConLai,
   TrangThaiDonHang, TrangThaiThanhToan, ThoiGianIn

2. ChiTietHoaDon
   MaDonHang, STT, LoaiSanPham, TenSanPham,
   TuyChon, SoLuong, DonGia, ThanhTien

3. ThanhToanHoaDon
   MaDonHang, MaThanhToan, PhuongThuc,
   SoTien, ThoiGian, TrangThai

Sau khi tao .rpt:
  - Add vao project GUI_Jollibee.
  - Set Copy to Output Directory = Copy if newer.
  - Build lai app.

Cach tao HoaDonBanHang.rpt trong Visual Studio
----------------------------------------------
1. Cai Crystal Reports for Visual Studio neu may chua co.
2. Mo solution Jollibee.sln bang Visual Studio.
3. Chuot phai project GUI_Jollibee > Add > New Item.
4. Chon Crystal Report, dat ten:
     HoaDonBanHang.rpt
5. Neu wizard hoi cach tao report:
     Using the Report Wizard
6. O buoc chon data source:
     More Data Sources > ADO.NET (XML)
     chon file:
       GUI_Jollibee\Reports\HoaDonBanHangDataSet.xsd
7. Them 3 table vao report:
     HoaDon
     ChiTietHoaDon
     ThanhToanHoaDon
8. Layout de xuat:
     Report Header:
       JOLLIBEE - HOA DON BAN HANG
       MaDonHang, NgayLap, TenChiNhanh, TenNhanVien
       TenKhachHang, DienThoaiKhachHang
     Details:
       STT, TenSanPham, TuyChon, SoLuong, DonGia, ThanhTien
     Report Footer:
       TongTienGoc, GiamGia, TongThanhToan, TongDaThanhToan, ConLai
       PhuongThuc thanh toan tu bang ThanhToanHoaDon
9. Sau khi tao xong, chon file HoaDonBanHang.rpt trong Solution Explorer:
     Build Action = Content
     Copy to Output Directory = Copy if newer
10. Build lai project GUI_Jollibee.

Luu y
-----
- Khong tao file .rpt gia bang text. Crystal se load hong.
- Neu chua co .rpt, nut In HD se mo preview tam de kiem tra du lieu hoa don.
- Khi co .rpt that, app se uu tien mo Crystal Report viewer.
