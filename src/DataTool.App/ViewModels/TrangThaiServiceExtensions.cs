using DataTool.App.Models;
using DataTool.UI.Controls;

namespace DataTool.App.ViewModels
{
    /// <summary>Tên hiển thị và mức màu của từng trạng thái, dùng cho cả nút lọc, bảng và phần chi tiết.</summary>
    public static class TrangThaiServiceExtensions
    {
        public static string ToText(this TrangThaiService trangThai) =>
            trangThai == TrangThaiService.DaDung ? "Đã dừng"
            : trangThai == TrangThaiService.Nghen ? "Cảnh báo" : "Bình thường";

        public static StatusKind ToStatus(this TrangThaiService trangThai) =>
            trangThai == TrangThaiService.DaDung ? StatusKind.Danger
            : trangThai == TrangThaiService.Nghen ? StatusKind.Warning : StatusKind.Success;
    }
}
