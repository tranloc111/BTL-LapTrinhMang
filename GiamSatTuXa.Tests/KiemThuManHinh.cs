using System.Net;
using System.Net.Sockets;
using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayChu.Networking;
using GiamSatTuXa.MayChu.NhatKy;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.Tests;

internal static class KiemThuManHinh
{
    private static readonly byte[] Jpeg = { 0xFF, 0xD8, 0xFF, 0xD9 };

    public static async Task KiemTraH264Async()
    {
        byte[] khoa = { 0, 0, 0, 1, 9, 0x10, 0, 0, 1, 0x67, 0x12, 0, 0, 1, 0x68, 0x13, 0, 0, 1, 0x65, 0x14 };
        byte[] phuThuoc = { 0, 0, 1, 9, 0x30, 0, 0, 0, 1, 0x41, 0x15 };
        byte[] day = khoa.Concat(phuThuoc).Concat(khoa).ToArray();
        foreach (int kichThuoc in new[] { 1, 2, 3, 4, 7, 65536 })
        {
            using var stream = new LuongChiaNho(day, kichThuoc);
            var khung = new List<byte[]>();
            await foreach (byte[] frame in H264AnnexB.DocKhungAsync(stream)) khung.Add(frame);
            That(khung.Count == 3 && khung[0].SequenceEqual(khoa) && khung[1].SequenceEqual(phuThuoc)
                && khung[2].SequenceEqual(khoa), "Tách access unit phải đúng dù start code bị chia nhỏ qua pipe.");
        }
        var hub = new TrungTamKhungManHinh();
        var phien = hub.BatDau("TEST", new ThongDiep { CodecManHinh = H264AnnexB.Codec });
        var nghe = phien.DangKy();
        phien.Gui(phuThuoc);
        That(!nghe.Kenh.Reader.TryRead(out _), "Người mới xem phải chờ IDR.");
        phien.Gui(khoa);
        That(nghe.Kenh.Reader.TryRead(out byte[]? doc) && doc.SequenceEqual(khoa), "IDR phải chứa SPS/PPS để bắt đầu giải mã.");
        // Hàng đợi sâu 16 khung (cho phép UI bận vài chục mili giây): phải tràn mới bỏ hàng.
        for (int i = 0; i < 17; i++) phien.Gui(phuThuoc);
        That(!nghe.Kenh.Reader.TryRead(out _), "Hàng đợi đầy phải bỏ cả chuỗi tham chiếu.");
        phien.Gui(phuThuoc);
        That(!nghe.Kenh.Reader.TryRead(out _), "Không phát tiếp P-frame sau khi mất khung tham chiếu.");
        phien.Gui(khoa);
        That(nghe.Kenh.Reader.TryRead(out _), "Phải phục hồi ở IDR tiếp theo.");
        var moi = hub.BatDau("TEST", new ThongDiep { CodecManHinh = H264AnnexB.Codec });
        That(!hub.KetThuc("TEST", phien) && ReferenceEquals(hub.Tim("TEST"), moi),
            "Stream cũ đóng không được đóng stream vừa nối lại.");
        That(nghe.Kenh.Reader.Completion.IsCompleted, "Ngắt stream phải đóng người xem và bỏ ảnh cũ.");
    }

    private sealed class LuongChiaNho(byte[] data, int toiDa) : MemoryStream(data)
    {
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            base.ReadAsync(buffer[..Math.Min(toiDa, buffer.Length)], cancellationToken);
    }

    public static void KiemTraAnhCu()
    {
        using var duLieu = new DuLieuThu();
        KhoDuLieu kho = duLieu.Kho;
        string ma = TaoThietBi(kho);
        kho.ThietBi.UpsertFromTelemetry(ThongSo(ma), true);
        string phien = kho.GiamSat.OpenSession(ma, "admin");
        kho.GiamSat.InsertFrame(ma, DateTime.Now.AddMinutes(-1), Jpeg);
        That(kho.GiamSat.GetLatestFrame(ma) is null, "Không được lấy ảnh của phiên trước.");
        kho.GiamSat.InsertFrame(ma, DateTime.Now, Jpeg);
        That(kho.GiamSat.GetLatestFrame(ma)?.SequenceEqual(Jpeg) == true, "Phải đọc được ảnh phiên đang hoạt động.");
        kho.ThietBi.MarkDisconnected(ma);
        That(kho.GiamSat.GetLatestFrame(ma) is null, "Máy Offline không được trả ảnh cũ dù phiên còn Sharing.");
        That(kho.GiamSat.EndSharingSessionsOfOfflineDevices() == 1, "Phải đóng phiên còn treo của máy Offline.");
        kho.ThietBi.UpsertFromTelemetry(ThongSo(ma), true);
        That(kho.GiamSat.GetLatestFrame(ma) is null, "Máy nối lại không được hiển thị ảnh của phiên đã kết thúc.");
        That(kho.GiamSat.GetSessions().Single(p => p.Id == phien).EndedAt is not null, "Phải lưu thời gian kết thúc.");
    }

