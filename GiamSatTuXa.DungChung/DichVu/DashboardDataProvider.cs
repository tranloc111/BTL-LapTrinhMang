using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.DungChung.DichVu;

/// <summary>
/// Truy vấn chỉ đọc phục vụ Dashboard. Controller chỉ được đọc dữ liệu telemetry qua đây;
/// mọi thao tác ghi telemetry do GiamSatTuXa.MayChu thực hiện.
/// </summary>
public interface IDashboardDataProvider
{
    DashboardStatistics GetStatistics();

    IReadOnlyList<DeviceSummary> GetDevices();

    IReadOnlyList<AlertRecord> GetRecentAlerts(int count);

    IReadOnlyList<AlertRecord> GetAllAlerts();

    IReadOnlyList<StatusPoint> GetStatusHistory(int count);

    IReadOnlyList<ResourceSample> GetRecentResources(int count);

    IReadOnlyList<InputPointRecord> GetInputHistory(DateTime from, DateTime to);

    IReadOnlyList<ScreenSessionRecord> GetScreenSessions();

    ServerInfoRecord GetServerInfo();

    int CountUnresolvedAlerts();
}

public sealed class DashboardDataProvider : IDashboardDataProvider
{
    private readonly IDeviceRepository _thietBi;
    private readonly IAlertRepository _canhBao;
    private readonly ITelemetryRepository _thongSo;
    private readonly IActivityRepository _hoatDong;
    private readonly IScreenRepository _manHinh;
    private readonly IServerStatusRepository _mayChu;
    private readonly SystemConfiguration _cauHinh;
    private readonly string _diaChiMayChu;

    public DashboardDataProvider(
        IDeviceRepository thietBi,
        IAlertRepository canhBao,
        ITelemetryRepository thongSo,
        IActivityRepository hoatDong,
        IScreenRepository manHinh,
        IServerStatusRepository mayChu,
        SystemConfiguration cauHinh,
        string diaChiMayChu)
    {
        _thietBi = thietBi;
        _canhBao = canhBao;
        _thongSo = thongSo;
        _hoatDong = hoatDong;
        _manHinh = manHinh;
        _mayChu = mayChu;
        _cauHinh = cauHinh;
        _diaChiMayChu = diaChiMayChu;
    }

    public DashboardStatistics GetStatistics()
    {
        IReadOnlyList<DeviceSummary> thietBi = _thietBi.GetDevices();
        int online = thietBi.Count(t => t.State == DeviceState.Online);
        int warning = thietBi.Count(t => t.State == DeviceState.Warning);
        int offline = thietBi.Count - online - warning;
        int chuaXuLy = CountUnresolvedAlerts();
        int phien = GetScreenSessions().Count(p => p.State == ScreenSessionState.Sharing);

        return new DashboardStatistics(thietBi.Count, online, offline, warning, chuaXuLy, phien);
    }

    public IReadOnlyList<DeviceSummary> GetDevices() => _thietBi.GetDevices();

    public IReadOnlyList<AlertRecord> GetRecentAlerts(int count) => _canhBao.GetRecent(count);

    public IReadOnlyList<AlertRecord> GetAllAlerts() => _canhBao.GetAll();

    public IReadOnlyList<StatusPoint> GetStatusHistory(int count)
    {
        IReadOnlyList<StatusPoint> diem = _thongSo.GetStatusHistory(count);
        if (diem.Count > 0)
        {
            return diem;
        }

        DashboardStatistics thongKe = GetStatistics();
        return new[] { new StatusPoint(DateTime.Now, thongKe.Online, thongKe.Offline, thongKe.Warning) };
    }

    public IReadOnlyList<ResourceSample> GetRecentResources(int count) => _thongSo.GetRecentGlobal(count);

    public IReadOnlyList<InputPointRecord> GetInputHistory(DateTime from, DateTime to) =>
        _hoatDong.GetInputHistory(from, to);

    public IReadOnlyList<ScreenSessionRecord> GetScreenSessions() => _manHinh.GetSessions();

    public ServerInfoRecord GetServerInfo() =>
        _mayChu.Get(_diaChiMayChu, _cauHinh.DataPort, _cauHinh.ScreenPort);

    public int CountUnresolvedAlerts() => _canhBao.GetAll().Count(c => !c.IsProcessed);
}
