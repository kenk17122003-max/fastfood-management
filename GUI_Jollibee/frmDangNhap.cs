using System;
using System.Drawing;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class frmDangNhap : Form
    {
        private readonly TextBox txtTenDangNhap;
        private readonly TextBox txtMatKhau;
        private readonly Label lblThongBao;
        private readonly Button btnDangNhap;
        private readonly Button btnThoat;
        private readonly CheckBox chkHienMatKhau;
        private readonly BUS_PhanQuyen bus = new BUS_PhanQuyen();

        public ET_NguoiDungDangNhap NguoiDungDangNhap { get; private set; }

        public frmDangNhap()
        {
            Text = "Đăng nhập hệ thống Jollibee";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 540);
            BackColor = Color.FromArgb(252, 248, 247);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 155,
                BackColor = Color.FromArgb(220, 0, 0),
                Padding = new Padding(26, 24, 26, 18)
            };

            Label title = new Label
            {
                Dock = DockStyle.Top,
                Height = 45,
                Text = "JOLLIBEE",
                ForeColor = Color.FromArgb(255, 246, 40),
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label subtitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Text = "Đăng nhập để mở đúng màn hình theo vai trò",
                ForeColor = JollibeeTheme.White,
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label badge = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Text = "QUẢN LÝ CHUỖI CỬA HÀNG",
                ForeColor = Color.FromArgb(255, 235, 235),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            header.Controls.Add(badge);

            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                Padding = new Padding(28, 22, 28, 18),
                BackColor = Color.FromArgb(252, 248, 247)
            };

            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label lblTenDangNhap = CreateLabel("TÊN ĐĂNG NHẬP");
            TextBox txtTenDangNhapLocal;
            Panel userInput = CreateInputBox(out txtTenDangNhapLocal, false);
            txtTenDangNhap = txtTenDangNhapLocal;
            JollibeeTheme.SetHint(txtTenDangNhap, "Nhập tên đăng nhập");

            Label lblMatKhau = CreateLabel("MẬT KHẨU");
            TextBox txtMatKhauLocal;
            Panel passwordInput = CreateInputBox(out txtMatKhauLocal, true);
            txtMatKhau = txtMatKhauLocal;
            JollibeeTheme.SetHint(txtMatKhau, "Nhập mật khẩu");

            chkHienMatKhau = new CheckBox
            {
                Dock = DockStyle.Fill,
                Text = "Hiện mật khẩu",
                ForeColor = Color.FromArgb(92, 68, 60),
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, 2)
            };
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;

            lblThongBao = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = JollibeeTheme.DarkRed,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 4, 0, 0),
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold)
            };

            TableLayoutPanel buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(0, 8, 0, 4)
            };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            btnThoat = CreateButton("Thoát", false);
            btnThoat.Click += (sender, e) => Close();

            btnDangNhap = CreateButton("Đăng nhập", true);
            btnDangNhap.Click += btnDangNhap_Click;
            btnDangNhap.Enabled = false;

            buttons.Controls.Add(btnThoat, 0, 0);
            buttons.Controls.Add(btnDangNhap, 1, 0);

            Label footer = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Hệ thống quản lý nội bộ Jollibee © 2026",
                ForeColor = Color.FromArgb(170, 170, 170),
                Font = new Font("Segoe UI", 7.75F, FontStyle.Regular),
                TextAlign = ContentAlignment.BottomCenter,
                Padding = new Padding(0, 0, 0, 6)
            };

            txtTenDangNhap.TextChanged += Input_TextChanged;
            txtMatKhau.TextChanged += Input_TextChanged;
            JollibeeTheme.MakeLabelDpiSafe(title, 45);
            JollibeeTheme.MakeLabelDpiSafe(subtitle, 30);
            JollibeeTheme.MakeLabelDpiSafe(badge, 30);
            JollibeeTheme.MakeLabelDpiSafe(lblThongBao, 40);
            JollibeeTheme.MakeLabelDpiSafe(footer, 32);

            form.Controls.Add(lblTenDangNhap, 0, 0);
            form.Controls.Add(userInput, 0, 1);
            form.Controls.Add(lblMatKhau, 0, 3);
            form.Controls.Add(passwordInput, 0, 4);
            form.Controls.Add(chkHienMatKhau, 0, 5);
            form.Controls.Add(buttons, 0, 6);
            form.Controls.Add(lblThongBao, 0, 7);
            form.Controls.Add(footer, 0, 8);

            Controls.Add(form);
            Controls.Add(header);

            AcceptButton = btnDangNhap;
            CancelButton = btnThoat;

            txtTenDangNhap.Focus();
        }

        private Label CreateLabel(string text)
        {
            Label label = new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                ForeColor = Color.FromArgb(92, 68, 60),
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            };
            JollibeeTheme.MakeLabelDpiSafe(label, 28);
            return label;
        }

        private Panel CreateInputBox(out TextBox textBox, bool password)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(45, 45, 43),
                Padding = new Padding(10, 8, 10, 6),
                Margin = new Padding(0, 2, 0, 6)
            };

            textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                BackColor = Color.FromArgb(45, 45, 43),
                ForeColor = JollibeeTheme.White,
                PasswordChar = password ? '*' : '\0'
            };

            panel.Controls.Add(textBox);
            return panel;
        }

        private Button CreateButton(string text, bool primary)
        {
            Button button = new Button
            {
                Dock = DockStyle.Fill,
                Height = 38,
                Text = text,
                Margin = primary ? new Padding(6, 3, 0, 3) : new Padding(0, 3, 6, 3),
                BackColor = primary ? JollibeeTheme.Red : JollibeeTheme.White,
                ForeColor = primary ? JollibeeTheme.White : Color.FromArgb(160, 160, 160),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderColor = primary ? Color.FromArgb(255, 215, 215) : Color.FromArgb(235, 235, 235);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = primary ? JollibeeTheme.DarkRed : Color.FromArgb(250, 250, 250);
            button.FlatAppearance.MouseDownBackColor = primary ? JollibeeTheme.DarkRed : Color.FromArgb(245, 245, 245);
            return button;
        }

        private void Input_TextChanged(object sender, EventArgs e)
        {
            lblThongBao.Text = "";
            UpdateLoginButtonState();
        }

        private void UpdateLoginButtonState()
        {
            bool canLogin = !string.IsNullOrWhiteSpace(txtTenDangNhap.Text) &&
                            !string.IsNullOrWhiteSpace(txtMatKhau.Text);
            btnDangNhap.Enabled = canLogin;
            btnDangNhap.BackColor = canLogin ? JollibeeTheme.Red : Color.FromArgb(255, 250, 250);
            btnDangNhap.ForeColor = canLogin ? JollibeeTheme.White : Color.FromArgb(220, 190, 190);
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = chkHienMatKhau.Checked ? '\0' : '*';
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                btnDangNhap.Enabled = false;
                lblThongBao.Text = "";

                string thongBao;
                ET_NguoiDungDangNhap nguoiDung = bus.DangNhap(
                    txtTenDangNhap.Text,
                    txtMatKhau.Text,
                    out thongBao);

                if (nguoiDung == null)
                {
                    lblThongBao.Text = thongBao;
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                    return;
                }

                NguoiDungDangNhap = nguoiDung;
                AppSession.CurrentUser = nguoiDung;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblThongBao.Text = "Không thể đăng nhập. Kiểm tra kết nối dữ liệu hoặc tài khoản.";
                MessageBox.Show(ex.Message, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateLoginButtonState();
            }
        }
    }
}
