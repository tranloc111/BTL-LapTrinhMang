using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.DungChung.Kho;

public interface IConfigRepository
{
    SystemConfiguration Get();

    void Save(SystemConfiguration configuration, string updatedBy);
}

public interface IAccountRepository
{
    IReadOnlyList<AccountRecord> GetAll();

    AccountRecord? Get(string username);

    AccountRecord? FindByNameOrFullName(string value);

    void Insert(
        string username,
        string fullName,
        AccountRole role,
        byte[] passwordHash,
        byte[] passwordSalt,
        int iterations,
        DateTime createdAt,
        bool mustChangePassword);

    void UpdateProfile(string username, string fullName, AccountRole role);

    void UpdateState(string username, AccountState state);

    void UpdatePassword(string username, byte[] passwordHash, byte[] passwordSalt, int iterations, bool mustChangePassword);

    void MarkLogin(string username, DateTime at);

    void Delete(string username);

    LoginAttemptRecord? GetLoginAttempt(string username);

    void SaveLoginAttempt(string username, int failedCount, DateTime? lockedUntil);
}

public interface IAuditLogRepository
{
    void Insert(
        string level,
        string source,
        string content,
        string actor,
        string? role,
        string deviceCode,
        string category,
        string result,
        bool mandatory);

    IReadOnlyList<AuditLogRecord> GetAll(int limit = 2000);

    IReadOnlyList<AuditLogRecord> Query(
        DateTime from,
        DateTime to,
        string? category,
        string? actor,
        string? keyword,
        int limit = 2000);

    void Cleanup(DateTime olderThan);
}

public interface IDeviceRepository
{
    void UpsertFromTelemetry(TelemetryData data, bool markOnline);

    IReadOnlyList<DeviceSummary> GetDevices(bool includeRevoked = false);

    DeviceDetail? GetDevice(string deviceCode);

    IReadOnlyList<DeviceGroup> GetGroups();

    void AddGroup(string code, string name);

    bool RenameGroup(string code, string name);

    bool DeleteGroup(string code);

    bool AssignGroup(string deviceCode, string? groupCode);

    bool RenameDevice(string deviceCode, string displayName);

    bool DeleteDevice(string deviceCode);

    bool RevokeDevice(string deviceCode);

    string? FindDeviceCodeByToken(string pairingToken);

    /// <summary>
    /// Bảo đảm thiết bị đã duyệt có hồ sơ trong bảng devices và trả về mã thiết bị thực tế.
    /// Dùng khi Admin duyệt ghép nối; không ghi dữ liệu telemetry.
    /// </summary>
    string EnsureApprovedDevice(
        string machineCode,
        string machineName,
        string deviceCode,
        string pairingToken,
        string ipAddress,
        string osName,
        string osVersion,
        string windowsUser);

    string? GetPairingToken(string deviceCode);

    bool IsAllowed(string deviceCode);

    string? FindDeviceCodeByMachineCode(string machineCode);

    IReadOnlyList<string> MarkOffline(DateTime olderThan);

    /// <summary>Đánh dấu Offline ngay khi kết nối dữ liệu cuối cùng của thiết bị đã đóng.</summary>
    bool MarkDisconnected(string deviceCode);

    void InsertStatusPoint(DateTime at, int online, int offline, int warning);

    void Cleanup(DateTime resourceOlderThan, DateTime alertOlderThan);
}

public interface ITelemetryRepository
{
    void Insert(string deviceCode, TelemetryData data);

    IReadOnlyList<ResourceSample> GetRecentGlobal(int count);

    IReadOnlyList<ResourceSample> Query(
        string? deviceCode,
        string? groupCode,
        DateTime from,
        DateTime to,
        int maxRows = 5000);

    IReadOnlyList<StatusPoint> GetStatusHistory(int count);

    IReadOnlyList<StatusPoint> GetStatusHistory(DateTime from, DateTime to);
}

public interface IAlertRepository
{
    string Insert(
        string deviceCode,
        string content,
        AlertSeverity severity,
        string source,
        string type,
        string observedValue,
        string reason,
        string snapshot,
        DateTime createdAt,
        IEnumerable<string>? timeline = null);

