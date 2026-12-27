using System;
using System.Globalization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace DataTool.App.Vbdlis.Helper
{
    /// <summary>
    /// Đọc thời gian lưu trong MongoDB dạng Date hoặc dạng chuỗi, trả về giờ máy.
    /// Chuỗi không hiểu được thì trả về null, không làm hỏng cả danh sách.
    /// </summary>
    public class ThoiGianSerializer : SerializerBase<DateTime?>
    {
        public override DateTime? Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
        {
            var reader = context.Reader;
            switch (reader.GetCurrentBsonType())
            {
                case BsonType.DateTime:
                    return new BsonDateTime(reader.ReadDateTime()).ToLocalTime();
                case BsonType.String:
                    return Parse(reader.ReadString());
                default:
                    reader.SkipValue();
                    return null;
            }
        }

        public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, DateTime? value)
        {
            if (value == null) context.Writer.WriteNull();
            else context.Writer.WriteDateTime(new BsonDateTime(value.Value).MillisecondsSinceEpoch);
        }

        // Chuỗi có múi giờ (Z, +07:00) được đổi sang giờ máy; dạng 27/12/2026 hiểu theo ngày/tháng của Việt Nam
        private static DateTime? Parse(string text)
        {
            if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("vi-VN"), DateTimeStyles.AssumeLocal, out var time))
                return time;
            return null;
        }
    }
}
