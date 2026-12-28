using System;
using DataTool.App.Vbdlis.Helper;
using MongoDB.Bson.Serialization.Attributes;

namespace DataTool.App.Models
{
    /// <summary>Trạng thái hiển thị của một service, xếp theo mức cần chú ý.</summary>
    public enum TrangThaiService
    {
        DaDung,
        /// <summary>Hiện trên màn hình là "Cảnh báo".</summary>
        Nghen,
        BinhThuong
    }

    /// <summary>Một bản ghi trong collection monitor_vnlis_hangngay (mỗi tỉnh một bản ghi).</summary>
    [BsonIgnoreExtraElements]
    public class GiamSatService
    {

        /// <summary>Mã tỉnh, ví dụ "HCM".</summary>
        [BsonElement("key")]
        public string Key { get; set; }

        /// <summary>Lần cuối service ghi bản ghi, cho biết service vẫn chạy; null nếu chưa có.</summary>
        [BsonElement("createdAt")]
        [BsonSerializer(typeof(ThoiGianSerializer))]
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lần cuối đồng bộ lên vnlis; null nếu chưa có.</summary>
        [BsonElement("thoiGianDongBoGanNhat")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ThoiGianDongBoGanNhat { get; set; }

        /// <summary>Thời gian của hồ sơ được đồng bộ gần nhất; null nếu chưa có.</summary>
        [BsonElement("thoiGianHoSoGanNhat")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ThoiGianHoSoGanNhat { get; set; }

        /// <summary>Thời gian của hồ sơ chờ đồng bộ lâu nhất; null nếu không còn hồ sơ chờ.</summary>
        [BsonElement("thoiGianChoDongBoDauTien")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ThoiGianChoDongBoDauTien { get; set; }

        [BsonElement("choDongBoChangelogs")]
        public int? ChoDongBoChangelogs { get; set; }

        [BsonElement("choDongBoThdk")]
        public int? ChoDongBoThdk { get; set; }

        [BsonElement("choDongBoTheoYeuCau")]
        public int? ChoDongBoTheoYeuCau { get; set; }

        [BsonElement("choXoaThdk")]
        public int? ChoXoaThdk { get; set; }

        [BsonElement("choXoaTheoYeuCau")]
        public int? ChoXoaTheoYeuCau { get; set; }

        [BsonElement("cpuCore")]
        public int CpuCore { get; set; }

        [BsonElement("cpuUsagePercent")]
        public double CpuUsagePercent { get; set; }

        [BsonElement("cpuProcessPercent")]
        public double CpuProcessPercent { get; set; }

        [BsonElement("totalRam")]
        public double TotalRam { get; set; }

        [BsonElement("ramUsagePercent")]
        public double RamUsagePercent { get; set; }

        [BsonElement("ramProcessGB")]
        public double RamProcessGB { get; set; }

        [BsonElement("ramProcessPercent")]
        public double RamProcessPercent { get; set; }
    }
}