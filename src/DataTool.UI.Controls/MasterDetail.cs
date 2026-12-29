using System.Windows;
using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Danh sách (Content) bên trái, chi tiết (Detail) bên phải. Hẹp hơn StackWidth thì chi tiết chuyển xuống dưới.
    /// </summary>
    public class MasterDetail : ContentControl
    {
        static MasterDetail()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MasterDetail), new FrameworkPropertyMetadata(typeof(MasterDetail)));
        }

        public static readonly DependencyProperty DetailProperty =
            DependencyProperty.Register(nameof(Detail), typeof(object), typeof(MasterDetail), new PropertyMetadata(null));

        public static readonly DependencyProperty StackWidthProperty =
            DependencyProperty.Register(nameof(StackWidth), typeof(double), typeof(MasterDetail), new PropertyMetadata(840d));

        public object Detail
        {
            get => GetValue(DetailProperty);
            set => SetValue(DetailProperty, value);
        }

        public double StackWidth
        {
            get => (double)GetValue(StackWidthProperty);
            set => SetValue(StackWidthProperty, value);
        }

        private static readonly DependencyPropertyKey IsStackedPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(IsStacked), typeof(bool), typeof(MasterDetail), new PropertyMetadata(false));

        public static readonly DependencyProperty IsStackedProperty = IsStackedPropertyKey.DependencyProperty;

        public bool IsStacked => (bool)GetValue(IsStackedProperty);

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            SetValue(IsStackedPropertyKey, sizeInfo.NewSize.Width < StackWidth);
        }
    }
}
