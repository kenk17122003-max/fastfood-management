using BUS_Jollibee;
using ET_Jollibee;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GUI_Jollibee
{
    public partial class frmQuanLyChiNhanh : UserControl
    {
        BUS_QuanLyChiNhanh bus = new BUS_QuanLyChiNhanh();

        bool dangThemChiNhanh = false;
        bool dangSuaChiNhanh = false;
        bool dangThemMatBang = false;
        bool dangSuaMatBang = false;
        public frmQuanLyChiNhanh()
        {
            InitializeComponent();
            AutoScroll = true;
            AutoScrollMinSize = new System.Drawing.Size(tabMain.Width + 20, tabMain.Height + 20);
            JollibeeTheme.Apply(this);
            ConfigureMatBangResponsiveLayout();
            ConfigureSearchHints();
        }
        private void frmQuanLyChiNhanh_Load(object sender, EventArgs e)
        {
            try
            {
                KhoiTaoChiNhanh();
                LoadDanhSachChiNhanh();
                KhoaNhapChiNhanh();

                KhoiTaoQuanLyChiNhanh();

                KhoiTaoMatBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load form");
            }
        }
        private void KhoiTaoChiNhanh()
        {
            try
            {
                txtMaChiNhanh.ReadOnly = true;
                dtpNgayTaoChiNhanh.Enabled = false;

                cboLoaiMatBangChiNhanh.Items.Clear();
                cboLoaiMatBangChiNhanh.Items.Add("TTTM");
                cboLoaiMatBangChiNhanh.Items.Add("MatBangDan");

                cboTrangThaiChiNhanh.Items.Clear();
                cboTrangThaiChiNhanh.Items.Add("Hoạt động");
                cboTrangThaiChiNhanh.Items.Add("Ngưng hoạt động");

                cboLocLoaiMatBang.Items.Clear();
                cboLocLoaiMatBang.Items.Add("Tất cả loại mặt bằng");
                cboLocLoaiMatBang.Items.Add("TTTM");
                cboLocLoaiMatBang.Items.Add("MatBangDan");
                cboLocLoaiMatBang.SelectedIndex = 0;

                cboLocTrangThaiChiNhanh.Items.Clear();
                cboLocTrangThaiChiNhanh.Items.Add("Tất cả trạng thái");
                cboLocTrangThaiChiNhanh.Items.Add("Hoạt động");
                cboLocTrangThaiChiNhanh.Items.Add("Ngưng hoạt động");
                cboLocTrangThaiChiNhanh.SelectedIndex = 0;

                dgvChiNhanh.AutoGenerateColumns = true;
                dgvChiNhanh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvChiNhanh.MultiSelect = false;
                dgvChiNhanh.ReadOnly = true;
                dgvChiNhanh.AllowUserToAddRows = false;
                dgvChiNhanh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi khởi tạo chi nhánh");
            }
        }
        private void LoadDanhSachChiNhanh()
        {
            try
            {
                dgvChiNhanh.DataSource = null;
                dgvChiNhanh.DataSource = bus.LayDanhSachChiNhanh();

                if (dgvChiNhanh.Columns["MaChiNhanh"] != null)
                    dgvChiNhanh.Columns["MaChiNhanh"].HeaderText = "Mã CN";

                if (dgvChiNhanh.Columns["TenChiNhanh"] != null)
                    dgvChiNhanh.Columns["TenChiNhanh"].HeaderText = "Tên chi nhánh";

                if (dgvChiNhanh.Columns["DiaChi"] != null)
                    dgvChiNhanh.Columns["DiaChi"].HeaderText = "Địa chỉ";

                if (dgvChiNhanh.Columns["DienThoai"] != null)
                    dgvChiNhanh.Columns["DienThoai"].HeaderText = "Điện thoại";

                if (dgvChiNhanh.Columns["LoaiMatBang"] != null)
                    dgvChiNhanh.Columns["LoaiMatBang"].HeaderText = "Loại mặt bằng";

                if (dgvChiNhanh.Columns["TrangThai"] != null)
                    dgvChiNhanh.Columns["TrangThai"].Visible = false;

                if (dgvChiNhanh.Columns["TrangThaiText"] != null)
                    dgvChiNhanh.Columns["TrangThaiText"].HeaderText = "Trạng thái";

                if (dgvChiNhanh.Columns["NgayTao"] != null)
                    dgvChiNhanh.Columns["NgayTao"].HeaderText = "Ngày tạo";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load danh sách chi nhánh");
            }
        }
        private void KhoaNhapChiNhanh()
        {
            txtTenChiNhanh.Enabled = false;
            txtDiaChiChiNhanh.Enabled = false;
            txtDienThoaiChiNhanh.Enabled = false;
            cboLoaiMatBangChiNhanh.Enabled = false;
            cboTrangThaiChiNhanh.Enabled = false;

            btnLuuChiNhanh.Enabled = false;
            btnHuyChiNhanh.Enabled = false;

            btnThemChiNhanh.Enabled = true;
            btnSuaChiNhanh.Enabled = true;
            btnXoaChiNhanh.Enabled = true;
        }

        private void MoNhapChiNhanh()
        {
            txtTenChiNhanh.Enabled = true;
            txtDiaChiChiNhanh.Enabled = true;
            txtDienThoaiChiNhanh.Enabled = true;
            cboLoaiMatBangChiNhanh.Enabled = true;
            cboTrangThaiChiNhanh.Enabled = true;

            btnLuuChiNhanh.Enabled = true;
            btnHuyChiNhanh.Enabled = true;

            btnThemChiNhanh.Enabled = false;
            btnSuaChiNhanh.Enabled = false;
            btnXoaChiNhanh.Enabled = false;
        }

        private void XoaTrangChiNhanh()
        {
            txtMaChiNhanh.Clear();
            txtTenChiNhanh.Clear();
            txtDiaChiChiNhanh.Clear();
            txtDienThoaiChiNhanh.Clear();
            cboLoaiMatBangChiNhanh.SelectedIndex = -1;
            cboTrangThaiChiNhanh.SelectedIndex = 0;
            dtpNgayTaoChiNhanh.Value = DateTime.Now;
        }
        private ET_ChiNhanh LayChiNhanhTuForm()
        {
            int ma = 0;
            int.TryParse(txtMaChiNhanh.Text.Trim(), out ma);

            bool trangThai = cboTrangThaiChiNhanh.Text == "Hoạt động";

            return new ET_ChiNhanh
            {
                MaChiNhanh = ma,
                TenChiNhanh = txtTenChiNhanh.Text.Trim(),
                DiaChi = txtDiaChiChiNhanh.Text.Trim(),
                DienThoai = txtDienThoaiChiNhanh.Text.Trim(),
                LoaiMatBang = cboLoaiMatBangChiNhanh.Text.Trim(),
                TrangThai = trangThai,
                NgayTao = dtpNgayTaoChiNhanh.Value
            };
        }
        private void btnThemChiNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                dangThemChiNhanh = true;
                dangSuaChiNhanh = false;

                XoaTrangChiNhanh();
                MoNhapChiNhanh();
                txtTenChiNhanh.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi thêm chi nhánh");
            }
        }

        private void btnSuaChiNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaChiNhanh.Text))
                {
                    MessageBox.Show("Vui lòng chọn chi nhánh cần sửa");
                    return;
                }

                dangThemChiNhanh = false;
                dangSuaChiNhanh = true;

                MoNhapChiNhanh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi sửa chi nhánh");
            }
        }

        private void btnXoaChiNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaChiNhanh.Text))
                {
                    MessageBox.Show("Vui lòng chọn chi nhánh cần ngưng hoạt động");
                    return;
                }

                DialogResult rs = MessageBox.Show(
                    "Bạn có chắc muốn ngưng hoạt động chi nhánh này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (rs == DialogResult.No)
                    return;

                int maChiNhanh = int.Parse(txtMaChiNhanh.Text);
                string thongBao;

                bool kq = bus.NgungHoatDongChiNhanh(maChiNhanh, out thongBao);

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachChiNhanh();
                    XoaTrangChiNhanh();
                    KhoaNhapChiNhanh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi ngưng hoạt động chi nhánh");
            }
        }

        private void btnLuuChiNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                ET_ChiNhanh cn = LayChiNhanhTuForm();

                string thongBao;
                bool kq = false;

                if (dangThemChiNhanh)
                {
                    kq = bus.ThemChiNhanh(cn, out thongBao);
                }
                else if (dangSuaChiNhanh)
                {
                    kq = bus.SuaChiNhanh(cn, out thongBao);
                }
                else
                {
                    MessageBox.Show("Bạn chưa chọn thao tác thêm hoặc sửa");
                    return;
                }

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachChiNhanh();
                    XoaTrangChiNhanh();
                    KhoaNhapChiNhanh();

                    dangThemChiNhanh = false;
                    dangSuaChiNhanh = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi lưu chi nhánh");
            }
        }

        private void btnHuyChiNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                XoaTrangChiNhanh();
                KhoaNhapChiNhanh();

                dangThemChiNhanh = false;
                dangSuaChiNhanh = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi hủy thao tác");
            }
        }
        private void dgvChiNhanh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                ET_ChiNhanh cn = dgvChiNhanh.Rows[e.RowIndex].DataBoundItem as ET_ChiNhanh;

                if (cn == null)
                    return;

                txtMaChiNhanh.Text = cn.MaChiNhanh.ToString();
                txtTenChiNhanh.Text = cn.TenChiNhanh;
                txtDiaChiChiNhanh.Text = cn.DiaChi;
                txtDienThoaiChiNhanh.Text = cn.DienThoai;
                cboLoaiMatBangChiNhanh.Text = cn.LoaiMatBang;
                cboTrangThaiChiNhanh.Text = cn.TrangThai ? "Hoạt động" : "Ngưng hoạt động";
                dtpNgayTaoChiNhanh.Value = cn.NgayTao;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi chọn dòng chi nhánh");
            }
        }
        private void btnTimKiemChiNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiemChiNhanh.Text.Trim();
                string loaiMatBang = NormalizeFilterText(cboLocLoaiMatBang.Text);
                string trangThai = NormalizeFilterText(cboLocTrangThaiChiNhanh.Text);

                dgvChiNhanh.DataSource = null;
                dgvChiNhanh.DataSource = bus.TimKiemChiNhanh(tuKhoa, loaiMatBang, trangThai);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi tìm kiếm chi nhánh");
            }
        }

        private void btnLamMoiChiNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                txtTimKiemChiNhanh.Clear();
                cboLocLoaiMatBang.SelectedIndex = 0;
                cboLocTrangThaiChiNhanh.SelectedIndex = 0;

                LoadDanhSachChiNhanh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi làm mới chi nhánh");
            }
        }
        //========================= Tab QUAN LY CHI NHANH =========================
        private void KhoiTaoQuanLyChiNhanh()
        {
            try
            {
                txtMaNhanVienQL.ReadOnly = true;
                txtTenNhanVienQL.ReadOnly = true;
                txtDienThoaiNhanVienQL.ReadOnly = true;
                txtEmailNhanVienQL.ReadOnly = true;
                txtVaiTroHienTaiQL.ReadOnly = true;
                txtChiNhanhHienTaiQL.ReadOnly = true;

                dgvNhanVienQuanLy.AutoGenerateColumns = true;
                dgvNhanVienQuanLy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvNhanVienQuanLy.MultiSelect = false;
                dgvNhanVienQuanLy.ReadOnly = true;
                dgvNhanVienQuanLy.AllowUserToAddRows = false;
                dgvNhanVienQuanLy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                cboLocTrangThaiNhanVien.Items.Clear();
                cboLocTrangThaiNhanVien.Items.Add("Tất cả trạng thái");
                cboLocTrangThaiNhanVien.Items.Add("Hoạt động");
                cboLocTrangThaiNhanVien.Items.Add("Ngưng hoạt động");
                cboLocTrangThaiNhanVien.SelectedIndex = 0;

                LoadComboQuanLyChiNhanh();
                LoadDanhSachNhanVienQuanLy();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi khởi tạo tab quản lý chi nhánh");
            }
        }
        private void LoadComboQuanLyChiNhanh()
        {
            try
            {
                var dsChiNhanh = bus.LayComboChiNhanh();
                var dsVaiTro = bus.LayComboVaiTro();

                cboLocChiNhanhQuanLy.DataSource = null;
                cboLocChiNhanhQuanLy.DisplayMember = "TenChiNhanh";
                cboLocChiNhanhQuanLy.ValueMember = "MaChiNhanh";
                cboLocChiNhanhQuanLy.DataSource = dsChiNhanh.ToList();
                cboLocChiNhanhQuanLy.SelectedIndex = -1;

                cboChiNhanhCanGanQL.DataSource = null;
                cboChiNhanhCanGanQL.DisplayMember = "TenChiNhanh";
                cboChiNhanhCanGanQL.ValueMember = "MaChiNhanh";
                cboChiNhanhCanGanQL.DataSource = dsChiNhanh.ToList();
                cboChiNhanhCanGanQL.SelectedIndex = -1;

                cboLocVaiTroQuanLy.DataSource = null;
                cboLocVaiTroQuanLy.DisplayMember = "TenVaiTro";
                cboLocVaiTroQuanLy.ValueMember = "MaVaiTro";
                cboLocVaiTroQuanLy.DataSource = dsVaiTro.ToList();
                cboLocVaiTroQuanLy.SelectedIndex = -1;

                cboVaiTroQuanLy.DataSource = null;
                cboVaiTroQuanLy.DisplayMember = "TenVaiTro";
                cboVaiTroQuanLy.ValueMember = "MaVaiTro";
                cboVaiTroQuanLy.DataSource = dsVaiTro.ToList();
                cboVaiTroQuanLy.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load combo quản lý chi nhánh");
            }
        }
        private void LoadDanhSachNhanVienQuanLy()
        {
            try
            {
                dgvNhanVienQuanLy.DataSource = null;
                dgvNhanVienQuanLy.DataSource = bus.LayDanhSachNhanVienQuanLy();

                if (dgvNhanVienQuanLy.Columns["MaNhanVien"] != null)
                    dgvNhanVienQuanLy.Columns["MaNhanVien"].HeaderText = "Mã NV";

                if (dgvNhanVienQuanLy.Columns["TenNhanVien"] != null)
                    dgvNhanVienQuanLy.Columns["TenNhanVien"].HeaderText = "Tên nhân viên";

                if (dgvNhanVienQuanLy.Columns["DienThoai"] != null)
                    dgvNhanVienQuanLy.Columns["DienThoai"].HeaderText = "Điện thoại";

                if (dgvNhanVienQuanLy.Columns["Email"] != null)
                    dgvNhanVienQuanLy.Columns["Email"].HeaderText = "Email";

                if (dgvNhanVienQuanLy.Columns["MaVaiTro"] != null)
                    dgvNhanVienQuanLy.Columns["MaVaiTro"].Visible = false;

                if (dgvNhanVienQuanLy.Columns["TenVaiTro"] != null)
                    dgvNhanVienQuanLy.Columns["TenVaiTro"].HeaderText = "Vai trò";

                if (dgvNhanVienQuanLy.Columns["MaChiNhanh"] != null)
                    dgvNhanVienQuanLy.Columns["MaChiNhanh"].Visible = false;

                if (dgvNhanVienQuanLy.Columns["TenChiNhanh"] != null)
                    dgvNhanVienQuanLy.Columns["TenChiNhanh"].HeaderText = "Chi nhánh";

                if (dgvNhanVienQuanLy.Columns["Luong"] != null)
                    dgvNhanVienQuanLy.Columns["Luong"].HeaderText = "Lương";

                if (dgvNhanVienQuanLy.Columns["NgayVaoLam"] != null)
                    dgvNhanVienQuanLy.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";

                if (dgvNhanVienQuanLy.Columns["TrangThai"] != null)
                    dgvNhanVienQuanLy.Columns["TrangThai"].Visible = false;

                if (dgvNhanVienQuanLy.Columns["TrangThaiText"] != null)
                    dgvNhanVienQuanLy.Columns["TrangThaiText"].HeaderText = "Trạng thái";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load danh sách nhân viên quản lý");
            }

        }
        private void dgvNhanVienQuanLy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                ET_NhanVienQuanLyChiNhanh nv =
                    dgvNhanVienQuanLy.Rows[e.RowIndex].DataBoundItem as ET_NhanVienQuanLyChiNhanh;

                if (nv == null)
                    return;

                txtMaNhanVienQL.Text = nv.MaNhanVien.ToString();
                txtTenNhanVienQL.Text = nv.TenNhanVien;
                txtDienThoaiNhanVienQL.Text = nv.DienThoai;
                txtEmailNhanVienQL.Text = nv.Email;
                txtVaiTroHienTaiQL.Text = nv.TenVaiTro;
                txtChiNhanhHienTaiQL.Text = nv.TenChiNhanh;

                cboChiNhanhCanGanQL.SelectedValue = nv.MaChiNhanh;
                cboVaiTroQuanLy.SelectedValue = nv.MaVaiTro;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi chọn nhân viên");
            }
        }
        private void btnGanQuanLyChiNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNhanVienQL.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần gán");
                    return;
                }

                if (cboChiNhanhCanGanQL.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn chi nhánh");
                    return;
                }

                if (cboVaiTroQuanLy.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn vai trò quản lý");
                    return;
                }

                int maNhanVien = int.Parse(txtMaNhanVienQL.Text);
                int maChiNhanh = Convert.ToInt32(cboChiNhanhCanGanQL.SelectedValue);
                int maVaiTro = Convert.ToInt32(cboVaiTroQuanLy.SelectedValue);

                string thongBao;
                bool kq = bus.GanNhanVienQuanLyChiNhanh(maNhanVien, maChiNhanh, maVaiTro, out thongBao);

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachNhanVienQuanLy();
                    CapNhatQuanLyHienTai();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi gán quản lý chi nhánh");
            }
        }

        private void btnDoiQuanLyChiNhanh_Click(object sender, EventArgs e)
        {
            // Đổi quản lý dùng cùng logic với gán quản lý
            btnGanQuanLyChiNhanh_Click(sender, e);
        }
        private void CapNhatQuanLyHienTai()
        {
            try
            {
                if (cboChiNhanhCanGanQL.SelectedValue == null || cboVaiTroQuanLy.SelectedValue == null)
                {
                    lblQuanLyHienTai.Text = "Quản lý hiện tại: chưa chọn";
                    return;
                }

                int maChiNhanh = Convert.ToInt32(cboChiNhanhCanGanQL.SelectedValue);
                int maVaiTro = Convert.ToInt32(cboVaiTroQuanLy.SelectedValue);

                string tenQL = bus.LayQuanLyHienTai(maChiNhanh, maVaiTro);

                lblQuanLyHienTai.Text = "Quản lý hiện tại: " + tenQL;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi cập nhật quản lý hiện tại");
            }
        }

        private void cboChiNhanhCanGanQL_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatQuanLyHienTai();
        }

        private void cboVaiTroQuanLy_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatQuanLyHienTai();
        }
        private void btnTimKiemNhanVienQuanLy_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiemNhanVienQuanLy.Text.Trim();

                int? maChiNhanh = null;
                int? maVaiTro = null;

                if (cboLocChiNhanhQuanLy.SelectedValue != null)
                    maChiNhanh = Convert.ToInt32(cboLocChiNhanhQuanLy.SelectedValue);

                if (cboLocVaiTroQuanLy.SelectedValue != null)
                    maVaiTro = Convert.ToInt32(cboLocVaiTroQuanLy.SelectedValue);

                string trangThai = NormalizeFilterText(cboLocTrangThaiNhanVien.Text);

                dgvNhanVienQuanLy.DataSource = null;
                dgvNhanVienQuanLy.DataSource =
                    bus.TimKiemNhanVienQuanLy(tuKhoa, maChiNhanh, maVaiTro, trangThai);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi tìm kiếm nhân viên quản lý");
            }
        }

        private void btnLamMoiNhanVienQuanLy_Click(object sender, EventArgs e)
        {
            try
            {
                txtTimKiemNhanVienQuanLy.Clear();
                cboLocChiNhanhQuanLy.SelectedIndex = -1;
                cboLocVaiTroQuanLy.SelectedIndex = -1;
                cboLocTrangThaiNhanVien.SelectedIndex = 0;

                txtMaNhanVienQL.Clear();
                txtTenNhanVienQL.Clear();
                txtDienThoaiNhanVienQL.Clear();
                txtEmailNhanVienQL.Clear();
                txtVaiTroHienTaiQL.Clear();
                txtChiNhanhHienTaiQL.Clear();

                LoadDanhSachNhanVienQuanLy();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi làm mới nhân viên quản lý");
            }
        }
        private void btnBoQuanLyChiNhanh_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Muốn bỏ quản lý, hãy chọn vai trò khác trong ComboBox vai trò rồi bấm Đổi quản lý.");
        }

        //========================== MẶT BẰNG - CHI PHÍ ==========================
        private void KhoiTaoMatBang()
        {
            try
            {
                txtMaChiPhi.ReadOnly = true;
                txtTongChiPhi.ReadOnly = true;

                numThangMatBang.Minimum = 1;
                numThangMatBang.Maximum = 12;
                numThangMatBang.Value = DateTime.Now.Month;

                numNamMatBang.Minimum = 2000;
                numNamMatBang.Maximum = 2100;
                numNamMatBang.Value = DateTime.Now.Year;

                numLocThangMatBang.Minimum = 0;
                numLocThangMatBang.Maximum = 12;
                numLocThangMatBang.Value = 0;

                numLocNamMatBang.Minimum = 0;
                numLocNamMatBang.Maximum = 2100;
                numLocNamMatBang.Value = 0;

                cboLoaiMatBangMatBang.Items.Clear();
                cboLoaiMatBangMatBang.Items.Add("TTTM");
                cboLoaiMatBangMatBang.Items.Add("MatBangDan");

                cboLocLoaiMatBangTab3.Items.Clear();
                cboLocLoaiMatBangTab3.Items.Add("Tất cả loại mặt bằng");
                cboLocLoaiMatBangTab3.Items.Add("TTTM");
                cboLocLoaiMatBangTab3.Items.Add("MatBangDan");
                cboLocLoaiMatBangTab3.SelectedIndex = 0;

                dgvMatBang.AutoGenerateColumns = true;
                dgvMatBang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMatBang.MultiSelect = false;
                dgvMatBang.ReadOnly = true;
                dgvMatBang.AllowUserToAddRows = false;
                dgvMatBang.RowHeadersVisible = false;
                dgvMatBang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvMatBang.ScrollBars = ScrollBars.Both;

                LoadComboMatBang();
                LoadDanhSachMatBang();
                KhoaNhapMatBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi khởi tạo tab mặt bằng");
            }
        }

        private void LoadComboMatBang()
        {
            try
            {
                var ds = bus.LayComboChiNhanh();

                cboChiNhanhMatBang.DataSource = null;
                cboChiNhanhMatBang.DisplayMember = "TenChiNhanh";
                cboChiNhanhMatBang.ValueMember = "MaChiNhanh";
                cboChiNhanhMatBang.DataSource = ds.ToList();
                cboChiNhanhMatBang.SelectedIndex = -1;

                cboLocChiNhanhMatBang.DataSource = null;
                cboLocChiNhanhMatBang.DisplayMember = "TenChiNhanh";
                cboLocChiNhanhMatBang.ValueMember = "MaChiNhanh";
                cboLocChiNhanhMatBang.DataSource = ds.ToList();
                cboLocChiNhanhMatBang.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load combo mặt bằng");
            }
        }

        private void LoadDanhSachMatBang()
        {
            try
            {
                dgvMatBang.DataSource = null;
                dgvMatBang.DataSource = bus.LayDanhSachMatBang();

                SetMatBangColumn("MaChiPhi", "Mã CP", 70);

                if (dgvMatBang.Columns["MaChiNhanh"] != null)
                    dgvMatBang.Columns["MaChiNhanh"].Visible = false;

                SetMatBangColumn("TenChiNhanh", "Chi nhánh", 170);
                SetMatBangColumn("LoaiMatBang", "Loại mặt bằng", 125);
                SetMatBangColumn("Thang", "Tháng", 70);
                SetMatBangColumn("Nam", "Năm", 70);
                SetMatBangColumn("TienMatBang", "Mặt bằng", 110);
                SetMatBangColumn("TienDien", "Điện", 90);
                SetMatBangColumn("TienNuoc", "Nước", 90);
                SetMatBangColumn("PhiBaoTriMayLanh", "BT máy lạnh", 115);
                SetMatBangColumn("PhiBaoTriBep", "BT bếp", 95);
                SetMatBangColumn("PhiLocGioDau", "Lọc gió/dầu", 110);
                SetMatBangColumn("ChiPhiKhac", "Khác", 90);
                SetMatBangColumn("TongChiPhi", "Tổng chi phí", 115);
                SetMatBangColumn("GhiChu", "Ghi chú", 160);
                FillMatBangGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi load danh sách mặt bằng");
            }
        }

        private void SetMatBangColumn(string columnName, string headerText, int width)
        {
            if (dgvMatBang.Columns[columnName] == null)
                return;

            dgvMatBang.Columns[columnName].HeaderText = headerText;
            dgvMatBang.Columns[columnName].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvMatBang.Columns[columnName].FillWeight = width;
            dgvMatBang.Columns[columnName].MinimumWidth = Math.Min(width, 90);
        }

        private void FillMatBangGridColumns()
        {
            dgvMatBang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn column in dgvMatBang.Columns)
            {
                if (!column.Visible)
                    continue;

                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void ConfigureMatBangResponsiveLayout()
        {
            dgvMatBang.Dock = DockStyle.Fill;
            dgvMatBang.Margin = Padding.Empty;
            tabPage1.Resize += (sender, e) => LayoutMatBangTab();
            LayoutMatBangTab();
        }

        private void LayoutMatBangTab()
        {
            if (tabPage1.Width <= 0 || tabPage1.Height <= 0)
                return;

            int padding = 8;
            int gap = 8;
            int rightWidth = 394;
            int filterHeight = 96;
            int buttonHeight = 46;
            int buttonWidth = 128;
            int rightX = Math.Max(760, tabPage1.ClientSize.Width - rightWidth - padding);
            int leftWidth = Math.Max(520, rightX - padding - gap);
            int bottom = Math.Max(500, tabPage1.ClientSize.Height - padding);

            groupBox6.SetBounds(padding, padding, tabPage1.ClientSize.Width - padding * 2, filterHeight);
            LayoutMatBangFilterControls(buttonWidth, buttonHeight);

            int topY = groupBox6.Bottom + gap;
            int infoHeight = Math.Min(320, Math.Max(280, bottom - topY - 224));
            groupBox10.SetBounds(rightX, topY, rightWidth, infoHeight);
            LayoutMatBangInfoControls();

            int actionHeight = 216;
            groupBox9.SetBounds(rightX, bottom - actionHeight, rightWidth, actionHeight);
            LayoutMatBangActionControls();

            int costHeight = Math.Min(278, Math.Max(230, bottom - topY - 270));
            groupBox8.SetBounds(padding, topY, leftWidth, costHeight);
            LayoutMatBangCostControls();

            int gridTop = groupBox8.Bottom + gap;
            groupBox7.SetBounds(padding, gridTop, leftWidth, Math.Max(150, bottom - gridTop));
        }

        private void LayoutMatBangFilterControls(int buttonWidth, int buttonHeight)
        {
            int padding = 10;
            int labelY = 24;
            int inputY = 52;
            int available = groupBox6.ClientSize.Width - padding * 2;
            int buttonsWidth = buttonWidth * 2 + 8;
            int fieldArea = Math.Max(720, available - buttonsWidth - 28);
            int fieldWidth = Math.Max(150, (fieldArea - 18) / 4);
            int x1 = padding;
            int x2 = x1 + fieldWidth + 6;
            int x3 = x2 + fieldWidth + 6;
            int x4 = x3 + fieldWidth + 6;
            int buttonX = groupBox6.ClientSize.Width - padding - buttonsWidth;

            label18.SetBounds(x1, labelY, fieldWidth, 22);
            cboLocChiNhanhMatBang.SetBounds(x1, inputY, fieldWidth, 26);
            label19.SetBounds(x2, labelY, fieldWidth, 22);
            cboLocLoaiMatBangTab3.SetBounds(x2, inputY, fieldWidth, 26);
            label20.SetBounds(x3, labelY, fieldWidth, 22);
            numLocThangMatBang.SetBounds(x3, inputY, fieldWidth, 26);
            label21.SetBounds(x4, labelY, fieldWidth, 22);
            numLocNamMatBang.SetBounds(x4, inputY, fieldWidth, 26);

            btnTimKiemMatBang.SetBounds(buttonX, 30, buttonWidth, buttonHeight);
            btnLamMoiMatBang.SetBounds(buttonX + buttonWidth + 8, 30, buttonWidth, buttonHeight);
        }

        private void LayoutMatBangCostControls()
        {
            int padding = 10;
            int fieldGap = 8;
            int fieldWidth = Math.Max(120, (groupBox8.ClientSize.Width - padding * 2 - fieldGap * 3) / 4);
            int[] xs =
            {
                padding,
                padding + fieldWidth + fieldGap,
                padding + (fieldWidth + fieldGap) * 2,
                padding + (fieldWidth + fieldGap) * 3
            };

            SetCostField(label27, txtTienMatBang, xs[0], 26, fieldWidth);
            SetCostField(label29, txtTienDien, xs[1], 26, fieldWidth);
            SetCostField(label31, txtTienNuoc, xs[2], 26, fieldWidth);
            SetCostField(label33, txtPhiBaoTriMayLanh, xs[3], 26, fieldWidth);
            SetCostField(label28, txtPhiBaoTriBep, xs[0], 84, fieldWidth);
            SetCostField(label30, txtPhiLocGioDau, xs[1], 84, fieldWidth);
            SetCostField(label32, txtChiPhiKhac, xs[2], 84, fieldWidth);
            SetCostField(label34, txtTongChiPhi, xs[3], 84, fieldWidth);

            label35.SetBounds(padding, 142, groupBox8.ClientSize.Width - padding * 2, 22);
            txtGhiChuMatBang.SetBounds(padding, 164, groupBox8.ClientSize.Width - padding * 2, Math.Max(54, groupBox8.ClientSize.Height - 176));
        }

        private void SetCostField(Label label, TextBox textBox, int x, int y, int width)
        {
            label.SetBounds(x, y, width, 22);
            textBox.SetBounds(x, y + 24, width, 24);
        }

        private void LayoutMatBangInfoControls()
        {
            int padding = 18;
            int width = groupBox10.ClientSize.Width - padding * 2;
            SetInfoField(label22, txtMaChiPhi, padding, 28, width);
            SetInfoField(label23, cboChiNhanhMatBang, padding, 86, width);
            SetInfoField(label24, cboLoaiMatBangMatBang, padding, 144, width);
            SetInfoField(label25, numThangMatBang, padding, 202, width);
            SetInfoField(label26, numNamMatBang, padding, 260, width);
        }

        private void SetInfoField(Label label, Control input, int x, int y, int width)
        {
            label.SetBounds(x, y, width, 22);
            input.SetBounds(x, y + 24, width, 26);
        }

        private void LayoutMatBangActionControls()
        {
            int padding = 16;
            int gap = 8;
            int smallWidth = (groupBox9.ClientSize.Width - padding * 2 - gap * 2) / 3;
            int largeWidth = (groupBox9.ClientSize.Width - padding * 2 - gap) / 2;

            btnThemMatBang.SetBounds(padding, 40, smallWidth, 48);
            btnSuaMatBang.SetBounds(padding + smallWidth + gap, 40, smallWidth, 48);
            btnXoaMatBang.SetBounds(padding + (smallWidth + gap) * 2, 40, smallWidth, 48);
            btnHuyMatBang.SetBounds(padding, 96, largeWidth, 48);
            btnLuuMatBang.SetBounds(padding + largeWidth + gap, 96, largeWidth, 48);
            btnTinhTongChiPhi.SetBounds(padding, 152, groupBox9.ClientSize.Width - padding * 2, 48);
        }
        private void KhoaNhapMatBang()
        {
            cboChiNhanhMatBang.Enabled = false;
            cboLoaiMatBangMatBang.Enabled = false;
            numThangMatBang.Enabled = false;
            numNamMatBang.Enabled = false;

            txtTienMatBang.Enabled = false;
            txtTienDien.Enabled = false;
            txtTienNuoc.Enabled = false;
            txtPhiBaoTriMayLanh.Enabled = false;
            txtPhiBaoTriBep.Enabled = false;
            txtPhiLocGioDau.Enabled = false;
            txtChiPhiKhac.Enabled = false;
            txtGhiChuMatBang.Enabled = false;

            btnLuuMatBang.Enabled = false;
            btnHuyMatBang.Enabled = false;

            btnThemMatBang.Enabled = true;
            btnSuaMatBang.Enabled = true;
            btnXoaMatBang.Enabled = true;
        }

        private void MoNhapMatBang()
        {
            cboChiNhanhMatBang.Enabled = true;
            cboLoaiMatBangMatBang.Enabled = true;
            numThangMatBang.Enabled = true;
            numNamMatBang.Enabled = true;

            txtTienMatBang.Enabled = true;
            txtTienDien.Enabled = true;
            txtTienNuoc.Enabled = true;
            txtPhiBaoTriMayLanh.Enabled = true;
            txtPhiBaoTriBep.Enabled = true;
            txtPhiLocGioDau.Enabled = true;
            txtChiPhiKhac.Enabled = true;
            txtGhiChuMatBang.Enabled = true;

            btnLuuMatBang.Enabled = true;
            btnHuyMatBang.Enabled = true;

            btnThemMatBang.Enabled = false;
            btnSuaMatBang.Enabled = false;
            btnXoaMatBang.Enabled = false;
        }

        private void XoaTrangMatBang()
        {
            txtMaChiPhi.Clear();
            cboChiNhanhMatBang.SelectedIndex = -1;
            cboLoaiMatBangMatBang.SelectedIndex = -1;

            numThangMatBang.Value = DateTime.Now.Month;
            numNamMatBang.Value = DateTime.Now.Year;

            txtTienMatBang.Text = "0";
            txtTienDien.Text = "0";
            txtTienNuoc.Text = "0";
            txtPhiBaoTriMayLanh.Text = "0";
            txtPhiBaoTriBep.Text = "0";
            txtPhiLocGioDau.Text = "0";
            txtChiPhiKhac.Text = "0";
            txtTongChiPhi.Text = "0";
            txtGhiChuMatBang.Clear();
        }
        private decimal LayDecimal(TextBox txt)
        {
            decimal value = 0;
            decimal.TryParse(txt.Text.Trim(), out value);
            return value;
        }

        private ET_ChiPhiMatBang LayMatBangTuForm()
        {
            int maChiPhi = 0;
            int.TryParse(txtMaChiPhi.Text.Trim(), out maChiPhi);

            int maChiNhanh = 0;
            if (cboChiNhanhMatBang.SelectedValue != null)
                int.TryParse(cboChiNhanhMatBang.SelectedValue.ToString(), out maChiNhanh);

            return new ET_ChiPhiMatBang
            {
                MaChiPhi = maChiPhi,
                MaChiNhanh = maChiNhanh,
                LoaiMatBang = cboLoaiMatBangMatBang.Text.Trim(),
                Thang = Convert.ToInt32(numThangMatBang.Value),
                Nam = Convert.ToInt32(numNamMatBang.Value),

                TienMatBang = LayDecimal(txtTienMatBang),
                TienDien = LayDecimal(txtTienDien),
                TienNuoc = LayDecimal(txtTienNuoc),
                PhiBaoTriMayLanh = LayDecimal(txtPhiBaoTriMayLanh),
                PhiBaoTriBep = LayDecimal(txtPhiBaoTriBep),
                PhiLocGioDau = LayDecimal(txtPhiLocGioDau),
                ChiPhiKhac = LayDecimal(txtChiPhiKhac),

                GhiChu = txtGhiChuMatBang.Text.Trim()
            };
        }
        private void btnThemMatBang_Click(object sender, EventArgs e)
        {
            try
            {
                dangThemMatBang = true;
                dangSuaMatBang = false;

                XoaTrangMatBang();
                MoNhapMatBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi thêm mặt bằng");
            }
        }

        private void btnSuaMatBang_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaChiPhi.Text))
                {
                    MessageBox.Show("Vui lòng chọn dòng cần sửa");
                    return;
                }

                dangThemMatBang = false;
                dangSuaMatBang = true;

                MoNhapMatBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi sửa mặt bằng");
            }
        }

        private void btnXoaMatBang_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaChiPhi.Text))
                {
                    MessageBox.Show("Vui lòng chọn dòng cần xóa");
                    return;
                }

                DialogResult rs = MessageBox.Show(
                    "Bạn có chắc muốn xóa chi phí này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs == DialogResult.No)
                    return;

                int maChiPhi = int.Parse(txtMaChiPhi.Text);
                string thongBao;

                bool kq = bus.XoaMatBang(maChiPhi, out thongBao);

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachMatBang();
                    XoaTrangMatBang();
                    KhoaNhapMatBang();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi xóa mặt bằng");
            }
        }

        private void btnLuuMatBang_Click(object sender, EventArgs e)
        {
            try
            {
                ET_ChiPhiMatBang mb = LayMatBangTuForm();

                string thongBao;
                bool kq = false;

                if (dangThemMatBang)
                    kq = bus.ThemMatBang(mb, out thongBao);
                else if (dangSuaMatBang)
                    kq = bus.SuaMatBang(mb, out thongBao);
                else
                {
                    MessageBox.Show("Bạn chưa chọn thao tác thêm hoặc sửa");
                    return;
                }

                MessageBox.Show(thongBao);

                if (kq)
                {
                    LoadDanhSachMatBang();
                    LoadDanhSachChiNhanh(); // cập nhật lại LoaiMatBang ở tab 1
                    XoaTrangMatBang();
                    KhoaNhapMatBang();

                    dangThemMatBang = false;
                    dangSuaMatBang = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi lưu mặt bằng");
            }
        }

        private void btnHuyMatBang_Click(object sender, EventArgs e)
        {
            try
            {
                XoaTrangMatBang();
                KhoaNhapMatBang();

                dangThemMatBang = false;
                dangSuaMatBang = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi hủy mặt bằng");
            }
        }
        private void dgvMatBang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                ET_ChiPhiMatBang mb = dgvMatBang.Rows[e.RowIndex].DataBoundItem as ET_ChiPhiMatBang;

                if (mb == null)
                    return;

                txtMaChiPhi.Text = mb.MaChiPhi.ToString();
                cboChiNhanhMatBang.SelectedValue = mb.MaChiNhanh;
                cboLoaiMatBangMatBang.Text = mb.LoaiMatBang;
                numThangMatBang.Value = mb.Thang;
                numNamMatBang.Value = mb.Nam;

                txtTienMatBang.Text = mb.TienMatBang.ToString("0");
                txtTienDien.Text = mb.TienDien.ToString("0");
                txtTienNuoc.Text = mb.TienNuoc.ToString("0");
                txtPhiBaoTriMayLanh.Text = mb.PhiBaoTriMayLanh.ToString("0");
                txtPhiBaoTriBep.Text = mb.PhiBaoTriBep.ToString("0");
                txtPhiLocGioDau.Text = mb.PhiLocGioDau.ToString("0");
                txtChiPhiKhac.Text = mb.ChiPhiKhac.ToString("0");
                txtTongChiPhi.Text = mb.TongChiPhi.ToString("0");
                txtGhiChuMatBang.Text = mb.GhiChu;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi chọn dòng mặt bằng");
            }
        }

        private void btnTinhTongChiPhi_Click(object sender, EventArgs e)
        {
            try
            {
                decimal tong =
                    LayDecimal(txtTienMatBang) +
                    LayDecimal(txtTienDien) +
                    LayDecimal(txtTienNuoc) +
                    LayDecimal(txtPhiBaoTriMayLanh) +
                    LayDecimal(txtPhiBaoTriBep) +
                    LayDecimal(txtPhiLocGioDau) +
                    LayDecimal(txtChiPhiKhac);

                txtTongChiPhi.Text = tong.ToString("0");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi tính tổng chi phí");
            }
        }
        private void btnTimKiemMatBang_Click(object sender, EventArgs e)
        {
            try
            {
                int? maChiNhanh = null;

                if (cboLocChiNhanhMatBang.SelectedValue != null)
                    maChiNhanh = Convert.ToInt32(cboLocChiNhanhMatBang.SelectedValue);

                string loaiMatBang = NormalizeFilterText(cboLocLoaiMatBangTab3.Text);
                int thang = Convert.ToInt32(numLocThangMatBang.Value);
                int nam = Convert.ToInt32(numLocNamMatBang.Value);

                dgvMatBang.DataSource = null;
                dgvMatBang.DataSource = bus.TimKiemMatBang(maChiNhanh, loaiMatBang, thang, nam);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi tìm kiếm mặt bằng");
            }
        }

        private void btnLamMoiMatBang_Click(object sender, EventArgs e)
        {
            try
            {
                cboLocChiNhanhMatBang.SelectedIndex = -1;
                cboLocLoaiMatBangTab3.SelectedIndex = 0;
                numLocThangMatBang.Value = 0;
                numLocNamMatBang.Value = 0;

                LoadDanhSachMatBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi làm mới mặt bằng");
            }
        }

        private void ConfigureSearchHints()
        {
            HideSearchLabels(label6, label9, label10);
            HideSearchLabels(label18, label19);

            JollibeeTheme.SetHint(txtTimKiemChiNhanh, "Nhập tên, địa chỉ hoặc SĐT chi nhánh");
            JollibeeTheme.SetHint(cboLocLoaiMatBang, "Tất cả loại mặt bằng");
            JollibeeTheme.SetHint(cboLocTrangThaiChiNhanh, "Tất cả trạng thái");

            JollibeeTheme.SetHint(txtTimKiemNhanVienQuanLy, "Nhập tên, SĐT hoặc email nhân viên");
            JollibeeTheme.SetHint(cboLocChiNhanhQuanLy, "Tất cả chi nhánh");
            JollibeeTheme.SetHint(cboLocVaiTroQuanLy, "Tất cả vai trò");
            JollibeeTheme.SetHint(cboLocTrangThaiNhanVien, "Tất cả trạng thái");

            JollibeeTheme.SetHint(cboLocChiNhanhMatBang, "Tất cả chi nhánh");
            JollibeeTheme.SetHint(cboLocLoaiMatBangTab3, "Tất cả loại mặt bằng");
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
