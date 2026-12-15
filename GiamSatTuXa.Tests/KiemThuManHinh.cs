using System.Net;
using System.Net.Sockets;
using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayChu.DataProvider;
using GiamSatTuXa.MayChu.Networking;
using GiamSatTuXa.MayChu.NhatKy;
using GiamSatTuXa.MayChu.Storage;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.Tests;

internal static class KiemThuManHinh
{
    private static readonly byte[] Jpeg = { 0xFF, 0xD8, 0xFF, 0xD9 };

    public static async Task KiemTraDoiDiaChiAsync()
    {
        using var duLieu = new DuLieuThu();
        var kho = duLieu.Kho;
        var dashboard = new NhaCungCapDuLieu(kho).Dashboard();
        var tuyChon = new UngDungOptions { ViewPort = CongTrong() };
        var cu = kho.CauHinh.Get() with { ServerAddress = "127.0.0.1", DataPort = CongTrong(), ScreenPort = CongTrong() };
        foreach (string ip in new[] { "0.0.0.0", "::", "192.0.2.254", "khong-hop-le" })
            That(DiaChiMayChu.KiemTra(ip, cu.DataPort, cu.ScreenPort, tuyChon.ViewPort) is not null,
                $"Không cho phép IP {ip}.");
        kho.CauHinh.Save(cu, "admin");
        That(!dashboard.GetServerInfo().Running && dashboard.GetServerInfo().DataPort == cu.DataPort,
            "Khi chưa chạy, Ghép nối phải đọc cổng đã lưu.");

        var mayChu = new MayChuTcp(tuyChon, kho, new GhiNhatKyMayChu(duLieu.ThuMuc, kho.NhatKy));
        using var huy = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        Task chay = mayChu.ChayAsync(huy.Token);
        try
        {
            using var phienCu = new TcpClient();
            await phienCu.ConnectAsync(IPAddress.Loopback, cu.DataPort, huy.Token);
            var ipMoi = DiaChiMayChu.LayDanhSach().Contains(IPAddress.IPv6Loopback)
                ? IPAddress.IPv6Loopback : IPAddress.Loopback;
            using var chanCong = new TcpListener(ipMoi, 0);
            chanCong.Start();
            var moi = cu with
            {
                ServerAddress = ipMoi.ToString(), DataPort = CongTrong(),
                ScreenPort = ((IPEndPoint)chanCong.LocalEndpoint).Port
            };
            kho.CauHinh.Save(moi, "admin");
            await ChoAsync(() => kho.NhatKy.GetAll().Any(d => d.Level == "Error" &&
                d.Source == "Server" && d.Content.Contains(moi.ScreenPort.ToString())));
            var trangThai = dashboard.GetServerInfo();
            That(trangThai.Running && trangThai.Address == cu.ServerAddress && trangThai.DataPort == cu.DataPort,
                "Khi một cổng bận, trạng thái phải giữ địa chỉ cũ.");
            using var kiemTra = new TcpClient();
            await kiemTra.ConnectAsync(IPAddress.Loopback, cu.DataPort, huy.Token);
            chanCong.Stop();
            await ChoAsync(() => dashboard.GetServerInfo() is { Running: true } tt &&
                tt.Address == moi.ServerAddress && tt.DataPort == moi.DataPort && tt.ScreenPort == moi.ScreenPort);
            foreach (int cong in new[] { moi.DataPort, moi.ScreenPort, tuyChon.ViewPort })
            {
                using var client = new TcpClient(ipMoi.AddressFamily);
                await client.ConnectAsync(ipMoi, cong, huy.Token);
            }
            var dangNghe = System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners();
            That(!dangNghe.Contains(new IPEndPoint(IPAddress.Loopback, cu.DataPort)), "Phải đóng cổng dữ liệu cũ.");
            if (ipMoi.Equals(IPAddress.IPv6Loopback))
                That(!dangNghe.Contains(new IPEndPoint(IPAddress.Loopback, tuyChon.ViewPort)), "Phải đóng IP xem cũ.");
            string ma = TaoThietBi(kho);
            await GuiThongSoAsync(phienCu, ma, kho.ThietBi.GetPairingToken(ma)!, huy.Token);

            // Đổi cổng trên cùng IP, dùng lại cổng màn hình cũ để nhận dữ liệu.
            var doiCong = moi with { DataPort = moi.ScreenPort, ScreenPort = moi.DataPort };
            kho.CauHinh.Save(doiCong, "admin");
            await ChoAsync(() => dashboard.GetServerInfo().DataPort == doiCong.DataPort);
            using var phienMoi = new TcpClient(ipMoi.AddressFamily);
            await phienMoi.ConnectAsync(ipMoi, doiCong.DataPort, huy.Token);
            await GuiThongSoAsync(phienMoi, ma, kho.ThietBi.GetPairingToken(ma)!, huy.Token);
        }
        finally
        {
            huy.Cancel();
            try { await chay; }
            catch (OperationCanceledException) { }
        }
    }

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
        phien.Gui(phuThuoc);
        var moi = hub.BatDau("TEST", new ThongDiep { CodecManHinh = H264AnnexB.Codec });
        That(!hub.KetThuc("TEST", phien) && ReferenceEquals(hub.Tim("TEST"), moi),
            "Stream cũ đóng không được đóng stream vừa nối lại.");
        That(!nghe.Kenh.Reader.TryRead(out _) && nghe.Kenh.Reader.Completion.IsCompleted,
            "Thay phiên phải đóng người xem và bỏ cả khung đang chờ của phiên cũ.");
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

