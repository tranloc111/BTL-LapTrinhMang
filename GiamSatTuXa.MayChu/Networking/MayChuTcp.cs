using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayChu.DataProvider;
using GiamSatTuXa.MayChu.Ingestion;
using GiamSatTuXa.MayChu.NhatKy;
using GiamSatTuXa.MayChu.Pairing;
using GiamSatTuXa.MayChu.Storage;

namespace GiamSatTuXa.MayChu.Networking;

/// <summary>
/// Server TCP thuần: cổng dữ liệu nhận JSON đóng gói [4-byte length][payload],
/// cổng màn hình nhận bắt tay JSON rồi các khung [4-byte length][JPEG].
/// Mỗi client chạy trong try/catch riêng nên một kết nối lỗi không làm sập Server.
/// </summary>
public sealed class MayChuTcp
{
    public const string PhienBan = "1.0.0";

    private static readonly TimeSpan NhipNhipTim = TimeSpan.FromSeconds(10);

    private readonly UngDungOptions _tuyChon;
    private readonly KhoDuLieu _kho;
    private readonly GhiNhatKyMayChu _nhatKy;
    private readonly DichVuGhepNoi _ghepNoi;
    private readonly DichVuThuThap _thuThap;
    private readonly QuanLyLuuTru _luuTru;
    private readonly NhaCungCapDuLieu _nhaCungCap;

    private readonly ConcurrentDictionary<string, byte> _ketNoi = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, long> _soGoiTheoThietBi = new(StringComparer.Ordinal);
    private long _soGoiThongSo;
    private long _soKhungAnh;
    private long _soLoi;

    public MayChuTcp(UngDungOptions tuyChon, KhoDuLieu kho, GhiNhatKyMayChu nhatKy)
    {
        _tuyChon = tuyChon;
        _kho = kho;
        _nhatKy = nhatKy;
        _ghepNoi = new DichVuGhepNoi(kho.GiamSat, kho.ThietBi, kho.CauHinh, nhatKy);
        _thuThap = new DichVuThuThap(
            kho.GiamSat,
            kho.ThietBi,
            kho.GiamSat,
            kho.CauHinh,
            kho.GiamSat,
            kho.GiamSat,
            nhatKy);
        _luuTru = new QuanLyLuuTru(kho);
        _nhaCungCap = new NhaCungCapDuLieu(
            kho,
            kho.CauHinh.Get(),
            tuyChon.ServerAddress);
    }

    public async Task ChayAsync(CancellationToken huyBo = default)
    {
        var langNgheDuLieu = new TcpListener(IPAddress.Parse(_tuyChon.ServerAddress), _tuyChon.DataPort);
        var langNgheManHinh = new TcpListener(IPAddress.Parse(_tuyChon.ServerAddress), _tuyChon.ScreenPort);

        try
        {
            langNgheDuLieu.Start(128);
            langNgheManHinh.Start(32);
        }
        catch (SocketException loi)
        {
            _nhatKy.Loi(
                $"Không mở được cổng TCP {_tuyChon.DataPort}/{_tuyChon.ScreenPort}. " +
                "Kiểm tra cổng đang bị chiếm hoặc địa chỉ IP cấu hình.",
                loi);
            throw;
        }

        _nhatKy.ThongTin(
            $"GiamSatTuXa.MayChu v{PhienBan} đã khởi động. " +
            $"Data={_tuyChon.ServerAddress}:{_tuyChon.DataPort}, " +
            $"Screen={_tuyChon.ServerAddress}:{_tuyChon.ScreenPort}, " +
            $"DB={_kho.Database.DuongDan}.");
        _luuTru.GhiNhipTim(_tuyChon.DataPort, _tuyChon.ScreenPort, PhienBan);
        InTrangThai();

        using var nguonLienKet = CancellationTokenSource.CreateLinkedTokenSource(huyBo);

        Task nhanDuLieu = VongLapNhanAsync(
            langNgheDuLieu,
            "dữ liệu",
            XuLyPhienDuLieuAsync,
            nguonLienKet.Token);
        Task nhanManHinh = VongLapNhanAsync(
            langNgheManHinh,
            "màn hình",
            XuLyPhienManHinhAsync,
            nguonLienKet.Token);
        Task nhipTim = VongLapNhipTimAsync(nguonLienKet.Token);

        try
        {
            await Task.WhenAll(nhanDuLieu, nhanManHinh, nhipTim).ConfigureAwait(false);
        }
        finally
        {
            nguonLienKet.Cancel();
            langNgheDuLieu.Stop();
            langNgheManHinh.Stop();
            _nhatKy.ThongTin("Máy chủ đã dừng lắng nghe.");
        }
    }

