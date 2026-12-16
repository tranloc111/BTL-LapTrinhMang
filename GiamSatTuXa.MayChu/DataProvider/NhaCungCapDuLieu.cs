using GiamSatTuXa.DungChung.DichVu;

namespace GiamSatTuXa.MayChu.DataProvider;

/// <summary>
/// Tạo bộ truy vấn chỉ đọc cho Server (dùng cho báo cáo nội bộ hoặc công cụ chẩn đoán).
/// Controller dùng cùng interface này nhưng khởi tạo trong tiến trình NetMonitorPro.
/// </summary>
public sealed class NhaCungCapDuLieu
{
    private readonly KhoDuLieu _kho;

    public NhaCungCapDuLieu(KhoDuLieu kho)
    {
        _kho = kho;
    }

    public IDashboardDataProvider Dashboard() => new DashboardDataProvider(
        _kho.ThietBi,
        _kho.GiamSat,
        _kho.GiamSat,
        _kho.GiamSat,
        _kho.GiamSat,
        _kho.GiamSat,
        _kho.CauHinh);

    public IDeviceDataProvider ThietBi() => new DeviceDataProvider(_kho.ThietBi, _kho.GiamSat);
}
