using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using DataTool.App.Models;

namespace DataTool.App.Services
{
    /// <summary>Dữ liệu giả lập cho màn hình giám sát. Xoá file này khi đã có hàm backend thật.</summary>
    internal static class GiamSatGiaLap
    {
        private static readonly object Sync = new object();
        private static readonly Random Random = new Random();
        private static readonly List<GiamSatService> Items = Create();

        public static IReadOnlyList<GiamSatService> LayTatCa()
        {
            Thread.Sleep(600);
            lock (Sync)
                return Items.Select(Next).ToList();
        }

        public static GiamSatService LayTheoKey(string key)
        {
            Thread.Sleep(600);
            lock (Sync)
            {
                var item = Items.FirstOrDefault(x => x.Key == key);
                return item == null ? null : Next(item);
            }
        }

        private static List<GiamSatService> Create()
        {
            var now = DateTime.Now;
            return new List<GiamSatService>
            {
                Item("HCM", now.AddSeconds(-8), now.AddSeconds(-42), 1, 10, 5, 5, 0, 16, 3.35, 0.76, 32, 22.8, 0.43),
                Item("DLA", now.AddMinutes(-192), now.AddMinutes(-193), 214, 1846, 97, 63, 12, 16, 1.9, 0, 32, 18.4, 0),
                Item("GLA", now.AddSeconds(-12), now.AddSeconds(-65), 0, 3, 2, 0, 0, 16, 4.1, 0.82, 32, 25.6, 0.41),
                Item("BDU", now.AddSeconds(-6), now.AddMinutes(-47), 1032, 640, 58, 121, 7, 16, 91.6, 78.3, 32, 88.2, 11.7),
                Item("BGI", now.AddSeconds(-15), now.AddSeconds(-30), 2, 7, 0, 1, 0, 8, 6.2, 1.1, 16, 41.3, 0.39),
                Item("HPH", now.AddSeconds(-9), now.AddSeconds(-18), 96, 705, 31, 14, 3, 16, 38.4, 24.9, 32, 46.1, 1.82),
                Item("KHH", now.AddSeconds(-21), now.AddSeconds(-77), 0, 0, 1, 0, 0, 8, 2.8, 0.4, 16, 35.7, 0.36),
                // Bản ghi thiếu dữ liệu: chưa có thời gian, chưa có choXoa_theoyeucau
                Item("TTH", null, null, 4, 12, 6, 2, null, 8, 5.5, 0.9, 16, 39.2, 0.4),
                Item("VLO", now.AddSeconds(-14), now.AddSeconds(-51), 3, 9, 4, 0, 1, 8, 3.7, 0.6, 16, 33.9, 0.38),
                Item("YBA", now.AddSeconds(-5), now.AddSeconds(-24), 0, 6, 1, 0, 0, 8, 4.4, 0.7, 16, 37, 0.37)
            };
        }

        private static GiamSatService Item(string key, DateTime? service, DateTime? sync,
            int changelogs, int thdk, int yeuCau, int xoaThdk, int? xoaYeuCau,
            int core, double cpu, double cpuProcess, double ram, double ramUsage, double ramProcess) => new GiamSatService
        {
            Key = key,
            ThoiGianService = service,
            ThoiGianDongBoHoSoGanNhat = sync,
            ChoDongBoChangelogs = changelogs,
            ChoDongBoThdk = thdk,
            ChoDongBoTheoYeuCau = yeuCau,
            ChoXoaThdk = xoaThdk,
            ChoXoaTheoYeuCau = xoaYeuCau,
            CpuCore = core,
            CpuUsagePercent = cpu,
            CpuProcessPercent = cpuProcess,
            TotalRam = ram,
            RamUsagePercent = ramUsage,
            RamProcessGB = ramProcess,
            RamProcessPercent = ramProcess / ram * 100
        };

        /// <summary>Cho số liệu nhích một chút mỗi lần tải: DLA đã dừng, BDU bị nghẽn, TTH thiếu dữ liệu, còn lại chạy đều.</summary>
        private static GiamSatService Next(GiamSatService x)
        {
            var now = DateTime.Now;
            bool stopped = x.Key == "DLA", stuck = x.Key == "BDU";
            if (x.Key != "TTH")
            {
                if (!stopped) x.ThoiGianService = now.AddSeconds(-Random.Next(3, 18));
                if (!stopped && !stuck) x.ThoiGianDongBoHoSoGanNhat = now.AddSeconds(-Random.Next(18, 70));
                x.ChoDongBoChangelogs = Step(x.ChoDongBoChangelogs, stopped || stuck);
                x.ChoDongBoThdk = Step(x.ChoDongBoThdk, stopped || stuck);
                x.ChoDongBoTheoYeuCau = Step(x.ChoDongBoTheoYeuCau, stopped || stuck);
            }
            return Item(x.Key, x.ThoiGianService, x.ThoiGianDongBoHoSoGanNhat,
                x.ChoDongBoChangelogs ?? 0, x.ChoDongBoThdk ?? 0, x.ChoDongBoTheoYeuCau ?? 0, x.ChoXoaThdk ?? 0, x.ChoXoaTheoYeuCau,
                x.CpuCore, x.CpuUsagePercent, x.CpuProcessPercent, x.TotalRam, x.RamUsagePercent, x.RamProcessGB);
        }

        private static int Step(int? value, bool growing)
        {
            int v = value ?? 0;
            return growing ? v + Random.Next(0, 24) : Math.Max(0, v + Random.Next(-4, 4));
        }
    }
}
