using System.Text.Json;
using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.DungChung.Kho;

public sealed class KhoCauHinh : IConfigRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly SqliteDatabase _database;
    private readonly UngDungOptions _macDinh = CauHinhUngDung.Doc();

    public KhoCauHinh(SqliteDatabase database)
    {
        _database = database;
    }

    public SystemConfiguration Get() => Get(_macDinh);

    public SystemConfiguration Get(UngDungOptions macDinh)
    {
        SystemConfiguration cauHinh = DocCauHinh();
        // Bản ghi gieo tự động ở các bản cũ luôn có 127.0.0.1 và cổng 9100.
        // Chỉ dùng cấu hình tệp cho đến lần lưu đầu tiên từ Quản trị.
        return cauHinh is { UpdatedBy: "system", ServerAddress: "127.0.0.1", DataPort: 9100, ScreenPort: 9101 }
            ? cauHinh with { ServerAddress = macDinh.ServerAddress, DataPort = macDinh.DataPort, ScreenPort = macDinh.ScreenPort }
            : cauHinh;
    }

    private SystemConfiguration DocCauHinh()
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT json FROM system_config WHERE id = 1;";
        object? json = lenh.ExecuteScalar();

        if (json is null || json is DBNull)
        {
            return SystemConfiguration.Default();
        }

        try
        {
            return JsonSerializer.Deserialize<SystemConfiguration>(Convert.ToString(json) ?? string.Empty, JsonOptions)
                ?? SystemConfiguration.Default();
        }
        catch (JsonException)
        {
            return SystemConfiguration.Default();
        }
    }

    public void Save(SystemConfiguration configuration, string updatedBy)
    {
        string nguoi = string.IsNullOrWhiteSpace(updatedBy) ? "system" : updatedBy.Trim();
        configuration = configuration with { UpdatedBy = nguoi, UpdatedAt = DateTime.Now };
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            INSERT INTO system_config(id, json, updated_at, updated_by)
            VALUES (1, $json, $updatedAt, $updatedBy)
            ON CONFLICT(id) DO UPDATE SET
                json = excluded.json,
                updated_at = excluded.updated_at,
                updated_by = excluded.updated_by;
            """;
        lenh.Parameters.AddWithValue("$json", JsonSerializer.Serialize(configuration, JsonOptions));
        lenh.Parameters.AddWithValue("$updatedAt", SqliteData.Iso(configuration.UpdatedAt));
        lenh.Parameters.AddWithValue("$updatedBy", nguoi);
        lenh.ExecuteNonQuery();
    }
}
