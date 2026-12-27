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
    /// Đọc từ collection monitor_vnlis_hangngay. Hai hàm LayTatCa, LayTheoKey được gọi ở luồng nền nên viết đồng bộ; có lỗi thì ném exception, màn hình sẽ hiện thông báo.
    /// </summary>
    public static class GiamSatVnlisHangNgay
    {
        static MongoCollection<BsonDocument> __coll = App.DataHandler.MongoHandler._dbLog
            .GetCollection("monitor_vnlis_hangngay");
        /// <summary>Quá thời gian này không có tín hiệu (createdAt) thì coi là đã dừng.</summary>
        public static readonly TimeSpan NguongDung = TimeSpan.FromMinutes(5);

        /// <summary>Còn mục chờ mà quá thời gian này chưa đồng bộ được (thoiGianDongBoGanNhat) thì coi là nghẽn.</summary>
        public static readonly TimeSpan NguongNghen = TimeSpan.FromMinutes(15);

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
    }
}
