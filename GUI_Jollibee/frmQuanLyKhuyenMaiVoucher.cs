using System;
using BUS_Jollibee;
using ET_Jollibee;
using System.Drawing;
using System.Windows.Forms;

namespace GUI_Jollibee
{
    public partial class frmQuanLyKhuyenMaiVoucher : UserControl
    {
        BUS_KhuyenMaiVoucher bus = new BUS_KhuyenMaiVoucher();

        bool dangThemKM = false;
        bool dangSuaKM = false;
        bool dangThemVoucher = false;
        bool dangSuaVoucher = false;
        int? maKhachHangVoucher = null;

        public frmQuanLyKhuyenMaiVoucher()
        {
            InitializeComponent();
            AutoScroll = true;
            AutoScrollMinSize = new System.Drawing.Size(tabMain.Width + 20, tabMain.Height + 20);
            JollibeeTheme.Apply(this);
            ApplyBusinessDefinitionText();
            ConfigureResponsiveLayout();
            ApplySearchHints();
        }

        private void frmQuanLyKhuyenMaiVoucher_Load(object sender, EventArgs e)
        {
            try
            {
                KhoiTaoKhuyenMai();
                LoadDanhSachKhuyenMai();
                KhoaNhapKhuyenMai();

                KhoiTaoVoucher();

                KhoiTaoLichSuVoucher();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load form");
            }
        }
        //---------------------------------------------------
        //KHUYẾN MÃI
        //---------------------------------------------------
        private void KhoiTaoKhuyenMai()
        {
            txtMaKM.ReadOnly = true;

            cbLoaiKM.Items.Clear();
            cbLoaiKM.Items.Add("PhanTram");
            cbLoaiKM.Items.Add("SoTien");

            cbLocLoaiKM.Items.Clear();
            cbLocLoaiKM.Items.Add("Tất cả loại khuyến mãi");
            cbLocLoaiKM.Items.Add("PhanTram");
            cbLocLoaiKM.Items.Add("SoTien");
            cbLocLoaiKM.SelectedIndex = 0;

            dtpTuNgayKM.ShowCheckBox = true;
            dtpDenNgayKM.ShowCheckBox = true;
            dtpTuNgayKM.Format = DateTimePickerFormat.Custom;
            dtpTuNgayKM.CustomFormat = "'Bắt đầu:' dd/MM/yyyy";
            dtpDenNgayKM.Format = DateTimePickerFormat.Custom;
            dtpDenNgayKM.CustomFormat = "'Kết thúc:' dd/MM/yyyy";
            dtpTuNgayKM.Checked = false;
            dtpDenNgayKM.Checked = false;

            dgvKhuyenMai.AutoGenerateColumns = true;
            dgvKhuyenMai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhuyenMai.MultiSelect = false;
            dgvKhuyenMai.ReadOnly = true;
            dgvKhuyenMai.AllowUserToAddRows = false;
            dgvKhuyenMai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadDanhSachKhuyenMai()
        {
            dgvKhuyenMai.DataSource = null;
            dgvKhuyenMai.DataSource = bus.LayDanhSachKhuyenMai();

            if (dgvKhuyenMai.Columns["MaKhuyenMai"] != null)
                dgvKhuyenMai.Columns["MaKhuyenMai"].HeaderText = "Mã KM";

            if (dgvKhuyenMai.Columns["TenKhuyenMai"] != null)
                dgvKhuyenMai.Columns["TenKhuyenMai"].HeaderText = "Tên khuyến mãi";

            if (dgvKhuyenMai.Columns["Loai"] != null)
                dgvKhuyenMai.Columns["Loai"].HeaderText = "Loại";

            if (dgvKhuyenMai.Columns["GiaTri"] != null)
                dgvKhuyenMai.Columns["GiaTri"].HeaderText = "Giá trị";

            if (dgvKhuyenMai.Columns["NgayBatDau"] != null)
                dgvKhuyenMai.Columns["NgayBatDau"].HeaderText = "Ngày bắt đầu";

            if (dgvKhuyenMai.Columns["NgayKetThuc"] != null)
                dgvKhuyenMai.Columns["NgayKetThuc"].HeaderText = "Ngày kết thúc";

            if (dgvKhuyenMai.Columns["ConHieuLuc"] != null)
                dgvKhuyenMai.Columns["ConHieuLuc"].Visible = false;

            if (dgvKhuyenMai.Columns["TrangThai"] != null)
                dgvKhuyenMai.Columns["TrangThai"].HeaderText = "Trạng thái";

            FillGridColumns(dgvKhuyenMai);
        }
        private void KhoaNhapKhuyenMai()
        {
            txtTenKM.Enabled = false;
            cbLoaiKM.Enabled = false;
            txtGiaTriKM.Enabled = false;
            dtpBatDauKM.Enabled = false;
            dtpKetThucKM.Enabled = false;

            btnLuu.Enabled = false;
            btnHuy.Enabled = false;

            btnThemKM.Enabled = true;
            btnSuaKM.Enabled = true;
            btnXoaKM.Enabled = true;
        }

        private void MoNhapKhuyenMai()
        {
            txtTenKM.Enabled = true;
            cbLoaiKM.Enabled = true;
            txtGiaTriKM.Enabled = true;
            dtpBatDauKM.Enabled = true;
            dtpKetThucKM.Enabled = true;

            btnLuu.Enabled = true;
            btnHuy.Enabled = true;

            btnThemKM.Enabled = false;
            btnSuaKM.Enabled = false;
            btnXoaKM.Enabled = false;
        }

        private void XoaTrangKhuyenMai()
        {
            txtMaKM.Clear();
            txtTenKM.Clear();
            cbLoaiKM.SelectedIndex = -1;
            txtGiaTriKM.Clear();
            dtpBatDauKM.Value = DateTime.Now;
            dtpKetThucKM.Value = DateTime.Now;
        }
        private ET_KhuyenMai LayKhuyenMaiTuForm()
        {
            decimal giaTri = 0;
            decimal.TryParse(txtGiaTriKM.Text.Trim(), out giaTri);

            int maKM = 0;
            int.TryParse(txtMaKM.Text.Trim(), out maKM);

            return new ET_KhuyenMai
            {
                MaKhuyenMai = maKM,
                TenKhuyenMai = txtTenKM.Text.Trim(),
                Loai = cbLoaiKM.Text.Trim(),
                GiaTri = giaTri,
                NgayBatDau = dtpBatDauKM.Value,
                NgayKetThuc = dtpKetThucKM.Value
            };
        }
        private void btnThemKM_Click(object sender, EventArgs e)
        {
            dangThemKM = true;
            dangSuaKM = false;

            XoaTrangKhuyenMai();
            MoNhapKhuyenMai();
            txtTenKM.Focus();
        }

        private void btnSuaKM_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKM.Text))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần sửa");
                return;
            }

            if (cbLoaiKM.Text.Trim() == "TangMon")
            {
                MessageBox.Show("Loại Tặng món chưa hỗ trợ trong bản demo.");
                return;
            }

            dangThemKM = false;
            dangSuaKM = true;

            MoNhapKhuyenMai();
        }

        private void btnXoaKM_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKM.Text))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần xóa");
                return;
            }

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc muốn xóa khuyến mãi này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (rs == DialogResult.No)
                return;

            int maKM = int.Parse(txtMaKM.Text);
            string thongBao;

            bool kq = bus.XoaKhuyenMai(maKM, out thongBao);

            MessageBox.Show(thongBao);

            if (kq)
            {
                LoadDanhSachKhuyenMai();
                XoaTrangKhuyenMai();
                KhoaNhapKhuyenMai();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            ET_KhuyenMai km = LayKhuyenMaiTuForm();
            string thongBao;
            bool kq = false;

            if (dangThemKM)
            {
                kq = bus.ThemKhuyenMai(km, out thongBao);
            }
            else if (dangSuaKM)
            {
                kq = bus.SuaKhuyenMai(km, out thongBao);
            }
            else
            {
                MessageBox.Show("Bạn chưa chọn thao tác thêm hoặc sửa");
                return;
            }

            MessageBox.Show(thongBao);

            if (kq)
            {
                LoadDanhSachKhuyenMai();
                LoadComboKhuyenMaiVoucher();

                XoaTrangKhuyenMai();
                KhoaNhapKhuyenMai();

                dangThemKM = false;
                dangSuaKM = false;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            XoaTrangKhuyenMai();
            KhoaNhapKhuyenMai();

            dangThemKM = false;
            dangSuaKM = false;
        }
        private void dgvKhuyenMai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            ET_KhuyenMai km = dgvKhuyenMai.Rows[e.RowIndex].DataBoundItem as ET_KhuyenMai;

            if (km == null)
                return;

            txtMaKM.Text = km.MaKhuyenMai.ToString();
            txtTenKM.Text = km.TenKhuyenMai;
            cbLoaiKM.Text = km.Loai;
            txtGiaTriKM.Text = km.GiaTri.ToString("0");
            dtpBatDauKM.Value = km.NgayBatDau;
            dtpKetThucKM.Value = km.NgayKetThuc;
        }
        private void btnTimKiemKM_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiemKM.Text.Trim();
            string loai = NormalizeFilterText(cbLocLoaiKM.Text);

            DateTime? tuNgay = null;
            DateTime? denNgay = null;

            if (dtpTuNgayKM.Checked)
                tuNgay = dtpTuNgayKM.Value;

            if (dtpDenNgayKM.Checked)
                denNgay = dtpDenNgayKM.Value;

            dgvKhuyenMai.DataSource = null;
            dgvKhuyenMai.DataSource = bus.TimKiemKhuyenMai(tuKhoa, loai, tuNgay, denNgay);
            FormatKhuyenMaiGrid();
        }

        private void btnLamMoiKM_Click(object sender, EventArgs e)
        {
            txtTimKiemKM.Clear();
            cbLocLoaiKM.SelectedIndex = 0;
            dtpTuNgayKM.Checked = false;
            dtpDenNgayKM.Checked = false;

            LoadDanhSachKhuyenMai();
        }
        //---------------------------------------------------
        //VOUCHER
        //---------------------------------------------------
        private void KhoiTaoVoucher()
        {
            try
            {
                txtMaVoucher.ReadOnly = true;
                txtSoLanDaDung.Text = "0";

                dgvVoucher.AutoGenerateColumns = true;
                dgvVoucher.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvVoucher.MultiSelect = false;
                dgvVoucher.ReadOnly = true;
                dgvVoucher.AllowUserToAddRows = false;
                dgvVoucher.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                LoadComboKhuyenMaiVoucher();
                LoadDanhSachVoucher();
                KhoaNhapVoucher();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi KhoiTaoVoucher");
            }
        }

        private void LoadComboKhuyenMaiVoucher()
        {
            try
            {
                var ds = bus.LayKhuyenMaiChoCombo();

                cboKhuyenMaiVoucher.DataSource = null;
                ds.Insert(0, new ET_KhuyenMai
                {
                    MaKhuyenMai = 0,
                    TenKhuyenMai = "Chọn khuyến mãi giảm tổng đơn"
                });

                cboKhuyenMaiVoucher.DisplayMember = "TenKhuyenMai";
                cboKhuyenMaiVoucher.ValueMember = "MaKhuyenMai";
                cboKhuyenMaiVoucher.DataSource = ds;
                cboKhuyenMaiVoucher.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi LoadComboKhuyenMaiVoucher");
            }
        }

        private void LoadDanhSachVoucher()
        {
            dgvVoucher.DataSource = null;
            dgvVoucher.DataSource = bus.LayDanhSachVoucher();
            FormatVoucherGrid();
        }

        private void FormatVoucherGrid()
        {
            SetGridColumn(dgvVoucher, "MaVoucher", "Mã", 60);
            SetGridColumn(dgvVoucher, "Code", "Code", 120);
            SetGridColumn(dgvVoucher, "TenKhuyenMai", "Khuyến mãi", 180);
            SetGridColumn(dgvVoucher, "TenKhachHang", "Khách hàng", 150);
            SetGridColumn(dgvVoucher, "DienThoaiKhachHang", "SĐT", 100);
            SetGridColumn(dgvVoucher, "SoLanDungToiDa", "Tối đa", 80);
            SetGridColumn(dgvVoucher, "SoLanDaDung", "Đã dùng", 90);
            SetGridColumn(dgvVoucher, "NgayHetHan", "Ngày hết hạn", 120);
            SetGridColumn(dgvVoucher, "TrangThai", "Trạng thái", 110);
            HideGridColumns(dgvVoucher, "MaKhuyenMai", "MaKhachHang", "HopLe");
            FillGridColumns(dgvVoucher);
        }

        private void FormatLichSuVoucherGrid()
        {
            SetGridColumn(dgvLichSuVoucher, "MaLichSu", "Mã LS", 70);
            SetGridColumn(dgvLichSuVoucher, "MaVoucher", "Mã voucher", 90);
            SetGridColumn(dgvLichSuVoucher, "CodeVoucher", "Code voucher", 130);
            SetGridColumn(dgvLichSuVoucher, "TenKhuyenMai", "Tên khuyến mãi", 190);
            SetGridColumn(dgvLichSuVoucher, "MaDonHang", "Mã đơn hàng", 100);
            SetGridColumn(dgvLichSuVoucher, "ThoiGian", "Thời gian", 135);
            FillGridColumns(dgvLichSuVoucher);
        }

        private void SetGridColumn(DataGridView grid, string columnName, string headerText, int width)
        {
            if (grid.Columns[columnName] == null)
                return;

            grid.Columns[columnName].HeaderText = headerText;
            grid.Columns[columnName].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[columnName].Width = width;
            grid.Columns[columnName].FillWeight = Math.Max(70, width);
        }

        private void HideGridColumns(DataGridView grid, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (grid.Columns[columnName] != null)
                    grid.Columns[columnName].Visible = false;
            }
        }

        private void FormatKhuyenMaiGrid()
        {
            if (dgvKhuyenMai.Columns["MaKhuyenMai"] != null)
                dgvKhuyenMai.Columns["MaKhuyenMai"].HeaderText = "Mã KM";
            if (dgvKhuyenMai.Columns["TenKhuyenMai"] != null)
                dgvKhuyenMai.Columns["TenKhuyenMai"].HeaderText = "Tên khuyến mãi";
            if (dgvKhuyenMai.Columns["Loai"] != null)
                dgvKhuyenMai.Columns["Loai"].HeaderText = "Loại";
            if (dgvKhuyenMai.Columns["GiaTri"] != null)
                dgvKhuyenMai.Columns["GiaTri"].HeaderText = "Giá trị";
            if (dgvKhuyenMai.Columns["NgayBatDau"] != null)
                dgvKhuyenMai.Columns["NgayBatDau"].HeaderText = "Ngày bắt đầu";
            if (dgvKhuyenMai.Columns["NgayKetThuc"] != null)
                dgvKhuyenMai.Columns["NgayKetThuc"].HeaderText = "Ngày kết thúc";
            if (dgvKhuyenMai.Columns["ConHieuLuc"] != null)
                dgvKhuyenMai.Columns["ConHieuLuc"].Visible = false;
            if (dgvKhuyenMai.Columns["TrangThai"] != null)
                dgvKhuyenMai.Columns["TrangThai"].HeaderText = "Trạng thái";

            FillGridColumns(dgvKhuyenMai);
        }

        private void FillGridColumns(DataGridView grid)
        {
            if (grid == null)
                return;

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible)
                    continue;

                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                if (column.FillWeight <= 0)
                    column.FillWeight = Math.Max(70, column.Width);
                column.MinimumWidth = Math.Min(160, Math.Max(60, column.Width / 2));
            }
        }

        private void KhoaNhapVoucher()
        {
            txtCodeVoucher.Enabled = false;
            cboKhuyenMaiVoucher.Enabled = false;
            txtSDTKhachHang.Enabled = false;
            btnTimKhachHang.Enabled = false;
            txtSoLanToiDa.Enabled = false;
            txtSoLanDaDung.Enabled = false;
            txtSoLuongPhatSinh.Enabled = false;
            dtpNgayHetHan.Enabled = false;

            btnLuuVoucher.Enabled = false;
            btnHuyVoucher.Enabled = false;

            btnThemVoucher.Enabled = true;
            btnSuaVoucher.Enabled = true;
            btnXoaVoucher.Enabled = true;
        }

        private void MoNhapVoucher()
        {
            txtCodeVoucher.Enabled = true;
            cboKhuyenMaiVoucher.Enabled = true;
            txtSDTKhachHang.Enabled = true;
            btnTimKhachHang.Enabled = true;
            txtSoLanToiDa.Enabled = true;
            txtSoLanDaDung.Enabled = true;
            txtSoLuongPhatSinh.Enabled = true;
            dtpNgayHetHan.Enabled = true;

            btnLuuVoucher.Enabled = true;
            btnHuyVoucher.Enabled = true;

            btnThemVoucher.Enabled = false;
            btnSuaVoucher.Enabled = false;
            btnXoaVoucher.Enabled = false;
        }

        private void XoaTrangVoucher()
        {
            txtMaVoucher.Clear();
            txtCodeVoucher.Clear();
            cboKhuyenMaiVoucher.SelectedIndex = -1;
            txtSDTKhachHang.Clear();
            lblKhachHangTimThay.Text = "";
            txtSoLanToiDa.Text = "1";
            txtSoLanDaDung.Text = "0";
            txtSoLuongPhatSinh.Text = "1";
            dtpNgayHetHan.Value = DateTime.Now;

            maKhachHangVoucher = null;
        }
        private ET_Voucher LayVoucherTuForm()
        {
            int maVoucher = 0;
            int.TryParse(txtMaVoucher.Text.Trim(), out maVoucher);

            int maKM = 0;
            if (cboKhuyenMaiVoucher.SelectedValue != null)
                int.TryParse(cboKhuyenMaiVoucher.SelectedValue.ToString(), out maKM);

            int soLanToiDa = 0;
            int.TryParse(txtSoLanToiDa.Text.Trim(), out soLanToiDa);

            int soLanDaDung = 0;
            int.TryParse(txtSoLanDaDung.Text.Trim(), out soLanDaDung);

            return new ET_Voucher
            {
                MaVoucher = maVoucher,
                Code = txtCodeVoucher.Text.Trim(),
                MaKhuyenMai = maKM,
                MaKhachHang = maKhachHangVoucher,
                SoLanDungToiDa = soLanToiDa,
                SoLanDaDung = soLanDaDung,
                NgayHetHan = dtpNgayHetHan.Value
            };
        }
        private void btnThemVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                dangThemVoucher = true;
                dangSuaVoucher = false;

                XoaTrangVoucher();
                MoNhapVoucher();

                txtCodeVoucher.Text = bus.SinhCodeVoucher();
                txtCodeVoucher.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSuaVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaVoucher.Text))
                {
                    MessageBox.Show("Vui lòng chọn voucher cần sửa");
                    return;
                }

                dangThemVoucher = false;
                dangSuaVoucher = true;

                MoNhapVoucher();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnXoaVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaVoucher.Text))
                {
                    MessageBox.Show("Vui lòng chọn voucher cần xóa");
                    return;
                }

                DialogResult rs = MessageBox.Show(
                    "Bạn có chắc muốn xóa voucher này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (rs == DialogResult.No)
                    return;

                int maVoucher = int.Parse(txtMaVoucher.Text);
                string thongBao;

                bool kq = bus.XoaVoucher(maVoucher, out thongBao);

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachVoucher();
                    XoaTrangVoucher();
                    KhoaNhapVoucher();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnLuuVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                string thongBao;
                bool kq = false;

                if (dangThemVoucher)
                {
                    int soLuong = 1;
                    int.TryParse(txtSoLuongPhatSinh.Text.Trim(), out soLuong);

                    if (soLuong <= 0)
                        soLuong = 1;

                    for (int i = 0; i < soLuong; i++)
                    {
                        ET_Voucher v = LayVoucherTuForm();

                        if (soLuong > 1)
                            v.Code = bus.SinhCodeVoucher();

                        kq = bus.ThemVoucher(v, out thongBao);

                        if (!kq)
                        {
                            MessageBox.Show(thongBao);
                            return;
                        }
                    }

                    MessageBox.Show("Thêm voucher thành công");
                }
                else if (dangSuaVoucher)
                {
                    ET_Voucher v = LayVoucherTuForm();
                    kq = bus.SuaVoucher(v, out thongBao);
                    MessageBox.Show(thongBao);
                }
                else
                {
                    MessageBox.Show("Bạn chưa chọn thao tác thêm hoặc sửa");
                    return;
                }

                if (kq)
                {
                    LoadDanhSachVoucher();
                    XoaTrangVoucher();
                    KhoaNhapVoucher();

                    dangThemVoucher = false;
                    dangSuaVoucher = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnHuyVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                XoaTrangVoucher();
                KhoaNhapVoucher();

                dangThemVoucher = false;
                dangSuaVoucher = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnTimKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                string sdt = txtSDTKhachHang.Text.Trim();

                ET_KhachHangShort kh = bus.TimKhachHangTheoSDT(sdt);

                if (kh == null)
                {
                    maKhachHangVoucher = null;
                    lblKhachHangTimThay.Text = "Không tìm thấy khách hàng";
                    return;
                }

                maKhachHangVoucher = kh.MaKhachHang;
                lblKhachHangTimThay.Text = kh.TenKhachHang + " - " + kh.DienThoai;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dgvVoucher_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                ET_Voucher v = dgvVoucher.Rows[e.RowIndex].DataBoundItem as ET_Voucher;

                if (v == null)
                    return;

                txtMaVoucher.Text = v.MaVoucher.ToString();
                txtCodeVoucher.Text = v.Code;
                cboKhuyenMaiVoucher.SelectedValue = v.MaKhuyenMai;

                maKhachHangVoucher = v.MaKhachHang;
                txtSDTKhachHang.Text = v.DienThoaiKhachHang;
                lblKhachHangTimThay.Text = v.TenKhachHang;

                txtSoLanToiDa.Text = v.SoLanDungToiDa.ToString();
                txtSoLanDaDung.Text = v.SoLanDaDung.ToString();
                dtpNgayHetHan.Value = v.NgayHetHan;
                txtSoLuongPhatSinh.Text = "1";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnTimVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                dgvVoucher.DataSource = null;
                dgvVoucher.DataSource = bus.TimKiemVoucher(txtTimKiemVoucher.Text.Trim());
                FormatVoucherGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnLamMoiVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                txtTimKiemVoucher.Clear();
                LoadDanhSachVoucher();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        //---------------------------------------------------
        //LỊCH SỬ
        //---------------------------------------------------
        private void KhoiTaoLichSuVoucher()
        {
            try
            {
                dgvLichSuVoucher.AutoGenerateColumns = true;
                dgvLichSuVoucher.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvLichSuVoucher.MultiSelect = false;
                dgvLichSuVoucher.ReadOnly = true;
                dgvLichSuVoucher.AllowUserToAddRows = false;
                dgvLichSuVoucher.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                LoadDanhSachLichSuVoucher();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi KhoiTaoLichSuVoucher");
            }
        }

        private void LoadDanhSachLichSuVoucher()
        {
            try
            {
                dgvLichSuVoucher.DataSource = null;
                dgvLichSuVoucher.DataSource = bus.LayDanhSachLichSuVoucher();

                FormatLichSuVoucherGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi LoadDanhSachLichSuVoucher");
            }
        }
        private void btnTimLichSu_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiemLichSu.Text.Trim();

                dgvLichSuVoucher.DataSource = null;
                dgvLichSuVoucher.DataSource = bus.TimKiemLichSuVoucher(tuKhoa);
                FormatLichSuVoucherGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi tìm lịch sử voucher");
            }
        }

        private void btnLamMoiLichSu_Click(object sender, EventArgs e)
        {
            try
            {
                txtTimKiemLichSu.Clear();
                LoadDanhSachLichSuVoucher();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi làm mới lịch sử voucher");
            }
        }

        private void ConfigureResponsiveLayout()
        {
            AutoScroll = false;
            tabMain.SizeChanged += (sender, e) => ApplyResponsiveLayout();
            tabKhuyenMai.SizeChanged += (sender, e) => ApplyResponsiveLayout();
            tabVoucher.SizeChanged += (sender, e) => ApplyResponsiveLayout();
            tabLichSuVoucher.SizeChanged += (sender, e) => ApplyResponsiveLayout();
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            LayoutKhuyenMaiTab();
            LayoutVoucherTab();
            LayoutLichSuVoucherTab();
        }

        private void LayoutKhuyenMaiTab()
        {
            int pad = 8;
            int rightWidth = 360;
            int filterHeight = 126;
            int buttonHeight = 92;
            int leftWidth = Math.Max(320, tabKhuyenMai.ClientSize.Width - rightWidth - pad * 3);
            int contentHeight = Math.Max(260, tabKhuyenMai.ClientSize.Height - pad * 2);

            panel8.SetBounds(pad, pad, leftWidth, filterHeight);
            panel1.SetBounds(pad, pad + filterHeight + pad, leftWidth, Math.Max(180, contentHeight - filterHeight - pad));
            panel2.SetBounds(pad * 2 + leftWidth, pad, rightWidth, Math.Max(300, contentHeight - buttonHeight - pad));
            panel7.SetBounds(pad * 2 + leftWidth, pad + contentHeight - buttonHeight, rightWidth, buttonHeight);

            dgvKhuyenMai.Dock = DockStyle.Fill;
            LayoutKhuyenMaiFilters(leftWidth);
            LayoutActionPanel(panel7, btnThemKM, btnSuaKM, btnXoaKM, btnHuy, btnLuu);
            ResizeFormInputs(panel2);
        }

        private void LayoutKhuyenMaiFilters(int width)
        {
            int buttonWidth = 104;
            int dateWidth = 210;
            int inputWidth = Math.Max(320, Math.Min(420, width - buttonWidth * 2 - dateWidth - 48));
            int dateX = inputWidth + 28;
            txtTimKiemKM.SetBounds(6, 8, inputWidth, 28);
            cbLocLoaiKM.SetBounds(6, 48, inputWidth, 28);
            label17.Visible = false;
            label18.Visible = false;
            dtpTuNgayKM.SetBounds(dateX, 8, dateWidth, 28);
            dtpDenNgayKM.SetBounds(dateX, 48, dateWidth, 28);
            btnTimKiemKM.SetBounds(width - buttonWidth * 2 - 14, 24, buttonWidth, 36);
            btnLamMoiKM.SetBounds(width - buttonWidth - 6, 24, buttonWidth, 36);
        }

        private void LayoutVoucherTab()
        {
            int pad = 8;
            int rightWidth = 360;
            int filterHeight = 86;
            int buttonHeight = 92;
            int leftWidth = Math.Max(320, tabVoucher.ClientSize.Width - rightWidth - pad * 3);
            int contentHeight = Math.Max(260, tabVoucher.ClientSize.Height - pad * 2);

            panel6.SetBounds(pad, pad, leftWidth, filterHeight);
            panel3.SetBounds(pad, pad + filterHeight + pad, leftWidth, Math.Max(180, contentHeight - filterHeight - pad));
            panel4.SetBounds(pad * 2 + leftWidth, pad, rightWidth, Math.Max(300, contentHeight - buttonHeight - pad));
            panel5.SetBounds(pad * 2 + leftWidth, pad + contentHeight - buttonHeight, rightWidth, buttonHeight);

            dgvVoucher.Dock = DockStyle.Fill;
            LayoutVoucherFilters(leftWidth);
            LayoutActionPanel(panel5, btnThemVoucher, btnSuaVoucher, btnXoaVoucher, btnHuyVoucher, btnLuuVoucher);
            LayoutVoucherInfoPanel();
        }

        private void LayoutVoucherFilters(int width)
        {
            int buttonWidth = 190;
            int refreshWidth = 112;
            int inputWidth = Math.Max(260, Math.Min(430, width - buttonWidth - refreshWidth - 42));
            txtTimKiemVoucher.SetBounds(6, 8, inputWidth, 28);
            btnTimVoucher.SetBounds(inputWidth + 14, 6, buttonWidth, 36);
            btnLamMoiVoucher.SetBounds(width - refreshWidth - 6, 6, refreshWidth, 36);

            txtSDTKhachHang.SetBounds(6, 52, inputWidth, 28);
            btnTimKhachHang.SetBounds(inputWidth + 14, 50, buttonWidth, 36);

            lblKhachHangTimThay.SetBounds(6, 92, Math.Max(260, width - 12), 24);
            lblKhachHangTimThay.AutoEllipsis = true;
        }

        private void LayoutLichSuVoucherTab()
        {
            int pad = 8;
            int buttonWidth = 104;
            int topHeight = 44;
            int width = tabLichSuVoucher.ClientSize.Width - pad * 2;
            txtTimKiemLichSu.SetBounds(pad, pad, Math.Max(240, width - buttonWidth * 2 - 14), 28);
            btnTimLichSu.SetBounds(tabLichSuVoucher.ClientSize.Width - buttonWidth * 2 - pad - 6, pad, buttonWidth, 36);
            btnLamMoiLichSu.SetBounds(tabLichSuVoucher.ClientSize.Width - buttonWidth - pad, pad, buttonWidth, 36);
            dgvLichSuVoucher.SetBounds(pad, pad + topHeight, width, Math.Max(180, tabLichSuVoucher.ClientSize.Height - topHeight - pad * 2));
            dgvLichSuVoucher.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void LayoutActionPanel(Panel panel, Button add, Button edit, Button delete, Button cancel, Button save)
        {
            int smallWidth = Math.Max(92, Math.Min(110, (panel.Width - 24) / 3));
            int largeWidth = Math.Max(150, Math.Min(170, (panel.Width - 16) / 2));
            int top = 4;
            add.SetBounds(4, top, smallWidth, 36);
            edit.SetBounds((panel.Width - smallWidth) / 2, top, smallWidth, 36);
            delete.SetBounds(panel.Width - smallWidth - 4, top, smallWidth, 36);
            cancel.SetBounds(4, 48, largeWidth, 36);
            save.SetBounds(panel.Width - largeWidth - 4, 48, largeWidth, 36);
        }

        private void ResizeFormInputs(Control parent)
        {
            int width = Math.Max(120, parent.ClientSize.Width - 12);
            foreach (Control control in parent.Controls)
            {
                TextBox textBox = control as TextBox;
                ComboBox comboBox = control as ComboBox;
                DateTimePicker picker = control as DateTimePicker;
                if (textBox != null)
                    textBox.Width = width;
                else if (comboBox != null)
                    comboBox.Width = width;
                else if (picker != null && picker.Left < 20)
                    picker.Width = width;
            }
        }

        private void LayoutVoucherInfoPanel()
        {
            int left = 12;
            int width = Math.Max(120, panel4.ClientSize.Width - left * 2);
            int top = 10;
            int labelHeight = 20;
            int inputHeight = 28;
            int gap = 12;

            label14.AutoSize = false;
            label14.TextAlign = ContentAlignment.MiddleCenter;
            label14.SetBounds(left, top, width, 28);

            top += 48;
            LayoutVoucherField(label13, txtCodeVoucher, left, top, width, labelHeight, inputHeight);
            top += labelHeight + inputHeight + gap;

            LayoutVoucherField(label12, txtMaVoucher, left, top, width, labelHeight, inputHeight);
            top += labelHeight + inputHeight + gap;

            LayoutVoucherField(label11, cboKhuyenMaiVoucher, left, top, width, labelHeight, inputHeight);
            top += labelHeight + inputHeight + gap;

            LayoutVoucherField(label10, txtSoLuongPhatSinh, left, top, width, labelHeight, inputHeight);
            top += labelHeight + inputHeight + 18;

            label8.AutoSize = false;
            label8.TextAlign = ContentAlignment.MiddleCenter;
            label8.SetBounds(left, top, width, 26);

            top += 38;
            LayoutVoucherField(label9, txtSoLanToiDa, left, top, width, labelHeight, inputHeight);
            top += labelHeight + inputHeight + gap;

            LayoutVoucherField(label15, txtSoLanDaDung, left, top, width, labelHeight, inputHeight);
            top += labelHeight + inputHeight + gap;

            LayoutVoucherField(label16, dtpNgayHetHan, left, top, width, labelHeight, inputHeight);
        }

        private static void LayoutVoucherField(Label label, Control input, int left, int top, int width, int labelHeight, int inputHeight)
        {
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.BottomLeft;
            label.SetBounds(left, top, width, labelHeight);
            input.SetBounds(left, top + labelHeight + 4, width, inputHeight);
        }

        private void ApplySearchHints()
        {
            JollibeeTheme.SetHint(txtTimKiemKM, "Nhập tên khuyến mãi hoặc loại khuyến mãi");
            JollibeeTheme.SetHint(cbLocLoaiKM, "Tất cả loại khuyến mãi");
            JollibeeTheme.SetHint(txtTimKiemVoucher, "Nhập mã voucher, khách hàng, SĐT hoặc khuyến mãi");
            JollibeeTheme.SetHint(txtSDTKhachHang, "Nhập SĐT khách hàng");
            JollibeeTheme.SetHint(txtTimKiemLichSu, "Nhập mã voucher, khách hàng, đơn hàng hoặc ngày dùng");
        }

        private void ApplyBusinessDefinitionText()
        {
            tabKhuyenMai.Text = "Khuyến mãi giảm tổng đơn";
            tabVoucher.Text = "Voucher giảm tổng đơn từ khuyến mãi";
            label1.Text = "THÊM KHUYẾN MÃI GIẢM TỔNG ĐƠN";
            label4.Text = "Loại giảm";
            label11.Text = "Khuyến mãi nguồn";
            label14.Text = "THÔNG TIN VOUCHER GIẢM TỔNG ĐƠN";

            var note = "Loại tặng món chưa dùng trong phiên bản demo này.";
            var toolTip = new ToolTip();
            toolTip.SetToolTip(cbLoaiKM, note);
            toolTip.SetToolTip(cbLocLoaiKM, note);
            toolTip.SetToolTip(cboKhuyenMaiVoucher, "Voucher chỉ phát hành từ khuyến mãi PhanTram hoặc SoTien còn hiệu lực.");
        }

        private static string NormalizeFilterText(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase)
                ? "Tất cả"
                : value;
        }

    }
}
