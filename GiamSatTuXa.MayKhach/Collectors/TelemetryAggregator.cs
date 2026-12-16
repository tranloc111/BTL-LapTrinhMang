using System.Text.Json;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>
/// Bộ nhớ chung giữa các collector và luồng gửi telemetry. Mỗi collector chỉ khoá trong
/// thời gian ghi ngắn; khi gửi, ta lấy một bản sao để không chặn collector khác.
/// </summary>
public sealed class TelemetryAggregator
{
    private static readonly JsonSerializerOptions TuyChon = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly object _khoa = new();
    private readonly TelemetryData _duLieu = new();

    public void CapNhat(Action<TelemetryData> capNhat)
    {
        lock (_khoa)
        {
            capNhat(_duLieu);
        }
    }

    public TelemetryData LayBanGhiGui()
    {
        lock (_khoa)
        {
            _duLieu.SentAt = DateTime.Now;
            string json = JsonSerializer.Serialize(_duLieu, TuyChon);
            var banSao = JsonSerializer.Deserialize<TelemetryData>(json, TuyChon) ?? new TelemetryData();
            _duLieu.Alerts.Clear();
            _duLieu.InputPoints.Clear();
            _duLieu.Keylogs.Clear();
            _duLieu.Activities.Clear();
            return banSao;
        }
    }

    public double GiaTriCpu()
    {
        lock (_khoa)
        {
            return _duLieu.CpuPercent;
        }
    }

    public double GiaTriRam()
    {
        lock (_khoa)
        {
            return _duLieu.RamPercent;
        }
    }

    public double GiaTriDisk()
    {
        lock (_khoa)
        {
            return _duLieu.DiskPercent;
        }
    }
}
