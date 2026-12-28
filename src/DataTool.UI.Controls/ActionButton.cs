using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Nút dùng chung: chọn kiểu bằng Kind, chữ bằng Content, thêm Icon nếu cần.
    /// Muốn màu riêng thì đặt Background, Foreground, BorderBrush ngay tại nút.
    /// </summary>
    public class ActionButton : Button
    {
        public ActionButton()
        {
            ApplyKind();
            SetResourceReference(ContentTemplateProperty, new ComponentResourceKey(typeof(ActionButton), "Content"));
        }

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(nameof(Kind), typeof(ButtonKind), typeof(ActionButton),
                new PropertyMetadata(ButtonKind.Primary, (d, e) => ((ActionButton)d).ApplyKind()));

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(PackIconKind?), typeof(ActionButton), new PropertyMetadata(null));

        public static readonly DependencyProperty IconSizeProperty =
            DependencyProperty.Register(nameof(IconSize), typeof(double), typeof(ActionButton), new PropertyMetadata(18d));

        public static readonly DependencyProperty IsSpinningProperty =
            DependencyProperty.Register(nameof(IsSpinning), typeof(bool), typeof(ActionButton), new PropertyMetadata(false));

        public ButtonKind Kind
        {
            get => (ButtonKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        /// <summary>Để trống thì nút chỉ có chữ.</summary>
        public PackIconKind? Icon
        {
            get => (PackIconKind?)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        /// <summary>Xoay icon, ví dụ khi đang tải lại.</summary>
        public bool IsSpinning
        {
            get => (bool)GetValue(IsSpinningProperty);
            set => SetValue(IsSpinningProperty, value);
        }

        private void ApplyKind() => SetResourceReference(StyleProperty, "DT.Button." + Kind);
    }
}
