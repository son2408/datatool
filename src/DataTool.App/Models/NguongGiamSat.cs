using System;

namespace DataTool.App.Models
{
    /// <summary>Hai ngưỡng quyết định trạng thái của service trên màn hình giám sát.</summary>
    public class NguongGiamSat
    {
        /// <summary>createdAt cũ hơn mức này thì coi là đã dừng.</summary>
        public TimeSpan Dung { get; set; }

        /// <summary>Còn mục chờ mà thoiGianDongBoGanNhat cũ hơn mức này thì coi là nghẽn.</summary>
        public TimeSpan Nghen { get; set; }
    }
}
