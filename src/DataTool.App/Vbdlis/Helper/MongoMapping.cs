using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using System;

namespace DataTool.App.Vbdlis.Helper
{
    public static class MongoMapping
    {
        public static void Register()
        {
            var gioMay = new DateTimeSerializer(DateTimeKind.Local);
            var pack = new ConventionPack
            {
                new CamelCaseElementNameConvention(),   // CpuCore -> cpuCore
                new IgnoreExtraElementsConvention(true) // bỏ qua _id, trường thừa
            };
            pack.AddMemberMapConvention("GioMay", m =>
            {
                if (m.MemberType == typeof(DateTime)) m.SetSerializer(gioMay);
                if (m.MemberType == typeof(DateTime?)) m.SetSerializer(new NullableSerializer<DateTime>(gioMay));
            });

            // Áp dụng cho mọi class trong namespace Models
            ConventionRegistry.Register("DataTool", pack,
                t => t.Namespace == "DataTool.App.Models");
        }

        public static T To<T>(this BsonDocument doc) where T : class
            => doc == null ? null : BsonSerializer.Deserialize<T>(doc);
    }
}
