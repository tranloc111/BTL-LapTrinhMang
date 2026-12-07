namespace GiamSatTuXa.DungChung.MoHinh;

/// <summary>Kết quả chuẩn cho các service dùng chung.</summary>
public sealed record OperationResult(bool Success, string Message)
{
    public static OperationResult Ok(string message) => new(true, message);

    public static OperationResult Fail(string message) => new(false, message);
}

public sealed record AccountRecord(
    string Username,
    string FullName,
    AccountRole Role,
    DateTime CreatedAt,
    DateTime? LastLogin,
    AccountState State,
    bool MustChangePassword,
    byte[] PasswordHash,
    byte[] PasswordSalt,
    int Iterations);

public sealed record AuditLogRecord(
    long Id,
    DateTime At,
    string Level,
    string Source,
    string Content,
    string Actor,
    string? Role,
    string DeviceCode,
    string Category,
    string Result,
    bool Mandatory);

public sealed record LoginAttemptRecord(string Username, int FailedCount, DateTime? LockedUntil);
