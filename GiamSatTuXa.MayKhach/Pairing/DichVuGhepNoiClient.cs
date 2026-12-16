using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayKhach.Config;

namespace GiamSatTuXa.MayKhach.Pairing;

/// <summary>
/// Chuẩn bị thông tin máy gửi Server lần đầu và áp dụng phản hồi ghép nối.
/// GUID/token do Server cấp sau khi Admin duyệt được lưu vào cấu hình cục bộ.
/// </summary>
public sealed class DichVuGhepNoiClient
{
    private readonly KhoCauHinhClient _khoCauHinh;

    public DichVuGhepNoiClient(KhoCauHinhClient khoCauHinh)
    {
        _khoCauHinh = khoCauHinh;
    }

    public ThongTinDangKy TaoThongTinMay(string ipTuXa)
    {
        CauHinhClient cauHinh = _khoCauHinh.Doc();
        string maMay = string.IsNullOrWhiteSpace(cauHinh.MachineCode)
            ? TaoMaMay()
            : cauHinh.MachineCode;

        cauHinh.MachineCode = maMay;
        _khoCauHinh.Luu(cauHinh);

        return new ThongTinDangKy
        {
            MachineCode = maMay,
            MachineName = Environment.MachineName,
            IpAddress = ipTuXa,
            OsName = "Windows",
            OsVersion = Environment.OSVersion.Version.ToString(),
            OsArch = Environment.Is64BitOperatingSystem ? "x64 (64-bit)" : "x86 (32-bit)",
            WindowsUser = Environment.UserName
        };
    }

    public bool ApDungPhanHoi(ThongDiep phanHoi, CauHinhClient cauHinh)
    {
        if (phanHoi is null)
        {
            return false;
        }

        bool thayDoi = false;
        if (!string.IsNullOrWhiteSpace(phanHoi.MaYeuCau) && phanHoi.MaYeuCau != cauHinh.MaYeuCau)
        {
            cauHinh.MaYeuCau = phanHoi.MaYeuCau;
            thayDoi = true;
        }

        if (phanHoi.ChuKyGuiGiay >= 1 && phanHoi.ChuKyGuiGiay != cauHinh.ChuKyGuiGiay)
        {
            cauHinh.ChuKyGuiGiay = phanHoi.ChuKyGuiGiay;
            thayDoi = true;
        }

        if (phanHoi.TrangThai == "approved" &&
            !string.IsNullOrWhiteSpace(phanHoi.DeviceCode) &&
            !string.IsNullOrWhiteSpace(phanHoi.Token))
        {
            cauHinh.DeviceCode = phanHoi.DeviceCode;
            cauHinh.PairingToken = phanHoi.Token;
            thayDoi = true;
        }

        if (phanHoi.TrangThai is "rejected" or "revoked")
        {
            cauHinh.DeviceCode = string.Empty;
            cauHinh.PairingToken = string.Empty;
            cauHinh.MaYeuCau = string.Empty;
            thayDoi = true;
        }

        if (thayDoi)
        {
            _khoCauHinh.Luu(cauHinh);
        }

        return cauHinh.DaDuyet;
    }

    public void DatLai(CauHinhClient cauHinh)
    {
        cauHinh.DeviceCode = string.Empty;
        cauHinh.PairingToken = string.Empty;
        cauHinh.MaYeuCau = string.Empty;
        _khoCauHinh.Luu(cauHinh);
    }

    private static string TaoMaMay()
    {
        string chuoi = Environment.MachineName + Environment.UserName + Environment.ProcessPath;
        return "CLIENT-" + Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(chuoi)))[..12];
    }
}
