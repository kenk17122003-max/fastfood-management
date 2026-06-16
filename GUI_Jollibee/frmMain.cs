using System;
using System.Drawing;
using System.Windows.Forms;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class frmMain : Form
    {
        private readonly Panel pnlMenu;
        private readonly FlowLayoutPanel pnlMenuItems;
        private readonly Panel pnlContent;
        private readonly Label lblTitle;
        private readonly Label lblUserInfo;
        private readonly ET_NguoiDungDangNhap nguoiDung;
        private Button activeMenuButton;

        public bool DangXuat { get; private set; }

        public frmMain()
            : this(AppSession.CurrentUser)
        {
        }

        public frmMain(ET_NguoiDungDangNhap nguoiDungDangNhap)
        {
            nguoiDung = nguoiDungDangNhap ?? TaoNguoiDungAdminTest();
            AppSession.CurrentUser = nguoiDung;

            Text = "Jollibee - Màn hình tổng";
            BackColor = JollibeeTheme.Canvas;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1280, 720);
            WindowState = FormWindowState.Maximized;

            pnlMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 252,
                BackColor = JollibeeTheme.MenuBack
            };

            pnlMenuItems = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = false,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown,
                BackColor = JollibeeTheme.MenuBack,
                Margin = Padding.Empty,
                Padding = new Padding(10, 8, 10, 8)
            };
            pnlMenuItems.SizeChanged += pnlMenuItems_SizeChanged;

            lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 58,
                Text = "JOLLIBEE\nQUẢN TRỊ",
                ForeColor = JollibeeTheme.White,
                Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = JollibeeTheme.MenuBackDark
            };

            lblUserInfo = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = BuildUserInfo(),
                ForeColor = JollibeeTheme.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = JollibeeTheme.MenuBackDark,
                Padding = new Padding(12, 4, 12, 6)
            };

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = JollibeeTheme.Canvas,
                AutoScroll = true
            };

            pnlMenu.Controls.Add(pnlMenuItems);
            pnlMenu.Controls.Add(CreateAccountFooter());
            pnlMenu.Controls.Add(lblUserInfo);
            pnlMenu.Controls.Add(lblTitle);

            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);

            BuildMenuByRole();
            Load += frmMain_Load;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            OpenDefaultModule();
        }

        private void BuildMenuByRole()
        {
            if (nguoiDung.LaAdmin)
            {
                AddMenuButton("TongQuan", "Tổng quan");
                AddMenuButton("ChiNhanh", "Chi nhánh");
                AddMenuButton("NhanVien", "Nhân viên & tài khoản");
                AddMenuButton("ThucDon", "Thực đơn");
                AddMenuButton("KhuyenMai", "Khuyến mãi & voucher");
                AddMenuButton("KhachHang", "Khách hàng");
                AddMenuButton("Kho", "Kho & nguyên liệu");
                return;
            }

            if (nguoiDung.LaQuanLyChiNhanh)
            {
                AddMenuButton("TongQuan", "Tổng quan");
                AddMenuButton("DonHang", "Đơn hàng chi nhánh");
                AddMenuButton("Kho", "Kho chi nhánh");
                AddMenuButton("TiecSinhNhat", "Tiệc sinh nhật");
                AddMenuButton("KhachHang", "Khách hàng");
                AddMenuButton("VanHanh", "Vận hành chi nhánh");
                AddMenuButton("BaoCao", "Báo cáo chi nhánh");
                return;
            }

            AddMenuButton("TongQuan", "Tổng quan");
            AddMenuButton("DonHang", "Đơn hàng");
            AddMenuButton("ThucDon", "Thực đơn");
            AddMenuButton("TiecSinhNhat", "Tiệc sinh nhật");
            AddMenuButton("KhachHang", "Khách hàng");
            AddMenuButton("VanHanh", "Lịch cá nhân");
        }

        private void OpenDefaultModule()
        {
            OpenModuleByKey("TongQuan");
        }

        private void OpenModuleByKey(string moduleKey)
        {
            if (!CanOpenModule(moduleKey))
            {
                ShowAccessDenied(moduleKey);
                return;
            }

            SetActiveMenuByModuleKey(moduleKey);

            switch (moduleKey)
            {
                case "TongQuan":
                    ShowModule("Tổng quan", () => new ucTrangChuVaiTro(nguoiDung, OpenModuleByKey));
                    break;
                case "ChiNhanh":
                    ShowModule("Chi nhánh", () => new frmQuanLyChiNhanh());
                    break;
                case "NhanVien":
                    ShowModule("Nhân viên & tài khoản", () => new frmQuanLyNhanVien());
                    break;
                case "ThucDon":
                    ShowModule("Thực đơn", () => new ucQuanLyThucDon());
                    break;
                case "KhuyenMai":
                    ShowModule("Khuyến mãi & voucher", () => new frmQuanLyKhuyenMaiVoucher());
                    break;
                case "Kho":
                    ShowModule(nguoiDung.LaAdmin ? "Kho & nguyên liệu" : "Kho chi nhánh", () => new ucQuanLyKhoNguyenLieu(AppSession.MaChiNhanhGioiHan));
                    break;
                case "DonHang":
                    ShowModule("Đơn hàng chi nhánh", () => new ucQuanLyDonHang(AppSession.MaChiNhanhGioiHan));
                    break;
                case "KhachHang":
                    ShowModule("Khách hàng & hạng thành viên", () => new ucQuanLyKhachHang());
                    break;
                case "TiecSinhNhat":
                    ShowModule("Tiệc sinh nhật", () => new ucQuanLyTiecSinhNhat(AppSession.MaChiNhanhGioiHan));
                    break;
                case "VanHanh":
                    ShowModule(GetModuleDisplayName(moduleKey), () => new ucQuanLyVanHanh(AppSession.MaChiNhanhGioiHan));
                    break;
                case "BaoCao":
                    ShowModule("Báo cáo chi nhánh", () => new ucBaoCaoKPI(AppSession.MaChiNhanhGioiHan));
                    break;
            }
        }

        private bool CanOpenModule(string moduleKey)
        {
            if (nguoiDung.LaAdmin)
                return moduleKey == "TongQuan"
                    || moduleKey == "ChiNhanh"
                    || moduleKey == "NhanVien"
                    || moduleKey == "ThucDon"
                    || moduleKey == "KhuyenMai"
                    || moduleKey == "KhachHang"
                    || moduleKey == "Kho";

            if (nguoiDung.LaQuanLyChiNhanh)
                return moduleKey == "TongQuan"
                    || moduleKey == "Kho"
                    || moduleKey == "DonHang"
                    || moduleKey == "KhachHang"
                    || moduleKey == "TiecSinhNhat"
                    || moduleKey == "VanHanh"
                    || moduleKey == "BaoCao";

            return moduleKey == "TongQuan"
                || moduleKey == "ThucDon"
                || moduleKey == "DonHang"
                || moduleKey == "KhachHang"
                || moduleKey == "TiecSinhNhat"
                || moduleKey == "VanHanh";
        }

        private string GetModuleDisplayName(string moduleKey)
        {
            switch (moduleKey)
            {
                case "TongQuan":
                    return "Tổng quan";
                case "ChiNhanh":
                    return "Chi nhánh";
                case "NhanVien":
                    return "Nhân viên & tài khoản";
                case "ThucDon":
                    return "Thực đơn";
                case "KhuyenMai":
                    return "Khuyến mãi & voucher";
                case "Kho":
                    return nguoiDung.LaAdmin ? "Kho & nguyên liệu" : "Kho chi nhánh";
                case "DonHang":
                    return "Đơn hàng chi nhánh";
                case "KhachHang":
                    return "Khách hàng & hạng thành viên";
                case "TiecSinhNhat":
                    return "Tiệc sinh nhật";
                case "VanHanh":
                    if (nguoiDung.LaAdmin)
                        return "Vận hành";
                    return nguoiDung.LaQuanLyChiNhanh ? "Vận hành chi nhánh" : "Lịch cá nhân";
                case "BaoCao":
                    return "Báo cáo chi nhánh";
                default:
                    return moduleKey;
            }
        }

        private void AddMenuButton(string moduleKey, string text)
        {
            Button button = CreateMenuButton(text, () => OpenModuleByKey(moduleKey));
            button.Tag = moduleKey;
            button.Width = GetMenuButtonWidth();
            pnlMenuItems.Controls.Add(button);
        }

        private Button CreateMenuButton(string text, Action onClick)
        {
            return CreateMenuButton(text, onClick, true);
        }

        private Button CreateMenuButton(string text, Action onClick, bool selectable)
        {
            Button button = new Button
            {
                Width = GetMenuButtonWidth(),
                Height = 38,
                Text = text,
                UseMnemonic = false,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = JollibeeTheme.MenuBack,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 8, 0),
                Margin = new Padding(0, 0, 0, 4)
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = JollibeeTheme.MenuHover;
            button.FlatAppearance.MouseDownBackColor = JollibeeTheme.MenuBackDark;
            button.Click += (sender, e) =>
            {
                if (selectable)
                    SetActiveMenuButton(button);

                onClick();
            };

            return button;
        }

        private Button CreateLogoutButton()
        {
            Button button = CreateFooterButton("Đăng xuất", DangXuatKhoiHeThong);
            return button;
        }

        private Button CreateFooterButton(string text, Action onClick)
        {
            Button button = new Button
            {
                Width = 196,
                Height = 34,
                Text = text,
                UseMnemonic = false,
                FlatStyle = FlatStyle.Flat,
                ForeColor = JollibeeTheme.White,
                BackColor = JollibeeTheme.MenuBackDark,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 3, 0, 3),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderColor = Color.Black;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = JollibeeTheme.MenuBackDark;
            button.FlatAppearance.MouseOverBackColor = JollibeeTheme.MenuHover;
            button.FlatAppearance.MouseDownBackColor = JollibeeTheme.MenuBackDark;
            button.Click += (sender, e) => onClick();
            return button;
        }

        private Control CreateAccountFooter()
        {
            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 116,
                BackColor = JollibeeTheme.MenuBackDark,
                Padding = new Padding(10, 10, 10, 10)
            };

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,
                BackColor = JollibeeTheme.MenuBackDark,
                Padding = new Padding(18, 6, 18, 6)
            };
            actions.Controls.Add(CreateChangePasswordButton());
            actions.Controls.Add(CreateLogoutButton());
            footer.Controls.Add(actions);
            return footer;
        }

        private Button CreateChangePasswordButton()
        {
            return CreateFooterButton("Đổi mật khẩu", MoDoiMatKhau);
        }

        private void SetActiveMenuButton(Button selectedButton)
        {
            if (activeMenuButton != null && !activeMenuButton.IsDisposed)
            {
                activeMenuButton.BackColor = JollibeeTheme.MenuBack;
                activeMenuButton.ForeColor = JollibeeTheme.White;
                activeMenuButton.FlatAppearance.MouseOverBackColor = JollibeeTheme.MenuHover;
            }

            activeMenuButton = selectedButton;
            activeMenuButton.BackColor = JollibeeTheme.MenuActive;
            activeMenuButton.ForeColor = JollibeeTheme.DarkRed;
            activeMenuButton.FlatAppearance.MouseOverBackColor = JollibeeTheme.MenuActive;
        }

        private void SetActiveMenuByModuleKey(string moduleKey)
        {
            foreach (Control control in pnlMenuItems.Controls)
            {
                Button button = control as Button;
                if (button != null && (button.Tag as string) == moduleKey)
                {
                    SetActiveMenuButton(button);
                    return;
                }
            }
        }

        private void pnlMenuItems_SizeChanged(object sender, EventArgs e)
        {
            foreach (Control control in pnlMenuItems.Controls)
            {
                Button button = control as Button;
                if (button != null)
                    button.Width = GetMenuButtonWidth();
            }
        }

        private int GetMenuButtonWidth()
        {
            int width = pnlMenuItems != null ? pnlMenuItems.ClientSize.Width : pnlMenu.Width;
            if (width <= 0)
                width = pnlMenu.Width;

            return Math.Max(180, width - 20);
        }

        private void DangXuatKhoiHeThong()
        {
            DangXuat = true;
            AppSession.CurrentUser = null;
            Close();
        }

        private void MoDoiMatKhau()
        {
            using (frmDoiMatKhau form = new frmDoiMatKhau(nguoiDung))
            {
                form.ShowDialog(this);
            }
        }

        private string BuildUserInfo()
        {
            if (nguoiDung.LaAdmin)
                return "Quản trị hệ thống";

            return nguoiDung.TenVaiTro ?? "Người dùng";
        }

        private ET_NguoiDungDangNhap TaoNguoiDungAdminTest()
        {
            return new ET_NguoiDungDangNhap
            {
                TenDangNhap = "admin-test",
                TenNhanVien = "Admin test",
                TenVaiTro = "Admin",
                NhomVaiTro = "Admin",
                MaChiNhanh = 0,
                TenChiNhanh = "Toàn hệ thống"
            };
        }

        private void ShowModule(string moduleName, Func<UserControl> moduleFactory)
        {
            UserControl module = null;

            try
            {
                module = moduleFactory();

                pnlContent.SuspendLayout();
                pnlContent.Controls.Clear();

                module.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(module);
            }
            catch (Exception ex)
            {
                if (module != null)
                    module.Dispose();

                ShowModuleError(moduleName, ex);
            }
            finally
            {
                pnlContent.ResumeLayout();
            }
        }

        private void ShowModuleError(string moduleName, Exception ex)
        {
            pnlContent.SuspendLayout();
            pnlContent.Controls.Clear();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = JollibeeTheme.White,
                Padding = new Padding(28)
            };

            Label title = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = "Không thể mở màn hình " + moduleName,
                ForeColor = JollibeeTheme.DarkRed,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            TextBox detail = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text = ex.ToString()
            };

            panel.Controls.Add(detail);
            panel.Controls.Add(title);
            pnlContent.Controls.Add(panel);
            JollibeeTheme.Apply(panel);
            pnlContent.ResumeLayout();
        }

        private void ShowAccessDenied(string moduleKey)
        {
            pnlContent.SuspendLayout();
            pnlContent.Controls.Clear();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = JollibeeTheme.White,
                Padding = new Padding(28)
            };

            Label title = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = "Không có quyền mở màn hình " + GetModuleDisplayName(moduleKey),
                ForeColor = JollibeeTheme.DarkRed,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label detail = new Label
            {
                Dock = DockStyle.Top,
                Height = 56,
                Text = "Vai trò hiện tại: " + (nguoiDung.TenVaiTro ?? "") + ". Vui lòng đăng nhập bằng tài khoản có quyền phù hợp nếu cần truy cập màn hình này.",
                ForeColor = JollibeeTheme.Text,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };

            panel.Controls.Add(detail);
            panel.Controls.Add(title);
            pnlContent.Controls.Add(panel);
            JollibeeTheme.Apply(panel);
            pnlContent.ResumeLayout();
        }
    }
}
