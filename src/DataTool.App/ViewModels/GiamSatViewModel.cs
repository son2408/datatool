using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataTool.App.Helpers;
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
        private readonly List<GiamSatServiceViewModel> _all = new List<GiamSatServiceViewModel>();
        private CauHinhGiamSat _config;
        private DateTime? _loadedAt;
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

            ReloadAllCommand = new AsyncRelayCommand(ReloadAllAsync, AsyncRelayCommandOptions.AllowConcurrentExecutions);
            _timer.Tick += (s, e) => ReloadAllCommand.Execute(null);
            ReloadAllCommand.Execute(null);
        }

        public string Group { get; }
        public string Title { get; }
        public bool IsSample => GiamSatVnlisHangNgay.LaDuLieuGiaLap;

        public string RuleText =>
            $"Đã dừng: không có tín hiệu quá {_config.PhutDung} phút. " +
            $"Nghẽn: tổng chờ đồng bộ hoặc tổng chờ xoá vượt {DinhDang.So(_config.HoSoNghen)} hồ sơ.";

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
            foreach (var s in _all) s.ApplyConfig(config);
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

        /// <summary>Các service đang hiện, đã lọc và sắp xếp.</summary>
        public ObservableCollection<GiamSatServiceViewModel> Services { get; } = new ObservableCollection<GiamSatServiceViewModel>();

        /// <summary>Luôn bấm được (để nút không nháy mờ khi tự tải lại); đang tải thì bỏ qua lần bấm.</summary>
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
        public string EmptyText => Services.Count > 0 ? null
            : _all.Count > 0 ? "Không có service nào ở trạng thái này."
            : IsLoading ? "Đang tải..." : "Chưa có dữ liệu.";

        private async Task ReloadAllAsync()
        {
            if (IsLoading) return;
            IsLoading = true;
            try
            {
                Merge(await Task.Run(() => GiamSatVnlisHangNgay.LayTatCa()));
                _loadedAt = DateTime.Now;
                Error = null;
            }
            catch (Exception ex)
            {
                Error = "Không tải được danh sách service: " + ex.Message;
            }
            finally
            {
                IsLoading = false;
                RefreshView();
                RestartTimer();
            }
        }

        /// <summary>Cập nhật các service đang có, thêm service mới, bỏ service không còn.</summary>
        private void Merge(IReadOnlyList<GiamSatService> data)
        {
            // Nếu một tỉnh có nhiều bản ghi thì lấy bản ghi mới nhất
            var latest = data.GroupBy(x => x.Key).Select(g => g.OrderByDescending(x => x.CreatedAt).First()).ToList();

            _all.RemoveAll(s => latest.All(x => x.Key != s.Key));
            foreach (var item in latest)
            {
                var existing = _all.Find(s => s.Key == item.Key);
                if (existing != null) existing.Update(item);
                else _all.Add(new GiamSatServiceViewModel(item, _config, ReloadOne));
            }
        }

        private async void ReloadOne(GiamSatServiceViewModel service)
        {
            service.IsLoading = true;
            try
            {
                var item = await Task.Run(() => GiamSatVnlisHangNgay.LayTheoKey(service.Key));
                if (item != null) service.Update(item);
                Error = item == null ? $"Không tìm thấy dữ liệu của {service.Key}." : null;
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

        /// <summary>Lọc, sắp xếp lại và đếm lại sau khi số liệu đổi; dòng không đổi chỗ thì giữ nguyên.</summary>
        private void RefreshView()
        {
            foreach (var f in Filters)
                f.Count = _all.Count(f.Matches);

            // Service có vấn đề lên đầu, trong cùng trạng thái thì nhiều hồ sơ chờ hơn lên trước
            Services.SyncTo(_all
                .Where(Filters.First(f => f.TrangThai == _filter).Matches)
                .OrderBy(s => s.TrangThai)
                .ThenByDescending(s => s.TongCho)
                .ThenBy(s => s.Key, StringComparer.Ordinal)
                .ToList());

            if (_selected == null || !_all.Contains(_selected))
                _selected = Services.FirstOrDefault() ?? _all.FirstOrDefault();
            OnPropertyChanged(nameof(Selected));
            OnPropertyChanged(nameof(EmptyText));
        }
    }
}
