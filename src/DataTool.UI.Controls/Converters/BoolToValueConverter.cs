using System;
using System.Globalization;
using System.Windows.Data;

namespace DataTool.UI.Controls.Converters
{
    /// <summary>Đổi true, false thành giá trị bất kỳ, ví dụ kiểu nút hoặc chữ trên nút.</summary>
    public class BoolToValueConverter : IValueConverter
    {
        public object TrueValue { get; set; }
        public object FalseValue { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is bool b && b ? TrueValue : FalseValue;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
