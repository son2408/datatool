using System;

namespace DataTool.App.Helpers
{
    internal static class ThoiGianExtensions
    {
        /// <summary>MongoDB trả về giờ UTC, còn màn hình hiện giờ máy.</summary>
        public static DateTime? ToGioMay(this DateTime? time) =>
            time?.Kind == DateTimeKind.Utc ? time.Value.ToLocalTime() : time;
    }
}
