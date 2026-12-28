using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MaterialDesignThemes.Wpf;

namespace DataTool.UI.Controls
{
    /// <summary>Icon xoay khi IsSpinning bật, dùng cho nút tải lại.</summary>
    public class SpinIcon : PackIcon
    {
        private readonly RotateTransform _rotation = new RotateTransform();

        public SpinIcon()
        {
            RenderTransformOrigin = new Point(0.5, 0.5);
            RenderTransform = _rotation;
        }

        public static readonly DependencyProperty IsSpinningProperty =
            DependencyProperty.Register(nameof(IsSpinning), typeof(bool), typeof(SpinIcon),
                new PropertyMetadata(false, (d, e) => ((SpinIcon)d).UpdateSpin((bool)e.NewValue)));

        public bool IsSpinning
        {
            get => (bool)GetValue(IsSpinningProperty);
            set => SetValue(IsSpinningProperty, value);
        }

        private void UpdateSpin(bool spin)
        {
            _rotation.BeginAnimation(RotateTransform.AngleProperty, spin
                ? new DoubleAnimation(0, 360, TimeSpan.FromSeconds(0.8)) { RepeatBehavior = RepeatBehavior.Forever }
                : null);
        }
    }
}
