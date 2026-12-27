using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DataTool.App.ViewModels
{
    /// <summary>Khung cấu hình ngưỡng dừng và ngưỡng nghẽn (tính bằng phút).</summary>
    public class CauHinhNguongViewModel : ObservableObject
    {
        public const int MaxMinutes = 1440;

        private readonly Func<(int Dung, int Nghen)> _current;
        private bool _isOpen;
        private string _dung;
        private string _nghen;

        /// <param name="current">Ngưỡng đang dùng, để điền sẵn khi mở.</param>
        /// <param name="defaults">Ngưỡng mặc định.</param>
        /// <param name="save">Áp dụng và lưu; trả về false nếu không lưu được.</param>
        public CauHinhNguongViewModel(Func<(int Dung, int Nghen)> current, (int Dung, int Nghen) defaults, Func<int, int, bool> save)
        {
            _current = current;
            ToggleCommand = new RelayCommand(() =>
            {
                if (!IsOpen) Fill(_current());
                IsOpen = !IsOpen;
            });
            CloseCommand = new RelayCommand(() => IsOpen = false);
            DefaultCommand = new RelayCommand(() => Fill(defaults));
            SaveCommand = new RelayCommand(
                () =>
                {
                    if (save(ParseMinutes(Dung).Value, ParseMinutes(Nghen).Value)) IsOpen = false;
                },
                () => Error == null);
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

        public string Error => ParseMinutes(Dung) == null || ParseMinutes(Nghen) == null
            ? $"Nhập số phút từ 1 đến {MaxMinutes}" : null;

        /// <summary>Đọc số phút người dùng nhập; null nếu không hợp lệ.</summary>
        public static int? ParseMinutes(string text) =>
            int.TryParse(text?.Trim(), out int n) && n >= 1 && n <= MaxMinutes ? n : (int?)null;

        private void Fill((int Dung, int Nghen) values)
        {
            Dung = values.Dung.ToString();
            Nghen = values.Nghen.ToString();
        }

        private void Validate()
        {
            OnPropertyChanged(nameof(Error));
            SaveCommand.NotifyCanExecuteChanged();
        }
    }
}
