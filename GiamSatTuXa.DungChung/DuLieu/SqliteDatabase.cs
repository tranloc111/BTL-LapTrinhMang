using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.DungChung.DuLieu;

/// <summary>
/// Kết nối SQLite dùng chung. Bật WAL và busy_timeout để Server ghi trong lúc
/// Controller đọc mà không bị khóa chéo giữa hai tiến trình.
/// </summary>
public sealed class SqliteDatabase
{
    public SqliteDatabase(string duongDan)
    {
        if (string.IsNullOrWhiteSpace(duongDan))
        {
            throw new ArgumentException("Đường dẫn cơ sở dữ liệu không được để trống.", nameof(duongDan));
        }

        DuongDan = Path.GetFullPath(duongDan);
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = DuongDan,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared,
            Pooling = true,
            DefaultTimeout = 5
        };

        ChuoiKetNoi = builder.ToString();
    }

    public string DuongDan { get; }

    public string ChuoiKetNoi { get; }

    public SqliteConnection MoKetNoi()
    {
        var ketNoi = new SqliteConnection(ChuoiKetNoi);
        ketNoi.Open();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "PRAGMA busy_timeout = 5000; PRAGMA foreign_keys = ON;";
        lenh.ExecuteNonQuery();
        return ketNoi;
    }

    public void KhoiTaoWal()
    {
        string? thuMuc = Path.GetDirectoryName(DuongDan);
        if (!string.IsNullOrWhiteSpace(thuMuc))
        {
            Directory.CreateDirectory(thuMuc);
        }

        using SqliteConnection ketNoi = MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "PRAGMA journal_mode = WAL; PRAGMA synchronous = NORMAL;";
        lenh.ExecuteNonQuery();
    }
}

/// <summary>Hàm đọc/ghi SQLite an toàn cho dữ liệu nullable và DateTime.</summary>
public static class SqliteData
{
    // Dùng cùng LIKE ... ESCAPE '!' để tìm đúng chuỗi người dùng nhập.
    internal static object MauTimKiem(string? tuKhoa) => string.IsNullOrWhiteSpace(tuKhoa)
        ? DBNull.Value
        : "%" + tuKhoa.Trim().Replace("!", "!!").Replace("%", "!%").Replace("_", "!_") + "%";

    public static string Iso(DateTime thoiGian) =>
        thoiGian.Kind == DateTimeKind.Utc
            ? thoiGian.ToString("o")
            : thoiGian.ToUniversalTime().ToString("o");

    public static DateTime DocThoiGian(object? giaTri, DateTime? macDinh = null)
    {
        if (giaTri is null || giaTri is DBNull)
        {
            return macDinh ?? DateTime.Now;
        }

        string chuoi = Convert.ToString(giaTri) ?? string.Empty;
        if (DateTime.TryParse(chuoi, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime thoiGian))
        {
            return thoiGian.Kind == DateTimeKind.Utc ? thoiGian.ToLocalTime() : thoiGian;
        }

        return macDinh ?? DateTime.Now;
    }

    public static DateTime? DocThoiGianKhongBatBuoc(object? giaTri)
    {
        if (giaTri is null || giaTri is DBNull)
        {
            return null;
        }

        string chuoi = Convert.ToString(giaTri) ?? string.Empty;
        if (string.IsNullOrWhiteSpace(chuoi))
        {
            return null;
        }

        return DateTime.TryParse(chuoi, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime thoiGian)
            ? thoiGian.Kind == DateTimeKind.Utc ? thoiGian.ToLocalTime() : thoiGian
            : null;
    }

    public static string Chuoi(object? giaTri, string macDinh = "") =>
        giaTri is null || giaTri is DBNull ? macDinh : Convert.ToString(giaTri) ?? macDinh;

    public static int SoNguyen(object? giaTri, int macDinh = 0) =>
        giaTri is null || giaTri is DBNull ? macDinh : Convert.ToInt32(giaTri);

    public static long SoNguyenDai(object? giaTri, long macDinh = 0) =>
        giaTri is null || giaTri is DBNull ? macDinh : Convert.ToInt64(giaTri);

    public static double SoThuc(object? giaTri, double macDinh = 0) =>
        giaTri is null || giaTri is DBNull ? macDinh : Convert.ToDouble(giaTri);

    public static bool Co(object? giaTri) =>
        giaTri is not null && giaTri is not DBNull && Convert.ToInt32(giaTri) != 0;

    public static byte[]? Blob(object? giaTri) =>
        giaTri is byte[] bytes ? bytes : null;
}
