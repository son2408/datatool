using System.Windows;
using System.Windows.Controls;

namespace DataTool.App.Views
{
    public partial class GiamSatView : UserControl
    {
        /// <summary>Hẹp hơn mức này thì chi tiết chuyển xuống dưới danh sách.</summary>
        private const double StackWidth = 840;

        public GiamSatView()
        {
            InitializeComponent();
        }

        private void OnBodySizeChanged(object sender, SizeChangedEventArgs e)
        {
            bool stacked = e.NewSize.Width < StackWidth;
            Grid.SetColumnSpan(ListCard, stacked ? 3 : 1);
            Grid.SetRowSpan(ListCard, stacked ? 1 : 3);
            Grid.SetColumn(DetailCard, stacked ? 0 : 2);
            Grid.SetColumnSpan(DetailCard, stacked ? 3 : 1);
            Grid.SetRow(DetailCard, stacked ? 2 : 0);
            Grid.SetRowSpan(DetailCard, stacked ? 1 : 3);
        }
    }
}
