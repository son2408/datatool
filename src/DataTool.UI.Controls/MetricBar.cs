using System.Windows;
using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Một số liệu có thanh độ dài, màu thanh theo Status.
    /// Mặc định nằm trên một dòng: nhãn, thanh, số. IsStacked: nhãn và số ở trên, thanh ở dưới, Caption dưới cùng.
    /// </summary>
    public class MetricBar : Control
    {
        static MetricBar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MetricBar), new FrameworkPropertyMetadata(typeof(MetricBar)));
        }

        public MetricBar()
        {
            StatusAssist.Refresh(this);
        }

        public static readonly DependencyProperty StatusProperty = StatusAssist.StatusProperty.AddOwner(typeof(MetricBar));

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(nameof(Label), typeof(string), typeof(MetricBar), new PropertyMetadata(null));

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(double), typeof(MetricBar), new PropertyMetadata(0d));

        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(MetricBar), new PropertyMetadata(100d));

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(nameof(Text), typeof(string), typeof(MetricBar), new PropertyMetadata(null));

        public static readonly DependencyProperty CaptionProperty =
            DependencyProperty.Register(nameof(Caption), typeof(string), typeof(MetricBar), new PropertyMetadata(null));

        public static readonly DependencyProperty IsStackedProperty =
            DependencyProperty.Register(nameof(IsStacked), typeof(bool), typeof(MetricBar), new PropertyMetadata(false));

        public StatusKind Status
        {
            get => (StatusKind)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public double Maximum
        {
            get => (double)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        /// <summary>Số hiện bên phải, đã định dạng.</summary>
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        /// <summary>Chú thích nhỏ, chỉ hiện khi IsStacked.</summary>
        public string Caption
        {
            get => (string)GetValue(CaptionProperty);
            set => SetValue(CaptionProperty, value);
        }

        public bool IsStacked
        {
            get => (bool)GetValue(IsStackedProperty);
            set => SetValue(IsStackedProperty, value);
        }
    }
}
