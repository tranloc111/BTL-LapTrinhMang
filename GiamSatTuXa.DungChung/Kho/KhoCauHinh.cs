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

    public KhoCauHinh(SqliteDatabase database)
    {
        _database = database;
    }

    public SystemConfiguration Get()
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
        lenh.Parameters.AddWithValue("$updatedAt", SqliteData.Iso(DateTime.Now));
        lenh.Parameters.AddWithValue("$updatedBy", string.IsNullOrWhiteSpace(updatedBy) ? "system" : updatedBy.Trim());
        lenh.ExecuteNonQuery();
    }
}
