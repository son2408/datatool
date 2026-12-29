using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using DataTool.App.Helpers;
using DataTool.App.Models;
using DataTool.App.Vbdlis;
using DataTool.UI.Controls;

namespace DataTool.App.ViewModels
{
    /// <summary>Số liệu biểu đồ tổng hồ sơ chờ (chờ đồng bộ và chờ xoá) của một service trong 24 giờ qua.</summary>
    public class LichSuHoSoCho : ObservableObject
    {
        private static readonly TimeSpan Khoang = TimeSpan.FromHours(24);

        /// <summary>Service ghi 2 phút một lần, nên ngắt đường sớm hơn mức này sẽ làm biểu đồ vụn ra.</summary>
        private const int PhutNgatToiThieu = 5;

        private readonly string _key;
        private bool _isLoading;

        public LichSuHoSoCho(string key)
        {
            _key = key;
        }

        /// <summary>Theo thời gian tăng dần.</summary>
        public IReadOnlyList<ChartPoint> Points { get; private set; } = new ChartPoint[0];
        public DateTime From { get; private set; }
        public DateTime To { get; private set; }

        /// <summary>Hai lần ghi cách nhau quá mức này thì coi là service mất tín hiệu.</summary>
        public TimeSpan MaxGap { get; private set; }

        /// <summary>Chữ hiện khi không có điểm nào để vẽ.</summary>
        public string EmptyText { get; private set; } = "Đang tải...";

        public void ApplyConfig(CauHinhGiamSat config)
        {
            MaxGap = TimeSpan.FromMinutes(Math.Max(config.PhutDung, PhutNgatToiThieu));
            OnPropertyChanged(nameof(MaxGap));
        }

        /// <summary>Tải lại; đang tải thì bỏ qua. Biểu đồ cũ vẫn hiện cho tới khi có số liệu mới.</summary>
        public async Task LoadAsync()
        {
            if (_isLoading) return;
            _isLoading = true;

            var now = DateTime.Now;
            var from = now - Khoang;
            try
            {
                var data = await Task.Run(() => GiamSatVnlisHangNgay.LayLichSu(_key, from));
                Show(ToPoints(data, from), from, now, "Chưa có dữ liệu trong 24 giờ qua.");
            }
            catch (Exception ex)
            {
                Show(new ChartPoint[0], from, now, "Không tải được biểu đồ: " + ex.Message);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private static IReadOnlyList<ChartPoint> ToPoints(IEnumerable<GiamSatService> data, DateTime from) =>
            (from item in data
             let time = item.CreatedAt.ToGioMay()
             where time >= @from
             orderby time
             select new ChartPoint(time.Value, item.TongCho())).ToList();

        private void Show(IReadOnlyList<ChartPoint> points, DateTime from, DateTime to, string emptyText)
        {
            Points = points;
            From = from;
            // Đồng hồ máy tỉnh có thể chạy nhanh hơn máy này
            To = points.Count > 0 && points[points.Count - 1].Time > to ? points[points.Count - 1].Time : to;
            EmptyText = emptyText;
            OnPropertyChanged(string.Empty);
        }
    }
}