    public static async Task KiemTraNgatKetNoiAsync()
    {
        using var duLieu = new DuLieuThu();
        KhoDuLieu kho = duLieu.Kho;
        var tuyChon = new UngDungOptions
        {
            DataPort = CongTrong(), ScreenPort = CongTrong(), ViewPort = CongTrong(),
            DatabasePath = kho.Database.DuongDan, LogDirectory = duLieu.ThuMuc
        };
        var mayChu = new MayChuTcp(tuyChon, kho, new GhiNhatKyMayChu(duLieu.ThuMuc));
        using var huyBo = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        Task chay = mayChu.ChayAsync(huyBo.Token);
        try
        {
            foreach (bool dotNgot in new[] { false, true })
            {
                string ma = TaoThietBi(kho);
                string token = kho.ThietBi.GetPairingToken(ma)!;
                using var duLieu1 = new TcpClient();
                await duLieu1.ConnectAsync(IPAddress.Loopback, tuyChon.DataPort, huyBo.Token);
                await GuiThongSoAsync(duLieu1, ma, token, huyBo.Token);
                using var duLieu2 = new TcpClient();
                await duLieu2.ConnectAsync(IPAddress.Loopback, tuyChon.DataPort, huyBo.Token);
                await GuiThongSoAsync(duLieu2, ma, token, huyBo.Token);
                duLieu1.Dispose();
                await Task.Delay(100, huyBo.Token);
                That(kho.ThietBi.GetDevice(ma)?.State == DeviceState.Online,
                    "Kết nối cũ đóng không được đánh Offline kết nối mới của cùng thiết bị.");

                using var manHinh = new TcpClient();
                await manHinh.ConnectAsync(IPAddress.Loopback, tuyChon.ScreenPort, huyBo.Token);
                await XuLyGoiTinTcp.GuiJsonAsync(manHinh.GetStream(), new ThongDiep
                {
                    Loai = LoaiThongDiep.ManHinh, Token = token, NguoiDung = "tester", DoPhanGiai = "1920 x 1080"
                }, huyBo.Token);
                ThongDiep? batTay = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(manHinh.GetStream(), huyBo.Token);
                That(batTay?.ThanhCong == true, "Bắt tay màn hình phải thành công.");
                await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(manHinh.GetStream(), Jpeg, huyBo.Token);
                await ChoAsync(() => kho.GiamSat.GetSessions().Any(p => p.DeviceCode == ma && p.State == ScreenSessionState.Sharing));
                if (dotNgot)
                {
                    manHinh.Client.LingerState = new LingerOption(true, 0);
                    duLieu2.Client.LingerState = new LingerOption(true, 0);
                }
                manHinh.Dispose();
                duLieu2.Dispose();
                await ChoAsync(() => kho.ThietBi.GetDevice(ma)?.State == DeviceState.Offline
                    && kho.GiamSat.GetSessions().Where(p => p.DeviceCode == ma)
                        .All(p => p.State == ScreenSessionState.Ended && p.EndedAt is not null));
                That(kho.GiamSat.GetLatestFrame(ma) is null, "Client đóng không được giữ ảnh trực tiếp.");
            }

            string maVideo = TaoThietBi(kho);
            string tokenVideo = kho.ThietBi.GetPairingToken(maVideo)!;
            using var dataVideo = new TcpClient();
            await dataVideo.ConnectAsync(IPAddress.Loopback, tuyChon.DataPort, huyBo.Token);
            await GuiThongSoAsync(dataVideo, maVideo, tokenVideo, huyBo.Token);
            using var phatVideo = new TcpClient { NoDelay = true };
            await phatVideo.ConnectAsync(IPAddress.Loopback, tuyChon.ScreenPort, huyBo.Token);
            await XuLyGoiTinTcp.GuiJsonAsync(phatVideo.GetStream(), new ThongDiep
            {
                Loai = LoaiThongDiep.ManHinh, Token = tokenVideo, CodecManHinh = H264AnnexB.Codec,
                ChieuRongKhung = 1280, ChieuCaoKhung = 720, KhungHinhGiay = 30
            }, huyBo.Token);
            That((await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(phatVideo.GetStream(), huyBo.Token))?.ThanhCong == true,
                "Server phải nhận bắt tay H.264.");
            byte[] idr = { 0, 0, 0, 1, 9, 0x10, 0, 0, 1, 0x65, 0x12 };
            byte[] pframe = { 0, 0, 0, 1, 9, 0x30, 0, 0, 1, 0x41, 0x13 };
            await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(phatVideo.GetStream(), idr, huyBo.Token);
            await ChoAsync(() => kho.GiamSat.GetSessions().Any(p => p.DeviceCode == maVideo));
            using var xemVideo = new TcpClient { NoDelay = true };
            await xemVideo.ConnectAsync(IPAddress.Loopback, tuyChon.ViewPort, huyBo.Token);
            await XuLyGoiTinTcp.GuiJsonAsync(xemVideo.GetStream(), new ThongDiep
            {
                Loai = LoaiThongDiep.XemManHinh, DeviceCode = maVideo
            }, huyBo.Token);
            ThongDiep? ackVideo = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(xemVideo.GetStream(), huyBo.Token);
            That(ackVideo?.ThanhCong == true && ackVideo.CodecManHinh == H264AnnexB.Codec
                && ackVideo.ChieuRongKhung == 1280 && ackVideo.ChieuCaoKhung == 720,
                "Server phải truyền codec/kích thước cho bên xem.");
            await Task.Delay(40, huyBo.Token);
            await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(phatVideo.GetStream(), pframe, huyBo.Token);
            await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(phatVideo.GetStream(), idr, huyBo.Token);
            byte[]? nhanVideo = await XuLyGoiTinTcp.NhanKhungNhiPhanAsync(xemVideo.GetStream(), 1024, huyBo.Token);
            That(nhanVideo?.SequenceEqual(idr) == true, "Mở giữa phiên phải bỏ P-frame và bắt đầu từ IDR.");
            That(kho.GiamSat.GetLatestFrame(maVideo) is null, "H.264 không được ghi payload video vào bảng ảnh JPEG.");
            phatVideo.Dispose();
            That(await XuLyGoiTinTcp.NhanKhungNhiPhanAsync(xemVideo.GetStream(), 1024, huyBo.Token) is null,
                "Client ngắt stream phải đóng ngay socket người xem.");
        }
        finally
        {
            huyBo.Cancel();
            try { await chay; }
            catch (OperationCanceledException) { }
        }
    }

