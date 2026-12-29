using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Khung thông báo nền nhạt, màu theo Status: Title in đậm (có thể bỏ trống) và Message.
    /// </summary>
    public class StatusBanner : Control
    {
        static StatusBanner()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(StatusBanner), new FrameworkPropertyMetadata(typeof(StatusBanner)));
        }

        public StatusBanner()
        {
            StatusAssist.Refresh(this);
        }

        public static readonly DependencyProperty StatusProperty = StatusAssist.StatusProperty.AddOwner(typeof(StatusBanner));

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(StatusBanner), new PropertyMetadata(null));

        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(nameof(Message), typeof(string), typeof(StatusBanner), new PropertyMetadata(null));

        public static readonly DependencyProperty IconProperty = StatusAssist.IconProperty.AddOwner(typeof(StatusBanner));

        /// <summary>Để trống thì lấy icon mặc định của Status.</summary>
        public PackIconKind? Icon
        {
            get => (PackIconKind?)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public StatusKind Status
        {
            get => (StatusKind)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public string Message
        {
            get => (string)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }
    }
}
