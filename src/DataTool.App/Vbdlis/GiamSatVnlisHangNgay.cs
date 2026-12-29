using System;
using System.Collections.Generic;
using System.Linq;
using DataTool.App.Models;
using DataTool.App.Services;
using DataTool.App.Vbdlis.Helper;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Builders;

namespace DataTool.App.Vbdlis
{
    /// <summary>
    /// Nguồn dữ liệu cho màn hình "Giám sát đồng bộ vnlis hằng ngày".
    /// Đọc từ collection monitor_vnlis_hangngay. Các hàm Lay... được gọi ở luồng nền nên viết đồng bộ; có lỗi thì ném exception, màn hình sẽ hiện thông báo.
    /// </summary>
    public static class GiamSatVnlisHangNgay
    {
        static MongoCollection<BsonDocument> __coll = App.DataHandler.MongoHandler._dbLog
            .GetCollection("monitor_vnlis_hangngay");
        /// <summary>Quá thời gian này không có tín hiệu (createdAt) thì coi là đã dừng.</summary>
        public static readonly TimeSpan NguongDung = TimeSpan.FromMinutes(5);

        /// <summary>Tổng chờ đồng bộ hoặc tổng chờ xoá vượt số hồ sơ này thì coi là nghẽn.</summary>
        public const int NguongNghen = 500;

        /// <summary>true: hiện nhãn "Dữ liệu giả lập" cạnh tiêu đề.</summary>
        public static bool LaDuLieuGiaLap => false;

        /// <summary>Lấy tất cả service (khi mở màn hình và khi bấm "Tải lại tất cả").</summary>
        public static IReadOnlyList<GiamSatService> LayTatCa()
        {
            var data = __coll.FindAll();
            return data.Select(d => d.To<GiamSatService>()).ToList();
        }

        /// <summary>Lấy lại một service theo key (nút tải lại của từng service); null nếu không có.</summary>
        public static GiamSatService LayTheoKey(string key)
        {
            var data = __coll.Find(Query.EQ("key", key));
            return data.Select(d => d.To<GiamSatService>()).OrderByDescending(x => x.CreatedAt).FirstOrDefault();
        }

        /// <summary>
        /// Lịch sử của một service cho khối "Biểu đồ (chờ đồng bộ + chờ xoá)", gọi khi chọn service và mỗi lần tải lại.
        /// Trả về các bản ghi có createdAt từ <paramref name="tu"/> (giờ máy, cách đây 24 giờ) trở đi, thứ tự nào cũng được.
        /// Mỗi bản ghi cần createdAt, 3 field choDongBo... và 2 field choXoa...; chưa có dữ liệu thì trả về danh sách rỗng.
        /// </summary>
        public static IReadOnlyList<GiamSatService> LayLichSu(string key, DateTime tu)
        {
            var data = __coll.Find(Query.And(Query.EQ("key", key), Query.GTE("createdAt", tu)));
            return data.Select(d => d.To<GiamSatService>()).ToList();
        }
    }
}
