using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GUI_Jollibee
{
    internal static class JollibeeTheme
    {
        private const int EM_SETCUEBANNER = 0x1501;
        private const int CB_SETCUEBANNER = 0x1703;
        private static readonly ToolTip HintToolTip = new ToolTip();

        public static readonly Color Red = Color.FromArgb(218, 41, 28);
        public static readonly Color DarkRed = Color.FromArgb(154, 28, 20);
        public static readonly Color SoftRed = Color.FromArgb(255, 241, 239);
        public static readonly Color Canvas = Color.FromArgb(248, 249, 252);
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceAlt = Color.FromArgb(255, 247, 246);
        public static readonly Color White = Color.White;
        public static readonly Color Border = Color.FromArgb(232, 220, 218);
        public static readonly Color BorderSoft = Color.FromArgb(238, 226, 224);
        public static readonly Color InputBack = Color.White;
        public static readonly Color InputReadOnlyBack = Color.FromArgb(246, 247, 249);
        public static readonly Color InputBorder = Color.FromArgb(219, 190, 186);
        public static readonly Color Text = Color.FromArgb(45, 45, 45);
        public static readonly Color MutedText = Color.FromArgb(103, 112, 124);
        public static readonly Color MenuBack = Color.FromArgb(133, 24, 20);
        public static readonly Color MenuBackDark = Color.FromArgb(101, 18, 16);
        public static readonly Color MenuHover = Color.FromArgb(174, 33, 25);
        public static readonly Color MenuActive = Color.FromArgb(255, 236, 231);

        public static Label CreateFieldLabel(string text)
        {
            Font font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            int height = GetSafeLabelHeight(font, 8);
            return new Label
            {
                Dock = DockStyle.Top,
                Height = height,
                MinimumSize = new Size(0, height),
                Text = text,
                TextAlign = ContentAlignment.BottomLeft,
                Font = font,
                AutoEllipsis = true,
                UseMnemonic = false
            };
        }

        public static Label CreateInlineLabel(string text, int minimumWidth = 74, int minimumHeight = 34)
        {
            Font font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            int width = GetSafeTextWidth(text, font, minimumWidth, 14);
            int height = Math.Max(minimumHeight, GetSafeLabelHeight(font, 8));
            return new Label
            {
                Text = text,
                AutoSize = false,
                Width = width,
                Height = height,
                MinimumSize = new Size(width, height),
                Margin = new Padding(4, 6, 0, 6),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = font,
                AutoEllipsis = true,
                UseMnemonic = false
            };
        }

        public static Label CreateStatusLabel(string text, int minimumHeight = 40)
        {
            Font font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            int height = Math.Max(minimumHeight, GetSafeLabelHeight(font, 10));
            return new Label
            {
                Dock = DockStyle.Top,
                Height = height,
                MinimumSize = new Size(0, height),
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = font,
                ForeColor = DarkRed,
                AutoEllipsis = true,
                UseMnemonic = false
            };
        }

        public static Label CreateNoticeLabel(string text, int minimumHeight = 40)
        {
            Font font = new Font("Segoe UI", 9F, FontStyle.Bold);
            int height = Math.Max(minimumHeight, GetSafeLabelHeight(font, 12));
            return new Label
            {
                Dock = DockStyle.Top,
                Height = height,
                MinimumSize = new Size(0, height),
                Text = text,
                BackColor = SoftRed,
                ForeColor = DarkRed,
                Font = font,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 14, 0),
                AutoEllipsis = true,
                UseMnemonic = false
            };
        }

        public static TextBox CreateSafeTextBox(int width = 180)
        {
            return new TextBox
            {
                Width = width,
                MinimumSize = new Size(80, 28),
                Margin = new Padding(4, 4, 8, 4),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public static ComboBox CreateSafeComboBox(int width = 160)
        {
            return new ComboBox
            {
                Width = width,
                MinimumSize = new Size(90, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(4, 4, 8, 4),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
        }

        public static Button CreateSafeButton(string text, EventHandler handler = null, int minimumWidth = 0)
        {
            Font font = new Font("Segoe UI", 9F, FontStyle.Bold);
            int width = Math.Max(minimumWidth, GetSafeTextWidth(text, font, 88, 28));
            Button button = new Button
            {
                Text = text,
                Width = width,
                MinimumSize = new Size(width, 34),
                Height = 34,
                Margin = new Padding(4, 4, 6, 4),
                Font = font,
                UseMnemonic = false
            };

            if (handler != null)
                button.Click += handler;

            ApplyButton(button);
            return button;
        }

        public static DataGridView CreateSafeGrid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            grid.DataError += (sender, e) => { e.ThrowException = false; };
            ApplyGrid(grid);
            return grid;
        }

        public static FlowLayoutPanel CreateSafeSearchFlow(int height = 88)
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = height,
                AutoScroll = false,
                WrapContents = true,
                Padding = new Padding(0, 8, 0, 8),
                FlowDirection = FlowDirection.LeftToRight
            };
        }

        public static FlowLayoutPanel CreateSafeActionBar(params Button[] buttons)
        {
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 92,
                WrapContents = true,
                Padding = new Padding(0, 8, 0, 0),
                FlowDirection = FlowDirection.LeftToRight
            };
            panel.Controls.AddRange(buttons);
            return panel;
        }

        public static Control CreateSafeField(string labelText, Control input)
        {
            TableLayoutPanel field = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 2,
                Height = 68,
                MinimumSize = new Size(0, 64),
                Margin = new Padding(4, 2, 8, 8),
                Padding = new Padding(0, 0, 0, 4)
            };
            field.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            field.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            field.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            Label label = CreateFieldLabel(labelText);
            label.Dock = DockStyle.Fill;
            label.Margin = Padding.Empty;

            input.Width = 1;
            input.MinimumSize = new Size(0, 28);
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(0, 4, 0, 4);

            field.Controls.Add(label, 0, 0);
            field.Controls.Add(input, 0, 1);
            return field;
        }

        public static void AddSafeField(TableLayoutPanel form, string labelText, Control input, int column = 0, int row = -1, int columnSpan = 1)
        {
            Control field = CreateSafeField(labelText, input);

            if (row < 0)
            {
                field.Dock = DockStyle.Top;
                form.Controls.Add(field);
            }
            else
            {
                field.Dock = DockStyle.Fill;
                form.Controls.Add(field, column, row);
            }

            if (columnSpan > 1)
                form.SetColumnSpan(field, columnSpan);
        }

        public static void MakeLabelDpiSafe(Label label, int minimumHeight = 0)
        {
            if (label == null || label.AutoSize)
                return;

            int safeHeight = Math.Max(minimumHeight, GetSafeLabelHeight(label.Font, 8));
            if (label.Height > 0 && label.Height < safeHeight)
                label.Height = safeHeight;

            if (label.MinimumSize.Height < safeHeight)
                label.MinimumSize = new Size(label.MinimumSize.Width, safeHeight);

            label.AutoEllipsis = true;
            label.UseMnemonic = false;
        }

        public static void Apply(Control root)
        {
            if (root.BackColor == SystemColors.Control)
                root.BackColor = Surface;

            root.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            ApplyRecursive(root);
        }

        public static void SetHint(TextBox textBox, string hint)
        {
            if (textBox == null || string.IsNullOrWhiteSpace(hint))
                return;

            textBox.HandleCreated += (sender, e) => SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, hint);
            SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, hint);
            HintToolTip.SetToolTip(textBox, hint);
        }

        public static void SetHint(ComboBox comboBox, string hint)
        {
            if (comboBox == null || string.IsNullOrWhiteSpace(hint))
                return;

            comboBox.HandleCreated += (sender, e) => SendMessage(comboBox.Handle, CB_SETCUEBANNER, 0, hint);
            SendMessage(comboBox.Handle, CB_SETCUEBANNER, 0, hint);
            HintToolTip.SetToolTip(comboBox, hint);
        }

        private static void ApplyRecursive(Control control)
        {
            EnableDoubleBuffer(control);

            if (control is Button button)
            {
                ApplyButton(button);
            }
            else if (control is DataGridView grid)
            {
                ApplyGrid(grid);
            }
            else if (control is TabControl tab)
            {
                ApplyTab(tab);
            }
            else if (control is GroupBox groupBox)
            {
                ApplyGroupBox(groupBox);
            }
            else if (control is Panel panel)
            {
                if (panel.BackColor == SystemColors.Control)
                    panel.BackColor = Surface;
            }
            else if (control is Label label)
            {
                if (label.ForeColor == SystemColors.ControlText)
                    label.ForeColor = Text;

                MakeLabelDpiSafe(label);
            }
            else if (control is TextBox textBox)
            {
                textBox.BackColor = textBox.ReadOnly ? InputReadOnlyBack : InputBack;
                textBox.ForeColor = Text;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                textBox.Margin = NormalizeMargin(textBox.Margin);
                string automaticHint = GetAutomaticTextBoxHint(textBox);
                if (!string.IsNullOrWhiteSpace(automaticHint))
                    SetHint(textBox, automaticHint);
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.BackColor = InputBack;
                comboBox.ForeColor = Text;
                comboBox.FlatStyle = FlatStyle.Standard;
                comboBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                comboBox.Margin = NormalizeMargin(comboBox.Margin);
            }
            else if (control is DateTimePicker datePicker)
            {
                datePicker.CalendarTitleBackColor = Red;
                datePicker.CalendarTitleForeColor = White;
                datePicker.CalendarForeColor = Text;
                datePicker.CalendarMonthBackground = Surface;
                datePicker.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                datePicker.Margin = NormalizeMargin(datePicker.Margin);
            }
            else if (control is NumericUpDown numeric)
            {
                numeric.BackColor = InputBack;
                numeric.ForeColor = Text;
                numeric.BorderStyle = BorderStyle.FixedSingle;
                numeric.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                numeric.Margin = NormalizeMargin(numeric.Margin);
            }

            foreach (Control child in control.Controls)
            {
                ApplyRecursive(child);
            }
        }

        private static void ApplyButton(Button button)
        {
            Color backColor = Red;
            button.BackColor = Red;
            button.ForeColor = White;
            button.UseMnemonic = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = DarkRed;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = DarkRed;
            button.FlatAppearance.MouseDownBackColor = DarkRed;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Margin = NormalizeMargin(button.Margin);

            if (button.Height < 32)
                button.Height = 32;

            int safeWidth = GetSafeTextWidth(button.Text, button.Font, 88, 28);
            if (button.Width < safeWidth)
                button.Width = safeWidth;

            if (button.MinimumSize.Width < safeWidth)
                button.MinimumSize = new Size(safeWidth, Math.Max(button.MinimumSize.Height, 34));
        }

        private static string GetAutomaticTextBoxHint(TextBox textBox)
        {
            if (textBox == null || string.IsNullOrWhiteSpace(textBox.Name))
                return null;

            string name = textBox.Name.ToLowerInvariant();

            if (name.Contains("timkiemchinhanh"))
                return "Nhập tên chi nhánh, địa chỉ, loại mặt bằng hoặc trạng thái";

            if (name.Contains("timkiemnhanvienquanly"))
                return "Nhập tên, SĐT, email, vai trò hoặc chi nhánh";

            if (name.Contains("timkiemnhanvien"))
                return "Nhập tên, SĐT, email, vai trò hoặc chi nhánh";

            if (name.Contains("timkiemtaikhoan"))
                return "Nhập tên đăng nhập, nhân viên, vai trò hoặc trạng thái";

            if (name.Contains("timkiemkm"))
                return "Nhập tên khuyến mãi hoặc loại khuyến mãi";

            if (name.Contains("timkiemvoucher"))
                return "Nhập mã voucher, khách hàng, SĐT hoặc khuyến mãi";

            if (name.Contains("timkiemlichsu"))
                return "Nhập mã voucher, khách hàng, đơn hàng hoặc ngày dùng";

            if (name.Contains("tukhoanhatky"))
                return "Nhập phân hệ, hành động, người thực hiện hoặc nội dung";

            if (name.Contains("timkiemphieunhap"))
                return "Nhập mã phiếu, kho, nhà cung cấp hoặc nhân viên";

            if (name.Contains("timkiemphieuxuat"))
                return "Nhập mã phiếu, chi nhánh, kho hoặc nhân viên";

            if (name.Contains("timkiemyeucau"))
                return "Nhập mã phiếu, chi nhánh hoặc trạng thái";

            if (name.Contains("timkiemtonkho") || name.Contains("timkiemkhochinhanh"))
                return "Nhập chi nhánh, kho, nguyên liệu, loại hoặc đơn vị";

            if (name.Contains("timkiemncc"))
                return "Nhập tên, điện thoại hoặc địa chỉ nhà cung cấp";

            if (name.Contains("timkiemkhotong"))
                return "Nhập tên kho tổng hoặc địa chỉ";

            if (name.Contains("timdanhmuc"))
                return "Nhập tên danh mục cần tìm";

            if (name.Contains("timcombo"))
                return "Nhập tên combo cần tìm";

            if (name.Contains("timmon"))
                return "Nhập tên món cần tìm";

            if (name.Contains("timdinhmuc"))
                return "Nhập tên món, combo hoặc nguyên liệu";

            if (name.Contains("timkhachhang"))
                return "Nhập tên, SĐT hoặc mã khách hàng";

            if (name.Contains("timhang"))
                return "Nhập tên hoặc mã hạng thành viên";

            if (name.Contains("timphieu"))
                return "Nhập mã phiếu, khách hàng, chi nhánh hoặc trạng thái";

            if (name.Contains("timgoi"))
                return "Nhập mã, tên gói hoặc mô tả";

            if (name.Contains("timca"))
                return "Nhập tên ca hoặc chi nhánh";

            if (name.Contains("timphancong"))
                return "Nhập nhân viên, ca làm hoặc chi nhánh";

            if (name.Contains("timchiphi"))
                return "Nhập chi nhánh, ghi chú hoặc mã chi phí";

            if (name.Contains("timkiem") || name.Contains("tukhoa") || name.Contains("tim"))
                return "Nhập từ khóa cần tìm";

            return null;
        }

        private static void ApplyGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = BorderSoft;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.RowTemplate.Height = 28;
            grid.RowTemplate.Resizable = DataGridViewTriState.False;
            grid.ColumnHeadersHeight = 32;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Red;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = DarkRed;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = SoftRed;
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle.Padding = new Padding(3, 0, 3, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            grid.RowHeadersDefaultCellStyle.BackColor = Surface;
            grid.RowHeadersDefaultCellStyle.ForeColor = Text;

            grid.ColumnAdded -= Grid_ColumnAdded;
            grid.ColumnAdded += Grid_ColumnAdded;
            grid.DataBindingComplete -= Grid_DataBindingComplete;
            grid.DataBindingComplete += Grid_DataBindingComplete;
            NormalizeGridColumns(grid);
        }

        private static void Grid_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            NormalizeGridColumn(e.Column);
        }

        private static void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            NormalizeGridColumns(sender as DataGridView);
        }

        private static void NormalizeGridColumns(DataGridView grid)
        {
            if (grid == null)
                return;

            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.ColumnHeadersHeight = 32;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            foreach (DataGridViewColumn column in grid.Columns)
                NormalizeGridColumn(column);
        }

        private static void NormalizeGridColumn(DataGridViewColumn column)
        {
            if (column == null)
                return;

            column.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            column.MinimumWidth = Math.Max(column.MinimumWidth, 74);

            if (column.Width < column.MinimumWidth)
                column.Width = column.MinimumWidth;
        }

        private static void ApplyTab(TabControl tab)
        {
            tab.BackColor = Surface;
            tab.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tab.Padding = new Point(10, 4);

            foreach (TabPage page in tab.TabPages)
            {
                page.BackColor = Surface;
                page.ForeColor = Text;
            }
        }

        private static void ApplyGroupBox(GroupBox groupBox)
        {
            groupBox.BackColor = Surface;
            groupBox.ForeColor = Red;
            groupBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private static Padding NormalizeMargin(Padding margin)
        {
            if (margin == Padding.Empty)
                return new Padding(4, 3, 4, 3);

            if (margin.All >= 0 && margin.All < 3)
                return new Padding(4, 3, 4, 3);

            return margin;
        }

        private static int GetSafeLabelHeight(Font font, int verticalPadding)
        {
            Font measureFont = font ?? new Font("Segoe UI", 9F, FontStyle.Regular);
            return Math.Max(28, TextRenderer.MeasureText("Ag", measureFont).Height + verticalPadding);
        }

        private static int GetSafeTextWidth(string text, Font font, int minimumWidth, int horizontalPadding)
        {
            string measureText = string.IsNullOrEmpty(text) ? "Ag" : text;
            return Math.Max(minimumWidth, TextRenderer.MeasureText(measureText, font).Width + horizontalPadding);
        }

        private static void EnableDoubleBuffer(Control control)
        {
            try
            {
                typeof(Control)
                    .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(control, true, null);
            }
            catch
            {
                // Best effort only; some controls do not expose the setter in all contexts.
            }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
    }
}
