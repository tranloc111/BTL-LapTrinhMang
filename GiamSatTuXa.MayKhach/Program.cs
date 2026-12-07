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
        var form = new FormConnection(agent);
        using var context = new ApplicationContext();
        agent.YeuCauThoat += (_, _) => context.ExitThread();

        agent.KhoiDong();

        if (agent.DaDuyet || tuKetNoi)
        {
            // Có GUID từ lần trước (hoặc chế độ tự kết nối để test): chạy nền.
            agent.BatDauKetNoi();
            form.Hide();
        }
        else
        {
            context.MainForm = form;
        }

        Application.Run(context);
        await agent.DungAsync().ConfigureAwait(false);
    }
}
