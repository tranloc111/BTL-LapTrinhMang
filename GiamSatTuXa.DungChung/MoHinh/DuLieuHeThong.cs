namespace GiamSatTuXa.DungChung.MoHinh;

/// <summary>Trạng thái hiển thị của một thiết bị trên Dashboard.</summary>
public enum DeviceState
{
    Online,
    Offline,
    Warning
}

public enum AlertSeverity
{
    Information,
    Warning,
    Critical
}

public enum PairingState
{
    Pending,
    Approved,
    Rejected,
    Revoked
}

public enum AccountRole
{
    Admin,
    Operator
}

public enum AccountState
{
    Active,
    Locked,
    Disabled
}

public enum ScreenSessionState
{
    Sharing,
    Ended
}

public sealed record DashboardStatistics(
    int TotalDevices,
    int Online,
    int Offline,
    int Warning,
    int UnresolvedAlerts,
    int ActiveScreenSessions);

public sealed record DeviceSummary(
    string Code,
    string Name,
    string IpAddress,
    string OsName,
    DeviceState State,
    double Cpu,
    double Ram,
    double Disk,
    double NetworkMbps,
    DateTime LastSeen,
    string? GroupCode)
{
    public bool Allowed { get; init; } = true;
}

public sealed record DeviceGroup(string Code, string Name);

public sealed record DiskInfo(string Name, double TotalGb, double UsedGb);

public sealed record SendHistoryItem(
    DateTime Time,
    bool Success,
    double Cpu,
    double Ram,
    string Content);

public sealed record DeviceDetail(
    string Code,
    string DisplayName,
    string MachineName,
    string WindowsUser,
    string IpAddress,
    string MacAddress,
    string OsName,
    string OsVersion,
    string OsArch,
    DeviceState State,
    bool Allowed,
    string? GroupCode,
    DateTime LastSeen,
    string CpuName,
    int CpuCores,
    int CpuThreads,
    double CpuSpeedGhz,
    double RamTotalGb,
    string GpuName,
    double? GpuMemoryMb,
    DateTime? OsInstallDate,
    string Resolution,
    int MonitorCount,
    string NetworkAdapter,
    IReadOnlyList<DiskInfo> Disks,
    IReadOnlyList<string> Peripherals,
    IReadOnlyList<SendHistoryItem> SendHistory,
    IReadOnlyList<AlertRecord> AlertHistory);

public sealed record ResourceSample(
    DateTime RecordedAt,
    string DeviceCode,
    double Cpu,
    double Ram,
    double Disk,
    double DiskReadMbps,
    double DiskWriteMbps,
    double UploadMbps,
    double DownloadMbps,
    long UptimeSeconds,
    double? TemperatureC);

public sealed record StatusPoint(DateTime RecordedAt, int Online, int Offline, int Warning);

public sealed record AlertRecord(
    string Code,
    string DeviceCode,
    string Content,
    AlertSeverity Severity,
    DateTime CreatedAt,
    bool IsProcessed,
    string Source,
    string Type,
    string ObservedValue,
    string Reason,
    string Snapshot,
    string StatusText,
    DateTime? ProcessedAt,
    string? ProcessedBy,
    IReadOnlyList<(DateTime At, string Content)> Timeline);

public sealed record PairingRequestRecord(
    string Id,
    string MachineCode,
    string MachineName,
    string IpAddress,
    string OsName,
    string OsVersion,
    string WindowsUser,
    DateTime RequestedAt,
    PairingState State,
    string? DeviceCode,
    string? PairingToken,
    DateTime? ProcessedAt,
    string? ProcessedBy);

public sealed record ProcessSnapshot(
    string Name,
    int Pid,
    double Cpu,
    double RamMb,
    string Status);

public sealed record NetworkCardSnapshot(
    string Name,
    string IpAddress,
    string MacAddress,
    double UploadMbps,
    double DownloadMbps,
    double TotalSentMb,
    double TotalReceivedMb);

public sealed record UserSessionRecord(
    string Id,
    string DeviceCode,
    string WindowsAccount,
    DateTime StartedAt,
    DateTime? EndedAt,
    string StatusText,
    string LockState,
    TimeSpan Duration,
    bool Active);

public sealed record InputSessionRecord(
    string Id,
    string DeviceCode,
    string DeviceName,
    string UserName,
    DateTime StartedAt,
    DateTime? EndedAt,
    int EventCount,
    TimeSpan Duration,
    string StatusText);

public sealed record InputPointRecord(DateTime RecordedAt, int EventCount, int ActiveDevices);

public sealed record KeylogRecord(
    long Id,
    string DeviceCode,
    string DeviceName,
    string WindowsUser,
    DateTime CapturedAt,
    string WindowTitle,
    string ProcessName,
    string Text,
    int KeyCount);

/// <summary>Tổng hợp nội dung gõ phím theo từng máy, dùng cho danh sách chọn ở màn hình Lịch sử gõ phím.</summary>
public sealed record KeylogDeviceRecord(
    string DeviceCode,
    string DeviceName,
    string WindowsUsers,
    int SegmentCount,
    int KeyCount,
    DateTime LastCapturedAt);

/// <summary>Một mốc hoạt động của người dùng: ứng dụng/cửa sổ đang được dùng tại thời điểm ghi nhận.</summary>
public sealed record ActivityRecord(
    long Id,
    string DeviceCode,
    string DeviceName,
    string WindowsUser,
    DateTime ObservedAt,
    string ProcessName,
    string WindowTitle,
    int IdleSeconds);

