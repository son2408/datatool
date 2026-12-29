using System;
using CommunityToolkit.Mvvm.ComponentModel;
using DataTool.App.Models;
using DataTool.UI.Controls;

namespace DataTool.App.ViewModels
{
    /// <summary>Một nút lọc theo trạng thái, kèm số lượng.</summary>
    public class BoLocTrangThai : ObservableObject
    {
        private readonly Action<TrangThaiService?> _apply;
        private bool _isSelected;
        private int _count;

        public BoLocTrangThai(TrangThaiService? trangThai, Action<TrangThaiService?> apply, bool isSelected = false)
        {
            TrangThai = trangThai;
            _apply = apply;
            _isSelected = isSelected;
        }

        public string Label => TrangThai?.ToText() ?? "Tất cả";
        public StatusKind Status => TrangThai?.ToStatus() ?? StatusKind.Info;

        /// <summary>null: tất cả.</summary>
        public TrangThaiService? TrangThai { get; }

        public bool Matches(GiamSatServiceViewModel service) => TrangThai == null || service.TrangThai == TrangThai;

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
