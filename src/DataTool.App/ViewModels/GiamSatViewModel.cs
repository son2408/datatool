using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataTool.App.Models;
using DataTool.App.Vbdlis;
using DataTool.Configuration;

namespace DataTool.App.ViewModels
{
    /// <summary>Màn hình giám sát các service vnlis-hangngay của từng tỉnh.</summary>
    public class GiamSatViewModel : ObservableObject
    {
        private const int DefaultInterval = 5;

        private readonly UserSettingsStore _settingsStore;
        private readonly NguongGiamSat _nguong;
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private ChuKyTaiLai _interval;
        private string _customMinutes = "10";
        private DateTime? _loadedAt;
        private DateTime _nextAt;
        private readonly ObservableCollection<GiamSatServiceViewModel> _services = new ObservableCollection<GiamSatServiceViewModel>();
        private GiamSatServiceViewModel _selected;
        private TrangThaiService? _filter;
        private bool _isLoading;
        private string _error;

        public GiamSatViewModel(string group, string title, UserSettingsStore settingsStore)
        {
            _settingsStore = settingsStore;
            Group = group;
            Title = title;

            var settings = settingsStore.Load();
            var defaults = (Dung: (int)GiamSatVnlisHangNgay.NguongDung.TotalMinutes, Nghen: (int)GiamSatVnlisHangNgay.NguongNghen.TotalMinutes);
            _nguong = new NguongGiamSat
            {
                Dung = TimeSpan.FromMinutes(settings.GiamSatPhutDung ?? defaults.Dung),
                Nghen = TimeSpan.FromMinutes(settings.GiamSatPhutNghen ?? defaults.Nghen)
            };
            CauHinhNguong = new CauHinhNguongViewModel(
                () => ((int)_nguong.Dung.TotalMinutes, (int)_nguong.Nghen.TotalMinutes), defaults, SaveThresholds);

            Filters = new[]
            {
                new BoLocTrangThai("Tất cả", null, ApplyFilter, isSelected: true),
                new BoLocTrangThai("Đã dừng", TrangThaiService.DaDung, ApplyFilter),
                new BoLocTrangThai("Nghẽn", TrangThaiService.Nghen, ApplyFilter),
                new BoLocTrangThai("Bình thường", TrangThaiService.BinhThuong, ApplyFilter)
            };

            // Service có vấn đề lên đầu, trong cùng trạng thái thì nhiều mục chờ hơn lên trước
            Services = CollectionViewSource.GetDefaultView(_services);
            Services.Filter = x => _filter == null || ((GiamSatServiceViewModel)x).TrangThai == _filter;
            Services.SortDescriptions.Add(new SortDescription(nameof(GiamSatServiceViewModel.TrangThai), ListSortDirection.Ascending));
            Services.SortDescriptions.Add(new SortDescription(nameof(GiamSatServiceViewModel.TongCho), ListSortDirection.Descending));

            Intervals = new[]
            {
                new ChuKyTaiLai("Tắt", 0),
                new ChuKyTaiLai("1 phút", 1),
                new ChuKyTaiLai("2 phút", 2),
                new ChuKyTaiLai("5 phút", 5),
                new ChuKyTaiLai("15 phút", 15),
                new ChuKyTaiLai("Tự nhập", null)
            };
            int saved = settings.GiamSatPhutTaiLai ?? DefaultInterval;
            _interval = Intervals.FirstOrDefault(x => x.Minutes == saved);
            if (_interval == null)
            {
                _interval = Intervals.First(x => x.Minutes == null);
                _customMinutes = saved.ToString();
            }

            ReloadAllCommand = new AsyncRelayCommand(ReloadAllAsync);
            _timer.Tick += (s, e) =>
            {
                if (!ReloadAllCommand.IsRunning) ReloadAllCommand.Execute(null);
            };
            ReloadAllCommand.Execute(null);
        }

        public string Group { get; }
        public string Title { get; }
        public bool IsSample => GiamSatVnlisHangNgay.LaDuLieuGiaLap;

        public string RuleText =>
            $"Đã dừng: không có tín hiệu quá {_nguong.Dung.TotalMinutes:0} phút. " +
            $"Nghẽn: còn mục chờ nhưng quá {_nguong.Nghen.TotalMinutes:0} phút chưa đồng bộ được.";

