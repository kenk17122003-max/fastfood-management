using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class ucQuanLyTiecSinhNhat : UserControl
    {
        private readonly BUS_QuanLyTiecSinhNhat bus = new BUS_QuanLyTiecSinhNhat();
        private readonly BUS_QuanLyDonHang busDonHang = new BUS_QuanLyDonHang();
        private readonly int maChiNhanhGioiHan;
        private readonly bool choPhepCapNhatGoi;
        private readonly bool choPhepCapNhatPhieu;
        private readonly bool choPhepThanhToan;

        private TabControl tabs;
        private DataGridView dgvPhieu;
        private DataGridView dgvGoi;
        private DataGridView dgvThanhToanTiecChiTiet;
        private DataGridView dgvThanhToanTiecLichSu;

        private TextBox txtTimPhieu;
        private ComboBox cboLocChiNhanh;
        private ComboBox cboLocTrangThai;
        private DateTimePicker dtpLocNgay;

        private TextBox txtMaPhieu;
        private ComboBox cboChiNhanh;
        private TextBox txtSoDienThoai;
        private Label lblKhachHang;
        private TextBox txtTenBe;
        private DateTimePicker dtpNgayToChuc;
        private ComboBox cboKhungGio;
        private NumericUpDown numSoLuongTre;
        private ComboBox cboGoiTiec;
        private CheckBox chkPhongRieng;
        private TextBox txtGhiChu;
        private ComboBox cboTrangThai;
        private Label lblTongTien;
        private Label lblThongBaoPhieu;

        private TextBox txtTimGoi;
        private TextBox txtMaGoi;
        private TextBox txtTenGoi;
        private NumericUpDown numGiaMoiTreEm;
        private TextBox txtMoTaGoi;
        private NumericUpDown numSoLuongSanPhamGoi;
        private DataGridView dgvChiTietGoi;
        private TabControl tabSanPhamGoi;
        private TextBox txtTimSanPhamGoi;
        private Label lblSanPhamGoiDangChon;
        private Label lblThongBaoGoi;
        private ComboBox cboThanhToanPhieu;
        private ComboBox cboThanhToanPhuongThuc;
        private TextBox txtSoTienThanhToanTiec;
        private Label lblThongTinThanhToanTiec;
        private Label lblThongBaoThanhToanTiec;

        private int? maKhachHangDangChon;
        private int maDonHangTiecDangChon;
        private ET_LuaChonSanPhamDonHang sanPhamGoiDangChon;
        private readonly List<ET_ChiTietGoiTiecSinhNhat> chiTietGoiTam = new List<ET_ChiTietGoiTiecSinhNhat>();
        private readonly List<ET_LuaChonSanPhamDonHang> danhSachSanPhamGoi = new List<ET_LuaChonSanPhamDonHang>();

        public ucQuanLyTiecSinhNhat(int maChiNhanhGioiHan)
        {
            this.maChiNhanhGioiHan = maChiNhanhGioiHan;

            ET_NguoiDungDangNhap user = AppSession.CurrentUser;
            choPhepCapNhatGoi = user == null || user.LaQuanLyChiNhanh;
            choPhepCapNhatPhieu = user == null || user.LaQuanLyChiNhanh;
            choPhepThanhToan = user == null || user.LaQuanLyChiNhanh || user.LaNhanVien;
            InitializeComponent();
            Load += ucQuanLyTiecSinhNhat_Load;
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Dock = DockStyle.Fill;
            AutoScroll = true;
            BackColor = JollibeeTheme.White;

            tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(CreatePhieuPage());
            tabs.TabPages.Add(CreateGoiPage());
            tabs.TabPages.Add(CreateThanhToanTiecPage());
            ApplyRoleTabs();

            Controls.Add(tabs);
            JollibeeTheme.Apply(this);
            ResumeLayout(false);
        }

        private void ApplyRoleTabs()
        {
            ET_NguoiDungDangNhap user = AppSession.CurrentUser;
            if (user == null || user.LaQuanLyChiNhanh)
                return;

            if (user.LaNhanVien)
            {
                KeepTabs("Thanh toán tiệc");
                return;
            }

            KeepTabs("Thanh toán tiệc");
        }

        private void KeepTabs(params string[] allowedTabs)
        {
            for (int i = tabs.TabPages.Count - 1; i >= 0; i--)
            {
                if (!allowedTabs.Contains(tabs.TabPages[i].Text))
                    tabs.TabPages.RemoveAt(i);
            }
        }

        private TabPage CreatePhieuPage()
        {
            TabPage page = new TabPage("Phiếu đặt tiệc");

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(14)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));

            root.Controls.Add(CreatePhieuListPanel(), 0, 0);
            root.Controls.Add(CreatePhieuFormPanel(), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private Control CreatePhieuListPanel()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Padding = new Padding(0, 0, 10, 0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            txtTimPhieu = CreateTextBox(300);
            JollibeeTheme.SetHint(txtTimPhieu, "Tìm mã, tên trẻ em, khách hàng, SĐT");

            cboLocChiNhanh = CreateComboBox(200);
            JollibeeTheme.SetHint(cboLocChiNhanh, "Tất cả chi nhánh");

            cboLocTrangThai = CreateComboBox(170);
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ xác nhận", "Đã đặt cọc", "Đã thanh toán đủ", "Hoàn thành", "Hủy" });
            cboLocTrangThai.SelectedIndex = 0;

            dtpLocNgay = new DateTimePicker
            {
                Width = 220,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "'Ngày tổ chức:' dd/MM/yyyy",
                ShowCheckBox = true,
                Checked = false,
                Margin = new Padding(0, 5, 8, 5)
            };

            Button btnTim = CreateButton("Tìm", 78);
            btnTim.Click += (sender, e) => LoadPhieuDatTiec();

            Button btnLamMoi = CreateButton("Làm mới", 96);
            btnLamMoi.Click += (sender, e) => LamMoiPhieu();

            filters.Controls.Add(txtTimPhieu);
            filters.Controls.Add(cboLocChiNhanh);
            filters.Controls.Add(cboLocTrangThai);
            filters.Controls.Add(dtpLocNgay);
            filters.Controls.Add(btnTim);
            filters.Controls.Add(btnLamMoi);

            dgvPhieu = CreateGrid();
            dgvPhieu.CellClick += dgvPhieu_CellClick;

            panel.Controls.Add(filters, 0, 0);
            panel.Controls.Add(dgvPhieu, 0, 1);
            return panel;
        }

        private Control CreatePhieuFormPanel()
        {
            GroupBox group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Thông tin đặt tiệc",
                Padding = new Padding(16, 14, 16, 14)
            };

            TableLayoutPanel form = CreateCompactTwoColumnForm();

            txtMaPhieu = CreateReadOnlyTextBox();
            cboChiNhanh = CreateComboBox(0);
            txtSoDienThoai = CreateTextBox(0);
            lblKhachHang = CreateCompactStatusLabel("Chưa liên kết khách hàng");
            txtTenBe = CreateTextBox(0);
            dtpNgayToChuc = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Short, Margin = new Padding(0, 5, 0, 5) };
            cboKhungGio = CreateComboBox(0);
            cboKhungGio.DropDownStyle = ComboBoxStyle.DropDown;
            cboKhungGio.Items.AddRange(new object[] { "09:00 - 11:00", "11:30 - 13:30", "14:00 - 16:00", "17:00 - 19:00", "19:30 - 21:30" });
            numSoLuongTre = CreateIntegerInput(1, 500);
            cboGoiTiec = CreateComboBox(0);
            cboGoiTiec.SelectedIndexChanged += (sender, e) => CapNhatTongTien();
            chkPhongRieng = new CheckBox { Dock = DockStyle.Top, Height = 26, Text = "Sử dụng phòng riêng", Margin = new Padding(0, 5, 0, 5) };
            txtGhiChu = CreateTextBox(0);
            txtGhiChu.Multiline = true;
            txtGhiChu.Height = 48;
            cboTrangThai = CreateComboBox(0);
            cboTrangThai.Items.AddRange(new object[] { "Chờ xác nhận", "Đã đặt cọc", "Đã thanh toán đủ", "Hoàn thành", "Hủy" });
            lblTongTien = CreateCompactStatusLabel("Tổng dự kiến: 0");
            lblThongBaoPhieu = CreateCompactStatusLabel("");

            numSoLuongTre.ValueChanged += (sender, e) => CapNhatTongTien();

            JollibeeTheme.SetHint(txtSoDienThoai, "Nhập SĐT để tìm khách hàng");
            JollibeeTheme.SetHint(txtTenBe, "Nhập tên trẻ em");
            JollibeeTheme.SetHint(cboKhungGio, "Chọn hoặc nhập khung giờ");
            JollibeeTheme.SetHint(txtGhiChu, "Ghi chú đặt tiệc");

            AddCompactField(form, "Mã phiếu", txtMaPhieu, 0, 0, 2);
            AddCompactField(form, "Chi nhánh tổ chức", cboChiNhanh, 0, 1, 2);
            AddCompactField(form, "Số điện thoại khách hàng", CreatePhoneSearchRow(), 0, 2, 2);
            form.Controls.Add(lblKhachHang, 0, 3);
            form.SetColumnSpan(lblKhachHang, 2);
            AddCompactField(form, "Tên trẻ em", txtTenBe, 0, 4, 1);
            AddCompactField(form, "Ngày tổ chức", dtpNgayToChuc, 1, 4, 1);
            AddCompactField(form, "Khung giờ", cboKhungGio, 0, 5, 1);
            AddCompactField(form, "Số lượng trẻ", numSoLuongTre, 1, 5, 1);
            AddCompactField(form, "Gói tiệc", cboGoiTiec, 0, 6, 2);
            chkPhongRieng.Margin = new Padding(0, 0, 8, 2);
            form.Controls.Add(chkPhongRieng, 0, 7);
            form.SetColumnSpan(chkPhongRieng, 2);
            AddCompactField(form, "Ghi chú", txtGhiChu, 0, 8, 2);
            AddCompactField(form, "Trạng thái", cboTrangThai, 0, 9, 1);
            lblTongTien.Dock = DockStyle.Fill;
            lblTongTien.Margin = new Padding(0, 24, 8, 2);
            form.Controls.Add(lblTongTien, 1, 9);
            lblThongBaoPhieu.Dock = DockStyle.Fill;
            lblThongBaoPhieu.Margin = new Padding(6, 0, 6, 0);

            TableLayoutPanel buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(0, 6, 0, 2)
            };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));

            Button btnThem = CreateButton("Thêm", 76);
            btnThem.Click += btnThemPhieu_Click;

            Button btnSua = CreateButton("Sửa", 76);
            btnSua.Click += btnSuaPhieu_Click;

            Button btnXoa = CreateButton("Xóa", 76);
            btnXoa.Click += btnXoaPhieu_Click;

            Button btnTrangThai = CreateButton("Cập nhật trạng thái", 154);
            btnTrangThai.Click += btnCapNhatTrangThai_Click;

            Button btnMoi = CreateButton("Làm mới", 92);
            btnMoi.Click += (sender, e) => ClearPhieuForm();

            ConfigureTableButton(btnThem, choPhepCapNhatPhieu);
            ConfigureTableButton(btnSua, choPhepCapNhatPhieu);
            ConfigureTableButton(btnXoa, choPhepCapNhatPhieu);
            ConfigureTableButton(btnTrangThai, choPhepCapNhatPhieu);
            ConfigureTableButton(btnMoi, true);
            buttons.Controls.Add(btnThem, 0, 0);
            buttons.Controls.Add(btnSua, 1, 0);
            buttons.Controls.Add(btnXoa, 0, 1);
            buttons.Controls.Add(btnMoi, 1, 1);
            buttons.Controls.Add(btnTrangThai, 0, 2);
            buttons.SetColumnSpan(btnTrangThai, 2);

            Panel formScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(0, 0, 4, 8)
            };
            formScroll.Controls.Add(form);

            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            content.Controls.Add(formScroll, 0, 0);
            content.Controls.Add(buttons, 0, 1);
            content.Controls.Add(lblThongBaoPhieu, 0, 2);
            group.Controls.Add(content);
            return group;
        }

        private Control CreatePhoneSearchRow()
        {
            TableLayoutPanel row = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                Height = 36,
                Margin = Padding.Empty
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));

            Button btnTim = CreateButton("Tìm KH", 84);
            btnTim.Click += btnTimKhachHang_Click;

            row.Controls.Add(txtSoDienThoai, 0, 0);
            txtSoDienThoai.Margin = new Padding(0, 2, 8, 2);
            btnTim.Margin = new Padding(0, 2, 0, 2);
            row.Controls.Add(btnTim, 1, 0);
            return row;
        }

        private TableLayoutPanel CreateCompactTwoColumnForm()
        {
            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                AutoSize = true,
                Padding = new Padding(6, 0, 6, 8)
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            return form;
        }

        private void AddCompactField(TableLayoutPanel form, string label, Control input, int column, int row, int columnSpan)
        {
            int fieldHeight = input is TextBox && ((TextBox)input).Multiline ? 88 : 66;
            TableLayoutPanel field = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Height = fieldHeight,
                MinimumSize = new Size(0, fieldHeight),
                Margin = GetCompactFieldMargin(column, columnSpan)
            };
            field.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            field.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Label fieldLabel = CreateLabel(label);
            fieldLabel.Margin = Padding.Empty;
            input.Width = 1;
            input.MinimumSize = Size.Empty;
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(0, 2, 2, 2);
            field.Controls.Add(fieldLabel, 0, 0);
            field.Controls.Add(input, 0, 1);
            form.Controls.Add(field, column, row);
            if (columnSpan > 1)
                form.SetColumnSpan(field, columnSpan);
        }

        private Padding GetCompactFieldMargin(int column, int columnSpan)
        {
            if (columnSpan > 1)
                return new Padding(0, 0, 0, 8);

            return column == 0
                ? new Padding(0, 0, 12, 8)
                : new Padding(12, 0, 0, 8);
        }

        private TabPage CreateGoiPage()
        {
            TabPage page = new TabPage("Gói tiệc");

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(14)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));

            root.Controls.Add(CreateGoiListPanel(), 0, 0);
            root.Controls.Add(CreateGoiFormPanel(), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private Control CreateGoiListPanel()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                Padding = new Padding(0, 0, 10, 0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 320F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            txtTimGoi = CreateTextBox(270);
            JollibeeTheme.SetHint(txtTimGoi, "Tìm mã, tên gói, mô tả");

            Button btnTim = CreateButton("Tìm", 78);
            btnTim.Click += (sender, e) => LoadGoiTiec();

            Button btnLamMoi = CreateButton("Làm mới", 96);
            btnLamMoi.Click += (sender, e) => LamMoiGoi();

            filters.Controls.Add(txtTimGoi);
            filters.Controls.Add(btnTim);
            filters.Controls.Add(btnLamMoi);

            dgvGoi = CreateGrid();
            dgvGoi.CellClick += dgvGoi_CellClick;

            panel.Controls.Add(filters, 0, 0);
            panel.Controls.Add(dgvGoi, 0, 1);
            return panel;
        }

        private Control CreateGoiFormPanel()
        {
            GroupBox group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Thông tin gói tiệc",
                Padding = new Padding(12)
            };

            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 10,
                Padding = new Padding(0, 0, 4, 0)
            };
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtMaGoi = CreateReadOnlyTextBox();
            txtTenGoi = CreateTextBox(0);
            numGiaMoiTreEm = CreateMoneyInput();
            txtMoTaGoi = CreateTextBox(0);
            txtMoTaGoi.Multiline = true;
            txtMoTaGoi.Height = 70;
            lblThongBaoGoi = CreateStatusLabel("");

            JollibeeTheme.SetHint(txtTenGoi, "Ví dụ: Gói sinh nhật vui vẻ");
            JollibeeTheme.SetHint(txtMoTaGoi, "Mô tả quyền lợi, trang trí...");

            form.Controls.Add(CreateLabel("Mã gói"), 0, 0);
            form.Controls.Add(txtMaGoi, 0, 1);
            form.Controls.Add(CreateLabel("Tên gói"), 0, 2);
            form.Controls.Add(txtTenGoi, 0, 3);
            form.Controls.Add(CreateLabel("Giá trên mỗi trẻ em"), 0, 4);
            form.Controls.Add(numGiaMoiTreEm, 0, 5);
            form.Controls.Add(CreateLabel("Mô tả"), 0, 6);
            form.Controls.Add(txtMoTaGoi, 0, 7);
            form.Controls.Add(CreateLabel("Món/combo trong gói"), 0, 8);
            form.Controls.Add(CreateGoiDetailEditor(), 0, 9);

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 8, 0, 0)
            };

            Button btnThem = CreateButton("Thêm", 76);
            btnThem.Click += btnThemGoi_Click;

            Button btnSua = CreateButton("Sửa", 76);
            btnSua.Click += btnSuaGoi_Click;

            Button btnXoa = CreateButton("Xóa", 76);
            btnXoa.Click += btnXoaGoi_Click;

            Button btnMoi = CreateButton("Làm mới", 92);
            btnMoi.Click += (sender, e) => ClearGoiForm();

            SetMutationButtons(buttons, choPhepCapNhatGoi, btnThem, btnSua, btnXoa);
            buttons.Controls.Add(btnMoi);

            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            content.Controls.Add(form, 0, 0);
            content.Controls.Add(buttons, 0, 1);
            content.Controls.Add(lblThongBaoGoi, 0, 2);
            group.Controls.Add(content);
            return group;
        }

        private TabPage CreateThanhToanTiecPage()
        {
            TabPage page = new TabPage("Thanh toán tiệc");

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(14)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            FlowLayoutPanel top = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            cboThanhToanPhieu = CreateComboBox(360);
            cboThanhToanPhieu.SelectedIndexChanged += cboThanhToanPhieu_SelectedIndexChanged;

            cboThanhToanPhuongThuc = CreateComboBox(140);
            cboThanhToanPhuongThuc.Items.AddRange(BUS_QuanLyDonHang.PhuongThucThanhToanHopLe.Cast<object>().ToArray());
            if (cboThanhToanPhuongThuc.Items.Count > 0)
                cboThanhToanPhuongThuc.SelectedIndex = 0;

            txtSoTienThanhToanTiec = CreateTextBox(180);
            JollibeeTheme.SetHint(txtSoTienThanhToanTiec, "Số tiền thanh toán");

            Button btnThanhToan = CreateButton("Thanh toán tiệc", 130);
            btnThanhToan.Click += btnThanhToanTiec_Click;

            Button btnLamMoi = CreateButton("Làm mới", 96);
            btnLamMoi.Click += (sender, e) => LoadThanhToanTiecPhieuCombo();

            top.Controls.Add(cboThanhToanPhieu);
            top.Controls.Add(cboThanhToanPhuongThuc);
            top.Controls.Add(txtSoTienThanhToanTiec);
            top.Controls.Add(btnThanhToan);
            if (AppSession.CurrentUser == null || AppSession.CurrentUser.LaQuanLyChiNhanh)
            {
                Button btnHoanTat = CreateButton("Hoàn tất tiệc", 120);
                btnHoanTat.Click += btnHoanTatTiec_Click;
                top.Controls.Add(btnHoanTat);
            }
            top.Controls.Add(btnLamMoi);

            lblThongTinThanhToanTiec = CreateStatusLabel("Chọn phiếu đặt tiệc để thanh toán");
            lblThongTinThanhToanTiec.Dock = DockStyle.Fill;
            lblThongBaoThanhToanTiec = CreateStatusLabel("");
            lblThongBaoThanhToanTiec.Dock = DockStyle.Fill;

            GroupBox groupChiTiet = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Chi tiết món/combo theo gói"
            };
            dgvThanhToanTiecChiTiet = CreateGrid();
            groupChiTiet.Controls.Add(dgvThanhToanTiecChiTiet);

            GroupBox groupThanhToan = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Lịch sử thanh toán"
            };
            dgvThanhToanTiecLichSu = CreateGrid();
            groupThanhToan.Controls.Add(dgvThanhToanTiecLichSu);

            root.Controls.Add(top, 0, 0);
            root.Controls.Add(lblThongTinThanhToanTiec, 0, 1);
            root.Controls.Add(lblThongBaoThanhToanTiec, 0, 2);
            root.Controls.Add(groupChiTiet, 0, 3);
            root.Controls.Add(groupThanhToan, 0, 4);

            page.Controls.Add(root);
            return page;
        }

        private Control CreateGoiDetailEditor()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));

            FlowLayoutPanel editor = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = Padding.Empty
            };

            txtTimSanPhamGoi = CreateTextBox(190);
            txtTimSanPhamGoi.Margin = new Padding(0, 4, 6, 0);
            txtTimSanPhamGoi.KeyDown += txtTimSanPhamGoi_KeyDown;
            JollibeeTheme.SetHint(txtTimSanPhamGoi, "Tìm trong tab hiện tại");

            numSoLuongSanPhamGoi = CreateIntegerInput(1, 500);
            numSoLuongSanPhamGoi.Width = 72;
            numSoLuongSanPhamGoi.Dock = DockStyle.None;

            Button btnTimSanPham = CreateButton("Tìm", 64);
            btnTimSanPham.Click += (sender, e) => RefreshSanPhamGoiTabs();

            Button btnThemChiTiet = CreateButton("Thêm món", 94);
            btnThemChiTiet.Click += btnThemChiTietGoi_Click;

            Button btnXoaChiTiet = CreateButton("Xóa dòng", 88);
            btnXoaChiTiet.Click += btnXoaChiTietGoi_Click;

            editor.Controls.Add(txtTimSanPhamGoi);
            editor.Controls.Add(btnTimSanPham);
            editor.Controls.Add(numSoLuongSanPhamGoi);
            editor.Controls.Add(btnThemChiTiet);
            editor.Controls.Add(btnXoaChiTiet);

            tabSanPhamGoi = new TabControl { Dock = DockStyle.Fill };
            tabSanPhamGoi.SelectedIndexChanged += (sender, e) => RefreshSanPhamGoiTabs();
            AddSanPhamGoiTab("Gà");
            AddSanPhamGoiTab("Cơm");
            AddSanPhamGoiTab("Combo");
            AddSanPhamGoiTab("Nước");
            AddSanPhamGoiTab("Khác");

            lblSanPhamGoiDangChon = CreateCompactStatusLabel("Chọn sản phẩm trong các tab bên trên");
            lblSanPhamGoiDangChon.Dock = DockStyle.Fill;
            lblSanPhamGoiDangChon.ForeColor = Color.DimGray;

            dgvChiTietGoi = CreateGrid();
            dgvChiTietGoi.AutoGenerateColumns = true;

            panel.Controls.Add(editor, 0, 0);
            panel.Controls.Add(tabSanPhamGoi, 0, 1);
            panel.Controls.Add(lblSanPhamGoiDangChon, 0, 2);
            panel.Controls.Add(dgvChiTietGoi, 0, 3);
            return panel;
        }

        private void ucQuanLyTiecSinhNhat_Load(object sender, EventArgs e)
        {
            try
            {
                LoadChiNhanhCombos();
                LoadGoiCombo();
                LoadSanPhamGoi();
                LoadGoiTiec();
                LoadPhieuDatTiec();
                LoadThanhToanTiecPhieuCombo();
                ClearPhieuForm();
                ClearGoiForm();
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoPhieu, "Không thể tải dữ liệu tiệc sinh nhật: " + GetUserMessage(ex), false);
            }
        }

        private void LoadChiNhanhCombos()
        {
            List<ET_ComboChiNhanh> dsChiNhanh = bus.LayDanhSachChiNhanh();

            List<ET_ComboChiNhanh> loc = new List<ET_ComboChiNhanh>();
            loc.Add(new ET_ComboChiNhanh { MaChiNhanh = 0, TenChiNhanh = "Tất cả chi nhánh" });
            foreach (ET_ComboChiNhanh cn in dsChiNhanh)
            {
                if (maChiNhanhGioiHan <= 0 || cn.MaChiNhanh == maChiNhanhGioiHan)
                    loc.Add(cn);
            }

            List<ET_ComboChiNhanh> form = new List<ET_ComboChiNhanh>();
            foreach (ET_ComboChiNhanh cn in dsChiNhanh)
            {
                if (maChiNhanhGioiHan <= 0 || cn.MaChiNhanh == maChiNhanhGioiHan)
                    form.Add(cn);
            }

            cboLocChiNhanh.DataSource = loc;
            cboLocChiNhanh.DisplayMember = "TenChiNhanh";
            cboLocChiNhanh.ValueMember = "MaChiNhanh";

            cboChiNhanh.DataSource = form;
            cboChiNhanh.DisplayMember = "TenChiNhanh";
            cboChiNhanh.ValueMember = "MaChiNhanh";
            cboChiNhanh.Enabled = maChiNhanhGioiHan <= 0;

            if (maChiNhanhGioiHan > 0)
            {
                cboLocChiNhanh.SelectedValue = maChiNhanhGioiHan;
                cboChiNhanh.SelectedValue = maChiNhanhGioiHan;
            }
        }

        private void LoadGoiCombo()
        {
            List<ET_GoiTiecSinhNhat> dsGoi = bus.LayDanhSachGoiTiec();
            dsGoi.Insert(0, new ET_GoiTiecSinhNhat { MaGoi = 0, TenGoi = "Không chọn gói", GiaTrenMoiTreEm = 0 });
            cboGoiTiec.DataSource = dsGoi;
            cboGoiTiec.DisplayMember = "TenGoi";
            cboGoiTiec.ValueMember = "MaGoi";
        }

        private void LoadPhieuDatTiec()
        {
            int maChiNhanh = maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : GetSelectedInt(cboLocChiNhanh);
            string trangThai = ToDbTrangThai(cboLocTrangThai.SelectedItem != null ? cboLocTrangThai.SelectedItem.ToString() : "Tất cả");
            DateTime? ngayToChuc = dtpLocNgay.Checked ? (DateTime?)dtpLocNgay.Value.Date : null;

            dgvPhieu.DataSource = bus.TimKiemPhieuDatTiec(txtTimPhieu.Text, maChiNhanh, trangThai, ngayToChuc);
            FormatPhieuGrid();
        }

        private void LoadThanhToanTiecPhieuCombo()
        {
            if (cboThanhToanPhieu == null)
                return;

            int selected = GetSelectedInt(cboThanhToanPhieu);
            List<ET_PhieuDatTiecSinhNhat> ds = bus.LayDanhSachPhieuDatTiec()
                .Where(x => x.TrangThai != "Huy" && (maChiNhanhGioiHan <= 0 || x.MaChiNhanh == maChiNhanhGioiHan))
                .OrderByDescending(x => x.NgayToChuc)
                .ThenByDescending(x => x.MaPhieuDatTiec)
                .ToList();

            ds.Insert(0, new ET_PhieuDatTiecSinhNhat { MaPhieuDatTiec = 0, TenBe = "Chọn phiếu đặt tiệc" });
            cboThanhToanPhieu.DataSource = ds;
            cboThanhToanPhieu.DisplayMember = "HienThi";
            cboThanhToanPhieu.ValueMember = "MaPhieuDatTiec";

            if (selected > 0)
                cboThanhToanPhieu.SelectedValue = selected;

            LoadThanhToanTiecDangChon();
        }

        private void LoadGoiTiec()
        {
            dgvGoi.DataSource = bus.TimKiemGoiTiec(txtTimGoi.Text);
            FormatGoiGrid();
            LoadGoiCombo();
        }

        private void LamMoiPhieu()
        {
            txtTimPhieu.Clear();
            cboLocTrangThai.SelectedIndex = 0;
            dtpLocNgay.Checked = false;
            if (maChiNhanhGioiHan > 0)
                cboLocChiNhanh.SelectedValue = maChiNhanhGioiHan;
            else
                cboLocChiNhanh.SelectedIndex = 0;

            ClearPhieuForm();
            LoadPhieuDatTiec();
        }

        private void LamMoiGoi()
        {
            txtTimGoi.Clear();
            ClearGoiForm();
            LoadGoiTiec();
        }

        private void ClearPhieuForm()
        {
            txtMaPhieu.Clear();
            if (cboChiNhanh.Items.Count > 0)
                cboChiNhanh.SelectedIndex = 0;
            if (maChiNhanhGioiHan > 0)
                cboChiNhanh.SelectedValue = maChiNhanhGioiHan;

            txtSoDienThoai.Clear();
            maKhachHangDangChon = null;
            lblKhachHang.Text = "Chưa liên kết khách hàng";
            txtTenBe.Clear();
            dtpNgayToChuc.Value = DateTime.Today;
            cboKhungGio.Text = "";
            numSoLuongTre.Value = 1;
            if (cboGoiTiec.Items.Count > 0)
                cboGoiTiec.SelectedIndex = 0;
            chkPhongRieng.Checked = false;
            txtGhiChu.Clear();
            cboTrangThai.SelectedIndex = 0;
            CapNhatTongTien();
            ShowIdlePhieuStatus();
        }

        private void ClearGoiForm()
        {
            txtMaGoi.Clear();
            txtTenGoi.Clear();
            numGiaMoiTreEm.Value = 0;
            txtMoTaGoi.Clear();
            sanPhamGoiDangChon = null;
            if (lblSanPhamGoiDangChon != null)
            {
                lblSanPhamGoiDangChon.Text = "Chọn sản phẩm trong các tab bên trên";
                lblSanPhamGoiDangChon.ForeColor = Color.DimGray;
            }
            chiTietGoiTam.Clear();
            RefreshChiTietGoiGrid();
            ShowIdleGoiStatus();
        }

        private void btnTimKhachHang_Click(object sender, EventArgs e)
        {
            ET_KhachHang khachHang = bus.TimKhachHangTheoDienThoai(txtSoDienThoai.Text);
            if (khachHang == null)
            {
                maKhachHangDangChon = null;
                lblKhachHang.Text = "Không tìm thấy khách hàng theo SĐT này";
                lblKhachHang.ForeColor = JollibeeTheme.DarkRed;
                return;
            }

            maKhachHangDangChon = khachHang.MaKhachHang;
            txtSoDienThoai.Text = khachHang.DienThoai;
            lblKhachHang.Text = "Khách hàng: " + khachHang.TenKhachHang + " - " + khachHang.DienThoai;
            lblKhachHang.ForeColor = Color.ForestGreen;
        }

        private void btnThemPhieu_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatPhieu)
                return;

            try
            {
                string thongBao;
                bool kq = bus.ThemPhieuDatTiec(ReadPhieuForm(0), out thongBao);
                ShowStatus(lblThongBaoPhieu, thongBao, kq);
                if (kq)
                {
                    ClearPhieuForm();
                    LoadPhieuDatTiec();
                }
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoPhieu, "Không thể thêm phiếu đặt tiệc: " + GetUserMessage(ex), false);
            }
        }

        private void btnSuaPhieu_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatPhieu)
                return;

            try
            {
                int maPhieu = ParseInt(txtMaPhieu.Text);
                string thongBao;
                bool kq = bus.SuaPhieuDatTiec(ReadPhieuForm(maPhieu), out thongBao);
                ShowStatus(lblThongBaoPhieu, thongBao, kq);
                if (kq)
                    LoadPhieuDatTiec();
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoPhieu, "Không thể sửa phiếu đặt tiệc: " + GetUserMessage(ex), false);
            }
        }

        private void btnCapNhatTrangThai_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatPhieu)
                return;

            try
            {
                int maPhieu = ParseInt(txtMaPhieu.Text);
                string trangThai = ToDbTrangThai(cboTrangThai.SelectedItem != null ? cboTrangThai.SelectedItem.ToString() : "");
                string thongBao;
                bool kq = bus.CapNhatTrangThaiPhieu(maPhieu, trangThai, out thongBao);
                ShowStatus(lblThongBaoPhieu, thongBao, kq);
                if (kq)
                    LoadPhieuDatTiec();
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoPhieu, "Không thể cập nhật trạng thái: " + GetUserMessage(ex), false);
            }
        }

        private void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatPhieu)
                return;

            int maPhieu = ParseInt(txtMaPhieu.Text);
            string trangThai = ToDbTrangThai(cboTrangThai.SelectedItem != null ? cboTrangThai.SelectedItem.ToString() : "");
            if (maPhieu <= 0)
            {
                ShowStatus(lblThongBaoPhieu, "Vui lòng chọn phiếu đặt tiệc cần xóa", false);
                return;
            }

            if (MessageBox.Show("Xóa phiếu đặt tiệc đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string thongBao;
                bool kq = bus.XoaPhieuDatTiec(maPhieu, trangThai, out thongBao);
                ShowStatus(lblThongBaoPhieu, thongBao, kq);
                if (kq)
                {
                    ClearPhieuForm();
                    LoadPhieuDatTiec();
                }
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoPhieu, "Không thể xóa phiếu đặt tiệc: " + GetUserMessage(ex), false);
            }
        }

        private void btnThemGoi_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatGoi)
                return;

            try
            {
                string thongBao;
                bool kq = bus.ThemGoiTiec(ReadGoiForm(0), out thongBao);
                ShowStatus(lblThongBaoGoi, thongBao, kq);
                if (kq)
                {
                    ClearGoiForm();
                    LoadGoiTiec();
                }
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoGoi, "Không thể thêm gói tiệc: " + GetUserMessage(ex), false);
            }
        }

        private void btnSuaGoi_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatGoi)
                return;

            try
            {
                int maGoi = ParseInt(txtMaGoi.Text);
                string thongBao;
                bool kq = bus.SuaGoiTiec(ReadGoiForm(maGoi), out thongBao);
                ShowStatus(lblThongBaoGoi, thongBao, kq);
                if (kq)
                    LoadGoiTiec();
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoGoi, "Không thể sửa gói tiệc: " + GetUserMessage(ex), false);
            }
        }

        private void btnXoaGoi_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatGoi)
                return;

            int maGoi = ParseInt(txtMaGoi.Text);
            if (maGoi <= 0)
            {
                ShowStatus(lblThongBaoGoi, "Vui lòng chọn gói tiệc cần xóa", false);
                return;
            }

            if (MessageBox.Show("Xóa gói tiệc đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string thongBao;
                bool kq = bus.XoaGoiTiec(maGoi, out thongBao);
                ShowStatus(lblThongBaoGoi, thongBao, kq);
                if (kq)
                {
                    ClearGoiForm();
                    LoadGoiTiec();
                    LoadPhieuDatTiec();
                }
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoGoi, "Không thể xóa gói tiệc: " + GetUserMessage(ex), false);
            }
        }

        private ET_PhieuDatTiecSinhNhat ReadPhieuForm(int maPhieu)
        {
            int maGoi = GetSelectedInt(cboGoiTiec);
            return new ET_PhieuDatTiecSinhNhat
            {
                MaPhieuDatTiec = maPhieu,
                MaChiNhanh = maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : GetSelectedInt(cboChiNhanh),
                MaKhachHang = maKhachHangDangChon,
                TenBe = txtTenBe.Text,
                NgayToChuc = dtpNgayToChuc.Value.Date,
                KhungGio = cboKhungGio.Text,
                SoLuongTre = (int)numSoLuongTre.Value,
                MaGoiTiec = maGoi > 0 ? (int?)maGoi : null,
                CoSuDungPhongRieng = chkPhongRieng.Checked,
                GhiChu = txtGhiChu.Text,
                TrangThai = ToDbTrangThai(cboTrangThai.SelectedItem != null ? cboTrangThai.SelectedItem.ToString() : "Chờ xác nhận")
            };
        }

        private ET_GoiTiecSinhNhat ReadGoiForm(int maGoi)
        {
            return new ET_GoiTiecSinhNhat
            {
                MaGoi = maGoi,
                TenGoi = txtTenGoi.Text,
                GiaTrenMoiTreEm = numGiaMoiTreEm.Value,
                MoTa = txtMoTaGoi.Text,
                ChiTiet = chiTietGoiTam.Select(CloneChiTietGoi).ToList()
            };
        }

        private void dgvPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPhieu.Rows[e.RowIndex].DataBoundItem == null)
                return;

            ET_PhieuDatTiecSinhNhat phieu = dgvPhieu.Rows[e.RowIndex].DataBoundItem as ET_PhieuDatTiecSinhNhat;
            if (phieu == null)
                return;

            txtMaPhieu.Text = phieu.MaPhieuDatTiec.ToString();
            cboChiNhanh.SelectedValue = phieu.MaChiNhanh;
            maKhachHangDangChon = phieu.MaKhachHang;
            txtSoDienThoai.Text = phieu.DienThoaiKhachHang;
            lblKhachHang.Text = phieu.MaKhachHang.HasValue ? "Khách hàng: " + phieu.TenKhachHang + " - " + phieu.DienThoaiKhachHang : "Chưa liên kết khách hàng";
            lblKhachHang.ForeColor = phieu.MaKhachHang.HasValue ? Color.ForestGreen : JollibeeTheme.DarkRed;
            txtTenBe.Text = phieu.TenBe;
            dtpNgayToChuc.Value = phieu.NgayToChuc == DateTime.MinValue ? DateTime.Today : phieu.NgayToChuc;
            cboKhungGio.Text = phieu.KhungGio;
            numSoLuongTre.Value = Math.Max(numSoLuongTre.Minimum, Math.Min(numSoLuongTre.Maximum, phieu.SoLuongTre));
            cboGoiTiec.SelectedValue = phieu.MaGoiTiec.GetValueOrDefault();
            chkPhongRieng.Checked = phieu.CoSuDungPhongRieng;
            txtGhiChu.Text = phieu.GhiChu;
            SelectComboText(cboTrangThai, ToDisplayTrangThai(phieu.TrangThai));
            CapNhatTongTien();
        }

        private void dgvGoi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvGoi.Rows[e.RowIndex].DataBoundItem == null)
                return;

            ET_GoiTiecSinhNhat goi = dgvGoi.Rows[e.RowIndex].DataBoundItem as ET_GoiTiecSinhNhat;
            if (goi == null)
                return;

            txtMaGoi.Text = goi.MaGoi.ToString();
            txtTenGoi.Text = goi.TenGoi;
            numGiaMoiTreEm.Value = Math.Max(numGiaMoiTreEm.Minimum, Math.Min(numGiaMoiTreEm.Maximum, goi.GiaTrenMoiTreEm));
            txtMoTaGoi.Text = goi.MoTa;
            chiTietGoiTam.Clear();
            chiTietGoiTam.AddRange(bus.LayChiTietGoiTiec(goi.MaGoi));
            RefreshChiTietGoiGrid();
        }

        private void CapNhatTongTien()
        {
            ET_GoiTiecSinhNhat goi = cboGoiTiec.SelectedItem as ET_GoiTiecSinhNhat;
            decimal gia = goi != null ? goi.GiaTrenMoiTreEm : 0;
            decimal tong = gia * numSoLuongTre.Value;
            lblTongTien.Text = "Tổng dự kiến: " + tong.ToString("N0") + " đ";
        }

        private void cboThanhToanPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadThanhToanTiecDangChon();
        }

        private void LoadThanhToanTiecDangChon()
        {
            if (cboThanhToanPhieu == null || dgvThanhToanTiecChiTiet == null || dgvThanhToanTiecLichSu == null)
                return;

            int maPhieu = GetSelectedInt(cboThanhToanPhieu);
            maDonHangTiecDangChon = 0;

            if (maPhieu <= 0)
            {
                dgvThanhToanTiecChiTiet.DataSource = new List<ET_ChiTietDonHang>();
                FormatThanhToanTiecChiTietGrid();
                dgvThanhToanTiecLichSu.DataSource = new List<ET_ThanhToan>();
                FormatThanhToanTiecGrid();
                txtSoTienThanhToanTiec.Text = "";
                lblThongTinThanhToanTiec.Text = "Chọn phiếu đặt tiệc để thanh toán";
                return;
            }

            ET_PhieuDatTiecSinhNhat phieu = cboThanhToanPhieu.SelectedItem as ET_PhieuDatTiecSinhNhat;
            if (phieu == null)
                return;

            ET_DonHang donHang = busDonHang.LayDonHangTheoPhieuDatTiec(maPhieu);
            List<ET_ThanhToan> thanhToan = new List<ET_ThanhToan>();
            List<ET_ChiTietDonHang> chiTiet;
            decimal tongCanThu = phieu.TongTienDuKien;

            if (donHang != null)
            {
                maDonHangTiecDangChon = donHang.MaDonHang;
                tongCanThu = donHang.TongThanhToan;
                chiTiet = busDonHang.LayChiTietDonHang(donHang.MaDonHang);
                thanhToan = busDonHang.LayThanhToanTheoDonHang(donHang.MaDonHang);
            }
            else
            {
                chiTiet = TaoChiTietDonHangTuGoi(phieu);
            }

            decimal daThanhToan = thanhToan.Where(x => x.TrangThai == "ThanhCong").Sum(x => x.SoTien);
            decimal conLai = Math.Max(0, tongCanThu - daThanhToan);

            dgvThanhToanTiecChiTiet.DataSource = chiTiet;
            FormatThanhToanTiecChiTietGrid();
            dgvThanhToanTiecLichSu.DataSource = thanhToan;
            FormatThanhToanTiecGrid();

            txtSoTienThanhToanTiec.Text = conLai > 0 ? conLai.ToString("N0") : "0";
            lblThongTinThanhToanTiec.Text =
                "Phiếu #" + phieu.MaPhieuDatTiec +
                " - " + phieu.TenBe +
                " | Gói: " + (string.IsNullOrWhiteSpace(phieu.TenGoi) ? "Chưa chọn" : phieu.TenGoi) +
                " | Số trẻ: " + phieu.SoLuongTre +
                " | Cần thu: " + tongCanThu.ToString("N0") +
                " | Đã thu: " + daThanhToan.ToString("N0") +
                " | Còn lại: " + conLai.ToString("N0") +
                (donHang == null ? " | Chưa tạo đơn" : " | Đơn #" + donHang.MaDonHang);

            if (donHang == null && phieu.MaGoiTiec.HasValue && phieu.MaGoiTiec.Value > 0 && chiTiet.Count == 0)
                ShowStatus(lblThongBaoThanhToanTiec, "Gói tiệc này chưa khai báo món/combo. Vào tab Gói tiệc để thêm chi tiết trước khi thanh toán.", false);
            else
                ShowStatus(lblThongBaoThanhToanTiec, "", true);
        }

        private List<ET_ChiTietDonHang> TaoChiTietDonHangTuGoi(ET_PhieuDatTiecSinhNhat phieu)
        {
            List<ET_ChiTietDonHang> result = new List<ET_ChiTietDonHang>();
            if (phieu == null || !phieu.MaGoiTiec.HasValue || phieu.SoLuongTre <= 0)
                return result;

            List<ET_ChiTietGoiTiecSinhNhat> chiTietGoi = bus.LayChiTietGoiTiec(phieu.MaGoiTiec.Value);
            if (chiTietGoi.Count == 0)
                return result;

            decimal tongGoi = Math.Max(0, phieu.GiaTrenMoiTreEm * phieu.SoLuongTre);
            decimal tongGiaGoc = chiTietGoi.Sum(x => x.GiaGoc * x.SoLuong * phieu.SoLuongTre);
            decimal tongDaPhanBo = 0;

            for (int i = 0; i < chiTietGoi.Count; i++)
            {
                ET_ChiTietGoiTiecSinhNhat item = chiTietGoi[i];
                int soLuong = item.SoLuong * phieu.SoLuongTre;
                decimal thanhTien;

                if (i == chiTietGoi.Count - 1)
                {
                    thanhTien = Math.Max(0, tongGoi - tongDaPhanBo);
                }
                else if (tongGiaGoc > 0)
                {
                    decimal giaGocDong = item.GiaGoc * soLuong;
                    thanhTien = Math.Round(tongGoi * giaGocDong / tongGiaGoc, 0);
                    tongDaPhanBo += thanhTien;
                }
                else
                {
                    thanhTien = Math.Round(tongGoi / chiTietGoi.Count, 0);
                    tongDaPhanBo += thanhTien;
                }

                ET_ChiTietDonHang detail = new ET_ChiTietDonHang
                {
                    MaMon = item.LoaiSanPham == "Món ăn" ? item.MaMon : null,
                    TenMon = item.LoaiSanPham == "Món ăn" ? item.TenMon : "",
                    MaCombo = item.LoaiSanPham == "Combo" ? item.MaCombo : null,
                    TenCombo = item.LoaiSanPham == "Combo" ? item.TenCombo : "",
                    SoLuong = soLuong,
                    DonGia = soLuong > 0 ? Math.Round(thanhTien / soLuong, 2) : 0,
                    ThanhTien = thanhTien
                };
                detail.CapNhatTenSanPham();
                result.Add(detail);
            }

            return result;
        }

        private void btnThanhToanTiec_Click(object sender, EventArgs e)
        {
            if (!choPhepThanhToan)
                return;

            ET_PhieuDatTiecSinhNhat phieu = cboThanhToanPhieu.SelectedItem as ET_PhieuDatTiecSinhNhat;
            if (phieu == null || phieu.MaPhieuDatTiec <= 0)
            {
                ShowStatus(lblThongBaoThanhToanTiec, "Vui lòng chọn phiếu đặt tiệc cần thanh toán", false);
                return;
            }

            if (!TryGetMoney(txtSoTienThanhToanTiec.Text, out decimal soTien) || soTien <= 0)
            {
                ShowStatus(lblThongBaoThanhToanTiec, "Số tiền thanh toán phải lớn hơn 0", false);
                return;
            }

            try
            {
                ET_DonHang donHang = busDonHang.LayDonHangTheoPhieuDatTiec(phieu.MaPhieuDatTiec);
                int maDonHang = donHang != null ? donHang.MaDonHang : 0;
                decimal tongCanThu = donHang != null ? donHang.TongThanhToan : phieu.TongTienDuKien;
                decimal daThanhToan = donHang != null ? busDonHang.TinhTongDaThanhToan(donHang.MaDonHang) : 0;
                decimal conLai = Math.Max(0, tongCanThu - daThanhToan);
                List<ET_ChiTietDonHang> chiTietTaoMoi = null;
                List<ET_ChiTietDonHang> previewChiTiet;

                if (conLai <= 0)
                {
                    ShowStatus(lblThongBaoThanhToanTiec, "Phiếu tiệc đã thanh toán đủ", false);
                    return;
                }

                if (soTien > conLai)
                {
                    ShowStatus(lblThongBaoThanhToanTiec, "Số tiền thanh toán không được vượt quá số còn lại", false);
                    txtSoTienThanhToanTiec.Text = conLai.ToString("N0");
                    return;
                }

                if (donHang == null)
                {
                    chiTietTaoMoi = TaoChiTietDonHangTuGoi(phieu);
                    if (chiTietTaoMoi.Count == 0)
                    {
                        ShowStatus(lblThongBaoThanhToanTiec, "Gói tiệc này chưa khai báo món/combo. Vào tab Gói tiệc để thêm chi tiết trước khi thanh toán.", false);
                        return;
                    }
                    previewChiTiet = chiTietTaoMoi;
                }
                else
                {
                    previewChiTiet = busDonHang.LayChiTietDonHang(maDonHang);
                }

                using (PartyPaymentPreviewForm preview = new PartyPaymentPreviewForm(phieu, previewChiTiet, GetSelectedPaymentMethod(), tongCanThu, daThanhToan, soTien))
                {
                    if (preview.ShowDialog(this) != DialogResult.OK)
                    {
                        ShowStatus(lblThongBaoThanhToanTiec, "Đã hủy xác nhận thanh toán tiệc", false);
                        return;
                    }
                }

                if (donHang == null)
                {
                    ET_DonHang et = new ET_DonHang
                    {
                        MaChiNhanh = phieu.MaChiNhanh,
                        MaKhachHang = phieu.MaKhachHang,
                        MaPhieuDatTiec = phieu.MaPhieuDatTiec,
                        MaNhanVien = AppSession.CurrentUser != null && AppSession.CurrentUser.MaNhanVien > 0 ? (int?)AppSession.CurrentUser.MaNhanVien : null,
                        LoaiDonHang = "EatIn",
                        KenhDatHang = "TaiQuay",
                        GhiChuNhanDien = "Tiệc sinh nhật #" + phieu.MaPhieuDatTiec + " - " + phieu.TenBe,
                        ChiTiet = chiTietTaoMoi
                    };

                    string thongBaoTaoDon;
                    if (!busDonHang.TaoDonHang(et, out maDonHang, out thongBaoTaoDon))
                    {
                        ShowStatus(lblThongBaoThanhToanTiec, thongBaoTaoDon, false);
                        return;
                    }
                }

                ET_ThanhToan thanhToan = new ET_ThanhToan
                {
                    MaDonHang = maDonHang,
                    PhuongThuc = GetSelectedPaymentMethod(),
                    SoTien = soTien
                };

                int maThanhToan;
                string thongBao;
                bool kq = busDonHang.TaoThanhToan(thanhToan, out maThanhToan, out thongBao);
                if (kq && phieu.TrangThai != "HoanThanh")
                    CapNhatTrangThaiPhieuSauThanhToan(phieu.MaPhieuDatTiec, maDonHang);

                ShowStatus(lblThongBaoThanhToanTiec, thongBao, kq);
                LoadPhieuDatTiec();
                LoadThanhToanTiecPhieuCombo();
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoThanhToanTiec, "Không thể thanh toán tiệc: " + GetUserMessage(ex), false);
            }
        }

        private void CapNhatTrangThaiPhieuSauThanhToan(int maPhieu, int maDonHang)
        {
            ET_DonHang donHang = busDonHang.LayDonHangTheoMa(maDonHang);
            if (donHang == null)
                return;

            decimal daThanhToan = busDonHang.TinhTongDaThanhToan(maDonHang);
            string trangThai = daThanhToan >= donHang.TongThanhToan ? "DaThanhToanDu" : "DaDatCoc";
            string thongBao;
            bus.CapNhatTrangThaiPhieu(maPhieu, trangThai, out thongBao);
        }

        private void btnHoanTatTiec_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatPhieu)
                return;

            ET_PhieuDatTiecSinhNhat phieu = cboThanhToanPhieu.SelectedItem as ET_PhieuDatTiecSinhNhat;
            if (phieu == null || phieu.MaPhieuDatTiec <= 0)
            {
                ShowStatus(lblThongBaoThanhToanTiec, "Vui lòng chọn phiếu tiệc cần hoàn tất", false);
                return;
            }

            ET_DonHang donHang = busDonHang.LayDonHangTheoPhieuDatTiec(phieu.MaPhieuDatTiec);
            if (donHang == null)
            {
                ShowStatus(lblThongBaoThanhToanTiec, "Phiếu tiệc chưa có đơn hàng để hoàn tất", false);
                return;
            }

            if (donHang.TrangThaiDonHang == "HoanThanh")
            {
                string thongBaoDaHoanTat;
                bool capNhat = bus.CapNhatTrangThaiPhieu(phieu.MaPhieuDatTiec, "HoanThanh", out thongBaoDaHoanTat);
                ShowStatus(lblThongBaoThanhToanTiec, capNhat ? "Tiệc đã ở trạng thái hoàn tất" : thongBaoDaHoanTat, capNhat);
                LoadPhieuDatTiec();
                LoadThanhToanTiecPhieuCombo();
                return;
            }

            if (donHang.TrangThaiThanhToan != "DaThanhToan")
            {
                ShowStatus(lblThongBaoThanhToanTiec, "Cần thanh toán đủ trước khi hoàn tất tiệc", false);
                return;
            }

            if (MessageBox.Show("Hoàn tất tiệc sẽ hoàn tất đơn và trừ kho chi nhánh. Tiếp tục?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string thongBaoDon;
                bool kqDon = busDonHang.CapNhatTrangThaiDonHang(donHang.MaDonHang, "HoanThanh", out thongBaoDon);
                if (!kqDon)
                {
                    ShowStatus(lblThongBaoThanhToanTiec, thongBaoDon, false);
                    return;
                }

                string thongBaoPhieu;
                bool kqPhieu = bus.CapNhatTrangThaiPhieu(phieu.MaPhieuDatTiec, "HoanThanh", out thongBaoPhieu);
                ShowStatus(lblThongBaoThanhToanTiec, kqPhieu ? "Hoàn tất tiệc và trừ kho thành công" : thongBaoPhieu, kqPhieu);
                LoadPhieuDatTiec();
                LoadThanhToanTiecPhieuCombo();
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoThanhToanTiec, "Không thể hoàn tất tiệc: " + GetUserMessage(ex), false);
            }
        }

        private string GetSelectedPaymentMethod()
        {
            return cboThanhToanPhuongThuc.SelectedItem != null ? cboThanhToanPhuongThuc.SelectedItem.ToString() : "TienMat";
        }

        private bool TryGetMoney(string text, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            string normalized = text.Replace(".", "").Replace(",", "").Replace(" ", "");
            return decimal.TryParse(normalized, out value);
        }

        private void LoadSanPhamGoi()
        {
            danhSachSanPhamGoi.Clear();
            danhSachSanPhamGoi.AddRange(bus.LayDanhSachSanPham("Món ăn"));
            danhSachSanPhamGoi.AddRange(bus.LayDanhSachSanPham("Combo"));
            RefreshSanPhamGoiTabs();
        }

        private void AddSanPhamGoiTab(string tenTab)
        {
            TabPage page = new TabPage(tenTab);
            DataGridView grid = CreateGrid();
            grid.Tag = tenTab;
            grid.CellClick += dgvSanPhamGoi_CellClick;
            grid.CellDoubleClick += dgvSanPhamGoi_CellDoubleClick;
            page.Controls.Add(grid);
            tabSanPhamGoi.TabPages.Add(page);
        }

        private void RefreshSanPhamGoiTabs()
        {
            if (tabSanPhamGoi == null)
                return;

            string tuKhoa = NormalizeSearchText(txtTimSanPhamGoi != null ? txtTimSanPhamGoi.Text : "");
            foreach (TabPage page in tabSanPhamGoi.TabPages)
            {
                DataGridView grid = page.Controls.OfType<DataGridView>().FirstOrDefault();
                if (grid == null)
                    continue;

                string nhom = page.Text;
                grid.DataSource = danhSachSanPhamGoi
                    .Where(x => GetNhomSanPhamGoi(x) == nhom)
                    .Where(x => ProductMatchesGoiSearch(x, tuKhoa))
                    .OrderBy(x => x.TenSanPham)
                    .ToList();
                ConfigureSanPhamGoiGrid(grid);
            }

            ClearSelectedGoiProductIfHidden(tuKhoa);
        }

        private void ClearSelectedGoiProductIfHidden(string tuKhoa)
        {
            if (sanPhamGoiDangChon == null)
                return;

            string nhomHienTai = tabSanPhamGoi != null && tabSanPhamGoi.SelectedTab != null
                ? tabSanPhamGoi.SelectedTab.Text
                : "";

            bool conHienThi = GetNhomSanPhamGoi(sanPhamGoiDangChon) == nhomHienTai
                && ProductMatchesGoiSearch(sanPhamGoiDangChon, tuKhoa);

            if (conHienThi)
                return;

            sanPhamGoiDangChon = null;
            if (lblSanPhamGoiDangChon != null)
            {
                lblSanPhamGoiDangChon.Text = "Chọn sản phẩm trong các tab bên trên";
                lblSanPhamGoiDangChon.ForeColor = Color.DimGray;
            }
        }

        private bool ProductMatchesGoiSearch(ET_LuaChonSanPhamDonHang item, string tuKhoa)
        {
            if (item == null || string.IsNullOrWhiteSpace(tuKhoa))
                return true;

            string ten = NormalizeSearchText(item.TenSanPham);
            string loai = NormalizeSearchText(item.LoaiSanPham);
            string hienThi = NormalizeSearchText(item.HienThi);
            string gia = item.GiaBan.ToString("0");
            return ten.Contains(tuKhoa) || loai.Contains(tuKhoa) || hienThi.Contains(tuKhoa) || gia.Contains(tuKhoa);
        }

        private string NormalizeSearchText(string text)
        {
            return RemoveVietnameseSigns(text ?? "").ToLowerInvariant().Trim();
        }

        private string RemoveVietnameseSigns(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            string normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            char[] chars = normalized
                .Where(ch => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch) != System.Globalization.UnicodeCategory.NonSpacingMark)
                .ToArray();
            return new string(chars).Replace('đ', 'd').Replace('Đ', 'D');
        }

        private string GetNhomSanPhamGoi(ET_LuaChonSanPhamDonHang item)
        {
            if (item == null)
                return "Khác";

            if (item.LoaiSanPham == "Combo")
                return "Combo";

            string ten = NormalizeSearchText(item.TenSanPham);
            if (ten.Contains("nuoc") || ten.Contains("tra") || ten.Contains("pepsi") || ten.Contains("coca") || ten.Contains("7up") || ten.Contains("soda"))
                return "Nước";

            if (ten.Contains("com") || ten.Contains("rice"))
                return "Cơm";

            if (ten.Contains("ga") || ten.Contains("chicken") || ten.Contains("dui") || ten.Contains("canh"))
                return "Gà";

            return "Khác";
        }

        private void ConfigureSanPhamGoiGrid(DataGridView grid)
        {
            if (grid == null)
                return;

            if (grid.Columns["LoaiSanPham"] != null)
            {
                grid.Columns["LoaiSanPham"].HeaderText = "Loại";
                grid.Columns["LoaiSanPham"].FillWeight = 72;
            }

            if (grid.Columns["TenSanPham"] != null)
            {
                grid.Columns["TenSanPham"].HeaderText = "Sản phẩm";
                grid.Columns["TenSanPham"].FillWeight = 170;
            }

            if (grid.Columns["GiaBan"] != null)
            {
                grid.Columns["GiaBan"].HeaderText = "Giá";
                grid.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                grid.Columns["GiaBan"].FillWeight = 82;
            }

            HideColumns(grid, "MaSanPham", "TrangThai", "HienThi");
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Visible)
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void txtTimSanPhamGoi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            RefreshSanPhamGoiTabs();
        }

        private void dgvSanPhamGoi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            SelectSanPhamGoiFromGrid(sender as DataGridView, false);
        }

        private void dgvSanPhamGoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (SelectSanPhamGoiFromGrid(sender as DataGridView, true))
                btnThemChiTietGoi_Click(sender, EventArgs.Empty);
        }

        private bool SelectSanPhamGoiFromGrid(DataGridView grid, bool silent)
        {
            if (grid == null || grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null)
                return false;

            ET_LuaChonSanPhamDonHang item = grid.CurrentRow.DataBoundItem as ET_LuaChonSanPhamDonHang;
            if (item == null)
                return false;

            sanPhamGoiDangChon = item;
            if (lblSanPhamGoiDangChon != null)
            {
                lblSanPhamGoiDangChon.Text = "Đang chọn: " + item.LoaiSanPham + " - " + item.TenSanPham + " - " + item.GiaBan.ToString("N0") + " đ";
                lblSanPhamGoiDangChon.ForeColor = Color.DimGray;
            }

            if (!silent)
                ShowStatus(lblThongBaoGoi, "Đã chọn " + item.TenSanPham + ". Nhập SL/trẻ rồi bấm Thêm món.", true);

            return true;
        }

        private void btnThemChiTietGoi_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatGoi)
                return;

            ET_LuaChonSanPhamDonHang sanPham = sanPhamGoiDangChon;
            if (sanPham == null || sanPham.MaSanPham <= 0)
            {
                ShowStatus(lblThongBaoGoi, "Vui lòng chọn món hoặc combo trong gói", false);
                return;
            }

            string loaiSanPham = sanPham.LoaiSanPham == "Combo" ? "Combo" : "Món ăn";
            int soLuong = (int)numSoLuongSanPhamGoi.Value;

            ET_ChiTietGoiTiecSinhNhat existed = chiTietGoiTam.FirstOrDefault(x =>
                x.LoaiSanPham == loaiSanPham &&
                ((loaiSanPham == "Combo" && x.MaCombo == sanPham.MaSanPham) ||
                 (loaiSanPham == "Món ăn" && x.MaMon == sanPham.MaSanPham)));

            if (existed != null)
            {
                existed.SoLuong += soLuong;
            }
            else
            {
                chiTietGoiTam.Add(new ET_ChiTietGoiTiecSinhNhat
                {
                    LoaiSanPham = loaiSanPham,
                    MaMon = loaiSanPham == "Món ăn" ? (int?)sanPham.MaSanPham : null,
                    TenMon = loaiSanPham == "Món ăn" ? sanPham.TenSanPham : "",
                    MaCombo = loaiSanPham == "Combo" ? (int?)sanPham.MaSanPham : null,
                    TenCombo = loaiSanPham == "Combo" ? sanPham.TenSanPham : "",
                    SoLuong = soLuong,
                    GiaGoc = sanPham.GiaBan
                });
            }

            RefreshChiTietGoiGrid();
            ShowStatus(lblThongBaoGoi, "Đã thêm món/combo vào gói", true);
        }

        private void btnXoaChiTietGoi_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhatGoi)
                return;

            if (dgvChiTietGoi.CurrentRow == null || dgvChiTietGoi.CurrentRow.DataBoundItem == null)
            {
                ShowStatus(lblThongBaoGoi, "Vui lòng chọn dòng món/combo cần xóa", false);
                return;
            }

            ET_ChiTietGoiTiecSinhNhat item = dgvChiTietGoi.CurrentRow.DataBoundItem as ET_ChiTietGoiTiecSinhNhat;
            if (item != null)
                chiTietGoiTam.Remove(item);

            RefreshChiTietGoiGrid();
        }

        private void RefreshChiTietGoiGrid()
        {
            if (dgvChiTietGoi == null)
                return;

            dgvChiTietGoi.DataSource = null;
            dgvChiTietGoi.DataSource = chiTietGoiTam;
            FormatChiTietGoiGrid();
        }

        private ET_ChiTietGoiTiecSinhNhat CloneChiTietGoi(ET_ChiTietGoiTiecSinhNhat item)
        {
            return new ET_ChiTietGoiTiecSinhNhat
            {
                MaChiTietGoi = item.MaChiTietGoi,
                MaGoi = item.MaGoi,
                LoaiSanPham = item.LoaiSanPham,
                MaMon = item.MaMon,
                TenMon = item.TenMon,
                MaCombo = item.MaCombo,
                TenCombo = item.TenCombo,
                SoLuong = item.SoLuong,
                GiaGoc = item.GiaGoc
            };
        }

        private TextBox CreateTextBox(int width)
        {
            TextBox textBox = JollibeeTheme.CreateSafeTextBox(width > 0 ? width : 260);
            textBox.Dock = width > 0 ? DockStyle.None : DockStyle.Top;
            return textBox;
        }

        private TextBox CreateReadOnlyTextBox()
        {
            TextBox textBox = CreateTextBox(0);
            textBox.ReadOnly = true;
            return textBox;
        }

        private ComboBox CreateComboBox(int width)
        {
            ComboBox comboBox = JollibeeTheme.CreateSafeComboBox(width > 0 ? width : 260);
            comboBox.Dock = width > 0 ? DockStyle.None : DockStyle.Top;
            return comboBox;
        }

        private NumericUpDown CreateIntegerInput(int min, int max)
        {
            return new NumericUpDown
            {
                Dock = DockStyle.Top,
                Minimum = min,
                Maximum = max,
                Height = 28,
                ThousandsSeparator = true,
                Margin = new Padding(0, 5, 8, 5)
            };
        }

        private NumericUpDown CreateMoneyInput()
        {
            return new NumericUpDown
            {
                Dock = DockStyle.Top,
                Minimum = 0,
                Maximum = 1000000000,
                DecimalPlaces = 0,
                ThousandsSeparator = true,
                Height = 28,
                Margin = new Padding(0, 5, 8, 5)
            };
        }

        private Label CreateLabel(string text)
        {
            return JollibeeTheme.CreateFieldLabel(text);
        }

        private Label CreateStatusLabel(string text)
        {
            return JollibeeTheme.CreateStatusLabel(text, 40);
        }

        private Label CreateCompactStatusLabel(string text)
        {
            return JollibeeTheme.CreateStatusLabel(text, 30);
        }

        private Button CreateButton(string text, int width)
        {
            return JollibeeTheme.CreateSafeButton(text, null, width);
        }

        private DataGridView CreateGrid()
        {
            return JollibeeTheme.CreateSafeGrid();
        }

        private void SetMutationButtons(Control parent, bool enabled, params Button[] buttons)
        {
            foreach (Button button in buttons)
            {
                button.Enabled = enabled;
                parent.Controls.Add(button);
            }
        }

        private void ConfigureTableButton(Button button, bool enabled)
        {
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(8, 4, 8, 4);
            button.Enabled = enabled;
        }

        private void ShowStatus(Label label, string text, bool success)
        {
            label.ForeColor = success ? Color.ForestGreen : JollibeeTheme.DarkRed;
            label.Text = text;
        }

        private void ShowIdlePhieuStatus()
        {
            if (choPhepCapNhatPhieu)
                ShowStatus(lblThongBaoPhieu, "", true);
            else
                ShowStatus(lblThongBaoPhieu, "Bạn chỉ có quyền xem phiếu đặt tiệc, không được thêm/sửa/xóa/cập nhật trạng thái.", false);
        }

        private void ShowIdleGoiStatus()
        {
            if (choPhepCapNhatGoi)
                ShowStatus(lblThongBaoGoi, "", true);
            else
                ShowStatus(lblThongBaoGoi, "Bạn chỉ có quyền xem gói tiệc, không được thêm/sửa/xóa.", false);
        }

        private int ParseInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }

        private int GetSelectedInt(ComboBox comboBox)
        {
            if (comboBox.SelectedValue is int)
                return (int)comboBox.SelectedValue;

            return ParseInt(comboBox.SelectedValue != null ? comboBox.SelectedValue.ToString() : "");
        }

        private void SelectComboText(ComboBox comboBox, string value)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                if (string.Equals(comboBox.Items[i].ToString(), value, StringComparison.OrdinalIgnoreCase))
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }

            if (comboBox.Items.Count > 0)
                comboBox.SelectedIndex = 0;
        }

        private void FormatPhieuGrid()
        {
            ApplyDisplayTrangThai(dgvPhieu);
            SetColumn(dgvPhieu, "MaPhieuDatTiec", "Mã phiếu", 80);
            SetColumn(dgvPhieu, "TenChiNhanh", "Chi nhánh", 150);
            SetColumn(dgvPhieu, "TenKhachHang", "Khách hàng", 130);
            SetColumn(dgvPhieu, "DienThoaiKhachHang", "SĐT", 95);
            SetColumn(dgvPhieu, "TenBe", "Tên trẻ em", 120);
            SetColumn(dgvPhieu, "NgayToChuc", "Ngày tổ chức", 115);
            SetColumn(dgvPhieu, "KhungGio", "Khung giờ", 120);
            SetColumn(dgvPhieu, "SoLuongTre", "Số trẻ", 70);
            SetColumn(dgvPhieu, "TenGoi", "Gói tiệc", 130);
            SetColumn(dgvPhieu, "TongTienDuKien", "Tổng dự kiến", 120);
            SetColumn(dgvPhieu, "CoSuDungPhongRieng", "Phòng riêng", 95);
            SetColumn(dgvPhieu, "TrangThai", "Trạng thái", 110);
            HideColumns(dgvPhieu, "MaChiNhanh", "MaKhachHang", "MaGoiTiec", "GiaTrenMoiTreEm", "GhiChu");
        }

        private void FormatGoiGrid()
        {
            SetColumn(dgvGoi, "MaGoi", "Mã gói", 80);
            SetColumn(dgvGoi, "TenGoi", "Tên gói", 180);
            SetColumn(dgvGoi, "GiaTrenMoiTreEm", "Giá/trẻ", 110);
            SetColumn(dgvGoi, "MoTa", "Mô tả", 280);
            HideColumns(dgvGoi, "ChiTiet");
        }

        private void FormatChiTietGoiGrid()
        {
            SetColumn(dgvChiTietGoi, "LoaiSanPham", "Loại", 76);
            SetColumn(dgvChiTietGoi, "TenSanPham", "Sản phẩm", 160);
            SetColumn(dgvChiTietGoi, "SoLuong", "SL/trẻ", 70);
            SetColumn(dgvChiTietGoi, "GiaGoc", "Giá gốc", 90);
            HideColumns(dgvChiTietGoi, "MaChiTietGoi", "MaGoi", "MaMon", "TenMon", "MaCombo", "TenCombo", "MaSanPham", "HienThi");
        }

        private void FormatThanhToanTiecChiTietGrid()
        {
            dgvThanhToanTiecChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SetColumnFill(dgvThanhToanTiecChiTiet, "LoaiSanPham", "Loại", 70);
            SetColumnFill(dgvThanhToanTiecChiTiet, "TenSanPham", "Sản phẩm", 200);
            SetColumnFill(dgvThanhToanTiecChiTiet, "SoLuong", "Số lượng", 70);
            SetColumnFill(dgvThanhToanTiecChiTiet, "DonGia", "Đơn giá phân bổ", 130);
            SetColumnFill(dgvThanhToanTiecChiTiet, "ThanhTien", "Thành tiền", 120);
            HideColumns(dgvThanhToanTiecChiTiet,
                "MaChiTiet", "MaDonHang", "MaMon", "TenMon", "MaCombo", "TenCombo",
                "MaTuyChon", "TenTuyChonText", "MaChiTietGoi", "MaGoi",
                "MaSanPham", "GiaGoc", "HienThi");
        }

        private void FormatThanhToanTiecGrid()
        {
            dgvThanhToanTiecLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SetColumnFill(dgvThanhToanTiecLichSu, "MaThanhToan", "Mã TT", 60);
            SetColumnFill(dgvThanhToanTiecLichSu, "MaDonHang", "Mã đơn", 60);
            SetColumnFill(dgvThanhToanTiecLichSu, "PhuongThuc", "Phương thức", 110);
            SetColumnFill(dgvThanhToanTiecLichSu, "SoTien", "Số tiền", 120);
            SetColumnFill(dgvThanhToanTiecLichSu, "ThoiGian", "Thời gian", 160);
            SetColumnFill(dgvThanhToanTiecLichSu, "TrangThai", "Trạng thái", 100);
        }

        private void SetColumn(DataGridView grid, string columnName, string headerText, int width)
        {
            if (grid.Columns[columnName] != null)
            {
                grid.Columns[columnName].HeaderText = headerText;
                grid.Columns[columnName].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                grid.Columns[columnName].Width = width;
            }
        }

        private void SetColumnFill(DataGridView grid, string columnName, string headerText, int fillWeight)
        {
            if (grid.Columns[columnName] == null) return;
            grid.Columns[columnName].HeaderText = headerText;
            grid.Columns[columnName].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[columnName].FillWeight = fillWeight;
        }

        private void HideColumns(DataGridView grid, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (grid.Columns[columnName] != null)
                    grid.Columns[columnName].Visible = false;
            }
        }

        private void ApplyDisplayTrangThai(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0 || grid.Columns["TrangThai"] == null)
                return;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Cells["TrangThai"].Value != null)
                    row.Cells["TrangThai"].Value = ToDisplayTrangThai(row.Cells["TrangThai"].Value.ToString());
            }
        }

        private string ToDbTrangThai(string trangThai)
        {
            switch (trangThai)
            {
                case "Chờ xác nhận":
                    return "ChoXacNhan";
                case "Đã đặt cọc":
                    return "DaDatCoc";
                case "Đã thanh toán đủ":
                    return "DaThanhToanDu";
                case "Hoàn thành":
                    return "HoanThanh";
                case "Hủy":
                    return "Huy";
                default:
                    return !string.IsNullOrWhiteSpace(trangThai) && trangThai.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase)
                        ? "Tất cả"
                        : trangThai;
            }
        }

        private string ToDisplayTrangThai(string trangThai)
        {
            switch (trangThai)
            {
                case "ChoXacNhan":
                    return "Chờ xác nhận";
                case "DaDatCoc":
                    return "Đã đặt cọc";
                case "DaThanhToanDu":
                    return "Đã thanh toán đủ";
                case "HoanThanh":
                    return "Hoàn thành";
                case "Huy":
                    return "Hủy";
                default:
                    return trangThai;
            }
        }

        private string GetUserMessage(Exception ex)
        {
            Exception current = ex;
            while (current.InnerException != null)
                current = current.InnerException;

            if (current.Message.IndexOf("CHECK constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Dữ liệu không đúng ràng buộc của cơ sở dữ liệu. Vui lòng kiểm tra trạng thái và các trường bắt buộc.";

            if (current.Message.IndexOf("Cannot generate SSPI context", StringComparison.OrdinalIgnoreCase) >= 0 ||
                current.Message.IndexOf("target principal name", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Không kết nối được SQL Server bằng Windows Authentication. Vui lòng kiểm tra SQL Server SQLEXPRESS và mở lại ứng dụng.";

            if (current.Message.IndexOf("network-related", StringComparison.OrdinalIgnoreCase) >= 0 ||
                current.Message.IndexOf("server was not found", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Không tìm thấy SQL Server SQLEXPRESS hoặc database QL_ChuoiJollibee_ver6. Vui lòng kiểm tra kết nối cơ sở dữ liệu.";

            return current.Message;
        }

        private class PartyPaymentPreviewForm : Form
        {
            public PartyPaymentPreviewForm(ET_PhieuDatTiecSinhNhat phieu, List<ET_ChiTietDonHang> chiTiet, string phuongThuc, decimal tongCanThu, decimal daThu, decimal thuLanNay)
            {
                decimal conLaiSauThu = Math.Max(0, tongCanThu - daThu - thuLanNay);

                Text = "Xác nhận thanh toán tiệc";
                StartPosition = FormStartPosition.CenterParent;
                Size = new Size(720, 640);
                MinimumSize = new Size(620, 560);
                Font = new Font("Segoe UI", 9F);

                TableLayoutPanel root = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 5,
                    Padding = new Padding(18)
                };
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 102F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

                Label title = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = "JOLLIBEE - XÁC NHẬN THANH TOÁN TIỆC\nKiểm tra thông tin trước khi ghi thanh toán",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = JollibeeTheme.DarkRed,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                root.Controls.Add(title, 0, 0);

                TableLayoutPanel info = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 4,
                    Padding = new Padding(0, 6, 0, 6)
                };
                info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                AddInfo(info, "Phiếu", "#" + phieu.MaPhieuDatTiec + " - " + phieu.TenBe, 0);
                AddInfo(info, "Chi nhánh", phieu.TenChiNhanh, 1);
                AddInfo(info, "Gói tiệc", phieu.TenGoi, 2);
                AddInfo(info, "Số trẻ", phieu.SoLuongTre.ToString("N0"), 3);
                AddInfo(info, "Ngày tổ chức", phieu.NgayToChuc.ToString("dd/MM/yyyy"), 4);
                AddInfo(info, "Phương thức", phuongThuc, 5);
                root.Controls.Add(info, 0, 1);

                DataGridView grid = JollibeeTheme.CreateSafeGrid();
                grid.DataSource = (chiTiet ?? new List<ET_ChiTietDonHang>()).Select(x => new
                {
                    Loại = x.LoaiSanPham,
                    Sản_phẩm = x.TenSanPham,
                    Số_lượng = x.SoLuong,
                    Đơn_giá_phân_bổ = x.DonGia,
                    Thành_tiền = x.ThanhTien
                }).ToList();
                root.Controls.Add(grid, 0, 2);

                TableLayoutPanel summary = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 3,
                    Padding = new Padding(0, 8, 0, 0)
                };
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                AddInfo(summary, "Cần thu", tongCanThu.ToString("N0"), 0, true);
                AddInfo(summary, "Đã thu", daThu.ToString("N0"), 1);
                AddInfo(summary, "Thu lần này", thuLanNay.ToString("N0"), 2, true);
                AddInfo(summary, "Còn lại sau thu", conLaiSauThu.ToString("N0"), 3, conLaiSauThu <= 0);
                root.Controls.Add(summary, 0, 3);

                FlowLayoutPanel buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = false
                };
                Button btnConfirm = JollibeeTheme.CreateSafeButton("Xác nhận thanh toán", (s, e) =>
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }, 172);
                Button btnCancel = JollibeeTheme.CreateSafeButton("Chỉnh sửa", (s, e) =>
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }, 110);
                buttons.Controls.Add(btnConfirm);
                buttons.Controls.Add(btnCancel);
                root.Controls.Add(buttons, 0, 4);

                Controls.Add(root);
            }

            private static void AddInfo(TableLayoutPanel panel, string label, string value, int index, bool highlight = false)
            {
                int row = index / 2;
                int col = index % 2;
                Label text = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = label + ": " + value,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = highlight ? JollibeeTheme.DarkRed : JollibeeTheme.Text,
                    AutoEllipsis = true,
                    Padding = new Padding(4, 0, 4, 0)
                };
                panel.Controls.Add(text, col, row);
            }
        }
    }
}
