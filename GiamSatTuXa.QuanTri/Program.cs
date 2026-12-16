using GiamSatTuXa.QuanTri;

namespace GiamSatTuXa.QuanTri;

internal static class Program
{
    internal static string PhienBan { get; } = typeof(Program).Assembly.GetName().Version!.ToString(3);

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetDefaultFont(new Font("Segoe UI", 9F));

        while (true)
        {
            using var dangNhap = new FrmDangNhap();
            if (dangNhap.ShowDialog() != DialogResult.OK || dangNhap.Phien is null)
            {
                return;
            }

            using var chinh = new FrmMain(dangNhap.Phien);
            chinh.ShowDialog();

            if (!chinh.YeuCauDangXuat)
            {
                return;
            }
        }
    }
}
