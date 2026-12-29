using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataTool.App.Helpers;
using DataTool.App.Models;
using DataTool.UI.Controls;

namespace DataTool.App.ViewModels
{
    /// <summary>Một service trên màn hình giám sát: trạng thái, hàng chờ, tài nguyên.</summary>
    public class GiamSatServiceViewModel : ObservableObject
    {
        /// <summary>Thang tối thiểu của thanh hàng chờ, để vài hồ sơ chờ không hiện thành thanh đầy.</summary>
        private const int MinQueueScale = 100;

        private readonly MocThoiGian _dongBo = new MocThoiGian("Thời gian đồng bộ gần nhất", "thoiGianDongBoGanNhat");
        private readonly MocThoiGian _hoSo = new MocThoiGian("Thời gian hồ sơ đồng bộ gần nhất", "thoiGianHoSoGanNhat");
        private readonly HangCho _dongBoChangelogs = new HangCho("Changelogs", "choDongBoChangelogs");
        private readonly HangCho _dongBoThdk = new HangCho("THDK", "choDongBoThdk");
        private readonly HangCho _dongBoTheoYeuCau = new HangCho("Theo yêu cầu", "choDongBoTheoYeuCau");
        private readonly HangCho _xoaThdk = new HangCho("THDK", "choXoaThdk");
        private readonly HangCho _xoaTheoYeuCau = new HangCho("Theo yêu cầu", "choXoaTheoYeuCau");
        private readonly TaiNguyen _cpu = new TaiNguyen();
        private readonly TaiNguyen _ram = new TaiNguyen();

        private CauHinhGiamSat _config;
        private GiamSatService _data;
        private DateTime _loadedAt;
        private bool _isLoading;

        public GiamSatServiceViewModel(GiamSatService data, CauHinhGiamSat config, Action<GiamSatServiceViewModel> reload)
        {
            _config = config;
            Key = data.Key;
            ReloadCommand = new RelayCommand(() => reload(this), () => !IsLoading);

            ThoiGian = new[] { _dongBo, _hoSo };
            ChoDongBo = new[] { _dongBoChangelogs, _dongBoThdk, _dongBoTheoYeuCau };
            ChoXoa = new[] { _xoaThdk, _xoaTheoYeuCau };
            TaiNguyen = new[] { _cpu, _ram };
            LichSu = new LichSuHoSoCho(Key);
            LichSu.ApplyConfig(config);

            Update(data);
        }

        public string Key { get; }
        public RelayCommand ReloadCommand { get; }

        public IReadOnlyList<MocThoiGian> ThoiGian { get; }
        public IReadOnlyList<HangCho> ChoDongBo { get; }
        public IReadOnlyList<HangCho> ChoXoa { get; }
        public IReadOnlyList<TaiNguyen> TaiNguyen { get; }

        /// <summary>Biểu đồ tổng hồ sơ chờ, chỉ tải khi service được chọn.</summary>
        public LichSuHoSoCho LichSu { get; }

        /// <summary>Đang tải lại riêng service này.</summary>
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
        public string LyDo { get; private set; }

        public string TrangThaiText => TrangThai.ToText();
        public StatusKind Status => TrangThai.ToStatus();

        public int TongChoDongBo => _data.TongChoDongBo();
        public int TongChoXoa => _data.TongChoXoa();
        public int TongCho => _data.TongCho();
        public string TongChoText => DinhDang.So(TongCho);
        public string TongChoDongBoText => DinhDang.So(TongChoDongBo);
        public string TongChoXoaText => DinhDang.So(TongChoXoa);

        /// <summary>Thời gian của hồ sơ chờ đồng bộ lâu nhất (cột "Chờ từ").</summary>
        public string ChoTuText => DinhDang.NgayGioNgan(_data.ThoiGianChoDongBoDauTien.ToGioMay());

        /// <summary>Thời gian dịch vụ (createdAt), hiện dưới tên service.</summary>
        public string CapNhatText => _data.CreatedAt == null
            ? "Chưa có thời gian dịch vụ"
            : $"Cập nhật lúc {DinhDang.NgayGio(_data.CreatedAt.ToGioMay())}";