    bool HasRecent(string deviceCode, string type, int minutes);

    IReadOnlyList<AlertRecord> GetRecent(int count);

    IReadOnlyList<AlertRecord> GetAll();

    AlertRecord? Get(string code);

    bool UpdateStatus(string code, bool processed, string statusText, string processedBy, DateTime at);

    void Cleanup(DateTime olderThan);
}

public interface IPairingRepository
{
    PairingRequestRecord CreatePending(
        string machineCode,
        string machineName,
        string ipAddress,
        string osName,
        string osVersion,
        string windowsUser);

    PairingRequestRecord? Get(string id);

    PairingRequestRecord? GetLatestByMachine(string machineCode);

    PairingRequestRecord? FindByToken(string pairingToken);

    IReadOnlyList<PairingRequestRecord> GetAll();

    void Approve(string id, string deviceCode, string pairingToken, string processedBy, DateTime at);

    void Reject(string id, string processedBy, DateTime at);

    void Revoke(string id, string processedBy, DateTime at);
}

public interface IActivityRepository
{
    void ReplaceProcesses(string deviceCode, DateTime capturedAt, IReadOnlyList<ProcessSample> processes);

    IReadOnlyList<ProcessSnapshot> GetProcesses(string deviceCode);

    void ReplaceNetworkCards(string deviceCode, DateTime capturedAt, IReadOnlyList<NetworkCardSample> cards);

    IReadOnlyList<NetworkCardSnapshot> GetNetworkCards(string deviceCode);

    void ReplaceUserSessions(string deviceCode, IReadOnlyList<UserSessionSample> sessions);

    IReadOnlyList<UserSessionRecord> GetUserSessions();

    void ReplaceInputSessions(string deviceCode, IReadOnlyList<InputSessionSample> sessions);

    IReadOnlyList<InputSessionRecord> GetInputSessions(
        string? deviceCode,
        string? userName,
        DateTime from,
        DateTime to);

    void InsertInputPoints(string deviceCode, IEnumerable<InputPointSample> points);

    IReadOnlyList<InputPointRecord> GetInputHistory(DateTime from, DateTime to);

    void InsertKeylogs(string deviceCode, IEnumerable<KeylogEntrySample> entries);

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

    void InsertActivities(string deviceCode, string windowsUser, IEnumerable<ActivitySample> activities);

    IReadOnlyList<ActivityRecord> GetLatestActivities(DateTime from, DateTime to, int limit);

    IReadOnlyList<ActivityRecord> GetActivityHistory(
        string? deviceCode,
        DateTime from,
        DateTime to,
        int limit);

    void CleanupActivities(DateTime olderThan);

    void CleanupKeylogs(DateTime olderThan);
}

public interface IScreenRepository
{
    IReadOnlyList<ScreenSessionRecord> GetSessions();

    ScreenSessionRecord? Get(string id);

    string OpenSession(string deviceCode, string viewer);

    bool EndSession(string id, string viewer);

    /// <summary>Kết thúc mọi phiên "đang chia sẻ" của các thiết bị chỉ định (Client ngắt stream).</summary>
    int EndSharingSessions(IReadOnlyCollection<string> deviceCodes);

    /// <summary>Dọn phiên Offline mở trước mốc chỉ định và mọi phiên bị thu hồi quyền.</summary>
    int EndSharingSessionsOfOfflineDevices(DateTime? startedBefore = null);

    /// <summary>Kết thúc toàn bộ phiên "đang chia sẻ" (dùng khi Server vừa khởi động lại).</summary>
    int EndAllSharingSessions();

    void EnsureStreamingSession(string deviceCode, string userName, string resolution);

    void InsertFrame(string deviceCode, DateTime capturedAt, byte[] jpeg);

    byte[]? GetLatestFrame(string deviceCode);

    void Cleanup(DateTime olderThan);
}

public interface IServerStatusRepository
{
    void Heartbeat(DateTime startedAt, DateTime heartbeatAt, string version, string address, int dataPort, int screenPort);

    ServerInfoRecord Get(string fallbackAddress, int fallbackDataPort, int fallbackScreenPort);
}
