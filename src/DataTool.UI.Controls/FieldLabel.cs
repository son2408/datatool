using System.Windows;
using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Nhãn đặt trên ô nhập, kèm chú thích ngắn (Hint). Mọi ô nhập dùng chung nhãn này.
    /// </summary>
    public class FieldLabel : Control
    {
        static FieldLabel()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FieldLabel), new FrameworkPropertyMetadata(typeof(FieldLabel)));
        }

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(nameof(Label), typeof(string), typeof(FieldLabel), new PropertyMetadata(null));

        public static readonly DependencyProperty HintProperty =
            DependencyProperty.Register(nameof(Hint), typeof(string), typeof(FieldLabel), new PropertyMetadata(null));

        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        public string Hint
        {
            get => (string)GetValue(HintProperty);
            set => SetValue(HintProperty, value);
        }
    }
}
