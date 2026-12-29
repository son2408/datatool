using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DataTool.UI.Controls
{
    /// <summary>
    /// Bảng dùng chung cho mọi trang. Trang chỉ khai báo ItemsSource và các cột (DataGridTextColumn, DataGridTemplateColumn);
    /// tiêu đề cột, chiều cao dòng, màu dòng chọn, đường kẻ, thanh cuộn nằm ở Themes/Table.xaml.
    /// Mỗi cột đặt thêm được DataTable.Align (canh trái, phải), DataTable.IsStrong (chữ đậm) và DataTable.HeaderToolTip (chú thích tiêu đề).
    /// </summary>
    public class DataTable : DataGrid
    {
        static DataTable()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DataTable), new FrameworkPropertyMetadata(typeof(DataTable)));
        }

        public DataTable()
        {
            // Đặt trực tiếp để không bị style ngầm định của Material Design ghi đè
            SetResourceReference(ColumnHeaderStyleProperty, new ComponentResourceKey(typeof(DataTable), "Header"));
            SetResourceReference(CellStyleProperty, new ComponentResourceKey(typeof(DataTable), "Cell"));
            SetResourceReference(RowStyleProperty, new ComponentResourceKey(typeof(DataTable), "Row"));
            Columns.CollectionChanged += (s, e) => ApplyTextStyle();
        }

        private void ApplyTextStyle()
        {
            if (!(TryFindResource(new ComponentResourceKey(typeof(DataTable), "Text")) is Style text)) return;
            foreach (var column in Columns.OfType<DataGridTextColumn>())
            {
                if (column.ReadLocalValue(DataGridBoundColumn.ElementStyleProperty) == DependencyProperty.UnsetValue)
                    column.ElementStyle = text;
            }
        }

        public static readonly DependencyProperty EmptyTextProperty =
            DependencyProperty.Register(nameof(EmptyText), typeof(string), typeof(DataTable), new PropertyMetadata("Chưa có dữ liệu."));

        /// <summary>Chữ hiện khi bảng không có dòng nào.</summary>
        public string EmptyText
        {
            get => (string)GetValue(EmptyTextProperty);
            set => SetValue(EmptyTextProperty, value);
        }

        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.Register(nameof(HeaderBackground), typeof(Brush), typeof(DataTable), new PropertyMetadata(null));

        public static readonly DependencyProperty HeaderForegroundProperty =
            DependencyProperty.Register(nameof(HeaderForeground), typeof(Brush), typeof(DataTable), new PropertyMetadata(null));

        /// <summary>Màu nền dòng tiêu đề. Không đặt thì dùng màu chung DT.Brush.TableHeader.</summary>
        public Brush HeaderBackground
        {
            get => (Brush)GetValue(HeaderBackgroundProperty);
            set => SetValue(HeaderBackgroundProperty, value);
        }

        /// <summary>Màu chữ dòng tiêu đề. Không đặt thì dùng màu chung DT.Brush.TableHeaderText.</summary>
        public Brush HeaderForeground
        {
            get => (Brush)GetValue(HeaderForegroundProperty);
            set => SetValue(HeaderForegroundProperty, value);
        }

        /// <summary>Canh lề của cả tiêu đề và ô trong cột.</summary>
        public static readonly DependencyProperty AlignProperty =
            DependencyProperty.RegisterAttached("Align", typeof(HorizontalAlignment), typeof(DataTable), new PropertyMetadata(HorizontalAlignment.Left));

        public static HorizontalAlignment GetAlign(DependencyObject column) => (HorizontalAlignment)column.GetValue(AlignProperty);
        public static void SetAlign(DependencyObject column, HorizontalAlignment value) => column.SetValue(AlignProperty, value);

        /// <summary>Chữ đậm cho cột chính hoặc cột số liệu.</summary>
        public static readonly DependencyProperty IsStrongProperty =
            DependencyProperty.RegisterAttached("IsStrong", typeof(bool), typeof(DataTable), new PropertyMetadata(false));

        public static bool GetIsStrong(DependencyObject column) => (bool)column.GetValue(IsStrongProperty);
        public static void SetIsStrong(DependencyObject column, bool value) => column.SetValue(IsStrongProperty, value);

        /// <summary>Chú thích hiện khi rê chuột vào tiêu đề cột.</summary>
        public static readonly DependencyProperty HeaderToolTipProperty =
            DependencyProperty.RegisterAttached("HeaderToolTip", typeof(string), typeof(DataTable), new PropertyMetadata(null));

        public static string GetHeaderToolTip(DependencyObject column) => (string)column.GetValue(HeaderToolTipProperty);
        public static void SetHeaderToolTip(DependencyObject column, string value) => column.SetValue(HeaderToolTipProperty, value);
    }
}
