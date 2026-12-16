using System.Text;
using GiamSatTuXa.DungChung.DichVu;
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

        // Khi không truyền --host/--data-port/--screen-port: tự đọc địa chỉ Server
        // đang nghe từ server_status trong DB (khi Server còn heartbeat), đúng như
        // Quản trị. Truyền tay vẫn thắng để chạy Server ở máy/cổng khác.
        ServerInfoRecord mayChuDb = DocMayChuTuDb(tuyChon);
        string mayChu = DocChuoi(args, "--host", mayChuDb.Address);
        int congDuLieu = DocSo(args, "--data-port", mayChuDb.DataPort);
        int congManHinh = DocSo(args, "--screen-port", mayChuDb.ScreenPort);

        Console.WriteLine("NetMonitorPro Client Simulator");
        Console.WriteLine($"Server: {mayChu}:{congDuLieu} (data), {mayChu}:{congManHinh} (screen)" +
            (mayChuDb.Running ? " [đọc từ DB]" : " [dùng mặc định appsettings.json]"));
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

    /// <summary>
    /// Địa chỉ Server đang nghe, đọc từ server_status trong DB dùng chung.
    /// DB chưa có/không đọc được (Server chưa chạy lần nào) thì trả mặc định từ
    /// appsettings.json — KhoDuLieuGiamSat.Get đã lo phần heartbeat/fallback này.
    /// </summary>
    private static ServerInfoRecord DocMayChuTuDb(UngDungOptions tuyChon)
    {
        try
        {
            KhoDuLieu kho = KhoDuLieu.Mo(tuyChon.DatabasePath);
            return kho.GiamSat.Get(tuyChon.ServerAddress, tuyChon.DataPort, tuyChon.ScreenPort);
        }
        catch (Exception)
        {
            return new ServerInfoRecord(tuyChon.ServerAddress, tuyChon.DataPort, tuyChon.ScreenPort,
                false, string.Empty, DateTime.MinValue);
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
