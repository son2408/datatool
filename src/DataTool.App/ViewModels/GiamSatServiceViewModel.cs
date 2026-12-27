using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataTool.App.Models;

namespace DataTool.App.ViewModels
{
    /// <summary>Một service trên màn hình giám sát: trạng thái, hàng chờ, tài nguyên.</summary>
    public class GiamSatServiceViewModel : ObservableObject
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        private CauHinhGiamSat _config;
        private GiamSatService _data;
        private DateTime _loadedAt;
        private bool _isLoading;

        public GiamSatServiceViewModel(GiamSatService data, CauHinhGiamSat config, Action<GiamSatServiceViewModel> reload)
        {
            _config = config;
            Key = data.Key;
            ReloadCommand = new RelayCommand(() => reload(this), () => !IsLoading);
            Update(data);
        }

        public string Key { get; }
        public RelayCommand ReloadCommand { get; }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                    ReloadCommand.NotifyCanExecuteChanged();
            }
        }

        public TrangThaiService TrangThai { get; private set; }

        public string TrangThaiText => TrangThai == TrangThaiService.DaDung ? "Đã dừng"
            : TrangThai == TrangThaiService.Nghen ? "Nghẽn" : "Bình thường";

        public string LyDo { get; private set; }

        public int TongChoDongBo => (_data.ChoDongBoChangelogs ?? 0) + (_data.ChoDongBoThdk ?? 0) + (_data.ChoDongBoTheoYeuCau ?? 0);
        public int TongChoXoa => (_data.ChoXoaThdk ?? 0) + (_data.ChoXoaTheoYeuCau ?? 0);
        public int TongCho => TongChoDongBo + TongChoXoa;
        public string TongChoDongBoText => Number(TongChoDongBo);
        public string TongChoXoaText => Number(TongChoXoa);

        /// <summary>Thời gian dịch vụ (createdAt), hiện dưới tên service.</summary>
        public string CapNhatText => _data.CreatedAt == null
            ? "Chưa có thời gian dịch vụ"
            : $"Cập nhật lúc {FullTime(_data.CreatedAt)} ({Age(_data.CreatedAt, " trước")})";
        public string DongBoCuoiText => Age(_data.ThoiGianDongBoGanNhat, string.Empty);
        public string DongBoCuoiLuc => FullTime(_data.ThoiGianDongBoGanNhat);

        public IReadOnlyList<MocThoiGian> ThoiGian { get; private set; }
        public IReadOnlyList<HangCho> ChoDongBo { get; private set; }
        public IReadOnlyList<HangCho> ChoXoa { get; private set; }
        public IReadOnlyList<TaiNguyen> TaiNguyen { get; private set; }

        /// <summary>Nhận số liệu mới; trạng thái tính theo thời điểm tải.</summary>
        public void Update(GiamSatService data)
        {
            _data = data;
            _loadedAt = DateTime.Now;
            Evaluate();

            ThoiGian = new[]
            {
                Moment("Thời gian đồng bộ gần nhất", "thoiGianDongBoGanNhat", data.ThoiGianDongBoGanNhat),
                Moment("Thời gian hồ sơ đồng bộ gần nhất", "thoiGianHoSoGanNhat", data.ThoiGianHoSoGanNhat)
            };

            // Mọi hàng chờ dùng chung một thang để so được với nhau; tối thiểu 100 để vài mục chờ không hiện thành thanh đầy
            double max = new[] { 100, data.ChoDongBoChangelogs, data.ChoDongBoThdk, data.ChoDongBoTheoYeuCau, data.ChoXoaThdk, data.ChoXoaTheoYeuCau }
                .Max(v => v ?? 0);
            ChoDongBo = new[]
            {
                Queue("Changelogs", "choDongBoChangelogs", data.ChoDongBoChangelogs, max),
                Queue("THDK", "choDongBoThdk", data.ChoDongBoThdk, max),
                Queue("Theo yêu cầu", "choDongBoTheoYeuCau", data.ChoDongBoTheoYeuCau, max)
            };
            ChoXoa = new[]
            {
                Queue("THDK", "choXoaThdk", data.ChoXoaThdk, max),
                Queue("Theo yêu cầu", "choXoaTheoYeuCau", data.ChoXoaTheoYeuCau, max)
            };
            TaiNguyen = new[]
            {
                new TaiNguyen($"CPU {data.CpuCore} core", data.CpuUsagePercent, Percent(data.CpuUsagePercent),
                    "Service dùng " + Percent(data.CpuProcessPercent)),
                new TaiNguyen($"RAM {data.TotalRam.ToString("0.#", Vi)} GB", data.RamUsagePercent, Percent(data.RamUsagePercent),
                    $"Service dùng {data.RamProcessGB.ToString("0.##", Vi)} GB ({Percent(data.RamProcessPercent)})")
            };

            OnPropertyChanged(string.Empty); // làm mới mọi thuộc tính
        }

        /// <summary>Tính lại trạng thái theo cấu hình mới, không tải lại số liệu.</summary>
        public void ApplyConfig(CauHinhGiamSat config)
        {
            _config = config;
            Evaluate();
            OnPropertyChanged(string.Empty);
        }

        private void Evaluate()
        {
            string waiting = $"Còn {Number(TongCho)} hồ sơ đang chờ.";
            var signal = Elapsed(_data.CreatedAt);

            if (signal == null || signal > TimeSpan.FromMinutes(_config.PhutDung))
            {
                TrangThai = TrangThaiService.DaDung;
                LyDo = (signal == null ? "Chưa nhận được tín hiệu nào từ service. " : $"Mất tín hiệu {Duration(signal.Value)}. ") + waiting;
            }
            else if (TongChoDongBo > _config.HoSoNghen || TongChoXoa > _config.HoSoNghen)
            {
                TrangThai = TrangThaiService.Nghen;
                var over = new List<string>();
                if (TongChoDongBo > _config.HoSoNghen) over.Add($"{Number(TongChoDongBo)} hồ sơ chờ đồng bộ");
                if (TongChoXoa > _config.HoSoNghen) over.Add($"{Number(TongChoXoa)} hồ sơ chờ xoá");
                LyDo = $"Có {string.Join(" và ", over)}.";
            }
            else
            {
                TrangThai = TrangThaiService.BinhThuong;
                LyDo = TongCho == 0 ? "Service đang chạy, không còn hồ sơ nào chờ." : "Service đang chạy. " + waiting;
            }
        }

        // MongoDB trả về giờ UTC, còn màn hình hiện giờ máy
        private static DateTime? Local(DateTime? time) =>
            time?.Kind == DateTimeKind.Utc ? time.Value.ToLocalTime() : time;

        private TimeSpan? Elapsed(DateTime? time)
        {
            var elapsed = _loadedAt - Local(time);
            return elapsed < TimeSpan.Zero ? TimeSpan.Zero : elapsed; // đồng hồ hai máy lệch nhau
        }

        private string Age(DateTime? time, string suffix)
        {
            var elapsed = Elapsed(time);
            return elapsed == null ? "—" : Duration(elapsed.Value) + suffix;
        }

        private static string FullTime(DateTime? time) =>
            Local(time)?.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture) ?? "Chưa có dữ liệu";

        private static string Duration(TimeSpan t)
        {
            if (t.TotalMinutes < 1) return $"{(int)t.TotalSeconds} giây";
            if (t.TotalHours < 1) return $"{(int)t.TotalMinutes} phút";
            if (t.TotalDays < 1) return t.Minutes == 0 ? $"{t.Hours} giờ" : $"{t.Hours} giờ {t.Minutes} phút";
            return $"{(int)t.TotalDays} ngày";
        }

        private MocThoiGian Moment(string label, string field, DateTime? time) =>
            new MocThoiGian(label, field, FullTime(time), time == null ? null : Age(time, " trước"));

        private static HangCho Queue(string label, string field, int? value, double max) =>
            new HangCho(label, field, value ?? 0, value == null ? "—" : Number(value.Value), max);

        internal static string Number(int value) => value.ToString("N0", Vi);
        private static string Percent(double value) => value.ToString("0.##", Vi) + "%";
    }

    /// <summary>Một mốc thời gian của service: ngày giờ và cách đây bao lâu.</summary>
    public sealed class MocThoiGian
    {
        public MocThoiGian(string label, string field, string time, string age)
        {
            Label = label;
            Field = field;
            Time = time;
            Age = age;
        }

        public string Label { get; }

        /// <summary>Tên trường trong MongoDB, hiện khi rê chuột.</summary>
        public string Field { get; }

        public string Time { get; }
        public string Age { get; }
    }

    /// <summary>Một hàng chờ (một dòng có thanh độ dài).</summary>
    public sealed class HangCho
    {
        public HangCho(string label, string field, double value, string text, double max)
        {
            Label = label;
            Field = field;
            Value = value;
            Text = text;
            Max = max;
        }

        public string Label { get; }
        public string Field { get; }
        public double Value { get; }
        public string Text { get; }
        public double Max { get; }
    }

    /// <summary>Mức dùng CPU hoặc RAM của máy chủ.</summary>
    public sealed class TaiNguyen
    {
        public TaiNguyen(string label, double value, string text, string processText)
        {
            Label = label;
            Value = value;
            Text = text;
            ProcessText = processText;
        }

        public string Label { get; }
        public double Value { get; }
        public string Text { get; }
        public string ProcessText { get; }
        public bool IsHigh => Value >= 75 && Value < 90;
        public bool IsCritical => Value >= 90;
    }
}
