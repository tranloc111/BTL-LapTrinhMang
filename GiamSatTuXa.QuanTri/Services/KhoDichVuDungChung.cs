using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Điểm truy cập duy nhất của Controller tới CSDL dùng chung. Mọi repository/provider
/// được lấy từ đây; UI không được mở kết nối SQLite hay viết SQL trực tiếp.
/// </summary>
internal static class KhoDichVuDungChung
{
    public static string DiaChiMayChu { get; } = CauHinhUngDung.Doc().ServerAddress;

    private static readonly Lazy<KhoDuLieu> KhoLazy = new(() => KhoDuLieu.Mo());
    private static readonly Lazy<IDashboardDataProvider> DashboardLazy = new(() =>
        new DashboardDataProvider(
            Kho.ThietBi,
            Kho.GiamSat,
            Kho.GiamSat,
            Kho.GiamSat,
            Kho.GiamSat,
            Kho.GiamSat,
            Kho.CauHinh.Get(),
            DiaChiMayChu));

    private static readonly Lazy<IDeviceDataProvider> ThietBiLazy = new(() =>
        new DeviceDataProvider(Kho.ThietBi, Kho.GiamSat));

    public static KhoDuLieu Kho => KhoLazy.Value;

    public static IDashboardDataProvider Dashboard => DashboardLazy.Value;

    public static IDeviceDataProvider ThietBi => ThietBiLazy.Value;

    public static void GhiThaoTac(
        string noiDung,
        string nguoiThucHien,
        string? vaiTro = null,
        string? thietBi = null,
        string nhom = "ThaoTacQuanTri",
        string ketQua = "Thành công")
    {
        try
        {
            Kho.NhatKy.Insert(
                "Information",
                "Dashboard",
                noiDung,
                string.IsNullOrWhiteSpace(nguoiThucHien) ? "system" : nguoiThucHien,
                vaiTro,
                thietBi ?? "—",
                nhom,
                ketQua,
                mandatory: true);
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            // Nhật ký là bắt buộc nhưng lỗi CSDL tạm thời không được làm sập UI.
        }
    }
}
