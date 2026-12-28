using System;
using System.Collections.Generic;
using System.Linq;

namespace DataTool.UI.Controls.Helpers
{
    /// <summary>Tính mốc chia trục của biểu đồ, không liên quan tới việc vẽ.</summary>
    internal static class ChartScale
    {
        /// <summary>Biên độ nhỏ nhất của trục dọc so với giá trị, để dao động vài hồ sơ không bị phóng to thành dốc đứng.</summary>
        private const double MinRelativeSpan = 0.02;
        private const double MinSpan = 4;

        private static readonly int[] TimeSteps = { 1, 2, 5, 10, 15, 30, 60, 120, 180, 240, 360, 720, 1440 };

        /// <summary>Các mốc tròn (bước 1, 2, 5, 10...) bao trọn các giá trị; mốc đầu và cuối là hai đầu trục dọc.</summary>
        public static IReadOnlyList<double> ValueTicks(double min, double max, int intervals)
        {
            double span = Math.Max(max - min, Math.Max(MinSpan, max * MinRelativeSpan));
            double low = (min + max - span) / 2;
            if (min >= 0) low = Math.Max(0, low); // số lượng không âm thì trục cũng không âm
            double step = NiceStep(span / intervals);

            long first = (long)Math.Floor(low / step);
            long last = (long)Math.Ceiling(Math.Max(max, low + span) / step);
            return Enumerable.Range(0, (int)(last - first) + 1).Select(i => (first + i) * step).ToList();
        }

        private static double NiceStep(double raw)
        {
            double power = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double step = new[] { 1d, 2d, 5d, 10d }.First(s => s * power >= raw * 0.999) * power;
            return Math.Max(1, step);
        }

        /// <summary>Các mốc giờ tròn trong khoảng, nhiều nhất <paramref name="maxCount"/> mốc.</summary>
        public static IReadOnlyList<DateTime> TimeTicks(DateTime from, DateTime to, int maxCount)
        {
            double minutes = (to - from).TotalMinutes;
            int step = TimeSteps.FirstOrDefault(s => minutes / s <= maxCount);
            if (step == 0) step = TimeSteps.Last() * (int)Math.Ceiling(minutes / TimeSteps.Last() / Math.Max(1, maxCount));

            var ticks = new List<DateTime>();
            for (var t = from.Date; t <= to; t = t.AddMinutes(step))
                if (t >= from) ticks.Add(t);
            return ticks;
        }
    }
}
