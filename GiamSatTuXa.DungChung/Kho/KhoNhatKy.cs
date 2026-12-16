using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.DungChung.Kho;

public sealed class KhoNhatKy : IAuditLogRepository
{
    private readonly SqliteDatabase _database;

    public KhoNhatKy(SqliteDatabase database)
    {
        _database = database;
    }

    public void Insert(
        string level,
        string source,
        string content,
        string actor,
        string? role,
        string deviceCode,
        string category,
        string result,
        bool mandatory)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            INSERT INTO audit_logs(at, level, source, content, actor, role, device_code, category, result, mandatory)
            VALUES ($at, $level, $source, $content, $actor, $role, $deviceCode, $category, $result, $mandatory);
            """;
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(DateTime.Now));
        lenh.Parameters.AddWithValue("$level", string.IsNullOrWhiteSpace(level) ? "Information" : level.Trim());
        lenh.Parameters.AddWithValue("$source", string.IsNullOrWhiteSpace(source) ? "Hệ thống" : source.Trim());
        lenh.Parameters.AddWithValue("$content", content.Trim());
        lenh.Parameters.AddWithValue("$actor", string.IsNullOrWhiteSpace(actor) ? "system" : actor.Trim());
        lenh.Parameters.AddWithValue("$role", role is null ? DBNull.Value : role);
        lenh.Parameters.AddWithValue("$deviceCode", string.IsNullOrWhiteSpace(deviceCode) ? "—" : deviceCode.Trim());
        lenh.Parameters.AddWithValue("$category", string.IsNullOrWhiteSpace(category) ? "Khac" : category.Trim());
        lenh.Parameters.AddWithValue("$result", string.IsNullOrWhiteSpace(result) ? "Thành công" : result.Trim());
        lenh.Parameters.AddWithValue("$mandatory", mandatory ? 1 : 0);
        lenh.ExecuteNonQuery();
    }

    public IReadOnlyList<AuditLogRecord> GetAll(int limit = 2000) =>
        Query(DateTime.MinValue, DateTime.MaxValue, null, null, null, limit);

    public IReadOnlyList<AuditLogRecord> Query(
        DateTime from,
        DateTime to,
        string? category,
        string? actor,
        string? keyword,
        int limit = 2000)
    {
        var ketQua = new List<AuditLogRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT id, at, level, source, content, actor, role, device_code, category, result, mandatory
            FROM audit_logs
            WHERE at >= $from AND at <= $to
              AND ($category IS NULL OR category = $category)
              AND ($actor IS NULL OR actor = $actor COLLATE NOCASE)
              AND ($like IS NULL
                   OR content LIKE $like ESCAPE '!'
                   OR source LIKE $like ESCAPE '!'
                   OR actor LIKE $like ESCAPE '!'
                   OR device_code LIKE $like ESCAPE '!'
                   OR category LIKE $like ESCAPE '!')
            ORDER BY at DESC
            LIMIT $limit;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from == DateTime.MinValue ? new DateTime(2000, 1, 1) : from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to == DateTime.MaxValue ? DateTime.Now.AddDays(1) : to));
        lenh.Parameters.AddWithValue("$category", string.IsNullOrWhiteSpace(category) ? DBNull.Value : category);
        lenh.Parameters.AddWithValue("$actor", string.IsNullOrWhiteSpace(actor) ? DBNull.Value : actor);
        lenh.Parameters.AddWithValue("$like", SqliteData.MauTimKiem(keyword));
        lenh.Parameters.AddWithValue("$limit", Math.Clamp(limit, 1, 20_000));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new AuditLogRecord(
                doc.GetInt64(0),
                SqliteData.DocThoiGian(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2), "Information"),
                SqliteData.Chuoi(doc.GetValue(3)),
                SqliteData.Chuoi(doc.GetValue(4)),
                SqliteData.Chuoi(doc.GetValue(5), "system"),
                doc.IsDBNull(6) ? null : doc.GetString(6),
                SqliteData.Chuoi(doc.GetValue(7), "—"),
                SqliteData.Chuoi(doc.GetValue(8), "Khac"),
                SqliteData.Chuoi(doc.GetValue(9), "Thành công"),
                SqliteData.Co(doc.GetValue(10))));
        }

        return ketQua;
    }

    public void Cleanup(DateTime olderThan)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM audit_logs WHERE at < $olderThan;";
        lenh.Parameters.AddWithValue("$olderThan", SqliteData.Iso(olderThan));
        lenh.ExecuteNonQuery();
    }
}
