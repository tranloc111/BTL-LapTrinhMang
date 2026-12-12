using System.Text.Json;

namespace GiamSatTuXa.DungChung.MoHinh;

/// <summary>Cấu hình nghiệp vụ dùng chung giữa Server và Controller.</summary>
public sealed record SystemConfiguration(
    string ServerAddress,
    int DataPort,
    int ScreenPort,
    int ClientSendIntervalSeconds,
    int DashboardIntervalSeconds,
    bool CollectCpu,
    bool CollectRam,
    bool CollectDisk,
    bool CollectNetwork,
    int RetentionDays,
    double CpuThreshold,
    double RamThreshold,
    double DiskThreshold,
    int OfflineMinutes,
    bool RequireAuthentication,
    bool RoleBasedAccess,
    bool AccessAuditEnabled,
    int MaxFailedLogins,
    int LockMinutes,
    int KeepResourcesDays,
    int KeepLogsDays,
    int KeepInputDays,
    int KeepScreenDays,
    bool NotifyOnRevoke,
    string NotificationChannel,
    DateTime UpdatedAt,
    string UpdatedBy)
{
    public static SystemConfiguration Default() => new(
        "127.0.0.1",
        9100,
        9101,
        1,
        1,
        true,
        true,
        true,
        true,
        90,
        90,
        92,
        95,
        3,
        true,
        true,
        true,
        5,
        1,
        90,
        365,
        30,
        30,
        true,
        "Thông báo trong ứng dụng + email quản trị",
        DateTime.Now,
        "system");
}

public sealed class UngDungOptions
{
    public string DatabasePath { get; init; } = "du-lieu/giamsattuxa.db";

    public string ServerAddress { get; init; } = "127.0.0.1";

    public int DataPort { get; init; } = 9100;

    public int ScreenPort { get; init; } = 9101;

    /// <summary>Cổng xem màn hình real-time (Quản trị nhận khung đẩy trực tiếp từ Server).</summary>
    public int ViewPort { get; init; } = 9102;

    public string LogDirectory { get; init; } = "nhat-ky";
}

/// <summary>
/// Đọc appsettings.json dùng chung. Biến môi trường GIAMSATTUXA_DB luôn thắng cấu hình file,
/// thuận tiện cho kiểm thử và chạy nhiều môi trường trên cùng máy.
/// </summary>
public static class CauHinhUngDung
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>Model khớp cấu trúc lồng nhau của appsettings.json.</summary>
    private sealed class AppSettingsDto
    {
        public DatabaseDto? Database { get; set; }
        public ServerDto? Server { get; set; }
        public LoggingDto? Logging { get; set; }
    }

    private sealed class DatabaseDto
    {
        public string? Path { get; set; }
    }

    private sealed class ServerDto
    {
        public string? Address { get; set; }
        public int DataPort { get; set; } = 9100;
        public int ScreenPort { get; set; } = 9101;
        public int ViewPort { get; set; } = 9102;
    }

    private sealed class LoggingDto
    {
        public string? Directory { get; set; }
    }

    public static UngDungOptions Doc()
    {
        string goc = TimThuMucGoc();
        string? tep = TimTepCauHinh(goc);
        AppSettingsDto? dto = null;

        if (tep is not null)
        {
            try
            {
                dto = JsonSerializer.Deserialize<AppSettingsDto>(File.ReadAllText(tep), JsonOptions);
            }
            catch (IOException)
            {
            }
            catch (JsonException)
            {
            }
        }

        string db = Environment.GetEnvironmentVariable("GIAMSATTUXA_DB") is { Length: > 0 } bien
            ? bien
            : dto?.Database?.Path ?? "du-lieu/giamsattuxa.db";

        return new UngDungOptions
        {
            DatabasePath = GiaiQuyetDuongDan(goc, db),
            ServerAddress = dto?.Server?.Address ?? "127.0.0.1",
            DataPort = dto?.Server?.DataPort ?? 9100,
            ScreenPort = dto?.Server?.ScreenPort ?? 9101,
            ViewPort = dto?.Server?.ViewPort ?? 9102,
            LogDirectory = GiaiQuyetDuongDan(goc, dto?.Logging?.Directory ?? "nhat-ky")
        };
    }

    public static string TimThuMucGoc()
    {
        string[] diemBatDau =
        {
            Directory.GetCurrentDirectory(),
            AppContext.BaseDirectory
        };

        foreach (string batDau in diemBatDau)
        {
            var thuMuc = new DirectoryInfo(batDau);
            while (thuMuc is not null)
            {
                if (File.Exists(Path.Combine(thuMuc.FullName, "GiamSatTuXa.slnx")) ||
                    File.Exists(Path.Combine(thuMuc.FullName, "appsettings.json")))
                {
                    return thuMuc.FullName;
                }

                thuMuc = thuMuc.Parent;
            }
        }

        return Directory.GetCurrentDirectory();
    }

    private static string? TimTepCauHinh(string goc)
    {
        string[] ungVien =
        {
            Path.Combine(goc, "appsettings.json"),
            Path.Combine(AppContext.BaseDirectory, "appsettings.json")
        };

        return ungVien.FirstOrDefault(File.Exists);
    }

    private static string GiaiQuyetDuongDan(string goc, string duongDan)
    {
        if (string.IsNullOrWhiteSpace(duongDan))
        {
            return goc;
        }

        return Path.IsPathRooted(duongDan)
            ? duongDan
            : Path.GetFullPath(Path.Combine(goc, duongDan));
    }
}
