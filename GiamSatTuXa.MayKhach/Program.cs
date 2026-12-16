using GiamSatTuXa.MayKhach.DichVu;
using GiamSatTuXa.MayKhach.Forms;

namespace GiamSatTuXa.MayKhach;

internal static class Program
{
    [STAThread]
    private static async Task Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        bool tuKetNoi = args.Any(t => string.Equals(t, "--auto-connect", StringComparison.OrdinalIgnoreCase));
        var agent = new ClientAgent();

        // Tạo Form TRƯỚC khi KhoiDong(): Form đăng ký lắng nghe sự kiện trạng thái
        // và cảnh báo trước, không bỏ lỡ sự kiện bắn ra từ Collector/Kết nối ngay
        // sau khi khởi động.
        using var form = new FormConnection(agent);
        agent.YeuCauThoat += (_, _) => form.Close();
        form.Shown += (_, _) =>
        {
            agent.KhoiDong();
            if (agent.DaDuyet || tuKetNoi) agent.BatDauKetNoi();
        };

        Application.Run(form);
        await agent.DungAsync().ConfigureAwait(false);
    }
}