        public string DongBoCuoiText => DinhDang.KhoangThoiGian(Elapsed(_data.ThoiGianDongBoGanNhat));
        public string DongBoCuoiLuc => DinhDang.NgayGio(_data.ThoiGianDongBoGanNhat.ToGioMay());

        /// <summary>Nhận số liệu mới; trạng thái tính theo thời điểm tải.</summary>
        public void Update(GiamSatService data)
        {
            _data = data;
            _loadedAt = DateTime.Now;

            UpdateTimes();
            UpdateQueues();
            UpdateResources();
            Evaluate();
        }

        /// <summary>Tính lại trạng thái theo cấu hình mới, không tải lại số liệu.</summary>
        public void ApplyConfig(CauHinhGiamSat config)
        {
            _config = config;
            LichSu.ApplyConfig(config);
            Evaluate();
        }

        private void UpdateTimes()
        {
            _dongBo.Update(_data.ThoiGianDongBoGanNhat.ToGioMay());
            _hoSo.Update(_data.ThoiGianHoSoGanNhat.ToGioMay());
        }

        private void UpdateQueues()
        {
            // Mọi hàng chờ dùng chung một thang để so được với nhau
            int max = new[]
            {
                MinQueueScale, _data.ChoDongBoChangelogs, _data.ChoDongBoThdk, _data.ChoDongBoTheoYeuCau,
                _data.ChoXoaThdk, _data.ChoXoaTheoYeuCau
            }.Max(v => v ?? 0);

            _dongBoChangelogs.Update(_data.ChoDongBoChangelogs, max);
            _dongBoThdk.Update(_data.ChoDongBoThdk, max);
            _dongBoTheoYeuCau.Update(_data.ChoDongBoTheoYeuCau, max);
            _xoaThdk.Update(_data.ChoXoaThdk, max);
            _xoaTheoYeuCau.Update(_data.ChoXoaTheoYeuCau, max);
        }

        private void UpdateResources()
        {
            _cpu.Update($"CPU {_data.CpuCore} core", _data.CpuUsagePercent, DinhDang.PhanTram(_data.CpuProcessPercent));
            _ram.Update($"RAM {DinhDang.SoLe(_data.TotalRam)} GB", _data.RamUsagePercent,
                $"{DinhDang.SoLe(_data.RamProcessGB)} GB ({DinhDang.PhanTram(_data.RamProcessPercent)})");
        }

        /// <summary>Xác định trạng thái và lý do, rồi báo giao diện đọc lại các giá trị của service.</summary>
        private void Evaluate()
        {
            string waiting = $"Còn {DinhDang.So(TongCho)} hồ sơ đang chờ.";
            var signal = Elapsed(_data.CreatedAt);

            if (signal == null || signal > TimeSpan.FromMinutes(_config.PhutDung))
            {
                TrangThai = TrangThaiService.DaDung;
                LyDo = (signal == null ? "Chưa nhận được tín hiệu nào từ service. " : $"Mất tín hiệu {DinhDang.KhoangThoiGian(signal)}. ") + waiting;
            }
            else if (TongChoDongBo > _config.HoSoNghen || TongChoXoa > _config.HoSoNghen)
            {
                TrangThai = TrangThaiService.Nghen;
                var over = new List<string>();
                if (TongChoDongBo > _config.HoSoNghen) over.Add($"{TongChoDongBoText} hồ sơ chờ đồng bộ");
                if (TongChoXoa > _config.HoSoNghen) over.Add($"{TongChoXoaText} hồ sơ chờ xoá");
                LyDo = $"Có {string.Join(" và ", over)}.";
            }
            else
            {
                TrangThai = TrangThaiService.BinhThuong;
                LyDo = TongCho == 0 ? "Service đang chạy, không còn hồ sơ nào chờ." : "Service đang chạy. " + waiting;
            }

            OnPropertyChanged(string.Empty);
        }

        private TimeSpan? Elapsed(DateTime? time)
        {
            var elapsed = _loadedAt - time.ToGioMay();
            return elapsed < TimeSpan.Zero ? TimeSpan.Zero : elapsed; // đồng hồ hai máy lệch nhau
        }
    }
}
