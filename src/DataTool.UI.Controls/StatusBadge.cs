using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Nhãn bo tròn có icon, màu theo Status. Ví dụ "Đã dừng", "Đang dùng", "Thay đổi dữ liệu".
    /// </summary>
    public class StatusBadge : Control
    {
        static StatusBadge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(StatusBadge), new FrameworkPropertyMetadata(typeof(StatusBadge)));
        }

        public StatusBadge()
        {
            StatusAssist.Refresh(this);
        }

        public static readonly DependencyProperty StatusProperty = StatusAssist.StatusProperty.AddOwner(typeof(StatusBadge));

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(nameof(Text), typeof(string), typeof(StatusBadge), new PropertyMetadata(null));

        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(nameof(ShowIcon), typeof(bool), typeof(StatusBadge), new PropertyMetadata(true));

        public StatusKind Status
        {
            get => (StatusKind)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, value);
        }

        public static readonly DependencyProperty IconProperty = StatusAssist.IconProperty.AddOwner(typeof(StatusBadge));

        /// <summary>Để trống thì lấy icon mặc định của Status.</summary>
        public PackIconKind? Icon
        {
            get => (PackIconKind?)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }
    }
}
