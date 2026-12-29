using System.Windows;
using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Khung chung của mọi màn hình bên phải: lề, mô tả, hàng công cụ, dòng lỗi, nội dung, ghi chú cuối.
    /// Phần nào không dùng thì bỏ trống. Tên màn hình nằm ở thanh trên của cửa sổ, lấy theo mục menu.
    /// </summary>
    public class PageLayout : ContentControl
    {
        static PageLayout()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PageLayout), new FrameworkPropertyMetadata(typeof(PageLayout)));
        }

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.Register(nameof(Description), typeof(string), typeof(PageLayout), new PropertyMetadata(null));

        public static readonly DependencyProperty ToolbarProperty =
            DependencyProperty.Register(nameof(Toolbar), typeof(object), typeof(PageLayout), new PropertyMetadata(null));

        public static readonly DependencyProperty ActionsProperty =
            DependencyProperty.Register(nameof(Actions), typeof(object), typeof(PageLayout), new PropertyMetadata(null));

        public static readonly DependencyProperty ErrorProperty =
            DependencyProperty.Register(nameof(Error), typeof(string), typeof(PageLayout), new PropertyMetadata(null));

        public static readonly DependencyProperty FooterProperty =
            DependencyProperty.Register(nameof(Footer), typeof(string), typeof(PageLayout), new PropertyMetadata(null));

        /// <summary>Mô tả ngắn dưới thanh trên.</summary>
        public string Description
        {
            get => (string)GetValue(DescriptionProperty);
            set => SetValue(DescriptionProperty, value);
        }

        /// <summary>Bên trái hàng công cụ, ví dụ các nút lọc.</summary>
        public object Toolbar
        {
            get => GetValue(ToolbarProperty);
            set => SetValue(ToolbarProperty, value);
        }

        /// <summary>Các nút bên phải hàng công cụ.</summary>
        public object Actions
        {
            get => GetValue(ActionsProperty);
            set => SetValue(ActionsProperty, value);
        }

        /// <summary>Dòng báo lỗi màu đỏ, trống thì ẩn.</summary>
        public string Error
        {
            get => (string)GetValue(ErrorProperty);
            set => SetValue(ErrorProperty, value);
        }

        /// <summary>Ghi chú nhỏ cuối màn hình.</summary>
        public string Footer
        {
            get => (string)GetValue(FooterProperty);
            set => SetValue(FooterProperty, value);
        }
    }
}
