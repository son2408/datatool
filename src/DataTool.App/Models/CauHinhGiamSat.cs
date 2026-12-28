namespace DataTool.App.Models
{
    /// <summary>Cấu hình của màn hình giám sát.</summary>
    public class CauHinhGiamSat
    {
        /// <summary>createdAt cũ hơn số phút này thì coi là đã dừng.</summary>
        public int PhutDung { get; set; }

        /// <summary>Tổng chờ đồng bộ hoặc tổng chờ xoá vượt số hồ sơ này thì coi là cảnh báo.</summary>
        public int HoSoNghen { get; set; }

        /// <summary>Số phút giữa hai lần tự tải lại tất cả; 0 là tắt.</summary>
        public int PhutTaiLai { get; set; }
    }
}
