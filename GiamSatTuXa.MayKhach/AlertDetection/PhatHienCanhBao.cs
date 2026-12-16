using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayKhach.Collectors;

namespace GiamSatTuXa.MayKhach.AlertDetection;

/// <summary>
/// So sánh chỉ số với ngưỡng nhận từ Server (trong gói phản hồi) và tạo cảnh báo phía Client.
/// Server cũng tự kiểm tra ngưỡng; cơ chế chống lặp ở hai đầu tránh nhân đôi cảnh báo.
/// </summary>
public sealed class PhatHienCanhBao : ITelemetryCollector
{
    private readonly TelemetryAggregator _kho;
    private readonly Dictionary<string, DateTime> _lanCanhBao = new(StringComparer.Ordinal);

    public PhatHienCanhBao(TelemetryAggregator kho)
    {
        _kho = kho;
    }

    public double NguongCpu { get; set; } = 90;

    public double NguongRam { get; set; } = 92;

    public double NguongDisk { get; set; } = 95;

    public string Ten => "Cảnh báo ngưỡng";

    public TimeSpan ChuKy => TimeSpan.FromSeconds(10);

    public Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default)
    {
        KiemTra("CPU", _kho.GiaTriCpu(), NguongCpu, "%");
        KiemTra("RAM", _kho.GiaTriRam(), NguongRam, "%");
        KiemTra("Ổ đĩa", _kho.GiaTriDisk(), NguongDisk, "%");
        return Task.CompletedTask;
    }

    public void CapNhatNguong(ThongDiep phanHoi)
    {
        if (phanHoi.NguongCpu is >= 1 and <= 100)
        {
            NguongCpu = phanHoi.NguongCpu;
        }

        if (phanHoi.NguongRam is >= 1 and <= 100)
        {
            NguongRam = phanHoi.NguongRam;
        }

        if (phanHoi.NguongDisk is >= 1 and <= 100)
        {
            NguongDisk = phanHoi.NguongDisk;
        }
    }

    private void KiemTra(string loai, double giaTri, double nguong, string donVi)
    {
        if (giaTri < nguong)
        {
            return;
        }

        DateTime now = DateTime.Now;
        if (_lanCanhBao.TryGetValue(loai, out DateTime lanTruoc) && now - lanTruoc < TimeSpan.FromMinutes(10))
        {
            return;
        }

        _lanCanhBao[loai] = now;
        _kho.CapNhat(data => data.Alerts.Add(new ClientAlert
        {
            Type = loai,
            Content = $"{loai} vượt ngưỡng cấu hình ({nguong:0.#}{donVi}).",
            Severity = giaTri >= 95 ? AlertSeverity.Critical : AlertSeverity.Warning,
            ObservedValue = $"{giaTri:0.#}{donVi}",
            Reason = $"Ngưỡng cảnh báo {loai}: {nguong:0.#}{donVi}",
            Snapshot = $"{loai}: {giaTri:0.#}{donVi}"
        }));
    }
}
