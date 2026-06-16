using System;
using System.Linq;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{    
    public partial class frmQuanLyNhanVien : UserControl
    {
        BUS_QuanLyNhanVien bus = new BUS_QuanLyNhanVien();

        bool dangThemNhanVien = false;
        bool dangSuaNhanVien = false;

        bool dangTaoTaiKhoan = false;
        bool dangSuaTaiKhoan = false;
        bool dangDatLaiMatKhau = false;
        public frmQuanLyNhanVien()
        {
            InitializeComponent();
            AutoScroll = true;
            AutoScrollMinSize = new System.Drawing.Size(tabNhanVien.Width + 20, tabNhanVien.Height + 20);
            JollibeeTheme.Apply(this);
            ConfigureSearchFilters();
        }

        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            try
            {
                KhoiTaoNhanVien();
                LoadDanhSachNhanVien();
                KhoaNhapNhanVien();

                KhoiTaoTaiKhoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load form");
            }
        }
        //==================== KHỞI TẠO TAB NHÂN VIÊN ====================
        private void KhoiTaoNhanVien()
        {
            try
            {
                txtMaNhanVien.ReadOnly = true;

                cboTrangThaiNhanVien.Items.Clear();
                cboTrangThaiNhanVien.Items.Add("Hoạt động");
                cboTrangThaiNhanVien.Items.Add("Ngưng hoạt động");
                cboTrangThaiNhanVien.SelectedIndex = 0;

                cboLocTrangThaiNhanVien.Items.Clear();
                cboLocTrangThaiNhanVien.Items.Add("Tất cả trạng thái");
                cboLocTrangThaiNhanVien.Items.Add("Hoạt động");
                cboLocTrangThaiNhanVien.Items.Add("Ngưng hoạt động");
                cboLocTrangThaiNhanVien.SelectedIndex = 0;

                dgvNhanVien.AutoGenerateColumns = true;
                dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvNhanVien.MultiSelect = false;
                dgvNhanVien.ReadOnly = true;
                dgvNhanVien.AllowUserToAddRows = false;
                dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                LoadComboNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi khởi tạo nhân viên");
            }
        }
        private void LoadComboNhanVien()
        {
            try
            {
                var dsVaiTro = bus.LayComboVaiTro();
                var dsChiNhanh = bus.LayComboChiNhanh();

                cboVaiTroNhanVien.DataSource = null;
                cboVaiTroNhanVien.DisplayMember = "TenVaiTro";
                cboVaiTroNhanVien.ValueMember = "MaVaiTro";
                cboVaiTroNhanVien.DataSource = dsVaiTro.ToList();
                cboVaiTroNhanVien.SelectedIndex = -1;

                cboLocVaiTroNhanVien.DataSource = null;
                cboLocVaiTroNhanVien.DisplayMember = "TenVaiTro";
                cboLocVaiTroNhanVien.ValueMember = "MaVaiTro";
                cboLocVaiTroNhanVien.DataSource = dsVaiTro.ToList();
                cboLocVaiTroNhanVien.SelectedIndex = -1;

                cboChiNhanhNhanVien.DataSource = null;
                cboChiNhanhNhanVien.DisplayMember = "TenChiNhanh";
                cboChiNhanhNhanVien.ValueMember = "MaChiNhanh";
                cboChiNhanhNhanVien.DataSource = dsChiNhanh.ToList();
                cboChiNhanhNhanVien.SelectedIndex = -1;

                cboLocChiNhanhNhanVien.DataSource = null;
                cboLocChiNhanhNhanVien.DisplayMember = "TenChiNhanh";
                cboLocChiNhanhNhanVien.ValueMember = "MaChiNhanh";
                cboLocChiNhanhNhanVien.DataSource = dsChiNhanh.ToList();
                cboLocChiNhanhNhanVien.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load combo nhân viên");
            }
        }
        private void LoadDanhSachNhanVien()
        {
            try
            {
                dgvNhanVien.DataSource = null;
                dgvNhanVien.DataSource = bus.LayDanhSachNhanVien();

                if (dgvNhanVien.Columns["MaNhanVien"] != null)
                    dgvNhanVien.Columns["MaNhanVien"].HeaderText = "Mã NV";

                if (dgvNhanVien.Columns["TenNhanVien"] != null)
                    dgvNhanVien.Columns["TenNhanVien"].HeaderText = "Tên nhân viên";

                if (dgvNhanVien.Columns["DienThoai"] != null)
                    dgvNhanVien.Columns["DienThoai"].HeaderText = "Điện thoại";

                if (dgvNhanVien.Columns["Email"] != null)
                    dgvNhanVien.Columns["Email"].HeaderText = "Email";

                if (dgvNhanVien.Columns["MaVaiTro"] != null)
                    dgvNhanVien.Columns["MaVaiTro"].Visible = false;

                if (dgvNhanVien.Columns["TenVaiTro"] != null)
                    dgvNhanVien.Columns["TenVaiTro"].HeaderText = "Vai trò";

                if (dgvNhanVien.Columns["Luong"] != null)
                    dgvNhanVien.Columns["Luong"].HeaderText = "Lương";

                if (dgvNhanVien.Columns["NgayVaoLam"] != null)
                    dgvNhanVien.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";

                if (dgvNhanVien.Columns["TrangThai"] != null)
                    dgvNhanVien.Columns["TrangThai"].Visible = false;

                if (dgvNhanVien.Columns["TrangThaiText"] != null)
                    dgvNhanVien.Columns["TrangThaiText"].HeaderText = "Trạng thái";

                if (dgvNhanVien.Columns["MaChiNhanh"] != null)
                    dgvNhanVien.Columns["MaChiNhanh"].Visible = false;

                if (dgvNhanVien.Columns["TenChiNhanh"] != null)
                    dgvNhanVien.Columns["TenChiNhanh"].HeaderText = "Chi nhánh";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load danh sách nhân viên");
            }
        }
        private void KhoaNhapNhanVien()
        {
            txtTenNhanVien.Enabled = false;
            txtDienThoaiNhanVien.Enabled = false;
            txtEmailNhanVien.Enabled = false;
            cboVaiTroNhanVien.Enabled = false;
            txtLuongNhanVien.Enabled = false;
            dtpNgayVaoLam.Enabled = false;
            cboTrangThaiNhanVien.Enabled = false;
            cboChiNhanhNhanVien.Enabled = false;

            btnLuuNhanVien.Enabled = false;
            btnHuyNhanVien.Enabled = false;

            btnThemNhanVien.Enabled = true;
            btnSuaNhanVien.Enabled = true;
            btnXoaNhanVien.Enabled = true;
        }

        private void MoNhapNhanVien()
        {
            txtTenNhanVien.Enabled = true;
            txtDienThoaiNhanVien.Enabled = true;
            txtEmailNhanVien.Enabled = true;
            cboVaiTroNhanVien.Enabled = true;
            txtLuongNhanVien.Enabled = true;
            dtpNgayVaoLam.Enabled = true;
            cboTrangThaiNhanVien.Enabled = true;
            cboChiNhanhNhanVien.Enabled = true;

            btnLuuNhanVien.Enabled = true;
            btnHuyNhanVien.Enabled = true;

            btnThemNhanVien.Enabled = false;
            btnSuaNhanVien.Enabled = false;
            btnXoaNhanVien.Enabled = false;
        }

        private void XoaTrangNhanVien()
        {
            txtMaNhanVien.Clear();
            txtTenNhanVien.Clear();
            txtDienThoaiNhanVien.Clear();
            txtEmailNhanVien.Clear();
            cboVaiTroNhanVien.SelectedIndex = -1;
            txtLuongNhanVien.Text = "0";
            dtpNgayVaoLam.Value = DateTime.Now;
            cboTrangThaiNhanVien.SelectedIndex = 0;
            cboChiNhanhNhanVien.SelectedIndex = -1;
        }
        private ET_NhanVienAdmin LayNhanVienTuForm()
        {
            int maNV = 0;
            int.TryParse(txtMaNhanVien.Text.Trim(), out maNV);

            int maVaiTro = 0;
            if (cboVaiTroNhanVien.SelectedValue != null)
                int.TryParse(cboVaiTroNhanVien.SelectedValue.ToString(), out maVaiTro);

            int maChiNhanh = 0;
            if (cboChiNhanhNhanVien.SelectedValue != null)
                int.TryParse(cboChiNhanhNhanVien.SelectedValue.ToString(), out maChiNhanh);

            decimal luong = 0;
            decimal.TryParse(txtLuongNhanVien.Text.Trim(), out luong);

            return new ET_NhanVienAdmin
            {
                MaNhanVien = maNV,
                TenNhanVien = txtTenNhanVien.Text.Trim(),
                DienThoai = txtDienThoaiNhanVien.Text.Trim(),
                Email = txtEmailNhanVien.Text.Trim(),
                MaVaiTro = maVaiTro,
                Luong = luong,
                NgayVaoLam = dtpNgayVaoLam.Value,
                TrangThai = cboTrangThaiNhanVien.Text == "Hoạt động",
                MaChiNhanh = maChiNhanh
            };
        }
        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                dangThemNhanVien = true;
                dangSuaNhanVien = false;

                XoaTrangNhanVien();
                MoNhapNhanVien();
                txtTenNhanVien.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi thêm nhân viên");
            }
        }

        private void btnSuaNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa");
                    return;
                }

                dangThemNhanVien = false;
                dangSuaNhanVien = true;

                MoNhapNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi sửa nhân viên");
            }
        }

        private void btnXoaNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần ngưng hoạt động");
                    return;
                }

                DialogResult rs = MessageBox.Show(
                    "Bạn có chắc muốn ngưng hoạt động nhân viên này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs == DialogResult.No)
                    return;

                int maNV = int.Parse(txtMaNhanVien.Text);
                string thongBao;

                bool kq = bus.NgungHoatDongNhanVien(maNV, out thongBao);

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachNhanVien();
                    XoaTrangNhanVien();
                    KhoaNhapNhanVien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi ngưng hoạt động nhân viên");
            }
        }

        private void btnLuuNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                ET_NhanVienAdmin nv = LayNhanVienTuForm();

                string thongBao;
                bool kq = false;

                if (dangThemNhanVien)
                    kq = bus.ThemNhanVien(nv, out thongBao);
                else if (dangSuaNhanVien)
                    kq = bus.SuaNhanVien(nv, out thongBao);
                else
                {
                    MessageBox.Show("Bạn chưa chọn thao tác thêm hoặc sửa");
                    return;
                }

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachNhanVien();
                    XoaTrangNhanVien();
                    KhoaNhapNhanVien();

                    dangThemNhanVien = false;
                    dangSuaNhanVien = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi lưu nhân viên");
            }
        }

        private void btnHuyNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                XoaTrangNhanVien();
                KhoaNhapNhanVien();

                dangThemNhanVien = false;
                dangSuaNhanVien = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi hủy nhân viên");
            }
        }
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                ET_NhanVienAdmin nv = dgvNhanVien.Rows[e.RowIndex].DataBoundItem as ET_NhanVienAdmin;

                if (nv == null)
                    return;

                txtMaNhanVien.Text = nv.MaNhanVien.ToString();
                txtTenNhanVien.Text = nv.TenNhanVien;
                txtDienThoaiNhanVien.Text = nv.DienThoai;
                txtEmailNhanVien.Text = nv.Email;
                cboVaiTroNhanVien.SelectedValue = nv.MaVaiTro;
                txtLuongNhanVien.Text = nv.Luong.ToString("0");
                dtpNgayVaoLam.Value = nv.NgayVaoLam;
                cboTrangThaiNhanVien.Text = nv.TrangThai ? "Hoạt động" : "Ngưng hoạt động";
                cboChiNhanhNhanVien.SelectedValue = nv.MaChiNhanh;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi chọn nhân viên");
            }
        }
        private void btnTimKiemNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiemNhanVien.Text.Trim();

                int? maVaiTro = null;
                int? maChiNhanh = null;

                if (cboLocVaiTroNhanVien.SelectedValue != null)
                    maVaiTro = Convert.ToInt32(cboLocVaiTroNhanVien.SelectedValue);

                if (cboLocChiNhanhNhanVien.SelectedValue != null)
                    maChiNhanh = Convert.ToInt32(cboLocChiNhanhNhanVien.SelectedValue);

                string trangThai = NormalizeFilterText(cboLocTrangThaiNhanVien.Text);

                dgvNhanVien.DataSource = null;
                dgvNhanVien.DataSource = bus.TimKiemNhanVien(tuKhoa, maVaiTro, maChiNhanh, trangThai);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi tìm kiếm nhân viên");
            }
        }

        private void btnLamMoiNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                txtTimKiemNhanVien.Clear();
                cboLocVaiTroNhanVien.SelectedIndex = -1;
                cboLocChiNhanhNhanVien.SelectedIndex = -1;
                cboLocTrangThaiNhanVien.SelectedIndex = 0;

                LoadDanhSachNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi làm mới nhân viên");
            }
        }

        //============================= TAB TÀI KHOẢNG =============================
        private void KhoiTaoTaiKhoan()
        {
            try
            {
                txtTenDangNhap.Enabled = false;
                txtMatKhau.PasswordChar = '*';
                txtXacNhanMatKhau.PasswordChar = '*';

                dgvTaiKhoan.AutoGenerateColumns = true;
                dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvTaiKhoan.MultiSelect = false;
                dgvTaiKhoan.ReadOnly = true;
                dgvTaiKhoan.AllowUserToAddRows = false;
                dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                LoadComboTaiKhoan();
                LoadDanhSachTaiKhoan();
                KhoaNhapTaiKhoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi khởi tạo tài khoản");
            }
        }
        private void LoadComboTaiKhoan()
        {
            try
            {
                var dsNVChuaCoTK = bus.LayComboNhanVienChuaCoTaiKhoan();
                var dsVaiTro = bus.LayComboVaiTro();

                cboNhanVienTaiKhoan.DataSource = null;
                cboNhanVienTaiKhoan.DisplayMember = "TenNhanVien";
                cboNhanVienTaiKhoan.ValueMember = "MaNhanVien";
                cboNhanVienTaiKhoan.DataSource = dsNVChuaCoTK.ToList();
                cboNhanVienTaiKhoan.SelectedIndex = -1;

                cboVaiTroTaiKhoan.DataSource = null;
                cboVaiTroTaiKhoan.DisplayMember = "TenVaiTro";
                cboVaiTroTaiKhoan.ValueMember = "MaVaiTro";
                cboVaiTroTaiKhoan.DataSource = dsVaiTro.ToList();
                cboVaiTroTaiKhoan.SelectedIndex = -1;

                cboLocVaiTroTaiKhoan.DataSource = null;
                cboLocVaiTroTaiKhoan.DisplayMember = "TenVaiTro";
                cboLocVaiTroTaiKhoan.ValueMember = "MaVaiTro";
                cboLocVaiTroTaiKhoan.DataSource = dsVaiTro.ToList();
                cboLocVaiTroTaiKhoan.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load combo tài khoản");
            }
        }
        private void LoadDanhSachTaiKhoan()
        {
            try
            {
                dgvTaiKhoan.DataSource = null;
                dgvTaiKhoan.DataSource = bus.LayDanhSachTaiKhoan();

                if (dgvTaiKhoan.Columns["TenDangNhap"] != null)
                    dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";

                if (dgvTaiKhoan.Columns["MaNhanVien"] != null)
                    dgvTaiKhoan.Columns["MaNhanVien"].Visible = false;

                if (dgvTaiKhoan.Columns["TenNhanVien"] != null)
                    dgvTaiKhoan.Columns["TenNhanVien"].HeaderText = "Nhân viên";

                if (dgvTaiKhoan.Columns["MaVaiTro"] != null)
                    dgvTaiKhoan.Columns["MaVaiTro"].Visible = false;

                if (dgvTaiKhoan.Columns["TenVaiTro"] != null)
                    dgvTaiKhoan.Columns["TenVaiTro"].HeaderText = "Vai trò";

                if (dgvTaiKhoan.Columns["MaChiNhanh"] != null)
                    dgvTaiKhoan.Columns["MaChiNhanh"].Visible = false;

                if (dgvTaiKhoan.Columns["TenChiNhanh"] != null)
                    dgvTaiKhoan.Columns["TenChiNhanh"].HeaderText = "Chi nhánh";

                if (dgvTaiKhoan.Columns["TrangThaiNhanVien"] != null)
                    dgvTaiKhoan.Columns["TrangThaiNhanVien"].Visible = false;

                if (dgvTaiKhoan.Columns["TrangThaiNhanVienText"] != null)
                    dgvTaiKhoan.Columns["TrangThaiNhanVienText"].HeaderText = "Trạng thái NV";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load danh sách tài khoản");
            }
        }
        private void KhoaNhapTaiKhoan()
        {
            txtTenDangNhap.Enabled = false;
            txtMatKhau.Enabled = false;
            txtXacNhanMatKhau.Enabled = false;
            cboNhanVienTaiKhoan.Enabled = false;
            cboVaiTroTaiKhoan.Enabled = false;

            btnLuuTaiKhoan.Enabled = false;
            btnHuyTaiKhoan.Enabled = false;

            btnTaoTaiKhoan.Enabled = true;
            btnSuaTaiKhoan.Enabled = true;
            btnDatLaiMatKhau.Enabled = true;
            btnXoaTaiKhoan.Enabled = true;
        }

        private void MoNhapTaiKhoan()
        {
            txtTenDangNhap.Enabled = true;
            txtMatKhau.Enabled = true;
            txtXacNhanMatKhau.Enabled = true;
            cboNhanVienTaiKhoan.Enabled = true;
            cboVaiTroTaiKhoan.Enabled = true;

            btnLuuTaiKhoan.Enabled = true;
            btnHuyTaiKhoan.Enabled = true;

            btnTaoTaiKhoan.Enabled = false;
            btnSuaTaiKhoan.Enabled = false;
            btnDatLaiMatKhau.Enabled = false;
            btnXoaTaiKhoan.Enabled = false;
        }

        private void XoaTrangTaiKhoan()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtXacNhanMatKhau.Clear();

            LoadComboTaiKhoan();

            cboNhanVienTaiKhoan.SelectedIndex = -1;
            cboVaiTroTaiKhoan.SelectedIndex = -1;
        }
        private void btnTaoTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                dangTaoTaiKhoan = true;
                dangSuaTaiKhoan = false;
                dangDatLaiMatKhau = false;

                XoaTrangTaiKhoan();
                MoNhapTaiKhoan();

                txtTenDangNhap.Enabled = true;
                txtMatKhau.Enabled = true;
                txtXacNhanMatKhau.Enabled = true;
                cboNhanVienTaiKhoan.Enabled = true;
                cboVaiTroTaiKhoan.Enabled = true;

                txtTenDangNhap.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi tạo tài khoản");
            }
        }

        private void btnSuaTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Vui lòng chọn tài khoản cần sửa");
                    return;
                }

                dangTaoTaiKhoan = false;
                dangSuaTaiKhoan = true;
                dangDatLaiMatKhau = false;

                MoNhapTaiKhoan();

                txtTenDangNhap.Enabled = false;
                txtMatKhau.Enabled = false;
                txtXacNhanMatKhau.Enabled = false;
                cboNhanVienTaiKhoan.Enabled = false;
                cboVaiTroTaiKhoan.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi sửa tài khoản");
            }
        }

        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Vui lòng chọn tài khoản cần đặt lại mật khẩu");
                    return;
                }

                dangTaoTaiKhoan = false;
                dangSuaTaiKhoan = false;
                dangDatLaiMatKhau = true;

                MoNhapTaiKhoan();

                txtTenDangNhap.Enabled = false;
                cboNhanVienTaiKhoan.Enabled = false;
                cboVaiTroTaiKhoan.Enabled = false;
                txtMatKhau.Enabled = true;
                txtXacNhanMatKhau.Enabled = true;

                txtMatKhau.Clear();
                txtXacNhanMatKhau.Clear();
                txtMatKhau.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi đặt lại mật khẩu");
            }
        }

        private void btnXoaTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Vui lòng chọn tài khoản cần xóa");
                    return;
                }

                DialogResult rs = MessageBox.Show(
                    "Bạn có chắc muốn xóa tài khoản này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs == DialogResult.No)
                    return;

                string thongBao;
                bool kq = bus.XoaTaiKhoan(txtTenDangNhap.Text.Trim(), out thongBao);

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachTaiKhoan();
                    XoaTrangTaiKhoan();
                    KhoaNhapTaiKhoan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi xóa tài khoản");
            }
        }
        private void btnLuuTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                string thongBao;
                bool kq = false;

                string tenDangNhap = txtTenDangNhap.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string xacNhan = txtXacNhanMatKhau.Text.Trim();

                int maNhanVien = 0;
                if (cboNhanVienTaiKhoan.SelectedValue != null)
                    int.TryParse(cboNhanVienTaiKhoan.SelectedValue.ToString(), out maNhanVien);

                int maVaiTro = 0;
                if (cboVaiTroTaiKhoan.SelectedValue != null)
                    int.TryParse(cboVaiTroTaiKhoan.SelectedValue.ToString(), out maVaiTro);

                if (dangTaoTaiKhoan)
                {
                    kq = bus.TaoTaiKhoan(
                        tenDangNhap,
                        matKhau,
                        xacNhan,
                        maNhanVien,
                        maVaiTro,
                        out thongBao);
                }
                else if (dangSuaTaiKhoan)
                {
                    kq = bus.SuaTaiKhoan(
                        tenDangNhap,
                        maVaiTro,
                        out thongBao);
                }
                else if (dangDatLaiMatKhau)
                {
                    kq = bus.DatLaiMatKhau(
                        tenDangNhap,
                        matKhau,
                        xacNhan,
                        out thongBao);
                }
                else
                {
                    MessageBox.Show("Bạn chưa chọn thao tác");
                    return;
                }

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachTaiKhoan();
                    LoadComboTaiKhoan();
                    XoaTrangTaiKhoan();
                    KhoaNhapTaiKhoan();

                    dangTaoTaiKhoan = false;
                    dangSuaTaiKhoan = false;
                    dangDatLaiMatKhau = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi lưu tài khoản");
            }
        }

        private void btnHuyTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                XoaTrangTaiKhoan();
                KhoaNhapTaiKhoan();

                dangTaoTaiKhoan = false;
                dangSuaTaiKhoan = false;
                dangDatLaiMatKhau = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi hủy tài khoản");
            }
        }
        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                ET_TaiKhoanAdmin tk = dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem as ET_TaiKhoanAdmin;

                if (tk == null)
                    return;

                txtTenDangNhap.Text = tk.TenDangNhap;
                txtMatKhau.Clear();
                txtXacNhanMatKhau.Clear();

                cboVaiTroTaiKhoan.SelectedValue = tk.MaVaiTro;

                // Combo nhân viên chỉ load nhân viên chưa có tài khoản,
                // nên tài khoản đang chọn có thể không nằm trong combo.
                cboNhanVienTaiKhoan.Text = tk.TenNhanVien;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi chọn tài khoản");
            }
        }
        private void btnTimKiemTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiemTaiKhoan.Text.Trim();

                int? maVaiTro = null;
                if (cboLocVaiTroTaiKhoan.SelectedValue != null)
                    maVaiTro = Convert.ToInt32(cboLocVaiTroTaiKhoan.SelectedValue);

                dgvTaiKhoan.DataSource = null;
                dgvTaiKhoan.DataSource = bus.TimKiemTaiKhoan(tuKhoa, maVaiTro);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi tìm kiếm tài khoản");
            }
        }

        private void btnLamMoiTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                txtTimKiemTaiKhoan.Clear();
                cboLocVaiTroTaiKhoan.SelectedIndex = -1;

                LoadDanhSachTaiKhoan();
                LoadComboTaiKhoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi làm mới tài khoản");
            }
        }

        private void ConfigureSearchFilters()
        {
            HideSearchLabels(label1, label2, label3, label4);
            HideSearchLabels(label14, label15);

            JollibeeTheme.SetHint(txtTimKiemNhanVien, "Nhập tên, SĐT, email hoặc mã nhân viên");
            JollibeeTheme.SetHint(cboLocVaiTroNhanVien, "Tất cả vai trò");
            JollibeeTheme.SetHint(cboLocChiNhanhNhanVien, "Tất cả chi nhánh");
            JollibeeTheme.SetHint(cboLocTrangThaiNhanVien, "Tất cả trạng thái");
            JollibeeTheme.SetHint(txtTimKiemTaiKhoan, "Nhập tên đăng nhập hoặc nhân viên");
            JollibeeTheme.SetHint(cboLocVaiTroTaiKhoan, "Tất cả vai trò");

            int employeeTop = 38;
            txtTimKiemNhanVien.SetBounds(8, employeeTop, 240, 28);
            cboLocVaiTroNhanVien.SetBounds(258, employeeTop, 190, 28);
            cboLocChiNhanhNhanVien.SetBounds(458, employeeTop, 220, 28);
            cboLocTrangThaiNhanVien.SetBounds(688, employeeTop, 180, 28);
            btnTimKiemNhanVien.SetBounds(884, 30, 110, 38);
            btnLamMoiNhanVien.SetBounds(1002, 30, 110, 38);

            int accountTop = 46;
            txtTimKiemTaiKhoan.SetBounds(8, accountTop, 280, 28);
            cboLocVaiTroTaiKhoan.SetBounds(298, accountTop, 180, 28);
            btnTimKiemTaiKhoan.SetBounds(492, 38, 110, 38);
            btnLamMoiTaiKhoan.SetBounds(610, 38, 110, 38);
        }

        private static void HideSearchLabels(params Label[] labels)
        {
            foreach (Label label in labels)
            {
                if (label != null)
                    label.Visible = false;
            }
        }

        private static string NormalizeFilterText(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase)
                ? "Tất cả"
                : value;
        }
    }
}