    public static void KiemTraChoDuLieuDau()
    {
        using var duLieu = new DuLieuThu();
        var kho = duLieu.Kho;
        var luuTru = new QuanLyLuuTru(kho);
        string ma = TaoThietBi(kho);
        That(kho.ThietBi.GetDevice(ma)?.State == DeviceState.Offline, "Máy vừa duyệt chưa có dữ liệu.");
        kho.GiamSat.EnsureStreamingSession(ma, "tester", "800 x 600");
        string phien = kho.GiamSat.GetSessions().Single().Id;
        kho.GiamSat.InsertFrame(ma, DateTime.Now, Jpeg);
        luuTru.XacDinhOffline(kho.CauHinh.Get());
        That(kho.GiamSat.GetLatestFrame(ma) is null, "Máy Offline không được trả ảnh.");
        kho.ThietBi.UpsertFromTelemetry(ThongSo(ma), true);
        var dashboard = new NhaCungCapDuLieu(kho).Dashboard();
        That(dashboard.GetScreenSessions().Any(p => p.Id == phien && p.State == ScreenSessionState.Sharing),
            "Nhịp kiểm tra Offline đã đóng phiên trước gói dữ liệu đầu tiên của máy vừa duyệt.");
        luuTru.GhiNgatKetNoi(ma);
        That(dashboard.GetScreenSessions().Single(p => p.Id == phien).State == ScreenSessionState.Ended,
            "Ngắt kết nối thật phải đóng phiên ngay.");
    }

