using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class ucQuanLyKhoNguyenLieu : UserControl
    {
        private readonly BUS_QuanLyKhoNguyenLieu bus = new BUS_QuanLyKhoNguyenLieu();
        private readonly int maChiNhanhGioiHan;
        private readonly string tabCoDinh;
        private TableLayoutPanel rootLayoutKho;
        private TabControl tabs;
        private Label lblRoleNotice;

        private DataGridView dgvNguyenLieu;
        private TextBox txtTimKiem;
        private ComboBox cboLocLoai;
        private ComboBox cboLocDonViTinh;

        private TextBox txtMaNguyenLieu;
        private TextBox txtTenNguyenLieu;
        private TextBox txtDonViTinh;
        private TextBox txtLoai;
        private TextBox txtGhiChu;

        private DataGridView dgvKhoTong;
        private TextBox txtTimKiemKhoTong;

        private TextBox txtMaKhoTong;
        private TextBox txtTenKhoTong;
        private TextBox txtDiaChiKhoTong;

        private DataGridView dgvTonKhoTong;
        private TextBox txtTimKiemTonKho;
        private ComboBox cboLocKhoTon;
        private ComboBox cboLocLoaiTon;
        private ComboBox cboLocDonViTon;
        private ComboBox cboCongKhoTon;
        private ComboBox cboCongNguyenLieuTon;
        private TextBox txtSoLuongCongTon;

        private readonly BindingList<ET_ChiTietYeuCauNguyenLieu> chiTietYeuCauTam = new BindingList<ET_ChiTietYeuCauNguyenLieu>();
        private DataGridView dgvPhieuYeuCau;
        private DataGridView dgvChiTietYeuCau;
        private TextBox txtTimKiemYeuCau;
        private ComboBox cboLocChiNhanhYeuCau;
        private ComboBox cboLocTrangThaiYeuCau;
        private TextBox txtMaPhieuYeuCau;
        private ComboBox cboChiNhanhYeuCau;
        private DateTimePicker dtpNgayYeuCau;
        private ComboBox cboNguyenLieuYeuCau;
        private TextBox txtSoLuongYeuCau;

        private DataGridView dgvKhoChiNhanh;
        private TextBox txtTimKiemKhoChiNhanh;
        private ComboBox cboLocChiNhanhKho;
        private ComboBox cboLocLoaiKhoChiNhanh;
        private ComboBox cboLocDonViKhoChiNhanh;

        private DataGridView dgvPhieuXuatYeuCau;
        private DataGridView dgvPhieuXuat;
        private DataGridView dgvChiTietXuat;
        private TextBox txtTimKiemPhieuXuat;
        private ComboBox cboLocChiNhanhXuat;
        private DateTimePicker dtpTuNgayXuat;
        private DateTimePicker dtpDenNgayXuat;
        private TextBox txtMaPhieuYeuCauXuat;
        private TextBox txtMaPhieuXuat;
        private ComboBox cboKhoTongXuat;
        private ComboBox cboNhanVienXuat;

        public ucQuanLyKhoNguyenLieu()
            : this(AppSession.MaChiNhanhGioiHan)
        {
        }

        public ucQuanLyKhoNguyenLieu(int maChiNhanhGioiHan)
            : this(maChiNhanhGioiHan, null)
        {
        }

        public ucQuanLyKhoNguyenLieu(int maChiNhanhGioiHan, string tabCoDinh)
        {
            this.maChiNhanhGioiHan = maChiNhanhGioiHan;
            this.tabCoDinh = tabCoDinh;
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
            AutoScrollMinSize = new Size(1120, 640);
            Name = "ucQuanLyKhoNguyenLieu";
            Size = new Size(1180, 620);
            ResumeLayout(false);
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        private void BuildLayout()
        {
            Controls.Clear();

            rootLayoutKho = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            rootLayoutKho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayoutKho.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            rootLayoutKho.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblRoleNotice = JollibeeTheme.CreateNoticeLabel("", 40);
            lblRoleNotice.Dock = DockStyle.Fill;
            lblRoleNotice.Visible = false;
            rootLayoutKho.Controls.Add(lblRoleNotice, 0, 0);

            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Multiline = true,
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(150, 30)
            };

            tabs.TabPages.Add(CreateNguyenLieuTab());
            tabs.TabPages.Add(CreateKhoTongTab());
            tabs.TabPages.Add(CreateTonKhoTongTab());
            tabs.TabPages.Add(CreateYeuCauNguyenLieuTab());
            tabs.TabPages.Add(CreatePhieuXuatKhoTab());
            tabs.TabPages.Add(CreateKhoChiNhanhTab());
            rootLayoutKho.Controls.Add(tabs, 0, 1);
            Controls.Add(rootLayoutKho);
        }

        private void ApplyRolePermissions()
        {
            if (AppSession.CurrentUser == null)
                return;

            if (AppSession.CurrentUser.LaAdmin)
            {
                if (!string.IsNullOrWhiteSpace(tabCoDinh))
                    KeepTabs(tabCoDinh);
                else
                    KeepTabs("Nguyên liệu", "Kho tổng", "Tồn kho tổng", "Yêu cầu nguyên liệu", "Phiếu xuất kho");
                AddRoleNotice("Admin quản lý nguyên liệu, kho tổng, cộng tồn kho tổng, xem yêu cầu và xuất kho cho chi nhánh.");
                return;
            }

            if (AppSession.CurrentUser.LaQuanLyChiNhanh)
            {
                if (!string.IsNullOrWhiteSpace(tabCoDinh))
                    KeepTabs(tabCoDinh);
                else
                    KeepTabs("Yêu cầu nguyên liệu", "Phiếu xuất kho", "Kho chi nhánh");
                DisableButtonsByText(this, "Xuất kho");
                AddRoleNotice("Quản lý chi nhánh được tạo/xem yêu cầu nguyên liệu, xem phiếu xuất và xem tồn kho của chi nhánh mình.");
                return;
            }

            KeepTabs("Phiếu xuất kho", "Kho chi nhánh");
            DisableMutationButtons(this);
            AddRoleNotice("Nhân viên được xem tồn kho chi nhánh và phiếu xuất liên quan, không được thao tác kho tổng hoặc tạo phiếu kho.");
        }

        private void KeepTabs(params string[] allowedTabs)
        {
            for (int i = tabs.TabPages.Count - 1; i >= 0; i--)
            {
                if (!allowedTabs.Contains(tabs.TabPages[i].Text))
                    tabs.TabPages.RemoveAt(i);
            }
        }

        private void DisableMutationButtons(Control root)
        {
            foreach (Control control in root.Controls)
            {
                Button button = control as Button;
                if (button != null && IsMutationButton(button.Text))
                {
                    button.Enabled = false;
                    button.BackColor = Color.FromArgb(160, 160, 160);
                    button.FlatAppearance.BorderColor = Color.FromArgb(130, 130, 130);
                    button.Cursor = Cursors.Default;
                }

                DisableMutationButtons(control);
            }
        }

        private void DisableButtonsByText(Control root, params string[] texts)
        {
            foreach (Control control in root.Controls)
            {
                Button button = control as Button;
                if (button != null && texts.Contains((button.Text ?? "").Trim(), StringComparer.OrdinalIgnoreCase))
                {
                    button.Enabled = false;
                    button.BackColor = Color.FromArgb(160, 160, 160);
                    button.FlatAppearance.BorderColor = Color.FromArgb(130, 130, 130);
                    button.Cursor = Cursors.Default;
                }

                DisableButtonsByText(control, texts);
            }
        }

        private bool IsMutationButton(string text)
        {
            string normalized = (text ?? "").Trim().ToLowerInvariant();
            return normalized == "thêm"
                || normalized == "sửa"
                || normalized == "xóa"
                || normalized == "thêm dòng"
                || normalized == "xóa dòng"
                || normalized == "lưu phiếu"
                || normalized == "xóa phiếu"
                || normalized == "hủy phiếu"
                || normalized == "xuất kho";
        }

        private void AddRoleNotice(string message)
        {
            if (lblRoleNotice != null && rootLayoutKho != null)
            {
                lblRoleNotice.Text = message;
                lblRoleNotice.Visible = true;
                rootLayoutKho.RowStyles[0].Height = 40F;
                return;
            }

            Label notice = JollibeeTheme.CreateNoticeLabel(message, 40);
            Controls.Add(notice);
            notice.BringToFront();
        }

        private TabPage CreateNguyenLieuTab()
        {
            TabPage page = new TabPage("Nguyên liệu") { Padding = new Padding(4) };
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));

            dgvNguyenLieu = CreateGrid();
            dgvNguyenLieu.CellClick += dgvNguyenLieu_CellClick;

            FlowLayoutPanel search = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = 82,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 6, 0, 4)
            };
            txtTimKiem = CreateTextBox(220);
            cboLocLoai = CreateComboBox(150);
            cboLocDonViTinh = CreateComboBox(150);
            WireSearchShortcut(txtTimKiem, btnTimKiem_Click);
            search.Controls.AddRange(new Control[]
            {
                CreateFilterField("Từ khóa", txtTimKiem),
                CreateFilterField("Loại", cboLocLoai),
                CreateFilterField("Đơn vị", cboLocDonViTinh),
                CreateFilterButton("Tìm", btnTimKiem_Click),
                CreateFilterButton("Làm mới", btnLamMoi_Click)
            });

            root.Controls.Add(CreateListPanel("Danh sách nguyên liệu", dgvNguyenLieu, search), 0, 0);

            TableLayoutPanel form = CreateFormLayout();
            txtMaNguyenLieu = AddTextRow(form, "Mã nguyên liệu", true);
            txtTenNguyenLieu = AddTextRow(form, "Tên nguyên liệu", false);
            txtDonViTinh = AddTextRow(form, "Đơn vị tính", false);
            txtLoai = AddTextRow(form, "Loại", false);
            txtGhiChu = AddTextRow(form, "Ghi chú", false);
            txtGhiChu.Multiline = true;
            txtGhiChu.Height = 72;
            AddButtonRow(form,
                CreateButton("Thêm", btnThem_Click),
                CreateButton("Sửa", btnSua_Click),
                CreateButton("Xóa", btnXoa_Click),
                CreateButton("Làm mới", btnLamMoi_Click));

            root.Controls.Add(CreateGroup("Thông tin nguyên liệu", form), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private TabPage CreateKhoTongTab()
        {
            TabPage page = new TabPage("Kho tổng") { Padding = new Padding(4) };
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));

            dgvKhoTong = CreateGrid();
            dgvKhoTong.CellClick += dgvKhoTong_CellClick;

            FlowLayoutPanel search = new FlowLayoutPanel { Dock = DockStyle.Fill, Height = 82 };
            txtTimKiemKhoTong = CreateTextBox(300);
            WireSearchShortcut(txtTimKiemKhoTong, btnTimKiemKhoTong_Click);
            search.Controls.AddRange(new Control[]
            {
                CreateFilterField("Từ khóa", txtTimKiemKhoTong),
                CreateFilterButton("Tìm", btnTimKiemKhoTong_Click),
                CreateFilterButton("Làm mới", btnLamMoiKhoTong_Click)
            });

            root.Controls.Add(CreateListPanel("Danh sách kho tổng", dgvKhoTong, search), 0, 0);

            TableLayoutPanel form = CreateFormLayout();
            txtMaKhoTong = AddTextRow(form, "Mã kho tổng", true);
            txtTenKhoTong = AddTextRow(form, "Tên kho tổng", false);
            txtDiaChiKhoTong = AddTextRow(form, "Địa chỉ", false);
            txtDiaChiKhoTong.Multiline = true;
            txtDiaChiKhoTong.Height = 86;
            AddButtonRow(form,
                CreateButton("Thêm", btnThemKhoTong_Click),
                CreateButton("Sửa", btnSuaKhoTong_Click),
                CreateButton("Xóa", btnXoaKhoTong_Click),
                CreateButton("Làm mới", btnLamMoiKhoTong_Click));

            root.Controls.Add(CreateGroup("Thông tin kho tổng", form), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private TabPage CreateTonKhoTongTab()
        {
            TabPage page = new TabPage("Tồn kho tổng") { Padding = new Padding(4) };
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 154F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel search = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = 150,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 6, 0, 4)
            };
            txtTimKiemTonKho = CreateTextBox(310);
            cboLocKhoTon = CreateComboBox(190);
            cboLocLoaiTon = CreateComboBox(170);
            cboLocDonViTon = CreateComboBox(170);
            cboCongKhoTon = CreateComboBox(190);
            cboCongNguyenLieuTon = CreateComboBox(230);
            txtSoLuongCongTon = CreateTextBox(120);
            WireSearchShortcut(txtTimKiemTonKho, btnTimKiemTonKho_Click);
            search.Controls.AddRange(new Control[]
            {
                CreateFilterField("Từ khóa", txtTimKiemTonKho),
                CreateFilterField("Kho", cboLocKhoTon),
                CreateFilterField("Loại", cboLocLoaiTon),
                CreateFilterField("Đơn vị", cboLocDonViTon),
                CreateFilterButton("Tìm", btnTimKiemTonKho_Click),
                CreateFilterButton("Làm mới", btnLamMoiTonKho_Click),
                CreateFilterField("Kho cộng", cboCongKhoTon),
                CreateFilterField("Nguyên liệu", cboCongNguyenLieuTon),
                CreateFilterField("Số lượng cộng", txtSoLuongCongTon),
                CreateFilterButton("Cộng kho", btnCongTonKho_Click)
            });

            dgvTonKhoTong = CreateGrid();
            root.Controls.Add(search, 0, 0);
            root.Controls.Add(dgvTonKhoTong, 0, 1);
            page.Controls.Add(CreateGroup("Tồn kho tổng hiện tại", root));
            return page;
        }

        private TabPage CreateYeuCauNguyenLieuTab()
        {
            TabPage page = new TabPage("Yêu cầu nguyên liệu") { Padding = new Padding(4) };
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));

            dgvPhieuYeuCau = CreateGrid();
            dgvPhieuYeuCau.CellClick += dgvPhieuYeuCau_CellClick;

            FlowLayoutPanel search = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = 104,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 6, 0, 4)
            };
            txtTimKiemYeuCau = CreateTextBox(260);
            cboLocChiNhanhYeuCau = CreateComboBox(190);
            cboLocTrangThaiYeuCau = CreateComboBox(170);
            BindTrangThaiYeuCauCombo(cboLocTrangThaiYeuCau, true);
            WireSearchShortcut(txtTimKiemYeuCau, btnTimKiemYeuCau_Click);
            search.Controls.AddRange(new Control[]
            {
                CreateFilterField("Từ khóa", txtTimKiemYeuCau),
                CreateFilterField("Chi nhánh", cboLocChiNhanhYeuCau),
                CreateFilterField("Trạng thái", cboLocTrangThaiYeuCau),
                CreateFilterButton("Tìm", btnTimKiemYeuCau_Click),
                CreateFilterButton("Làm mới", btnLamMoiYeuCau_Click)
            });

            root.Controls.Add(CreateListPanel("Danh sách phiếu yêu cầu", dgvPhieuYeuCau, search), 0, 0);
            root.Controls.Add(CreateGroup("Tạo phiếu yêu cầu", CreateYeuCauForm()), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private Control CreateYeuCauForm()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(4)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            TableLayoutPanel form = CreateYeuCauHeaderLayout();
            txtMaPhieuYeuCau = CreateTextBox(0);
            txtMaPhieuYeuCau.ReadOnly = true;
            txtMaPhieuYeuCau.Width = 1;
            cboChiNhanhYeuCau = CreateComboBox(0);
            dtpNgayYeuCau = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy HH:mm",
                Margin = new Padding(0, 5, 0, 4)
            };
            AddPhieuNhapHeaderField(form, "Mã phiếu yêu cầu", txtMaPhieuYeuCau, 0, 0, 2);
            AddPhieuNhapHeaderField(form, "Chi nhánh", cboChiNhanhYeuCau, 0, 1);
            AddPhieuNhapHeaderField(form, "Ngày yêu cầu", dtpNgayYeuCau, 1, 1);
            panel.Controls.Add(form, 0, 0);

            TableLayoutPanel detailInput = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(4, 10, 4, 4)
            };
            detailInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            detailInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            detailInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            detailInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            detailInput.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            cboNguyenLieuYeuCau = CreateComboBox(230);
            txtSoLuongYeuCau = CreateTextBox(100);
            AddCompactInput(detailInput, "Nguyên liệu", cboNguyenLieuYeuCau, 0, 0);
            AddCompactInput(detailInput, "Số lượng", txtSoLuongYeuCau, 1, 0);

            Button btnThemDongYeuCau = CreateButton("Thêm dòng", btnThemDongYeuCau_Click);
            Button btnXoaDongYeuCau = CreateButton("Xóa dòng", btnXoaDongYeuCau_Click);
            btnThemDongYeuCau.Width = 112;
            btnXoaDongYeuCau.Width = 108;
            btnThemDongYeuCau.Margin = new Padding(4, 34, 4, 4);
            btnXoaDongYeuCau.Margin = new Padding(4, 34, 4, 4);
            detailInput.Controls.Add(btnThemDongYeuCau, 2, 0);
            detailInput.Controls.Add(btnXoaDongYeuCau, 3, 0);
            panel.Controls.Add(detailInput, 0, 1);

            dgvChiTietYeuCau = CreateGrid();
            dgvChiTietYeuCau.DataSource = chiTietYeuCauTam;
            panel.Controls.Add(dgvChiTietYeuCau, 0, 2);

            FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            actions.Controls.AddRange(new Control[]
            {
                CreateButton("Lưu phiếu", btnLuuYeuCau_Click),
                CreateButton("Hủy phiếu", btnHuyYeuCau_Click),
                CreateButton("Làm mới", btnLamMoiYeuCau_Click)
            });
            panel.Controls.Add(actions, 0, 3);

            return panel;
        }

        private TabPage CreatePhieuXuatKhoTab()
        {
            TabPage page = new TabPage("Phiếu xuất kho") { Padding = new Padding(4) };
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));

            FlowLayoutPanel search = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = 104,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 6, 0, 4)
            };
            txtTimKiemPhieuXuat = CreateTextBox(300);
            cboLocChiNhanhXuat = CreateComboBox(190);
            dtpTuNgayXuat = CreateDateFilterPicker();
            dtpDenNgayXuat = CreateDateFilterPicker();
            WireSearchShortcut(txtTimKiemPhieuXuat, btnTimKiemPhieuXuat_Click);
            search.Controls.AddRange(new Control[]
            {
                CreateFilterField("Từ khóa", txtTimKiemPhieuXuat),
                CreateFilterField("Chi nhánh", cboLocChiNhanhXuat),
                CreateFilterField("Từ ngày", dtpTuNgayXuat),
                CreateFilterField("Đến ngày", dtpDenNgayXuat),
                CreateFilterButton("Tìm", btnTimKiemPhieuXuat_Click),
                CreateFilterButton("Làm mới", btnLamMoiPhieuXuat_Click)
            });

            dgvPhieuXuatYeuCau = CreateGrid();
            dgvPhieuXuatYeuCau.CellClick += dgvPhieuXuatYeuCau_CellClick;
            root.Controls.Add(CreateListPanel("Phiếu yêu cầu chờ xuất", dgvPhieuXuatYeuCau, search), 0, 0);

            TableLayoutPanel right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 224F));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            right.Controls.Add(CreateGroup("Thông tin xuất kho", CreatePhieuXuatForm()), 0, 0);
            dgvChiTietXuat = CreateGrid();
            right.Controls.Add(CreateGroup("Chi tiết nguyên liệu", dgvChiTietXuat), 0, 1);
            dgvPhieuXuat = CreateGrid();
            dgvPhieuXuat.CellClick += dgvPhieuXuat_CellClick;
            right.Controls.Add(CreateGroup("Lịch sử phiếu xuất", dgvPhieuXuat), 0, 2);
            root.Controls.Add(right, 1, 0);

            page.Controls.Add(root);
            return page;
        }

        private Control CreatePhieuXuatForm()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(4)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            TableLayoutPanel form = CreateYeuCauHeaderLayout();
            txtMaPhieuYeuCauXuat = CreateTextBox(0);
            txtMaPhieuYeuCauXuat.ReadOnly = true;
            txtMaPhieuYeuCauXuat.Width = 1;
            txtMaPhieuXuat = CreateTextBox(0);
            txtMaPhieuXuat.ReadOnly = true;
            txtMaPhieuXuat.Width = 1;
            cboKhoTongXuat = CreateComboBox(0);
            cboNhanVienXuat = CreateComboBox(0);
            AddPhieuNhapHeaderField(form, "Mã phiếu yêu cầu", txtMaPhieuYeuCauXuat, 0, 0);
            AddPhieuNhapHeaderField(form, "Mã phiếu xuất", txtMaPhieuXuat, 1, 0);
            AddPhieuNhapHeaderField(form, "Kho tổng xuất", cboKhoTongXuat, 0, 1);
            AddPhieuNhapHeaderField(form, "Nhân viên xuất", cboNhanVienXuat, 1, 1);
            panel.Controls.Add(form, 0, 0);

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(10, 24, 0, 0),
                WrapContents = false
            };
            Button btnXuatKho = CreateButton("Xuất kho", btnXuatKho_Click);
            Button btnLamMoiXuat = CreateButton("Làm mới", btnLamMoiPhieuXuat_Click);
            btnXuatKho.Width = 110;
            btnLamMoiXuat.Width = 110;
            btnXuatKho.Margin = new Padding(0, 0, 0, 12);
            btnLamMoiXuat.Margin = new Padding(0);
            actions.Controls.AddRange(new Control[] { btnXuatKho, btnLamMoiXuat });
            panel.Controls.Add(actions, 1, 0);

            return panel;
        }

        private TabPage CreateKhoChiNhanhTab()
        {
            TabPage page = new TabPage("Kho chi nhánh") { Padding = new Padding(4) };
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel search = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = 104,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 6, 0, 4)
            };
            txtTimKiemKhoChiNhanh = CreateTextBox(310);
            cboLocChiNhanhKho = CreateComboBox(190);
            cboLocLoaiKhoChiNhanh = CreateComboBox(170);
            cboLocDonViKhoChiNhanh = CreateComboBox(170);
            WireSearchShortcut(txtTimKiemKhoChiNhanh, btnTimKiemKhoChiNhanh_Click);
            search.Controls.AddRange(new Control[]
            {
                CreateFilterField("Từ khóa", txtTimKiemKhoChiNhanh),
                CreateFilterField("Chi nhánh", cboLocChiNhanhKho),
                CreateFilterField("Loại", cboLocLoaiKhoChiNhanh),
                CreateFilterField("Đơn vị", cboLocDonViKhoChiNhanh),
                CreateFilterButton("Tìm", btnTimKiemKhoChiNhanh_Click),
                CreateFilterButton("Làm mới", btnLamMoiKhoChiNhanh_Click)
            });

            dgvKhoChiNhanh = CreateGrid();
            root.Controls.Add(search, 0, 0);
            root.Controls.Add(dgvKhoChiNhanh, 0, 1);
            page.Controls.Add(CreateGroup("Tồn kho chi nhánh hiện tại", root));
            return page;
        }

        private void ApplyHints()
        {
            JollibeeTheme.SetHint(txtTimKiem, "Nhập tên, loại hoặc đơn vị tính");
            JollibeeTheme.SetHint(cboLocLoai, "Tất cả loại");
            JollibeeTheme.SetHint(cboLocDonViTinh, "Tất cả đơn vị");
            JollibeeTheme.SetHint(txtMaNguyenLieu, "Tự động khi thêm mới");
            JollibeeTheme.SetHint(txtTenNguyenLieu, "Ví dụ: Thịt gà, Bột chiên, Dầu ăn");
            JollibeeTheme.SetHint(txtDonViTinh, "Ví dụ: kg, lít, gói, chai");
            JollibeeTheme.SetHint(txtLoai, "Ví dụ: Thịt, Gia vị, Rau củ, Bao bì");
            JollibeeTheme.SetHint(txtGhiChu, "Ghi chú thêm nếu có");

            JollibeeTheme.SetHint(txtTimKiemKhoTong, "Nhập tên kho hoặc địa chỉ");
            JollibeeTheme.SetHint(txtMaKhoTong, "Tự động khi thêm mới");
            JollibeeTheme.SetHint(txtTenKhoTong, "Ví dụ: Kho tổng trung tâm");
            JollibeeTheme.SetHint(txtDiaChiKhoTong, "Địa chỉ kho tổng");

            JollibeeTheme.SetHint(txtTimKiemTonKho, "Nhập tên kho, nguyên liệu, loại hoặc đơn vị");
            JollibeeTheme.SetHint(cboLocKhoTon, "Tất cả kho");
            JollibeeTheme.SetHint(cboLocLoaiTon, "Tất cả loại");
            JollibeeTheme.SetHint(cboLocDonViTon, "Tất cả đơn vị");
            JollibeeTheme.SetHint(cboCongKhoTon, "Chọn kho tổng cần cộng");
            JollibeeTheme.SetHint(cboCongNguyenLieuTon, "Chọn nguyên liệu cần cộng");
            JollibeeTheme.SetHint(txtSoLuongCongTon, "Ví dụ: 10");

            JollibeeTheme.SetHint(txtTimKiemYeuCau, "Nhập mã phiếu, chi nhánh hoặc trạng thái");
            JollibeeTheme.SetHint(cboLocChiNhanhYeuCau, "Tất cả chi nhánh");
            JollibeeTheme.SetHint(cboLocTrangThaiYeuCau, "Tất cả trạng thái");
            JollibeeTheme.SetHint(txtMaPhieuYeuCau, "Tự động khi lưu phiếu");
            JollibeeTheme.SetHint(cboChiNhanhYeuCau, "Chọn chi nhánh yêu cầu");
            JollibeeTheme.SetHint(cboNguyenLieuYeuCau, "Chọn nguyên liệu yêu cầu");
            JollibeeTheme.SetHint(txtSoLuongYeuCau, "Ví dụ: 5");

            JollibeeTheme.SetHint(txtTimKiemPhieuXuat, "Nhập mã phiếu, chi nhánh, kho hoặc nhân viên");
            JollibeeTheme.SetHint(cboLocChiNhanhXuat, "Tất cả chi nhánh");
            JollibeeTheme.SetHint(txtMaPhieuYeuCauXuat, "Chọn phiếu yêu cầu bên trái");
            JollibeeTheme.SetHint(txtMaPhieuXuat, "Tự động khi xuất kho");
            JollibeeTheme.SetHint(cboKhoTongXuat, "Chọn kho tổng để trừ tồn");
            JollibeeTheme.SetHint(cboNhanVienXuat, "Chọn nhân viên xuất kho");

            JollibeeTheme.SetHint(txtTimKiemKhoChiNhanh, "Nhập tên chi nhánh, nguyên liệu, loại hoặc đơn vị");
            JollibeeTheme.SetHint(cboLocChiNhanhKho, "Tất cả chi nhánh");
            JollibeeTheme.SetHint(cboLocLoaiKhoChiNhanh, "Tất cả loại");
            JollibeeTheme.SetHint(cboLocDonViKhoChiNhanh, "Tất cả đơn vị");
        }

        private void TryLoadAll()
        {
            try
            {
                LoadAll();
            }
            catch (Exception ex)
            {
                ShowDataError(ex.Message);
            }
        }

        private void LoadAll()
        {
            if (AppSession.CurrentUser != null && AppSession.CurrentUser.LaQuanLyChiNhanh)
            {
                LoadComboYeuCau();
                LoadDanhSachPhieuYeuCau();
                LoadComboKhoChiNhanh();
                LoadDanhSachKhoChiNhanh();
                return;
            }

            if (AppSession.CurrentUser != null && AppSession.CurrentUser.LaNhanVien)
            {
                LoadComboKhoChiNhanh();
                LoadDanhSachKhoChiNhanh();
                return;
            }

            LoadComboLoc();
            LoadDanhSachNguyenLieu();
            LoadDanhSachKhoTong();
            LoadComboTonKho();
            LoadDanhSachTonKhoTong();
            LoadComboYeuCau();
            LoadDanhSachPhieuYeuCau();
            LoadComboPhieuXuat();
            LoadDanhSachPhieuXuat();
            LoadComboKhoChiNhanh();
            LoadDanhSachKhoChiNhanh();
        }

        private void LoadComboLoc()
        {
            BindFilterCombo(cboLocLoai, bus.LayDanhSachLoaiNguyenLieu(), "Tất cả loại");
            BindFilterCombo(cboLocDonViTinh, bus.LayDanhSachDonViTinh(), "Tất cả đơn vị");
        }

        private void LoadDanhSachNguyenLieu()
        {
            dgvNguyenLieu.DataSource = null;
            dgvNguyenLieu.DataSource = bus.LayDanhSachNguyenLieu();
            SetNguyenLieuHeaders(dgvNguyenLieu);
        }

        private void LoadDanhSachKhoTong()
        {
            dgvKhoTong.DataSource = null;
            dgvKhoTong.DataSource = bus.LayDanhSachKhoTong();
            SetKhoTongHeaders(dgvKhoTong);
        }

        private void LoadComboTonKho()
        {
            List<ET_KhoTong> dsKho = bus.LayDanhSachKhoTong();
            BindEntityCombo(cboCongKhoTon, dsKho.ToList(), "TenKho", "MaKhoTong");
            BindEntityCombo(cboCongNguyenLieuTon, bus.LayDanhSachNguyenLieu(), "TenNguyenLieu", "MaNguyenLieu");
            dsKho.Insert(0, new ET_KhoTong { MaKhoTong = 0, TenKho = "Tất cả kho" });
            BindEntityCombo(cboLocKhoTon, dsKho, "TenKho", "MaKhoTong");
            BindFilterCombo(cboLocLoaiTon, bus.LayDanhSachLoaiNguyenLieu(), "Tất cả loại");
            BindFilterCombo(cboLocDonViTon, bus.LayDanhSachDonViTinh(), "Tất cả đơn vị");
        }

        private void LoadDanhSachTonKhoTong()
        {
            dgvTonKhoTong.DataSource = null;
            dgvTonKhoTong.DataSource = bus.LayDanhSachTonKhoTong();
            SetTonKhoTongHeaders(dgvTonKhoTong);
        }

        private void LoadComboYeuCau()
        {
            List<ET_ComboChiNhanh> dsChiNhanh = bus.LayDanhSachChiNhanhYeuCau();
            if (maChiNhanhGioiHan > 0)
                dsChiNhanh = dsChiNhanh.Where(x => x.MaChiNhanh == maChiNhanhGioiHan).ToList();
            BindEntityCombo(cboChiNhanhYeuCau, dsChiNhanh, "TenChiNhanh", "MaChiNhanh");
            cboChiNhanhYeuCau.Enabled = maChiNhanhGioiHan <= 0;

            List<ET_ComboChiNhanh> dsLocChiNhanh = bus.LayDanhSachChiNhanhYeuCau();
            if (maChiNhanhGioiHan > 0)
                dsLocChiNhanh = dsLocChiNhanh.Where(x => x.MaChiNhanh == maChiNhanhGioiHan).ToList();
            else
                dsLocChiNhanh.Insert(0, new ET_ComboChiNhanh { MaChiNhanh = 0, TenChiNhanh = "Tất cả chi nhánh" });
            BindEntityCombo(cboLocChiNhanhYeuCau, dsLocChiNhanh, "TenChiNhanh", "MaChiNhanh");
            cboLocChiNhanhYeuCau.Enabled = maChiNhanhGioiHan <= 0;
            BindTrangThaiYeuCauCombo(cboLocTrangThaiYeuCau, true, "Tất cả trạng thái");
            BindEntityCombo(cboNguyenLieuYeuCau, bus.LayDanhSachNguyenLieu(), "TenNguyenLieu", "MaNguyenLieu");
        }

        private void LoadDanhSachPhieuYeuCau()
        {
            dgvPhieuYeuCau.DataSource = null;
            dgvPhieuYeuCau.DataSource = maChiNhanhGioiHan > 0
                ? bus.TimKiemPhieuYeuCauNguyenLieu("", maChiNhanhGioiHan, "Tất cả")
                : bus.LayDanhSachPhieuYeuCauNguyenLieu();
            SetPhieuYeuCauHeaders(dgvPhieuYeuCau);
            SetChiTietYeuCauHeaders(dgvChiTietYeuCau);
        }

        private void LoadComboPhieuXuat()
        {
            List<ET_ComboChiNhanh> dsChiNhanh = bus.LayDanhSachChiNhanhYeuCau();
            if (maChiNhanhGioiHan > 0)
                dsChiNhanh = dsChiNhanh.Where(x => x.MaChiNhanh == maChiNhanhGioiHan).ToList();
            else
                dsChiNhanh.Insert(0, new ET_ComboChiNhanh { MaChiNhanh = 0, TenChiNhanh = "Tất cả chi nhánh" });
            BindEntityCombo(cboLocChiNhanhXuat, dsChiNhanh, "TenChiNhanh", "MaChiNhanh");
            cboLocChiNhanhXuat.Enabled = maChiNhanhGioiHan <= 0;
            BindEntityCombo(cboKhoTongXuat, bus.LayDanhSachKhoTong(), "TenKho", "MaKhoTong");
            BindEntityCombo(cboNhanVienXuat, bus.LayDanhSachNhanVienNhapKho(), "TenNhanVien", "MaNhanVien");
        }

        private void LoadDanhSachPhieuXuat()
        {
            dgvPhieuXuatYeuCau.DataSource = null;
            dgvPhieuXuatYeuCau.DataSource = bus.TimKiemPhieuYeuCauNguyenLieu("", maChiNhanhGioiHan, "Chờ xử lý");
            SetPhieuYeuCauHeaders(dgvPhieuXuatYeuCau);

            dgvPhieuXuat.DataSource = null;
            dgvPhieuXuat.DataSource = bus.LayDanhSachPhieuXuatKho();
            SetPhieuXuatHeaders(dgvPhieuXuat);
            SetChiTietYeuCauHeaders(dgvChiTietXuat);
        }

        private void LoadComboKhoChiNhanh()
        {
            List<ET_ComboChiNhanh> dsChiNhanh = bus.LayDanhSachChiNhanhYeuCau();
            if (maChiNhanhGioiHan > 0)
                dsChiNhanh = dsChiNhanh.Where(x => x.MaChiNhanh == maChiNhanhGioiHan).ToList();
            else
                dsChiNhanh.Insert(0, new ET_ComboChiNhanh { MaChiNhanh = 0, TenChiNhanh = "Tất cả chi nhánh" });
            BindEntityCombo(cboLocChiNhanhKho, dsChiNhanh, "TenChiNhanh", "MaChiNhanh");
            cboLocChiNhanhKho.Enabled = maChiNhanhGioiHan <= 0;
            BindFilterCombo(cboLocLoaiKhoChiNhanh, bus.LayDanhSachLoaiNguyenLieu(), "Tất cả loại");
            BindFilterCombo(cboLocDonViKhoChiNhanh, bus.LayDanhSachDonViTinh(), "Tất cả đơn vị");
        }

        private void LoadDanhSachKhoChiNhanh()
        {
            dgvKhoChiNhanh.DataSource = null;
            dgvKhoChiNhanh.DataSource = maChiNhanhGioiHan > 0
                ? bus.TimKiemKhoChiNhanh("", maChiNhanhGioiHan, "Tất cả", "Tất cả")
                : bus.LayDanhSachKhoChiNhanh();
            SetKhoChiNhanhHeaders(dgvKhoChiNhanh);
        }

        private void ShowDataError(string message)
        {
            Control oldMessage = Controls["lblDataError"];
            if (oldMessage != null)
                Controls.Remove(oldMessage);

            Label errorLabel = JollibeeTheme.CreateNoticeLabel("Không thể tải dữ liệu kho & nguyên liệu: " + message, 44);
            errorLabel.Name = "lblDataError";

            Controls.Add(errorLabel);
            errorLabel.BringToFront();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.ThemNguyenLieu(GetNguyenLieuFromForm(), out thongBao);
            ShowResult(kq, thongBao, ReloadAfterChange, ClearForm);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.SuaNguyenLieu(GetNguyenLieuFromForm(), out thongBao);
            ShowResult(kq, thongBao, ReloadAfterChange, ClearForm);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int maNguyenLieu = GetInt(txtMaNguyenLieu.Text);
            if (maNguyenLieu <= 0)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa");
                return;
            }

            if (!ConfirmDelete("nguyên liệu này"))
                return;

            string thongBao;
            bool kq = bus.XoaNguyenLieu(maNguyenLieu, out thongBao);
            ShowResult(kq, thongBao, ReloadAfterChange, ClearForm);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvNguyenLieu.DataSource = null;
            dgvNguyenLieu.DataSource = bus.TimKiemNguyenLieu(txtTimKiem.Text.Trim(), NormalizeFilterText(cboLocLoai.Text), NormalizeFilterText(cboLocDonViTinh.Text));
            SetNguyenLieuHeaders(dgvNguyenLieu);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            ClearForm();
            LoadAll();
        }

        private void dgvNguyenLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_NguyenLieu item = GetBoundItem<ET_NguyenLieu>(dgvNguyenLieu, e.RowIndex);
            if (item == null)
                return;

            txtMaNguyenLieu.Text = item.MaNguyenLieu.ToString();
            txtTenNguyenLieu.Text = item.TenNguyenLieu;
            txtDonViTinh.Text = item.DonViTinh;
            txtLoai.Text = item.Loai;
            txtGhiChu.Text = item.GhiChu;
        }

        private ET_NguyenLieu GetNguyenLieuFromForm()
        {
            return new ET_NguyenLieu
            {
                MaNguyenLieu = GetInt(txtMaNguyenLieu.Text),
                TenNguyenLieu = txtTenNguyenLieu.Text.Trim(),
                DonViTinh = txtDonViTinh.Text.Trim(),
                Loai = txtLoai.Text.Trim(),
                GhiChu = txtGhiChu.Text.Trim()
            };
        }

        private void btnThemKhoTong_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.ThemKhoTong(GetKhoTongFromForm(), out thongBao);
            ShowResult(kq, thongBao, ReloadKhoTongAfterChange, ClearKhoTongForm);
        }

        private void btnSuaKhoTong_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.SuaKhoTong(GetKhoTongFromForm(), out thongBao);
            ShowResult(kq, thongBao, ReloadKhoTongAfterChange, ClearKhoTongForm);
        }

        private void btnXoaKhoTong_Click(object sender, EventArgs e)
        {
            int maKhoTong = GetInt(txtMaKhoTong.Text);
            if (maKhoTong <= 0)
            {
                MessageBox.Show("Vui lòng chọn kho tổng cần xóa");
                return;
            }

            if (!ConfirmDelete("kho tổng này"))
                return;

            string thongBao;
            bool kq = bus.XoaKhoTong(maKhoTong, out thongBao);
            ShowResult(kq, thongBao, ReloadKhoTongAfterChange, ClearKhoTongForm);
        }

        private void btnTimKiemKhoTong_Click(object sender, EventArgs e)
        {
            dgvKhoTong.DataSource = null;
            dgvKhoTong.DataSource = bus.TimKiemKhoTong(txtTimKiemKhoTong.Text.Trim());
            SetKhoTongHeaders(dgvKhoTong);
        }

        private void btnLamMoiKhoTong_Click(object sender, EventArgs e)
        {
            txtTimKiemKhoTong.Clear();
            ClearKhoTongForm();
            LoadDanhSachKhoTong();
        }

        private void dgvKhoTong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_KhoTong item = GetBoundItem<ET_KhoTong>(dgvKhoTong, e.RowIndex);
            if (item == null)
                return;

            txtMaKhoTong.Text = item.MaKhoTong.ToString();
            txtTenKhoTong.Text = item.TenKho;
            txtDiaChiKhoTong.Text = item.DiaChi;
        }

        private ET_KhoTong GetKhoTongFromForm()
        {
            return new ET_KhoTong
            {
                MaKhoTong = GetInt(txtMaKhoTong.Text),
                TenKho = txtTenKhoTong.Text.Trim(),
                DiaChi = txtDiaChiKhoTong.Text.Trim()
            };
        }

        private void btnTimKiemTonKho_Click(object sender, EventArgs e)
        {
            dgvTonKhoTong.DataSource = null;
            dgvTonKhoTong.DataSource = bus.TimKiemTonKhoTong(
                txtTimKiemTonKho.Text.Trim(),
                GetSelectedValueInt(cboLocKhoTon),
                NormalizeFilterText(cboLocLoaiTon.Text),
                NormalizeFilterText(cboLocDonViTon.Text));
            SetTonKhoTongHeaders(dgvTonKhoTong);
        }

        private void btnLamMoiTonKho_Click(object sender, EventArgs e)
        {
            txtTimKiemTonKho.Clear();
            txtSoLuongCongTon.Clear();
            LoadComboTonKho();
            LoadDanhSachTonKhoTong();
        }

        private void btnCongTonKho_Click(object sender, EventArgs e)
        {
            int maKhoTong = GetSelectedValueInt(cboCongKhoTon);
            int maNguyenLieu = GetSelectedValueInt(cboCongNguyenLieuTon);
            decimal soLuong = GetDecimal(txtSoLuongCongTon.Text);

            if (maKhoTong <= 0)
            {
                MessageBox.Show("Vui lòng chọn kho tổng cần cộng tồn");
                return;
            }

            if (maNguyenLieu <= 0)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần cộng tồn");
                return;
            }

            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng cộng phải lớn hơn 0");
                return;
            }

            string thongBao;
            bool kq = bus.CongTonKhoTong(maKhoTong, maNguyenLieu, soLuong, out thongBao);
            ShowResult(kq, thongBao, () =>
            {
                txtSoLuongCongTon.Clear();
                LoadDanhSachTonKhoTong();
            }, null);
        }

        private void btnThemDongYeuCau_Click(object sender, EventArgs e)
        {
            ET_NguyenLieu nguyenLieu = cboNguyenLieuYeuCau.SelectedItem as ET_NguyenLieu;
            if (nguyenLieu == null)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu yêu cầu");
                return;
            }

            foreach (ET_ChiTietYeuCauNguyenLieu item in chiTietYeuCauTam)
            {
                if (item.MaNguyenLieu == nguyenLieu.MaNguyenLieu)
                {
                    MessageBox.Show("Nguyên liệu này đã có trong phiếu yêu cầu");
                    return;
                }
            }

            decimal soLuong = GetDecimal(txtSoLuongYeuCau.Text);
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng yêu cầu phải lớn hơn 0");
                return;
            }

            chiTietYeuCauTam.Add(new ET_ChiTietYeuCauNguyenLieu
            {
                MaNguyenLieu = nguyenLieu.MaNguyenLieu,
                TenNguyenLieu = nguyenLieu.TenNguyenLieu,
                DonViTinh = nguyenLieu.DonViTinh,
                SoLuongYeuCau = soLuong
            });

            txtSoLuongYeuCau.Clear();
            SetChiTietYeuCauHeaders(dgvChiTietYeuCau);
        }

        private void btnXoaDongYeuCau_Click(object sender, EventArgs e)
        {
            ET_ChiTietYeuCauNguyenLieu item = GetBoundItem<ET_ChiTietYeuCauNguyenLieu>(dgvChiTietYeuCau, dgvChiTietYeuCau.CurrentRow != null ? dgvChiTietYeuCau.CurrentRow.Index : -1);
            if (item == null)
            {
                MessageBox.Show("Vui lòng chọn dòng chi tiết cần xóa");
                return;
            }

            chiTietYeuCauTam.Remove(item);
        }

        private void btnLuuYeuCau_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.ThemPhieuYeuCauNguyenLieu(GetPhieuYeuCauFromForm(), out thongBao);
            ShowResult(kq, thongBao, ReloadYeuCauAfterChange, ClearYeuCauForm);
        }

        private void btnHuyYeuCau_Click(object sender, EventArgs e)
        {
            int maPhieuYeuCau = GetInt(txtMaPhieuYeuCau.Text);
            if (maPhieuYeuCau <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu yêu cầu cần hủy");
                return;
            }

            if (!ConfirmDelete("phiếu yêu cầu này"))
                return;

            string thongBao;
            bool kq = bus.HuyPhieuYeuCauNguyenLieu(maPhieuYeuCau, out thongBao);
            ShowResult(kq, thongBao, ReloadYeuCauAfterChange, ClearYeuCauForm);
        }

        private void btnTimKiemYeuCau_Click(object sender, EventArgs e)
        {
            dgvPhieuYeuCau.DataSource = null;
            dgvPhieuYeuCau.DataSource = bus.TimKiemPhieuYeuCauNguyenLieu(
                txtTimKiemYeuCau.Text.Trim(),
                GetScopedChiNhanh(cboLocChiNhanhYeuCau),
                NormalizeFilterText(cboLocTrangThaiYeuCau.Text));
            SetPhieuYeuCauHeaders(dgvPhieuYeuCau);
        }

        private void btnLamMoiYeuCau_Click(object sender, EventArgs e)
        {
            txtTimKiemYeuCau.Clear();
            ClearYeuCauForm();
            LoadComboYeuCau();
            LoadDanhSachPhieuYeuCau();
        }

        private void dgvPhieuYeuCau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_PhieuYeuCauNguyenLieu item = GetBoundItem<ET_PhieuYeuCauNguyenLieu>(dgvPhieuYeuCau, e.RowIndex);
            if (item == null)
                return;

            txtMaPhieuYeuCau.Text = item.MaPhieuYeuCau.ToString();
            SetComboSelectedValue(cboChiNhanhYeuCau, item.MaChiNhanh);
            if (item.NgayYeuCau > DateTime.MinValue)
                dtpNgayYeuCau.Value = item.NgayYeuCau;

            chiTietYeuCauTam.Clear();
            foreach (ET_ChiTietYeuCauNguyenLieu detail in bus.LayChiTietPhieuYeuCauNguyenLieu(item.MaPhieuYeuCau))
                chiTietYeuCauTam.Add(detail);

            SetChiTietYeuCauHeaders(dgvChiTietYeuCau);
        }

        private ET_PhieuYeuCauNguyenLieu GetPhieuYeuCauFromForm()
        {
            return new ET_PhieuYeuCauNguyenLieu
            {
                MaPhieuYeuCau = GetInt(txtMaPhieuYeuCau.Text),
                MaChiNhanh = GetScopedChiNhanh(cboChiNhanhYeuCau),
                NgayYeuCau = dtpNgayYeuCau.Value,
                ChiTiet = new List<ET_ChiTietYeuCauNguyenLieu>(chiTietYeuCauTam)
            };
        }

        private void btnXuatKho_Click(object sender, EventArgs e)
        {
            int maPhieuYeuCau = GetInt(txtMaPhieuYeuCauXuat.Text);
            if (maPhieuYeuCau <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu yêu cầu cần xuất kho");
                return;
            }

            if (GetSelectedValueInt(cboKhoTongXuat) <= 0)
            {
                MessageBox.Show("Vui lòng chọn kho tổng xuất hàng");
                return;
            }

            if (MessageBox.Show(
                "Xác nhận xuất kho cho phiếu yêu cầu " + maPhieuYeuCau + "? Tồn kho tổng sẽ bị trừ và kho chi nhánh sẽ được cộng.",
                "Xác nhận xuất kho",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string thongBao;
            bool kq = bus.TaoPhieuXuatKhoTuYeuCau(
                maPhieuYeuCau,
                GetSelectedValueInt(cboKhoTongXuat),
                GetSelectedValueInt(cboNhanVienXuat),
                out thongBao);
            ShowResult(kq, thongBao, ReloadPhieuXuatAfterChange, ClearPhieuXuatForm);
        }

        private void btnTimKiemPhieuXuat_Click(object sender, EventArgs e)
        {
            int maChiNhanh = GetScopedChiNhanh(cboLocChiNhanhXuat);
            DateTime? tuNgay = dtpTuNgayXuat.Checked ? (DateTime?)dtpTuNgayXuat.Value : null;
            DateTime? denNgay = dtpDenNgayXuat.Checked ? (DateTime?)dtpDenNgayXuat.Value : null;

            dgvPhieuXuatYeuCau.DataSource = null;
            dgvPhieuXuatYeuCau.DataSource = bus.TimKiemPhieuYeuCauNguyenLieu(txtTimKiemPhieuXuat.Text.Trim(), maChiNhanh, "Chờ xử lý");
            SetPhieuYeuCauHeaders(dgvPhieuXuatYeuCau);

            dgvPhieuXuat.DataSource = null;
            dgvPhieuXuat.DataSource = bus.TimKiemPhieuXuatKho(txtTimKiemPhieuXuat.Text.Trim(), maChiNhanh, tuNgay, denNgay);
            SetPhieuXuatHeaders(dgvPhieuXuat);
        }

        private void btnLamMoiPhieuXuat_Click(object sender, EventArgs e)
        {
            ClearPhieuXuatForm();
            LoadComboPhieuXuat();
            LoadDanhSachPhieuXuat();
        }

        private void dgvPhieuXuatYeuCau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_PhieuYeuCauNguyenLieu item = GetBoundItem<ET_PhieuYeuCauNguyenLieu>(dgvPhieuXuatYeuCau, e.RowIndex);
            if (item == null)
                return;

            txtMaPhieuYeuCauXuat.Text = item.MaPhieuYeuCau.ToString();
            txtMaPhieuXuat.Clear();
            dgvChiTietXuat.DataSource = null;
            dgvChiTietXuat.DataSource = bus.LayChiTietPhieuYeuCauNguyenLieu(item.MaPhieuYeuCau);
            SetChiTietYeuCauHeaders(dgvChiTietXuat);
        }

        private void dgvPhieuXuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_PhieuXuatKho item = GetBoundItem<ET_PhieuXuatKho>(dgvPhieuXuat, e.RowIndex);
            if (item == null)
                return;

            txtMaPhieuYeuCauXuat.Text = item.MaPhieuYeuCau > 0 ? item.MaPhieuYeuCau.ToString() : "";
            txtMaPhieuXuat.Text = item.MaPhieuXuat.ToString();
            SetComboSelectedValue(cboKhoTongXuat, item.MaKhoTong);
            SetComboSelectedValue(cboNhanVienXuat, item.MaNhanVien);
            dgvChiTietXuat.DataSource = null;
            dgvChiTietXuat.DataSource = bus.LayChiTietPhieuXuatKho(item.MaPhieuXuat);
            SetChiTietPhieuXuatHeaders(dgvChiTietXuat);
        }

        private void btnTimKiemKhoChiNhanh_Click(object sender, EventArgs e)
        {
            dgvKhoChiNhanh.DataSource = null;
            dgvKhoChiNhanh.DataSource = bus.TimKiemKhoChiNhanh(
                txtTimKiemKhoChiNhanh.Text.Trim(),
                GetScopedChiNhanh(cboLocChiNhanhKho),
                NormalizeFilterText(cboLocLoaiKhoChiNhanh.Text),
                NormalizeFilterText(cboLocDonViKhoChiNhanh.Text));
            SetKhoChiNhanhHeaders(dgvKhoChiNhanh);
        }

        private void btnLamMoiKhoChiNhanh_Click(object sender, EventArgs e)
        {
            txtTimKiemKhoChiNhanh.Clear();
            LoadComboKhoChiNhanh();
            LoadDanhSachKhoChiNhanh();
        }

        private void ReloadAfterChange()
        {
            LoadComboLoc();
            LoadComboTonKho();
            LoadComboYeuCau();
            LoadComboPhieuXuat();
            LoadComboKhoChiNhanh();
            btnTimKiem_Click(this, EventArgs.Empty);
        }

        private void ReloadKhoTongAfterChange()
        {
            btnTimKiemKhoTong_Click(this, EventArgs.Empty);
            LoadComboTonKho();
            LoadComboPhieuXuat();
        }

        private void ReloadYeuCauAfterChange()
        {
            LoadDanhSachPhieuYeuCau();
            LoadDanhSachPhieuXuat();
        }

        private void ReloadPhieuXuatAfterChange()
        {
            LoadDanhSachPhieuYeuCau();
            LoadDanhSachPhieuXuat();
            LoadDanhSachTonKhoTong();
            LoadDanhSachKhoChiNhanh();
        }

        private void ClearForm()
        {
            txtMaNguyenLieu.Clear();
            txtTenNguyenLieu.Clear();
            txtDonViTinh.Clear();
            txtLoai.Clear();
            txtGhiChu.Clear();
        }

        private void ClearKhoTongForm()
        {
            txtMaKhoTong.Clear();
            txtTenKhoTong.Clear();
            txtDiaChiKhoTong.Clear();
        }

        private void ClearYeuCauForm()
        {
            txtMaPhieuYeuCau.Clear();
            dtpNgayYeuCau.Value = DateTime.Now;
            txtSoLuongYeuCau.Clear();
            chiTietYeuCauTam.Clear();
            SelectFirstIfAny(cboChiNhanhYeuCau);
            SelectFirstIfAny(cboNguyenLieuYeuCau);
        }

        private void ClearPhieuXuatForm()
        {
            txtTimKiemPhieuXuat.Clear();
            txtMaPhieuYeuCauXuat.Clear();
            txtMaPhieuXuat.Clear();
            dtpTuNgayXuat.Checked = false;
            dtpDenNgayXuat.Checked = false;
            dgvChiTietXuat.DataSource = null;
            SelectFirstIfAny(cboLocChiNhanhXuat);
            SelectFirstIfAny(cboKhoTongXuat);
            SelectFirstIfAny(cboNhanVienXuat);
        }

        private static DataGridView CreateGrid()
        {
            return JollibeeTheme.CreateSafeGrid();
        }

        private static GroupBox CreateGroup(string title, Control content)
        {
            GroupBox group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = title,
                Padding = new Padding(8)
            };
            content.Dock = DockStyle.Fill;
            group.Controls.Add(content);
            return group;
        }

        private static Control CreateListPanel(string title, DataGridView grid, Control searchPanel)
        {
            TableLayoutPanel panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(88F, searchPanel.Height + 4F)));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel.Controls.Add(searchPanel, 0, 0);
            panel.Controls.Add(grid, 0, 1);
            return CreateGroup(title, panel);
        }

        private static TableLayoutPanel CreateFormLayout()
        {
            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                AutoScroll = true,
                Padding = new Padding(4)
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return form;
        }

        private static TableLayoutPanel CreateYeuCauHeaderLayout()
        {
            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                AutoScroll = false,
                Padding = new Padding(8, 4, 8, 6)
            };

            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));

            return form;
        }

        private static void AddPhieuNhapHeaderField(TableLayoutPanel form, string label, Control input, int column, int row, int columnSpan = 1)
        {
            JollibeeTheme.AddSafeField(form, label, input, column, row, columnSpan);
        }

        private static void AddCompactInput(TableLayoutPanel form, string label, Control input, int column, int row)
        {
            JollibeeTheme.AddSafeField(form, label, input, column, row);
        }

        private static TextBox AddTextRow(TableLayoutPanel form, string label, bool readOnly)
        {
            TextBox textBox = CreateTextBox(260);
            textBox.ReadOnly = readOnly;
            JollibeeTheme.AddSafeField(form, label, textBox);
            return textBox;
        }

        private static void AddButtonRow(TableLayoutPanel form, params Button[] buttons)
        {
            form.Controls.Add(JollibeeTheme.CreateSafeActionBar(buttons));
        }

        private static Control CreateFilterField(string labelText, Control input)
        {
            Panel panel = new Panel
            {
                Width = Math.Max(input.Width, 90),
                Height = 34,
                Margin = new Padding(4, 8, 10, 4)
            };

            DateTimePicker datePicker = input as DateTimePicker;
            if (datePicker != null)
            {
                datePicker.Width = Math.Max(datePicker.Width, 210);
                datePicker.CustomFormat = "'" + labelText + ":' dd/MM/yyyy";
                panel.Width = Math.Max(panel.Width, datePicker.Width);
            }
            input.Dock = DockStyle.Top;
            input.Margin = Padding.Empty;

            panel.Controls.Add(input);
            return panel;
        }

        private static Button CreateFilterButton(string text, EventHandler handler)
        {
            Button button = CreateButton(text, handler);
            button.Width = text.Length > 3 ? 92 : 78;
            button.Margin = new Padding(4, 8, 8, 4);
            return button;
        }

        private static TextBox CreateTextBox(int width)
        {
            return JollibeeTheme.CreateSafeTextBox(width);
        }

        private static ComboBox CreateComboBox(int width)
        {
            return JollibeeTheme.CreateSafeComboBox(width);
        }

        private static DateTimePicker CreateDateFilterPicker()
        {
            return new DateTimePicker
            {
                Width = 210,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                ShowCheckBox = true,
                Checked = false,
                Margin = new Padding(4, 6, 4, 6)
            };
        }

        private static Button CreateButton(string text, EventHandler handler)
        {
            return JollibeeTheme.CreateSafeButton(text, handler);
        }

        private static void WireSearchShortcut(TextBox textBox, EventHandler searchHandler)
        {
            textBox.KeyDown += (sender, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.SuppressKeyPress = true;
                searchHandler(sender, EventArgs.Empty);
            };
        }

        private static void BindFilterCombo(ComboBox comboBox, List<string> data, string allText = "Tất cả")
        {
            if (comboBox == null)
                return;

            if (data == null)
                data = new List<string>();

            data.Insert(0, allText);
            comboBox.DataSource = null;
            comboBox.DataSource = data;
            SelectFirstIfAny(comboBox);
        }

        private static void BindTrangThaiYeuCauCombo(ComboBox comboBox, bool includeAll, string allText = "Tất cả")
        {
            if (comboBox == null)
                return;

            comboBox.DataSource = null;
            comboBox.Items.Clear();
            if (includeAll)
                comboBox.Items.Add(allText);
            comboBox.Items.Add("Chờ xử lý");
            comboBox.Items.Add("Đã xuất");
            comboBox.Items.Add("Hủy");
            SelectFirstIfAny(comboBox);
        }

        private static string NormalizeFilterText(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase)
                ? "Tất cả"
                : value;
        }

        private static void BindEntityCombo(ComboBox comboBox, object data, string displayMember, string valueMember)
        {
            if (comboBox == null)
                return;

            comboBox.DataSource = null;
            comboBox.DisplayMember = displayMember;
            comboBox.ValueMember = valueMember;
            comboBox.DataSource = data;
            SelectFirstIfAny(comboBox);
        }

        private static void SelectFirstIfAny(ComboBox comboBox)
        {
            if (comboBox == null || comboBox.Items.Count <= 0)
                return;

            comboBox.SelectedIndex = 0;
        }

        private static int GetInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }

        private static decimal GetDecimal(string value)
        {
            decimal result;
            return decimal.TryParse(value, out result) ? result : 0;
        }

        private static int GetSelectedValueInt(ComboBox comboBox)
        {
            if (comboBox == null || comboBox.SelectedValue == null)
                return 0;

            return GetInt(comboBox.SelectedValue.ToString());
        }

        private int GetScopedChiNhanh(ComboBox comboBox)
        {
            return maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : GetSelectedValueInt(comboBox);
        }

        private static void SetComboSelectedValue(ComboBox comboBox, int value)
        {
            if (comboBox == null || value <= 0)
                return;

            comboBox.SelectedValue = value;
        }

        private static T GetBoundItem<T>(DataGridView grid, int rowIndex) where T : class
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
                return null;

            return grid.Rows[rowIndex].DataBoundItem as T;
        }

        private static bool ConfirmDelete(string itemName)
        {
            return MessageBox.Show(
                "Bạn có chắc muốn xóa " + itemName + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        private static void ShowResult(bool success, string message, Action reload, Action clear)
        {
            MessageBox.Show(message);
            if (!success)
                return;

            if (reload != null)
                reload();
            if (clear != null)
                clear();
        }

        private static void SetNguyenLieuHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "MaNguyenLieu", "Mã");
            SetHeader(grid, "TenNguyenLieu", "Tên nguyên liệu");
            SetHeader(grid, "DonViTinh", "Đơn vị tính");
            SetHeader(grid, "Loai", "Loại");
            SetHeader(grid, "GhiChu", "Ghi chú");
            SetColumnWeight(grid, "TenNguyenLieu", 180);
            SetColumnWeight(grid, "GhiChu", 180);
            HideColumn(grid, "MaNguyenLieu");
        }

        private static void SetKhoTongHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "MaKhoTong", "Mã");
            SetHeader(grid, "TenKho", "Tên kho tổng");
            SetHeader(grid, "DiaChi", "Địa chỉ");
            SetColumnWeight(grid, "TenKho", 160);
            SetColumnWeight(grid, "DiaChi", 220);
            HideColumn(grid, "MaKhoTong");
        }

        private static void SetTonKhoTongHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "TenKho", "Kho tổng");
            SetHeader(grid, "TenNguyenLieu", "Nguyên liệu");
            SetHeader(grid, "DonViTinh", "Đơn vị tính");
            SetHeader(grid, "Loai", "Loại");
            SetHeader(grid, "SoLuongTon", "Số lượng tồn");
            SetColumnWeight(grid, "TenKho", 150);
            SetColumnWeight(grid, "TenNguyenLieu", 180);
            HideColumn(grid, "MaKhoTong");
            HideColumn(grid, "MaNguyenLieu");
        }

        private static void SetPhieuYeuCauHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "MaPhieuYeuCau", "Mã phiếu");
            SetHeader(grid, "TenChiNhanh", "Chi nhánh");
            SetHeader(grid, "NgayYeuCau", "Ngày yêu cầu");
            SetHeader(grid, "TrangThai", "Trạng thái");
            SetColumnWeight(grid, "TenChiNhanh", 180);
            HideColumn(grid, "MaChiNhanh");
            HideColumn(grid, "ChiTiet");
        }

        private static void SetChiTietYeuCauHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "TenNguyenLieu", "Nguyên liệu");
            SetHeader(grid, "DonViTinh", "Đơn vị");
            SetHeader(grid, "SoLuongYeuCau", "Số lượng yêu cầu");
            SetColumnWeight(grid, "TenNguyenLieu", 180);
            HideColumn(grid, "MaPhieuYeuCau");
            HideColumn(grid, "MaNguyenLieu");
        }

        private static void SetPhieuXuatHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "MaPhieuXuat", "Mã xuất");
            SetHeader(grid, "MaPhieuYeuCau", "Mã yêu cầu");
            SetHeader(grid, "TenChiNhanh", "Chi nhánh");
            SetHeader(grid, "TenKho", "Kho tổng");
            SetHeader(grid, "TenNhanVien", "Nhân viên");
            SetHeader(grid, "NgayXuat", "Ngày xuất");
            SetColumnWeight(grid, "TenChiNhanh", 170);
            SetColumnWeight(grid, "TenKho", 150);
            HideColumn(grid, "MaDonHang");
            HideColumn(grid, "MaChiNhanh");
            HideColumn(grid, "MaKhoTong");
            HideColumn(grid, "MaNhanVien");
            HideColumn(grid, "ChiTiet");
        }

        private static void SetChiTietPhieuXuatHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "TenNguyenLieu", "Nguyên liệu");
            SetHeader(grid, "DonViTinh", "Đơn vị");
            SetHeader(grid, "SoLuong", "Số lượng xuất");
            SetColumnWeight(grid, "TenNguyenLieu", 180);
            HideColumn(grid, "MaPhieuXuat");
            HideColumn(grid, "MaNguyenLieu");
        }

        private static void SetKhoChiNhanhHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "TenChiNhanh", "Chi nhánh");
            SetHeader(grid, "TenNguyenLieu", "Nguyên liệu");
            SetHeader(grid, "DonViTinh", "Đơn vị tính");
            SetHeader(grid, "Loai", "Loại");
            SetHeader(grid, "SoLuongTon", "Số lượng tồn");
            SetColumnWeight(grid, "TenChiNhanh", 170);
            SetColumnWeight(grid, "TenNguyenLieu", 180);
            HideColumn(grid, "MaChiNhanh");
            HideColumn(grid, "MaNguyenLieu");
        }

        private static void SetHeader(DataGridView grid, string columnName, string headerText)
        {
            if (grid.Columns[columnName] != null)
                grid.Columns[columnName].HeaderText = headerText;
        }

        private static void HideColumn(DataGridView grid, string columnName)
        {
            if (grid.Columns[columnName] != null)
                grid.Columns[columnName].Visible = false;
        }

        private static void SetColumnWeight(DataGridView grid, string columnName, float weight)
        {
            if (grid.Columns[columnName] != null)
                grid.Columns[columnName].FillWeight = weight;
        }
    }
}
