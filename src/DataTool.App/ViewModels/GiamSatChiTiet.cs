using System;
using CommunityToolkit.Mvvm.ComponentModel;
using DataTool.App.Helpers;

namespace DataTool.App.ViewModels
{
    // Các dòng trong phần chi tiết của một service. Mỗi dòng tạo một lần rồi chỉ cập nhật giá trị,
    // để khi tải lại giao diện chỉ đổi con số chứ không vẽ lại dòng.

    /// <summary>Một mốc thời gian: ngày giờ và cách đây bao lâu.</summary>
    public sealed class MocThoiGian : ObservableObject
    {
        public MocThoiGian(string label, string field)
        {
            Label = label;
            Field = field;
        }

        public string Label { get; }

        /// <summary>Tên trường trong MongoDB, hiện khi rê chuột.</summary>
        public string Field { get; }

        public string Time { get; private set; }
        public string Age { get; private set; }

        public void Update(DateTime? time, TimeSpan? age)
        {
            Time = DinhDang.NgayGio(time);
            Age = age == null ? null : DinhDang.KhoangThoiGian(age) + " trước";
            OnPropertyChanged(string.Empty);
        }
    }

    /// <summary>Một hàng chờ, có thanh độ dài.</summary>
    public sealed class HangCho : ObservableObject
    {
        public HangCho(string label, string field)
        {
            Label = label;
            Field = field;
        }

        public string Label { get; }

        /// <summary>Tên trường trong MongoDB, hiện khi rê chuột.</summary>
        public string Field { get; }

        public double Value { get; private set; }
        public double Max { get; private set; }
        public string Text { get; private set; }

        public void Update(int? value, int max)
        {
            Value = value ?? 0;
            Max = max;
            Text = DinhDang.So(value);
            OnPropertyChanged(string.Empty);
        }
    }

    /// <summary>Mức dùng CPU hoặc RAM của máy chủ.</summary>
    public sealed class TaiNguyen : ObservableObject
    {
        public string Label { get; private set; }
        public double Value { get; private set; }
        public string Text { get; private set; }
        public string ProcessText { get; private set; }
        public bool IsHigh => Value >= 75 && Value < 90;
        public bool IsCritical => Value >= 90;

        public void Update(string label, double percent, string processUsage)
        {
            Label = label;
            Value = percent;
            Text = DinhDang.PhanTram(percent);
            ProcessText = "Service dùng " + processUsage;
            OnPropertyChanged(string.Empty);
        }
    }
}
