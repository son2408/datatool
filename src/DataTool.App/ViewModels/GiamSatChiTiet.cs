using System;
using CommunityToolkit.Mvvm.ComponentModel;
using DataTool.App.Helpers;
using DataTool.UI.Controls;

namespace DataTool.App.ViewModels
{
    // Các dòng trong phần chi tiết của một service. Mỗi dòng tạo một lần rồi chỉ cập nhật giá trị,
    // để khi tải lại giao diện chỉ đổi con số chứ không vẽ lại dòng.

    /// <summary>Một mốc thời gian.</summary>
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

        public void Update(DateTime? time)
        {
            Time = DinhDang.NgayGio(time);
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
        public StatusKind Status => Value >= 90 ? StatusKind.Danger : Value >= 75 ? StatusKind.Warning : StatusKind.Info;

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