    public static void KiemTraLichSuDai()
    {
        using var duLieu = new DuLieuThu();
        var kho = duLieu.Kho;
        string ma = TaoThietBi(kho);
        kho.ThietBi.UpsertFromTelemetry(ThongSo(ma), true);
        kho.GiamSat.EnsureStreamingSession(ma, "tester", "800 x 600");
        using var ketNoi = kho.Database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            WITH RECURSIVE ds(i) AS (VALUES(1) UNION ALL SELECT i+1 FROM ds WHERE i < 501)
            INSERT INTO screen_sessions(id, device_code, user_name, resolution, started_at, ended_at, status, viewer)
            SELECT 'cu-' || i, $ma, 'test', '800 x 600', $luc, $luc, 'Ended', 'test' FROM ds;
            """;
        lenh.Parameters.AddWithValue("$ma", TaoThietBi(kho));
        lenh.Parameters.AddWithValue("$luc", SqliteData.Iso(DateTime.Now.AddSeconds(1)));
        lenh.ExecuteNonQuery();
        var dashboard = new NhaCungCapDuLieu(kho).Dashboard();
        That(dashboard.GetScreenSessions().Any(p => p.DeviceCode == ma && p.State == ScreenSessionState.Sharing),
            "Lịch sử của máy khác đã đẩy phiên đang chia sẻ ra khỏi lưới.");
    }

    public static void KiemTraHanLuuPhien()
    {
        using var duLieu = new DuLieuThu();
        var kho = duLieu.Kho;
        string ma = TaoThietBi(kho);
        kho.ThietBi.UpsertFromTelemetry(ThongSo(ma), true);
        string cu = kho.GiamSat.OpenSession(ma, "tester");
        kho.GiamSat.EndSession(cu, "tester");
        string moi = kho.GiamSat.OpenSession(ma, "tester");
        DateTime moc = DateTime.Now.AddMinutes(1);
        kho.ThietBi.Cleanup(moc, moc);
        IScreenRepository phien = kho.GiamSat;
        That(phien.Get(moi)?.State == ScreenSessionState.Sharing, "Dọn tài nguyên đã xóa phiên đang hoạt động.");
        That(phien.Get(cu) is not null, "Dọn tài nguyên không được dùng thời hạn tài nguyên để xóa lịch sử màn hình.");
        phien.Cleanup(moc);
        That(phien.Get(moi)?.State == ScreenSessionState.Sharing && phien.Get(cu) is null,
            "Chỉ xóa lịch sử phiên đã kết thúc quá hạn.");
    }

    public static async Task KiemTraMayChuThuHaiAsync()
    {
        using var duLieu = new DuLieuThu();
        var kho = duLieu.Kho;
        var tuyChon = new UngDungOptions { DataPort = CongTrong(), ScreenPort = CongTrong(), ViewPort = CongTrong() };
        var nhatKy = new GhiNhatKyMayChu(duLieu.ThuMuc, kho.NhatKy);
        using var huy = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        string ma = TaoThietBi(kho);
        kho.ThietBi.UpsertFromTelemetry(ThongSo(ma), true);
        string cu = kho.GiamSat.OpenSession(ma, "tester");
        Task chay = new MayChuTcp(tuyChon, kho, nhatKy).ChayAsync(huy.Token);
        Task banSao = Task.CompletedTask;
        try
        {
            IScreenRepository ds = kho.GiamSat;
            That(ds.Get(cu)?.State == ScreenSessionState.Ended, "Máy chủ đầu tiên phải dọn phiên còn treo.");
            kho.GiamSat.EnsureStreamingSession(ma, "tester", "800 x 600");
            banSao = new MayChuTcp(tuyChon, kho, nhatKy).ChayAsync(huy.Token);
            await ChoAsync(() => kho.NhatKy.GetAll().Any(d => d.Level == "Error" && d.Content.Contains(tuyChon.DataPort.ToString())));
            That(ds.GetSessions().Count(p => p.State == ScreenSessionState.Sharing) == 1,
                "Bản Server không mở được cổng đã đóng phiên của Server đang chạy.");
        }
        finally
        {
            huy.Cancel();
            try { await Task.WhenAll(chay, banSao); }
            catch (OperationCanceledException) { }
        }
    }

    public static async Task KiemTraMatRiengDuLieuAsync()
    {
        using var duLieu = new DuLieuThu();
        var kho = duLieu.Kho;
        var tuyChon = new UngDungOptions { DataPort = CongTrong(), ScreenPort = CongTrong(), ViewPort = CongTrong() };
        using var huy = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        var ct = huy.Token;
        var chay = new MayChuTcp(tuyChon, kho, new GhiNhatKyMayChu(duLieu.ThuMuc)).ChayAsync(ct);
        try
        {
            string ma = TaoThietBi(kho);
            string token = kho.ThietBi.GetPairingToken(ma)!;
            using var data = new TcpClient();
            await data.ConnectAsync(IPAddress.Loopback, tuyChon.DataPort, ct);
            await GuiThongSoAsync(data, ma, token, ct);
            using var hinh = new TcpClient();
            await hinh.ConnectAsync(IPAddress.Loopback, tuyChon.ScreenPort, ct);
            var batTay = new ThongDiep { Loai = LoaiThongDiep.ManHinh, Token = token, DeviceCode = ma };
            await XuLyGoiTinTcp.GuiJsonAsync(hinh.GetStream(), batTay, ct);
            That((await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(hinh.GetStream(), ct))?.ThanhCong == true,
                "Không mở được kênh hình thử nghiệm.");
            await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(hinh.GetStream(), Jpeg, ct);
            await ChoAsync(() => kho.GiamSat.GetSessions().Any(p => p.State == ScreenSessionState.Sharing));
            data.Dispose();
            await ChoAsync(() => kho.ThietBi.GetDevice(ma)?.State == DeviceState.Offline);
            using var han = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            try
            {
                That(await hinh.GetStream().ReadAsync(new byte[1], han.Token) == 0, "Còn dữ liệu từ kênh cũ.");
            }
            catch (OperationCanceledException) when (han.IsCancellationRequested)
            {
                throw new InvalidOperationException("Kênh hình cũ vẫn mở sau khi mất kết nối dữ liệu cuối cùng.");
            }
            using var noiLai = new TcpClient();
            await noiLai.ConnectAsync(IPAddress.Loopback, tuyChon.DataPort, ct);
            await GuiThongSoAsync(noiLai, ma, token, ct);
            That(kho.GiamSat.GetLatestFrame(ma) is null && kho.GiamSat.GetSessions().All(p => p.State == ScreenSessionState.Ended),
                "Kết nối lại không được phục hồi ảnh của phiên cũ.");
            using var chiaSeLai = new TcpClient();
            await chiaSeLai.ConnectAsync(IPAddress.Loopback, tuyChon.ScreenPort, ct);
            await XuLyGoiTinTcp.GuiJsonAsync(chiaSeLai.GetStream(), batTay, ct);
            That((await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(chiaSeLai.GetStream(), ct))?.ThanhCong == true,
                "Không thể mở lại kênh hình.");
            byte[] anhMoi = [0xFF, 0xD8, 1, 0xFF, 0xD9];
            await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(chiaSeLai.GetStream(), anhMoi, ct);
            await ChoAsync(() => kho.GiamSat.GetSessions().Count(p => p.State == ScreenSessionState.Sharing) == 1);
            await ChoAsync(() => kho.GiamSat.GetLatestFrame(ma)?.SequenceEqual(anhMoi) == true);
        }
        finally
        {
            huy.Cancel();
            try { await chay; }
            catch (OperationCanceledException) { }
        }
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
                That(!kho.GiamSat.GetSessions().Any(p => p.DeviceCode == ma && p.State == ScreenSessionState.Sharing),
                    "Không báo đang chia sẻ khi chưa nhận khung hình.");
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
            foreach (string loai in new[] { LoaiThongDiep.TheoDoiDuLieu, LoaiThongDiep.XemManHinh })
            {
                using var khach = new TcpClient();
                await khach.ConnectAsync(IPAddress.Loopback, tuyChon.ViewPort, huyBo.Token);
                await XuLyGoiTinTcp.GuiJsonAsync(khach.GetStream(), new ThongDiep { Loai = loai, DeviceCode = maVideo }, huyBo.Token);
                var traLoi = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(khach.GetStream(), huyBo.Token);
                That(traLoi is { ThanhCong: false, ChieuRongKhung: 0 }, $"Phải từ chối {loai} chưa xác thực.");
            }
            var (hash, salt, lap) = BamMatKhau.Tao("test-only");
            kho.TaiKhoan.Insert("viewer", "Viewer", AccountRole.Admin, hash, salt, lap, DateTime.Now, false);
            string phien = kho.PhienXem.MoPhien("viewer", "test-only") ?? throw new Exception("Thiếu phiên Admin");
            using var suKien = new TcpClient();
            await suKien.ConnectAsync(IPAddress.Loopback, tuyChon.ViewPort, huyBo.Token);
            var dangKy = new ThongDiep { Loai = LoaiThongDiep.TheoDoiDuLieu,
                Token = kho.PhienXem.CapVe(phien, LoaiThongDiep.TheoDoiDuLieu) };
            await XuLyGoiTinTcp.GuiJsonAsync(suKien.GetStream(), dangKy, huyBo.Token);
            That((await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(suKien.GetStream(), huyBo.Token))?.ThanhCong == true,
                "Admin phải đăng ký được sự kiện.");
            That(kho.PhienXem.DungVe(dangKy) is null, "Vé chỉ được dùng một lần.");
            using var xemVideo = new TcpClient { NoDelay = true };
            await xemVideo.ConnectAsync(IPAddress.Loopback, tuyChon.ViewPort, huyBo.Token);
            await XuLyGoiTinTcp.GuiJsonAsync(xemVideo.GetStream(), new ThongDiep
            {
                Loai = LoaiThongDiep.XemManHinh, DeviceCode = maVideo,
                Token = kho.PhienXem.CapVe(phien, LoaiThongDiep.XemManHinh, maVideo)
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
            var ketThuc = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(suKien.GetStream(), huyBo.Token);
            That(ketThuc?.Loai == LoaiThongDiep.CapNhatDuLieu && ketThuc.DeviceCode == maVideo,
                "Phiên Admin phải nhận sự kiện kết thúc chia sẻ trước khi khóa tài khoản.");
            kho.TaiKhoan.UpdateState("viewer", AccountState.Locked);
            using var hanDong = new CancellationTokenSource(TimeSpan.FromSeconds(4));
            That(await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(suKien.GetStream(), hanDong.Token) is null,
                "Phải đóng kênh sự kiện khi tài khoản bị khóa.");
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
