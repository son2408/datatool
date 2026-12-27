namespace DataTool.App.Models
{
    /// <summary>Cấu hình của màn hình giám sát, tính bằng phút.</summary>
    public class CauHinhGiamSat
    {
        /// <summary>createdAt cũ hơn mức này thì coi là đã dừng.</summary>
        public int PhutDung { get; set; }

        /// <summary>Còn mục chờ mà thoiGianDongBoGanNhat cũ hơn mức này thì coi là nghẽn.</summary>
        public int PhutNghen { get; set; }

        /// <summary>Chu kỳ tự tải lại tất cả; 0 là tắt.</summary>
        public int PhutTaiLai { get; set; }
    }
}
