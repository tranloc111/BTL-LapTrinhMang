using System.Text.Json;

namespace GiamSatTuXa.MayKhach.Config;

/// <summary>Cấu hình cục bộ của Client Agent: IP, cổng, GUID thiết bị và token ghép nối.</summary>
public sealed class CauHinhClient
{
    public string IpAddress { get; set; } = "127.0.0.1";

    public int DataPort { get; set; } = 9100;

    public int ScreenPort { get; set; } = 9101;

    public string MachineCode { get; set; } = string.Empty;

    public string DeviceCode { get; set; } = string.Empty;

    public string PairingToken { get; set; } = string.Empty;

    public string MaYeuCau { get; set; } = string.Empty;

    public int ChuKyGuiGiay { get; set; } = 1;

    public bool DaDuyet =>
        !string.IsNullOrWhiteSpace(DeviceCode) && !string.IsNullOrWhiteSpace(PairingToken);
}

/// <summary>Đọc/ghi cấu hình vào LocalApplicationData. File không lưu mật khẩu hay nội dung gõ.</summary>
public sealed class KhoCauHinhClient
{
    private static readonly JsonSerializerOptions TuyChon = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _tep;

    public KhoCauHinhClient()
    {
        string thuMuc = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NetMonitorPro",
            "ClientAgent");
        Directory.CreateDirectory(thuMuc);
        _tep = Path.Combine(thuMuc, "cau-hinh.json");
    }

    public CauHinhClient Doc()
    {
        CauHinhClient macDinh = MacDinh();
        if (!File.Exists(_tep))
        {
            return macDinh;
        }

        try
        {
            return JsonSerializer.Deserialize<CauHinhClient>(File.ReadAllText(_tep), TuyChon) ?? macDinh;
        }
        catch (IOException)
        {
            return macDinh;
        }
        catch (JsonException)
        {
            return macDinh;
        }
    }

    public void Luu(CauHinhClient cauHinh)
    {
        try
        {
            File.WriteAllText(_tep, JsonSerializer.Serialize(cauHinh, TuyChon));
        }
        catch (IOException)
        {
            // Không làm dừng Agent nếu không ghi được cấu hình; phiên hiện tại vẫn chạy.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private static CauHinhClient MacDinh()
    {
        var options = GiamSatTuXa.DungChung.MoHinh.CauHinhUngDung.Doc();
        return new CauHinhClient
        {
            IpAddress = options.ServerAddress,
            DataPort = options.DataPort,
            ScreenPort = options.ScreenPort
        };
    }
}
