using System;
using System.Globalization;

namespace DataTool.App.Helpers
{
    /// <summary>Định dạng số và thời gian theo kiểu Việt Nam để hiện lên màn hình.</summary>
    internal static class DinhDang
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>1846 → "1.846"; null → "—".</summary>
        public static string So(int? value) => value?.ToString("N0", Vi) ?? "—";

        /// <summary>Số lẻ, tối đa 2 chữ số sau dấu phẩy.</summary>
        public static string SoLe(double value) => value.ToString("0.##", Vi);

        public static string PhanTram(double value) => SoLe(value) + "%";

        public static string NgayGio(DateTime? time) =>
            time?.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture) ?? "Chưa có dữ liệu";

        /// <summary>Ngày giờ không có giây, dùng trong bảng; null → để trống.</summary>
        public static string NgayGioNgan(DateTime? time) =>
            time?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "";

        /// <summary>"42 giây", "47 phút", "3 giờ 12 phút", "2 ngày"; null → "—".</summary>
        public static string KhoangThoiGian(TimeSpan? value)
        {
            if (!(value is TimeSpan t)) return "—";
            if (t.TotalMinutes < 1) return $"{(int)t.TotalSeconds} giây";
            if (t.TotalHours < 1) return $"{(int)t.TotalMinutes} phút";
            if (t.TotalDays < 1) return t.Minutes == 0 ? $"{t.Hours} giờ" : $"{t.Hours} giờ {t.Minutes} phút";
            return $"{(int)t.TotalDays} ngày";
        }
    }
}
