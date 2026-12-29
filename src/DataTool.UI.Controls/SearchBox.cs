using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;

namespace DataTool.UI.Controls
{
    /// <summary>Ô tìm kiếm có icon kính lúp, nút xoá và chữ gợi ý (Hint).</summary>
    public class SearchBox : TextBox
    {
        public SearchBox()
        {
            SetResourceReference(StyleProperty, "DT.Field.Search");
        }

        public static readonly DependencyProperty HintProperty =
            DependencyProperty.Register(nameof(Hint), typeof(string), typeof(SearchBox),
                new PropertyMetadata(null, (d, e) => HintAssist.SetHint(d, e.NewValue)));

        public string Hint
        {
            get => (string)GetValue(HintProperty);
            set => SetValue(HintProperty, value);
        }
    }
}
