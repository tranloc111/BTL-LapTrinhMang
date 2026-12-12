using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayChu.NhatKy;

/// <summary>
/// Ghi nhật ký máy chủ ra console và tệp theo ngày. Các sự kiện quản trị/bảo mật
/// luôn được ghi thêm vào bảng audit_logs của CSDL dùng chung.
/// </summary>
public sealed class GhiNhatKyMayChu
{
    private readonly object _khoa = new();
    private readonly string _thuMuc;
    private readonly IAuditLogRepository? _nhatKy;

    public GhiNhatKyMayChu(string thuMuc, IAuditLogRepository? nhatKy = null)
    {
        _thuMuc = string.IsNullOrWhiteSpace(thuMuc) ? "nhat-ky" : thuMuc;
        _nhatKy = nhatKy;
    }

    public void ThongTin(string noiDung, string nguon = "Server", string? thietBi = null) =>
        Ghi("INFO", noiDung, nguon, thietBi, "Hệ thống", false);

    public void CanhBao(string noiDung, string nguon = "Server", string? thietBi = null) =>
        Ghi("WARN", noiDung, nguon, thietBi, "Hệ thống", false);

    public void Loi(string noiDung, Exception? loi = null, string nguon = "Server", string? thietBi = null)
    {
        string thongDiep = loi is null ? noiDung : $"{noiDung} | {loi.GetType().Name}: {loi.Message}";
        Ghi("ERROR", thongDiep, nguon, thietBi, "Hệ thống", true);
    }

    /// <summary>Sự kiện ghép nối, thu hồi, kết nối: luôn vào nhật ký quản trị bắt buộc.</summary>
    public void SuKienQuanTri(
        string noiDung,
        string nguon,
        string nguoiThucHien,
        string? vaiTro,
        string? thietBi,
        string nhom,
        string ketQua = "Thành công")
    {
        Ghi("INFO", noiDung, nguon, thietBi, nhom, true, nguoiThucHien, vaiTro, ketQua);
    }

    private void Ghi(
        string muc,
        string noiDung,
        string nguon,
        string? thietBi,
        string nhom,
        bool batBuoc,
        string nguoiThucHien = "server",
        string? vaiTro = "Server",
        string ketQua = "Thành công")
    {
        if (string.IsNullOrWhiteSpace(noiDung))
        {
            return;
        }

        DateTime now = DateTime.Now;
        string dong = $"{now:HH:mm:ss} [{muc}] {nguon}: {noiDung}";

        lock (_khoa)
        {
            ConsoleColor mau = muc switch
            {
                "ERROR" => ConsoleColor.Red,
                "WARN" => ConsoleColor.Yellow,
                "INFO" when batBuoc => ConsoleColor.Cyan,
                _ => ConsoleColor.Gray
            };

            ConsoleColor cu = Console.ForegroundColor;
            Console.ForegroundColor = mau;
            Console.WriteLine(dong);
            Console.ForegroundColor = cu;

            try
            {
                Directory.CreateDirectory(_thuMuc);
                string tep = Path.Combine(_thuMuc, $"may-chu-{now:yyyyMMdd}.log");
                File.AppendAllText(tep, dong + Environment.NewLine);
            }
            catch (IOException)
            {
                // Không để lỗi ghi tệp làm dừng máy chủ; console vẫn đã có bản ghi.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        if (batBuoc && _nhatKy is not null)
        {
            try
            {
                _nhatKy.Insert(
                    muc == "ERROR" ? "Error" : muc == "WARN" ? "Warning" : "Information",
                    nguon,
                    noiDung,
                    nguoiThucHien,
                    vaiTro,
                    thietBi ?? "—",
                    nhom,
                    ketQua,
                    mandatory: true);
            }
            catch (Microsoft.Data.Sqlite.SqliteException loi)
            {
                lock (_khoa)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[AUDIT-FAIL] {loi.Message}");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
            }
        }
    }
}
