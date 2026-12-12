using System.Text.Json;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Chỉ ghi nhớ tên đăng nhập (không bao giờ lưu mật khẩu) để điền sẵn lần sau.
/// </summary>
public static class LuuPhienDangNhap
{
    private static readonly string ThuMuc = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NetMonitorPro");

    private static readonly string Tep = Path.Combine(ThuMuc, "nguoi-dung.json");

    public static string? DocTenDangNhap()
    {
        try
        {
            if (!File.Exists(Tep))
            {
                return null;
            }

            var banGhi = JsonSerializer.Deserialize<BanGhi>(File.ReadAllText(Tep));
            return string.IsNullOrWhiteSpace(banGhi?.TenDangNhap) ? null : banGhi.TenDangNhap;
        }
        catch (IOException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static void Luu(string tenDangNhap)
    {
        try
        {
            Directory.CreateDirectory(ThuMuc);
            File.WriteAllText(Tep, JsonSerializer.Serialize(new BanGhi { TenDangNhap = tenDangNhap }));
        }
        catch (IOException)
        {
            // Ghi nhớ đăng nhập là tiện ích, lỗi đĩa không được chặn đăng nhập.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    public static void Xoa()
    {
        try
        {
            if (File.Exists(Tep))
            {
                File.Delete(Tep);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private sealed class BanGhi
    {
        public string? TenDangNhap { get; set; }
    }
}
