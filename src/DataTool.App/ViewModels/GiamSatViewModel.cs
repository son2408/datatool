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
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private CauHinhGiamSat _config;
        private DateTime? _loadedAt;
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
            var defaults = new CauHinhGiamSat
            {
                PhutDung = (int)GiamSatVnlisHangNgay.NguongDung.TotalMinutes,
                HoSoNghen = GiamSatVnlisHangNgay.NguongNghen,
                PhutTaiLai = DefaultInterval
            };
            _config = new CauHinhGiamSat
            {
                PhutDung = settings.GiamSatPhutDung ?? defaults.PhutDung,
                HoSoNghen = settings.GiamSatHoSoNghen ?? defaults.HoSoNghen,
                PhutTaiLai = settings.GiamSatPhutTaiLai ?? defaults.PhutTaiLai
            };
            CauHinh = new CauHinhGiamSatViewModel(() => _config, defaults, SaveConfig);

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
            $"Đã dừng: không có tín hiệu quá {_config.PhutDung} phút. " +
            $"Nghẽn: tổng chờ đồng bộ hoặc tổng chờ xoá vượt {GiamSatServiceViewModel.Number(_config.HoSoNghen)} hồ sơ.";

        public CauHinhGiamSatViewModel CauHinh { get; }

        /// <summary>Lần tải gần nhất và chu kỳ tự tải lại đang dùng.</summary>
        public string ScheduleText
        {
            get
            {
                string loaded = _loadedAt == null ? string.Empty : $"Đã tải lúc {_loadedAt:HH:mm:ss}  ·  ";
                return loaded + (_config.PhutTaiLai > 0 ? $"Tự tải lại mỗi {_config.PhutTaiLai} phút" : "Không tự tải lại");
            }
        }

        private bool SaveConfig(CauHinhGiamSat config)
        {
            try
            {
                _settingsStore.Update(s =>
                {
                    s.GiamSatPhutDung = config.PhutDung;
                    s.GiamSatHoSoNghen = config.HoSoNghen;
                    s.GiamSatPhutTaiLai = config.PhutTaiLai;
                });
            }
            catch (Exception ex)
            {
                Error = "Không lưu được cấu hình: " + ex.Message;
                return false;
            }

            Error = null;
            _config = config;
            foreach (var s in _services) s.ApplyConfig(config);
            OnPropertyChanged(nameof(RuleText));
            RefreshView();
            RestartTimer();
            return true;
        }

        /// <summary>Đếm lại từ đầu, gọi khi đổi cấu hình và sau mỗi lần tải tất cả.</summary>
        private void RestartTimer()
        {
            _timer.Stop();
            if (_config.PhutTaiLai > 0)
            {
                _timer.Interval = TimeSpan.FromMinutes(_config.PhutTaiLai);
                _timer.Start();
            }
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
                    if (existing == null) _services.Add(new GiamSatServiceViewModel(item, _config, ReloadOne));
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
