using System.Net.Sockets;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Simulator;

/// <summary>
/// Một Client Agent giả lập: kết nối cổng dữ liệu (xin ghép nối → telemetry) và
/// cổng màn hình (stream JPEG). Mỗi Client là một Task độc lập.
/// </summary>
internal sealed class SimulatorClient
{
    private readonly int _chiSo;
    private readonly string _mayChu;
    private readonly int _congDuLieu;
    private readonly int _congManHinh;
    private readonly ThongTinDangKy _dangKy;
    private readonly Random _ngauNhien;
    private readonly DateTime _batDau = DateTime.Now.AddHours(-2);

    private string? _token;
    private string? _maThietBi;
    private string? _maYeuCau;
    private int _chuKyGui = 5;

    public SimulatorClient(int chiSo, string mayChu, int congDuLieu, int congManHinh)
    {
        _chiSo = chiSo;
        _mayChu = mayChu;
        _congDuLieu = congDuLieu;
        _congManHinh = congManHinh;
        _ngauNhien = new Random(2026 + chiSo);
        _dangKy = GiaLapDuLieu.TaoDangKy(chiSo, "127.0.0.1");
    }

    public async Task ChayAsync(CancellationToken huyBo)
    {
        Task duLieu = VongDuLieuAsync(huyBo);
        Task manHinh = VongManHinhAsync(huyBo);
        await Task.WhenAll(duLieu, manHinh).ConfigureAwait(false);
    }