public sealed record ScreenSessionRecord(
    string Id,
    string DeviceCode,
    string DeviceName,
    string UserName,
    string Resolution,
    DateTime StartedAt,
    DateTime? EndedAt,
    ScreenSessionState State,
    string Viewer);

public sealed record ServerInfoRecord(
    string Address,
    int DataPort,
    int ScreenPort,
    bool Running,
    string Version,
    DateTime HeartbeatAt);

public sealed record DeviceGroupRecord(string Code, string Name);

public sealed record TelemetryData
{
    public string DeviceCode { get; set; } = string.Empty;

    public string MachineCode { get; set; } = string.Empty;

    public string MachineName { get; set; } = string.Empty;

    public string WindowsUser { get; set; } = string.Empty;

    public string IpAddress { get; set; } = string.Empty;

    public string OsName { get; set; } = "Windows";

    public string OsVersion { get; set; } = string.Empty;

    public string OsArch { get; set; } = "x64 (64-bit)";

    public DateTime SentAt { get; set; } = DateTime.Now;

    public double CpuPercent { get; set; }

    public double RamPercent { get; set; }

    public double DiskPercent { get; set; }

    public double DiskReadMbps { get; set; }

    public double DiskWriteMbps { get; set; }

    public double UploadMbps { get; set; }

    public double DownloadMbps { get; set; }

    public long UptimeSeconds { get; set; }

    /// <summary>Nhiệt độ CPU/vùng nhiệt (°C); null khi máy không có cảm biến.</summary>
    public double? TemperatureC { get; set; }

    public HardwareInfo? Hardware { get; set; }

    public List<ProcessSample> Processes { get; set; } = new();

    public List<NetworkCardSample> NetworkCards { get; set; } = new();

    public List<UserSessionSample> UserSessions { get; set; } = new();

    public List<InputSessionSample> InputSessions { get; set; } = new();

    public List<InputPointSample> InputPoints { get; set; } = new();

    public List<KeylogEntrySample> Keylogs { get; set; } = new();

    public List<ActivitySample> Activities { get; set; } = new();

    public List<ClientAlert> Alerts { get; set; } = new();
}

public sealed class HardwareInfo
{
    public string CpuName { get; set; } = string.Empty;

    public int CpuCores { get; set; }

    public int CpuThreads { get; set; }

    public double CpuSpeedGhz { get; set; }

    public double RamTotalGb { get; set; }

    public string GpuName { get; set; } = string.Empty;

    public double? GpuMemoryMb { get; set; }

    public DateTime? OsInstallDate { get; set; }

    public string Resolution { get; set; } = string.Empty;

    public int MonitorCount { get; set; }

    public string NetworkAdapter { get; set; } = string.Empty;

    public string MacAddress { get; set; } = string.Empty;

    public List<DiskInfo> Disks { get; set; } = new();

    public List<string> Peripherals { get; set; } = new();
}

public sealed class ProcessSample
{
    public string Name { get; set; } = string.Empty;

    public int Pid { get; set; }

    public double Cpu { get; set; }

    public double RamMb { get; set; }

    public string Status { get; set; } = "Đang chạy";
}

public sealed class NetworkCardSample
{
    public string Name { get; set; } = string.Empty;

    public string IpAddress { get; set; } = string.Empty;

    public string MacAddress { get; set; } = string.Empty;

    public double UploadMbps { get; set; }

    public double DownloadMbps { get; set; }

    public double TotalSentMb { get; set; }

    public double TotalReceivedMb { get; set; }
}

public sealed class UserSessionSample
{
    public string Id { get; set; } = string.Empty;

    public string WindowsAccount { get; set; } = string.Empty;

    public DateTime StartedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public string Status { get; set; } = "Đang hoạt động";

    public string LockState { get; set; } = "Không có khóa/mở khóa";

    public long DurationSeconds { get; set; }

    public bool Active { get; set; }
}

public sealed class InputSessionSample
{
    public string Id { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public DateTime StartedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public int EventCount { get; set; }

    public long DurationSeconds { get; set; }

    public string Status { get; set; } = "Đang hoạt động";
}

public sealed class InputPointSample
{
    public DateTime RecordedAt { get; set; }

    public int EventCount { get; set; }
}

/// <summary>Một đoạn ký tự gõ được gom theo cửa sổ đang focus (keylog).</summary>
public sealed class KeylogEntrySample
{
    public DateTime CapturedAt { get; set; }

    public string WindowTitle { get; set; } = string.Empty;

    public string ProcessName { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public int KeyCount { get; set; }
}

/// <summary>Mốc hoạt động: cửa sổ/ứng dụng người dùng đang dùng, kèm thời gian không thao tác.</summary>
public sealed class ActivitySample
{
    public DateTime ObservedAt { get; set; }

    public string ProcessName { get; set; } = string.Empty;

    public string WindowTitle { get; set; } = string.Empty;

    public int IdleSeconds { get; set; }
}

public sealed class ClientAlert
{
    public string Type { get; set; } = "Khác";

    public string Content { get; set; } = string.Empty;

    public AlertSeverity Severity { get; set; } = AlertSeverity.Warning;

    public string ObservedValue { get; set; } = "—";

    public string Reason { get; set; } = string.Empty;

    public string Snapshot { get; set; } = string.Empty;
}
