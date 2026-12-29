using System.Windows;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Nơi duy nhất đổi StatusKind thành màu và icon. Control có trạng thái chỉ cần thêm thuộc tính Status,
    /// gọi Refresh trong hàm tạo, rồi template lấy màu từ Solid, Text, Light.
    /// </summary>
    public static class StatusAssist
    {
        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.RegisterAttached("Status", typeof(StatusKind), typeof(StatusAssist),
                new PropertyMetadata(StatusKind.Info, (d, e) => Refresh((FrameworkElement)d)));

        /// <summary>Màu đậm: chấm tròn, thanh.</summary>
        public static readonly DependencyProperty SolidProperty =
            DependencyProperty.RegisterAttached("Solid", typeof(Brush), typeof(StatusAssist));

        /// <summary>Màu chữ và icon trên nền nhạt.</summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.RegisterAttached("Text", typeof(Brush), typeof(StatusAssist));

        /// <summary>Nền nhạt.</summary>
        public static readonly DependencyProperty LightProperty =
            DependencyProperty.RegisterAttached("Light", typeof(Brush), typeof(StatusAssist));

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached("Icon", typeof(PackIconKind?), typeof(StatusAssist),
                new PropertyMetadata(null, null, (d, value) => value ?? DefaultIcon(GetStatus(d))));

        public static StatusKind GetStatus(DependencyObject d) => (StatusKind)d.GetValue(StatusProperty);
        public static void SetStatus(DependencyObject d, StatusKind value) => d.SetValue(StatusProperty, value);
        public static Brush GetSolid(DependencyObject d) => (Brush)d.GetValue(SolidProperty);
        public static Brush GetText(DependencyObject d) => (Brush)d.GetValue(TextProperty);
        public static Brush GetLight(DependencyObject d) => (Brush)d.GetValue(LightProperty);
        public static PackIconKind? GetIcon(DependencyObject d) => (PackIconKind?)d.GetValue(IconProperty);
        public static void SetIcon(DependencyObject d, PackIconKind? value) => d.SetValue(IconProperty, value);

        internal static void Refresh(FrameworkElement element)
        {
            string key = "DT.Brush.Status." + GetStatus(element);
            element.SetResourceReference(SolidProperty, key);
            element.SetResourceReference(TextProperty, key + ".Text");
            element.SetResourceReference(LightProperty, key + ".Light");
            element.CoerceValue(IconProperty);
        }

        private static PackIconKind DefaultIcon(StatusKind status)
        {
            switch (status)
            {
                case StatusKind.Success: return PackIconKind.CheckCircleOutline;
                case StatusKind.Warning: return PackIconKind.AlertOutline;
                case StatusKind.Danger: return PackIconKind.StopCircleOutline;
                default: return PackIconKind.InformationOutline;
            }
        }
    }
}