        public CauHinhNguongViewModel CauHinhNguong { get; }

        private bool SaveThresholds(int dung, int nghen)
        {
            if (!SaveSettings(s =>
            {
                s.GiamSatPhutDung = dung;
                s.GiamSatPhutNghen = nghen;
            })) return false;

            _nguong.Dung = TimeSpan.FromMinutes(dung);
            _nguong.Nghen = TimeSpan.FromMinutes(nghen);
            foreach (var s in _services) s.ApplyThresholds();
            OnPropertyChanged(nameof(RuleText));
            RefreshView();
            return true;
        }

        private bool SaveSettings(Action<UserSettings> change)
        {
            try
            {
                _settingsStore.Update(change);
                return true;
            }
            catch (Exception ex)
            {
                Error = "Không lưu được cấu hình giám sát: " + ex.Message;
                return false;
            }
        }

        /// <summary>Các lựa chọn tự tải lại.</summary>
        public IReadOnlyList<ChuKyTaiLai> Intervals { get; }

        public ChuKyTaiLai Interval
        {
            get => _interval;
            set
            {
                if (value == null || !SetProperty(ref _interval, value)) return;
                OnPropertyChanged(nameof(IsCustomInterval));
                ChangeInterval();
            }
        }

        public bool IsCustomInterval => Interval.Minutes == null;

        /// <summary>Số phút người dùng tự nhập.</summary>
        public string CustomMinutes
        {
            get => _customMinutes;
            set
            {
                if (SetProperty(ref _customMinutes, value)) ChangeInterval();
            }
        }

        /// <summary>Số phút đang áp dụng: 0 là tắt, null là số tự nhập không hợp lệ.</summary>
        private int? ActiveMinutes
        {
            get
            {
                return IsCustomInterval ? CauHinhNguongViewModel.ParseMinutes(CustomMinutes) : Interval.Minutes;
            }
        }

        /// <summary>Người dùng đổi chu kỳ: đếm lại và ghi nhớ cho lần mở sau.</summary>
        private void ChangeInterval()
        {
            RestartTimer();
            if (ActiveMinutes is int minutes) SaveSettings(s => s.GiamSatPhutTaiLai = minutes);
        }

        public bool IsIntervalInvalid => ActiveMinutes == null;

        /// <summary>Lần tải gần nhất và lần tự tải tiếp theo.</summary>
        public string ScheduleText
        {
            get
            {
                if (IsIntervalInvalid) return $"Nhập số phút từ 1 đến {CauHinhNguongViewModel.MaxMinutes}";
                string loaded = _loadedAt == null ? string.Empty : $"Đã tải lúc {_loadedAt:HH:mm:ss}";
                if (!_timer.IsEnabled) return loaded;
                string next = $"tải lại lúc {_nextAt:HH:mm:ss}";
                return loaded.Length == 0 ? "Tự " + next : $"{loaded}, tự {next}";
            }
        }

        /// <summary>Đếm lại từ đầu, gọi khi đổi chu kỳ và sau mỗi lần tải tất cả.</summary>
        private void RestartTimer()
        {
            _timer.Stop();
            int minutes = ActiveMinutes ?? 0;
            if (minutes > 0)
            {
                _timer.Interval = TimeSpan.FromMinutes(minutes);
                _nextAt = DateTime.Now + _timer.Interval;
                _timer.Start();
            }
            OnPropertyChanged(nameof(IsIntervalInvalid));
            OnPropertyChanged(nameof(ScheduleText));
        }

        public IReadOnlyList<BoLocTrangThai> Filters { get; }
        public ICollectionView Services { get; }
        public AsyncRelayCommand ReloadAllCommand { get; }

