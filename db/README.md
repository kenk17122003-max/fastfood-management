# Database cho do an Jollibee

Thu muc nay chi giu cac script can thiet de cai dat database tren may khac.

## File chinh

- `QL_ChuoiJollibee_ver6_latest.sql`
  - Tao database `QL_ChuoiJollibee_ver6`.
  - Tao bang, khoa, constraint va du lieu nen tang moi nhat.
  - Da gom cac thay doi moi nhat:
    - Bang `ChiTietGoiTiecSinhNhat`.
    - Trang thai tiec `DaThanhToanDu`.
    - Khuyen mai chi con `PhanTram` va `SoTien`; loai `TangMon` da bo khoi ban demo.
    - Khong con bang nha cung cap hoac phieu nhap kho tong, vi luong kho demo chi cong ton kho tong truc tiep va xuat theo yeu cau chi nhanh.

## File seed

- `02_seed_tai_khoan_test.sql`: tao tai khoan test.
- `03_seed_du_lieu_mau_demo.sql`: tao du lieu mau demo cho cac module.

## Thu tu chay khi chuyen may hoac nop do an

1. Chay `QL_ChuoiJollibee_ver6_latest.sql`.
2. Chay `02_seed_tai_khoan_test.sql`.
3. Chay `03_seed_du_lieu_mau_demo.sql`.
4. Cap nhat connection string neu ten SQL Server khac `.\SQLEXPRESS`.

Connection string mac dinh trong app:

```text
Data Source=.\SQLEXPRESS;Initial Catalog=QL_ChuoiJollibee_ver6;Integrated Security=True;Encrypt=True;TrustServerCertificate=True
```

## Ghi chu

- `QL_ChuoiJollibee_ver6.sql` cu va cac patch `ver7_*` da duoc gop vao `QL_ChuoiJollibee_ver6_latest.sql`, nen khong con giu rieng.
- Neu may dang co san database cu, nen backup roi tao lai database bang file latest de tranh lech schema.

## Tai khoan test

| Ten dang nhap | Mat khau | Vai tro |
| --- | --- | --- |
| `admin` | `123456` | Quản trị hệ thống |
| `qlcn` | `123456` | Quan ly chi nhanh |
| `nv` | `123456` | Nhan vien |