    private async Task VongDuLieuAsync(CancellationToken huyBo)
    {
        while (!huyBo.IsCancellationRequested)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(_mayChu, _congDuLieu, huyBo).ConfigureAwait(false);
                using NetworkStream luong = client.GetStream();
                Ghi("đã kết nối cổng dữ liệu.");

                int soGoi = 0;
                while (!huyBo.IsCancellationRequested)
                {
                    if (_token is null)
                    {
                        var yeuCau = new ThongDiep
                        {
                            Loai = LoaiThongDiep.GhepNoi,
                            MaYeuCau = _maYeuCau,
                            DangKy = _dangKy
                        };

                        await XuLyGoiTinTcp.GuiJsonAsync(luong, yeuCau, huyBo).ConfigureAwait(false);
                        ThongDiep? phanHoi = await XuLyGoiTinTcp
                            .NhanJsonAsync<ThongDiep>(luong, huyBo)
                            .ConfigureAwait(false);

                        if (phanHoi is null)
                        {
                            break;
                        }

                        XuLyPhanHoiGhepNoi(phanHoi);
                        if (_token is null)
                        {
                            await Ngh(3, huyBo).ConfigureAwait(false);
                        }
                    }
                    else
                    {
                        TelemetryData thongSo = GiaLapDuLieu.TaoThongSo(_dangKy, _ngauNhien, _batDau, soGoi);
                        thongSo.DeviceCode = _maThietBi ?? string.Empty;

                        var goi = new ThongDiep
                        {
                            Loai = LoaiThongDiep.ThongSo,
                            Token = _token,
                            DeviceCode = _maThietBi,
                            ThongSo = thongSo
                        };

                        await XuLyGoiTinTcp.GuiJsonAsync(luong, goi, huyBo).ConfigureAwait(false);
                        ThongDiep? phanHoi = await XuLyGoiTinTcp
                            .NhanJsonAsync<ThongDiep>(luong, huyBo)
                            .ConfigureAwait(false);

                        if (phanHoi is null)
                        {
                            break;
                        }

                        if (!phanHoi.ThanhCong)
                        {
                            Ghi($"Server từ chối telemetry: {phanHoi.ThongBao}", canhBao: true);
                            if (phanHoi.TrangThai == "revoked")
                            {
                                DatLaiGhepNoi();
                            }
                        }
                        else
                        {
                            soGoi++;
                            if (soGoi == 1 || soGoi % 12 == 0)
                            {
                                Ghi($"đã gửi gói telemetry #{soGoi} • CPU {thongSo.CpuPercent:0.#}% " +
                                    $"• RAM {thongSo.RamPercent:0.#}% • Disk {thongSo.DiskPercent:0.#}%.");
                            }
                        }

                        await Ngh(_chuKyGui, huyBo).ConfigureAwait(false);
                    }
                }
            }
            catch (OperationCanceledException) when (huyBo.IsCancellationRequested)
            {
                break;
            }
            catch (SocketException loi)
            {
                Ghi($"không kết nối được Server ({loi.Message}); thử lại sau 3 giây.", canhBao: true);
                await Ngh(3, huyBo).ConfigureAwait(false);
            }
            catch (Exception loi)
            {
                Ghi($"lỗi phiên dữ liệu: {loi.GetType().Name}: {loi.Message}", canhBao: true);
                await Ngh(3, huyBo).ConfigureAwait(false);
            }
        }
    }

    private async Task VongManHinhAsync(CancellationToken huyBo)
    {
        while (!huyBo.IsCancellationRequested)
        {
            string? token = _token;
            if (token is null)
            {
                await Ngh(1, huyBo).ConfigureAwait(false);
                continue;
            }

            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(_mayChu, _congManHinh, huyBo).ConfigureAwait(false);
                using NetworkStream luong = client.GetStream();

                var batTay = new ThongDiep
                {
                    Loai = LoaiThongDiep.ManHinh,
                    Token = token,
                    DeviceCode = _maThietBi,
                    DoPhanGiai = "1920 x 1080",
                    NguoiDung = _dangKy.WindowsUser
                };
                await XuLyGoiTinTcp.GuiJsonAsync(luong, batTay, huyBo).ConfigureAwait(false);

                // Đọc ack bắt tay (nhất quán với Client thật): nếu Server từ chối thì
                // báo đúng thông báo thay vì âm thầm gửi khung vào socket sắp đóng.
                ThongDiep? ack = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo)
                    .ConfigureAwait(false);
                if (ack is null || !ack.ThanhCong)
                {
                    throw new InvalidOperationException(
                        ack?.ThongBao is { Length: > 0 } bao
                            ? bao
                            : "Server không phản hồi bắt tay màn hình.");
                }

                Ghi("đã kết nối cổng màn hình.");

                while (!huyBo.IsCancellationRequested && _token == token)
                {
                    await XuLyGoiTinTcp
                        .GuiKhungNhiPhanAsync(luong, AnhJpegGiaLap.Bytes, huyBo)
                        .ConfigureAwait(false);
                    await Ngh(2, huyBo).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (huyBo.IsCancellationRequested)
            {
                break;
            }
            catch (Exception loi)
            {
                Ghi($"lỗi stream màn hình: {loi.GetType().Name}: {loi.Message}", canhBao: true);
                await Ngh(3, huyBo).ConfigureAwait(false);
            }
        }
    }

    private void XuLyPhanHoiGhepNoi(ThongDiep phanHoi)
    {
        _maYeuCau = phanHoi.MaYeuCau;
        if (phanHoi.ChuKyGuiGiay >= 1)
        {
            _chuKyGui = phanHoi.ChuKyGuiGiay;
        }

        if (phanHoi.TrangThai == "approved" &&
            !string.IsNullOrWhiteSpace(phanHoi.Token) &&
            !string.IsNullOrWhiteSpace(phanHoi.DeviceCode))
        {
            bool lanDau = _token is null;
            _token = phanHoi.Token;
            _maThietBi = phanHoi.DeviceCode;
            if (lanDau)
            {
                Ghi($"đã được Admin duyệt ghép nối (mã thiết bị {_maThietBi}).");
            }

            return;
        }

        if (_token is not null && phanHoi.TrangThai == "revoked")
        {
            DatLaiGhepNoi();
            return;
        }

        if (_token is null)
        {
            Ghi($"trạng thái ghép nối: {phanHoi.TrangThai ?? "unknown"} — {phanHoi.ThongBao}");
        }

        if (phanHoi.TrangThai is "rejected" or "revoked")
        {
            DatLaiGhepNoi();
        }
    }

    private void DatLaiGhepNoi()
    {
        _token = null;
        _maThietBi = null;
        _maYeuCau = null;
        Ghi("quyền bị thu hồi/từ chối; gửi lại yêu cầu ghép nối.", canhBao: true);
    }

    private static async Task Ngh(int giay, CancellationToken huyBo)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(giay), huyBo).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void Ghi(string noiDung, bool canhBao = false)
    {
        ConsoleColor cu = Console.ForegroundColor;
        Console.ForegroundColor = canhBao ? ConsoleColor.Yellow : ConsoleColor.DarkCyan;
        Console.WriteLine($"[{_dangKy.MachineName}] {DateTime.Now:HH:mm:ss} {noiDung}");
        Console.ForegroundColor = cu;
    }
}