    private static async Task GuiThongSoAsync(TcpClient client, string ma, string token, CancellationToken huyBo)
    {
        await XuLyGoiTinTcp.GuiJsonAsync(client.GetStream(), new ThongDiep
        {
            Loai = LoaiThongDiep.ThongSo, Token = token, DeviceCode = ma, ThongSo = ThongSo(ma)
        }, huyBo);
        ThongDiep? ack = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(client.GetStream(), huyBo);
        That(ack?.ThanhCong == true, "Telemetry phải được chấp nhận.");
    }

    private static TelemetryData ThongSo(string ma) => new()
    {
        DeviceCode = ma, MachineCode = ma, MachineName = ma, WindowsUser = "tester", SentAt = DateTime.Now
    };

    private static string TaoThietBi(KhoDuLieu kho)
    {
        string ma = Guid.NewGuid().ToString("N");
        return kho.ThietBi.EnsureApprovedDevice(ma, ma, ma, Guid.NewGuid().ToString("N"),
            "127.0.0.1", "Windows", "10", "tester");
    }

    private static int CongTrong()
    {
        var langNghe = new TcpListener(IPAddress.Loopback, 0);
        langNghe.Start();
        int cong = ((IPEndPoint)langNghe.LocalEndpoint).Port;
        langNghe.Stop();
        return cong;
    }

    private static async Task ChoAsync(Func<bool> dieuKien)
    {
        using var han = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        while (!dieuKien())
        {
            await Task.Delay(20, han.Token);
        }
    }

    private static void That(bool dieuKien, string thongBao)
    {
        if (!dieuKien) throw new InvalidOperationException(thongBao);
    }

    private sealed class DuLieuThu : IDisposable
    {
        public string ThuMuc { get; } = Path.Combine(Path.GetTempPath(), $"nmp-screen-{Guid.NewGuid():N}");
        public KhoDuLieu Kho { get; }

        public DuLieuThu()
        {
            Directory.CreateDirectory(ThuMuc);
            Kho = KhoDuLieu.Mo(Path.Combine(ThuMuc, "test.db"));
        }

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(ThuMuc, recursive: true);
        }
    }
}
