using System.Diagnostics;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>
/// Đọc nhiệt độ qua perf counter "Thermal Zone Information" (không cần thư viện ngoài,
/// không cần quyền Admin — WMI ACPI thường bị Access denied). Ưu tiên vùng nhiệt tên
/// chứa "CPU", nếu không có thì lấy vùng nóng nhất. Giá trị gốc của Windows là 0.1 Kelvin.
/// Máy không có cảm biến trả về null để phía hiển thị ghi "—".
/// </summary>
internal sealed class BoDocNhietDo : IDisposable
{
    private const string TenDanhMuc = "Thermal Zone Information";
    private const string TenChiSo = "High Precision Temperature";

    private readonly List<(string Instance, PerformanceCounter Counter)> _counters = new();
    private bool _daThu;

    /// <summary>Trả về nhiệt độ °C, hoặc null nếu máy không có cảm biến/lỗi đọc.</summary>
    public double? Doc()
    {
        if (!_daThu)
        {
            _daThu = true;
            KhoiTao();
        }

        double? cpu = null;
        double? nongNhat = null;

        foreach ((string instance, PerformanceCounter counter) in _counters)
        {
            double celsius;
            try
            {
                // Đơn vị gốc: 0.1 Kelvin (vd 3322 = 332.2 K = 59.1 °C).
                celsius = counter.NextValue() / 10.0 - 273.15;
            }
            catch (Exception)
            {
                continue;
            }

            if (celsius < -80 || celsius > 250)
            {
                continue;
            }

            nongNhat = nongNhat is null || celsius > nongNhat ? celsius : nongNhat;
            if (instance.Contains("CPU", StringComparison.OrdinalIgnoreCase))
            {
                cpu = celsius;
            }
        }

        double? ketQua = cpu ?? nongNhat;
        return ketQua is null ? null : Math.Round(ketQua.Value, 1);
    }

    private void KhoiTao()
    {
        try
        {
            var danhMuc = new PerformanceCounterCategory(TenDanhMuc);
            foreach (string instance in danhMuc.GetInstanceNames())
            {
                try
                {
                    _counters.Add((instance, new PerformanceCounter(TenDanhMuc, TenChiSo, instance)));
                }
                catch (Exception)
                {
                    // Zone cụ thể không đọc được: bỏ qua zone đó.
                }
            }
        }
        catch (Exception)
        {
            // Máy không có category: giữ _counters rỗng, mọi lần đọc trả null.
        }
    }

    public void Dispose()
    {
        foreach ((_, PerformanceCounter counter) in _counters)
        {
            counter.Dispose();
        }
        _counters.Clear();
    }
}
