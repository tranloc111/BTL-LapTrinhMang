using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Điểm truy cập duy nhất của Controller tới CSDL dùng chung. Mọi repository/provider
/// được lấy từ đây; UI không được mở kết nối SQLite hay viết SQL trực tiếp.
/// </summary>
internal static class KhoDichVuDungChung
{
    private static readonly Lazy<KhoDuLieu> KhoLazy = new(() => KhoDuLieu.Mo());
    private static readonly Lazy<IDashboardDataProvider> DashboardLazy = new(() =>
        new DashboardDataProvider(
            Kho.ThietBi,
            Kho.GiamSat,
            Kho.GiamSat,
            Kho.GiamSat,
            Kho.GiamSat,
            Kho.GiamSat,
            Kho.CauHinh));

    private static readonly Lazy<IDeviceDataProvider> ThietBiLazy = new(() =>
        new DeviceDataProvider(Kho.ThietBi, Kho.GiamSat));

    public static KhoDuLieu Kho => KhoLazy.Value;

    public static IDashboardDataProvider Dashboard => DashboardLazy.Value;

    public static IDeviceDataProvider ThietBi => ThietBiLazy.Value;

    private static string? _phienXem;

    public static void MoPhienXem(string ten, string matKhau)
    {
        DongPhienXem();
        Volatile.Write(ref _phienXem, Kho.PhienXem.MoPhien(ten, matKhau));
    }

    public static void DongPhienXem()
    {
        string? phien = Interlocked.Exchange(ref _phienXem, null);
        if (phien is not null) Kho.PhienXem.DongPhien(phien);
    }

    public static ThongDiep TaoBatTayXem(string loai, string? maThietBi = null)
    {
        string phien = Volatile.Read(ref _phienXem) ?? throw new UnauthorizedAccessException();
        return new ThongDiep
        {
            Loai = loai,
            DeviceCode = maThietBi,
            Token = Kho.PhienXem.CapVe(phien, loai, maThietBi)
        };
    }

    public static byte[]? LayAnhDuPhong(string maThietBi) =>
        Volatile.Read(ref _phienXem) is string phien && Kho.PhienXem.ConQuyen(phien)
            ? Kho.GiamSat.GetLatestFrame(maThietBi) : null;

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
