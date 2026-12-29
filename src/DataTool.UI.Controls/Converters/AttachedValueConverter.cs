using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace DataTool.UI.Controls.Converters
{
    /// <summary>Đọc một thuộc tính đính kèm (ConverterParameter) của đối tượng, ví dụ DataTable.Align của cột.</summary>
    public class AttachedValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is DependencyObject d && parameter is DependencyProperty property ? d.GetValue(property) : DependencyProperty.UnsetValue;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
