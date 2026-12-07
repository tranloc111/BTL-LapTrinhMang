using System.Diagnostics;
using System.Net.NetworkInformation;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>Tiến trình đang chạy và các card mạng. Chu kỳ 10 giây.</summary>
public sealed class ProcessNetworkCollector : ITelemetryCollector
{
    private readonly Dictionary<int, double> _cpuTruoc = new();

    public string Ten => "Tiến trình & mạng";

    public TimeSpan ChuKy => TimeSpan.FromSeconds(10);

    public Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default)
    {
        List<ProcessSample> tienTrinh = DocTienTrinh();
        List<NetworkCardSample> cards = DocCardMang();

        capNhat(data =>
        {
            data.Processes = tienTrinh;
            data.NetworkCards = cards;
        });

        return Task.CompletedTask;
    }

    private List<ProcessSample> DocTienTrinh()
    {
        var ketQua = new List<ProcessSample>();
        DateTime now = DateTime.Now;

        try
        {
            foreach (Process tienTrinh in Process.GetProcesses())
            {
                using (tienTrinh)
                {
                    try
                    {
                        double tong = tienTrinh.TotalProcessorTime.TotalSeconds;
                        double cpu = 0;
                        if (_cpuTruoc.TryGetValue(tienTrinh.Id, out double cu))
                        {
                            cpu = Math.Max(0, tong - cu);
                        }

                        _cpuTruoc[tienTrinh.Id] = tong;
                        ketQua.Add(new ProcessSample
                        {
                            Name = string.IsNullOrWhiteSpace(tienTrinh.ProcessName) ? "—" : tienTrinh.ProcessName,
                            Pid = tienTrinh.Id,
                            Cpu = Math.Round(cpu, 2),
                            RamMb = Math.Round(tienTrinh.WorkingSet64 / (1024D * 1024D), 1),
                            Status = tienTrinh.Responding ? "Đang chạy" : "Không phản hồi"
                        });
                    }
                    catch (Exception)
                    {
                        // Tiến trình có thể kết thúc ngay lúc đọc: bỏ qua riêng tiến trình đó.
                    }
                }
            }
        }
        catch (Exception)
        {
        }

        _cpuTruoc.Clear();
        foreach (ProcessSample sample in ketQua)
        {
            _cpuTruoc[sample.Pid] = sample.Cpu;
        }

        return ketQua
            .OrderByDescending(t => t.RamMb)
            .Take(30)
            .ToList();
    }

    private static List<NetworkCardSample> DocCardMang()
    {
        var ketQua = new List<NetworkCardSample>();
        try
        {
            foreach (NetworkInterface card in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (card.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                {
                    continue;
                }

                IPv4InterfaceStatistics thongKe = card.GetIPv4Statistics();
                string ip = card.GetIPProperties().UnicastAddresses
                    .FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    ?.Address.ToString() ?? string.Empty;

                ketQua.Add(new NetworkCardSample
                {
                    Name = card.Name,
                    IpAddress = ip,
                    MacAddress = card.GetPhysicalAddress().ToString(),
                    UploadMbps = 0,
                    DownloadMbps = 0,
                    TotalSentMb = Math.Round(thongKe.BytesSent / (1024D * 1024D), 1),
                    TotalReceivedMb = Math.Round(thongKe.BytesReceived / (1024D * 1024D), 1)
                });
            }
        }
        catch (Exception)
        {
        }

        return ketQua.Take(10).ToList();
    }
}
