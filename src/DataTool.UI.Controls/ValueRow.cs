using System.Windows;
using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Một dòng nhãn bên trái, giá trị bên phải. IsHeading: chữ lớn hơn, dùng làm tiêu đề của một nhóm số liệu.
    /// </summary>
    public class ValueRow : Control
    {
        static ValueRow()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ValueRow), new FrameworkPropertyMetadata(typeof(ValueRow)));
        }

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(nameof(Label), typeof(string), typeof(ValueRow), new PropertyMetadata(null));

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(string), typeof(ValueRow), new PropertyMetadata(null));

        public static readonly DependencyProperty IsHeadingProperty =
            DependencyProperty.Register(nameof(IsHeading), typeof(bool), typeof(ValueRow), new PropertyMetadata(false));

        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        public string Value
        {
            get => (string)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public bool IsHeading
        {
            get => (bool)GetValue(IsHeadingProperty);
            set => SetValue(IsHeadingProperty, value);
        }
    }
}
