using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.DungChung.DichVu;

/// <summary>Truy vấn chi tiết thiết bị và hoạt động; chỉ đọc từ phía Controller.</summary>
public interface IDeviceDataProvider
{
    IReadOnlyList<DeviceDetail> GetAllDetails();

    DeviceDetail? GetDevice(string deviceCode);

    IReadOnlyList<ProcessSnapshot> GetProcesses(string deviceCode);

    IReadOnlyList<NetworkCardSnapshot> GetNetworkCards(string deviceCode);

    IReadOnlyList<UserSessionRecord> GetUserSessions();

    IReadOnlyList<InputSessionRecord> GetInputSessions(
        string? deviceCode,
        string? userName,
        DateTime from,
        DateTime to);

    IReadOnlyList<KeylogRecord> GetKeylogs(
        string? deviceCode,
        DateTime from,
        DateTime to,
        string? keyword,
        int limit);

    IReadOnlyList<KeylogDeviceRecord> GetKeylogDevices(
        DateTime from,
        DateTime to,
        string? keyword);

    IReadOnlyList<ActivityRecord> GetLatestActivities(DateTime from, DateTime to, int limit);

    IReadOnlyList<ActivityRecord> GetActivityHistory(
        string? deviceCode,
        DateTime from,
        DateTime to,
        int limit);
}

public sealed class DeviceDataProvider : IDeviceDataProvider
{
    private readonly IDeviceRepository _thietBi;
    private readonly IActivityRepository _hoatDong;

    public DeviceDataProvider(IDeviceRepository thietBi, IActivityRepository hoatDong)
    {
        _thietBi = thietBi;
        _hoatDong = hoatDong;
    }

    public IReadOnlyList<DeviceDetail> GetAllDetails() =>
        _thietBi.GetDevices()
            .Select(t => _thietBi.GetDevice(t.Code))
            .Where(t => t is not null)
            .Cast<DeviceDetail>()
            .ToList();

    public DeviceDetail? GetDevice(string deviceCode) => _thietBi.GetDevice(deviceCode);

    public IReadOnlyList<ProcessSnapshot> GetProcesses(string deviceCode) =>
        _hoatDong.GetProcesses(deviceCode);

    public IReadOnlyList<NetworkCardSnapshot> GetNetworkCards(string deviceCode) =>
        _hoatDong.GetNetworkCards(deviceCode);

    public IReadOnlyList<UserSessionRecord> GetUserSessions() => _hoatDong.GetUserSessions();

    public IReadOnlyList<InputSessionRecord> GetInputSessions(
        string? deviceCode,
        string? userName,
        DateTime from,
        DateTime to) =>
        _hoatDong.GetInputSessions(deviceCode, userName, from, to);

    public IReadOnlyList<KeylogRecord> GetKeylogs(
        string? deviceCode,
        DateTime from,
        DateTime to,
        string? keyword,
        int limit) =>
        _hoatDong.GetKeylogs(deviceCode, from, to, keyword, limit);

    public IReadOnlyList<KeylogDeviceRecord> GetKeylogDevices(
        DateTime from,
        DateTime to,
        string? keyword) =>
        _hoatDong.GetKeylogDevices(from, to, keyword);

    public IReadOnlyList<ActivityRecord> GetLatestActivities(DateTime from, DateTime to, int limit) =>
        _hoatDong.GetLatestActivities(from, to, limit);

    public IReadOnlyList<ActivityRecord> GetActivityHistory(
        string? deviceCode,
        DateTime from,
        DateTime to,
        int limit) =>
        _hoatDong.GetActivityHistory(deviceCode, from, to, limit);
}
