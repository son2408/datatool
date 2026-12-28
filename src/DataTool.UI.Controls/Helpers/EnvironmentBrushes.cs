using System.Windows;
using System.Windows.Media;

namespace DataTool.UI.Controls.Helpers
{
    /// <summary>
    /// Lấy brush theo môi trường từ theme (khoá DT.Brush.Env.*), có màu dự phòng
    /// nếu ứng dụng chưa nạp theme.
    /// </summary>
    public static class EnvironmentBrushes
    {
        public static Brush Get(EnvironmentLevel level)
        {
            string key = "DT.Brush.Env." + level;
            if (Application.Current?.TryFindResource(key) is Brush brush)
                return brush;

            switch (level)
            {
                case EnvironmentLevel.Development: return Frozen(Color.FromRgb(0x1E, 0x7B, 0x4F));
                case EnvironmentLevel.Test: return Frozen(Color.FromRgb(0xD9, 0x7A, 0x06));
                case EnvironmentLevel.Production: return Frozen(Color.FromRgb(0xC2, 0x30, 0x3A));
                case EnvironmentLevel.Default: return Frozen(Color.FromRgb(0x3F, 0x56, 0xC5));
                default: return Frozen(Color.FromRgb(0x56, 0x61, 0x7A));
            }
        }

        public static Brush GetResource(string key, Color fallback)
        {
            if (Application.Current?.TryFindResource(key) is Brush brush)
                return brush;
            return Frozen(fallback);
        }

        private static Brush Frozen(Color color)
        {
            var b = new SolidColorBrush(color);
            b.Freeze();
            return b;
        }
    }
}
