using System.Net;
using System.Net.NetworkInformation;

namespace GiamSatTuXa.DungChung.DichVu;

public static class DiaChiMayChu
{
    public static IReadOnlyList<IPAddress> LayDanhSach()
    {
        try
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(card => card.OperationalStatus == OperationalStatus.Up)
                .SelectMany(card => card.GetIPProperties().UnicastAddresses)
                .Select(a => a.Address)
                .Where(ip => !ip.Equals(IPAddress.Any) && !ip.Equals(IPAddress.IPv6Any))
                .Distinct()
                .OrderBy(ip => ip.AddressFamily)
                .ToArray();
        }
        catch (NetworkInformationException)
        {
            return Array.Empty<IPAddress>();
        }
    }

    public static string? KiemTra(string diaChi, int duLieu, int manHinh, int xem)
    {
        if (!IPAddress.TryParse(diaChi, out var ip) || !LayDanhSach().Contains(ip))
            return "Chọn địa chỉ IP đang được gán cho máy chủ.";

        int[] cong = { duLieu, manHinh, xem };
        if (cong.Any(p => p is < 1 or > 65535) || cong.Distinct().Count() != cong.Length)
            return "Ba cổng TCP dữ liệu, màn hình và xem phải khác nhau và nằm trong khoảng 1–65535.";

        return null;
    }
}
