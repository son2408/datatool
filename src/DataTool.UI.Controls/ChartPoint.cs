using System;

namespace DataTool.UI.Controls
{
    /// <summary>Một điểm trên biểu đồ theo thời gian.</summary>
    public struct ChartPoint
    {
        public ChartPoint(DateTime time, double value)
        {
            Time = time;
            Value = value;
        }

        public DateTime Time { get; }
        public double Value { get; }
    }
}
