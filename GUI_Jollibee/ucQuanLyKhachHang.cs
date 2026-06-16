using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class ucQuanLyKhachHang : UserControl
    {
        private readonly BUS_QuanLyKhachHang bus = new BUS_QuanLyKhachHang();
        private readonly bool choPhepCapNhat;

        private TabControl tabs;
        private DataGridView dgvKhachHang;
        private DataGridView dgvHangThanhVien;
        private DataGridView dgvLichSuDiem;

        private TextBox txtTimKhachHang;
        private ComboBox cboLocHang;
        private TextBox txtMaKhachHang;
        private TextBox txtTenKhachHang;
        private TextBox txtDienThoai;
        private NumericUpDown numDiemTichLuy;
        private DateTimePicker dtpNgayDangKy;
        private Label lblHangTuDong;
        private Label lblThongBaoKhachHang;

        private TextBox txtTimHang;
        private TextBox txtMaHang;
        private TextBox txtTenHang;
        private NumericUpDown numDiemToiThieu;
        private NumericUpDown numDiemToiDa;
        private CheckBox chkKhongGioiHanDiem;
        private NumericUpDown numHeSoTichDiem;
        private Label lblThongBaoHang;

        private TextBox txtLocLichSu;
        private Label lblThongBaoLichSu;

        public ucQuanLyKhachHang()
        {
            ET_NguoiDungDangNhap user = AppSession.CurrentUser;
            choPhepCapNhat = user == null || user.LaQuanLyChiNhanh;
            InitializeComponent();
            Load += ucQuanLyKhachHang_Load;
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Dock = DockStyle.Fill;
            AutoScroll = true;
            BackColor = JollibeeTheme.White;

            tabs = new TabControl
            {
                Dock = DockStyle.Fill
            };

            tabs.TabPages.Add(CreateKhachHangPage());
            tabs.TabPages.Add(CreateHangThanhVienPage());
            tabs.TabPages.Add(CreateLichSuDiemPage());
            ApplyRoleTabs();

            Controls.Add(tabs);
            JollibeeTheme.Apply(this);
            ResumeLayout(false);
        }

        private void ApplyRoleTabs()
        {
            if (choPhepCapNhat)
                return;

            for (int i = tabs.TabPages.Count - 1; i >= 0; i--)
            {
                if (tabs.TabPages[i].Text == "Hạng thành viên")
                    tabs.TabPages.RemoveAt(i);
            }
        }

        private TabPage CreateKhachHangPage()
        {
            TabPage page = new TabPage("Khách hàng");

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));

            root.Controls.Add(CreateKhachHangListPanel(), 0, 0);
            root.Controls.Add(CreateKhachHangFormPanel(), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private Control CreateKhachHangListPanel()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Padding = new Padding(0, 0, 10, 0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            txtTimKhachHang = CreateTextBox(250);
            JollibeeTheme.SetHint(txtTimKhachHang, "Tìm tên, SĐT, mã khách hàng");

            cboLocHang = CreateComboBox(180);
            JollibeeTheme.SetHint(cboLocHang, "Tất cả hạng");

            Button btnTim = CreateButton("Tìm", 78);
            btnTim.Click += (sender, e) => LoadKhachHang();

            Button btnLamMoi = CreateButton("Làm mới", 96);
            btnLamMoi.Click += (sender, e) => LamMoiKhachHang();

            filters.Controls.Add(txtTimKhachHang);
            filters.Controls.Add(cboLocHang);
            filters.Controls.Add(btnTim);
            filters.Controls.Add(btnLamMoi);

            dgvKhachHang = CreateGrid();
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;

            panel.Controls.Add(filters, 0, 0);
            panel.Controls.Add(dgvKhachHang, 0, 1);
            return panel;
        }

        private Control CreateKhachHangFormPanel()
        {
            GroupBox group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Thông tin khách hàng",
                Padding = new Padding(12)
            };

            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 13,
                AutoSize = true
            };

            txtMaKhachHang = CreateReadOnlyTextBox();
            txtTenKhachHang = CreateTextBox(0);
            txtDienThoai = CreateTextBox(0);
            numDiemTichLuy = CreateIntegerInput(0, 100000000);
            dtpNgayDangKy = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Short };
            SetCustomerFormReadOnlyIfNeeded();
            lblHangTuDong = CreateStatusLabel("");
            lblThongBaoKhachHang = CreateStatusLabel("");

            JollibeeTheme.SetHint(txtTenKhachHang, "Nhập họ tên khách hàng");
            JollibeeTheme.SetHint(txtDienThoai, "Nhập số điện thoại");

            form.Controls.Add(CreateLabel("Mã khách hàng"), 0, 0);
            form.Controls.Add(txtMaKhachHang, 0, 1);
            form.Controls.Add(CreateLabel("Tên khách hàng"), 0, 2);
            form.Controls.Add(txtTenKhachHang, 0, 3);
            form.Controls.Add(CreateLabel("Số điện thoại"), 0, 4);
            form.Controls.Add(txtDienThoai, 0, 5);
            form.Controls.Add(CreateLabel("Điểm tích lũy"), 0, 6);
            form.Controls.Add(numDiemTichLuy, 0, 7);
            form.Controls.Add(CreateLabel("Ngày đăng ký"), 0, 8);
            form.Controls.Add(dtpNgayDangKy, 0, 9);
            form.Controls.Add(CreateLabel("Hạng tự động theo điểm"), 0, 10);
            form.Controls.Add(lblHangTuDong, 0, 11);

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0)
            };

            Button btnThem = CreateButton("Thêm", 78);
            btnThem.Click += btnThemKhachHang_Click;

            Button btnSua = CreateButton("Sửa", 78);
            btnSua.Click += btnSuaKhachHang_Click;

            Button btnXoa = CreateButton("Xóa", 78);
            btnXoa.Click += btnXoaKhachHang_Click;

            Button btnMoi = CreateButton("Làm mới", 92);
            btnMoi.Click += (sender, e) => ClearKhachHangForm();

            SetMutationButtons(buttons, btnThem, btnSua, btnXoa);
            buttons.Controls.Add(btnMoi);

            Panel content = new Panel { Dock = DockStyle.Fill };
            content.Controls.Add(lblThongBaoKhachHang);
            content.Controls.Add(buttons);
            content.Controls.Add(form);
            group.Controls.Add(content);
            return group;
        }

        private TabPage CreateHangThanhVienPage()
        {
            TabPage page = new TabPage("Hạng thành viên");

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(14)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            root.Controls.Add(CreateHangListPanel(), 0, 0);
            root.Controls.Add(CreateHangFormPanel(), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private Control CreateHangListPanel()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Padding = new Padding(0, 0, 10, 0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            txtTimHang = CreateTextBox(260);
            JollibeeTheme.SetHint(txtTimHang, "Tìm tên hoặc mã hạng");

            Button btnTim = CreateButton("Tìm", 78);
            btnTim.Click += (sender, e) => LoadHangThanhVien();

            Button btnLamMoi = CreateButton("Làm mới", 96);
            btnLamMoi.Click += (sender, e) => LamMoiHangThanhVien();

            filters.Controls.Add(txtTimHang);
            filters.Controls.Add(btnTim);
            filters.Controls.Add(btnLamMoi);

            dgvHangThanhVien = CreateGrid();
            dgvHangThanhVien.CellClick += dgvHangThanhVien_CellClick;

            panel.Controls.Add(filters, 0, 0);
            panel.Controls.Add(dgvHangThanhVien, 0, 1);
            return panel;
        }

        private Control CreateHangFormPanel()
        {
            GroupBox group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Cấu hình hạng",
                Padding = new Padding(12)
            };

            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                AutoSize = true
            };

            txtMaHang = CreateReadOnlyTextBox();
            txtTenHang = CreateTextBox(0);
            numDiemToiThieu = CreateIntegerInput(0, 100000000);
            numDiemToiDa = CreateIntegerInput(0, 100000000);
            chkKhongGioiHanDiem = new CheckBox
            {
                Dock = DockStyle.Top,
                Text = "Không giới hạn điểm tối đa",
                Height = 26,
                Checked = true
            };
            chkKhongGioiHanDiem.CheckedChanged += (sender, e) => numDiemToiDa.Enabled = !chkKhongGioiHanDiem.Checked;
            numDiemToiDa.Enabled = false;
            numHeSoTichDiem = CreateDecimalInput(0.01M, 99.99M, 1M);
            lblThongBaoHang = CreateStatusLabel("");
            SetMembershipFormReadOnlyIfNeeded();

            JollibeeTheme.SetHint(txtTenHang, "Ví dụ: Bạc, Vàng, Kim cương");

            form.Controls.Add(CreateLabel("Mã hạng"), 0, 0);
            form.Controls.Add(txtMaHang, 0, 1);
            form.Controls.Add(CreateLabel("Tên hạng"), 0, 2);
            form.Controls.Add(txtTenHang, 0, 3);
            form.Controls.Add(CreateLabel("Điểm tối thiểu"), 0, 4);
            form.Controls.Add(numDiemToiThieu, 0, 5);
            form.Controls.Add(CreateLabel("Điểm tối đa"), 0, 6);
            form.Controls.Add(numDiemToiDa, 0, 7);
            form.Controls.Add(chkKhongGioiHanDiem, 0, 8);
            form.Controls.Add(CreateLabel("Hệ số tích điểm"), 0, 9);
            form.Controls.Add(numHeSoTichDiem, 0, 10);

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0)
            };

            Button btnThem = CreateButton("Thêm", 78);
            btnThem.Click += btnThemHang_Click;

            Button btnSua = CreateButton("Sửa", 78);
            btnSua.Click += btnSuaHang_Click;

            Button btnXoa = CreateButton("Xóa", 78);
            btnXoa.Click += btnXoaHang_Click;

            Button btnMoi = CreateButton("Làm mới", 92);
            btnMoi.Click += (sender, e) => ClearHangForm();

            SetMutationButtons(buttons, btnThem, btnSua, btnXoa);
            buttons.Controls.Add(btnMoi);

            Panel content = new Panel { Dock = DockStyle.Fill };
            content.Controls.Add(lblThongBaoHang);
            content.Controls.Add(buttons);
            content.Controls.Add(form);
            group.Controls.Add(content);
            return group;
        }

        private TabPage CreateLichSuDiemPage()
        {
            TabPage page = new TabPage("Lịch sử điểm");
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Padding = new Padding(14)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            txtLocLichSu = CreateTextBox(260);
            txtLocLichSu.ReadOnly = true;
            JollibeeTheme.SetHint(txtLocLichSu, "Chọn khách hàng ở tab Khách hàng");

            Button btnTatCa = CreateButton("Xem tất cả", 104);
            btnTatCa.Click += (sender, e) => LoadLichSuDiem(null);

            Button btnTheoKhach = CreateButton("Theo khách đang chọn", 190);
            btnTheoKhach.Click += (sender, e) => LoadLichSuDiem(GetSelectedKhachHangId());

            lblThongBaoLichSu = CreateStatusLabel("");

            filters.Controls.Add(txtLocLichSu);
            filters.Controls.Add(btnTatCa);
            filters.Controls.Add(btnTheoKhach);
            filters.Controls.Add(lblThongBaoLichSu);

            dgvLichSuDiem = CreateGrid();

            root.Controls.Add(filters, 0, 0);
            root.Controls.Add(dgvLichSuDiem, 0, 1);
            page.Controls.Add(root);
            return page;
        }

        private void ucQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                LoadHangCombo();
                LoadHangThanhVien();
                LoadKhachHang();
                LoadLichSuDiem(null);
                ShowIdleStatus(lblThongBaoKhachHang);
                ShowIdleStatus(lblThongBaoHang);
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoKhachHang, "Không thể tải dữ liệu khách hàng: " + ex.Message, false);
            }
        }

        private void LoadHangCombo()
        {
            List<ET_HangThanhVien> dsHang = bus.LayDanhSachHangThanhVien();
            dsHang.Insert(0, new ET_HangThanhVien { MaHang = 0, TenHang = "Tất cả hạng" });
            cboLocHang.DataSource = dsHang;
            cboLocHang.DisplayMember = "TenHang";
            cboLocHang.ValueMember = "MaHang";
        }

        private void LoadKhachHang()
        {
            int maHang = cboLocHang.SelectedValue is int ? (int)cboLocHang.SelectedValue : 0;
            dgvKhachHang.DataSource = bus.TimKiemKhachHang(txtTimKhachHang.Text, maHang);
            FormatKhachHangGrid();
            UpdateHangTuDongLabel();
        }

        private void LoadHangThanhVien()
        {
            dgvHangThanhVien.DataSource = bus.TimKiemHangThanhVien(txtTimHang.Text);
            FormatHangGrid();
            LoadHangCombo();
        }

        private void LoadLichSuDiem(int? maKhachHang)
        {
            dgvLichSuDiem.DataSource = bus.LayLichSuDiem(maKhachHang);
            FormatLichSuGrid();
            txtLocLichSu.Text = maKhachHang.HasValue ? "Khách hàng #" + maKhachHang.Value : "Tất cả lịch sử điểm";
        }

        private void LamMoiKhachHang()
        {
            txtTimKhachHang.Clear();
            cboLocHang.SelectedIndex = 0;
            ClearKhachHangForm();
            LoadKhachHang();
        }

        private void LamMoiHangThanhVien()
        {
            txtTimHang.Clear();
            ClearHangForm();
            LoadHangThanhVien();
            LoadKhachHang();
        }

        private void ClearKhachHangForm()
        {
            txtMaKhachHang.Clear();
            txtTenKhachHang.Clear();
            txtDienThoai.Clear();
            numDiemTichLuy.Value = 0;
            dtpNgayDangKy.Value = DateTime.Today;
            UpdateHangTuDongLabel();
            ShowIdleStatus(lblThongBaoKhachHang);
        }

        private void ClearHangForm()
        {
            txtMaHang.Clear();
            txtTenHang.Clear();
            numDiemToiThieu.Value = 0;
            numDiemToiDa.Value = 0;
            chkKhongGioiHanDiem.Checked = true;
            numHeSoTichDiem.Value = 1;
            ShowIdleStatus(lblThongBaoHang);
        }

        private void btnThemKhachHang_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhat)
                return;

            string thongBao;
            bool kq = bus.ThemKhachHang(ReadKhachHangForm(0), out thongBao);
            ShowStatus(lblThongBaoKhachHang, thongBao, kq);
            if (kq)
            {
                ClearKhachHangForm();
                LoadKhachHang();
            }
        }

        private void btnSuaKhachHang_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhat)
                return;

            int maKhachHang = ParseInt(txtMaKhachHang.Text);
            string thongBao;
            bool kq = bus.SuaKhachHang(ReadKhachHangForm(maKhachHang), out thongBao);
            ShowStatus(lblThongBaoKhachHang, thongBao, kq);
            if (kq)
            {
                LoadKhachHang();
                LoadLichSuDiem(maKhachHang);
            }
        }

        private void btnXoaKhachHang_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhat)
                return;

            int maKhachHang = ParseInt(txtMaKhachHang.Text);
            if (maKhachHang <= 0)
            {
                ShowStatus(lblThongBaoKhachHang, "Vui lòng chọn khách hàng cần xóa", false);
                return;
            }

            if (MessageBox.Show("Xóa khách hàng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string thongBao;
            bool kq = bus.XoaKhachHang(maKhachHang, out thongBao);
            ShowStatus(lblThongBaoKhachHang, thongBao, kq);
            if (kq)
            {
                ClearKhachHangForm();
                LoadKhachHang();
            }
        }

        private void btnThemHang_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhat)
                return;

            string thongBao;
            bool kq = bus.ThemHangThanhVien(ReadHangForm(0), out thongBao);
            ShowStatus(lblThongBaoHang, thongBao, kq);
            if (kq)
            {
                ClearHangForm();
                LoadHangThanhVien();
                LoadKhachHang();
            }
        }

        private void btnSuaHang_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhat)
                return;

            int maHang = ParseInt(txtMaHang.Text);
            string thongBao;
            bool kq = bus.SuaHangThanhVien(ReadHangForm(maHang), out thongBao);
            ShowStatus(lblThongBaoHang, thongBao, kq);
            if (kq)
            {
                LoadHangThanhVien();
                LoadKhachHang();
            }
        }

        private void btnXoaHang_Click(object sender, EventArgs e)
        {
            if (!choPhepCapNhat)
                return;

            int maHang = ParseInt(txtMaHang.Text);
            if (maHang <= 0)
            {
                ShowStatus(lblThongBaoHang, "Vui lòng chọn hạng cần xóa", false);
                return;
            }

            if (MessageBox.Show("Xóa hạng thành viên đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string thongBao;
            bool kq = bus.XoaHangThanhVien(maHang, out thongBao);
            ShowStatus(lblThongBaoHang, thongBao, kq);
            if (kq)
            {
                ClearHangForm();
                LoadHangThanhVien();
                LoadKhachHang();
            }
        }

        private ET_KhachHang ReadKhachHangForm(int maKhachHang)
        {
            return new ET_KhachHang
            {
                MaKhachHang = maKhachHang,
                TenKhachHang = txtTenKhachHang.Text,
                DienThoai = txtDienThoai.Text,
                DiemTichLuy = (int)numDiemTichLuy.Value,
                NgayDangKy = dtpNgayDangKy.Value.Date
            };
        }

        private ET_HangThanhVien ReadHangForm(int maHang)
        {
            return new ET_HangThanhVien
            {
                MaHang = maHang,
                TenHang = txtTenHang.Text,
                DiemToiThieu = (int)numDiemToiThieu.Value,
                DiemToiDa = chkKhongGioiHanDiem.Checked ? (int?)null : (int)numDiemToiDa.Value,
                HeSoTichDiem = numHeSoTichDiem.Value
            };
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvKhachHang.Rows[e.RowIndex].DataBoundItem == null)
                return;

            ET_KhachHang khachHang = dgvKhachHang.Rows[e.RowIndex].DataBoundItem as ET_KhachHang;
            if (khachHang == null)
                return;

            txtMaKhachHang.Text = khachHang.MaKhachHang.ToString();
            txtTenKhachHang.Text = khachHang.TenKhachHang;
            txtDienThoai.Text = khachHang.DienThoai;
            numDiemTichLuy.Value = Math.Max(0, Math.Min(numDiemTichLuy.Maximum, khachHang.DiemTichLuy));
            dtpNgayDangKy.Value = khachHang.NgayDangKy ?? DateTime.Today;
            lblHangTuDong.Text = string.IsNullOrWhiteSpace(khachHang.TenHang) ? "Chưa có hạng phù hợp" : khachHang.TenHang;
            LoadLichSuDiem(khachHang.MaKhachHang);
        }

        private void dgvHangThanhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvHangThanhVien.Rows[e.RowIndex].DataBoundItem == null)
                return;

            ET_HangThanhVien hang = dgvHangThanhVien.Rows[e.RowIndex].DataBoundItem as ET_HangThanhVien;
            if (hang == null)
                return;

            txtMaHang.Text = hang.MaHang.ToString();
            txtTenHang.Text = hang.TenHang;
            numDiemToiThieu.Value = Math.Max(0, Math.Min(numDiemToiThieu.Maximum, hang.DiemToiThieu));
            chkKhongGioiHanDiem.Checked = !hang.DiemToiDa.HasValue;
            numDiemToiDa.Value = hang.DiemToiDa.HasValue ? Math.Max(0, Math.Min(numDiemToiDa.Maximum, hang.DiemToiDa.Value)) : 0;
            numHeSoTichDiem.Value = Math.Max(numHeSoTichDiem.Minimum, Math.Min(numHeSoTichDiem.Maximum, hang.HeSoTichDiem));
        }

        private int? GetSelectedKhachHangId()
        {
            int maKhachHang = ParseInt(txtMaKhachHang.Text);
            return maKhachHang > 0 ? (int?)maKhachHang : null;
        }

        private void UpdateHangTuDongLabel()
        {
            int diem = (int)numDiemTichLuy.Value;
            List<ET_HangThanhVien> dsHang = bus.LayDanhSachHangThanhVien();
            ET_HangThanhVien hangPhuHop = null;
            foreach (ET_HangThanhVien hang in dsHang)
            {
                if (hang.DiemToiThieu <= diem && (!hang.DiemToiDa.HasValue || diem <= hang.DiemToiDa.Value))
                    hangPhuHop = hang;
            }

            lblHangTuDong.Text = hangPhuHop != null ? hangPhuHop.TenHang : "Chưa có hạng phù hợp";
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
            return JollibeeTheme.CreateSafeComboBox(width);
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

        private NumericUpDown CreateDecimalInput(decimal min, decimal max, decimal value)
        {
            return new NumericUpDown
            {
                Dock = DockStyle.Top,
                Minimum = min,
                Maximum = max,
                Value = value,
                DecimalPlaces = 2,
                Increment = 0.1M,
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

        private Button CreateButton(string text, int width)
        {
            return JollibeeTheme.CreateSafeButton(text, null, width);
        }

        private DataGridView CreateGrid()
        {
            return JollibeeTheme.CreateSafeGrid();
        }

        private void SetMutationButtons(Control parent, params Button[] buttons)
        {
            foreach (Button button in buttons)
            {
                button.Enabled = choPhepCapNhat;
                parent.Controls.Add(button);
            }
        }

        private void SetCustomerFormReadOnlyIfNeeded()
        {
            if (choPhepCapNhat)
                return;

            txtTenKhachHang.ReadOnly = true;
            txtDienThoai.ReadOnly = true;
            numDiemTichLuy.Enabled = false;
            dtpNgayDangKy.Enabled = false;
        }

        private void SetMembershipFormReadOnlyIfNeeded()
        {
            if (choPhepCapNhat)
                return;

            txtTenHang.ReadOnly = true;
            numDiemToiThieu.Enabled = false;
            numDiemToiDa.Enabled = false;
            chkKhongGioiHanDiem.Enabled = false;
            numHeSoTichDiem.Enabled = false;
        }

        private void ShowIdleStatus(Label label)
        {
            if (choPhepCapNhat)
                ShowStatus(label, "", true);
            else
                ShowStatus(label, "Bạn chỉ có quyền xem dữ liệu, không được thêm/sửa/xóa.", false);
        }

        private void ShowStatus(Label label, string text, bool success)
        {
            label.ForeColor = success ? Color.ForestGreen : JollibeeTheme.DarkRed;
            label.Text = text;
        }

        private int ParseInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }

        private void FormatKhachHangGrid()
        {
            SetHeader(dgvKhachHang, "MaKhachHang", "Mã KH");
            SetHeader(dgvKhachHang, "TenKhachHang", "Khách hàng");
            SetHeader(dgvKhachHang, "DienThoai", "SĐT");
            SetHeader(dgvKhachHang, "DiemTichLuy", "Điểm");
            SetHeader(dgvKhachHang, "TenHang", "Hạng");
            SetHeader(dgvKhachHang, "NgayDangKy", "Ngày đăng ký");
            HideColumns(dgvKhachHang, "MaHang");
        }

        private void FormatHangGrid()
        {
            SetHeader(dgvHangThanhVien, "MaHang", "Mã");
            SetHeader(dgvHangThanhVien, "TenHang", "Tên hạng");
            SetHeader(dgvHangThanhVien, "DiemToiThieu", "Từ điểm");
            SetHeader(dgvHangThanhVien, "DiemToiDa", "Đến điểm");
            SetHeader(dgvHangThanhVien, "HeSoTichDiem", "Hệ số");
        }

        private void FormatLichSuGrid()
        {
            SetHeader(dgvLichSuDiem, "MaLichSu", "Mã");
            SetHeader(dgvLichSuDiem, "TenKhachHang", "Khách hàng");
            SetHeader(dgvLichSuDiem, "DienThoai", "SĐT");
            SetHeader(dgvLichSuDiem, "MaDonHang", "Đơn hàng");
            SetHeader(dgvLichSuDiem, "LoaiThayDoi", "Loại");
            SetHeader(dgvLichSuDiem, "SoDiem", "Điểm đổi");
            SetHeader(dgvLichSuDiem, "DiemTruoc", "Trước");
            SetHeader(dgvLichSuDiem, "DiemSau", "Sau");
            SetHeader(dgvLichSuDiem, "NgayThayDoi", "Thời gian");
            HideColumns(dgvLichSuDiem, "MaKhachHang");
        }

        private void SetHeader(DataGridView grid, string columnName, string headerText)
        {
            if (grid.Columns[columnName] != null)
                grid.Columns[columnName].HeaderText = headerText;
        }

        private void HideColumns(DataGridView grid, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (grid.Columns[columnName] != null)
                    grid.Columns[columnName].Visible = false;
            }
        }
    }
}