        /// <summary>Service đang xem chi tiết. Danh sách trả về null khi bộ lọc ẩn dòng đang chọn: khi đó giữ nguyên.</summary>
        public GiamSatServiceViewModel Selected
        {
            get => _selected;
            set
            {
                if (value != null) SetProperty(ref _selected, value);
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            private set
            {
                if (SetProperty(ref _isLoading, value)) OnPropertyChanged(nameof(EmptyText));
            }
        }

        public string Error
        {
            get => _error;
            private set => SetProperty(ref _error, value);
        }

        /// <summary>Chữ hiện khi danh sách trống, null nếu có dữ liệu.</summary>
        public string EmptyText => !Services.IsEmpty ? null
            : _services.Count > 0 ? "Không có service nào ở trạng thái này."
            : IsLoading ? "Đang tải..." : "Chưa có dữ liệu.";

        private async Task ReloadAllAsync()
        {
            IsLoading = true;
            Error = null;
            foreach (var s in _services) s.IsLoading = true;
            try
            {
                var data = await Task.Run(() => GiamSatVnlisHangNgay.LayTatCa());
                // Nếu một tỉnh có nhiều bản ghi thì lấy bản ghi mới nhất
                var items = data.GroupBy(x => x.Key).Select(g => g.OrderByDescending(x => x.CreatedAt).First()).ToList();

                foreach (var gone in _services.Where(s => items.All(x => x.Key != s.Key)).ToList())
                    _services.Remove(gone);
                foreach (var item in items)
                {
                    var existing = _services.FirstOrDefault(s => s.Key == item.Key);
                    if (existing == null) _services.Add(new GiamSatServiceViewModel(item, _nguong, ReloadOne));
                    else existing.Update(item);
                }
                _loadedAt = DateTime.Now;
            }
            catch (Exception ex)
            {
                Error = "Không tải được danh sách service: " + ex.Message;
            }
            finally
            {
                foreach (var s in _services) s.IsLoading = false;
                IsLoading = false;
                RefreshView();
                RestartTimer();
            }
        }

        private async void ReloadOne(GiamSatServiceViewModel service)
        {
            service.IsLoading = true;
            Error = null;
            try
            {
                var item = await Task.Run(() => GiamSatVnlisHangNgay.LayTheoKey(service.Key));
                if (item == null) Error = $"Không tìm thấy dữ liệu của {service.Key}.";
                else service.Update(item);
            }
            catch (Exception ex)
            {
                Error = $"Không tải được {service.Key}: {ex.Message}";
            }
            finally
            {
                service.IsLoading = false;
                RefreshView();
            }
        }

        private void ApplyFilter(TrangThaiService? status)
        {
            _filter = status;
            foreach (var f in Filters)
                f.IsSelected = f.TrangThai == status;
            RefreshView();
        }

        /// <summary>Lọc, sắp xếp lại và đếm lại sau khi số liệu đổi.</summary>
        private void RefreshView()
        {
            foreach (var f in Filters)
                f.Count = _services.Count(s => f.TrangThai == null || s.TrangThai == f.TrangThai);
            Services.Refresh();

            if (_selected == null || !_services.Contains(_selected))
                _selected = Services.Cast<GiamSatServiceViewModel>().FirstOrDefault() ?? _services.FirstOrDefault();
            OnPropertyChanged(nameof(Selected));
            OnPropertyChanged(nameof(EmptyText));
        }
    }

    /// <summary>Một lựa chọn tự tải lại; Minutes: 0 là tắt, null là tự nhập.</summary>
    public sealed class ChuKyTaiLai
    {
        public ChuKyTaiLai(string label, int? minutes)
        {
            Label = label;
            Minutes = minutes;
        }

        public string Label { get; }
        public int? Minutes { get; }
    }

    /// <summary>Một nút lọc theo trạng thái, kèm số lượng.</summary>
    public class BoLocTrangThai : ObservableObject
    {
        private readonly Action<TrangThaiService?> _apply;
        private bool _isSelected;
        private int _count;

        public BoLocTrangThai(string label, TrangThaiService? trangThai, Action<TrangThaiService?> apply, bool isSelected = false)
        {
            Label = label;
            TrangThai = trangThai;
            _apply = apply;
            _isSelected = isSelected;
        }

        public string Label { get; }

        /// <summary>null: tất cả.</summary>
        public TrangThaiService? TrangThai { get; }

        public int Count
        {
            get => _count;
            set => SetProperty(ref _count, value);
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (SetProperty(ref _isSelected, value) && value) _apply(TrangThai);
            }
        }
    }
}
