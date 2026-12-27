using System;

namespace DataTool.App.Models
{
    /// <summary>Trạng thái hiển thị của một service, xếp theo mức cần chú ý.</summary>
    public enum TrangThaiService
    {
        DaDung,
        Nghen,
        BinhThuong
    }

    /// <summary>Một bản ghi trong collection monitor_vnlis_hangngay (mỗi tỉnh một bản ghi).</summary>
    public class GiamSatService
    {
        /// <summary>key: mã tỉnh, ví dụ "HCM".</summary>
        public string Key { get; set; }

        /// <summary>thoiGianService: lần cuối service báo còn chạy; null nếu chưa có.</summary>
        public DateTime? ThoiGianService { get; set; }

        /// <summary>thoiGianDongBoHoSoGanNhat: lần cuối đồng bộ hồ sơ thành công; null nếu chưa có.</summary>
        public DateTime? ThoiGianDongBoHoSoGanNhat { get; set; }

        public int? ChoDongBoChangelogs { get; set; }
        public int? ChoDongBoThdk { get; set; }
        public int? ChoDongBoTheoYeuCau { get; set; }
        public int? ChoXoaThdk { get; set; }
        public int? ChoXoaTheoYeuCau { get; set; }

        public int CpuCore { get; set; }
        public double CpuUsagePercent { get; set; }
        public double CpuProcessPercent { get; set; }
        public double TotalRam { get; set; }
        public double RamUsagePercent { get; set; }
        public double RamProcessGB { get; set; }
        public double RamProcessPercent { get; set; }
    }
}
