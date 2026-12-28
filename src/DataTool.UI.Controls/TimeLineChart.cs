using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using DataTool.UI.Controls.Helpers;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Biểu đồ đường theo thời gian. Trang truyền Points (xếp theo thời gian tăng dần) và khoảng From, To.
    /// Hai điểm cách nhau quá MaxGap thì đường bị ngắt; rê chuột để xem số tại từng thời điểm.
    /// Trục dọc co theo số liệu, không bắt đầu từ 0. Màu nằm ở Themes/Chart.xaml.
    /// </summary>
    public class TimeLineChart : Control
    {
        private const double AxisGap = 8;
        private const double EdgeSpace = 8;
        private const double TimeLabelSpace = 72;
        private const int ValueIntervals = 3;

        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        private double? _mouseX;

        static TimeLineChart()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TimeLineChart), new FrameworkPropertyMetadata(typeof(TimeLineChart)));
        }

        #region Thuộc tính

        private static DependencyProperty Register<T>(string name, T defaultValue) =>
            DependencyProperty.Register(name, typeof(T), typeof(TimeLineChart),
                new FrameworkPropertyMetadata(defaultValue, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PointsProperty = Register<IReadOnlyList<ChartPoint>>(nameof(Points), null);
        public static readonly DependencyProperty FromProperty = Register(nameof(From), default(DateTime));
        public static readonly DependencyProperty ToProperty = Register(nameof(To), default(DateTime));
        public static readonly DependencyProperty MaxGapProperty = Register(nameof(MaxGap), TimeSpan.MaxValue);
        public static readonly DependencyProperty GapTextProperty = Register(nameof(GapText), "Không có dữ liệu");
        public static readonly DependencyProperty EmptyTextProperty = Register(nameof(EmptyText), "Chưa có dữ liệu.");
        public static readonly DependencyProperty UnitProperty = Register<string>(nameof(Unit), null);
        public static readonly DependencyProperty StrokeProperty = Register<Brush>(nameof(Stroke), null);
        public static readonly DependencyProperty GapBackgroundProperty = Register<Brush>(nameof(GapBackground), null);
        public static readonly DependencyProperty TooltipBackgroundProperty = Register<Brush>(nameof(TooltipBackground), null);

        public IReadOnlyList<ChartPoint> Points
        {
            get => (IReadOnlyList<ChartPoint>)GetValue(PointsProperty);
            set => SetValue(PointsProperty, value);
        }

        /// <summary>Đầu trục ngang.</summary>
        public DateTime From
        {
            get => (DateTime)GetValue(FromProperty);
            set => SetValue(FromProperty, value);
        }

        /// <summary>Cuối trục ngang.</summary>
        public DateTime To
        {
            get => (DateTime)GetValue(ToProperty);
            set => SetValue(ToProperty, value);
        }

        /// <summary>Khoảng cách lớn nhất giữa hai điểm liền nhau; quá thì coi là mất dữ liệu. Không đặt thì luôn nối liền.</summary>
        public TimeSpan MaxGap
        {
            get => (TimeSpan)GetValue(MaxGapProperty);
            set => SetValue(MaxGapProperty, value);
        }

        /// <summary>Chữ hiện ở đoạn đường bị ngắt.</summary>
        public string GapText
        {
            get => (string)GetValue(GapTextProperty);
            set => SetValue(GapTextProperty, value);
        }

        /// <summary>Chữ hiện khi không có điểm nào.</summary>
        public string EmptyText
        {
            get => (string)GetValue(EmptyTextProperty);
            set => SetValue(EmptyTextProperty, value);
        }

        /// <summary>Đơn vị hiện sau số khi rê chuột, ví dụ "hồ sơ".</summary>
        public string Unit
        {
            get => (string)GetValue(UnitProperty);
            set => SetValue(UnitProperty, value);
        }

        /// <summary>Màu đường.</summary>
        public Brush Stroke
        {
            get => (Brush)GetValue(StrokeProperty);
            set => SetValue(StrokeProperty, value);
        }

        /// <summary>Màu nền của đoạn mất dữ liệu.</summary>
        public Brush GapBackground
        {
            get => (Brush)GetValue(GapBackgroundProperty);
            set => SetValue(GapBackgroundProperty, value);
        }

        public Brush TooltipBackground
        {
            get => (Brush)GetValue(TooltipBackgroundProperty);
            set => SetValue(TooltipBackgroundProperty, value);
        }

        #endregion

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _mouseX = e.GetPosition(this).X;
            InvalidateVisual();
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            _mouseX = null;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            // Nền trong suốt vẫn phải vẽ thì cả vùng biểu đồ mới nhận được chuột
            dc.DrawRectangle(Background ?? Brushes.Transparent, null, new Rect(RenderSize));

            var points = Points;
            if (points == null || points.Count == 0 || To <= From)
            {
                DrawEmpty(dc);
                return;
            }

            var ticks = ChartScale.ValueTicks(points.Min(p => p.Value), points.Max(p => p.Value), ValueIntervals);
            var labels = ticks.Select(t => Text(t.ToString("N0", Vi), Foreground)).ToList();
            double left = labels.Max(l => l.Width) + AxisGap;
            double lineHeight = labels[0].Height;
            var plot = new Plot(
                new Rect(new Point(left, lineHeight / 2), new Point(
                    Math.Max(left + 1, ActualWidth - EdgeSpace),
                    Math.Max(lineHeight / 2 + 1, ActualHeight - lineHeight - AxisGap))),
                From, To, ticks.First(), ticks.Last());
            var gaps = FindGaps(points);

            DrawGaps(dc, plot, gaps);
            DrawValueAxis(dc, plot, ticks, labels);
            DrawTimeAxis(dc, plot);
            DrawLine(dc, plot, points);
            if (_mouseX is double x && x >= plot.Area.Left - AxisGap)
                DrawHover(dc, plot, points, gaps, plot.TimeAt(x));
            else
                DrawMarker(dc, plot, points[points.Count - 1]);
        }

        private void DrawEmpty(DrawingContext dc)
        {
            var text = Text(EmptyText, Foreground);
            text.MaxTextWidth = Math.Max(1, ActualWidth - 2 * EdgeSpace);
            text.TextAlignment = TextAlignment.Center;
            dc.DrawText(text, new Point(EdgeSpace, (ActualHeight - text.Height) / 2));
        }

        private void DrawValueAxis(DrawingContext dc, Plot plot, IReadOnlyList<double> ticks, IReadOnlyList<FormattedText> labels)
        {
            var pen = new Pen(BorderBrush, 1);
            for (int i = 0; i < ticks.Count; i++)
            {
                double y = plot.Y(ticks[i]);
                double sharp = Math.Round(y) + 0.5;
                dc.DrawLine(pen, new Point(plot.Area.Left, sharp), new Point(plot.Area.Right, sharp));
                dc.DrawText(labels[i], new Point(plot.Area.Left - AxisGap - labels[i].Width, y - labels[i].Height / 2));
            }
        }

        private void DrawTimeAxis(DrawingContext dc, Plot plot)
        {
            int maxCount = Math.Max(1, (int)(plot.Area.Width / TimeLabelSpace));
            foreach (var time in ChartScale.TimeTicks(From, To, maxCount))
            {
                var label = Text(time.ToString("HH:mm", CultureInfo.InvariantCulture), Foreground);
                double x = plot.X(time) - label.Width / 2;
                if (x + label.Width <= ActualWidth)
                    dc.DrawText(label, new Point(x, plot.Area.Bottom + AxisGap));
            }
        }

        private void DrawLine(DrawingContext dc, Plot plot, IReadOnlyList<ChartPoint> points)
        {
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                for (int i = 0; i < points.Count; i++)
                {
                    bool startsSegment = i == 0 || IsGap(points[i - 1].Time, points[i].Time);
                    bool endsSegment = i == points.Count - 1 || IsGap(points[i].Time, points[i + 1].Time);
                    var position = plot.At(points[i]);

                    if (startsSegment && endsSegment) dc.DrawEllipse(Stroke, null, position, 1.5, 1.5); // điểm lẻ loi
                    else if (startsSegment) ctx.BeginFigure(position, false, false);
                    else ctx.LineTo(position, true, true);
                }
            }
            geometry.Freeze();

            dc.DrawGeometry(null, new Pen(Stroke, 2)
            {
                LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
            }, geometry);
        }

        private void DrawMarker(DrawingContext dc, Plot plot, ChartPoint point) =>
            dc.DrawEllipse(Stroke, new Pen(TooltipForeground, 2), plot.At(point), 5, 5);

        private void DrawGaps(DrawingContext dc, Plot plot, IReadOnlyList<Gap> gaps)
        {
            foreach (var gap in gaps)
            {
                var area = new Rect(new Point(plot.X(gap.From), plot.Area.Top), new Point(plot.X(gap.To), plot.Area.Bottom));
                dc.DrawRectangle(GapBackground, null, area);

                var label = Text(GapText, Foreground);
                if (label.Width + AxisGap <= area.Width)
                    dc.DrawText(label, new Point(area.Left + (area.Width - label.Width) / 2, area.Top + AxisGap));
            }
        }

        private void DrawHover(DrawingContext dc, Plot plot, IReadOnlyList<ChartPoint> points, IReadOnlyList<Gap> gaps, DateTime time)
        {
            var gap = gaps.FirstOrDefault(g => g.From < time && time < g.To);
            if (gap != null)
            {
                DrawTooltip(dc, plot, plot.X(time), plot.Area.Top, $"{gap.From:HH\\:mm}–{gap.To:HH\\:mm}", GapText);
                return;
            }

            var point = points.OrderBy(p => (p.Time - time).Duration()).First();
            var position = plot.At(point);
            dc.DrawLine(new Pen(Foreground, 1), new Point(position.X, plot.Area.Top), new Point(position.X, plot.Area.Bottom));
            DrawMarker(dc, plot, point);
            DrawTooltip(dc, plot, position.X, position.Y,
                point.Time.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                $"{point.Value.ToString("N0", Vi)} {Unit}".TrimEnd());
        }

        /// <summary>Khung số liệu nằm cạnh vị trí chuột, ở nửa còn lại của biểu đồ để không che đường.</summary>
        private void DrawTooltip(DrawingContext dc, Plot plot, double x, double y, string title, string value)
        {
            var titleText = Text(title, TooltipForeground);
            var valueText = Text(value, TooltipForeground);
            valueText.SetFontWeight(FontWeights.SemiBold);

            const double padding = 10, distance = 12;
            double width = Math.Max(titleText.Width, valueText.Width) + 2 * padding;
            double height = titleText.Height + valueText.Height + 2 * padding - 4;

            double boxX = x - distance - width;
            if (boxX < 0) boxX = Math.Min(x + distance, Math.Max(0, ActualWidth - width));
            bool upperHalf = y < plot.Area.Top + plot.Area.Height / 2;
            double boxY = upperHalf ? plot.Area.Bottom - height - 4 : plot.Area.Top + 4;

            dc.DrawRoundedRectangle(TooltipBackground, null, new Rect(boxX, boxY, width, height), 6, 6);
            dc.DrawText(titleText, new Point(boxX + padding, boxY + padding - 3));
            dc.DrawText(valueText, new Point(boxX + padding, boxY + padding - 1 + titleText.Height));
        }

        private Brush TooltipForeground => Background ?? Brushes.White;

        private bool IsGap(DateTime from, DateTime to) => to - from > MaxGap;

        /// <summary>Các đoạn mất dữ liệu, tính cả đoạn từ điểm cuối tới cuối trục.</summary>
        private IReadOnlyList<Gap> FindGaps(IReadOnlyList<ChartPoint> points)
        {
            var gaps = new List<Gap>();
            for (int i = 0; i < points.Count; i++)
            {
                var next = i == points.Count - 1 ? To : points[i + 1].Time;
                if (IsGap(points[i].Time, next)) gaps.Add(new Gap(points[i].Time, next));
            }
            return gaps;
        }

        private FormattedText Text(string text, Brush brush) =>
            new FormattedText(text ?? "", Vi, FlowDirection.LeftToRight,
                new Typeface(FontFamily, FontStyle, FontWeight, FontStretch), FontSize, brush,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

        private sealed class Gap
        {
            public Gap(DateTime from, DateTime to)
            {
                From = from;
                To = to;
            }

            public DateTime From { get; }
            public DateTime To { get; }
        }

        /// <summary>Vùng vẽ đường và cách đổi thời gian, giá trị ra toạ độ.</summary>
        private sealed class Plot
        {
            private readonly DateTime _from;
            private readonly double _seconds;
            private readonly double _low;
            private readonly double _high;

            public Plot(Rect area, DateTime from, DateTime to, double low, double high)
            {
                Area = area;
                _from = from;
                _seconds = (to - from).TotalSeconds;
                _low = low;
                _high = high;
            }

            public Rect Area { get; }

            public double X(DateTime time) => Area.Left + (time - _from).TotalSeconds / _seconds * Area.Width;
            public double Y(double value) => Area.Bottom - (value - _low) / (_high - _low) * Area.Height;
            public Point At(ChartPoint point) => new Point(X(point.Time), Y(point.Value));
            public DateTime TimeAt(double x) => _from.AddSeconds((x - Area.Left) / Area.Width * _seconds);
        }
    }
}
