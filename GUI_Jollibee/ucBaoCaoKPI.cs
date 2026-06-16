using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BUS_Jollibee;
using ET_Jollibee;

namespace GUI_Jollibee
{
    public class ucBaoCaoKPI : UserControl
    {
        private readonly BUS_BaoCaoKPI bus = new BUS_BaoCaoKPI();
        private readonly int maChiNhanhGioiHan;

        private ComboBox cboChiNhanh;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private NumericUpDown numNguongTon;
        private Label lblDoanhThu;
        private Label lblChiPhi;
        private Label lblLoiNhuan;
        private Label lblSoDon;
        private Label lblDonHoanThanh;
        private Label lblGiaTriTB;
        private Label lblThongBao;
        private DataGridView dgvDoanhThuNgay;
        private DataGridView dgvChiNhanh;
        private DataGridView dgvChiPhi;
        private TabControl tabsBaoCao;
        private FlowLayoutPanel summaryFlow;

        public ucBaoCaoKPI()
            : this(0)
        {
        }

        public ucBaoCaoKPI(int maChiNhanhGioiHan)
        {
            this.maChiNhanhGioiHan = maChiNhanhGioiHan;
            InitializeComponent();
            BuildLayout();
            JollibeeTheme.Apply(this);

            if (!IsInDesignMode())
                TryLoad();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScroll = true;
            AutoScrollMinSize = new Size(840, 640);
            Name = "ucBaoCaoKPI";
            Size = new Size(1180, 700);
            ResumeLayout(false);
        }

        private bool IsInDesignMode()
        {
            return System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode;
        }

        private void BuildLayout()
        {
            Controls.Clear();

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                RowCount = 4,
                Padding = new Padding(18),
                BackColor = JollibeeTheme.White
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 156F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 390F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

            root.Controls.Add(CreateFilterPanel(), 0, 0);
            root.Controls.Add(CreateSummaryPanel(), 0, 1);
            root.Controls.Add(CreateTabs(), 0, 2);

            lblThongBao = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = JollibeeTheme.DarkRed,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            root.Controls.Add(lblThongBao, 0, 3);

            Controls.Add(root);
            Resize += (sender, e) => ResizeSummaryItems();
        }

        private Control CreateFilterPanel()
        {
            Panel group = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = JollibeeTheme.Surface,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(14)
            };

