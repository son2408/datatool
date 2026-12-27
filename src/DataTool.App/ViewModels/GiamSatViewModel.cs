using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataTool.App.Models;
using DataTool.App.Vbdlis;

namespace DataTool.App.ViewModels
{
    /// <summary>Màn hình giám sát các service vnlis-hangngay của từng tỉnh.</summary>
    public class GiamSatViewModel : ObservableObject
    {
        private readonly ObservableCollection<GiamSatServiceViewModel> _services = new ObservableCollection<GiamSatServiceViewModel>();
        private GiamSatServiceViewModel _selected;
        private TrangThaiService? _filter;
        private bool _isLoading;
        private string _error;

        public GiamSatViewModel(string group, string title)
        {
            Group = group;
            Title = title;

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
            ReloadAllCommand.Execute(null);
        }

        public string Group { get; }
        public string Title { get; }
        public bool IsSample => GiamSatVnlisHangNgay.LaDuLieuGiaLap;

        public string RuleText =>
            $"Đã dừng: không có tín hiệu quá {GiamSatVnlisHangNgay.NguongDung.TotalMinutes:0} phút. " +
            $"Nghẽn: còn mục chờ nhưng quá {GiamSatVnlisHangNgay.NguongNghen.TotalMinutes:0} phút chưa đồng bộ được.";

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
                var items = await Task.Run(() => GiamSatVnlisHangNgay.LayTatCa());

                foreach (var gone in _services.Where(s => items.All(x => x.Key != s.Key)).ToList())
                    _services.Remove(gone);
                foreach (var item in items)
                {
                    var existing = _services.FirstOrDefault(s => s.Key == item.Key);
                    if (existing == null) _services.Add(new GiamSatServiceViewModel(item, ReloadOne));
                    else existing.Update(item);
                }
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