    private async Task VongLapNhanAsync(
        TcpListener langNghe,
        string tenCong,
        Func<TcpClient, string, CancellationToken, Task> xuLy,
        CancellationToken huyBo)
    {
        while (!huyBo.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await langNghe.AcceptTcpClientAsync(huyBo).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException loi)
            {
                Interlocked.Increment(ref _soLoi);
                _nhatKy.Loi($"Lỗi chấp nhận kết nối trên cổng {tenCong}.", loi, "Networking");
                await Task.Delay(500, huyBo).ConfigureAwait(false);
                continue;
            }

            string maKetNoi = Guid.NewGuid().ToString("N");
            _ketNoi.TryAdd(maKetNoi, 0);
            client.NoDelay = true;

            _ = Task.Run(async () =>
            {
                try
                {
                    await xuLy(client, maKetNoi, huyBo).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception loi)
                {
                    Interlocked.Increment(ref _soLoi);
                    _nhatKy.Loi(
                        $"Phiên kết nối {maKetNoi} trên cổng {tenCong} gặp lỗi; " +
                        "các Client khác không bị ảnh hưởng.",
                        loi,
                        "Networking");
                }
                finally
                {
                    _ketNoi.TryRemove(maKetNoi, out _);
                    client.Dispose();
                }
            }, CancellationToken.None);
        }
    }

    private async Task XuLyPhienDuLieuAsync(
        TcpClient client,
        string maKetNoi,
        CancellationToken huyBo)
    {
        string diaChiTuXa = DiaChiTuXa(client);
        _nhatKy.ThongTin($"Client {maKetNoi} kết nối cổng dữ liệu từ {diaChiTuXa}.", "Networking");

        using NetworkStream luong = client.GetStream();
        while (!huyBo.IsCancellationRequested)
        {
            ThongDiep? goiTin = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo).ConfigureAwait(false);
            if (goiTin is null)
            {
                break;
            }

            ThongDiep phanHoi = goiTin.Loai switch
            {
                LoaiThongDiep.GhepNoi => _ghepNoi.XuLy(goiTin, diaChiTuXa),
                LoaiThongDiep.ThongSo => XuLyThongSo(goiTin, diaChiTuXa),
                _ => new ThongDiep
                {
                    Loai = LoaiThongDiep.PhanHoi,
                    ThanhCong = false,
                    ThongBao = $"Loại thông điệp không được hỗ trợ: {goiTin.Loai}"
                }
            };

            await XuLyGoiTinTcp.GuiJsonAsync(luong, phanHoi, huyBo).ConfigureAwait(false);
        }

        _nhatKy.ThongTin($"Client {maKetNoi} đã ngắt cổng dữ liệu.", "Networking");
    }

    private ThongDiep XuLyThongSo(ThongDiep goiTin, string diaChiTuXa)
    {
        ThongDiep ketQua = _thuThap.XuLy(goiTin, diaChiTuXa);
        if (!ketQua.ThanhCong)
        {
            Interlocked.Increment(ref _soLoi);
            return ketQua;
        }

        Interlocked.Increment(ref _soGoiThongSo);
        if (!string.IsNullOrWhiteSpace(ketQua.DeviceCode))
        {
            long soLan = _soGoiTheoThietBi.AddOrUpdate(ketQua.DeviceCode, 1, (_, cu) => cu + 1);
            if (soLan == 1 || soLan % 60 == 0)
            {
                TelemetryData? thongSo = goiTin.ThongSo;
                _nhatKy.ThongTin(
                    $"[{ketQua.DeviceCode}] CPU {thongSo?.CpuPercent:0.#}% • RAM {thongSo?.RamPercent:0.#}% • " +
                    $"Ổ đĩa {thongSo?.DiskPercent:0.#}% • Uptime {thongSo?.UptimeSeconds / 3600:0.#}h " +
                    $"(gói thứ {soLan}).",
                    "Thu thập",
                    ketQua.DeviceCode);
            }
        }

        return ketQua;
    }

    private async Task XuLyPhienManHinhAsync(
        TcpClient client,
        string maKetNoi,
        CancellationToken huyBo)
    {
        string diaChiTuXa = DiaChiTuXa(client);
        using NetworkStream luong = client.GetStream();

        ThongDiep? batTay = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo).ConfigureAwait(false);
        if (batTay is null || !string.Equals(batTay.Loai, LoaiThongDiep.ManHinh, StringComparison.Ordinal))
        {
            _nhatKy.CanhBao($"Client {maKetNoi} gửi bắt tay màn hình không hợp lệ.", "Networking");
            return;
        }

        string? token = batTay.Token?.Trim();
        string? maThietBi = string.IsNullOrWhiteSpace(token)
            ? null
            : _kho.ThietBi.FindDeviceCodeByToken(token);

        if (maThietBi is null && !string.IsNullOrWhiteSpace(token))
        {
            PairingRequestRecord? phep = _kho.GiamSat.FindByToken(token);
            if (phep is not null && phep.State == PairingState.Approved)
            {
                maThietBi = phep.DeviceCode;
            }
        }

        if (string.IsNullOrWhiteSpace(maThietBi) || !_kho.ThietBi.IsAllowed(maThietBi))
        {
            await XuLyGoiTinTcp.GuiJsonAsync(
                luong,
                new ThongDiep
                {
                    Loai = LoaiThongDiep.PhanHoi,
                    ThanhCong = false,
                    ThongBao = "Token màn hình không hợp lệ hoặc thiết bị chưa được duyệt."
                },
                huyBo).ConfigureAwait(false);
            return;
        }

        _nhatKy.ThongTin(
            $"Client {maKetNoi} bắt đầu stream màn hình cho {maThietBi} từ {diaChiTuXa}.",
            "Networking",
            maThietBi);

        // Ack bắt tay: Client đọc mẩu này trước khi gửi khung, để phân biệt
        // "Server chấp nhận" với "Server từ chối và sắp đóng socket".
        await XuLyGoiTinTcp.GuiJsonAsync(
            luong,
            new ThongDiep
            {
                Loai = LoaiThongDiep.PhanHoi,
                ThanhCong = true,
                DeviceCode = maThietBi,
                ThongBao = "Bắt đầu stream màn hình."
            },
            huyBo).ConfigureAwait(false);

        bool daTaoPhien = false;
        DateTime khungTruoc = DateTime.MinValue;

        while (!huyBo.IsCancellationRequested)
        {
            byte[]? jpeg = await XuLyGoiTinTcp
                .NhanKhungNhiPhanAsync(luong, XuLyGoiTinTcp.KichThuocToiDaAnh, huyBo)
                .ConfigureAwait(false);

            if (jpeg is null)
            {
                break;
            }

            if (jpeg.Length < 4 || jpeg[0] != 0xFF || jpeg[1] != 0xD8)
            {
                throw new InvalidDataException(
                    $"Khung màn hình từ {maKetNoi} không phải JPEG (magic header sai).");
            }

            DateTime now = DateTime.Now;
            if (now - khungTruoc < TimeSpan.FromSeconds(1))
            {
                continue;
            }

            khungTruoc = now;
            if (!daTaoPhien)
            {
                _kho.GiamSat.EnsureStreamingSession(
                    maThietBi,
                    batTay.NguoiDung ?? "—",
                    batTay.DoPhanGiai ?? "—");
                daTaoPhien = true;
            }

            _kho.GiamSat.InsertFrame(maThietBi, now, jpeg);
            Interlocked.Increment(ref _soKhungAnh);
        }

        _nhatKy.ThongTin($"Client {maKetNoi} đã dừng stream màn hình.", "Networking", maThietBi);
    }

    private async Task VongLapNhipTimAsync(CancellationToken huyBo)
    {
        int lan = 0;
        while (!huyBo.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(NhipNhipTim, huyBo).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            lan++;
            SystemConfiguration cauHinh = _kho.CauHinh.Get();
            _luuTru.GhiNhipTim(_tuyChon.DataPort, _tuyChon.ScreenPort, PhienBan);

            if (lan % 3 == 0)
            {
                _luuTru.GhiAnhTrangThai();
                InTrangThai();
            }

            if (lan % 6 == 0)
            {
                IReadOnlyList<string> matKetNoi = _luuTru.XacDinhOffline(cauHinh);
                foreach (string ma in matKetNoi)
                {
                    _nhatKy.CanhBao($"Thiết bị {ma} chuyển sang Offline do hết heartbeat.", "Thu thập", ma);
                }
            }

            if (lan % 360 == 0)
            {
                _luuTru.DonDep(cauHinh);
            }
        }
    }

    private void InTrangThai()
    {
        IDashboardDataProvider bangDieuKhien = _nhaCungCap.Dashboard();
        DashboardStatistics thongKe = bangDieuKhien.GetStatistics();
        int choDuyet = ((IPairingRepository)_kho.GiamSat).GetAll().Count(t => t.State == PairingState.Pending);

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine(
            $"{DateTime.Now:HH:mm:ss} | THẢO MÁY: {thongKe.TotalDevices} • Online {thongKe.Online} • " +
            $"Offline {thongKe.Offline} • Cảnh báo {thongKe.Warning} | Chờ duyệt {choDuyet} | " +
            $"Cảnh báo chưa xử lý {thongKe.UnresolvedAlerts} | Kết nối {_ketNoi.Count} | " +
            $"Gói telemetry {_soGoiThongSo} | Khung ảnh {_soKhungAnh} | Lỗi {_soLoi}");
        Console.ResetColor();
    }

    private static string DiaChiTuXa(TcpClient client)
    {
        try
        {
            return client.Client.RemoteEndPoint?.ToString() ?? "—";
        }
        catch (ObjectDisposedException)
        {
            return "—";
        }
    }
}
