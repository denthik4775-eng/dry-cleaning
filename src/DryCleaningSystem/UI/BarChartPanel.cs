using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DryCleaningSystem.UI
{
    /// <summary>
    /// Простая столбчатая диаграмма для отображения выручки по филиалам.
    /// </summary>
    internal sealed class BarChartPanel : Panel
    {
        private readonly List<ChartItem> _items = new List<ChartItem>();

        public BarChartPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            ResizeRedraw = true;
        }

        public void SetData(IEnumerable<ChartItem> items)
        {
            _items.Clear();
            _items.AddRange(items);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var borderPen = new Pen(Theme.Border))
            {
                graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }

            var plot = new Rectangle(64, 22, Math.Max(10, Width - 92), Math.Max(10, Height - 66));

            if (_items.Count == 0)
            {
                TextRenderer.DrawText(graphics, "Нет данных для построения диаграммы",
                    Theme.BaseFont, plot, Theme.TextSecondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            decimal maxValue = 0;
            foreach (var item in _items)
            {
                if (item.Value > maxValue)
                {
                    maxValue = item.Value;
                }
            }

            if (maxValue <= 0)
            {
                maxValue = 1;
            }

            var axisMax = RoundUp((double)maxValue);

            using (var axisPen = new Pen(Color.FromArgb(203, 213, 219)))
            using (var gridPen = new Pen(Color.FromArgb(235, 240, 243)))
            using (var textBrush = new SolidBrush(Theme.TextSecondary))
            {
                const int steps = 4;
                for (var i = 0; i <= steps; i++)
                {
                    var value = axisMax * i / steps;
                    var y = plot.Bottom - (int)(plot.Height * i / (double)steps);
                    graphics.DrawLine(i == 0 ? axisPen : gridPen, plot.Left, y, plot.Right, y);

                    var label = value >= 1000
                        ? (value / 1000.0).ToString("0.#") + " тыс."
                        : value.ToString("0");
                    var size = graphics.MeasureString(label, Theme.BaseFont);
                    graphics.DrawString(label, Theme.BaseFont, textBrush,
                        plot.Left - size.Width - 8, y - size.Height / 2);
                }

                var step = plot.Width / (float)_items.Count;
                var barWidth = Math.Min(84f, step * 0.52f);

                for (var i = 0; i < _items.Count; i++)
                {
                    var item = _items[i];
                    var height = item.Value <= 0
                        ? 0
                        : (int)Math.Round(plot.Height * (double)item.Value / axisMax);
                    var left = plot.Left + step * i + (step - barWidth) / 2f;
                    var bar = new Rectangle((int)left, plot.Bottom - height, (int)barWidth, height);

                    using (var brush = new LinearGradientBrush(
                        new Rectangle(bar.Left, bar.Top - 1, Math.Max(1, bar.Width), Math.Max(2, bar.Height + 2)),
                        Theme.Accent, Color.FromArgb(84, 160, 186), LinearGradientMode.Vertical))
                    {
                        graphics.FillRectangle(brush, bar);
                    }

                    var valueText = item.Value.ToString("N0") + " ₽";
                    var valueSize = graphics.MeasureString(valueText, Theme.BaseFont);
                    graphics.DrawString(valueText, Theme.BaseFont, Brushes.Black,
                        bar.Left + (bar.Width - valueSize.Width) / 2, bar.Top - valueSize.Height - 2);

                    var caption = item.Label;
                    var captionSize = graphics.MeasureString(caption, Theme.BaseFont);
                    graphics.DrawString(caption, Theme.BaseFont, textBrush,
                        (float)(plot.Left + step * i + step / 2.0 - captionSize.Width / 2.0),
                        plot.Bottom + 7);
                }
            }
        }

        private static double RoundUp(double value)
        {
            if (value <= 0)
            {
                return 1;
            }

            var magnitude = Math.Pow(10, Math.Floor(Math.Log10(value)));
            var normalized = value / magnitude;

            double step;
            if (normalized <= 1)
            {
                step = 1;
            }
            else if (normalized <= 2)
            {
                step = 2;
            }
            else if (normalized <= 5)
            {
                step = 5;
            }
            else
            {
                step = 10;
            }

            return step * magnitude;
        }
    }

    internal sealed class ChartItem
    {
        public ChartItem(string label, decimal value)
        {
            Label = label;
            Value = value;
        }

        public string Label { get; private set; }

        public decimal Value { get; private set; }
    }
}
