using System;
using System.Drawing;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class frmDoiMatKhau : Form
    {
        private readonly ET_NguoiDungDangNhap nguoiDung;
        private readonly BUS_PhanQuyen bus = new BUS_PhanQuyen();
        private readonly TextBox txtMatKhauCu;
        private readonly TextBox txtMatKhauMoi;
        private readonly TextBox txtXacNhanMatKhau;
        private readonly Label lblThongBao;

        public frmDoiMatKhau(ET_NguoiDungDangNhap nguoiDung)
        {
            this.nguoiDung = nguoiDung;

            Text = "Đổi mật khẩu";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 360);
            BackColor = JollibeeTheme.White;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = JollibeeTheme.Red,
                Padding = new Padding(24, 14, 24, 10)
            };

            Label title = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Text = "Đổi mật khẩu",
                ForeColor = JollibeeTheme.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Tài khoản: " + (nguoiDung != null ? nguoiDung.TenDangNhap : ""),
                ForeColor = JollibeeTheme.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            JollibeeTheme.MakeLabelDpiSafe(title, 34);
            JollibeeTheme.MakeLabelDpiSafe(subtitle, 34);

            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                Padding = new Padding(34, 22, 34, 22),
                BackColor = JollibeeTheme.White
            };

            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtMatKhauCu = CreatePasswordBox("Nhập mật khẩu hiện tại");
            txtMatKhauMoi = CreatePasswordBox("Nhập mật khẩu mới");
            txtXacNhanMatKhau = CreatePasswordBox("Nhập lại mật khẩu mới");

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0)
            };

            Button btnLuu = CreateButton("Lưu", 104, JollibeeTheme.Red);
            btnLuu.Click += btnLuu_Click;

            Button btnDong = CreateButton("Đóng", 92, Color.FromArgb(120, 120, 120));
            btnDong.Click += (sender, e) => Close();

            buttons.Controls.Add(btnLuu);
            buttons.Controls.Add(btnDong);

            lblThongBao = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = JollibeeTheme.DarkRed,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            form.Controls.Add(CreateLabel("Mật khẩu hiện tại"), 0, 0);
            form.Controls.Add(txtMatKhauCu, 0, 1);
            form.Controls.Add(CreateLabel("Mật khẩu mới"), 0, 3);
            form.Controls.Add(txtMatKhauMoi, 0, 4);
            form.Controls.Add(CreateLabel("Xác nhận mật khẩu mới"), 0, 5);
            form.Controls.Add(txtXacNhanMatKhau, 0, 6);
            form.Controls.Add(buttons, 0, 7);
            form.Controls.Add(lblThongBao, 0, 8);

            Controls.Add(form);
            Controls.Add(header);

            AcceptButton = btnLuu;
            CancelButton = btnDong;
            JollibeeTheme.Apply(form);
            txtMatKhauCu.Focus();
        }

        private Label CreateLabel(string text)
        {
            Label label = new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                ForeColor = JollibeeTheme.Text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            };
            JollibeeTheme.MakeLabelDpiSafe(label, 30);
            return label;
        }

        private TextBox CreatePasswordBox(string hint)
        {
            TextBox textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*',
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = JollibeeTheme.InputBack
            };

            JollibeeTheme.SetHint(textBox, hint);
            return textBox;
        }

        private Button CreateButton(string text, int width, Color backColor)
        {
            Button button = new Button
            {
                Width = width,
                Height = 32,
                Text = text,
                Margin = new Padding(8, 0, 0, 0),
                BackColor = backColor,
                ForeColor = JollibeeTheme.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderColor = JollibeeTheme.DarkRed;
            button.FlatAppearance.BorderSize = 1;
            return button;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string thongBao;
                bool kq = bus.DoiMatKhau(
                    nguoiDung != null ? nguoiDung.TenDangNhap : "",
                    txtMatKhauCu.Text,
                    txtMatKhauMoi.Text,
                    txtXacNhanMatKhau.Text,
                    out thongBao);

                lblThongBao.ForeColor = kq ? Color.ForestGreen : JollibeeTheme.DarkRed;
                lblThongBao.Text = thongBao;

                if (kq)
                {
                    MessageBox.Show(thongBao, "Đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                lblThongBao.ForeColor = JollibeeTheme.DarkRed;
                lblThongBao.Text = "Không thể đổi mật khẩu. Kiểm tra kết nối dữ liệu.";
                MessageBox.Show(ex.Message, "Lỗi đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
