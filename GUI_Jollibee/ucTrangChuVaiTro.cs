using System;
using System.Collections.Generic;
using System.Drawing;
using BUS_Jollibee;
using System.Windows.Forms;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class ucTrangChuVaiTro : UserControl
    {
        private readonly BUS_BaoCaoKPI busBaoCao = new BUS_BaoCaoKPI();
        private readonly ET_NguoiDungDangNhap nguoiDung;
        private readonly Action<string> openModule;
        private Panel scrollHost;
        private TableLayoutPanel rootLayout;
        private TableLayoutPanel metricGrid;
        private TableLayoutPanel actionGrid;
        private readonly ToolTip metricTooltip = new ToolTip();

        public ucTrangChuVaiTro(ET_NguoiDungDangNhap nguoiDung, Action<string> openModule)
        {
            this.nguoiDung = nguoiDung;
            this.openModule = openModule;
            InitializeComponent();
            BuildLayout();
            JollibeeTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScroll = false;
            Name = "ucTrangChuVaiTro";
            Size = new Size(1100, 680);
            BackColor = Color.FromArgb(244, 244, 244);
            Resize += ucTrangChuVaiTro_Resize;
            ResumeLayout(false);
        }

        private void BuildLayout()
        {
            Controls.Clear();

            scrollHost = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(244, 244, 244)
            };

            rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                RowCount = 5,
                ColumnCount = 1,
                Padding = new Padding(24, 26, 24, 28),
                BackColor = Color.FromArgb(244, 244, 244)
            };
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            rootLayout.Controls.Add(CreateScopePanel(), 0, 0);
            rootLayout.Controls.Add(CreateSectionLabel("THỐNG KÊ NHANH"), 0, 1);
            rootLayout.Controls.Add(CreateMetricPanel(), 0, 2);
            rootLayout.Controls.Add(CreateSectionLabel("CÁC MODULE QUẢN LÝ"), 0, 3);
            rootLayout.Controls.Add(CreateActionGrid(), 0, 4);

            scrollHost.Controls.Add(rootLayout);
            Controls.Add(scrollHost);
            AdjustRootWidth();
        }

        private void ucTrangChuVaiTro_Resize(object sender, EventArgs e)
        {
            AdjustRootWidth();
        }

        private void AdjustRootWidth()
        {
            if (scrollHost == null || rootLayout == null)
                return;

            int verticalScrollAllowance = SystemInformation.VerticalScrollBarWidth + 4;
            rootLayout.Width = Math.Max(980, scrollHost.ClientSize.Width - verticalScrollAllowance);
        }

        private Control CreateScopePanel()
        {
            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

            panel.Controls.Add(CreateInfoBox("NGƯỜI DÙNG", nguoiDung != null ? nguoiDung.TenNhanVien : "Admin Test"), 0, 0);
            panel.Controls.Add(CreateInfoBox("VAI TRÒ", nguoiDung != null ? nguoiDung.TenVaiTro : "Admin"), 1, 0);
            panel.Controls.Add(CreateInfoBox("PHẠM VI", GetScopeText()), 2, 0);
            return panel;
        }

        private Control CreateActionGrid()
        {
            List<ActionItem> actions = GetActions();
            int columns = 3;
            int rows = (int)Math.Ceiling(actions.Count / (double)columns);

            actionGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = columns,
                RowCount = Math.Max(1, rows),
                AutoScroll = false,
                AutoSize = true,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            actionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            actionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            actionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            for (int i = 0; i < actionGrid.RowCount; i++)
                actionGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 146F));

            for (int i = 0; i < actions.Count; i++)
            {
                actionGrid.Controls.Add(CreateActionCard(actions[i]), i % columns, i / columns);
            }

            return actionGrid;
        }

        private Control CreateInfoBox(string title, string value)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = JollibeeTheme.Surface,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0),
                Padding = new Padding(16, 12, 16, 10)
            };

            Label titleLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                Text = title,
                TextAlign = ContentAlignment.BottomLeft,
                ForeColor = Color.FromArgb(150, 150, 150),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                AutoEllipsis = true
            };

            Label valueLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = value,
                TextAlign = ContentAlignment.TopLeft,
                ForeColor = Color.FromArgb(40, 40, 40),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoEllipsis = true
            };

            panel.Controls.Add(valueLabel);
            panel.Controls.Add(titleLabel);
            return panel;
        }

        private Control CreateMetricPanel()
        {
            metricGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            for (int i = 0; i < 6; i++)
                metricGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));

            List<MetricItem> metrics = GetMetrics();
            for (int i = 0; i < metrics.Count && i < 6; i++)
                metricGrid.Controls.Add(CreateMetricCard(metrics[i]), i, 0);

            return metricGrid;
        }

        private Control CreateMetricCard(MetricItem item)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = JollibeeTheme.Surface,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0),
                Padding = new Padding(12, 12, 12, 10)
            };

            Label title = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                Text = item.Title,
                ForeColor = Color.FromArgb(140, 140, 140),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Label value = new Label
            {
                Dock = DockStyle.Fill,
                Text = item.Value,
                ForeColor = item.Highlight ? Color.FromArgb(210, 0, 0) : Color.FromArgb(40, 40, 40),
                Font = new Font("Segoe UI", item.Value.Length > 16 ? 12.5F : 15F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Label note = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 24,
                Text = item.Note,
                ForeColor = Color.FromArgb(170, 170, 170),
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            panel.Controls.Add(value);
            panel.Controls.Add(note);
            panel.Controls.Add(title);
            metricTooltip.SetToolTip(value, item.Value);
            metricTooltip.SetToolTip(panel, item.Value);
            return panel;
        }

        private Control CreateActionCard(ActionItem item)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = JollibeeTheme.Surface,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0),
                Padding = new Padding(16, 14, 16, 14)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            Label title = new Label
            {
                Dock = DockStyle.Fill,
                Text = item.Title,
                ForeColor = Color.FromArgb(210, 0, 0),
                Font = new Font("Segoe UI", 10.25F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Label desc = new Label
            {
                Dock = DockStyle.Fill,
                Text = item.Description,
                ForeColor = Color.FromArgb(120, 120, 120),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                TextAlign = ContentAlignment.TopLeft,
                AutoEllipsis = false,
                UseCompatibleTextRendering = false
            };

            Button button = new Button
            {
                Dock = DockStyle.Right,
                Width = 78,
                Text = "Mở",
                Tag = item.ModuleKey,
                Margin = new Padding(0, 5, 0, 0)
            };
            button.Click += (sender, e) => openModule?.Invoke((string)((Button)sender).Tag);

            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(desc, 0, 1);
            layout.Controls.Add(button, 0, 2);
            panel.Controls.Add(layout);
            return panel;
        }

        private Control CreateSectionLabel(string text)
        {
            Label label = new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                ForeColor = Color.FromArgb(150, 150, 150),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(0, 0, 0, 6)
            };
            return label;
        }

        private List<MetricItem> GetMetrics()
        {
            try
            {
                int maChiNhanh = GetScopedBranch();
                DateTime today = DateTime.Today;
                DateTime monthStart = new DateTime(today.Year, today.Month, 1);
                ET_BaoCaoTongQuan todayReport = busBaoCao.LayTongQuan(today, today, maChiNhanh);
                ET_BaoCaoTongQuan monthReport = busBaoCao.LayTongQuan(monthStart, today, maChiNhanh);
                List<ET_TonKhoCanhBao> tonKhoCanhBao = busBaoCao.LayTonKhoCanhBao(maChiNhanh, 10);
                List<ET_BaoCaoChiNhanh> chiNhanh = busBaoCao.LayBaoCaoChiNhanh(monthStart, today, maChiNhanh);
                List<ET_TopSanPhamBanChay> topSanPham = busBaoCao.LayTopSanPham(monthStart, today, maChiNhanh, 1);

                string topChiNhanh = chiNhanh.Count > 0 ? chiNhanh[0].TenChiNhanh : "Chưa có";
                string topMon = topSanPham.Count > 0 ? topSanPham[0].TenSanPham : "Chưa có";

                if (nguoiDung != null && nguoiDung.LaNhanVien && !nguoiDung.LaQuanLyChiNhanh && !nguoiDung.LaAdmin)
                {
                    return new List<MetricItem>
                    {
                        new MetricItem("Đơn hôm nay", todayReport.SoDon.ToString("N0"), "Trong chi nhánh", true),
                        new MetricItem("Hoàn tất", todayReport.SoDonHoanThanh.ToString("N0"), "Đơn đã xong", false),
                        new MetricItem("Doanh thu hôm nay", todayReport.DoanhThu.ToString("N0"), "Đã thanh toán", true),
                        new MetricItem("Món nổi bật", topMon, "Theo tháng", false),
                        new MetricItem("Thanh toán tiệc", "Có thể xử lý", "Trong Tiệc sinh nhật", false),
                        new MetricItem("Lịch làm việc", "Cá nhân", "Xem trong Lịch cá nhân", false)
                    };
                }

                if (nguoiDung != null && nguoiDung.LaQuanLyChiNhanh)
                {
                    return new List<MetricItem>
                    {
                        new MetricItem("Doanh thu hôm nay", todayReport.DoanhThu.ToString("N0"), "Chi nhánh", true),
                        new MetricItem("Đơn hôm nay", todayReport.SoDon.ToString("N0"), "Tất cả trạng thái", false),
                        new MetricItem("Doanh thu tháng", monthReport.DoanhThu.ToString("N0"), "Chi nhánh", true),
                        new MetricItem("Lợi nhuận tạm", monthReport.LoiNhuanTamTinh.ToString("N0"), "Doanh thu - chi phí", false),
                        new MetricItem("Tồn kho cảnh báo", tonKhoCanhBao.Count.ToString("N0"), "Nguyên liệu thấp", tonKhoCanhBao.Count > 0),
                        new MetricItem("Top sản phẩm", topMon, "Theo tháng", false)
                    };
                }

                return new List<MetricItem>
                {
                    new MetricItem("Doanh thu hôm nay", todayReport.DoanhThu.ToString("N0"), "Toàn chuỗi", true),
                    new MetricItem("Đơn hôm nay", todayReport.SoDon.ToString("N0"), "Tất cả chi nhánh", false),
                    new MetricItem("Doanh thu tháng", monthReport.DoanhThu.ToString("N0"), "Toàn chuỗi", true),
                    new MetricItem("Lợi nhuận tạm", monthReport.LoiNhuanTamTinh.ToString("N0"), "Doanh thu - chi phí", false),
                    new MetricItem("Chi nhánh dẫn đầu", topChiNhanh, "Theo doanh thu tháng", false),
                    new MetricItem("Tồn kho cảnh báo", tonKhoCanhBao.Count.ToString("N0"), "Toàn chuỗi", tonKhoCanhBao.Count > 0)
                };
            }
            catch
            {
                return new List<MetricItem>
                {
                    new MetricItem("Doanh thu hôm nay", "0", "Chưa tải được dữ liệu", true),
                    new MetricItem("Đơn hôm nay", "0", "Kiểm tra kết nối DB", false),
                    new MetricItem("Doanh thu tháng", "0", "Chưa tải được dữ liệu", true),
                    new MetricItem("Lợi nhuận tạm", "0", "Chưa tải được dữ liệu", false),
                    new MetricItem("Tồn kho cảnh báo", "0", "Chưa tải được dữ liệu", false),
                    new MetricItem("Trạng thái", "Offline", "Mở Báo cáo để kiểm tra", true)
                };
            }
        }

        private int GetScopedBranch()
        {
            if (nguoiDung == null || nguoiDung.LaAdmin)
                return 0;

            return nguoiDung.MaChiNhanh;
        }

        private List<ActionItem> GetActions()
        {
            if (nguoiDung != null && nguoiDung.LaAdmin)
            {
                return new List<ActionItem>
                {
                    new ActionItem("Chi nhánh", "Quản lý chi nhánh, trạng thái và dữ liệu nền toàn chuỗi.", "ChiNhanh"),
                    new ActionItem("Nhân viên & tài khoản", "Quản lý nhân viên, tài khoản đăng nhập và vai trò.", "NhanVien"),
                    new ActionItem("Thực đơn", "Quản lý danh mục, món ăn, combo, tùy chọn và định mức.", "ThucDon"),
                    new ActionItem("Khuyến mãi & voucher", "Quản lý khuyến mãi, mã voucher và lịch sử sử dụng.", "KhuyenMai"),
                    new ActionItem("Khách hàng", "Xem dữ liệu khách hàng, hạng thành viên và điểm tích lũy.", "KhachHang"),
                    new ActionItem("Kho tổng", "Quản lý kho tổng, duyệt yêu cầu và xuất kho cho chi nhánh.", "Kho")
                };
            }

            if (nguoiDung != null && nguoiDung.LaQuanLyChiNhanh)
            {
                return new List<ActionItem>
                {
                    new ActionItem("Đơn hàng chi nhánh", "Theo dõi và xử lý đơn hàng trong chi nhánh.", "DonHang"),
                    new ActionItem("Khách hàng", "Tra cứu khách hàng, điểm tích lũy và lịch sử đơn.", "KhachHang"),
                    new ActionItem("Tiệc sinh nhật", "Tạo và cập nhật phiếu đặt tiệc tại chi nhánh.", "TiecSinhNhat"),
                    new ActionItem("Vận hành chi nhánh", "Quản lý ca làm, phân công và chi phí vận hành.", "VanHanh"),
                    new ActionItem("Kho chi nhánh", "Xem tồn kho, tạo yêu cầu và theo dõi xuất kho.", "Kho"),
                    new ActionItem("Báo cáo chi nhánh", "Theo dõi doanh thu, trạng thái đơn và tồn kho.", "BaoCao")
                };
            }

            return new List<ActionItem>
            {
                new ActionItem("Đơn hàng", "Tạo đơn, xử lý trạng thái và ghi nhận thanh toán.", "DonHang"),
                new ActionItem("Khách hàng", "Tra cứu khách hàng, điểm tích lũy và lịch sử.", "KhachHang"),
                new ActionItem("Tiệc sinh nhật", "Thanh toán gói tiệc theo phiếu đã tạo.", "TiecSinhNhat"),
                new ActionItem("Lịch cá nhân", "Xem lịch phân công, ca làm và trạng thái ca.", "VanHanh"),
                new ActionItem("Thực đơn", "Tra cứu món ăn, combo, giá bán và tùy chọn.", "ThucDon")
            };
        }

        private string GetScopeText()
        {
            if (nguoiDung == null || nguoiDung.LaAdmin)
                return "Toàn hệ thống";

            return string.IsNullOrWhiteSpace(nguoiDung.TenChiNhanh) ? "Chi nhánh hiện tại" : nguoiDung.TenChiNhanh;
        }

        private class ActionItem
        {
            public ActionItem(string title, string description, string moduleKey)
            {
                Title = title;
                Description = description;
                ModuleKey = moduleKey;
            }

            public string Title { get; private set; }
            public string Description { get; private set; }
            public string ModuleKey { get; private set; }
        }

        private class MetricItem
        {
            public MetricItem(string title, string value, string note, bool highlight)
            {
                Title = title;
                Value = value;
                Note = note;
                Highlight = highlight;
            }

            public string Title { get; private set; }
            public string Value { get; private set; }
            public string Note { get; private set; }
            public bool Highlight { get; private set; }
        }
    }
}
