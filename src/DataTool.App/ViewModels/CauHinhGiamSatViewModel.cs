using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataTool.App.Models;

namespace DataTool.App.ViewModels
{
    /// <summary>Khung cấu hình của màn hình giám sát: ngưỡng dừng, ngưỡng nghẽn, thời gian tự tải lại (phút).</summary>
    public class CauHinhGiamSatViewModel : ObservableObject
    {
        private const int MaxMinutes = 1440;

        private bool _isOpen;
        private string _dung;
        private string _nghen;
        private string _taiLai;

        /// <param name="current">Cấu hình đang lưu, để điền sẵn khi mở.</param>
        /// <param name="defaults">Cấu hình mặc định.</param>
        /// <param name="save">Lưu và áp dụng; trả về false nếu không lưu được.</param>
        public CauHinhGiamSatViewModel(Func<CauHinhGiamSat> current, CauHinhGiamSat defaults, Func<CauHinhGiamSat, bool> save)
        {
            ToggleCommand = new RelayCommand(() =>
            {
                if (!IsOpen) Fill(current());
                IsOpen = !IsOpen;
            });
            CloseCommand = new RelayCommand(() => IsOpen = false);
            DefaultCommand = new RelayCommand(() => Fill(defaults));
            SaveCommand = new RelayCommand(() => { if (save(Read())) IsOpen = false; }, () => Error == null);
        }

        public RelayCommand ToggleCommand { get; }
        public RelayCommand CloseCommand { get; }
        public RelayCommand DefaultCommand { get; }
        public RelayCommand SaveCommand { get; }

        public bool IsOpen
        {
            get => _isOpen;
            private set => SetProperty(ref _isOpen, value);
        }

        public string Dung
        {
            get => _dung;
            set
            {
                if (SetProperty(ref _dung, value)) Validate();
            }
        }

        public string Nghen
        {
            get => _nghen;
            set
            {
                if (SetProperty(ref _nghen, value)) Validate();
            }
        }

        public string TaiLai
        {
            get => _taiLai;
            set
            {
                if (SetProperty(ref _taiLai, value)) Validate();
            }
        }

        public string Error =>
            Parse(Dung, 1) == null || Parse(Nghen, 1) == null ? $"Ngưỡng phải là số phút từ 1 đến {MaxMinutes}."
            : Parse(TaiLai, 0) == null ? $"Thời gian tải lại phải là số phút từ 0 đến {MaxMinutes}."
            : null;

        private static int? Parse(string text, int min) =>
            int.TryParse(text?.Trim(), out int n) && n >= min && n <= MaxMinutes ? n : (int?)null;

        private CauHinhGiamSat Read() => new CauHinhGiamSat
        {
            PhutDung = Parse(Dung, 1).Value,
            PhutNghen = Parse(Nghen, 1).Value,
            PhutTaiLai = Parse(TaiLai, 0).Value
        };

        private void Fill(CauHinhGiamSat values)
        {
            Dung = values.PhutDung.ToString();
            Nghen = values.PhutNghen.ToString();
            TaiLai = values.PhutTaiLai.ToString();
        }

        private void Validate()
        {
            OnPropertyChanged(nameof(Error));
            SaveCommand.NotifyCanExecuteChanged();
        }
    }
}
