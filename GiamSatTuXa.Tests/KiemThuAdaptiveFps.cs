using GiamSatTuXa.MayKhach.Networking;

namespace GiamSatTuXa.Tests;

internal static class KiemThuAdaptiveFps
{
    public static void HaKhiCpuCao()
    {
        var dieuTiet = new DieuTietFps();
        DateTime t0 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        That(dieuTiet.DanhGia(t0, 10, 90, 50) == CheDoVideo.Cao, "Mẫu đầu tiên chưa đủ lâu để hạ.");
        That(dieuTiet.DanhGia(t0.AddSeconds(2.9), 10, 90, 50) == CheDoVideo.Cao, "Chưa đủ 3 giây thì chưa hạ.");
        That(dieuTiet.DanhGia(t0.AddSeconds(3), 10, 90, 50) == CheDoVideo.TietKiem, "CPU cao 3 giây phải hạ xuống 30 FPS.");
    }

    public static void HaKhiRamCao()
    {
        var dieuTiet = new DieuTietFps();
        DateTime t0 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        dieuTiet.DanhGia(t0, 10, 20, 95);
        dieuTiet.DanhGia(t0.AddSeconds(1), 10, 20, 95);
        That(dieuTiet.DanhGia(t0.AddSeconds(3), 10, 20, 95) == CheDoVideo.TietKiem, "RAM cao 3 giây phải hạ.");
    }

    public static void HaKhiGuiCham()
    {
        var dieuTiet = new DieuTietFps();
        DateTime t0 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        dieuTiet.DanhGia(t0, 120, 20, 20);
        That(dieuTiet.DanhGia(t0.AddSeconds(2), 120, 20, 20) == CheDoVideo.Cao, "Chưa đủ 3 giây.");
        That(dieuTiet.DanhGia(t0.AddSeconds(3), 120, 20, 20) == CheDoVideo.TietKiem, "Gửi khung chậm >80ms trong 3 giây phải hạ.");
    }

    public static void KhongHaKhiXenKe()
    {
        var dieuTiet = new DieuTietFps();
        DateTime t0 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        dieuTiet.DanhGia(t0, 120, 20, 20);
        dieuTiet.DanhGia(t0.AddSeconds(2), 120, 20, 20);
        dieuTiet.DanhGia(t0.AddSeconds(2.5), 10, 20, 20);
        dieuTiet.DanhGia(t0.AddSeconds(3), 120, 20, 20);
        That(dieuTiet.DanhGia(t0.AddSeconds(5.9), 120, 20, 20) == CheDoVideo.Cao, "Mẫu tốt xen ngang phải reset bộ đếm.");
        That(dieuTiet.DanhGia(t0.AddSeconds(6), 120, 20, 20) == CheDoVideo.TietKiem, "Xấu liên tục từ mốc mới đủ 3 giây mới hạ.");
    }

    public static void NangLaiKhiTotDuLau()
    {
        var dieuTiet = new DieuTietFps();
        DateTime t0 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        dieuTiet.DanhGia(t0, 120, 20, 20);
        That(dieuTiet.DanhGia(t0.AddSeconds(3), 120, 20, 20) == CheDoVideo.TietKiem, "Phải hạ trước.");
        That(dieuTiet.DanhGia(t0.AddSeconds(4), 10, 20, 20) == CheDoVideo.TietKiem, "Chưa đủ 15 giây tốt.");
        That(dieuTiet.DanhGia(t0.AddSeconds(18.9), 10, 20, 20) == CheDoVideo.TietKiem, "Chưa đủ 15 giây tốt.");
        That(dieuTiet.DanhGia(t0.AddSeconds(19), 10, 20, 20) == CheDoVideo.Cao, "Tốt 15 giây phải nâng lại 60 FPS.");
    }

    public static void DatLaiXoaBoDem()
    {
        var dieuTiet = new DieuTietFps();
        DateTime t0 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        dieuTiet.DanhGia(t0, 120, 20, 20);
        dieuTiet.DanhGia(t0.AddSeconds(3), 120, 20, 20);
        That(dieuTiet.CheDo == CheDoVideo.TietKiem, "Đang tiết kiệm.");
        dieuTiet.DanhGia(t0.AddSeconds(4), 10, 20, 20);
        dieuTiet.DatLai(CheDoVideo.Cao);
        That(dieuTiet.CheDo == CheDoVideo.Cao, "DatLai phải đặt đúng chế độ.");
        That(dieuTiet.DanhGia(t0.AddSeconds(5), 10, 20, 20) == CheDoVideo.Cao, "Sau DatLai, tốt ngắn không đổi.");
    }

    private static void That(bool dieuKien, string thongBao)
    {
        if (!dieuKien) throw new InvalidOperationException(thongBao);
    }
}
