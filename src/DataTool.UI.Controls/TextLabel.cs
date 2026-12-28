using System.Windows;
using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Chữ dùng chung: chọn cỡ bằng Kind, màu bằng Tone. Vẫn đặt được FontSize, Foreground... như TextBlock.
    /// </summary>
    public class TextLabel : TextBlock
    {
        public TextLabel()
        {
            ApplyKind();
        }

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(nameof(Kind), typeof(LabelKind), typeof(TextLabel),
                new PropertyMetadata(LabelKind.Body, (d, e) => ((TextLabel)d).ApplyKind()));

        public static readonly DependencyProperty ToneProperty =
            DependencyProperty.Register(nameof(Tone), typeof(LabelTone), typeof(TextLabel),
                new PropertyMetadata(LabelTone.Default, (d, e) => ((TextLabel)d).ApplyTone()));

        public LabelKind Kind
        {
            get => (LabelKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        public LabelTone Tone
        {
            get => (LabelTone)GetValue(ToneProperty);
            set => SetValue(ToneProperty, value);
        }

        private void ApplyKind() => SetResourceReference(StyleProperty, "DT.Text." + Kind);

        private void ApplyTone()
        {
            string key = BrushKey(Tone);
            if (key == null)
                ClearValue(ForegroundProperty);
            else
                SetResourceReference(ForegroundProperty, key);
        }

        private static string BrushKey(LabelTone tone)
        {
            switch (tone)
            {
                case LabelTone.Strong: return "DT.Brush.TextPrimary";
                case LabelTone.Muted: return "DT.Brush.TextSecondary";
                case LabelTone.Primary: return "DT.Brush.Primary";
                case LabelTone.Success: return "DT.Brush.Success";
                case LabelTone.Warning: return "DT.Brush.WarningDark";
                case LabelTone.Danger: return "DT.Brush.Danger";
                default: return null;
            }
        }
    }
}
