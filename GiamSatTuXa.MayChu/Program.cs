using System.Text;
using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayChu.Networking;
using GiamSatTuXa.MayChu.NhatKy;

namespace GiamSatTuXa.MayChu;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch (IOException)
        {
        }

        UngDungOptions tuyChon = CauHinhUngDung.Doc();
        string? duongDanCoSo = args.Length > 0 ? args[0] : null;

        if (!string.IsNullOrWhiteSpace(duongDanCoSo))
        {
            tuyChon = new UngDungOptions
            {
                DatabasePath = duongDanCoSo,
                ServerAddress = tuyChon.ServerAddress,
                DataPort = tuyChon.DataPort,
                ScreenPort = tuyChon.ScreenPort,
                LogDirectory = tuyChon.LogDirectory
            };
        }

        KhoDuLieu kho = KhoDuLieu.Mo(tuyChon.DatabasePath);
        var nhatKy = new GhiNhatKyMayChu(tuyChon.LogDirectory, kho.NhatKy);
        var mayChu = new MayChuTcp(tuyChon, kho, nhatKy);

        using var huyBo = new CancellationTokenSource();
        Console.CancelKeyPress += (_, suKien) =>
        {
            suKien.Cancel = true;
            huyBo.Cancel();
        };

        Console.WriteLine("NetMonitorPro Server (GiamSatTuXa.MayChu). Nhấn Ctrl+C để dừng.");
        Console.WriteLine($"Lắng nghe: 0.0.0.0:{tuyChon.DataPort} (data), " +
                          $"0.0.0.0:{tuyChon.ScreenPort} (screen) — mọi giao diện mạng; " +
                          $"máy khách dùng IP LAN của máy chủ.");
        Console.WriteLine($"CSDL: {tuyChon.DatabasePath}");
        Console.WriteLine();

        try
        {
            await mayChu.ChayAsync(huyBo.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception loi)
        {
            nhatKy.Loi("Máy chủ dừng do lỗi không khôi phục được.", loi);
            Environment.ExitCode = 1;
        }
    }
}
