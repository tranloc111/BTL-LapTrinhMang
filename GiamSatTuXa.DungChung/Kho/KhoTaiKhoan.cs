using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.DungChung.Kho;

public sealed class KhoTaiKhoan : IAccountRepository
{
    private readonly SqliteDatabase _database;

    public KhoTaiKhoan(SqliteDatabase database)
    {
        _database = database;
    }

    public IReadOnlyList<AccountRecord> GetAll()
    {
        var ketQua = new List<AccountRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT username, full_name, role, created_at, last_login, status, must_change,
                   password_hash, password_salt, iterations
            FROM accounts
            ORDER BY created_at ASC;
            """;

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(Doc(doc));
        }

        return ketQua;
    }

    public AccountRecord? Get(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT username, full_name, role, created_at, last_login, status, must_change,
                   password_hash, password_salt, iterations
            FROM accounts
            WHERE username = $username COLLATE NOCASE
            LIMIT 1;
            """;
        lenh.Parameters.AddWithValue("$username", username.Trim());

        using SqliteDataReader doc = lenh.ExecuteReader();
        return doc.Read() ? Doc(doc) : null;
    }

    public AccountRecord? FindByNameOrFullName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT username, full_name, role, created_at, last_login, status, must_change,
                   password_hash, password_salt, iterations
            FROM accounts
            WHERE username = $value COLLATE NOCASE OR full_name = $value COLLATE NOCASE
            LIMIT 1;
            """;
        lenh.Parameters.AddWithValue("$value", value.Trim());

        using SqliteDataReader doc = lenh.ExecuteReader();
        return doc.Read() ? Doc(doc) : null;
    }

    public void Insert(
        string username,
        string fullName,
        AccountRole role,
        byte[] passwordHash,
        byte[] passwordSalt,
        int iterations,
        DateTime createdAt,
        bool mustChangePassword)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            INSERT INTO accounts(username, full_name, role, password_hash, password_salt,
                                 iterations, created_at, last_login, status, must_change)
            VALUES ($username, $fullName, $role, $hash, $salt, $iterations, $createdAt, NULL, 'Active', $mustChange);
            """;
        lenh.Parameters.AddWithValue("$username", username.Trim());
        lenh.Parameters.AddWithValue("$fullName", fullName.Trim());
        lenh.Parameters.AddWithValue("$role", role.ToString());
        lenh.Parameters.Add("$hash", SqliteType.Blob).Value = passwordHash;
        lenh.Parameters.Add("$salt", SqliteType.Blob).Value = passwordSalt;
        lenh.Parameters.AddWithValue("$iterations", iterations);
        lenh.Parameters.AddWithValue("$createdAt", SqliteData.Iso(createdAt));
        lenh.Parameters.AddWithValue("$mustChange", mustChangePassword ? 1 : 0);
        lenh.ExecuteNonQuery();
    }

    public void UpdateProfile(string username, string fullName, AccountRole role)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE accounts
            SET full_name = $fullName, role = $role
            WHERE username = $username COLLATE NOCASE;
            """;
        lenh.Parameters.AddWithValue("$username", username.Trim());
        lenh.Parameters.AddWithValue("$fullName", fullName.Trim());
        lenh.Parameters.AddWithValue("$role", role.ToString());
        lenh.ExecuteNonQuery();
    }

    public void UpdateState(string username, AccountState state)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "UPDATE accounts SET status = $status WHERE username = $username COLLATE NOCASE;";
        lenh.Parameters.AddWithValue("$username", username.Trim());
        lenh.Parameters.AddWithValue("$status", state.ToString());
        lenh.ExecuteNonQuery();
    }

    public void UpdatePassword(
        string username,
        byte[] passwordHash,
        byte[] passwordSalt,
        int iterations,
        bool mustChangePassword)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE accounts
            SET password_hash = $hash, password_salt = $salt, iterations = $iterations, must_change = $mustChange
            WHERE username = $username COLLATE NOCASE;
            """;
        lenh.Parameters.AddWithValue("$username", username.Trim());
        lenh.Parameters.Add("$hash", SqliteType.Blob).Value = passwordHash;
        lenh.Parameters.Add("$salt", SqliteType.Blob).Value = passwordSalt;
        lenh.Parameters.AddWithValue("$iterations", iterations);
        lenh.Parameters.AddWithValue("$mustChange", mustChangePassword ? 1 : 0);
        lenh.ExecuteNonQuery();
    }

    public void MarkLogin(string username, DateTime at)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "UPDATE accounts SET last_login = $at WHERE username = $username COLLATE NOCASE;";
        lenh.Parameters.AddWithValue("$username", username.Trim());
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
        lenh.ExecuteNonQuery();
    }

    public void Delete(string username)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM accounts WHERE username = $username COLLATE NOCASE;";
        lenh.Parameters.AddWithValue("$username", username.Trim());
        lenh.ExecuteNonQuery();
    }

    public LoginAttemptRecord? GetLoginAttempt(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT failed_count, locked_until FROM login_attempts WHERE username = $username COLLATE NOCASE;";
        lenh.Parameters.AddWithValue("$username", username.Trim());

        using SqliteDataReader doc = lenh.ExecuteReader();
        if (!doc.Read())
        {
            return null;
        }

        return new LoginAttemptRecord(
            username.Trim(),
            doc.GetInt32(0),
            SqliteData.DocThoiGianKhongBatBuoc(doc.IsDBNull(1) ? null : doc.GetString(1)));
    }

    public void SaveLoginAttempt(string username, int failedCount, DateTime? lockedUntil)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        // Khóa tạm và thu hồi các phiên cùng lúc để mở khóa không khôi phục vé cũ.
        using var giaoDich = lockedUntil > DateTime.Now ? ketNoi.BeginTransaction() : null;
        using var lenh = ketNoi.CreateCommand();
        lenh.Transaction = giaoDich;
        lenh.CommandText = """
            INSERT INTO login_attempts(username, failed_count, locked_until, updated_at)
            VALUES ($username, $failedCount, $lockedUntil, $updatedAt)
            ON CONFLICT(username) DO UPDATE SET
                failed_count = excluded.failed_count,
                locked_until = excluded.locked_until,
                updated_at = excluded.updated_at;
            """;
        lenh.Parameters.AddWithValue("$username", username.Trim());
        lenh.Parameters.AddWithValue("$failedCount", Math.Max(0, failedCount));
        lenh.Parameters.AddWithValue("$lockedUntil", lockedUntil is null ? DBNull.Value : SqliteData.Iso(lockedUntil.Value));
        lenh.Parameters.AddWithValue("$updatedAt", SqliteData.Iso(DateTime.Now));
        lenh.ExecuteNonQuery();
        if (giaoDich is not null)
        {
            lenh.CommandText = "DELETE FROM viewer_sessions WHERE username = $username COLLATE NOCASE;";
            lenh.ExecuteNonQuery();
            giaoDich.Commit();
        }
    }

    private static AccountRecord Doc(SqliteDataReader doc)
    {
        string roleText = SqliteData.Chuoi(doc.GetValue(2), AccountRole.Operator.ToString());
        string statusText = SqliteData.Chuoi(doc.GetValue(5), AccountState.Active.ToString());

        return new AccountRecord(
            SqliteData.Chuoi(doc.GetValue(0)),
            SqliteData.Chuoi(doc.GetValue(1)),
            Enum.TryParse(roleText, true, out AccountRole role) ? role : AccountRole.Operator,
            SqliteData.DocThoiGian(doc.GetValue(3)),
            SqliteData.DocThoiGianKhongBatBuoc(doc.IsDBNull(4) ? null : doc.GetString(4)),
            Enum.TryParse(statusText, true, out AccountState state) ? state : AccountState.Active,
            SqliteData.Co(doc.GetValue(6)),
            SqliteData.Blob(doc.GetValue(7)) ?? Array.Empty<byte>(),
            SqliteData.Blob(doc.GetValue(8)) ?? Array.Empty<byte>(),
            SqliteData.SoNguyen(doc.GetValue(9), BamMatKhau.MacDinhIterations));
    }
}
