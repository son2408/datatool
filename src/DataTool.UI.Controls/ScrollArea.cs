using System.Windows;
using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>Vùng cuộn dọc với thanh cuộn mảnh, dùng thay ScrollViewer.</summary>
    public class ScrollArea : ScrollViewer
    {
        static ScrollArea()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ScrollArea), new FrameworkPropertyMetadata(typeof(ScrollArea)));
        }
    }
}
