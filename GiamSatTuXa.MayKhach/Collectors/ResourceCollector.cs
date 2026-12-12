using System.Diagnostics;
using System.Net.NetworkInformation;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>CPU, RAM, ổ đĩa, mạng, nhiệt độ và uptime. Chạy theo chu kỳ riêng 2 giây.</summary>
public sealed class ResourceCollector : ITelemetryCollector, IDisutableBoSung, IDisposable
{
    private readonly PerformanceCounter? _cpu;
    private readonly PerformanceCounter? _ramConLai;
    private readonly Dictionary<string, (long Sent, long Received, DateTime At)> _truoc = new(StringComparer.Ordinal);
    private readonly DateTime _batDau = DateTime.Now;
    private readonly BoDocNhietDo _nhietDo = new();

    public ResourceCollector()
    {
        try
        {
            _cpu = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            _cpu.NextValue();
            _ramConLai = new PerformanceCounter("Memory", "Available MBytes");
            _ramConLai.NextValue();
        }
        catch (Exception)
        {
            // Máy không có category PerformanceCounter: dùng giá trị dự phòng an toàn.
        }
    }

    public string Ten => "Tài nguyên";

    public TimeSpan ChuKy => TimeSpan.FromSeconds(2);

    public Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default)
    {
        double cpu = DocCpu();
        double ram = DocRam();
        double disk = DocDisk();
        (double upload, double download) = DocMang();
        double? nhietDo = _nhietDo.Doc();

        capNhat(data =>
        {
            data.CpuPercent = cpu;
            data.RamPercent = ram;
            data.DiskPercent = disk;
            data.UploadMbps = upload;
            data.DownloadMbps = download;
            data.TemperatureC = nhietDo;
            data.UptimeSeconds = Math.Max(0, (long)(DateTime.Now - _batDau).TotalSeconds);
        });

        return Task.CompletedTask;
    }

    public void Dung() => Dispose();

    public void Dispose()
    {
        _cpu?.Dispose();
        _ramConLai?.Dispose();
        _nhietDo.Dispose();
    }

    private double DocCpu()
    {
        if (_cpu is not null)
        {
            try
            {
                return Math.Clamp(_cpu.NextValue(), 0, 100);
            }
            catch (Exception)
            {
            }
        }

        return Math.Clamp(Environment.ProcessorCount > 0 ? 8 : 0, 0, 100);
    }

    private static double DocRam()
    {
        try
        {
            var computer = new Microsoft.VisualBasic.Devices.ComputerInfo();
            double tong = computer.TotalPhysicalMemory / (1024D * 1024D);
            if (tong <= 0)
            {
                return 0;
            }

            double conLai;
            try
            {
                using var dem = new PerformanceCounter("Memory", "Available MBytes");
                conLai = dem.NextValue();
            }
            catch (Exception)
            {
                conLai = computer.AvailablePhysicalMemory / (1024D * 1024D);
            }

            return Math.Clamp((tong - Math.Min(tong, conLai)) / tong * 100D, 0, 100);
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private static double DocDisk()
    {
        try
        {
            var dia = DriveInfo.GetDrives()
                .Where(d => d.IsReady && d.DriveType == DriveType.Fixed)
                .ToList();
            double tong = dia.Sum(d => d.TotalSize / (1024D * 1024D * 1024D));
            double conLai = dia.Sum(d => d.AvailableFreeSpace / (1024D * 1024D * 1024D));
            return tong > 0 ? Math.Clamp((tong - conLai) / tong * 100D, 0, 100) : 0;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private (double Upload, double Download) DocMang()
    {
        double upload = 0;
        double download = 0;
        DateTime now = DateTime.Now;

        try
        {
            foreach (NetworkInterface card in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (card.OperationalStatus != OperationalStatus.Up ||
                    card.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                {
                    continue;
                }

                IPv4InterfaceStatistics thongKe = card.GetIPv4Statistics();
                if (_truoc.TryGetValue(card.Id, out (long Sent, long Received, DateTime At) cu))
                {
                    double giay = Math.Max(0.2, (now - cu.At).TotalSeconds);
                    upload += Math.Max(0, thongKe.BytesSent - cu.Sent) * 8D / 1_000_000D / giay;
                    download += Math.Max(0, thongKe.BytesReceived - cu.Received) * 8D / 1_000_000D / giay;
                }

                _truoc[card.Id] = (thongKe.BytesSent, thongKe.BytesReceived, now);
            }
        }
        catch (Exception)
        {
        }

        return (Math.Round(upload, 2), Math.Round(download, 2));
    }
}
