using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayChu.DataProvider;

/// <summary>
/// Tạo bộ truy vấn chỉ đọc cho Server (dùng cho báo cáo nội bộ hoặc công cụ chẩn đoán).
/// Controller dùng cùng interface này nhưng khởi tạo trong tiến trình NetMonitorPro.
/// </summary>
public sealed class NhaCungCapDuLieu
{
    private readonly KhoDuLieu _kho;
    private readonly SystemConfiguration _cauHinh;
    private readonly string _diaChi;

    public NhaCungCapDuLieu(KhoDuLieu kho, SystemConfiguration cauHinh, string diaChi)
    {
        _kho = kho;
        _cauHinh = cauHinh;
        _diaChi = diaChi;
    }

    public IDashboardDataProvider Dashboard() => new DashboardDataProvider(
        _kho.ThietBi,
        _kho.GiamSat,
        _kho.GiamSat,
        _kho.GiamSat,
        _kho.GiamSat,
        _kho.GiamSat,
        _cauHinh,
        _diaChi);

    public IDeviceDataProvider ThietBi() => new DeviceDataProvider(_kho.ThietBi, _kho.GiamSat);
}
