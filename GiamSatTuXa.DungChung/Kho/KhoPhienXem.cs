using System.Security.Cryptography;
using System.Text;
using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.DungChung.Kho;

/// <summary>Phiên đăng nhập chỉ dùng tại Quản trị. Mỗi kết nối TCP nhận một vé dùng một lần.</summary>
public sealed class KhoPhienXem(SqliteDatabase database)
{
    private const string QuyenAdmin = """
        a.role = 'Admin' AND a.status = 'Active' AND a.must_change = 0
        AND NOT EXISTS (SELECT 1 FROM login_attempts l WHERE l.username = a.username
                        AND julianday(l.locked_until) > julianday('now'))
        """;

    private const string PhienHopLe = $"""
        SELECT s.id FROM viewer_sessions s JOIN accounts a ON a.username = s.username
        WHERE s.id = $id AND s.expires_at > unixepoch() AND {QuyenAdmin}
        """;

    public string? MoPhien(string ten, string matKhau)
    {
        var taiKhoan = new KhoTaiKhoan(database);
        var daXacThuc = taiKhoan.Get(ten);
        if (daXacThuc is not { Role: AccountRole.Admin, State: AccountState.Active, MustChangePassword: false } ||
            taiKhoan.GetLoginAttempt(ten)?.LockedUntil > DateTime.Now ||
            !BamMatKhau.KiemTra(matKhau, daXacThuc.PasswordHash, daXacThuc.PasswordSalt, daXacThuc.Iterations))
            return null;

        using var ketNoi = database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = $"""
            DELETE FROM viewer_sessions WHERE expires_at <= unixepoch();
            INSERT INTO viewer_sessions(id, username, expires_at)
            SELECT $id, a.username, unixepoch() + 43200 FROM accounts a
            WHERE a.username = $ten AND a.password_hash = $hash AND {QuyenAdmin}
            RETURNING id;
            """;
        lenh.Parameters.AddWithValue("$id", Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
        lenh.Parameters.AddWithValue("$ten", daXacThuc.Username);
        lenh.Parameters.AddWithValue("$hash", daXacThuc.PasswordHash);
        return lenh.ExecuteScalar() as string;
    }

    public void DongPhien(string id)
    {
        using var ketNoi = database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM viewer_sessions WHERE id = $id;";
        lenh.Parameters.AddWithValue("$id", id);
        lenh.ExecuteNonQuery();
    }

    public bool ConQuyen(string id)
    {
        using var ketNoi = database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = PhienHopLe;
        lenh.Parameters.AddWithValue("$id", id);
        return lenh.ExecuteScalar() is not null;
    }

    public string CapVe(string id, string loai, string? maThietBi = null)
    {
        string ve = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        using var ketNoi = database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = $"""
            DELETE FROM viewer_tickets WHERE expires_at <= unixepoch();
            INSERT INTO viewer_tickets(digest, session_id, kind, device_code, expires_at)
            SELECT $bam, $id, $loai, $ma, unixepoch() + 15 WHERE EXISTS ({PhienHopLe})
            RETURNING session_id;
            """;
        lenh.Parameters.AddWithValue("$id", id);
        lenh.Parameters.AddWithValue("$bam", Bam(ve));
        lenh.Parameters.AddWithValue("$loai", loai);
        lenh.Parameters.AddWithValue("$ma", maThietBi ?? "");
        if (lenh.ExecuteScalar() is null) throw new UnauthorizedAccessException("Phiên xem đã hết hiệu lực.");
        return ve;
    }

    public string? DungVe(ThongDiep batTay)
    {
        if (batTay.Token is not { Length: 64 } ve ||
            batTay.Loai is not (LoaiThongDiep.XemManHinh or LoaiThongDiep.TheoDoiDuLieu)) return null;

        using var ketNoi = database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            DELETE FROM viewer_tickets WHERE digest = $bam AND kind = $loai
              AND device_code = $ma AND expires_at > unixepoch()
            RETURNING session_id;
            """;
        lenh.Parameters.AddWithValue("$bam", Bam(ve));
        lenh.Parameters.AddWithValue("$loai", batTay.Loai);
        lenh.Parameters.AddWithValue("$ma", batTay.DeviceCode ?? "");
        return lenh.ExecuteScalar() is string id && ConQuyen(id) ? id : null;
    }

    private static byte[] Bam(string ve) => SHA256.HashData(Encoding.UTF8.GetBytes(ve));
}
