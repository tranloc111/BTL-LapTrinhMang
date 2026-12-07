using System.Text;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Simulator;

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
        int soClient = DocSo(args, "--count", 5);
        string mayChu = DocChuoi(args, "--host", tuyChon.ServerAddress);
        int congDuLieu = DocSo(args, "--data-port", tuyChon.DataPort);
        int congManHinh = DocSo(args, "--screen-port", tuyChon.ScreenPort);

        Console.WriteLine("NetMonitorPro Client Simulator");
        Console.WriteLine($"Server: {mayChu}:{congDuLieu} (data), {mayChu}:{congManHinh} (screen)");
        Console.WriteLine($"Số Client giả lập: {soClient}");
        Console.WriteLine("Các thiết bị mới vào hàng chờ. Mở NetMonitorPro → Ghép nối → duyệt để dữ liệu bắt đầu chảy.");
        Console.WriteLine("Nhấn Ctrl+C để dừng simulator.\n");

        using var huyBo = new CancellationTokenSource();
        Console.CancelKeyPress += (_, suKien) =>
        {
            suKien.Cancel = true;
            huyBo.Cancel();
        };

        Task[] cacClient = Enumerable.Range(1, Math.Clamp(soClient, 1, 100))
            .Select(i => new SimulatorClient(i, mayChu, congDuLieu, congManHinh).ChayAsync(huyBo.Token))
            .ToArray();

        try
        {
            await Task.WhenAll(cacClient).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private static int DocSo(string[] args, string co, int macDinh)
    {
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (string.Equals(args[i], co, StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(args[i + 1], out int giaTri))
            {
                return giaTri;
            }
        }

        return macDinh;
    }

    private static string DocChuoi(string[] args, string co, string macDinh)
    {
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (string.Equals(args[i], co, StringComparison.OrdinalIgnoreCase))
            {
                return args[i + 1];
            }
        }

        return macDinh;
    }
}
