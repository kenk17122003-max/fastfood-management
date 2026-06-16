using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class ucQuanLyThucDon : UserControl
    {
        private readonly BUS_QuanLyThucDon bus = new BUS_QuanLyThucDon();
        private TabControl tabMain;

        private DataGridView dgvDanhMuc;
        private TextBox txtMaDanhMuc;
        private TextBox txtTenDanhMuc;
        private TextBox txtTimDanhMuc;

        private DataGridView dgvMonAn;
        private TextBox txtMaMon;
        private TextBox txtTenMon;
        private TextBox txtGiaBan;
        private ComboBox cboDanhMucMon;
        private ComboBox cboTrangThaiMon;
        private TextBox txtTimMon;
        private ComboBox cboLocDanhMucMon;
        private ComboBox cboLocTrangThaiMon;

        private DataGridView dgvCombo;
        private DataGridView dgvChiTietCombo;
        private DataGridView dgvNhomCombo;
        private TextBox txtMaCombo;
        private TextBox txtTenCombo;
        private TextBox txtGiaCombo;
        private ComboBox cboTrangThaiCombo;
        private TextBox txtTimCombo;
        private ComboBox cboLocTrangThaiCombo;
        private ComboBox cboMonTrongCombo;
        private ComboBox cboNhomTrongCombo;
        private NumericUpDown numSoLuongMonCombo;

        private DataGridView dgvNhomTuyChon;
        private DataGridView dgvTuyChon;
        private TextBox txtMaNhom;
        private TextBox txtTenNhom;
        private CheckBox chkBatBuoc;
        private CheckBox chkChonNhieu;
        private TextBox txtMaTuyChon;
        private TextBox txtTenTuyChon;
        private TextBox txtGiaBoSung;
        private ComboBox cboNhomTuyChon;
        private ComboBox cboLocNhomTuyChon;

        private DataGridView dgvDinhMuc;
        private TextBox txtTimDinhMuc;
        private ComboBox cboLocLoaiDoiTuongDinhMuc;
        private ComboBox cboLocDoiTuongDinhMuc;
        private ComboBox cboLocNguyenLieuDinhMuc;
        private TextBox txtMaDinhMuc;
        private ComboBox cboLoaiDoiTuongDinhMuc;
        private ComboBox cboDoiTuongDinhMuc;
        private ComboBox cboNguyenLieuDinhMuc;
        private TextBox txtSoLuongTieuHao;

        public ucQuanLyThucDon()
        {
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
            this.SuspendLayout();
            // 
            // ucQuanLyThucDon
            // 
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1180, 680);
            this.Name = "ucQuanLyThucDon";
            this.Size = new System.Drawing.Size(1200, 578);
            this.ResumeLayout(false);

        }

        private void BuildLayout()
        {
            Controls.Clear();
            tabMain = new TabControl
            {
                Dock = DockStyle.Fill
            };

            tabMain.TabPages.Add(CreateTabDanhMuc());
            tabMain.TabPages.Add(CreateTabMonAn());
            tabMain.TabPages.Add(CreateTabCombo());
            tabMain.TabPages.Add(CreateTabTuyChon());
            tabMain.TabPages.Add(CreateTabDinhMuc());

            Controls.Add(tabMain);
        }

        private void ApplyRolePermissions()
        {
            if (AppSession.CurrentUser == null || AppSession.CurrentUser.LaAdmin)
                return;

            KeepReadOnlyLookupTabs();
            DisableMutationButtons(this);
            AddReadOnlyNotice();
        }

        private void KeepReadOnlyLookupTabs()
        {
            for (int i = tabMain.TabPages.Count - 1; i >= 0; i--)
            {
                string text = tabMain.TabPages[i].Text;
                if (text != "Món ăn" && text != "Combo")
                    tabMain.TabPages.RemoveAt(i);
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

        private bool IsMutationButton(string text)
        {
            string normalized = (text ?? "").Trim().ToLowerInvariant();
            return normalized == "thêm"
                || normalized == "sửa"
                || normalized == "xóa"
                || normalized == "lưu món"
                || normalized == "xóa món"
                || normalized == "gắn nhóm"
                || normalized == "gỡ nhóm";
        }

        private void AddReadOnlyNotice()
        {
            Label notice = JollibeeTheme.CreateNoticeLabel("Bạn đang xem thực đơn ở chế độ tra cứu. Chỉ tài khoản Admin được thêm, sửa, xóa thực đơn và định mức nguyên liệu.", 40);

            Controls.Add(notice);
            notice.BringToFront();
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        private TabPage CreateTabDanhMuc()
        {
            TabPage tab = new TabPage("Danh mục món ăn");
            TableLayoutPanel layout = CreateTwoColumnLayout();

            dgvDanhMuc = CreateGrid();
            dgvDanhMuc.CellClick += dgvDanhMuc_CellClick;
            layout.Controls.Add(CreateListPanel("Danh sách danh mục", dgvDanhMuc, CreateSearchPanel(out txtTimDanhMuc, btnTimDanhMuc_Click, btnLamMoiDanhMuc_Click)), 0, 0);

            TableLayoutPanel form = CreateFormLayout();
            txtMaDanhMuc = AddTextRow(form, "Mã danh mục", true);
            txtTenDanhMuc = AddTextRow(form, "Tên danh mục", false);
            AddButtonRow(form,
                CreateButton("Thêm", btnThemDanhMuc_Click),
                CreateButton("Sửa", btnSuaDanhMuc_Click),
                CreateButton("Xóa", btnXoaDanhMuc_Click),
                CreateButton("Làm mới", btnLamMoiDanhMuc_Click));

            layout.Controls.Add(CreateGroup("Thông tin danh mục", form), 1, 0);
            tab.Controls.Add(layout);
            return tab;
        }

        private TabPage CreateTabMonAn()
        {
            TabPage tab = new TabPage("Món ăn");
            TableLayoutPanel layout = CreateTwoColumnLayout();

            dgvMonAn = CreateGrid();
            dgvMonAn.CellClick += dgvMonAn_CellClick;

            FlowLayoutPanel search = CreateFilterFlow();
            txtTimMon = CreateTextBox(220);
            cboLocDanhMucMon = CreateComboBox(170);
            cboLocTrangThaiMon = CreateComboBox(130);
            AddTrangThaiItems(cboLocTrangThaiMon, true);
            WireSearchShortcut(txtTimMon, btnTimMon_Click);
            search.Controls.AddRange(new Control[] { txtTimMon, cboLocDanhMucMon, cboLocTrangThaiMon, CreateButton("Tìm", btnTimMon_Click), CreateButton("Làm mới", btnLamMoiMon_Click) });
            layout.Controls.Add(CreateListPanel("Danh sách món ăn", dgvMonAn, search), 0, 0);

            TableLayoutPanel form = CreateFormLayout();
            txtMaMon = AddTextRow(form, "Mã món", true);
            txtTenMon = AddTextRow(form, "Tên món", false);
            cboDanhMucMon = AddComboRow(form, "Danh mục");
            txtGiaBan = AddTextRow(form, "Giá bán", false);
            cboTrangThaiMon = AddComboRow(form, "Trạng thái");
            AddTrangThaiItems(cboTrangThaiMon, false);
            AddButtonRow(form,
                CreateButton("Thêm", btnThemMon_Click),
                CreateButton("Sửa", btnSuaMon_Click),
                CreateButton("Xóa", btnXoaMon_Click),
                CreateButton("Làm mới", btnLamMoiMon_Click));

            layout.Controls.Add(CreateGroup("Thông tin món ăn", form), 1, 0);
            tab.Controls.Add(layout);
            return tab;
        }

        private TabPage CreateTabCombo()
        {
            TabPage tab = new TabPage("Combo");
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(8)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));

            TableLayoutPanel left = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 27F));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            dgvCombo = CreateGrid();
            dgvCombo.CellClick += dgvCombo_CellClick;
            FlowLayoutPanel search = CreateFilterFlow();
            txtTimCombo = CreateTextBox(220);
            cboLocTrangThaiCombo = CreateComboBox(140);
            AddTrangThaiItems(cboLocTrangThaiCombo, true);
            WireSearchShortcut(txtTimCombo, btnTimCombo_Click);
            search.Controls.AddRange(new Control[] { txtTimCombo, cboLocTrangThaiCombo, CreateButton("Tìm", btnTimCombo_Click), CreateButton("Làm mới", btnLamMoiCombo_Click) });
            left.Controls.Add(CreateListPanel("Danh sách combo", dgvCombo, search), 0, 0);

            dgvChiTietCombo = CreateGrid();
            dgvChiTietCombo.CellClick += dgvChiTietCombo_CellClick;
            left.Controls.Add(CreateGroup("Chi tiết combo", dgvChiTietCombo), 0, 1);

            dgvNhomCombo = CreateGrid();
            dgvNhomCombo.CellClick += dgvNhomCombo_CellClick;
            left.Controls.Add(CreateGroup("Nhóm tùy chọn của combo", dgvNhomCombo), 0, 2);

            TableLayoutPanel form = CreateFormLayout();
            txtMaCombo = AddTextRow(form, "Mã combo", true);
            txtTenCombo = AddTextRow(form, "Tên combo", false);
            txtGiaCombo = AddTextRow(form, "Giá combo", false);
            cboTrangThaiCombo = AddComboRow(form, "Trạng thái");
            AddTrangThaiItems(cboTrangThaiCombo, false);
            AddButtonRow(form,
                CreateButton("Thêm", btnThemCombo_Click),
                CreateButton("Sửa", btnSuaCombo_Click),
                CreateButton("Xóa", btnXoaCombo_Click),
                CreateButton("Làm mới", btnLamMoiCombo_Click));
            cboMonTrongCombo = AddComboRow(form, "Món trong combo");
            numSoLuongMonCombo = AddNumberRow(form, "Số lượng");
            AddButtonRow(form,
                CreateButton("Lưu món", btnLuuChiTietCombo_Click),
                CreateButton("Xóa món", btnXoaChiTietCombo_Click));
            cboNhomTrongCombo = AddComboRow(form, "Nhóm tùy chọn");
            AddButtonRow(form,
                CreateButton("Gắn nhóm", btnGanNhomCombo_Click),
                CreateButton("Gỡ nhóm", btnGoNhomCombo_Click));

            root.Controls.Add(left, 0, 0);
            root.Controls.Add(CreateGroup("Thông tin combo", form), 1, 0);
            tab.Controls.Add(root);
            return tab;
        }

        private TabPage CreateTabTuyChon()
        {
            TabPage tab = new TabPage("Nhóm & tùy chọn");
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(8)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            TableLayoutPanel nhomPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            nhomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 57F));
            nhomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 43F));
            dgvNhomTuyChon = CreateGrid();
            dgvNhomTuyChon.CellClick += dgvNhomTuyChon_CellClick;
            nhomPanel.Controls.Add(CreateGroup("Nhóm tùy chọn", dgvNhomTuyChon), 0, 0);

            TableLayoutPanel formNhom = CreateFormLayout();
            txtMaNhom = AddTextRow(formNhom, "Mã nhóm", true);
            txtTenNhom = AddTextRow(formNhom, "Tên nhóm", false);
            chkBatBuoc = AddCheckRow(formNhom, "Bắt buộc");
            chkChonNhieu = AddCheckRow(formNhom, "Chọn nhiều");
            AddButtonRow(formNhom,
                CreateButton("Thêm", btnThemNhom_Click),
                CreateButton("Sửa", btnSuaNhom_Click),
                CreateButton("Xóa", btnXoaNhom_Click),
                CreateButton("Làm mới", btnLamMoiTuyChon_Click));
            nhomPanel.Controls.Add(CreateGroup("Thông tin nhóm", formNhom), 0, 1);

            TableLayoutPanel tuyChonPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            tuyChonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            tuyChonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            FlowLayoutPanel locTuyChon = CreateFilterFlow();
            cboLocNhomTuyChon = CreateComboBox(220);
            locTuyChon.Controls.AddRange(new Control[] { cboLocNhomTuyChon, CreateButton("Lọc", btnLocTuyChon_Click), CreateButton("Làm mới", btnLamMoiTuyChon_Click) });
            dgvTuyChon = CreateGrid();
            dgvTuyChon.CellClick += dgvTuyChon_CellClick;
            tuyChonPanel.Controls.Add(CreateListPanel("Tùy chọn", dgvTuyChon, locTuyChon), 0, 0);

            TableLayoutPanel formTuyChon = CreateFormLayout();
            txtMaTuyChon = AddTextRow(formTuyChon, "Mã tùy chọn", true);
            cboNhomTuyChon = AddComboRow(formTuyChon, "Nhóm");
            txtTenTuyChon = AddTextRow(formTuyChon, "Tên tùy chọn", false);
            txtGiaBoSung = AddTextRow(formTuyChon, "Giá bổ sung", false);
            AddButtonRow(formTuyChon,
                CreateButton("Thêm", btnThemTuyChon_Click),
                CreateButton("Sửa", btnSuaTuyChon_Click),
                CreateButton("Xóa", btnXoaTuyChon_Click),
                CreateButton("Làm mới", btnLamMoiTuyChon_Click));
            tuyChonPanel.Controls.Add(CreateGroup("Thông tin tùy chọn", formTuyChon), 0, 1);

            root.Controls.Add(nhomPanel, 0, 0);
            root.Controls.Add(tuyChonPanel, 1, 0);
            tab.Controls.Add(root);
            return tab;
        }

        private TabPage CreateTabDinhMuc()
        {
            TabPage tab = new TabPage("Định mức nguyên liệu");
            TableLayoutPanel layout = CreateTwoColumnLayout();

            dgvDinhMuc = CreateGrid();
            dgvDinhMuc.CellClick += dgvDinhMuc_CellClick;

            FlowLayoutPanel search = CreateFilterFlow();
            txtTimDinhMuc = CreateTextBox(220);
            cboLocLoaiDoiTuongDinhMuc = CreateComboBox(120);
            cboLocDoiTuongDinhMuc = CreateComboBox(165);
            cboLocNguyenLieuDinhMuc = CreateComboBox(155);
            AddLoaiDoiTuongItems(cboLocLoaiDoiTuongDinhMuc, true);
            cboLocLoaiDoiTuongDinhMuc.SelectedIndexChanged += cboLocLoaiDoiTuongDinhMuc_SelectedIndexChanged;
            WireSearchShortcut(txtTimDinhMuc, btnTimDinhMuc_Click);
            search.Controls.AddRange(new Control[]
            {
                CreateFilterField("Từ khóa", txtTimDinhMuc),
                CreateFilterField("Loại", cboLocLoaiDoiTuongDinhMuc),
                CreateFilterField("Đối tượng", cboLocDoiTuongDinhMuc),
                CreateFilterField("Nguyên liệu", cboLocNguyenLieuDinhMuc),
                CreateFilterButton("Tìm", btnTimDinhMuc_Click),
                CreateFilterButton("Làm mới", btnLamMoiDinhMuc_Click)
            });
            layout.Controls.Add(CreateListPanel("Danh sách định mức nguyên liệu", dgvDinhMuc, search), 0, 0);

            TableLayoutPanel form = CreateFormLayout();
            txtMaDinhMuc = AddTextRow(form, "Mã định mức", true);
            cboLoaiDoiTuongDinhMuc = AddComboRow(form, "Loại đối tượng");
            AddLoaiDoiTuongItems(cboLoaiDoiTuongDinhMuc, false);
            cboLoaiDoiTuongDinhMuc.SelectedIndexChanged += cboLoaiDoiTuongDinhMuc_SelectedIndexChanged;
            cboDoiTuongDinhMuc = AddComboRow(form, "Món ăn / Combo");
            cboNguyenLieuDinhMuc = AddComboRow(form, "Nguyên liệu");
            txtSoLuongTieuHao = AddTextRow(form, "Số lượng tiêu hao", false);
            AddButtonRow(form,
                CreateButton("Thêm", btnThemDinhMuc_Click),
                CreateButton("Sửa", btnSuaDinhMuc_Click),
                CreateButton("Xóa", btnXoaDinhMuc_Click),
                CreateButton("Làm mới", btnLamMoiDinhMuc_Click));

            layout.Controls.Add(CreateGroup("Thông tin định mức", form), 1, 0);
            tab.Controls.Add(layout);
            return tab;
        }

        private void LoadAll()
        {
            LoadDanhMuc();
            LoadMonAn();
            LoadCombo();
            LoadTuyChon();
            LoadDinhMuc();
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

        private void ShowDataError(string message)
        {
            Control oldMessage = Controls["lblDataError"];
            if (oldMessage != null)
                Controls.Remove(oldMessage);

            Label errorLabel = JollibeeTheme.CreateNoticeLabel("Không thể tải dữ liệu thực đơn: " + message, 44);
            errorLabel.Name = "lblDataError";

            Controls.Add(errorLabel);
            errorLabel.BringToFront();
        }

        private void ApplyHints()
        {
            JollibeeTheme.SetHint(txtTimDanhMuc, "Nhập tên danh mục cần tìm");
            JollibeeTheme.SetHint(txtMaDanhMuc, "Tự động khi thêm mới");
            JollibeeTheme.SetHint(txtTenDanhMuc, "Ví dụ: Gà rán, Burger, Đồ uống");

            JollibeeTheme.SetHint(txtTimMon, "Nhập tên món cần tìm");
            JollibeeTheme.SetHint(cboLocDanhMucMon, "Tất cả danh mục");
            JollibeeTheme.SetHint(cboLocTrangThaiMon, "Tất cả trạng thái");
            JollibeeTheme.SetHint(txtMaMon, "Tự động khi thêm mới");
            JollibeeTheme.SetHint(txtTenMon, "Ví dụ: Gà giòn vui vẻ");
            JollibeeTheme.SetHint(cboDanhMucMon, "Chọn danh mục món");
            JollibeeTheme.SetHint(txtGiaBan, "Nhập giá bán, ví dụ 45000");
            JollibeeTheme.SetHint(cboTrangThaiMon, "Chọn trạng thái món");

            JollibeeTheme.SetHint(txtTimCombo, "Nhập tên combo cần tìm");
            JollibeeTheme.SetHint(cboLocTrangThaiCombo, "Tất cả trạng thái");
            JollibeeTheme.SetHint(txtMaCombo, "Tự động khi thêm mới");
            JollibeeTheme.SetHint(txtTenCombo, "Ví dụ: Combo gia đình");
            JollibeeTheme.SetHint(txtGiaCombo, "Nhập giá combo, ví dụ 99000");
            JollibeeTheme.SetHint(cboTrangThaiCombo, "Chọn trạng thái combo");
            JollibeeTheme.SetHint(cboMonTrongCombo, "Chọn món để thêm vào combo");
            JollibeeTheme.SetHint(cboNhomTrongCombo, "Chọn nhóm tùy chọn để gắn với combo");

            JollibeeTheme.SetHint(cboLocNhomTuyChon, "Tất cả nhóm tùy chọn");
            JollibeeTheme.SetHint(txtMaNhom, "Tự động khi thêm mới");
            JollibeeTheme.SetHint(txtTenNhom, "Ví dụ: Chọn nước uống");
            JollibeeTheme.SetHint(txtMaTuyChon, "Tự động khi thêm mới");
            JollibeeTheme.SetHint(cboNhomTuyChon, "Chọn nhóm cho tùy chọn");
            JollibeeTheme.SetHint(txtTenTuyChon, "Ví dụ: Pepsi lớn, thêm phô mai");
            JollibeeTheme.SetHint(txtGiaBoSung, "Nhập giá cộng thêm, ví dụ 10000");

            JollibeeTheme.SetHint(txtTimDinhMuc, "Nhập tên món, combo hoặc nguyên liệu");
            JollibeeTheme.SetHint(cboLocLoaiDoiTuongDinhMuc, "Tất cả loại đối tượng");
            JollibeeTheme.SetHint(cboLocDoiTuongDinhMuc, "Tất cả món/combo");
            JollibeeTheme.SetHint(cboLocNguyenLieuDinhMuc, "Tất cả nguyên liệu");
            JollibeeTheme.SetHint(txtMaDinhMuc, "Tự động khi thêm mới");
            JollibeeTheme.SetHint(cboLoaiDoiTuongDinhMuc, "Chọn món ăn hoặc combo");
            JollibeeTheme.SetHint(cboDoiTuongDinhMuc, "Chọn đối tượng cần khai báo định mức");
            JollibeeTheme.SetHint(cboNguyenLieuDinhMuc, "Chọn nguyên liệu tiêu hao");
            JollibeeTheme.SetHint(txtSoLuongTieuHao, "Ví dụ: 0.25");
        }

        private void LoadDanhMuc()
        {
            dgvDanhMuc.DataSource = null;
            dgvDanhMuc.DataSource = bus.LayDanhSachDanhMuc();
            SetHeaders(dgvDanhMuc);
            LoadComboDanhMuc();
        }

        private void LoadComboDanhMuc()
        {
            var ds = bus.LayDanhSachDanhMuc();
            BindCombo(cboDanhMucMon, ds, "TenDanhMuc", "MaDanhMuc", true);
            BindCombo(cboLocDanhMucMon, ds, "TenDanhMuc", "MaDanhMuc", true);
        }

        private void LoadMonAn()
        {
            dgvMonAn.DataSource = null;
            dgvMonAn.DataSource = bus.LayDanhSachMonAn();
            SetHeaders(dgvMonAn);
            BindCombo(cboMonTrongCombo, bus.LayDanhSachMonAn(), "TenMon", "MaMon", true);
            BindDoiTuongDinhMucCombos();
        }

        private void LoadCombo()
        {
            dgvCombo.DataSource = null;
            dgvCombo.DataSource = bus.LayDanhSachCombo();
            SetHeaders(dgvCombo);
            LoadChiTietCombo();
            LoadNhomCombo();
            BindDoiTuongDinhMucCombos();
        }

        private void LoadChiTietCombo()
        {
            int maCombo = GetInt(txtMaCombo.Text);
            dgvChiTietCombo.DataSource = null;
            dgvChiTietCombo.DataSource = maCombo > 0 ? bus.LayChiTietCombo(maCombo) : null;
            SetHeaders(dgvChiTietCombo);
        }

        private void LoadNhomCombo()
        {
            int maCombo = GetInt(txtMaCombo.Text);
            dgvNhomCombo.DataSource = null;
            dgvNhomCombo.DataSource = maCombo > 0 ? bus.LayNhomTuyChonTheoCombo(maCombo) : null;
            SetHeaders(dgvNhomCombo);
        }

        private void LoadTuyChon()
        {
            dgvNhomTuyChon.DataSource = null;
            dgvNhomTuyChon.DataSource = bus.LayDanhSachNhomTuyChon();
            SetHeaders(dgvNhomTuyChon);

            var dsNhom = bus.LayDanhSachNhomTuyChon();
            BindCombo(cboNhomTuyChon, dsNhom, "TenNhom", "MaNhom", true);
            BindCombo(cboLocNhomTuyChon, dsNhom, "TenNhom", "MaNhom", true);
            BindCombo(cboNhomTrongCombo, dsNhom, "TenNhom", "MaNhom", true);

            int maNhom = GetComboValue(cboLocNhomTuyChon);
            dgvTuyChon.DataSource = null;
            dgvTuyChon.DataSource = bus.LayDanhSachTuyChon(maNhom > 0 ? maNhom : (int?)null);
            SetHeaders(dgvTuyChon);
        }

        private void LoadDinhMuc()
        {
            LoadComboDinhMuc();
            dgvDinhMuc.DataSource = null;
            dgvDinhMuc.DataSource = bus.LayDanhSachDinhMucNguyenLieu();
            SetHeaders(dgvDinhMuc);
        }

        private void LoadComboDinhMuc()
        {
            BindDoiTuongDinhMucCombos();
            BindCombo(cboNguyenLieuDinhMuc, bus.LayDanhSachNguyenLieu(), "TenNguyenLieu", "MaNguyenLieu", true);
            BindCombo(cboLocNguyenLieuDinhMuc, bus.LayDanhSachNguyenLieu(), "TenNguyenLieu", "MaNguyenLieu", true);
        }

        private void BindDoiTuongDinhMucCombos()
        {
            if (cboDoiTuongDinhMuc != null)
                BindDoiTuongDinhMuc(cboLoaiDoiTuongDinhMuc.Text, cboDoiTuongDinhMuc, true);

            if (cboLocDoiTuongDinhMuc != null)
                BindDoiTuongDinhMuc(cboLocLoaiDoiTuongDinhMuc.Text, cboLocDoiTuongDinhMuc, true);
        }

        private void BindDoiTuongDinhMuc(string loaiDoiTuong, ComboBox comboBox, bool allowEmpty)
        {
            if (comboBox == null)
                return;

            if (loaiDoiTuong == "Combo")
                BindCombo(comboBox, bus.LayDanhSachCombo(), "TenCombo", "MaCombo", allowEmpty);
            else
                BindCombo(comboBox, bus.LayDanhSachMonAn(), "TenMon", "MaMon", allowEmpty);
        }

        private void btnThemDanhMuc_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.ThemDanhMuc(new ET_DanhMucMonAn { TenDanhMuc = txtTenDanhMuc.Text.Trim() }, out thongBao);
            ShowResult(kq, thongBao, LoadDanhMuc, ClearDanhMuc);
        }

        private void btnSuaDanhMuc_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.SuaDanhMuc(new ET_DanhMucMonAn { MaDanhMuc = GetInt(txtMaDanhMuc.Text), TenDanhMuc = txtTenDanhMuc.Text.Trim() }, out thongBao);
            ShowResult(kq, thongBao, LoadDanhMuc, ClearDanhMuc);
        }

        private void btnXoaDanhMuc_Click(object sender, EventArgs e)
        {
            if (GetInt(txtMaDanhMuc.Text) <= 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa");
                return;
            }

            if (!ConfirmDelete("danh mục món ăn này"))
                return;

            string thongBao;
            bool kq = bus.XoaDanhMuc(GetInt(txtMaDanhMuc.Text), out thongBao);
            ShowResult(kq, thongBao, LoadDanhMuc, ClearDanhMuc);
        }

        private void btnTimDanhMuc_Click(object sender, EventArgs e)
        {
            dgvDanhMuc.DataSource = bus.TimKiemDanhMuc(txtTimDanhMuc.Text.Trim());
            SetHeaders(dgvDanhMuc);
        }

        private void btnLamMoiDanhMuc_Click(object sender, EventArgs e)
        {
            txtTimDanhMuc.Clear();
            ClearDanhMuc();
            LoadDanhMuc();
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            ET_MonAn mon;
            if (!TryGetMonFromForm(out mon))
                return;

            string thongBao;
            bool kq = bus.ThemMonAn(mon, out thongBao);
            ShowResult(kq, thongBao, () => { LoadMonAn(); LoadCombo(); }, ClearMon);
        }

        private void btnSuaMon_Click(object sender, EventArgs e)
        {
            ET_MonAn mon;
            if (!TryGetMonFromForm(out mon))
                return;

            string thongBao;
            bool kq = bus.SuaMonAn(mon, out thongBao);
            ShowResult(kq, thongBao, () => { LoadMonAn(); LoadCombo(); }, ClearMon);
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (GetInt(txtMaMon.Text) <= 0)
            {
                MessageBox.Show("Vui lòng chọn món ăn cần xóa");
                return;
            }

            if (!ConfirmDelete("món ăn này"))
                return;

            string thongBao;
            bool kq = bus.XoaMonAn(GetInt(txtMaMon.Text), out thongBao);
            ShowResult(kq, thongBao, () => { LoadMonAn(); LoadCombo(); }, ClearMon);
        }

        private void btnTimMon_Click(object sender, EventArgs e)
        {
            int maDanhMuc = GetComboValue(cboLocDanhMucMon);
            dgvMonAn.DataSource = bus.TimKiemMonAn(txtTimMon.Text.Trim(), maDanhMuc > 0 ? maDanhMuc : (int?)null, NormalizeFilterText(cboLocTrangThaiMon.Text));
            SetHeaders(dgvMonAn);
        }

        private void btnLamMoiMon_Click(object sender, EventArgs e)
        {
            txtTimMon.Clear();
            cboLocDanhMucMon.SelectedIndex = -1;
            cboLocTrangThaiMon.SelectedIndex = 0;
            ClearMon();
            LoadMonAn();
        }

        private void btnThemCombo_Click(object sender, EventArgs e)
        {
            ET_Combo combo;
            if (!TryGetComboFromForm(out combo))
                return;

            string thongBao;
            bool kq = bus.ThemCombo(combo, out thongBao);
            ShowResult(kq, thongBao, LoadCombo, ClearCombo);
        }

        private void btnSuaCombo_Click(object sender, EventArgs e)
        {
            ET_Combo combo;
            if (!TryGetComboFromForm(out combo))
                return;

            string thongBao;
            bool kq = bus.SuaCombo(combo, out thongBao);
            ShowResult(kq, thongBao, LoadCombo, ClearCombo);
        }

        private void btnXoaCombo_Click(object sender, EventArgs e)
        {
            if (GetInt(txtMaCombo.Text) <= 0)
            {
                MessageBox.Show("Vui lòng chọn combo cần xóa");
                return;
            }

            if (!ConfirmDelete("combo này"))
                return;

            string thongBao;
            bool kq = bus.XoaCombo(GetInt(txtMaCombo.Text), out thongBao);
            ShowResult(kq, thongBao, LoadCombo, ClearCombo);
        }

        private void btnTimCombo_Click(object sender, EventArgs e)
        {
            dgvCombo.DataSource = bus.TimKiemCombo(txtTimCombo.Text.Trim(), NormalizeFilterText(cboLocTrangThaiCombo.Text));
            SetHeaders(dgvCombo);
        }

        private void btnLamMoiCombo_Click(object sender, EventArgs e)
        {
            txtTimCombo.Clear();
            cboLocTrangThaiCombo.SelectedIndex = 0;
            ClearCombo();
            LoadCombo();
        }

        private void btnLuuChiTietCombo_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.LuuChiTietCombo(GetInt(txtMaCombo.Text), GetComboValue(cboMonTrongCombo), (int)numSoLuongMonCombo.Value, out thongBao);
            ShowResult(kq, thongBao, LoadChiTietCombo, null);
        }

        private void btnXoaChiTietCombo_Click(object sender, EventArgs e)
        {
            if (!ConfirmDelete("món khỏi combo này"))
                return;

            string thongBao;
            bool kq = bus.XoaChiTietCombo(GetInt(txtMaCombo.Text), GetComboValue(cboMonTrongCombo), out thongBao);
            ShowResult(kq, thongBao, LoadChiTietCombo, null);
        }

        private void btnGanNhomCombo_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.LuuComboNhomTuyChon(GetInt(txtMaCombo.Text), GetComboValue(cboNhomTrongCombo), out thongBao);
            ShowResult(kq, thongBao, LoadNhomCombo, null);
        }

        private void btnGoNhomCombo_Click(object sender, EventArgs e)
        {
            if (!ConfirmDelete("nhóm tùy chọn khỏi combo này"))
                return;

            string thongBao;
            bool kq = bus.XoaComboNhomTuyChon(GetInt(txtMaCombo.Text), GetComboValue(cboNhomTrongCombo), out thongBao);
            ShowResult(kq, thongBao, LoadNhomCombo, null);
        }

        private void btnThemNhom_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.ThemNhomTuyChon(GetNhomFromForm(), out thongBao);
            ShowResult(kq, thongBao, LoadTuyChon, ClearNhom);
        }

        private void btnSuaNhom_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.SuaNhomTuyChon(GetNhomFromForm(), out thongBao);
            ShowResult(kq, thongBao, LoadTuyChon, ClearNhom);
        }

        private void btnXoaNhom_Click(object sender, EventArgs e)
        {
            if (GetInt(txtMaNhom.Text) <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm tùy chọn cần xóa");
                return;
            }

            if (!ConfirmDelete("nhóm tùy chọn này"))
                return;

            string thongBao;
            bool kq = bus.XoaNhomTuyChon(GetInt(txtMaNhom.Text), out thongBao);
            ShowResult(kq, thongBao, LoadTuyChon, ClearNhom);
        }

        private void btnThemTuyChon_Click(object sender, EventArgs e)
        {
            ET_TuyChon tuyChon;
            if (!TryGetTuyChonFromForm(out tuyChon))
                return;

            string thongBao;
            bool kq = bus.ThemTuyChon(tuyChon, out thongBao);
            ShowResult(kq, thongBao, LoadTuyChon, ClearTuyChon);
        }

        private void btnSuaTuyChon_Click(object sender, EventArgs e)
        {
            ET_TuyChon tuyChon;
            if (!TryGetTuyChonFromForm(out tuyChon))
                return;

            string thongBao;
            bool kq = bus.SuaTuyChon(tuyChon, out thongBao);
            ShowResult(kq, thongBao, LoadTuyChon, ClearTuyChon);
        }

        private void btnXoaTuyChon_Click(object sender, EventArgs e)
        {
            if (GetInt(txtMaTuyChon.Text) <= 0)
            {
                MessageBox.Show("Vui lòng chọn tùy chọn cần xóa");
                return;
            }

            if (!ConfirmDelete("tùy chọn này"))
                return;

            string thongBao;
            bool kq = bus.XoaTuyChon(GetInt(txtMaTuyChon.Text), out thongBao);
            ShowResult(kq, thongBao, LoadTuyChon, ClearTuyChon);
        }

        private void btnLocTuyChon_Click(object sender, EventArgs e)
        {
            int maNhom = GetComboValue(cboLocNhomTuyChon);
            dgvTuyChon.DataSource = bus.LayDanhSachTuyChon(maNhom > 0 ? maNhom : (int?)null);
            SetHeaders(dgvTuyChon);
        }

        private void btnLamMoiTuyChon_Click(object sender, EventArgs e)
        {
            ClearNhom();
            ClearTuyChon();
            LoadTuyChon();
        }

        private void btnThemDinhMuc_Click(object sender, EventArgs e)
        {
            ET_DinhMucNguyenLieu dinhMuc;
            if (!TryGetDinhMucFromForm(out dinhMuc))
                return;

            string thongBao;
            bool kq = bus.ThemDinhMucNguyenLieu(dinhMuc, out thongBao);
            ShowResult(kq, thongBao, LoadDinhMuc, ClearDinhMuc);
        }

        private void btnSuaDinhMuc_Click(object sender, EventArgs e)
        {
            ET_DinhMucNguyenLieu dinhMuc;
            if (!TryGetDinhMucFromForm(out dinhMuc))
                return;

            string thongBao;
            bool kq = bus.SuaDinhMucNguyenLieu(dinhMuc, out thongBao);
            ShowResult(kq, thongBao, LoadDinhMuc, ClearDinhMuc);
        }

        private void btnXoaDinhMuc_Click(object sender, EventArgs e)
        {
            if (GetInt(txtMaDinhMuc.Text) <= 0)
            {
                MessageBox.Show("Vui lòng chọn định mức cần xóa");
                return;
            }

            if (!ConfirmDelete("định mức nguyên liệu này"))
                return;

            string thongBao;
            bool kq = bus.XoaDinhMucNguyenLieu(GetInt(txtMaDinhMuc.Text), out thongBao);
            ShowResult(kq, thongBao, LoadDinhMuc, ClearDinhMuc);
        }

        private void btnTimDinhMuc_Click(object sender, EventArgs e)
        {
            string loaiDoiTuong = NormalizeFilterText(cboLocLoaiDoiTuongDinhMuc.Text);
            int maDoiTuong = GetComboValue(cboLocDoiTuongDinhMuc);
            int maMon = loaiDoiTuong == "Combo" ? 0 : maDoiTuong;
            int maCombo = loaiDoiTuong == "Combo" ? maDoiTuong : 0;

            dgvDinhMuc.DataSource = bus.TimKiemDinhMucNguyenLieu(
                txtTimDinhMuc.Text.Trim(),
                loaiDoiTuong,
                maMon,
                maCombo,
                GetComboValue(cboLocNguyenLieuDinhMuc));
            SetHeaders(dgvDinhMuc);
        }

        private void btnLamMoiDinhMuc_Click(object sender, EventArgs e)
        {
            ClearDinhMuc();
            LoadDinhMuc();
        }

        private void cboLoaiDoiTuongDinhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDoiTuongDinhMuc(cboLoaiDoiTuongDinhMuc.Text, cboDoiTuongDinhMuc, true);
        }

        private void cboLocLoaiDoiTuongDinhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDoiTuongDinhMuc(cboLocLoaiDoiTuongDinhMuc.Text, cboLocDoiTuongDinhMuc, true);
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_DanhMucMonAn item = GetBoundItem<ET_DanhMucMonAn>(dgvDanhMuc, e.RowIndex);
            FillDanhMucForm(item);
        }

        private void dgvDanhMuc_SelectionChanged(object sender, EventArgs e)
        {
            FillDanhMucForm(GetCurrentBoundItem<ET_DanhMucMonAn>(dgvDanhMuc));
        }

        private void FillDanhMucForm(ET_DanhMucMonAn item)
        {
            if (item == null || txtMaDanhMuc == null || txtTenDanhMuc == null) return;
            txtMaDanhMuc.Text = item.MaDanhMuc.ToString();
            txtTenDanhMuc.Text = item.TenDanhMuc;
        }

        private void dgvMonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_MonAn item = GetBoundItem<ET_MonAn>(dgvMonAn, e.RowIndex);
            FillMonAnForm(item);
        }

        private void dgvMonAn_SelectionChanged(object sender, EventArgs e)
        {
            FillMonAnForm(GetCurrentBoundItem<ET_MonAn>(dgvMonAn));
        }

        private void FillMonAnForm(ET_MonAn item)
        {
            if (item == null || txtMaMon == null || txtTenMon == null || txtGiaBan == null || cboDanhMucMon == null || cboTrangThaiMon == null) return;
            txtMaMon.Text = item.MaMon.ToString();
            txtTenMon.Text = item.TenMon;
            txtGiaBan.Text = item.GiaBan.ToString("0.##");
            cboDanhMucMon.SelectedValue = item.MaDanhMuc ?? 0;
            cboTrangThaiMon.Text = item.TrangThai ? "Đang bán" : "Ngưng bán";
        }

        private void dgvCombo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_Combo item = GetBoundItem<ET_Combo>(dgvCombo, e.RowIndex);
            FillComboForm(item);
        }

        private void dgvCombo_SelectionChanged(object sender, EventArgs e)
        {
            FillComboForm(GetCurrentBoundItem<ET_Combo>(dgvCombo));
        }

        private void FillComboForm(ET_Combo item)
        {
            if (item == null || txtMaCombo == null || txtTenCombo == null || txtGiaCombo == null || cboTrangThaiCombo == null) return;
            txtMaCombo.Text = item.MaCombo.ToString();
            txtTenCombo.Text = item.TenCombo;
            txtGiaCombo.Text = item.GiaCombo.ToString("0.##");
            cboTrangThaiCombo.Text = item.TrangThai ? "Đang bán" : "Ngưng bán";
            LoadChiTietCombo();
            LoadNhomCombo();
        }

        private void dgvChiTietCombo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_ChiTietCombo item = GetBoundItem<ET_ChiTietCombo>(dgvChiTietCombo, e.RowIndex);
            FillChiTietComboForm(item);
        }

        private void dgvChiTietCombo_SelectionChanged(object sender, EventArgs e)
        {
            FillChiTietComboForm(GetCurrentBoundItem<ET_ChiTietCombo>(dgvChiTietCombo));
        }

        private void FillChiTietComboForm(ET_ChiTietCombo item)
        {
            if (item == null || cboMonTrongCombo == null || numSoLuongMonCombo == null) return;
            cboMonTrongCombo.SelectedValue = item.MaMon;
            numSoLuongMonCombo.Value = item.SoLuong;
        }

        private void dgvNhomCombo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_ComboNhomTuyChon item = GetBoundItem<ET_ComboNhomTuyChon>(dgvNhomCombo, e.RowIndex);
            FillNhomComboForm(item);
        }

        private void dgvNhomCombo_SelectionChanged(object sender, EventArgs e)
        {
            FillNhomComboForm(GetCurrentBoundItem<ET_ComboNhomTuyChon>(dgvNhomCombo));
        }

        private void FillNhomComboForm(ET_ComboNhomTuyChon item)
        {
            if (item == null || cboNhomTrongCombo == null) return;
            cboNhomTrongCombo.SelectedValue = item.MaNhom;
        }

        private void dgvNhomTuyChon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_NhomTuyChon item = GetBoundItem<ET_NhomTuyChon>(dgvNhomTuyChon, e.RowIndex);
            FillNhomTuyChonForm(item);
        }

        private void dgvNhomTuyChon_SelectionChanged(object sender, EventArgs e)
        {
            FillNhomTuyChonForm(GetCurrentBoundItem<ET_NhomTuyChon>(dgvNhomTuyChon));
        }

        private void FillNhomTuyChonForm(ET_NhomTuyChon item)
        {
            if (item == null || txtMaNhom == null || txtTenNhom == null || chkBatBuoc == null || chkChonNhieu == null || cboLocNhomTuyChon == null) return;
            txtMaNhom.Text = item.MaNhom.ToString();
            txtTenNhom.Text = item.TenNhom;
            chkBatBuoc.Checked = item.BatBuoc;
            chkChonNhieu.Checked = item.ChonNhieu;
            cboLocNhomTuyChon.SelectedValue = item.MaNhom;
            btnLocTuyChon_Click(this, EventArgs.Empty);
        }

        private void dgvTuyChon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_TuyChon item = GetBoundItem<ET_TuyChon>(dgvTuyChon, e.RowIndex);
            FillTuyChonForm(item);
        }

        private void dgvTuyChon_SelectionChanged(object sender, EventArgs e)
        {
            FillTuyChonForm(GetCurrentBoundItem<ET_TuyChon>(dgvTuyChon));
        }

        private void FillTuyChonForm(ET_TuyChon item)
        {
            if (item == null || txtMaTuyChon == null || cboNhomTuyChon == null || txtTenTuyChon == null || txtGiaBoSung == null) return;
            txtMaTuyChon.Text = item.MaTuyChon.ToString();
            cboNhomTuyChon.SelectedValue = item.MaNhom;
            txtTenTuyChon.Text = item.TenTuyChon;
            txtGiaBoSung.Text = item.GiaBoSung.ToString("0.##");
        }

        private void dgvDinhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_DinhMucNguyenLieu item = GetBoundItem<ET_DinhMucNguyenLieu>(dgvDinhMuc, e.RowIndex);
            FillDinhMucForm(item);
        }

        private void dgvDinhMuc_SelectionChanged(object sender, EventArgs e)
        {
            FillDinhMucForm(GetCurrentBoundItem<ET_DinhMucNguyenLieu>(dgvDinhMuc));
        }

        private void FillDinhMucForm(ET_DinhMucNguyenLieu item)
        {
            if (item == null || txtMaDinhMuc == null || cboLoaiDoiTuongDinhMuc == null || cboDoiTuongDinhMuc == null || cboNguyenLieuDinhMuc == null || txtSoLuongTieuHao == null) return;

            txtMaDinhMuc.Text = item.MaDinhMuc.ToString();
            cboLoaiDoiTuongDinhMuc.Text = item.LoaiDoiTuong;
            BindDoiTuongDinhMuc(item.LoaiDoiTuong, cboDoiTuongDinhMuc, true);
            cboDoiTuongDinhMuc.SelectedValue = item.MaCombo.HasValue ? item.MaCombo.Value : item.MaMon.GetValueOrDefault();
            cboNguyenLieuDinhMuc.SelectedValue = item.MaNguyenLieu;
            txtSoLuongTieuHao.Text = item.SoLuongTieuHao.ToString("0.####");
        }

        private bool TryGetMonFromForm(out ET_MonAn mon)
        {
            mon = null;

            decimal giaBan;
            if (!TryGetRequiredDecimal(txtGiaBan, "Giá bán", out giaBan))
                return false;

            mon = new ET_MonAn
            {
                MaMon = GetInt(txtMaMon.Text),
                TenMon = txtTenMon.Text.Trim(),
                MaDanhMuc = GetComboValue(cboDanhMucMon) > 0 ? GetComboValue(cboDanhMucMon) : (int?)null,
                GiaBan = giaBan,
                TrangThai = cboTrangThaiMon.Text != "Ngưng bán"
            };

            return true;
        }

        private bool TryGetComboFromForm(out ET_Combo combo)
        {
            combo = null;

            decimal giaCombo;
            if (!TryGetRequiredDecimal(txtGiaCombo, "Giá combo", out giaCombo))
                return false;

            combo = new ET_Combo
            {
                MaCombo = GetInt(txtMaCombo.Text),
                TenCombo = txtTenCombo.Text.Trim(),
                GiaCombo = giaCombo,
                TrangThai = cboTrangThaiCombo.Text != "Ngưng bán"
            };

            return true;
        }

        private bool TryGetTuyChonFromForm(out ET_TuyChon tuyChon)
        {
            tuyChon = null;

            decimal giaBoSung;
            if (!TryGetRequiredDecimal(txtGiaBoSung, "Giá bổ sung", out giaBoSung))
                return false;

            tuyChon = new ET_TuyChon
            {
                MaTuyChon = GetInt(txtMaTuyChon.Text),
                MaNhom = GetComboValue(cboNhomTuyChon),
                TenTuyChon = txtTenTuyChon.Text.Trim(),
                GiaBoSung = giaBoSung
            };

            return true;
        }

        private bool TryGetDinhMucFromForm(out ET_DinhMucNguyenLieu dinhMuc)
        {
            dinhMuc = null;

            decimal soLuongTieuHao;
            if (!TryGetRequiredDecimal(txtSoLuongTieuHao, "Số lượng tiêu hao", out soLuongTieuHao))
                return false;

            string loaiDoiTuong = cboLoaiDoiTuongDinhMuc.Text;
            int maDoiTuong = GetComboValue(cboDoiTuongDinhMuc);

            dinhMuc = new ET_DinhMucNguyenLieu
            {
                MaDinhMuc = GetInt(txtMaDinhMuc.Text),
                MaMon = loaiDoiTuong == "Món ăn" && maDoiTuong > 0 ? (int?)maDoiTuong : null,
                MaCombo = loaiDoiTuong == "Combo" && maDoiTuong > 0 ? (int?)maDoiTuong : null,
                MaNguyenLieu = GetComboValue(cboNguyenLieuDinhMuc),
                SoLuongTieuHao = soLuongTieuHao
            };

            return true;
        }

        private ET_NhomTuyChon GetNhomFromForm()
        {
            return new ET_NhomTuyChon
            {
                MaNhom = GetInt(txtMaNhom.Text),
                TenNhom = txtTenNhom.Text.Trim(),
                BatBuoc = chkBatBuoc.Checked,
                ChonNhieu = chkChonNhieu.Checked
            };
        }

        private static bool TryGetRequiredDecimal(TextBox textBox, string fieldName, out decimal value)
        {
            value = 0;
            string text = textBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show(fieldName + " không được rỗng");
                textBox.Focus();
                return false;
            }

            if (!decimal.TryParse(text, out value))
            {
                MessageBox.Show(fieldName + " phải là số hợp lệ");
                textBox.Focus();
                return false;
            }

            if (value < 0)
            {
                MessageBox.Show(fieldName + " không được âm");
                textBox.Focus();
                return false;
            }

            return true;
        }

        private static bool ConfirmDelete(string itemName)
        {
            return MessageBox.Show(
                "Bạn có chắc muốn xóa " + itemName + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        private void ClearDanhMuc()
        {
            txtMaDanhMuc.Clear();
            txtTenDanhMuc.Clear();
        }

        private void ClearMon()
        {
            txtMaMon.Clear();
            txtTenMon.Clear();
            txtGiaBan.Clear();
            cboDanhMucMon.SelectedIndex = -1;
            cboTrangThaiMon.SelectedIndex = 0;
        }

        private void ClearCombo()
        {
            txtMaCombo.Clear();
            txtTenCombo.Clear();
            txtGiaCombo.Clear();
            cboTrangThaiCombo.SelectedIndex = 0;
            cboMonTrongCombo.SelectedIndex = -1;
            cboNhomTrongCombo.SelectedIndex = -1;
            numSoLuongMonCombo.Value = 1;
            LoadChiTietCombo();
            LoadNhomCombo();
        }

        private void ClearNhom()
        {
            txtMaNhom.Clear();
            txtTenNhom.Clear();
            chkBatBuoc.Checked = false;
            chkChonNhieu.Checked = false;
        }

        private void ClearTuyChon()
        {
            txtMaTuyChon.Clear();
            txtTenTuyChon.Clear();
            txtGiaBoSung.Clear();
            cboNhomTuyChon.SelectedIndex = -1;
        }

        private void ClearDinhMuc()
        {
            txtTimDinhMuc.Clear();
            txtMaDinhMuc.Clear();
            txtSoLuongTieuHao.Clear();
            if (cboLocLoaiDoiTuongDinhMuc.Items.Count > 0)
                cboLocLoaiDoiTuongDinhMuc.SelectedIndex = 0;
            if (cboLoaiDoiTuongDinhMuc.Items.Count > 0)
                cboLoaiDoiTuongDinhMuc.SelectedIndex = 0;
            if (cboLocDoiTuongDinhMuc.Items.Count > 0)
                cboLocDoiTuongDinhMuc.SelectedIndex = -1;
            if (cboDoiTuongDinhMuc.Items.Count > 0)
                cboDoiTuongDinhMuc.SelectedIndex = -1;
            if (cboLocNguyenLieuDinhMuc.Items.Count > 0)
                cboLocNguyenLieuDinhMuc.SelectedIndex = -1;
            if (cboNguyenLieuDinhMuc.Items.Count > 0)
                cboNguyenLieuDinhMuc.SelectedIndex = -1;
        }

        private static TableLayoutPanel CreateTwoColumnLayout()
        {
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(8)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            return layout;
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
                Padding = new Padding(12, 22, 12, 12)
            };
            content.Dock = DockStyle.Fill;
            group.Controls.Add(content);
            return group;
        }

        private static Control CreateListPanel(string title, DataGridView grid, Control searchPanel)
        {
            TableLayoutPanel panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel.Controls.Add(searchPanel, 0, 0);
            panel.Controls.Add(grid, 0, 1);
            return CreateGroup(title, panel);
        }

        private static FlowLayoutPanel CreateSearchPanel(out TextBox textBox, EventHandler searchHandler, EventHandler refreshHandler)
        {
            FlowLayoutPanel panel = CreateFilterFlow();
            textBox = CreateTextBox(260);
            WireSearchShortcut(textBox, searchHandler);
            panel.Controls.Add(textBox);
            panel.Controls.Add(CreateButton("Tìm", searchHandler));
            panel.Controls.Add(CreateButton("Làm mới", refreshHandler));
            return panel;
        }

        private static TableLayoutPanel CreateFormLayout()
        {
            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                AutoScroll = false,
                Padding = new Padding(4, 2, 4, 4)
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return form;
        }

        private static FlowLayoutPanel CreateFilterFlow()
        {
            return JollibeeTheme.CreateSafeSearchFlow(104);
        }

        private static TextBox AddTextRow(TableLayoutPanel form, string label, bool readOnly)
        {
            TextBox textBox = CreateTextBox(260);
            textBox.ReadOnly = readOnly;
            JollibeeTheme.AddSafeField(form, label, textBox);
            return textBox;
        }

        private static ComboBox AddComboRow(TableLayoutPanel form, string label)
        {
            ComboBox comboBox = CreateComboBox(260);
            JollibeeTheme.AddSafeField(form, label, comboBox);
            return comboBox;
        }

        private static NumericUpDown AddNumberRow(TableLayoutPanel form, string label)
        {
            NumericUpDown number = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                Width = 260,
                MinimumSize = new Size(0, 28),
                Margin = new Padding(4, 4, 8, 4)
            };
            JollibeeTheme.AddSafeField(form, label, number);
            return number;
        }

        private static CheckBox AddCheckRow(TableLayoutPanel form, string text)
        {
            CheckBox checkBox = new CheckBox
            {
                Text = text,
                Height = 24,
                AutoSize = false,
                Dock = DockStyle.Top,
                Margin = new Padding(4, 1, 4, 1)
            };
            form.Controls.Add(checkBox);
            return checkBox;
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

            input.Dock = DockStyle.Top;
            input.Margin = Padding.Empty;

            panel.Controls.Add(input);
            return panel;
        }

        private static Button CreateFilterButton(string text, EventHandler clickHandler)
        {
            Button button = CreateButton(text, clickHandler);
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

        private static void AddTrangThaiItems(ComboBox comboBox, bool includeAll)
        {
            comboBox.Items.Clear();
            if (includeAll)
                comboBox.Items.Add("Tất cả trạng thái");
            comboBox.Items.Add("Đang bán");
            comboBox.Items.Add("Ngưng bán");
            comboBox.SelectedIndex = 0;
        }

        private static void AddLoaiDoiTuongItems(ComboBox comboBox, bool includeAll)
        {
            comboBox.Items.Clear();
            if (includeAll)
                comboBox.Items.Add("Tất cả loại đối tượng");
            comboBox.Items.Add("Món ăn");
            comboBox.Items.Add("Combo");
            comboBox.SelectedIndex = 0;
        }

        private static string NormalizeFilterText(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase)
                ? "Tất cả"
                : value;
        }

        private static void BindCombo(ComboBox comboBox, object data, string displayMember, string valueMember, bool allowEmpty)
        {
            comboBox.DataSource = null;
            comboBox.DisplayMember = displayMember;
            comboBox.ValueMember = valueMember;
            comboBox.DataSource = data;
            comboBox.SelectedIndex = allowEmpty ? -1 : 0;
        }

        private static int GetComboValue(ComboBox comboBox)
        {
            if (comboBox.SelectedValue == null)
                return 0;

            int value;
            return int.TryParse(comboBox.SelectedValue.ToString(), out value) ? value : 0;
        }

        private static int GetInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }

        private static T GetBoundItem<T>(DataGridView grid, int rowIndex) where T : class
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
                return null;

            return grid.Rows[rowIndex].DataBoundItem as T;
        }

        private static T GetCurrentBoundItem<T>(DataGridView grid) where T : class
        {
            if (grid == null || grid.CurrentRow == null || grid.CurrentRow.IsNewRow)
                return null;

            return grid.CurrentRow.DataBoundItem as T;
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

        private static void SetHeaders(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SetHeader(grid, "MaDanhMuc", "Mã");
            SetHeader(grid, "TenDanhMuc", "Tên danh mục");
            SetHeader(grid, "MaMon", "Mã");
            SetHeader(grid, "TenMon", "Tên món");
            SetHeader(grid, "TenDanhMuc", "Danh mục");
            SetHeader(grid, "GiaBan", "Giá bán");
            SetHeader(grid, "MaCombo", "Mã");
            SetHeader(grid, "TenCombo", "Tên combo");
            SetHeader(grid, "GiaCombo", "Giá combo");
            SetHeader(grid, "TrangThaiText", "Trạng thái");
            SetHeader(grid, "TenNhom", "Nhóm");
            SetHeader(grid, "TenTuyChon", "Tùy chọn");
            SetHeader(grid, "GiaBoSung", "Giá bổ sung");
            SetHeader(grid, "SoLuong", "Số lượng");
            SetHeader(grid, "BatBuocText", "Bắt buộc");
            SetHeader(grid, "ChonNhieuText", "Chọn");
            SetHeader(grid, "MaDinhMuc", "Mã");
            SetHeader(grid, "LoaiDoiTuong", "Loại");
            SetHeader(grid, "TenDoiTuong", "Món/Combo");
            SetHeader(grid, "TenNguyenLieu", "Nguyên liệu");
            SetHeader(grid, "DonViTinh", "Đơn vị");
            SetHeader(grid, "SoLuongTieuHao", "Số lượng tiêu hao");
            FormatMoneyColumn(grid, "GiaBan");
            FormatMoneyColumn(grid, "GiaCombo");
            FormatMoneyColumn(grid, "GiaBoSung");
            FormatDecimalColumn(grid, "SoLuongTieuHao");
            SetColumnWeight(grid, "TenDanhMuc", 160);
            SetColumnWeight(grid, "TenMon", 180);
            SetColumnWeight(grid, "TenCombo", 180);
            SetColumnWeight(grid, "TenNhom", 150);
            SetColumnWeight(grid, "TenTuyChon", 170);
            SetColumnWeight(grid, "TenDoiTuong", 180);
            SetColumnWeight(grid, "TenNguyenLieu", 180);

            HideColumn(grid, "MaDanhMuc");
            HideColumn(grid, "MaNhom");
            HideColumn(grid, "MaTuyChon");
            HideColumn(grid, "MaMon");
            HideColumn(grid, "MaCombo");
            HideColumn(grid, "MaDinhMuc");
            HideColumn(grid, "MaNguyenLieu");
            if (grid.Columns["TenDoiTuong"] != null)
            {
                HideColumn(grid, "TenMon");
                HideColumn(grid, "TenCombo");
            }
            HideColumn(grid, "BatBuoc");
            HideColumn(grid, "ChonNhieu");
            HideColumn(grid, "TrangThai");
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

        private static void FormatMoneyColumn(DataGridView grid, string columnName)
        {
            if (grid.Columns[columnName] == null)
                return;

            grid.Columns[columnName].DefaultCellStyle.Format = "N0";
            grid.Columns[columnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private static void FormatDecimalColumn(DataGridView grid, string columnName)
        {
            if (grid.Columns[columnName] == null)
                return;

            grid.Columns[columnName].DefaultCellStyle.Format = "N4";
            grid.Columns[columnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private static void SetColumnWeight(DataGridView grid, string columnName, float weight)
        {
            if (grid.Columns[columnName] != null)
                grid.Columns[columnName].FillWeight = weight;
        }
    }
}