            Label title = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Text = "Bộ lọc báo cáo",
                ForeColor = JollibeeTheme.DarkRed,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Padding = new Padding(0, 8, 0, 0)
            };
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = false,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight
            };

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.None,
                AutoSize = true,
                AutoScroll = false,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Anchor = AnchorStyles.None
            };

            cboChiNhanh = CreateComboBox(210);
            dtpTuNgay = CreateDatePicker();
            dtpDenNgay = CreateDatePicker();
            numNguongTon = new NumericUpDown
            {
                Width = 90,
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 100000,
                Value = 10,
                Margin = new Padding(4)
            };

            DateTime today = DateTime.Today;
            dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1);
            dtpDenNgay.Value = today;

            filters.Controls.AddRange(new Control[]
            {
                CreateFilterField("Chi nhánh", cboChiNhanh),
                CreateFilterField("Từ ngày", dtpTuNgay),
                CreateFilterField("Đến ngày", dtpDenNgay),
                CreateFilterField("Ngưỡng tồn", numNguongTon)
            });

            actions.Controls.AddRange(new Control[]
            {
                CreateButton("Tải báo cáo", btnTaiBaoCao_Click),
                CreateButton("Làm mới", btnLamMoi_Click),
                CreateButton("Xem report", btnXemReport_Click)
            });

            content.Controls.Add(filters, 0, 0);
            content.Controls.Add(actions, 0, 1);

            group.Controls.Add(content);
            group.Controls.Add(title);
            return group;
        }

        private Control CreateSummaryPanel()
        {
            summaryFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 12, 0, 0)
            };

            lblDoanhThu = CreateMetricLabel("Doanh thu", "0");
            lblChiPhi = CreateMetricLabel("Chi phí", "0");
            lblLoiNhuan = CreateMetricLabel("Lợi nhuận tạm", "0");
            lblSoDon = CreateMetricLabel("Số đơn", "0");
            lblDonHoanThanh = CreateMetricLabel("Hoàn tất", "0");
            lblGiaTriTB = CreateMetricLabel("TB/đơn", "0");

            summaryFlow.Controls.Add(WrapMetric(lblDoanhThu));
            summaryFlow.Controls.Add(WrapMetric(lblChiPhi));
            summaryFlow.Controls.Add(WrapMetric(lblLoiNhuan));
            summaryFlow.Controls.Add(WrapMetric(lblSoDon));
            summaryFlow.Controls.Add(WrapMetric(lblDonHoanThanh));
            summaryFlow.Controls.Add(WrapMetric(lblGiaTriTB));
            ResizeSummaryItems();
            return summaryFlow;
        }

        private Control CreateTabs()
        {
            tabsBaoCao = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(8, 4)
            };

            dgvDoanhThuNgay = CreateGrid();
            dgvChiNhanh = CreateGrid();
            dgvChiPhi = CreateGrid();

            tabsBaoCao.TabPages.Add(CreateTab("Doanh thu ngày", dgvDoanhThuNgay));
            tabsBaoCao.TabPages.Add(CreateTab("KPI chi nhánh", dgvChiNhanh));
            tabsBaoCao.TabPages.Add(CreateTab("Chi phí vận hành", dgvChiPhi));
            return tabsBaoCao;
        }

        private TabPage CreateTab(string title, Control content)
        {
            TabPage page = new TabPage(title);
            content.Dock = DockStyle.Fill;
            page.Controls.Add(content);
            return page;
        }

        private void TryLoad()
        {
            try
            {
                LoadChiNhanh();
                LoadBaoCao();
                SetMessage("");
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi tải báo cáo: " + ex.Message);
            }
        }

        private void LoadChiNhanh()
        {
            List<ET_ComboChiNhanh> list = new List<ET_ComboChiNhanh>
            {
                new ET_ComboChiNhanh { MaChiNhanh = 0, TenChiNhanh = "Tất cả chi nhánh" }
            };
            list.AddRange(bus.LayDanhSachChiNhanh());

            if (maChiNhanhGioiHan > 0)
                list = list.FindAll(x => x.MaChiNhanh == maChiNhanhGioiHan);

            cboChiNhanh.DataSource = list;
            cboChiNhanh.DisplayMember = "TenChiNhanh";
            cboChiNhanh.ValueMember = "MaChiNhanh";
            cboChiNhanh.Enabled = maChiNhanhGioiHan <= 0;
        }

        private void LoadBaoCao()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            int maChiNhanh = GetSelectedChiNhanh();
            decimal nguongTon = numNguongTon.Value;

            ET_BaoCaoTongQuan tongQuan = bus.LayTongQuan(tuNgay, denNgay, maChiNhanh);
            SetSummary(tongQuan);

            dgvDoanhThuNgay.DataSource = bus.LayDoanhThuTheoNgay(tuNgay, denNgay, maChiNhanh);
            ConfigureDoanhThuNgayGrid();

            dgvChiNhanh.DataSource = bus.LayBaoCaoChiNhanh(tuNgay, denNgay, maChiNhanh);
            ConfigureChiNhanhGrid();

            dgvChiPhi.DataSource = bus.LayChiPhiVanHanh(tuNgay, denNgay, maChiNhanh);
            ConfigureChiPhiGrid();
        }

        private void SetSummary(ET_BaoCaoTongQuan item)
        {
            lblDoanhThu.Text = "Doanh thu\n" + item.DoanhThu.ToString("N0");
            lblChiPhi.Text = "Chi phí\n" + item.ChiPhiVanHanh.ToString("N0");
            lblLoiNhuan.Text = "Lợi nhuận tạm\n" + item.LoiNhuanTamTinh.ToString("N0");
            lblSoDon.Text = "Số đơn\n" + item.SoDon.ToString("N0");
            lblDonHoanThanh.Text = "Hoàn tất\n" + item.SoDonHoanThanh.ToString("N0");
            lblGiaTriTB.Text = "TB/đơn\n" + item.GiaTriDonTrungBinh.ToString("N0");
        }

        private void ConfigureDoanhThuNgayGrid()
        {
            SetColumn(dgvDoanhThuNgay, "Ngay", "Ngày", 120, "dd/MM/yyyy");
            SetColumn(dgvDoanhThuNgay, "SoDon", "Số đơn", 90, "N0");
            SetColumn(dgvDoanhThuNgay, "DoanhThu", "Doanh thu", 140, "N0");
            FillGridWidth(dgvDoanhThuNgay);
        }

        private void ConfigureChiNhanhGrid()
        {
            SetColumn(dgvChiNhanh, "TenChiNhanh", "Chi nhánh", 220);
            SetColumn(dgvChiNhanh, "SoDon", "Số đơn", 90, "N0");
            SetColumn(dgvChiNhanh, "DoanhThu", "Doanh thu", 140, "N0");
            SetColumn(dgvChiNhanh, "ChiPhiVanHanh", "Chi phí", 140, "N0");
            SetColumn(dgvChiNhanh, "LoiNhuanTamTinh", "Lợi nhuận tạm", 150, "N0");
            SetColumn(dgvChiNhanh, "ChiTieuDoanhThu", "Chỉ tiêu", 140, "N0");
            SetColumn(dgvChiNhanh, "TyLeDat", "% đạt", 90, "N2");
            SetColumn(dgvChiNhanh, "TrangThaiKPI", "KPI", 100);
            SetColumn(dgvChiNhanh, "DoanhThuTrungBinhDon", "TB/đơn", 110, "N0");
            HideColumns(dgvChiNhanh, "XepHang");
            HideColumns(dgvChiNhanh, "MaChiNhanh");
            FillGridWidth(dgvChiNhanh);
        }

        private void ConfigureChiPhiGrid()
        {
            SetColumn(dgvChiPhi, "TenChiNhanh", "Chi nhánh", 190);
            SetColumn(dgvChiPhi, "Thang", "Tháng", 70, "N0");
            SetColumn(dgvChiPhi, "Nam", "Năm", 80, "N0");
            SetColumn(dgvChiPhi, "TienDien", "Điện", 110, "N0");
            SetColumn(dgvChiPhi, "TienNuoc", "Nước", 110, "N0");
            SetColumn(dgvChiPhi, "TienMatBang", "Mặt bằng", 120, "N0");
            SetColumn(dgvChiPhi, "PhiBaoTriMayLanh", "BT máy lạnh", 120, "N0");
            SetColumn(dgvChiPhi, "PhiBaoTriBep", "BT bếp", 110, "N0");
            SetColumn(dgvChiPhi, "PhiLocGioDau", "Lọc gió/dầu", 120, "N0");
            SetColumn(dgvChiPhi, "ChiPhiKhac", "Khác", 110, "N0");
            SetColumn(dgvChiPhi, "TongChiPhi", "Tổng", 130, "N0");
            SetColumn(dgvChiPhi, "GhiChu", "Ghi chú", 180);
            HideColumns(dgvChiPhi, "MaChiNhanh");
            FillGridWidth(dgvChiPhi);
        }

        private void btnTaiBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                LoadBaoCao();
                SetMessage("");
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi tải báo cáo: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                LoadChiNhanh();
                LoadBaoCao();
                SetMessage("");
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi làm mới báo cáo: " + ex.Message);
            }
        }

        private void btnXemReport_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet dataSet = KPIReportDataFactory.Create(
                    dtpTuNgay.Value.Date,
                    dtpDenNgay.Value.Date,
                    GetSelectedChiNhanh(),
                    numNguongTon.Value,
                    20);

                string tabName = tabsBaoCao.SelectedTab != null ? tabsBaoCao.SelectedTab.Text : "";
                Form reportForm;
                if (tabName == "Doanh thu ngày")
                    reportForm = new frmBaoCaoDoanhThuNgay(dataSet);
                else if (tabName == "KPI chi nhánh")
                    reportForm = new frmBaoCaoKPIChiNhanh(dataSet);
                else if (tabName == "Chi phí vận hành")
                    reportForm = new frmBaoCaoChiPhiVanHanh(dataSet);
                else
                {
                    SetMessage("Report này đang ẩn vì chưa kịp tạo Crystal Report.");
                    return;
                }

                using (reportForm)
                {
                    reportForm.StartPosition = FormStartPosition.CenterParent;
                    reportForm.WindowState = FormWindowState.Maximized;
                    reportForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                SetMessage("Lỗi mở report KPI: " + ex.Message);
            }
        }

        private int GetSelectedChiNhanh()
        {
            if (cboChiNhanh.SelectedValue == null)
                return maChiNhanhGioiHan;

            int value;
            value = int.TryParse(cboChiNhanh.SelectedValue.ToString(), out value) ? value : 0;
            return maChiNhanhGioiHan > 0 ? maChiNhanhGioiHan : value;
        }

        private Label CreateMetricLabel(string title, string value)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = title + "\n" + value,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = JollibeeTheme.DarkRed,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoEllipsis = true
            };
        }

        private Control WrapMetric(Label label)
        {
            Panel panel = new Panel
            {
                Width = 220,
                Height = 82,
                Margin = new Padding(0, 0, 12, 12),
                Padding = new Padding(8),
                BackColor = JollibeeTheme.Surface,
                BorderStyle = BorderStyle.FixedSingle
            };
            panel.Controls.Add(label);
            return panel;
        }

        private void ResizeSummaryItems()
        {
            if (summaryFlow == null || summaryFlow.Controls.Count == 0)
                return;

            int availableWidth = Math.Max(320, ClientSize.Width - 72);
            int columns = availableWidth >= 1200 ? 6 : availableWidth >= 960 ? 3 : availableWidth >= 700 ? 2 : 1;
            int itemWidth = Math.Max(220, (availableWidth - ((columns - 1) * 12)) / columns);

            foreach (Control control in summaryFlow.Controls)
            {
                control.Width = itemWidth;
            }
        }

        private DataGridView CreateGrid()
        {
            return JollibeeTheme.CreateSafeGrid();
        }

        private ComboBox CreateComboBox(int width)
        {
            return JollibeeTheme.CreateSafeComboBox(width);
        }

        private DateTimePicker CreateDatePicker()
        {
            return new DateTimePicker
            {
                Width = 190,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Margin = new Padding(4, 5, 14, 5)
            };
        }

        private Button CreateButton(string text, EventHandler click)
        {
            return JollibeeTheme.CreateSafeButton(text, click, 116);
        }

        private Control CreateFilterField(string labelText, Control input)
        {
            Panel panel = new Panel
            {
                Width = Math.Max(input.Width, 96),
                Height = 34,
                Margin = new Padding(4, 6, 12, 2)
            };

            DateTimePicker datePicker = input as DateTimePicker;
            if (datePicker != null)
            {
                datePicker.Width = Math.Max(datePicker.Width, 190);
                datePicker.CustomFormat = "'" + labelText + ":' dd/MM/yyyy";
                panel.Width = Math.Max(panel.Width, datePicker.Width);
            }
            input.Dock = DockStyle.Top;
            input.Margin = Padding.Empty;

            panel.Controls.Add(input);
            return panel;
        }

        private Label CreateInlineLabel(string text)
        {
            Label label = JollibeeTheme.CreateInlineLabel(text, 82, 34);
            label.Margin = new Padding(4, 5, 0, 5);
            return label;
        }

        private void SetColumn(DataGridView grid, string name, string header, int width, string format = null)
        {
            if (grid.Columns[name] == null)
                return;

            grid.Columns[name].HeaderText = header;
            grid.Columns[name].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            grid.Columns[name].Width = width;
            grid.Columns[name].MinimumWidth = Math.Min(width, 80);
            if (!string.IsNullOrWhiteSpace(format))
                grid.Columns[name].DefaultCellStyle.Format = format;
        }

        private void FillGridWidth(DataGridView grid)
        {
            FillGridWidth(grid, false);
        }

        private void FillGridWidth(DataGridView grid, bool force)
        {
            int visibleCount = 0;
            int visibleWidth = 0;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible)
                    continue;

                visibleCount++;
                visibleWidth += column.Width;
            }

            int availableWidth = grid.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8;
            bool shouldFill = true;

            if (visibleCount == 0 || !shouldFill)
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (column.Visible)
                        column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }
                return;
            }

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible)
                    continue;

                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                column.FillWeight = Math.Max(70, column.Width);
            }
        }

        private void HideColumns(DataGridView grid, params string[] names)
        {
            foreach (string name in names)
            {
                if (grid.Columns[name] != null)
                    grid.Columns[name].Visible = false;
            }
        }

        private void SetMessage(string message)
        {
            if (lblThongBao != null)
                lblThongBao.Text = message;
        }

        private string BuildHtmlReport()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("<!doctype html><html><head><meta charset='utf-8'><title>Báo cáo Jollibee</title>");
            builder.AppendLine("<style>body{font-family:Segoe UI,Arial,sans-serif;margin:24px;color:#2d2d2d}h1{color:#9a1c14}h2{margin-top:28px;color:#da291c}table{border-collapse:collapse;width:100%;font-size:12px}th{background:#da291c;color:white}td,th{border:1px solid #ddd;padding:6px;text-align:left}.metric{display:inline-block;margin:4px 12px 8px 0;padding:10px 14px;background:#fff1ef;color:#9a1c14;font-weight:bold}</style>");
            builder.AppendLine("</head><body>");
            builder.AppendLine("<h1>Báo cáo quản lý chuỗi Jollibee</h1>");
            builder.AppendLine("<p>Khoảng ngày: " + dtpTuNgay.Value.ToString("dd/MM/yyyy") + " - " + dtpDenNgay.Value.ToString("dd/MM/yyyy") + "</p>");
            builder.AppendLine("<div class='metric'>" + Html(lblDoanhThu.Text).Replace("\n", "<br>") + "</div>");
            builder.AppendLine("<div class='metric'>" + Html(lblChiPhi.Text).Replace("\n", "<br>") + "</div>");
            builder.AppendLine("<div class='metric'>" + Html(lblLoiNhuan.Text).Replace("\n", "<br>") + "</div>");
            builder.AppendLine("<div class='metric'>" + Html(lblSoDon.Text).Replace("\n", "<br>") + "</div>");

            AppendGridHtml(builder, "Doanh thu ngày", dgvDoanhThuNgay);
            AppendGridHtml(builder, "KPI chi nhánh", dgvChiNhanh);
            AppendGridHtml(builder, "Chi phí vận hành", dgvChiPhi);

            builder.AppendLine("</body></html>");
            return builder.ToString();
        }

        private void AppendGridHtml(StringBuilder builder, string title, DataGridView grid)
        {
            builder.AppendLine("<h2>" + Html(title) + "</h2>");
            builder.AppendLine("<table><thead><tr>");
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Visible)
                    builder.AppendLine("<th>" + Html(column.HeaderText) + "</th>");
            }
            builder.AppendLine("</tr></thead><tbody>");

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                    continue;

                builder.AppendLine("<tr>");
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (!column.Visible)
                        continue;

                    object value = row.Cells[column.Index].FormattedValue;
                    builder.AppendLine("<td>" + Html(value != null ? value.ToString() : "") + "</td>");
                }
                builder.AppendLine("</tr>");
            }

            builder.AppendLine("</tbody></table>");
        }

        private string Html(string value)
        {
            return (value ?? "")
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;");
        }
    }
}
