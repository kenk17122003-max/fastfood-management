using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class ucQuanLyDonHang : UserControl
    {
        private readonly BUS_QuanLyDonHang bus = new BUS_QuanLyDonHang();
        private readonly BindingList<ET_ChiTietDonHang> chiTietTam = new BindingList<ET_ChiTietDonHang>();
        private readonly int maChiNhanhGioiHan;
        private TableLayoutPanel rootLayoutDonHang;
        private TabControl tabMainDonHang;
        private TabControl tabChiTietDonHang;

        private DataGridView dgvDonHang;
        private DataGridView dgvChiTiet;
        private DataGridView dgvThanhToan;
        private DataGridView dgvLichSuChiTiet;
        private DataGridView dgvLichSuThanhToan;
        private DataGridView dgvLichSuNguyenLieu;
        private DataGridView dgvLichSuThaoTac;
        private Label lblRoleNotice;
        private Label lblThongBao;
        private Label lblTongTien;
        private Label lblTongCanThanhToan;
        private Label lblDaThanhToan;
        private Label lblConLai;
        private Label lblXemLaiDon;

        private TextBox txtTimKiem;
        private ComboBox cboLocChiNhanh;
        private ComboBox cboLocTrangThai;
        private ComboBox cboLocLoaiDon;
        private ComboBox cboLocKenh;
        private ComboBox cboLocCaLam;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private CheckBox chkLocNgay;

        private TextBox txtMaDonHang;
        private ComboBox cboChiNhanh;
        private TextBox txtSDTKhachHang;
        private ComboBox cboNhanVien;
        private ComboBox cboCaLam;
        private ComboBox cboTongDaiVien;
        private ComboBox cboLoaiDonHang;
        private ComboBox cboKenhDatHang;
        private TextBox txtGhiChuNhanDien;
        private TextBox txtSDTGiaoHang;
        private TextBox txtDiaChiGiaoHang;
        private ComboBox cboTrangThaiCapNhat;

        private ComboBox cboLoaiSanPham;
        private ComboBox cboSanPham;
        private NumericUpDown numSoLuong;
        private ComboBox cboTuyChonPicker;
        private ToolStripDropDown dropDownTuyChon;
        private bool dangMoTuyChon;
        private ComboBox cboPhuongThucThanhToan;
        private TextBox txtSoTienThanhToan;
        private ComboBox cboKhuyenMaiDonHang;
        private ComboBox cboVoucherDonHang;
        private Label lblDuKienKhuyenMai;
        private Label lblDuKienVoucher;
        private Button btnCapNhatTrangThai;
        private Button btnHuyDon;
        private Button btnInHoaDon;
        private TabControl tabSanPhamPOS;
        private TextBox txtTimSanPhamPOS;
        private Label lblSanPhamDangChon;
        private ET_LuaChonSanPhamDonHang sanPhamPOSDangChon;

        private int maDonHangDangChon;
        private int maKhachHangDangChon;
        private string trangThaiDonHangDangChon = "";
        private decimal tongTienGocDangChon;
        private bool dangLoadCombo;
        private bool dangDongBoUuDai;
        private bool dangDongBoKhachHang;
        private readonly List<ET_TuyChonDonHang> danhSachTuyChon = new List<ET_TuyChonDonHang>();
        private readonly List<ET_LuaChonSanPhamDonHang> danhSachSanPhamPOS = new List<ET_LuaChonSanPhamDonHang>();
        private readonly List<ET_ComboKhachHang> danhSachKhachHangDonHang = new List<ET_ComboKhachHang>();
        private readonly HashSet<int> tuyChonDangChon = new HashSet<int>();

        public ucQuanLyDonHang()
            : this(AppSession.MaChiNhanhGioiHan)
        {
        }

        public ucQuanLyDonHang(int maChiNhanhGioiHan)
        {
            this.maChiNhanhGioiHan = maChiNhanhGioiHan;
            InitializeComponent();
            BuildLayout();
            JollibeeTheme.Apply(this);
            ApplyHints();
            ApplyRolePermissions();

            if (!IsInDesignMode())
                TryLoadAll();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScroll = true;
            AutoScrollMinSize = new Size(1180, 820);
            Name = "ucQuanLyDonHang";
            Size = new Size(1200, 700);
            ResumeLayout(false);
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        private void BuildLayout()
        {
            Controls.Clear();

            rootLayoutDonHang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(8)
            };
            rootLayoutDonHang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayoutDonHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            rootLayoutDonHang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayoutDonHang.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            lblRoleNotice = JollibeeTheme.CreateNoticeLabel("", 40);
            lblRoleNotice.Dock = DockStyle.Fill;
            lblRoleNotice.Visible = false;
            rootLayoutDonHang.Controls.Add(lblRoleNotice, 0, 0);

            tabMainDonHang = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(150, 30)
            };

            TabPage tabTaoDon = new TabPage("Tạo đơn");
            dgvChiTiet = CreateGrid();
            dgvChiTiet.CellClick += dgvChiTiet_CellClick;
            TableLayoutPanel createWorkspace = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 1, Padding = new Padding(4) };
            createWorkspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            createWorkspace.Controls.Add(CreateFormPanel(), 0, 0);
            tabTaoDon.Controls.Add(createWorkspace);

            TabPage tabLichSu = new TabPage("Lịch sử đơn hàng");
            dgvDonHang = CreateGrid();
            dgvDonHang.CellClick += dgvDonHang_CellClick;
            dgvLichSuChiTiet = CreateGrid();
            dgvLichSuThanhToan = CreateGrid();
            dgvLichSuNguyenLieu = CreateGrid();
            dgvLichSuThaoTac = CreateGrid();
            tabLichSu.Controls.Add(CreateHistoryPanel());

            tabMainDonHang.TabPages.Add(tabTaoDon);
            tabMainDonHang.TabPages.Add(tabLichSu);
            rootLayoutDonHang.Controls.Add(tabMainDonHang, 0, 1);

            lblThongBao = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = JollibeeTheme.DarkRed,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rootLayoutDonHang.Controls.Add(lblThongBao, 0, 2);

            Controls.Add(rootLayoutDonHang);
        }

        private Control CreateSearchPanel()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 5,
                Padding = new Padding(4, 8, 4, 4)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            txtTimKiem = CreateTextBox(220);
            cboLocChiNhanh = CreateComboBox(190);
            cboLocTrangThai = CreateComboBox(150);
            cboLocLoaiDon = CreateComboBox(150);
            cboLocKenh = CreateComboBox(140);
            cboLocCaLam = CreateComboBox(150);
            chkLocNgay = new CheckBox { Text = "Lọc ngày", Dock = DockStyle.Fill, Height = 28, TextAlign = ContentAlignment.MiddleLeft };
            dtpTuNgay = CreateDatePicker();
            dtpDenNgay = CreateDatePicker();

            AddTrangThaiItems(cboLocTrangThai, true);
            AddLoaiDonHangItems(cboLocLoaiDon, true);
            AddKenhDatHangItems(cboLocKenh, true);
            WireSearchShortcut(txtTimKiem, btnTim_Click);

            AddFilterCell(panel, "Từ khóa", txtTimKiem, 0, 0);
            AddFilterCell(panel, "Chi nhánh", cboLocChiNhanh, 2, 0);
            AddFilterCell(panel, "Trạng thái", cboLocTrangThai, 0, 1);
            AddFilterCell(panel, "Loại", cboLocLoaiDon, 2, 1);
            AddFilterCell(panel, "Kênh", cboLocKenh, 0, 2);
            AddFilterCell(panel, "Ca", cboLocCaLam, 2, 2);

            chkLocNgay.Margin = new Padding(4, 4, 0, 0);
            panel.Controls.Add(chkLocNgay, 0, 3);
            dtpTuNgay.CustomFormat = "'Từ ngày:' dd/MM/yyyy";
            dtpTuNgay.Dock = DockStyle.Fill;
            panel.Controls.Add(dtpTuNgay, 1, 3);
            dtpDenNgay.CustomFormat = "'Đến ngày:' dd/MM/yyyy";
            dtpDenNgay.Dock = DockStyle.Fill;
            panel.SetColumnSpan(dtpDenNgay, 2);
            panel.Controls.Add(dtpDenNgay, 2, 3);

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };
            actions.Controls.Add(CreateButton("Tìm", btnTim_Click));
            actions.Controls.Add(CreateButton("Làm mới", btnLamMoi_Click));
            panel.SetColumnSpan(actions, 2);
            panel.Controls.Add(actions, 1, 4);

            return panel;
        }

        private Control CreateFormPanel()
        {
            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 11,
                Padding = new Padding(10, 12, 10, 8)
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < 6; i++)
                form.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));

            txtMaDonHang = AddTextRow(form, "Mã đơn", 0, 0, true);
            cboChiNhanh = AddComboRow(form, "Chi nhánh", 0, 1);
            cboNhanVien = AddComboRow(form, "Nhân viên", 0, 2);
            cboTongDaiVien = AddComboRow(form, "Tổng đài viên", 0, 3);

            cboLoaiDonHang = AddComboRow(form, "Loại đơn", 2, 0);
            AddLoaiDonHangItems(cboLoaiDonHang, false);
            cboKenhDatHang = AddComboRow(form, "Kênh đặt", 2, 1);
            AddKenhDatHangItems(cboKenhDatHang, false);
            cboTrangThaiCapNhat = AddComboRow(form, "Trạng thái", 2, 2);
            AddTrangThaiItems(cboTrangThaiCapNhat, false);
            cboCaLam = AddComboRow(form, "Ca làm", 2, 3);

            form.Controls.Add(CreateInlineLabel("SĐT khách"), 0, 4);
            form.Controls.Add(CreateKhachHangLookupInput(), 1, 4);
            txtGhiChuNhanDien = AddTextRow(form, "Ghi chú", 2, 4, false);
            txtSDTGiaoHang = AddTextRow(form, "SĐT giao", 0, 5, false);
            txtDiaChiGiaoHang = AddTextRow(form, "Địa chỉ", 2, 5, false);

            cboKhuyenMaiDonHang = AddComboRow(form, "Khuyến mãi", 0, 6);
            cboVoucherDonHang = AddComboRow(form, "Voucher", 2, 6);
            cboKhuyenMaiDonHang.SelectedIndexChanged += cboKhuyenMaiDonHang_SelectedIndexChanged;
            cboVoucherDonHang.SelectedIndexChanged += cboVoucherDonHang_SelectedIndexChanged;

            lblDuKienKhuyenMai = CreateMoneyLabel("Giảm dự kiến: 0");
            lblDuKienKhuyenMai.Dock = DockStyle.Fill;
            lblDuKienKhuyenMai.Margin = new Padding(6, 5, 8, 5);
            form.Controls.Add(lblDuKienKhuyenMai, 1, 7);

            lblDuKienVoucher = CreateMoneyLabel("Giảm dự kiến: 0");
            lblDuKienVoucher.Dock = DockStyle.Fill;
            lblDuKienVoucher.Margin = new Padding(6, 5, 8, 5);
            form.Controls.Add(lblDuKienVoucher, 3, 7);

            cboLoaiSanPham = CreateComboBox(160);
            cboLoaiSanPham.Items.AddRange(new object[] { "Món ăn", "Combo" });
            cboLoaiSanPham.Visible = false;
            cboSanPham = CreateComboBox(220);
            cboSanPham.Visible = false;

            numSoLuong = AddNumberRow(form, "Số lượng", 0, 8);

            form.Controls.Add(CreateInlineLabel("Tùy chọn"), 2, 8);
            form.Controls.Add(CreateTuyChonPicker(), 3, 8);

            TableLayoutPanel posWorkspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 4, 0, 4)
            };
            posWorkspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            posWorkspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            posWorkspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            posWorkspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

            Control sanPhamTabs = CreateSanPhamPOSPanel();
            posWorkspace.Controls.Add(sanPhamTabs, 0, 0);

            lblSanPhamDangChon = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Chọn sản phẩm trong các tab bên dưới",
                ForeColor = JollibeeTheme.MutedText,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Margin = new Padding(4, 0, 8, 0)
            };
            posWorkspace.Controls.Add(lblSanPhamDangChon, 0, 1);

            Control detailTabs = CreateDetailTabs();
            detailTabs.Margin = new Padding(8, 0, 0, 0);
            posWorkspace.SetRowSpan(detailTabs, 2);
            posWorkspace.Controls.Add(detailTabs, 1, 0);

            form.Controls.Add(posWorkspace, 0, 9);
            form.SetColumnSpan(posWorkspace, 4);

            TableLayoutPanel actionBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 2, 0, 0)
            };
            actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            actionBar.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            actionBar.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

            btnCapNhatTrangThai = CreateButton("Cập nhật trạng thái", btnCapNhatTrangThai_Click);
            btnHuyDon = CreateButton("Hủy đơn", btnHuyDon_Click);
            btnInHoaDon = CreateButton("In HĐ", btnInHoaDon_Click);

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0),
                Margin = new Padding(0)
            };
            buttons.Controls.AddRange(new Control[]
            {
                CreateButton("Thêm dòng", btnThemDong_Click),
                CreateButton("Xóa dòng", btnXoaDong_Click),
                CreateButton("Lưu đơn", btnLuuDon_Click),
                btnCapNhatTrangThai,
                btnHuyDon,
                btnInHoaDon,
                CreateButton("Làm mới", btnLamMoi_Click)
            });

            lblTongTien = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Tổng tiền: 0",
                ForeColor = JollibeeTheme.DarkRed,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Margin = new Padding(0, 0, 0, 2)
            };
            actionBar.Controls.Add(lblTongTien, 0, 0);
            actionBar.Controls.Add(buttons, 0, 1);
            form.Controls.Add(actionBar, 0, 10);
            form.SetColumnSpan(actionBar, 4);

            cboChiNhanh.SelectedIndexChanged += cboChiNhanh_SelectedIndexChanged;
            cboLoaiDonHang.SelectedIndexChanged += cboLoaiDonHang_SelectedIndexChanged;
            cboLoaiSanPham.SelectedIndexChanged += cboLoaiSanPham_SelectedIndexChanged;
            cboKenhDatHang.SelectedIndexChanged += cboKenhDatHang_SelectedIndexChanged;
            cboSanPham.KeyDown += PosAddLine_KeyDown;
            numSoLuong.KeyDown += PosAddLine_KeyDown;

            return CreateGroup("Tạo xử lý đơn hàng", form);
        }

        private Control CreateTuyChonPicker()
        {
            cboTuyChonPicker = CreateComboBox(240);
            cboTuyChonPicker.Dock = DockStyle.Fill;
            cboTuyChonPicker.Margin = new Padding(6, 5, 8, 5);
            cboTuyChonPicker.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTuyChonPicker.Items.Add("Không chọn");
            cboTuyChonPicker.SelectedIndex = 0;
            cboTuyChonPicker.DropDown += cboTuyChonPicker_DropDown;
            return cboTuyChonPicker;
        }

        private Control CreateKhachHangLookupInput()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94F));

            txtSDTKhachHang = CreateTextBox(170);
            txtSDTKhachHang.Dock = DockStyle.Fill;
            txtSDTKhachHang.Margin = new Padding(6, 5, 6, 5);
            txtSDTKhachHang.KeyDown += txtSDTKhachHang_KeyDown;
            txtSDTKhachHang.TextChanged += txtSDTKhachHang_TextChanged;

            Button btnTimKhachHang = CreateButton("Tìm KH", btnTimKhachHang_Click);
            btnTimKhachHang.Dock = DockStyle.Fill;
            btnTimKhachHang.Margin = new Padding(0, 4, 8, 4);

            panel.Controls.Add(txtSDTKhachHang, 0, 0);
            panel.Controls.Add(btnTimKhachHang, 1, 0);
            return panel;
        }

        private Control CreateSanPhamPOSPanel()
        {
            GroupBox group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Chọn món / combo",
                Padding = new Padding(8, 10, 8, 8)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel search = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0, 2, 0, 2)
            };
            txtTimSanPhamPOS = CreateTextBox(220);
            txtTimSanPhamPOS.Width = 220;
            txtTimSanPhamPOS.Margin = new Padding(0, 4, 6, 0);
            txtTimSanPhamPOS.KeyDown += txtTimSanPhamPOS_KeyDown;
            search.Controls.Add(txtTimSanPhamPOS);
            search.Controls.Add(CreateButton("Tìm", btnTimSanPhamPOS_Click));

            tabSanPhamPOS = new TabControl { Dock = DockStyle.Fill };
            tabSanPhamPOS.SelectedIndexChanged += tabSanPhamPOS_SelectedIndexChanged;
            AddSanPhamTab("Gà");
            AddSanPhamTab("Cơm");
            AddSanPhamTab("Combo");
            AddSanPhamTab("Nước");
            AddSanPhamTab("Khác");

            layout.Controls.Add(search, 0, 0);
            layout.Controls.Add(tabSanPhamPOS, 0, 1);
            group.Controls.Add(layout);
            return group;
        }

        private void AddSanPhamTab(string tenTab)
        {
            TabPage page = new TabPage(tenTab);
            DataGridView grid = CreateGrid();
            grid.Tag = tenTab;
            grid.CellClick += dgvSanPhamPOS_CellClick;
            grid.CellDoubleClick += dgvSanPhamPOS_CellDoubleClick;
            page.Controls.Add(grid);
            tabSanPhamPOS.TabPages.Add(page);
        }

        private void RefreshSanPhamPOSTabs()
        {
            if (tabSanPhamPOS == null)
                return;

            string tuKhoa = NormalizeSearchText(txtTimSanPhamPOS != null ? txtTimSanPhamPOS.Text : "");
            foreach (TabPage page in tabSanPhamPOS.TabPages)
            {
                DataGridView grid = page.Controls.OfType<DataGridView>().FirstOrDefault();
                if (grid == null)
                    continue;

                string nhom = page.Text;
                grid.DataSource = danhSachSanPhamPOS
                    .Where(x => GetNhomSanPhamPOS(x) == nhom)
                    .Where(x => ProductMatchesSearch(x, tuKhoa))
                    .OrderBy(x => x.TenSanPham)
                    .ToList();
                ConfigureSanPhamPOSGrid(grid);
            }

            ClearSelectedProductIfHidden(tuKhoa);
        }

        private void ClearSelectedProductIfHidden(string tuKhoa)
        {
            if (sanPhamPOSDangChon == null)
                return;

            string nhomHienTai = tabSanPhamPOS != null && tabSanPhamPOS.SelectedTab != null
                ? tabSanPhamPOS.SelectedTab.Text
                : "";

            bool conHienThi = GetNhomSanPhamPOS(sanPhamPOSDangChon) == nhomHienTai
                && ProductMatchesSearch(sanPhamPOSDangChon, tuKhoa);

            if (conHienThi)
                return;

            sanPhamPOSDangChon = null;
            if (lblSanPhamDangChon != null)
                lblSanPhamDangChon.Text = "Chọn sản phẩm trong các tab bên dưới";
        }

        private bool ProductMatchesSearch(ET_LuaChonSanPhamDonHang item, string tuKhoa)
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

        private void ConfigureSanPhamPOSGrid(DataGridView grid)
        {
            SetColumn(grid, "LoaiSanPham", "Loại", 86);
            SetColumn(grid, "TenSanPham", "Sản phẩm", 230);
            SetColumn(grid, "GiaBan", "Giá", 96, "N0");
            HideColumns(grid, "MaSanPham", "TrangThai", "HienThi");
            FillGridColumns(grid);
        }

        private string GetNhomSanPhamPOS(ET_LuaChonSanPhamDonHang item)
        {
            if (item == null)
                return "Khác";

            if (item.LoaiSanPham == "Combo")
                return "Combo";

            string ten = RemoveVietnameseSigns(item.TenSanPham ?? "").ToLowerInvariant();
            if (ten.Contains("nuoc") || ten.Contains("tra") || ten.Contains("pepsi") || ten.Contains("coca") || ten.Contains("7up") || ten.Contains("soda"))
                return "Nước";

            if (ten.Contains("com") || ten.Contains("rice"))
                return "Cơm";

            if (ten.Contains("ga") || ten.Contains("chicken") || ten.Contains("dui") || ten.Contains("canh"))
                return "Gà";

            return "Khác";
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

        private void dgvSanPhamPOS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            SelectSanPhamFromGrid(sender as DataGridView, false);
        }

        private void dgvSanPhamPOS_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (SelectSanPhamFromGrid(sender as DataGridView, true))
                btnThemDong_Click(sender, EventArgs.Empty);
        }

        private bool SelectSanPhamFromGrid(DataGridView grid, bool silent)
        {
            if (grid == null || grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null)
                return false;

            ET_LuaChonSanPhamDonHang item = grid.CurrentRow.DataBoundItem as ET_LuaChonSanPhamDonHang;
            if (item == null)
                return false;

            SelectProductState(item);
            if (!silent)
                SetMessage("Đã chọn " + item.TenSanPham + ". Nhập số lượng rồi bấm Thêm dòng.");
            return true;
        }

        private void SelectProductState(ET_LuaChonSanPhamDonHang item)
        {
            if (item == null)
                return;

            sanPhamPOSDangChon = item;
            cboLoaiSanPham.SelectedItem = item.LoaiSanPham;
            SelectComboValue(cboSanPham, item.MaSanPham);
            bool laMonAn = item.LoaiSanPham == "Món ăn";
            cboTuyChonPicker.Enabled = laMonAn;
            if (!laMonAn)
                ClearCheckedOptions();

            if (lblSanPhamDangChon != null)
                lblSanPhamDangChon.Text = "Đang chọn: " + item.LoaiSanPham + " - " + item.TenSanPham + " - " + item.GiaBan.ToString("N0") + " đ";
        }

        private void cboTuyChonPicker_DropDown(object sender, EventArgs e)
        {
            if (dangMoTuyChon)
                return;

            BeginInvoke(new Action(() =>
            {
                cboTuyChonPicker.DroppedDown = false;
                ShowTuyChonDropDown();
            }));
        }

        private void ShowTuyChonDropDown()
        {
            if (cboTuyChonPicker == null || !cboTuyChonPicker.Enabled)
                return;

            if (GetSelectedText(cboLoaiSanPham, "Món ăn") != "Món ăn")
            {
                ClearCheckedOptions();
                return;
            }

            if (dropDownTuyChon != null && dropDownTuyChon.Visible)
            {
                dropDownTuyChon.Close();
                return;
            }

            dropDownTuyChon?.Dispose();

            CheckedListBox list = new CheckedListBox
            {
                CheckOnClick = true,
                IntegralHeight = false,
                BorderStyle = BorderStyle.FixedSingle,
                DisplayMember = "HienThi",
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Width = Math.Max(cboTuyChonPicker.Width, 320),
                Height = Math.Min(260, Math.Max(120, danhSachTuyChon.Count * 28 + 8))
            };

            foreach (ET_TuyChonDonHang item in danhSachTuyChon)
                list.Items.Add(item, tuyChonDangChon.Contains(item.MaTuyChon));

            list.ItemCheck += (s, args) =>
            {
                BeginInvoke(new Action(() =>
                {
                    ET_TuyChonDonHang item = list.Items[args.Index] as ET_TuyChonDonHang;
                    if (item == null)
                        return;

                    if (args.NewValue == CheckState.Checked)
                        tuyChonDangChon.Add(item.MaTuyChon);
                    else
                        tuyChonDangChon.Remove(item.MaTuyChon);

                    UpdateTuyChonSummary();
                }));
            };

            ToolStripControlHost host = new ToolStripControlHost(list)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false,
                Size = list.Size
            };

            dropDownTuyChon = new ToolStripDropDown
            {
                Padding = Padding.Empty,
                AutoClose = true
            };
            dropDownTuyChon.Items.Add(host);
            dropDownTuyChon.Closed += (s, args) => dangMoTuyChon = false;

            dangMoTuyChon = true;
            dropDownTuyChon.Show(cboTuyChonPicker, new Point(0, cboTuyChonPicker.Height));
        }

        private Control CreateDetailTabs()
        {
            tabChiTietDonHang = new TabControl { Dock = DockStyle.Fill };

            TabPage tabChiTiet = new TabPage("Chi tiết đơn");
            tabChiTiet.Controls.Add(dgvChiTiet);

            TabPage tabThanhToan = new TabPage("Thanh toán");
            tabThanhToan.Controls.Add(CreateThanhToanPanel());

            tabChiTietDonHang.TabPages.Add(tabChiTiet);
            tabChiTietDonHang.TabPages.Add(tabThanhToan);
            return tabChiTietDonHang;
        }

        private Control CreateHistoryPanel()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Padding = new Padding(4)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            panel.Controls.Add(CreateListPanel("Danh sách đơn hàng", dgvDonHang, CreateSearchPanel()), 0, 0);
            panel.Controls.Add(CreateHistoryDetailTabs(), 0, 1);
            return panel;
        }

        private Control CreateHistoryDetailTabs()
        {
            TabControl tabs = new TabControl { Dock = DockStyle.Fill };

            TabPage tabTongQuan = new TabPage("Tổng quan");
            tabTongQuan.Controls.Add(CreateReadOnlyOrderPanel());

            TabPage tabChiTiet = new TabPage("Chi tiết");
            tabChiTiet.Controls.Add(dgvLichSuChiTiet);

            TabPage tabThanhToan = new TabPage("Thanh toán");
            tabThanhToan.Controls.Add(dgvLichSuThanhToan);

            TabPage tabThaoTac = new TabPage("Thao tác");
            tabThaoTac.Controls.Add(dgvLichSuThaoTac);

            tabs.TabPages.Add(tabTongQuan);
            tabs.TabPages.Add(tabChiTiet);
            tabs.TabPages.Add(tabThanhToan);
            tabs.TabPages.Add(tabThaoTac);
            return tabs;
        }

        private Control CreateReadOnlyOrderPanel()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                BackColor = Color.White
            };

            lblXemLaiDon = new Label
            {
                Dock = DockStyle.Fill,
                AutoEllipsis = false,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = JollibeeTheme.Text,
                TextAlign = ContentAlignment.TopLeft
            };

            panel.Controls.Add(lblXemLaiDon);
            return panel;
        }

        private void ApplyRolePermissions()
        {
            if (AppSession.CurrentUser == null || AppSession.CurrentUser.LaAdmin)
                return;

            cboChiNhanh.Enabled = false;
            cboLocChiNhanh.Enabled = false;

            if (AppSession.CurrentUser.LaNhanVien)
            {
                RemoveDetailTab("Nguyên liệu");
                cboNhanVien.Enabled = false;
                cboLocCaLam.Enabled = true;
            }

            AddRoleNotice(AppSession.CurrentUser.LaQuanLyChiNhanh
                ? "Quản lý chi nhánh chỉ xem và xử lý đơn thuộc chi nhánh của mình."
                : "Nhân viên chỉ tạo, xử lý và thanh toán đơn thuộc chi nhánh của mình.");
        }

        private void RemoveDetailTab(string title)
        {
            if (tabChiTietDonHang == null)
                return;

            for (int i = tabChiTietDonHang.TabPages.Count - 1; i >= 0; i--)
            {
                if (tabChiTietDonHang.TabPages[i].Text == title)
                    tabChiTietDonHang.TabPages.RemoveAt(i);
            }
        }

        private void AddRoleNotice(string message)
        {
            if (lblRoleNotice != null && rootLayoutDonHang != null)
            {
                lblRoleNotice.Text = message;
                lblRoleNotice.Visible = true;
                rootLayoutDonHang.RowStyles[0].Height = 40F;
                return;
            }

            Label notice = JollibeeTheme.CreateNoticeLabel(message, 40);
            Controls.Add(notice);
            notice.BringToFront();
        }

        private Control CreateThanhToanPanel()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                Padding = new Padding(10)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel summary = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            lblTongCanThanhToan = CreateMoneyLabel("Cần thanh toán: 0");
            lblDaThanhToan = CreateMoneyLabel("Đã thanh toán: 0");
            lblConLai = CreateMoneyLabel("Còn lại: 0");
            ConfigurePaymentSummaryLabel(lblTongCanThanhToan);
            ConfigurePaymentSummaryLabel(lblDaThanhToan);
            ConfigurePaymentSummaryLabel(lblConLai);
            summary.Controls.Add(lblTongCanThanhToan, 0, 0);
            summary.Controls.Add(lblDaThanhToan, 1, 0);
            summary.Controls.Add(lblConLai, 2, 0);
            root.Controls.Add(summary, 0, 0);

            TableLayoutPanel input = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Padding = new Padding(0, 4, 0, 6)
            };
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 74F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F));
            cboPhuongThucThanhToan = CreateComboBox(135);
            cboPhuongThucThanhToan.Items.AddRange(BUS_QuanLyDonHang.PhuongThucThanhToanHopLe.Cast<object>().ToArray());
            cboPhuongThucThanhToan.SelectedIndex = 0;
            cboPhuongThucThanhToan.Dock = DockStyle.Fill;
            cboPhuongThucThanhToan.Margin = new Padding(4, 4, 8, 4);
            txtSoTienThanhToan = CreateTextBox(180);
            txtSoTienThanhToan.Dock = DockStyle.Fill;
            txtSoTienThanhToan.Margin = new Padding(4, 4, 10, 4);
            txtSoTienThanhToan.KeyDown += PosThanhToan_KeyDown;
            Button btnThanhToan = CreateButton("Thanh toán", btnThanhToan_Click);
            Button btnLamMoiThanhToan = CreateButton("Làm mới", btnLamMoiThanhToan_Click);
            ConfigurePaymentButton(btnThanhToan);
            ConfigurePaymentButton(btnLamMoiThanhToan);
            input.Controls.Add(CreatePaymentLabel("Phương thức"), 0, 0);
            input.Controls.Add(cboPhuongThucThanhToan, 1, 0);
            input.Controls.Add(CreatePaymentLabel("Số tiền"), 2, 0);
            input.Controls.Add(txtSoTienThanhToan, 3, 0);
            input.Controls.Add(btnThanhToan, 4, 0);
            input.Controls.Add(btnLamMoiThanhToan, 5, 0);
            root.Controls.Add(input, 0, 1);

            dgvThanhToan = CreateGrid();
            dgvThanhToan.Margin = new Padding(0, 6, 0, 0);
            root.Controls.Add(dgvThanhToan, 0, 2);
            return root;
        }

        private void ConfigurePaymentSummaryLabel(Label label)
        {
            label.Dock = DockStyle.Fill;
            label.Margin = new Padding(8, 6, 8, 4);
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private Label CreatePaymentLabel(string text)
        {
            Label label = CreateInlineLabel(text);
            label.Dock = DockStyle.Fill;
            label.Margin = new Padding(4, 5, 0, 4);
            return label;
        }

        private void ConfigurePaymentButton(Button button)
        {
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(4, 4, 4, 4);
        }

        private void TryLoadAll()
        {
            try
            {
                LoadCombos();
                ResetForm();
                LoadDanhSachDonHang();
                SetMessage("");
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi tải dữ liệu đơn hàng: " + ex.Message);
            }
        }

        private void LoadCombos()
        {
            dangLoadCombo = true;
            List<ET_ComboChiNhanh> chiNhanh = bus.LayDanhSachChiNhanh();
            if (maChiNhanhGioiHan > 0)
                chiNhanh = chiNhanh.Where(x => x.MaChiNhanh == maChiNhanhGioiHan).ToList();

            BindCombo(cboChiNhanh, chiNhanh, "TenChiNhanh", "MaChiNhanh", false);
            BindCombo(cboLocChiNhanh, maChiNhanhGioiHan > 0 ? chiNhanh : AddAllChiNhanh(chiNhanh), "TenChiNhanh", "MaChiNhanh", false);
            cboChiNhanh.Enabled = maChiNhanhGioiHan <= 0;
            cboLocChiNhanh.Enabled = maChiNhanhGioiHan <= 0;
            LoadNhanVienTheoChiNhanh();
            LoadCaLamCombos();
            LoadKhachHangCombo();
            ApplyNhanVienScope();

            cboLoaiSanPham.SelectedItem = "Món ăn";
            LoadSanPham();
            LoadTuyChon();
            LoadUuDaiCombos();
            dangLoadCombo = false;
        }

        private void LoadUuDaiCombos()
        {
            dangDongBoUuDai = true;
            BindCombo(cboKhuyenMaiDonHang, AddEmptyKhuyenMai(bus.LayKhuyenMaiConHieuLuc()), "TenKhuyenMai", "MaKhuyenMai", false);
            BindCombo(cboVoucherDonHang, AddEmptyVoucher(bus.LayVoucherHopLe()), "Code", "MaVoucher", false);
            dangDongBoUuDai = false;
            UpdateUuDaiPreview();
        }

        private List<ET_KhuyenMai> AddEmptyKhuyenMai(List<ET_KhuyenMai> source)
        {
            List<ET_KhuyenMai> list = new List<ET_KhuyenMai>
            {
                new ET_KhuyenMai { MaKhuyenMai = 0, TenKhuyenMai = "Không chọn" }
            };
            list.AddRange(source);
            return list;
        }

        private List<ET_Voucher> AddEmptyVoucher(List<ET_Voucher> source)
        {
            List<ET_Voucher> list = new List<ET_Voucher>
            {
                new ET_Voucher { MaVoucher = 0, Code = "Không chọn" }
            };
            list.AddRange(source);
            return list;
        }

        private List<ET_ComboChiNhanh> AddAllChiNhanh(List<ET_ComboChiNhanh> source)
        {
            List<ET_ComboChiNhanh> list = new List<ET_ComboChiNhanh>
            {
                new ET_ComboChiNhanh { MaChiNhanh = 0, TenChiNhanh = "Tất cả chi nhánh" }
            };
            list.AddRange(source);
            return list;
        }

        private void LoadKhachHangCombo()
        {
            danhSachKhachHangDonHang.Clear();
            danhSachKhachHangDonHang.AddRange(bus.LayDanhSachKhachHang());
        }

        private void LoadCaLamCombos()
        {
            int maChiNhanh = GetScopedChiNhanh(cboChiNhanh);
            List<ET_CaLam> caLam = bus.LayDanhSachCaLam(maChiNhanh > 0 ? (int?)maChiNhanh : null);
            BindCombo(cboCaLam, AddEmptyCaLam(caLam, "Không chọn"), "TenCa", "MaCaLam", false);
            BindCombo(cboLocCaLam, AddEmptyCaLam(caLam, "Tất cả ca"), "TenCa", "MaCaLam", false);
        }

        private int GetNhanVienScopeForSearch()
        {
            if (AppSession.CurrentUser != null
                && AppSession.CurrentUser.LaNhanVien
                && !AppSession.CurrentUser.LaQuanLyChiNhanh
                && !AppSession.CurrentUser.LaAdmin)
            {
                return AppSession.CurrentUser.MaNhanVien;
            }

            return 0;
        }

        private List<ET_CaLam> AddEmptyCaLam(List<ET_CaLam> source, string emptyText)
        {
            List<ET_CaLam> list = new List<ET_CaLam>
            {
                new ET_CaLam { MaCaLam = 0, TenCa = emptyText }
            };
            list.AddRange(source);
            return list;
        }

        private void LoadNhanVienTheoChiNhanh()
        {
            int maChiNhanh = GetSelectedInt(cboChiNhanh);
            List<ET_ComboNhanVien> nhanVien = bus.LayDanhSachNhanVien(maChiNhanh > 0 ? (int?)maChiNhanh : null);
            BindCombo(cboNhanVien, AddEmptyNhanVien(nhanVien), "TenNhanVien", "MaNhanVien", false);
            BindCombo(cboTongDaiVien, AddEmptyNhanVien(nhanVien), "TenNhanVien", "MaNhanVien", false);
            ApplyNhanVienScope();
        }

        private void ApplyNhanVienScope()
        {
            if (AppSession.CurrentUser == null || AppSession.CurrentUser.LaAdmin)
                return;

            if (AppSession.CurrentUser.MaNhanVien > 0)
                SelectComboValue(cboNhanVien, AppSession.CurrentUser.MaNhanVien);

            if (AppSession.CurrentUser.LaNhanVien)
                cboNhanVien.Enabled = false;
        }

        private List<ET_ComboNhanVien> AddEmptyNhanVien(List<ET_ComboNhanVien> source)
        {
            List<ET_ComboNhanVien> list = new List<ET_ComboNhanVien>
            {
                new ET_ComboNhanVien { MaNhanVien = 0, TenNhanVien = "Không chọn" }
            };
            list.AddRange(source);
            return list;
        }

        private void LoadSanPham()
        {
            if (cboLoaiSanPham.SelectedItem == null)
                cboLoaiSanPham.SelectedItem = "Món ăn";

            string loaiSanPham = cboLoaiSanPham.SelectedItem.ToString();
            if (danhSachSanPhamPOS.Count == 0)
            {
                danhSachSanPhamPOS.AddRange(bus.LayDanhSachSanPham("Món ăn"));
                danhSachSanPhamPOS.AddRange(bus.LayDanhSachSanPham("Combo"));
                RefreshSanPhamPOSTabs();
            }

            BindCombo(cboSanPham, danhSachSanPhamPOS.Where(x => x.LoaiSanPham == loaiSanPham).ToList(), "HienThi", "MaSanPham", false);
            bool laMonAn = loaiSanPham == "Món ăn";
            cboTuyChonPicker.Enabled = laMonAn;
            if (!laMonAn)
                ClearCheckedOptions();

            if (lblSanPhamDangChon != null && GetSelectedInt(cboSanPham) <= 0)
                lblSanPhamDangChon.Text = "Chọn sản phẩm trong các tab bên dưới";
        }

        private void LoadTuyChon()
        {
            danhSachTuyChon.Clear();
            foreach (ET_TuyChonDonHang item in bus.LayDanhSachTuyChon())
                danhSachTuyChon.Add(item);

            UpdateTuyChonSummary();
        }

        private void LoadDanhSachDonHang()
        {
            DateTime? tuNgay = chkLocNgay.Checked ? (DateTime?)dtpTuNgay.Value.Date : null;
            DateTime? denNgay = chkLocNgay.Checked ? (DateTime?)dtpDenNgay.Value.Date : null;

            dgvDonHang.DataSource = bus.TimKiemDonHang(
                txtTimKiem.Text,
                GetScopedChiNhanh(cboLocChiNhanh),
                GetSelectedText(cboLocTrangThai, "Tất cả"),
                GetSelectedText(cboLocLoaiDon, "Tất cả"),
                GetSelectedText(cboLocKenh, "Tất cả"),
                tuNgay,
                denNgay,
                GetNhanVienScopeForSearch(),
                GetSelectedInt(cboLocCaLam));
            ConfigureDonHangGrid();
        }

        private void BindChiTietTam()
        {
            dgvChiTiet.DataSource = chiTietTam;
            ConfigureChiTietGrid();
            UpdateTongTien();
        }

        private void LoadThanhToan(int maDonHang)
        {
            if (maDonHang <= 0)
            {
                dgvThanhToan.DataSource = new List<ET_ThanhToan>();
                ConfigureThanhToanGrid();
                SetPaymentSummary(0, 0);
                txtSoTienThanhToan.Text = "";
                return;
            }

            ET_DonHang donHang = bus.LayDonHangTheoMa(maDonHang);
            List<ET_ThanhToan> thanhToan = bus.LayThanhToanTheoDonHang(maDonHang);
            decimal tongCanThanhToan = donHang != null ? donHang.TongThanhToan : 0;
            decimal tongDaThanhToan = thanhToan.Where(x => x.TrangThai == "ThanhCong").Sum(x => x.SoTien);

            dgvThanhToan.DataSource = thanhToan;
            ConfigureThanhToanGrid();
            SetPaymentSummary(tongCanThanhToan, tongDaThanhToan);
            txtSoTienThanhToan.Text = Math.Max(0, tongCanThanhToan - tongDaThanhToan).ToString("N0");
        }

        private void LoadLichSuChiTiet(int maDonHang)
        {
            if (dgvLichSuChiTiet == null || dgvLichSuThanhToan == null || dgvLichSuNguyenLieu == null || dgvLichSuThaoTac == null)
                return;

            if (maDonHang <= 0)
            {
                dgvLichSuChiTiet.DataSource = new List<ET_ChiTietDonHang>();
                dgvLichSuThanhToan.DataSource = new List<ET_ThanhToan>();
                dgvLichSuNguyenLieu.DataSource = new List<ET_NhuCauNguyenLieuDonHang>();
                dgvLichSuThaoTac.DataSource = new List<ET_LichSuThaoTacDonHang>();
                if (lblXemLaiDon != null)
                    lblXemLaiDon.Text = "Chọn một đơn hàng để xem lại thông tin.";
            }
            else
            {
                dgvLichSuChiTiet.DataSource = bus.LayChiTietDonHang(maDonHang);
                dgvLichSuThanhToan.DataSource = bus.LayThanhToanTheoDonHang(maDonHang);
                dgvLichSuNguyenLieu.DataSource = bus.TinhNhuCauNguyenLieu(maDonHang);
                dgvLichSuThaoTac.DataSource = bus.LayLichSuThaoTacDonHang(maDonHang);
            }

            ConfigureChiTietGrid(dgvLichSuChiTiet);
            ConfigureThanhToanGrid(dgvLichSuThanhToan);
            ConfigureNhuCauNguyenLieuGrid(dgvLichSuNguyenLieu);
            ConfigureLichSuThaoTacGrid(dgvLichSuThaoTac);
        }

        private void UpdateXemLaiDon(ET_DonHang row)
        {
            if (lblXemLaiDon == null || row == null)
                return;

            lblXemLaiDon.Text =
                "Mã đơn: " + row.MaDonHang + Environment.NewLine +
                "Chi nhánh: " + NullText(row.TenChiNhanh) + Environment.NewLine +
                "Khách hàng: " + NullText(row.TenKhachHang, "Khách lẻ") + "  |  SĐT: " + NullText(row.DienThoaiKhachHang) + Environment.NewLine +
                "Nhân viên: " + NullText(row.TenNhanVien) + "  |  Ca: " + NullText(row.TenCa) + Environment.NewLine +
                "Ngày lập: " + (row.NgayLap.HasValue ? row.NgayLap.Value.ToString("dd/MM/yyyy HH:mm") : "") + Environment.NewLine +
                "Loại/Kênh: " + NullText(row.LoaiDonHang) + " / " + NullText(row.KenhDatHang) + Environment.NewLine +
                "Phiếu tiệc: " + (row.MaPhieuDatTiec.HasValue ? "#" + row.MaPhieuDatTiec.Value + " - " + NullText(row.TenBeDatTiec) : "Không liên kết") + Environment.NewLine +
                "Giao hàng: " + NullText(row.SDTGiaoHang) + " - " + NullText(row.DiaChiGiaoHang) + Environment.NewLine +
                "Tổng gốc: " + row.TongTienGoc.ToString("N0") + "  |  Giảm: " + row.GiamGia.ToString("N0") + "  |  Cần thanh toán: " + row.TongThanhToan.ToString("N0") + Environment.NewLine +
                "Trạng thái đơn: " + NullText(row.TrangThaiDonHang) + "  |  Thanh toán: " + NullText(row.TrangThaiThanhToan) + Environment.NewLine +
                "Ghi chú: " + NullText(row.GhiChuNhanDien);
        }

        private static string NullText(string value, string fallback = "")
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        private void SetPaymentSummary(decimal tongCanThanhToan, decimal tongDaThanhToan)
        {
            decimal conLai = Math.Max(0, tongCanThanhToan - tongDaThanhToan);
            lblTongCanThanhToan.Text = "Cần thanh toán: " + tongCanThanhToan.ToString("N0");
            lblDaThanhToan.Text = "Đã thanh toán: " + tongDaThanhToan.ToString("N0");
            lblConLai.Text = "Còn lại: " + conLai.ToString("N0");
        }

        private void ResetForm()
        {
            maDonHangDangChon = 0;
            maKhachHangDangChon = 0;
            trangThaiDonHangDangChon = "";
            tongTienGocDangChon = 0;
            sanPhamPOSDangChon = null;
            txtMaDonHang.Text = "";
            txtGhiChuNhanDien.Text = "";
            dangDongBoKhachHang = true;
            txtSDTKhachHang.Text = "";
            dangDongBoKhachHang = false;
            txtSDTGiaoHang.Text = "";
            txtDiaChiGiaoHang.Text = "";
            cboLoaiDonHang.SelectedItem = "EatIn";
            cboKenhDatHang.SelectedItem = "TaiQuay";
            cboTrangThaiCapNhat.SelectedItem = "ChoDuyet";
            SelectComboValue(cboCaLam, 0);
            dangDongBoUuDai = true;
            SelectComboValue(cboKhuyenMaiDonHang, 0);
            SelectComboValue(cboVoucherDonHang, 0);
            dangDongBoUuDai = false;
            numSoLuong.Value = 1;
            ClearCheckedOptions();
            chiTietTam.Clear();
            BindChiTietTam();
            LoadThanhToan(0);
            LoadLichSuChiTiet(0);
            UpdateUuDaiPreview();
            UpdateHotlineState();
            UpdateSavedOrderButtons();
        }

        private void AddTrangThaiItems(ComboBox comboBox, bool coTatCa)
        {
            comboBox.Items.Clear();
            if (coTatCa)
                comboBox.Items.Add("Tất cả trạng thái");

            comboBox.Items.AddRange(BUS_QuanLyDonHang.TrangThaiDonHangHopLe.Cast<object>().ToArray());
            comboBox.SelectedIndex = 0;
        }

        private void AddLoaiDonHangItems(ComboBox comboBox, bool coTatCa)
        {
            comboBox.Items.Clear();
            if (coTatCa)
                comboBox.Items.Add("Tất cả loại đơn");
            comboBox.Items.AddRange(BUS_QuanLyDonHang.LoaiDonHangHopLe.Cast<object>().ToArray());
            comboBox.SelectedIndex = 0;
        }

        private void AddKenhDatHangItems(ComboBox comboBox, bool coTatCa)
        {
            comboBox.Items.Clear();
            if (coTatCa)
                comboBox.Items.Add("Tất cả kênh");
            comboBox.Items.AddRange(BUS_QuanLyDonHang.KenhDatHangHopLe.Cast<object>().ToArray());
            comboBox.SelectedIndex = 0;
        }

        private void ConfigureDonHangGrid()
        {
            SetColumn(dgvDonHang, "MaDonHang", "Mã", 58);
            SetColumn(dgvDonHang, "TenChiNhanh", "Chi nhánh", 145);
            SetColumn(dgvDonHang, "TenKhachHang", "Khách hàng", 125);
            SetColumn(dgvDonHang, "TenNhanVien", "Nhân viên", 120);
            SetColumn(dgvDonHang, "TenCa", "Ca", 85);
            SetColumn(dgvDonHang, "NgayLap", "Ngày lập", 120, "dd/MM/yyyy HH:mm");
            SetColumn(dgvDonHang, "LoaiDonHang", "Loại", 90);
            SetColumn(dgvDonHang, "KenhDatHang", "Kênh", 90);
            SetColumn(dgvDonHang, "TongThanhToan", "Tổng tiền", 100, "N0");
            SetColumn(dgvDonHang, "TrangThaiDonHang", "Trạng thái", 105);
            SetColumn(dgvDonHang, "TrangThaiThanhToan", "TT thanh toán", 110);
            SetColumn(dgvDonHang, "GiamGia", "Giảm giá", 90, "N0");

            HideColumns(dgvDonHang, "MaChiNhanh", "MaKhachHang", "DienThoaiKhachHang", "MaNhanVien", "MaCaLam", "MaPhieuDatTiec", "TenBeDatTiec", "MaTongDaiVien", "TenTongDaiVien", "MaKhuyenMai", "TenKhuyenMai", "MaVoucher", "CodeVoucher", "GhiChuNhanDien", "SDTGiaoHang", "DiaChiGiaoHang", "TongTienGoc", "DaDiemThuong", "ChiTiet");
        }

        private void ConfigureChiTietGrid()
        {
            ConfigureChiTietGrid(dgvChiTiet);
        }

        private void ConfigureChiTietGrid(DataGridView grid)
        {
            SetColumn(grid, "LoaiSanPham", "Loại", 80);
            SetColumn(grid, "TenSanPham", "Sản phẩm", 160);
            SetColumn(grid, "SoLuong", "SL", 50);
            SetColumn(grid, "DonGia", "Đơn giá", 90, "N0");
            SetColumn(grid, "ThanhTien", "Thành tiền", 95, "N0");
            SetColumn(grid, "TenTuyChonText", "Tùy chọn", 170);

            HideColumns(grid, "MaChiTiet", "MaDonHang", "MaMon", "TenMon", "MaCombo", "TenCombo", "MaTuyChon");
            FillGridColumns(grid);
        }

        private void ConfigureThanhToanGrid()
        {
            ConfigureThanhToanGrid(dgvThanhToan);
        }

        private void ConfigureThanhToanGrid(DataGridView grid)
        {
            SetColumn(grid, "MaThanhToan", "Mã TT", 70);
            SetColumn(grid, "MaDonHang", "Mã đơn", 70);
            SetColumn(grid, "PhuongThuc", "Phương thức", 110);
            SetColumn(grid, "SoTien", "Số tiền", 95, "N0");
            SetColumn(grid, "ThoiGian", "Thời gian", 125, "dd/MM/yyyy HH:mm");
            SetColumn(grid, "TrangThai", "Trạng thái", 95);
            FillGridColumns(grid);
        }

        private void ConfigureNhuCauNguyenLieuGrid(DataGridView grid)
        {
            SetColumn(grid, "TenNguyenLieu", "Nguyên liệu", 170);
            SetColumn(grid, "DonViTinh", "ĐVT", 70);
            SetColumn(grid, "SoLuongCan", "Cần trừ", 90, "N2");
            SetColumn(grid, "SoLuongTon", "Tồn CN", 90, "N2");
            SetColumn(grid, "SoLuongThieu", "Thiếu", 90, "N2");
            SetColumn(grid, "TrangThaiTon", "Trạng thái", 90);

            HideColumns(grid, "MaNguyenLieu");
            FillGridColumns(grid);
        }

        private void ConfigureLichSuThaoTacGrid(DataGridView grid)
        {
            SetColumn(grid, "ThoiGian", "Thời gian", 135, "dd/MM/yyyy HH:mm");
            SetColumn(grid, "LoaiThaoTac", "Thao tác", 105);
            SetColumn(grid, "NoiDung", "Nội dung", 260);
            SetColumn(grid, "TenNhanVien", "Người thực hiện", 140);

            HideColumns(grid, "MaLichSu", "MaDonHang", "MaNhanVien");
            FillGridColumns(grid);
        }

        private void dgvDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDonHang.CurrentRow == null)
                return;

            ET_DonHang row = dgvDonHang.CurrentRow.DataBoundItem as ET_DonHang;
            if (row == null)
                return;

            maDonHangDangChon = row.MaDonHang;
            trangThaiDonHangDangChon = row.TrangThaiDonHang;
            tongTienGocDangChon = row.TongTienGoc;
            txtMaDonHang.Text = row.MaDonHang.ToString();
            SelectComboValue(cboChiNhanh, row.MaChiNhanh);
            maKhachHangDangChon = row.MaKhachHang.GetValueOrDefault();
            dangDongBoKhachHang = true;
            txtSDTKhachHang.Text = row.DienThoaiKhachHang ?? "";
            dangDongBoKhachHang = false;
            SelectComboValue(cboNhanVien, row.MaNhanVien.GetValueOrDefault());
            SelectComboValue(cboCaLam, row.MaCaLam.GetValueOrDefault());
            SelectComboValue(cboTongDaiVien, row.MaTongDaiVien.GetValueOrDefault());
            cboLoaiDonHang.SelectedItem = row.LoaiDonHang;
            cboKenhDatHang.SelectedItem = row.KenhDatHang;
            cboTrangThaiCapNhat.SelectedItem = row.TrangThaiDonHang;
            txtGhiChuNhanDien.Text = row.GhiChuNhanDien;
            txtSDTGiaoHang.Text = row.SDTGiaoHang;
            txtDiaChiGiaoHang.Text = row.DiaChiGiaoHang;
            chiTietTam.Clear();
            BindChiTietTam();
            LoadThanhToan(row.MaDonHang);
            LoadLichSuChiTiet(row.MaDonHang);
            UpdateXemLaiDon(row);
            dangDongBoUuDai = true;
            if (row.MaVoucher.GetValueOrDefault() > 0)
            {
                SelectComboValue(cboKhuyenMaiDonHang, 0);
                SelectComboValue(cboVoucherDonHang, row.MaVoucher.GetValueOrDefault());
            }
            else
            {
                SelectComboValue(cboKhuyenMaiDonHang, row.MaKhuyenMai.GetValueOrDefault());
                SelectComboValue(cboVoucherDonHang, 0);
            }
            dangDongBoUuDai = false;
            UpdateUuDaiPreview();
            UpdateSavedOrderButtons();
            SetMessage("Đang xem đơn #" + row.MaDonHang + ". Bấm Làm mới để tạo đơn mới.");
        }

        private void dgvChiTiet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void PosAddLine_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            btnThemDong_Click(sender, EventArgs.Empty);
        }

        private void PosThanhToan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            btnThanhToan_Click(sender, EventArgs.Empty);
        }

        private void cboChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangLoadCombo)
            {
                LoadNhanVienTheoChiNhanh();
                LoadCaLamCombos();
            }
        }

        private void cboLoaiSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSanPham();
            ClearCheckedOptions();
        }

        private void cboLoaiDonHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateHotlineState();
        }

        private void cboKenhDatHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateHotlineState();
        }

        private void cboKhuyenMaiDonHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangLoadCombo && !dangDongBoUuDai && GetSelectedInt(cboKhuyenMaiDonHang) > 0 && GetSelectedInt(cboVoucherDonHang) > 0)
            {
                dangDongBoUuDai = true;
                SelectComboValue(cboVoucherDonHang, 0);
                dangDongBoUuDai = false;
                SetMessage("Đã bỏ voucher vì mỗi đơn chỉ áp dụng một nguồn giảm giá.");
            }

            UpdateUuDaiPreview();
        }

        private void cboVoucherDonHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangLoadCombo && !dangDongBoUuDai && GetSelectedInt(cboVoucherDonHang) > 0 && GetSelectedInt(cboKhuyenMaiDonHang) > 0)
            {
                dangDongBoUuDai = true;
                SelectComboValue(cboKhuyenMaiDonHang, 0);
                dangDongBoUuDai = false;
                SetMessage("Đã bỏ khuyến mãi vì mỗi đơn chỉ áp dụng một nguồn giảm giá.");
            }

            UpdateUuDaiPreview();
        }

        private void btnTimSanPhamPOS_Click(object sender, EventArgs e)
        {
            RefreshSanPhamPOSTabs();
            string tenTab = tabSanPhamPOS != null && tabSanPhamPOS.SelectedTab != null
                ? tabSanPhamPOS.SelectedTab.Text
                : "hiện tại";
            SetMessage("Đã lọc sản phẩm trong tab " + tenTab + ".");
        }

        private void txtTimSanPhamPOS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            btnTimSanPhamPOS_Click(sender, EventArgs.Empty);
        }

        private void tabSanPhamPOS_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSanPhamPOSTabs();
        }

        private void btnTimKhachHang_Click(object sender, EventArgs e)
        {
            TimKhachHangTheoSoDienThoai();
        }

        private void txtSDTKhachHang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            TimKhachHangTheoSoDienThoai();
        }

        private void txtSDTKhachHang_TextChanged(object sender, EventArgs e)
        {
            if (dangDongBoKhachHang)
                return;

            maKhachHangDangChon = 0;
        }

        private void TimKhachHangTheoSoDienThoai()
        {
            string soDienThoai = NormalizePhone(txtSDTKhachHang != null ? txtSDTKhachHang.Text : "");
            if (string.IsNullOrWhiteSpace(soDienThoai))
            {
                GanKhachLe();
                SetMessage("Đang dùng Khách lẻ.");
                return;
            }

            ET_ComboKhachHang khachHang = danhSachKhachHangDonHang
                .FirstOrDefault(x => NormalizePhone(x.DienThoai) == soDienThoai);

            if (khachHang == null)
            {
                GanKhachLe();
                SetMessage("Không tìm thấy khách hàng theo SĐT. Đơn sẽ dùng Khách lẻ.");
                return;
            }

            maKhachHangDangChon = khachHang.MaKhachHang;
            dangDongBoKhachHang = true;
            txtSDTKhachHang.Text = khachHang.DienThoai ?? txtSDTKhachHang.Text;
            dangDongBoKhachHang = false;
            SetMessage("Đã gắn khách hàng: " + khachHang.TenKhachHang + ".");
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                LoadDanhSachDonHang();
                SetMessage("");
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi tìm đơn hàng: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                ResetForm();
                LoadDanhSachDonHang();
                SetMessage("");
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi làm mới: " + ex.Message);
            }
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            try
            {
                string loaiSanPham = sanPhamPOSDangChon != null
                    ? sanPhamPOSDangChon.LoaiSanPham
                    : GetSelectedText(cboLoaiSanPham, "Món ăn");
                int maSanPham = sanPhamPOSDangChon != null
                    ? sanPhamPOSDangChon.MaSanPham
                    : GetSelectedInt(cboSanPham);

                ET_ChiTietDonHang detail;
                string thongBao;
                bool kq = bus.TaoChiTietTam(
                    loaiSanPham,
                    maSanPham,
                    (int)numSoLuong.Value,
                    GetCheckedTuyChon(),
                    out detail,
                    out thongBao);

                if (!kq)
                {
                    SetMessage(thongBao);
                    return;
                }

                chiTietTam.Add(detail);
                BindChiTietTam();
                ClearCheckedOptions();
                SetMessage("");
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi thêm dòng: " + ex.Message);
            }
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null || dgvChiTiet.CurrentRow.DataBoundItem == null)
                return;

            ET_ChiTietDonHang detail = dgvChiTiet.CurrentRow.DataBoundItem as ET_ChiTietDonHang;
            if (detail != null && chiTietTam.Contains(detail))
            {
                chiTietTam.Remove(detail);
                BindChiTietTam();
            }
            else
            {
                SetMessage("Chỉ xóa dòng trong đơn mới chưa lưu. Đơn đã lưu chỉ cập nhật trạng thái ở v1.");
            }
        }

        private void btnLuuDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CanWriteCurrentBranch())
                    return;

                ET_DonHang et = BuildDonHangFromForm();
                if (!IsDeferredOrder(et))
                {
                    SetMessage("Đơn EatIn/TakeAway tại quầy dùng nút Thanh toán để xem bill và chốt đơn. Lưu đơn chỉ dùng cho Delivery.");
                    return;
                }

                int maDonHang;
                string thongBao;
                bool kq = bus.TaoDonHang(et, out maDonHang, out thongBao);
                SetMessage(thongBao);

                if (kq)
                {
                    ResetForm();
                    LoadDanhSachDonHang();
                    SelectDonHang(maDonHang);
                }
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi lưu đơn: " + ex.Message);
            }
        }

        private void btnCapNhatTrangThai_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CanAccessSelectedOrder())
                    return;

                string trangThaiMoi = GetSelectedText(cboTrangThaiCapNhat, "ChoDuyet");
                if (!CanUpdateStatus(trangThaiMoi))
                    return;

                string thongBao;
                bool kq = bus.CapNhatTrangThaiDonHang(maDonHangDangChon, trangThaiMoi, out thongBao);
                SetMessage(thongBao);
                if (kq)
                {
                    int maDonHang = maDonHangDangChon;
                    LoadDanhSachDonHang();
                    SelectDonHang(maDonHang);
                }
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi cập nhật trạng thái: " + ex.Message);
            }
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CanAccessSelectedOrder())
                    return;

                if (AppSession.CurrentUser != null
                    && AppSession.CurrentUser.LaNhanVien
                    && !AppSession.CurrentUser.LaQuanLyChiNhanh
                    && !AppSession.CurrentUser.LaAdmin
                    && trangThaiDonHangDangChon != "ChoDuyet")
                {
                    SetMessage("Nhân viên chỉ được hủy đơn khi đơn còn ở trạng thái Chờ duyệt.");
                    return;
                }

                string thongBao;
                bool kq = bus.HuyDonHang(maDonHangDangChon, out thongBao);
                SetMessage(thongBao);
                if (kq)
                {
                    cboTrangThaiCapNhat.SelectedItem = "Huy";
                    trangThaiDonHangDangChon = "Huy";
                    LoadDanhSachDonHang();
                }
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi hủy đơn: " + ex.Message);
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CanAccessSelectedOrder())
                    return;

                TryOpenHoaDonCrystal(maDonHangDangChon, false);
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi in hóa đơn: " + ex.Message);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                if (maDonHangDangChon <= 0)
                {
                    ThanhToanDonMoiPOS();
                    return;
                }

                if (!CanAccessSelectedOrder())
                    return;

                decimal soTien;
                if (!TryGetMoney(txtSoTienThanhToan.Text, out soTien))
                {
                    SetMessage("Số tiền thanh toán không hợp lệ");
                    return;
                }

                ET_ThanhToan thanhToan = new ET_ThanhToan
                {
                    MaDonHang = maDonHangDangChon,
                    PhuongThuc = GetSelectedText(cboPhuongThucThanhToan, "TienMat"),
                    SoTien = soTien
                };

                int maThanhToan;
                string thongBao;
                bool kq = bus.TaoThanhToan(thanhToan, out maThanhToan, out thongBao);
                SetMessage(thongBao);

                if (kq)
                {
                    LoadDanhSachDonHang();
                    SelectDonHang(thanhToan.MaDonHang);
                }
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi thanh toán: " + ex.Message);
            }
        }

        private void btnLamMoiThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                LoadThanhToan(maDonHangDangChon);
                SetMessage("");
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi làm mới thanh toán: " + ex.Message);
            }
        }

        private void SelectDonHang(int maDonHang)
        {
            foreach (DataGridViewRow row in dgvDonHang.Rows)
            {
                ET_DonHang item = row.DataBoundItem as ET_DonHang;
                if (item != null && item.MaDonHang == maDonHang)
                {
                    row.Selected = true;
                    dgvDonHang.CurrentCell = row.Cells[0];
                    dgvDonHang_CellClick(dgvDonHang, new DataGridViewCellEventArgs(0, row.Index));
                    break;
                }
            }
        }

        private IEnumerable<int> GetCheckedTuyChon()
        {
            if (GetSelectedText(cboLoaiSanPham, "Món ăn") != "Món ăn")
                return new List<int>();

            return tuyChonDangChon.ToList();
        }

        private void ClearCheckedOptions()
        {
            tuyChonDangChon.Clear();
            UpdateTuyChonSummary();
        }

        private void UpdateTuyChonSummary()
        {
            if (cboTuyChonPicker == null)
                return;

            List<string> tenTuyChon = danhSachTuyChon
                .Where(x => tuyChonDangChon.Contains(x.MaTuyChon))
                .Select(x => x.HienThi)
                .ToList();

            string summary = tenTuyChon.Count == 0
                ? "Không chọn"
                : string.Join(", ", tenTuyChon);

            cboTuyChonPicker.Items.Clear();
            cboTuyChonPicker.Items.Add(summary);
            cboTuyChonPicker.SelectedIndex = 0;
        }

        private void UpdateTongTien()
        {
            decimal tongTien = 0;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                ET_ChiTietDonHang detail = row.DataBoundItem as ET_ChiTietDonHang;
                if (detail != null)
                    tongTien += detail.ThanhTien;
            }

            lblTongTien.Text = "Tổng tiền: " + tongTien.ToString("N0");
            if (maDonHangDangChon <= 0 && txtSoTienThanhToan != null)
            {
                decimal tongThanhToan = Math.Max(0, tongTien - GetGiamGiaHienTai(tongTien));
                txtSoTienThanhToan.Text = tongThanhToan.ToString("N0");
            }
        }

        private void UpdateHotlineState()
        {
            string loaiDon = GetSelectedText(cboLoaiDonHang, "EatIn");
            bool delivery = loaiDon == "Delivery";
            bool hotline = GetSelectedText(cboKenhDatHang, "TaiQuay") == "Hotline";

            txtSDTGiaoHang.Enabled = delivery;
            txtDiaChiGiaoHang.Enabled = delivery;
            if (!delivery)
            {
                txtSDTGiaoHang.Clear();
                txtDiaChiGiaoHang.Clear();
            }

            cboTongDaiVien.Enabled = hotline;
            if (!hotline)
                SelectComboValue(cboTongDaiVien, 0);
        }

        private void UpdateUuDaiPreview()
        {
            if (lblDuKienKhuyenMai == null || lblDuKienVoucher == null)
                return;

            try
            {
                decimal tongTienGoc = GetTongTienGocHienTai();
                int maKhuyenMai = GetSelectedInt(cboKhuyenMaiDonHang);
                int maVoucher = GetSelectedInt(cboVoucherDonHang);
                decimal giamKhuyenMai = 0;
                decimal giamVoucher = 0;

                if (maVoucher > 0)
                {
                    giamVoucher = bus.TinhGiamGiaVoucher(maVoucher, tongTienGoc);
                    lblDuKienKhuyenMai.Text = "Không áp dụng khi đã chọn voucher";
                    lblDuKienVoucher.Text = "Giảm dự kiến: " + giamVoucher.ToString("N0");
                }
                else if (maKhuyenMai > 0)
                {
                    giamKhuyenMai = bus.TinhGiamGiaKhuyenMai(maKhuyenMai, tongTienGoc);
                    lblDuKienKhuyenMai.Text = "Giảm dự kiến: " + giamKhuyenMai.ToString("N0");
                    lblDuKienVoucher.Text = "Không áp dụng khi đã chọn khuyến mãi";
                }
                else
                {
                    lblDuKienKhuyenMai.Text = "Giảm dự kiến: 0";
                    lblDuKienVoucher.Text = "Giảm dự kiến: 0";
                }

                if (maDonHangDangChon <= 0 && txtSoTienThanhToan != null)
                    txtSoTienThanhToan.Text = Math.Max(0, tongTienGoc - GetGiamGiaHienTai(tongTienGoc)).ToString("N0");
            }
            catch
            {
                lblDuKienKhuyenMai.Text = "Giảm dự kiến: 0";
                lblDuKienVoucher.Text = "Giảm dự kiến: 0";
            }
        }

        private decimal GetTongTienGocHienTai()
        {
            if (maDonHangDangChon > 0)
                return tongTienGocDangChon;

            return chiTietTam.Sum(x => x.ThanhTien);
        }

        private decimal GetGiamGiaHienTai(decimal tongTienGoc)
        {
            int maVoucher = GetSelectedInt(cboVoucherDonHang);
            if (maVoucher > 0)
                return bus.TinhGiamGiaVoucher(maVoucher, tongTienGoc);

            int maKhuyenMai = GetSelectedInt(cboKhuyenMaiDonHang);
            return maKhuyenMai > 0 ? bus.TinhGiamGiaKhuyenMai(maKhuyenMai, tongTienGoc) : 0;
        }

        private ET_DonHang BuildDonHangFromForm()
        {
            int maVoucher = GetSelectedInt(cboVoucherDonHang);
            int maKhuyenMai = maVoucher > 0 ? 0 : GetSelectedInt(cboKhuyenMaiDonHang);

            return new ET_DonHang
            {
                MaChiNhanh = GetScopedChiNhanh(cboChiNhanh),
                MaKhachHang = ToNullableId(maKhachHangDangChon),
                MaNhanVien = ToNullableId(GetSelectedInt(cboNhanVien)),
                MaCaLam = ToNullableId(GetSelectedInt(cboCaLam)),
                MaPhieuDatTiec = null,
                MaTongDaiVien = ToNullableId(GetSelectedInt(cboTongDaiVien)),
                MaKhuyenMai = ToNullableId(maKhuyenMai),
                MaVoucher = ToNullableId(maVoucher),
                LoaiDonHang = GetSelectedText(cboLoaiDonHang, "EatIn"),
                KenhDatHang = GetSelectedText(cboKenhDatHang, "TaiQuay"),
                GhiChuNhanDien = NullIfWhiteSpace(txtGhiChuNhanDien.Text),
                SDTGiaoHang = NullIfWhiteSpace(txtSDTGiaoHang.Text),
                DiaChiGiaoHang = NullIfWhiteSpace(txtDiaChiGiaoHang.Text),
                ChiTiet = chiTietTam.ToList()
            };
        }

        private bool IsDeferredOrder(ET_DonHang et)
        {
            return et.LoaiDonHang == "Delivery";
        }

        private void ThanhToanDonMoiPOS()
        {
            if (!CanWriteCurrentBranch())
                return;

            if (chiTietTam.Count == 0)
            {
                SetMessage("Vui lòng thêm món vào đơn trước khi thanh toán.");
                return;
            }

            ET_DonHang et = BuildDonHangFromForm();
            if (IsDeferredOrder(et))
            {
                SetMessage("Delivery cần Lưu đơn trước, sau đó xử lý thanh toán theo trạng thái.");
                return;
            }

            decimal tongTienGoc = et.ChiTiet.Sum(x => x.ThanhTien);
            decimal giamGia = GetGiamGiaHienTai(tongTienGoc);
            decimal tongThanhToan = Math.Max(0, tongTienGoc - giamGia);
            string phuongThuc = GetSelectedText(cboPhuongThucThanhToan, "TienMat");

            decimal soTien;
            if (string.IsNullOrWhiteSpace(txtSoTienThanhToan.Text))
                soTien = tongThanhToan;
            else if (!TryGetMoney(txtSoTienThanhToan.Text, out soTien))
            {
                SetMessage("Số tiền thanh toán không hợp lệ");
                return;
            }

            if (soTien != tongThanhToan)
            {
                SetMessage("POS nhanh chỉ thanh toán đủ một lần. Số tiền phải bằng tổng cần thanh toán.");
                txtSoTienThanhToan.Text = tongThanhToan.ToString("N0");
                return;
            }

            using (BillPreviewForm preview = new BillPreviewForm(et, phuongThuc, tongTienGoc, giamGia, tongThanhToan))
            {
                DialogResult result = preview.ShowDialog(FindForm());
                if (result != DialogResult.OK)
                {
                    SetMessage("Đã quay lại chỉnh sửa đơn, chưa lưu thanh toán.");
                    return;
                }
            }

            int maDonHang;
            string thongBao;
            bool kq = bus.ChotDonHangPOS(et, phuongThuc, soTien, out maDonHang, out thongBao);
            SetMessage(thongBao);
            if (kq)
            {
                ResetForm();
                LoadDanhSachDonHang();
                SelectDonHang(maDonHang);
                TryOpenHoaDonCrystal(maDonHang, true);
                if (tabMainDonHang != null)
                    tabMainDonHang.SelectedIndex = 1;
            }
        }

        private void TryOpenHoaDonCrystal(int maDonHang, bool boQuaNeuChuaCoReport)
        {
            ET_HoaDonBanHang hoaDon = bus.LayHoaDonBanHang(maDonHang);
            if (hoaDon == null)
            {
                SetMessage("Không tìm thấy dữ liệu hóa đơn cho đơn #" + maDonHang);
                return;
            }

            if (hoaDon.ThanhToan == null || hoaDon.ThanhToan.Count == 0)
            {
                SetMessage("Đơn chưa có thanh toán, chưa thể in hóa đơn.");
                return;
            }

            string reportPath = GetHoaDonCrystalReportPath();
            if (string.IsNullOrWhiteSpace(reportPath))
            {
                if (!boQuaNeuChuaCoReport)
                {
                    using (HoaDonPreviewForm preview = new HoaDonPreviewForm(hoaDon, "Chưa có file Crystal Report. Đây là preview tạm để kiểm tra hóa đơn."))
                    {
                        preview.ShowDialog(FindForm());
                    }

                    SetMessage("Chưa có file Crystal Report: GUI_Jollibee\\Reports\\HoaDonBanHang.rpt");
                }
                return;
            }

            try
            {
                using (frmInHoaDonCrystal form = new frmInHoaDonCrystal(hoaDon, reportPath))
                {
                    form.ShowDialog(FindForm());
                }
            }
            catch (Exception ex)
            {
                using (HoaDonPreviewForm preview = new HoaDonPreviewForm(hoaDon, "Crystal Report lỗi khi mở. Đây là preview tạm để kiểm tra hóa đơn."))
                {
                    preview.ShowDialog(FindForm());
                }

                SetMessage("Lỗi mở Crystal Report: " + ex.Message);
                return;
            }

            bus.GhiLichSuInHoaDon(maDonHang, AppSession.CurrentUser != null ? (int?)AppSession.CurrentUser.MaNhanVien : null);
            dgvLichSuThaoTac.DataSource = bus.LayLichSuThaoTacDonHang(maDonHang);
            ConfigureLichSuThaoTacGrid(dgvLichSuThaoTac);
        }

        private string GetHoaDonCrystalReportPath()
        {
            string[] candidates =
            {
                Path.Combine(Application.StartupPath, "Reports", "HoaDonBanHang.rpt"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "HoaDonBanHang.rpt"),
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Reports", "HoaDonBanHang.rpt")),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GUI_Jollibee", "Reports", "HoaDonBanHang.rpt")
            };

            return candidates.FirstOrDefault(File.Exists);
        }

        private void UpdateSavedOrderButtons()
        {
            bool hasSavedOrder = maDonHangDangChon > 0;
            if (btnCapNhatTrangThai != null)
                btnCapNhatTrangThai.Enabled = hasSavedOrder;
            if (btnHuyDon != null)
                btnHuyDon.Enabled = hasSavedOrder;
            if (btnInHoaDon != null)
                btnInHoaDon.Enabled = hasSavedOrder;
        }

        private bool CanWriteCurrentBranch()
        {
            if (AppSession.CurrentUser == null || AppSession.CurrentUser.LaAdmin)
                return true;

            if (maChiNhanhGioiHan <= 0)
            {
                SetMessage("Tài khoản chưa có chi nhánh hợp lệ để thao tác đơn hàng.");
                return false;
            }

            int maChiNhanh = GetScopedChiNhanh(cboChiNhanh);
            if (maChiNhanh != maChiNhanhGioiHan)
            {
                SetMessage("Bạn chỉ được thao tác đơn hàng thuộc chi nhánh của mình.");
                return false;
            }

            return true;
        }

        private bool CanAccessSelectedOrder()
        {
            if (maDonHangDangChon <= 0)
            {
                SetMessage("Vui lòng chọn đơn hàng cần xử lý.");
                return false;
            }

            return CanWriteCurrentBranch();
        }

        private bool CanUpdateStatus(string trangThaiMoi)
        {
            if (AppSession.CurrentUser == null
                || !AppSession.CurrentUser.LaNhanVien
                || AppSession.CurrentUser.LaQuanLyChiNhanh
                || AppSession.CurrentUser.LaAdmin)
                return true;

            if (trangThaiMoi == "Huy" && trangThaiDonHangDangChon != "ChoDuyet")
            {
                SetMessage("Nhân viên chỉ được hủy đơn khi đơn còn ở trạng thái Chờ duyệt.");
                return false;
            }

            return true;
        }

        private void SetMessage(string message)
        {
            lblThongBao.Text = message ?? "";
        }

        private DataGridView CreateGrid()
        {
            return JollibeeTheme.CreateSafeGrid();
        }

        private GroupBox CreateGroup(string title, Control content)
        {
            GroupBox group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = title,
                Padding = new Padding(8)
            };
            group.Controls.Add(content);
            return group;
        }

        private Control CreateListPanel(string title, DataGridView grid, Control search)
        {
            TableLayoutPanel panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 236F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel.Controls.Add(search, 0, 0);
            panel.Controls.Add(grid, 0, 1);
            return CreateGroup(title, panel);
        }

        private TextBox CreateTextBox(int width)
        {
            return JollibeeTheme.CreateSafeTextBox(width);
        }

        private ComboBox CreateComboBox(int width)
        {
            return JollibeeTheme.CreateSafeComboBox(width);
        }

        private DateTimePicker CreateDatePicker()
        {
            return new DateTimePicker
            {
                Width = 210,
                Height = 26,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Margin = new Padding(4)
            };
        }

        private Button CreateButton(string text, EventHandler handler)
        {
            int width = 82;
            if (text == "Cập nhật trạng thái")
                width = 174;
            else if (text == "Thêm dòng" || text == "Xóa dòng")
                width = 92;
            else if (text == "Làm mới")
                width = 94;
            else if (text.Length > 10)
                width = 104;
            return JollibeeTheme.CreateSafeButton(text, handler, width);
        }

        private Label CreateInlineLabel(string text)
        {
            Label label = JollibeeTheme.CreateInlineLabel(text, 62, 30);
            label.Margin = new Padding(6, 7, 2, 0);
            return label;
        }

        private void AddFilterCell(TableLayoutPanel panel, string label, Control input, int labelColumn, int row)
        {
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(4, 3, 8, 3);
            panel.SetColumnSpan(input, 2);
            panel.Controls.Add(input, labelColumn, row);
        }

        private Label CreateMoneyLabel(string text)
        {
            Label label = JollibeeTheme.CreateStatusLabel(text, 28);
            label.Dock = DockStyle.None;
            label.Width = 170;
            label.Margin = new Padding(4);
            label.ForeColor = JollibeeTheme.DarkRed;
            return label;
        }

        private TextBox AddTextRow(TableLayoutPanel form, string label, int column, int row, bool readOnly)
        {
            TextBox textBox = JollibeeTheme.CreateSafeTextBox(160);
            textBox.Dock = DockStyle.Fill;
            textBox.ReadOnly = readOnly;
            form.Controls.Add(CreateInlineLabel(label), column, row);
            form.Controls.Add(textBox, column + 1, row);
            return textBox;
        }

        private ComboBox AddComboRow(TableLayoutPanel form, string label, int column, int row)
        {
            ComboBox comboBox = JollibeeTheme.CreateSafeComboBox(160);
            comboBox.Dock = DockStyle.Fill;
            form.Controls.Add(CreateInlineLabel(label), column, row);
            form.Controls.Add(comboBox, column + 1, row);
            return comboBox;
        }

        private NumericUpDown AddNumberRow(TableLayoutPanel form, string label, int column, int row)
        {
            NumericUpDown number = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                Margin = new Padding(6, 5, 8, 5)
            };
            form.Controls.Add(CreateInlineLabel(label), column, row);
            form.Controls.Add(number, column + 1, row);
            return number;
        }

        private void BindCombo<T>(ComboBox comboBox, List<T> data, string displayMember, string valueMember, bool keepSelection)
        {
            object selectedValue = keepSelection ? comboBox.SelectedValue : null;
            comboBox.DataSource = data;
            comboBox.DisplayMember = displayMember;
            comboBox.ValueMember = valueMember;

            if (keepSelection && selectedValue != null)
                comboBox.SelectedValue = selectedValue;
            else if (comboBox.Items.Count > 0)
                comboBox.SelectedIndex = 0;
        }

        private int GetSelectedInt(ComboBox comboBox)
        {
            if (comboBox.SelectedValue == null)
                return 0;

            int value;
            return int.TryParse(comboBox.SelectedValue.ToString(), out value) ? value : 0;
        }

        private int GetScopedChiNhanh(ComboBox comboBox)
        {
            return maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : GetSelectedInt(comboBox);
        }

        private string GetSelectedText(ComboBox comboBox, string defaultValue)
        {
            string value = comboBox.SelectedItem == null ? defaultValue : comboBox.Text;
            return !string.IsNullOrWhiteSpace(value) && value.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase)
                ? "Tất cả"
                : value;
        }

        private int? ToNullableId(int value)
        {
            return value > 0 ? (int?)value : null;
        }

        private string NullIfWhiteSpace(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private void GanKhachLe()
        {
            maKhachHangDangChon = 0;
        }

        private string NormalizePhone(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            return new string(text.Where(char.IsDigit).ToArray());
        }

        private bool TryGetMoney(string text, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            string normalized = text.Trim().Replace(",", "").Replace(".", "");
            return decimal.TryParse(normalized, out value);
        }

        private void SelectComboValue(ComboBox comboBox, int value)
        {
            try
            {
                comboBox.SelectedValue = value;
            }
            catch
            {
                if (comboBox.Items.Count > 0)
                    comboBox.SelectedIndex = 0;
            }
        }

        private void SetColumn(DataGridView grid, string name, string header, int width, string format = null)
        {
            if (!grid.Columns.Contains(name))
                return;

            grid.Columns[name].HeaderText = header;
            grid.Columns[name].Width = width;
            grid.Columns[name].FillWeight = width;
            grid.Columns[name].MinimumWidth = Math.Min(width, 90);
            grid.Columns[name].Visible = true;
            if (!string.IsNullOrWhiteSpace(format))
                grid.Columns[name].DefaultCellStyle.Format = format;
        }

        private void FillGridColumns(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible)
                    continue;

                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void HideColumns(DataGridView grid, params string[] names)
        {
            foreach (string name in names)
            {
                if (grid.Columns.Contains(name))
                    grid.Columns[name].Visible = false;
            }
        }

        private void WireSearchShortcut(TextBox textBox, EventHandler handler)
        {
            textBox.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    handler(sender, e);
                    e.SuppressKeyPress = true;
                }
            };
        }

        private void ApplyHints()
        {
            JollibeeTheme.SetHint(txtTimKiem, "Mã đơn, ghi chú, SĐT, chi nhánh...");
            JollibeeTheme.SetHint(cboLocChiNhanh, "Tất cả chi nhánh");
            JollibeeTheme.SetHint(cboLocTrangThai, "Tất cả trạng thái");
            JollibeeTheme.SetHint(cboLocLoaiDon, "Tất cả loại đơn");
            JollibeeTheme.SetHint(cboLocKenh, "Tất cả kênh");
            JollibeeTheme.SetHint(cboLocCaLam, "Tất cả ca");
            JollibeeTheme.SetHint(txtGhiChuNhanDien, "Ghi chú nhận diện đơn");
            JollibeeTheme.SetHint(txtSDTGiaoHang, "Số điện thoại khi Delivery/Hotline");
            JollibeeTheme.SetHint(txtDiaChiGiaoHang, "Địa chỉ giao hàng");
            JollibeeTheme.SetHint(cboChiNhanh, "Chọn chi nhánh");
            JollibeeTheme.SetHint(txtSDTKhachHang, "Nhập SĐT để tìm khách thành viên");
            JollibeeTheme.SetHint(cboNhanVien, "Nhân viên lập đơn");
            JollibeeTheme.SetHint(cboCaLam, "Ca làm xử lý đơn");
            JollibeeTheme.SetHint(cboTongDaiVien, "Bắt buộc nếu Hotline");
            JollibeeTheme.SetHint(cboSanPham, "Chọn món ăn hoặc combo");
            JollibeeTheme.SetHint(txtTimSanPhamPOS, "Tìm món trong tab hiện tại");
            JollibeeTheme.SetHint(txtSoTienThanhToan, "Nhập số tiền thanh toán");
            JollibeeTheme.SetHint(cboKhuyenMaiDonHang, "Chọn khuyến mãi còn hiệu lực");
            JollibeeTheme.SetHint(cboVoucherDonHang, "Chọn voucher còn hạn và còn lượt dùng");
        }

        private class BillPreviewForm : Form
        {
            public BillPreviewForm(ET_DonHang donHang, string phuongThuc, decimal tongTienGoc, decimal giamGia, decimal tongThanhToan)
            {
                Text = "Xem trước hóa đơn";
                StartPosition = FormStartPosition.CenterParent;
                Size = new Size(620, phuongThuc == "ChuyenKhoan" ? 720 : 620);
                MinimumSize = new Size(560, 560);
                Font = new Font("Segoe UI", 9F);

                TableLayoutPanel root = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 5,
                    Padding = new Padding(18)
                };
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, phuongThuc == "ChuyenKhoan" ? 110F : 0F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 106F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

                Label title = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = "JOLLIBEE - HÓA ĐƠN TẠM TÍNH\nKiểm tra thông tin trước khi xác nhận và in",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = JollibeeTheme.DarkRed,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                root.Controls.Add(title, 0, 0);

                DataGridView grid = JollibeeTheme.CreateSafeGrid();
                grid.DataSource = donHang.ChiTiet.Select(x => new
                {
                    Loại = x.LoaiSanPham,
                    Sản_phẩm = x.TenSanPham,
                    SL = x.SoLuong,
                    Đơn_giá = x.DonGia,
                    Thành_tiền = x.ThanhTien,
                    Tùy_chọn = x.TenTuyChonText
                }).ToList();
                root.Controls.Add(grid, 0, 1);

                if (phuongThuc == "ChuyenKhoan")
                {
                    Label qr = new Label
                    {
                        Dock = DockStyle.Fill,
                        Text = "QR CHUYỂN KHOẢN\nNhân viên xác nhận thủ công sau khi khách đã chuyển khoản",
                        BorderStyle = BorderStyle.FixedSingle,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        ForeColor = Color.Teal,
                        Margin = new Padding(0, 8, 0, 8)
                    };
                    root.Controls.Add(qr, 0, 2);
                }

                TableLayoutPanel summary = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 4,
                    Padding = new Padding(0, 8, 0, 0)
                };
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                AddSummary(summary, "Loại đơn", donHang.LoaiDonHang, 0);
                AddSummary(summary, "Phương thức", phuongThuc, 1);
                AddSummary(summary, "Tổng gốc", tongTienGoc.ToString("N0"), 2);
                AddSummary(summary, "Giảm giá", giamGia.ToString("N0"), 3);
                AddSummary(summary, "Cần thu", tongThanhToan.ToString("N0"), 4);
                root.Controls.Add(summary, 0, 3);

                FlowLayoutPanel buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = false
                };
                Button btnConfirm = JollibeeTheme.CreateSafeButton("Xác nhận và in", (s, e) =>
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }, 150);
                Button btnEdit = JollibeeTheme.CreateSafeButton("Chỉnh sửa", (s, e) =>
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }, 110);
                buttons.Controls.Add(btnConfirm);
                buttons.Controls.Add(btnEdit);
                root.Controls.Add(buttons, 0, 4);

                Controls.Add(root);
            }

            private static void AddSummary(TableLayoutPanel panel, string label, string value, int index)
            {
                int row = index / 2;
                int col = index % 2;
                while (panel.RowStyles.Count <= row)
                    panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));

                Label text = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = label + ": " + value,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = index == 4 ? JollibeeTheme.DarkRed : JollibeeTheme.Text,
                    AutoEllipsis = true
                };
                panel.Controls.Add(text, col, row);
            }
        }

        private class HoaDonPreviewForm : Form
        {
            public HoaDonPreviewForm(ET_HoaDonBanHang hoaDon, string note)
            {
                Text = "Xem hóa đơn";
                StartPosition = FormStartPosition.CenterParent;
                Size = new Size(680, 640);
                MinimumSize = new Size(600, 560);
                Font = new Font("Segoe UI", 9F);

                TableLayoutPanel root = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 5,
                    Padding = new Padding(18)
                };
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

                Label title = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = "JOLLIBEE - HÓA ĐƠN #" + hoaDon.MaDonHang + "\n" + (hoaDon.NgayLap.HasValue ? hoaDon.NgayLap.Value.ToString("dd/MM/yyyy HH:mm") : ""),
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = JollibeeTheme.DarkRed,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                root.Controls.Add(title, 0, 0);

                Label notice = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = note ?? "",
                    ForeColor = Color.Teal,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };
                root.Controls.Add(notice, 0, 1);

                DataGridView grid = JollibeeTheme.CreateSafeGrid();
                grid.DataSource = (hoaDon.ChiTiet ?? new List<ET_ChiTietHoaDonBanHang>()).Select(x => new
                {
                    STT = x.STT,
                    Loại = x.LoaiSanPham,
                    Sản_phẩm = x.TenSanPham,
                    SL = x.SoLuong,
                    Đơn_giá = x.DonGia,
                    Thành_tiền = x.ThanhTien,
                    Tùy_chọn = x.TuyChon
                }).ToList();
                root.Controls.Add(grid, 0, 2);

                TableLayoutPanel summary = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 4,
                    Padding = new Padding(0, 10, 0, 0)
                };
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                AddSummary(summary, "Chi nhánh", hoaDon.TenChiNhanh, 0, false);
                AddSummary(summary, "Khách hàng", string.IsNullOrWhiteSpace(hoaDon.TenKhachHang) ? "Khách lẻ" : hoaDon.TenKhachHang, 1, false);
                AddSummary(summary, "Tổng gốc", hoaDon.TongTienGoc.ToString("N0"), 2, false);
                AddSummary(summary, "Giảm giá", hoaDon.GiamGia.ToString("N0"), 3, false);
                AddSummary(summary, "Đã thanh toán", hoaDon.TongDaThanhToan.ToString("N0"), 4, false);
                AddSummary(summary, "Cần thu", hoaDon.TongThanhToan.ToString("N0"), 5, true);
                root.Controls.Add(summary, 0, 3);

                FlowLayoutPanel buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = false
                };
                Button btnClose = JollibeeTheme.CreateSafeButton("Đóng", (s, e) => Close(), 110);
                buttons.Controls.Add(btnClose);
                root.Controls.Add(buttons, 0, 4);

                Controls.Add(root);
            }

            private static void AddSummary(TableLayoutPanel panel, string label, string value, int index, bool highlight)
            {
                int row = index / 2;
                int col = index % 2;
                while (panel.RowStyles.Count <= row)
                    panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));

                Label text = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = label + ": " + (value ?? ""),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = highlight ? JollibeeTheme.DarkRed : JollibeeTheme.Text,
                    AutoEllipsis = true
                };
                panel.Controls.Add(text, col, row);
            }
        }
    }
}
