using System.Drawing;
using System.Windows.Forms;

namespace DryCleaningSystem.UI
{
    /// <summary>
    /// Единое визуальное оформление приложения: цвета, шрифты, элементы управления.
    /// </summary>
    internal static class Theme
    {
        public static readonly Color Accent = Color.FromArgb(31, 110, 140);
        public static readonly Color AccentDark = Color.FromArgb(22, 82, 105);
        public static readonly Color AccentLight = Color.FromArgb(226, 238, 243);
        public static readonly Color WindowBack = Color.FromArgb(244, 247, 249);
        public static readonly Color CardBack = Color.White;
        public static readonly Color Border = Color.FromArgb(214, 222, 228);
        public static readonly Color TextPrimary = Color.FromArgb(38, 50, 56);
        public static readonly Color TextSecondary = Color.FromArgb(110, 124, 132);
        public static readonly Color Success = Color.FromArgb(46, 125, 50);
        public static readonly Color Warning = Color.FromArgb(196, 121, 27);
        public static readonly Color Danger = Color.FromArgb(176, 58, 58);

        public static Font BaseFont
        {
            get { return new Font("Segoe UI", 9F); }
        }

        public static Font HeaderFont
        {
            get { return new Font("Segoe UI Semibold", 10F); }
        }

        public static Button PrimaryButton(string text)
        {
            var button = SecondaryButton(text);
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = AccentDark;
            return button;
        }

        public static Button SecondaryButton(string text)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(96, 30),
                Padding = new Padding(8, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = TextPrimary,
                Font = BaseFont,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Margin = new Padding(4, 0, 0, 0)
            };
            button.FlatAppearance.BorderColor = Border;
            button.FlatAppearance.MouseOverBackColor = AccentLight;
            return button;
        }

        public static TextBox Input()
        {
            return new TextBox
            {
                Font = BaseFont,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = TextPrimary
            };
        }

        public static Label FieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = BaseFont,
                ForeColor = TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 2)
            };
        }

        public static Label Caption(string text)
        {
            return new Label
            {
                Text = text,
                Font = HeaderFont,
                ForeColor = TextPrimary,
                AutoSize = true
            };
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AutoGenerateColumns = false;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(229, 235, 239);
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.RowTemplate.Height = 27;
            grid.Font = BaseFont;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(234, 240, 244);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(234, 240, 244);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(205, 226, 235);
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 251);
        }

        public static DataGridViewTextBoxColumn TextColumn(string property, string header, float fillWeight,
            string format = null, DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft,
            bool readOnly = true)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = fillWeight,
                MinimumWidth = 50,
                ReadOnly = readOnly,
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = { Alignment = alignment, Format = format }
            };
        }

        public static DataGridViewCheckBoxColumn CheckColumn(string property, string header, float fillWeight)
        {
            return new DataGridViewCheckBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = fillWeight,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
        }
    }
}
