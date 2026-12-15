using System.Diagnostics;
using System.Net.NetworkInformation;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>Tiến trình đang chạy và các card mạng. Chu kỳ 10 giây.</summary>
public sealed class ProcessNetworkCollector : ITelemetryCollector
{
    // Tổng thời gian CPU tích lũy của từng tiến trình ở lần đọc trước (giây).
    private readonly Dictionary<int, double> _cpuTruoc = new();
    private DateTime _lanDocTruoc = DateTime.UtcNow;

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
        // Phần trăm CPU = thời gian CPU tích lũy tăng thêm / thời gian thật đã trôi,
        // chuẩn hóa theo số nhân logic. Lần đọc đầu (chưa có mốc trước) trả 0.
        double soGiayDaTroi = (DateTime.UtcNow - _lanDocTruoc).TotalSeconds;
        _lanDocTruoc = DateTime.UtcNow;
        double mauSo = soGiayDaTroi > 0 ? soGiayDaTroi * Math.Max(1, Environment.ProcessorCount) : 0;

        var cpuHienTai = new Dictionary<int, double>();
        try
        {
            foreach (Process tienTrinh in Process.GetProcesses())
            {
                using (tienTrinh)
                {
                    try
                    {
                        double tong = tienTrinh.TotalProcessorTime.TotalSeconds;
                        cpuHienTai[tienTrinh.Id] = tong;

                        double phanTram = 0;
                        if (mauSo > 0 && _cpuTruoc.TryGetValue(tienTrinh.Id, out double cu))
                        {
                            phanTram = Math.Clamp((tong - cu) / mauSo * 100, 0, 100);
                        }

                        ketQua.Add(new ProcessSample
                        {
                            Name = string.IsNullOrWhiteSpace(tienTrinh.ProcessName) ? "—" : tienTrinh.ProcessName,
                            Pid = tienTrinh.Id,
                            Cpu = Math.Round(phanTram, 2),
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

        // Chỉ giữ baseline của tiến trình còn sống: PID đã chết bị loại khỏi map,
        // tránh dùng nhầm nếu hệ điều hành tái sử dụng PID cho tiến trình khác.
        _cpuTruoc.Clear();
        foreach ((int pid, double tong) in cpuHienTai)
        {
            _cpuTruoc[pid] = tong;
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
