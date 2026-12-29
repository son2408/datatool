using System.Windows;
using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Nút lọc có chấm màu theo Status, nhãn (Content) và số lượng (Count).
    /// </summary>
    public class FilterChip : RadioButton
    {
        static FilterChip()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FilterChip), new FrameworkPropertyMetadata(typeof(FilterChip)));
        }

        public FilterChip()
        {
            StatusAssist.Refresh(this);
        }

        public static readonly DependencyProperty StatusProperty = StatusAssist.StatusProperty.AddOwner(typeof(FilterChip));

        public static readonly DependencyProperty CountProperty =
            DependencyProperty.Register(nameof(Count), typeof(int), typeof(FilterChip), new PropertyMetadata(0));

        public StatusKind Status
        {
            get => (StatusKind)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public int Count
        {
            get => (int)GetValue(CountProperty);
            set => SetValue(CountProperty, value);
        }
    }
}
