using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class ucQuanLyVanHanh : UserControl
    {
        private readonly BUS_QuanLyVanHanh bus = new BUS_QuanLyVanHanh();
        private readonly int maChiNhanhGioiHan;
        private readonly int maNhanVienGioiHan;
        private readonly bool chiXemCaNhan;
        private readonly bool choPhepCapNhat;

        private TabControl tabs;
        private DataGridView dgvCaLam;
        private DataGridView dgvPhanCong;
        private DataGridView dgvChiPhi;

        private TextBox txtTimCa;
        private ComboBox cboLocChiNhanhCa;
        private ComboBox cboLocLoaiCa;
        private TextBox txtMaCa;
        private TextBox txtTenCa;
        private ComboBox cboChiNhanhCa;
        private DateTimePicker dtpGioBatDau;
        private DateTimePicker dtpGioKetThuc;
        private ComboBox cboLoaiCa;
        private Label lblThongBaoCa;

        private TextBox txtTimPhanCong;
        private ComboBox cboLocChiNhanhPC;
        private ComboBox cboLocCaPC;
        private ComboBox cboLocTrangThaiPC;
        private DateTimePicker dtpLocNgayPC;
        private TextBox txtMaPhanCong;
        private ComboBox cboChiNhanhPC;
        private ComboBox cboNhanVienPC;
        private ComboBox cboCaLamPC;
        private DateTimePicker dtpNgayLam;
        private CheckBox chkGioVao;
        private DateTimePicker dtpGioVao;
        private CheckBox chkGioRa;
        private DateTimePicker dtpGioRa;
        private ComboBox cboTrangThaiPC;
        private Label lblThongBaoPC;

        private TextBox txtTimChiPhi;
        private ComboBox cboLocChiNhanhCP;
        private NumericUpDown numLocThangCP;
        private NumericUpDown numLocNamCP;
        private TextBox txtMaChiPhi;
        private ComboBox cboChiNhanhCP;
        private NumericUpDown numThangCP;
        private NumericUpDown numNamCP;
        private NumericUpDown numDien;
        private NumericUpDown numNuoc;
        private NumericUpDown numMatBang;
        private NumericUpDown numMayLanh;
        private NumericUpDown numBep;
        private NumericUpDown numLocGioDau;
        private NumericUpDown numKhac;
        private TextBox txtGhiChuCP;
        private Label lblTongChiPhi;
        private Label lblThongBaoCP;

        public ucQuanLyVanHanh(int maChiNhanhGioiHan)
        {
            this.maChiNhanhGioiHan = maChiNhanhGioiHan;
            ET_NguoiDungDangNhap user = AppSession.CurrentUser;
            maNhanVienGioiHan = user != null ? user.MaNhanVien : 0;
            chiXemCaNhan = user != null && user.LaNhanVien && !user.LaQuanLyChiNhanh && !user.LaAdmin;
            choPhepCapNhat = user == null || user.LaAdmin || user.LaQuanLyChiNhanh;

            InitializeComponent();
            Load += ucQuanLyVanHanh_Load;
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Dock = DockStyle.Fill;
            AutoScroll = true;
            BackColor = JollibeeTheme.White;

            tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(CreateCaLamPage());
            tabs.TabPages.Add(CreatePhanCongPage());
            tabs.TabPages.Add(CreateChiPhiPage());
            ApplyPersonalModeTabs();

            Controls.Add(tabs);
            JollibeeTheme.Apply(this);
            ResumeLayout(false);
        }

        private void ApplyPersonalModeTabs()
        {
            if (!chiXemCaNhan)
                return;

            for (int i = tabs.TabPages.Count - 1; i >= 0; i--)
            {
                if (tabs.TabPages[i].Text != "Phân công")
                    tabs.TabPages.RemoveAt(i);
            }
        }

        private TabPage CreateCaLamPage()
        {
            TabPage page = new TabPage("Ca làm");
            TableLayoutPanel root = CreateTwoColumnRoot();
            root.Controls.Add(CreateCaLamListPanel(), 0, 0);
            root.Controls.Add(CreateCaLamFormPanel(), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private Control CreateCaLamListPanel()
        {
            TableLayoutPanel panel = CreateListPanel(56);
            FlowLayoutPanel filters = CreateFilterPanel();

            txtTimCa = CreateTextBox(230);
            JollibeeTheme.SetHint(txtTimCa, "Tìm tên ca, chi nhánh");
            cboLocChiNhanhCa = CreateComboBox(190);
            cboLocLoaiCa = CreateComboBox(140);
            JollibeeTheme.SetHint(cboLocChiNhanhCa, "Tất cả chi nhánh");
            cboLocLoaiCa.Items.AddRange(new object[] { "Tất cả loại ca", "FullTime", "PartTime" });
            cboLocLoaiCa.SelectedIndex = 0;

            Button btnTim = CreateButton("Tìm", 76);
            btnTim.Click += (sender, e) => LoadCaLam();
            Button btnMoi = CreateButton("Làm mới", 92);
            btnMoi.Click += (sender, e) => LamMoiCaLam();

            filters.Controls.Add(txtTimCa);
            filters.Controls.Add(cboLocChiNhanhCa);
            filters.Controls.Add(cboLocLoaiCa);
            filters.Controls.Add(btnTim);
            filters.Controls.Add(btnMoi);

            dgvCaLam = CreateGrid();
            dgvCaLam.CellClick += dgvCaLam_CellClick;

            panel.Controls.Add(filters, 0, 0);
            panel.Controls.Add(dgvCaLam, 0, 1);
            return panel;
        }

        private Control CreateCaLamFormPanel()
        {
            GroupBox group = CreateGroup("Thông tin ca làm");
            TableLayoutPanel form = CreateSingleColumnForm();

            txtMaCa = CreateReadOnlyTextBox();
            txtTenCa = CreateTextBox(0);
            cboChiNhanhCa = CreateComboBox(0);
            dtpGioBatDau = CreateTimePicker();
            dtpGioKetThuc = CreateTimePicker();
            cboLoaiCa = CreateComboBox(0);
            cboLoaiCa.Items.AddRange(new object[] { "FullTime", "PartTime" });
            cboLoaiCa.SelectedIndex = 0;
            lblThongBaoCa = CreateStatusLabel("");

            JollibeeTheme.SetHint(txtTenCa, "Ví dụ: Ca sáng, Ca tối");

            form.Controls.Add(CreateLabel("Mã ca"), 0, 0);
            form.Controls.Add(txtMaCa, 0, 1);
            form.Controls.Add(CreateLabel("Chi nhánh"), 0, 2);
            form.Controls.Add(cboChiNhanhCa, 0, 3);
            form.Controls.Add(CreateLabel("Tên ca"), 0, 4);
            form.Controls.Add(txtTenCa, 0, 5);
            form.Controls.Add(CreateLabel("Giờ bắt đầu"), 0, 6);
            form.Controls.Add(dtpGioBatDau, 0, 7);
            form.Controls.Add(CreateLabel("Giờ kết thúc"), 0, 8);
            form.Controls.Add(dtpGioKetThuc, 0, 9);
            form.Controls.Add(CreateLabel("Loại ca"), 0, 10);
            form.Controls.Add(cboLoaiCa, 0, 11);

            Panel content = CreateMutationPanel(lblThongBaoCa, form, btnThemCa_Click, btnSuaCa_Click, btnXoaCa_Click, ClearCaForm);
            group.Controls.Add(content);
            return group;
        }

        private TabPage CreatePhanCongPage()
        {
            TabPage page = new TabPage("Phân công");
            TableLayoutPanel root = CreateTwoColumnRoot();
            root.Controls.Add(CreatePhanCongListPanel(), 0, 0);
            root.Controls.Add(CreatePhanCongFormPanel(), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private Control CreatePhanCongListPanel()
        {
            TableLayoutPanel panel = CreateListPanel(92);
            FlowLayoutPanel filters = CreateFilterPanel();

            txtTimPhanCong = CreateTextBox(250);
            JollibeeTheme.SetHint(txtTimPhanCong, "Tìm nhân viên, ca, chi nhánh");
            cboLocChiNhanhPC = CreateComboBox(190);
            cboLocCaPC = CreateComboBox(170);
            cboLocTrangThaiPC = CreateComboBox(170);
            JollibeeTheme.SetHint(cboLocChiNhanhPC, "Tất cả chi nhánh");
            JollibeeTheme.SetHint(cboLocCaPC, "Tất cả ca");
            cboLocTrangThaiPC.Items.AddRange(new object[] { "Tất cả trạng thái", "Đã phân công", "Đã vào ca", "Hoàn thành", "Vắng", "Hủy" });
            cboLocTrangThaiPC.SelectedIndex = 0;
            dtpLocNgayPC = new DateTimePicker
            {
                Width = 210,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "'Ngày làm:' dd/MM/yyyy",
                ShowCheckBox = true,
                Checked = false,
                Margin = new Padding(0, 5, 8, 5)
            };

            Button btnTim = CreateButton("Tìm", 76);
            btnTim.Click += (sender, e) => LoadPhanCong();
            Button btnMoi = CreateButton("Làm mới", 92);
            btnMoi.Click += (sender, e) => LamMoiPhanCong();

            filters.Controls.Add(txtTimPhanCong);
            filters.Controls.Add(cboLocChiNhanhPC);
            filters.Controls.Add(cboLocCaPC);
            filters.Controls.Add(cboLocTrangThaiPC);
            filters.Controls.Add(dtpLocNgayPC);
            filters.Controls.Add(btnTim);
            filters.Controls.Add(btnMoi);

            dgvPhanCong = CreateGrid();
            dgvPhanCong.CellClick += dgvPhanCong_CellClick;

            panel.Controls.Add(filters, 0, 0);
            panel.Controls.Add(dgvPhanCong, 0, 1);
            return panel;
        }

        private Control CreatePhanCongFormPanel()
        {
            GroupBox group = CreateGroup("Thông tin phân công");
            TableLayoutPanel form = CreateSingleColumnForm();

            txtMaPhanCong = CreateReadOnlyTextBox();
            cboChiNhanhPC = CreateComboBox(0);
            cboChiNhanhPC.SelectedIndexChanged += (sender, e) => ReloadPhanCongCombosByBranch();
            cboNhanVienPC = CreateComboBox(0);
            cboCaLamPC = CreateComboBox(0);
            dtpNgayLam = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Short, Margin = new Padding(0, 5, 0, 5) };
            chkGioVao = new CheckBox { Dock = DockStyle.Top, Text = "Có giờ vào thực tế", Height = 26 };
            dtpGioVao = CreateTimePicker();
            chkGioRa = new CheckBox { Dock = DockStyle.Top, Text = "Có giờ ra thực tế", Height = 26 };
            dtpGioRa = CreateTimePicker();
            cboTrangThaiPC = CreateComboBox(0);
            cboTrangThaiPC.Items.AddRange(new object[] { "Đã phân công", "Đã vào ca", "Hoàn thành", "Vắng", "Hủy" });
            cboTrangThaiPC.SelectedIndex = 0;
            lblThongBaoPC = CreateStatusLabel("");

            chkGioVao.CheckedChanged += (sender, e) => dtpGioVao.Enabled = chkGioVao.Checked;
            chkGioRa.CheckedChanged += (sender, e) => dtpGioRa.Enabled = chkGioRa.Checked;
            dtpGioVao.Enabled = false;
            dtpGioRa.Enabled = false;

            form.Controls.Add(CreateLabel("Mã phân công"), 0, 0);
            form.Controls.Add(txtMaPhanCong, 0, 1);
            form.Controls.Add(CreateLabel("Chi nhánh"), 0, 2);
            form.Controls.Add(cboChiNhanhPC, 0, 3);
            form.Controls.Add(CreateLabel("Nhân viên"), 0, 4);
            form.Controls.Add(cboNhanVienPC, 0, 5);
            form.Controls.Add(CreateLabel("Ca làm"), 0, 6);
            form.Controls.Add(cboCaLamPC, 0, 7);
            form.Controls.Add(CreateLabel("Ngày làm việc"), 0, 8);
            form.Controls.Add(dtpNgayLam, 0, 9);
            form.Controls.Add(chkGioVao, 0, 10);
            form.Controls.Add(dtpGioVao, 0, 11);
            form.Controls.Add(chkGioRa, 0, 12);
            form.Controls.Add(dtpGioRa, 0, 13);
            form.Controls.Add(CreateLabel("Trạng thái"), 0, 14);
            form.Controls.Add(cboTrangThaiPC, 0, 15);

            Panel content = CreateMutationPanel(lblThongBaoPC, form, btnThemPC_Click, btnSuaPC_Click, btnXoaPC_Click, ClearPhanCongForm);
            group.Controls.Add(content);
            return group;
        }

        private TabPage CreateChiPhiPage()
        {
            TabPage page = new TabPage("Chi phí vận hành");
            TableLayoutPanel root = CreateTwoColumnRoot();
            root.Controls.Add(CreateChiPhiListPanel(), 0, 0);
            root.Controls.Add(CreateChiPhiFormPanel(), 1, 0);
            page.Controls.Add(root);
            return page;
        }

        private Control CreateChiPhiListPanel()
        {
            TableLayoutPanel panel = CreateListPanel(92);
            FlowLayoutPanel filters = CreateFilterPanel();

            txtTimChiPhi = CreateTextBox(220);
            JollibeeTheme.SetHint(txtTimChiPhi, "Tìm chi nhánh, ghi chú, mã");
            cboLocChiNhanhCP = CreateComboBox(180);
            numLocThangCP = CreateNumber(0, 12, DateTime.Today.Month, 78);
            numLocNamCP = CreateNumber(0, 2100, DateTime.Today.Year, 92);

            Button btnTim = CreateButton("Tìm", 76);
            btnTim.Click += (sender, e) => LoadChiPhi();
            Button btnTatCa = CreateButton("Tất cả", 76);
            btnTatCa.Click += (sender, e) => { numLocThangCP.Value = 0; numLocNamCP.Value = 0; LoadChiPhi(); };
            Button btnMoi = CreateButton("Làm mới", 92);
            btnMoi.Click += (sender, e) => LamMoiChiPhi();

            filters.Controls.Add(txtTimChiPhi);
            filters.Controls.Add(cboLocChiNhanhCP);
            filters.Controls.Add(numLocThangCP);
            filters.Controls.Add(numLocNamCP);
            filters.Controls.Add(btnTim);
            filters.Controls.Add(btnTatCa);
            filters.Controls.Add(btnMoi);

            dgvChiPhi = CreateGrid();
            dgvChiPhi.CellClick += dgvChiPhi_CellClick;

            panel.Controls.Add(filters, 0, 0);
            panel.Controls.Add(dgvChiPhi, 0, 1);
            return panel;
        }

        private Control CreateChiPhiFormPanel()
        {
            GroupBox group = CreateGroup("Thông tin chi phí tháng");
            TableLayoutPanel form = CreateCompactTwoColumnForm();

            txtMaChiPhi = CreateReadOnlyTextBox();
            cboChiNhanhCP = CreateComboBox(0);
            numThangCP = CreateNumber(1, 12, DateTime.Today.Month, 0);
            numNamCP = CreateNumber(2000, 2100, DateTime.Today.Year, 0);
            numDien = CreateMoneyInput();
            numNuoc = CreateMoneyInput();
            numMatBang = CreateMoneyInput();
            numMayLanh = CreateMoneyInput();
            numBep = CreateMoneyInput();
            numLocGioDau = CreateMoneyInput();
            numKhac = CreateMoneyInput();
            txtGhiChuCP = CreateTextBox(0);
            txtGhiChuCP.Multiline = true;
            txtGhiChuCP.Height = 48;
            lblTongChiPhi = CreateCompactStatusLabel("Tổng chi phí: 0 đ");
            lblThongBaoCP = CreateCompactStatusLabel("");

            NumericUpDown[] moneyInputs = { numDien, numNuoc, numMatBang, numMayLanh, numBep, numLocGioDau, numKhac };
            foreach (NumericUpDown input in moneyInputs)
                input.ValueChanged += (sender, e) => CapNhatTongChiPhi();

            AddCompactField(form, "Mã chi phí", txtMaChiPhi, 0, 0, 2);
            AddCompactField(form, "Chi nhánh", cboChiNhanhCP, 0, 1, 2);
            AddCompactField(form, "Tháng", numThangCP, 0, 2, 1);
            AddCompactField(form, "Năm", numNamCP, 1, 2, 1);
            AddCompactField(form, "Tiền điện", numDien, 0, 3, 1);
            AddCompactField(form, "Tiền nước", numNuoc, 1, 3, 1);
            AddCompactField(form, "Tiền mặt bằng", numMatBang, 0, 4, 1);
            AddCompactField(form, "Bảo trì máy lạnh", numMayLanh, 1, 4, 1);
            AddCompactField(form, "Bảo trì bếp", numBep, 0, 5, 1);
            AddCompactField(form, "Lọc gió/dầu", numLocGioDau, 1, 5, 1);
            AddCompactField(form, "Chi phí khác", numKhac, 0, 6, 2);
            AddCompactField(form, "Ghi chú", txtGhiChuCP, 0, 7, 2);
            form.Controls.Add(lblTongChiPhi, 0, 8);
            form.SetColumnSpan(lblTongChiPhi, 2);

            Panel content = CreateMutationPanel(lblThongBaoCP, form, btnThemCP_Click, btnSuaCP_Click, btnXoaCP_Click, ClearChiPhiForm);
            group.Controls.Add(content);
            return group;
        }

        private void ucQuanLyVanHanh_Load(object sender, EventArgs e)
        {
            try
            {
                LoadChiNhanhCombos();
                LoadCaLam();
                LoadPhanCongCombos();
                LoadPhanCong();
                LoadChiPhi();
                ClearCaForm();
                ClearPhanCongForm();
                ClearChiPhiForm();
            }
            catch (Exception ex)
            {
                ShowStatus(lblThongBaoCa, "Không thể tải dữ liệu vận hành: " + ex.Message, false);
            }
        }

        private void LoadChiNhanhCombos()
        {
            List<ET_ComboChiNhanh> ds = bus.LayDanhSachChiNhanh();
            BindBranchFilter(cboLocChiNhanhCa, ds);
            BindBranchFilter(cboLocChiNhanhPC, ds);
            BindBranchFilter(cboLocChiNhanhCP, ds);
            BindBranchForm(cboChiNhanhCa, ds);
            BindBranchForm(cboChiNhanhPC, ds);
            BindBranchForm(cboChiNhanhCP, ds);
        }

        private void BindBranchFilter(ComboBox combo, List<ET_ComboChiNhanh> source)
        {
            List<ET_ComboChiNhanh> list = new List<ET_ComboChiNhanh>();
            list.Add(new ET_ComboChiNhanh { MaChiNhanh = 0, TenChiNhanh = "Tất cả chi nhánh" });
            foreach (ET_ComboChiNhanh item in source)
            {
                if (maChiNhanhGioiHan <= 0 || item.MaChiNhanh == maChiNhanhGioiHan)
                    list.Add(item);
            }
            combo.DataSource = list;
            combo.DisplayMember = "TenChiNhanh";
            combo.ValueMember = "MaChiNhanh";
            if (maChiNhanhGioiHan > 0)
                combo.SelectedValue = maChiNhanhGioiHan;
        }

        private void BindBranchForm(ComboBox combo, List<ET_ComboChiNhanh> source)
        {
            List<ET_ComboChiNhanh> list = new List<ET_ComboChiNhanh>();
            foreach (ET_ComboChiNhanh item in source)
            {
                if (maChiNhanhGioiHan <= 0 || item.MaChiNhanh == maChiNhanhGioiHan)
                    list.Add(item);
            }
            combo.DataSource = list;
            combo.DisplayMember = "TenChiNhanh";
            combo.ValueMember = "MaChiNhanh";
            combo.Enabled = maChiNhanhGioiHan <= 0;
            if (maChiNhanhGioiHan > 0)
                combo.SelectedValue = maChiNhanhGioiHan;
        }

        private void LoadCaLam()
        {
            int maChiNhanh = maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : GetSelectedInt(cboLocChiNhanhCa);
            string loai = NormalizeFilterText(cboLocLoaiCa.SelectedItem != null ? cboLocLoaiCa.SelectedItem.ToString() : "Tất cả");
            dgvCaLam.DataSource = bus.TimKiemCaLam(txtTimCa.Text, maChiNhanh, loai);
            FormatCaLamGrid();
            LoadCaCombos();
        }

        private void LoadCaCombos()
        {
            int maChiNhanh = GetSelectedInt(cboChiNhanhPC);
            List<ET_CaLam> ds = bus.TimKiemCaLam("", maChiNhanh, "Tất cả");

            List<ET_CaLam> loc = new List<ET_CaLam>();
            loc.Add(new ET_CaLam { MaCaLam = 0, TenCa = "Tất cả ca" });
            loc.AddRange(bus.TimKiemCaLam("", maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : GetSelectedInt(cboLocChiNhanhPC), "Tất cả"));
            cboLocCaPC.DataSource = loc;
            cboLocCaPC.DisplayMember = "TenCa";
            cboLocCaPC.ValueMember = "MaCaLam";

            cboCaLamPC.DataSource = ds;
            cboCaLamPC.DisplayMember = "TenCa";
            cboCaLamPC.ValueMember = "MaCaLam";
        }

        private void LoadPhanCongCombos()
        {
            ReloadPhanCongCombosByBranch();
            LoadCaCombos();
        }

        private void ReloadPhanCongCombosByBranch()
        {
            int maChiNhanh = GetSelectedInt(cboChiNhanhPC);
            List<ET_ComboNhanVien> nhanVien = bus.LayNhanVienTheoChiNhanh(maChiNhanh);
            if (chiXemCaNhan && maNhanVienGioiHan > 0)
                nhanVien = nhanVien.Where(x => x.MaNhanVien == maNhanVienGioiHan).ToList();

            cboNhanVienPC.DataSource = nhanVien;
            cboNhanVienPC.DisplayMember = "TenNhanVien";
            cboNhanVienPC.ValueMember = "MaNhanVien";
            if (chiXemCaNhan && maNhanVienGioiHan > 0)
            {
                cboNhanVienPC.SelectedValue = maNhanVienGioiHan;
                cboNhanVienPC.Enabled = false;
            }
            LoadCaCombos();
        }

        private void LoadPhanCong()
        {
            int maChiNhanh = maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : GetSelectedInt(cboLocChiNhanhPC);
            int maCa = GetSelectedInt(cboLocCaPC);
            string trangThai = NormalizeFilterText(cboLocTrangThaiPC.SelectedItem != null ? cboLocTrangThaiPC.SelectedItem.ToString() : "Tất cả");
            DateTime? ngay = dtpLocNgayPC.Checked ? (DateTime?)dtpLocNgayPC.Value.Date : null;
            List<ET_PhanCongCa> phanCong = bus.TimKiemPhanCong(txtTimPhanCong.Text, maChiNhanh, maCa, trangThai, ngay);
            if (chiXemCaNhan && maNhanVienGioiHan > 0)
                phanCong = phanCong.Where(x => x.MaNhanVien == maNhanVienGioiHan).ToList();

            dgvPhanCong.DataSource = phanCong;
            FormatPhanCongGrid();
        }

        private void LoadChiPhi()
        {
            int maChiNhanh = maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : GetSelectedInt(cboLocChiNhanhCP);
            dgvChiPhi.DataSource = bus.TimKiemChiPhi(maChiNhanh, (int)numLocThangCP.Value, (int)numLocNamCP.Value, txtTimChiPhi.Text);
            FormatChiPhiGrid();
        }

        private void LamMoiCaLam()
        {
            txtTimCa.Clear();
            cboLocLoaiCa.SelectedIndex = 0;
            if (maChiNhanhGioiHan > 0)
                cboLocChiNhanhCa.SelectedValue = maChiNhanhGioiHan;
            else
                cboLocChiNhanhCa.SelectedIndex = 0;
            ClearCaForm();
            LoadCaLam();
        }

        private void LamMoiPhanCong()
        {
            txtTimPhanCong.Clear();
            cboLocTrangThaiPC.SelectedIndex = 0;
            dtpLocNgayPC.Checked = false;
            if (maChiNhanhGioiHan > 0)
                cboLocChiNhanhPC.SelectedValue = maChiNhanhGioiHan;
            else
                cboLocChiNhanhPC.SelectedIndex = 0;
            ClearPhanCongForm();
            LoadPhanCong();
        }

        private void LamMoiChiPhi()
        {
            txtTimChiPhi.Clear();
            numLocThangCP.Value = DateTime.Today.Month;
            numLocNamCP.Value = DateTime.Today.Year;
            if (maChiNhanhGioiHan > 0)
                cboLocChiNhanhCP.SelectedValue = maChiNhanhGioiHan;
            else
                cboLocChiNhanhCP.SelectedIndex = 0;
            ClearChiPhiForm();
            LoadChiPhi();
        }

        private void ClearCaForm()
        {
            txtMaCa.Clear();
            txtTenCa.Clear();
            if (cboChiNhanhCa.Items.Count > 0)
                cboChiNhanhCa.SelectedIndex = 0;
            if (maChiNhanhGioiHan > 0)
                cboChiNhanhCa.SelectedValue = maChiNhanhGioiHan;
            dtpGioBatDau.Value = DateTime.Today.AddHours(8);
            dtpGioKetThuc.Value = DateTime.Today.AddHours(16);
            cboLoaiCa.SelectedIndex = 0;
            ShowStatus(lblThongBaoCa, "", true);
        }

        private void ClearPhanCongForm()
        {
            txtMaPhanCong.Clear();
            if (cboChiNhanhPC.Items.Count > 0)
                cboChiNhanhPC.SelectedIndex = 0;
            if (maChiNhanhGioiHan > 0)
                cboChiNhanhPC.SelectedValue = maChiNhanhGioiHan;
            dtpNgayLam.Value = DateTime.Today;
            chkGioVao.Checked = false;
            chkGioRa.Checked = false;
            cboTrangThaiPC.SelectedIndex = 0;
            ShowStatus(lblThongBaoPC, "", true);
        }

        private void ClearChiPhiForm()
        {
            txtMaChiPhi.Clear();
            if (cboChiNhanhCP.Items.Count > 0)
                cboChiNhanhCP.SelectedIndex = 0;
            if (maChiNhanhGioiHan > 0)
                cboChiNhanhCP.SelectedValue = maChiNhanhGioiHan;
            numThangCP.Value = DateTime.Today.Month;
            numNamCP.Value = DateTime.Today.Year;
            numDien.Value = 0;
            numNuoc.Value = 0;
            numMatBang.Value = 0;
            numMayLanh.Value = 0;
            numBep.Value = 0;
            numLocGioDau.Value = 0;
            numKhac.Value = 0;
            txtGhiChuCP.Clear();
            CapNhatTongChiPhi();
            ShowStatus(lblThongBaoCP, "", true);
        }

        private void btnThemCa_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.ThemCaLam(ReadCaForm(0), out thongBao);
            ShowStatus(lblThongBaoCa, thongBao, kq);
            if (kq)
            {
                ClearCaForm();
                LoadCaLam();
            }
        }

        private void btnSuaCa_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.SuaCaLam(ReadCaForm(ParseInt(txtMaCa.Text)), out thongBao);
            ShowStatus(lblThongBaoCa, thongBao, kq);
            if (kq)
                LoadCaLam();
        }

        private void btnXoaCa_Click(object sender, EventArgs e)
        {
            int maCa = ParseInt(txtMaCa.Text);
            if (MessageBox.Show("Xóa ca làm đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string thongBao;
            bool kq = bus.XoaCaLam(maCa, out thongBao);
            ShowStatus(lblThongBaoCa, thongBao, kq);
            if (kq)
            {
                ClearCaForm();
                LoadCaLam();
            }
        }

        private void btnThemPC_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.ThemPhanCong(ReadPhanCongForm(0), out thongBao);
            ShowStatus(lblThongBaoPC, thongBao, kq);
            if (kq)
            {
                ClearPhanCongForm();
                LoadPhanCong();
            }
        }

        private void btnSuaPC_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.SuaPhanCong(ReadPhanCongForm(ParseInt(txtMaPhanCong.Text)), out thongBao);
            ShowStatus(lblThongBaoPC, thongBao, kq);
            if (kq)
                LoadPhanCong();
        }

        private void btnXoaPC_Click(object sender, EventArgs e)
        {
            int maPhanCong = ParseInt(txtMaPhanCong.Text);
            if (MessageBox.Show("Xóa phân công đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string thongBao;
            bool kq = bus.XoaPhanCong(maPhanCong, out thongBao);
            ShowStatus(lblThongBaoPC, thongBao, kq);
            if (kq)
            {
                ClearPhanCongForm();
                LoadPhanCong();
            }
        }

        private void btnThemCP_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.ThemChiPhi(ReadChiPhiForm(0), out thongBao);
            ShowStatus(lblThongBaoCP, thongBao, kq);
            if (kq)
            {
                ClearChiPhiForm();
                LoadChiPhi();
            }
        }

        private void btnSuaCP_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool kq = bus.SuaChiPhi(ReadChiPhiForm(ParseInt(txtMaChiPhi.Text)), out thongBao);
            ShowStatus(lblThongBaoCP, thongBao, kq);
            if (kq)
                LoadChiPhi();
        }

        private void btnXoaCP_Click(object sender, EventArgs e)
        {
            int maChiPhi = ParseInt(txtMaChiPhi.Text);
            if (MessageBox.Show("Xóa chi phí vận hành đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string thongBao;
            bool kq = bus.XoaChiPhi(maChiPhi, out thongBao);
            ShowStatus(lblThongBaoCP, thongBao, kq);
            if (kq)
            {
                ClearChiPhiForm();
                LoadChiPhi();
            }
        }

        private ET_CaLam ReadCaForm(int maCa)
        {
            return new ET_CaLam
            {
                MaCaLam = maCa,
                TenCa = txtTenCa.Text,
                MaChiNhanh = GetSelectedInt(cboChiNhanhCa),
                GioBatDau = dtpGioBatDau.Value.TimeOfDay,
                GioKetThuc = dtpGioKetThuc.Value.TimeOfDay,
                LoaiCa = cboLoaiCa.SelectedItem != null ? cboLoaiCa.SelectedItem.ToString() : "FullTime"
            };
        }

        private ET_PhanCongCa ReadPhanCongForm(int maPhanCong)
        {
            return new ET_PhanCongCa
            {
                MaPhanCong = maPhanCong,
                MaNhanVien = GetSelectedInt(cboNhanVienPC),
                MaCaLam = GetSelectedInt(cboCaLamPC),
                NgayLamViec = dtpNgayLam.Value.Date,
                GioVaoThuc = chkGioVao.Checked ? (DateTime?)dtpNgayLam.Value.Date.Add(dtpGioVao.Value.TimeOfDay) : null,
                GioRaThuc = chkGioRa.Checked ? (DateTime?)dtpNgayLam.Value.Date.Add(dtpGioRa.Value.TimeOfDay) : null,
                TrangThai = cboTrangThaiPC.SelectedItem != null ? cboTrangThaiPC.SelectedItem.ToString() : "Đã phân công"
            };
        }

        private ET_ChiPhiVanHanh ReadChiPhiForm(int maChiPhi)
        {
            return new ET_ChiPhiVanHanh
            {
                MaChiPhi = maChiPhi,
                MaChiNhanh = GetSelectedInt(cboChiNhanhCP),
                Thang = (int)numThangCP.Value,
                Nam = (int)numNamCP.Value,
                TienDien = numDien.Value,
                TienNuoc = numNuoc.Value,
                TienMatBang = numMatBang.Value,
                PhiBaoTriMayLanh = numMayLanh.Value,
                PhiBaoTriBep = numBep.Value,
                PhiLocGioDau = numLocGioDau.Value,
                ChiPhiKhac = numKhac.Value,
                GhiChu = txtGhiChuCP.Text
            };
        }

        private void dgvCaLam_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_CaLam ca = ItemAtRow<ET_CaLam>(dgvCaLam, e.RowIndex);
            if (ca == null)
                return;

            txtMaCa.Text = ca.MaCaLam.ToString();
            txtTenCa.Text = ca.TenCa;
            cboChiNhanhCa.SelectedValue = ca.MaChiNhanh;
            dtpGioBatDau.Value = DateTime.Today.Add(ca.GioBatDau);
            dtpGioKetThuc.Value = DateTime.Today.Add(ca.GioKetThuc);
            SelectComboText(cboLoaiCa, ca.LoaiCa);
        }

        private void dgvPhanCong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_PhanCongCa pc = ItemAtRow<ET_PhanCongCa>(dgvPhanCong, e.RowIndex);
            if (pc == null)
                return;

            txtMaPhanCong.Text = pc.MaPhanCong.ToString();
            cboChiNhanhPC.SelectedValue = pc.MaChiNhanh;
            ReloadPhanCongCombosByBranch();
            cboNhanVienPC.SelectedValue = pc.MaNhanVien;
            cboCaLamPC.SelectedValue = pc.MaCaLam;
            dtpNgayLam.Value = pc.NgayLamViec;
            chkGioVao.Checked = pc.GioVaoThuc.HasValue;
            chkGioRa.Checked = pc.GioRaThuc.HasValue;
            if (pc.GioVaoThuc.HasValue)
                dtpGioVao.Value = pc.GioVaoThuc.Value;
            if (pc.GioRaThuc.HasValue)
                dtpGioRa.Value = pc.GioRaThuc.Value;
            SelectComboText(cboTrangThaiPC, pc.TrangThai);
        }

        private void dgvChiPhi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ET_ChiPhiVanHanh cp = ItemAtRow<ET_ChiPhiVanHanh>(dgvChiPhi, e.RowIndex);
            if (cp == null)
                return;

            txtMaChiPhi.Text = cp.MaChiPhi.ToString();
            cboChiNhanhCP.SelectedValue = cp.MaChiNhanh;
            numThangCP.Value = cp.Thang;
            numNamCP.Value = cp.Nam;
            numDien.Value = ClampMoney(cp.TienDien);
            numNuoc.Value = ClampMoney(cp.TienNuoc);
            numMatBang.Value = ClampMoney(cp.TienMatBang);
            numMayLanh.Value = ClampMoney(cp.PhiBaoTriMayLanh);
            numBep.Value = ClampMoney(cp.PhiBaoTriBep);
            numLocGioDau.Value = ClampMoney(cp.PhiLocGioDau);
            numKhac.Value = ClampMoney(cp.ChiPhiKhac);
            txtGhiChuCP.Text = cp.GhiChu;
            CapNhatTongChiPhi();
        }

        private void CapNhatTongChiPhi()
        {
            decimal tong = numDien.Value + numNuoc.Value + numMatBang.Value + numMayLanh.Value + numBep.Value + numLocGioDau.Value + numKhac.Value;
            lblTongChiPhi.Text = "Tổng chi phí: " + tong.ToString("N0") + " đ";
        }

        private TableLayoutPanel CreateTwoColumnRoot()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(14)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            return root;
        }

        private TableLayoutPanel CreateListPanel(int filterHeight)
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Padding = new Padding(0, 0, 10, 0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, filterHeight));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            return panel;
        }

        private FlowLayoutPanel CreateFilterPanel()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
        }

        private GroupBox CreateGroup(string text)
        {
            return new GroupBox { Dock = DockStyle.Fill, Text = text, Padding = new Padding(12) };
        }

        private TableLayoutPanel CreateSingleColumnForm()
        {
            return new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 1, AutoSize = true };
        }

        private TableLayoutPanel CreateCompactTwoColumnForm()
        {
            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                AutoSize = true,
                Padding = new Padding(0, 4, 0, 8)
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            return form;
        }

        private void AddCompactField(TableLayoutPanel form, string label, Control input, int column, int row, int columnSpan)
        {
            TableLayoutPanel field = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 2,
                Height = input is TextBox && ((TextBox)input).Multiline ? 92 : 68,
                Margin = new Padding(4, 0, 10, 8)
            };
            field.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            field.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Label fieldLabel = CreateLabel(label);
            fieldLabel.Margin = Padding.Empty;
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(0, 3, 0, 4);
            field.Controls.Add(fieldLabel, 0, 0);
            field.Controls.Add(input, 0, 1);
            form.Controls.Add(field, column, row);
            if (columnSpan > 1)
                form.SetColumnSpan(field, columnSpan);
        }

        private Panel CreateMutationPanel(Label status, Control form, EventHandler add, EventHandler edit, EventHandler delete, Action clear)
        {
            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 94,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(4, 12, 0, 0)
            };

            Button btnThem = CreateButton("Thêm", 76);
            Button btnSua = CreateButton("Sửa", 76);
            Button btnXoa = CreateButton("Xóa", 76);
            Button btnMoi = CreateButton("Làm mới", 92);
            btnThem.Click += add;
            btnSua.Click += edit;
            btnXoa.Click += delete;
            btnMoi.Click += (sender, e) => clear();

            Button[] mutationButtons = { btnThem, btnSua, btnXoa };
            foreach (Button button in mutationButtons)
            {
                button.Enabled = choPhepCapNhat;
                buttons.Controls.Add(button);
            }
            buttons.Controls.Add(btnMoi);

            Panel content = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            content.Controls.Add(status);
            if (!choPhepCapNhat)
                content.Controls.Add(CreateReadOnlyNotice());
            content.Controls.Add(buttons);
            content.Controls.Add(form);
            return content;
        }

        private Label CreateReadOnlyNotice()
        {
            Label notice = JollibeeTheme.CreateNoticeLabel("Bạn chỉ có quyền xem lịch/phân công của mình, không được thêm/sửa/xóa.", 40);
            notice.Padding = new Padding(10, 0, 10, 0);
            return notice;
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

        private DateTimePicker CreateTimePicker()
        {
            return new DateTimePicker
            {
                Dock = DockStyle.Top,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "HH:mm",
                ShowUpDown = true,
                Margin = new Padding(0, 5, 0, 5)
            };
        }

        private NumericUpDown CreateNumber(int min, int max, int value, int width)
        {
            return new NumericUpDown
            {
                Width = width > 0 ? width : 260,
                Dock = width > 0 ? DockStyle.None : DockStyle.Top,
                Minimum = min,
                Maximum = max,
                Value = Math.Max(min, Math.Min(max, value)),
                Height = 28,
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
                ThousandsSeparator = true,
                Height = 28,
                Margin = new Padding(0, 5, 0, 5)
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

        private string NormalizeFilterText(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase)
                ? "Tất cả"
                : value;
        }

        private DataGridView CreateGrid()
        {
            return JollibeeTheme.CreateSafeGrid();
        }

        private T CurrentItem<T>(DataGridView grid) where T : class
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null)
                return null;
            return grid.CurrentRow.DataBoundItem as T;
        }

        private T ItemAtRow<T>(DataGridView grid, int rowIndex) where T : class
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count || grid.Rows[rowIndex].DataBoundItem == null)
                return null;
            return grid.Rows[rowIndex].DataBoundItem as T;
        }

        private void ShowStatus(Label label, string text, bool success)
        {
            label.ForeColor = success ? Color.ForestGreen : JollibeeTheme.DarkRed;
            label.Text = text;
        }

        private int GetSelectedInt(ComboBox comboBox)
        {
            if (comboBox.SelectedValue is int)
                return (int)comboBox.SelectedValue;
            int result;
            return int.TryParse(comboBox.SelectedValue != null ? comboBox.SelectedValue.ToString() : "", out result) ? result : 0;
        }

        private int ParseInt(string text)
        {
            int value;
            return int.TryParse(text, out value) ? value : 0;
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
        }

        private decimal ClampMoney(decimal value)
        {
            return Math.Max(0, Math.Min(1000000000, value));
        }

        private void FormatCaLamGrid()
        {
            SetHeader(dgvCaLam, "MaCaLam", "Mã ca");
            SetHeader(dgvCaLam, "TenCa", "Tên ca");
            SetHeader(dgvCaLam, "TenChiNhanh", "Chi nhánh");
            SetHeader(dgvCaLam, "KhungGio", "Khung giờ");
            SetHeader(dgvCaLam, "LoaiCa", "Loại ca");
            HideColumns(dgvCaLam, "GioBatDau", "GioKetThuc", "MaChiNhanh");
            FillVisibleColumns(dgvCaLam);
        }

        private void FormatPhanCongGrid()
        {
            SetHeader(dgvPhanCong, "MaPhanCong", "Mã");
            SetHeader(dgvPhanCong, "TenNhanVien", "Nhân viên");
            SetHeader(dgvPhanCong, "TenCa", "Ca");
            SetHeader(dgvPhanCong, "TenChiNhanh", "Chi nhánh");
            SetHeader(dgvPhanCong, "NgayLamViec", "Ngày làm");
            SetHeader(dgvPhanCong, "GioVaoThuc", "Giờ vào");
            SetHeader(dgvPhanCong, "GioRaThuc", "Giờ ra");
            SetHeader(dgvPhanCong, "TrangThai", "Trạng thái");
            HideColumns(dgvPhanCong, "MaNhanVien", "MaCaLam", "MaChiNhanh");
            FillVisibleColumns(dgvPhanCong);
        }

        private void FormatChiPhiGrid()
        {
            SetHeader(dgvChiPhi, "MaChiPhi", "Mã");
            SetHeader(dgvChiPhi, "TenChiNhanh", "Chi nhánh");
            SetHeader(dgvChiPhi, "Thang", "Tháng");
            SetHeader(dgvChiPhi, "Nam", "Năm");
            SetHeader(dgvChiPhi, "TienDien", "Điện");
            SetHeader(dgvChiPhi, "TienNuoc", "Nước");
            SetHeader(dgvChiPhi, "TienMatBang", "Mặt bằng");
            SetHeader(dgvChiPhi, "TongChiPhi", "Tổng");
            SetHeader(dgvChiPhi, "GhiChu", "Ghi chú");
            HideColumns(dgvChiPhi, "MaChiNhanh", "PhiBaoTriMayLanh", "PhiBaoTriBep", "PhiLocGioDau", "ChiPhiKhac");
        }

        private void SetHeader(DataGridView grid, string columnName, string headerText)
        {
            if (grid.Columns[columnName] != null)
            {
                grid.Columns[columnName].HeaderText = headerText;
                grid.Columns[columnName].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                grid.Columns[columnName].Width = Math.Max(grid.Columns[columnName].Width, GetColumnWidth(headerText));
            }
        }

        private int GetColumnWidth(string headerText)
        {
            if (headerText == "Chi nhánh")
                return 170;
            if (headerText == "Ghi chú")
                return 180;
            if (headerText == "Mặt bằng")
                return 120;

            return Math.Max(82, headerText.Length * 10 + 32);
        }

        private void HideColumns(DataGridView grid, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (grid.Columns[columnName] != null)
                    grid.Columns[columnName].Visible = false;
            }
        }

        private void FillVisibleColumns(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible)
                    continue;

                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                column.FillWeight = Math.Max(80, column.Width);
                column.MinimumWidth = Math.Min(180, Math.Max(76, GetColumnWidth(column.HeaderText)));
            }
        }
    }
}
