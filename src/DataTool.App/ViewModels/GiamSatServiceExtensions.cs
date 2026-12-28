using DataTool.App.Models;

namespace DataTool.App.ViewModels
{
    /// <summary>Các tổng tính từ một bản ghi giám sát, dùng chung cho bảng và biểu đồ.</summary>
    internal static class GiamSatServiceExtensions
    {
        public static int TongChoDongBo(this GiamSatService data) =>
            (data.ChoDongBoChangelogs ?? 0) + (data.ChoDongBoThdk ?? 0) + (data.ChoDongBoTheoYeuCau ?? 0);

        public static int TongChoXoa(this GiamSatService data) =>
            (data.ChoXoaThdk ?? 0) + (data.ChoXoaTheoYeuCau ?? 0);
    }
}
