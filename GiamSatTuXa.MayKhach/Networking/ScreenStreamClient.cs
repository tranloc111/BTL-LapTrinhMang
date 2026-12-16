using System.Diagnostics;
using System.Net.Sockets;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayKhach.Config;

namespace GiamSatTuXa.MayKhach.Networking;

/// <summary>
/// Một phiên do người dùng mở trên Client. Khi phiên kết thúc, người dùng có thể chia sẻ lại.
/// Tự động chuyển chế độ video 60 FPS ↔ 30 FPS theo tải máy và tốc độ gửi khung.
/// </summary>
public sealed class ScreenStreamClient
{
    private readonly CauHinhClient _cauHinh;
    private readonly Func<CancellationToken, Task<byte[]?>> _chupJpeg;
    private readonly Func<(double Cpu, double Ram)> _layTaiHeThong;

    public ScreenStreamClient(
        CauHinhClient cauHinh,
        Func<CancellationToken, Task<byte[]?>> chupJpeg,
        Func<(double Cpu, double Ram)>? layTaiHeThong = null)
    {
        _cauHinh = cauHinh;
        _chupJpeg = chupJpeg;
        _layTaiHeThong = layTaiHeThong ?? (() => (0, 0));
    }

    public event EventHandler<TrangThaiEventArgs>? TrangThaiThayDoi;

    public async Task ChayAsync(CancellationToken huyBo)
    {
        huyBo.ThrowIfCancellationRequested();
        if (!_cauHinh.DaDuyet) throw new InvalidOperationException("Thiết bị chưa được duyệt ghép nối.");
        string ma = _cauHinh.DeviceCode;
        string token = _cauHinh.PairingToken;
        var manHinh = Screen.PrimaryScreen ?? throw new InvalidOperationException("Không tìm thấy màn hình chính.");
        var dieuTiet = new DieuTietFps();
        NguonVideoManHinh? video = await ThuMoVideoAsync(huyBo, dieuTiet.CheDo).ConfigureAwait(false);
        try
        {
            huyBo.ThrowIfCancellationRequested();
            var batTay = new ThongDiep
            {
                Loai = LoaiThongDiep.ManHinh, Token = token, DeviceCode = ma,
                DoPhanGiai = $"{manHinh.Bounds.Width} x {manHinh.Bounds.Height}",
                NguoiDung = Environment.UserName,
                CodecManHinh = video is null ? "jpeg" : H264AnnexB.Codec,
                ChieuRongKhung = video?.KichThuoc.Width ?? 0,
                ChieuCaoKhung = video?.KichThuoc.Height ?? 0,
                KhungHinhGiay = video?.SoKhungGiay ?? 0
            };

            using var client = new TcpClient { NoDelay = true };
            using var han = CancellationTokenSource.CreateLinkedTokenSource(huyBo);
            han.CancelAfter(TimeSpan.FromSeconds(8));
            await client.ConnectAsync(_cauHinh.IpAddress, _cauHinh.ScreenPort, han.Token).ConfigureAwait(false);
            using NetworkStream luong = client.GetStream();
            await XuLyGoiTinTcp.GuiJsonAsync(luong, batTay, han.Token).ConfigureAwait(false);
            var phanHoi = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, han.Token).ConfigureAwait(false);
            if (phanHoi is not { Loai: LoaiThongDiep.PhanHoi, ThanhCong: true } || phanHoi.DeviceCode != ma)
                throw new InvalidOperationException(phanHoi is { ThanhCong: false, ThongBao.Length: > 0 }
                    ? phanHoi.ThongBao : "Máy chủ chưa xác nhận phiên màn hình của thiết bị.");
            han.CancelAfter(Timeout.InfiniteTimeSpan);

            bool dauTien = true;
            var stopwatch = new Stopwatch();
            while (_cauHinh.DaDuyet && _cauHinh.DeviceCode == ma && _cauHinh.PairingToken == token)
            {
                huyBo.ThrowIfCancellationRequested();
                byte[]? khung;
                if (video is null)
                {
                    khung = await _chupJpeg(huyBo).ConfigureAwait(false);
                }
                else
                {
                    khung = dauTien ? video.KhungDau : await video.DocKhungAsync().ConfigureAwait(false);
                }
                if (khung is not { Length: > 0 })
                    throw new InvalidOperationException("Không lấy được khung hình. Kiểm tra màn hình chính rồi thử lại.");

                han.CancelAfter(TimeSpan.FromSeconds(2));
                stopwatch.Restart();
                await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(luong, khung, han.Token).ConfigureAwait(false);
                stopwatch.Stop();
                han.CancelAfter(Timeout.InfiniteTimeSpan);

                if (dauTien)
                {
                    dauTien = false;
                    string dinhDang = video is null ? "JPEG dự phòng" : $"H.264 · {video.BoMaHoa}";
                    TrangThaiThayDoi?.Invoke(this, new TrangThaiEventArgs(LoaiTrangThai.DangGiamSatManHinh,
                        $"Đang chia sẻ màn hình chính với {_cauHinh.IpAddress} ({dinhDang})."));
                }

                if (video is not null)
                {
                    (double cpu, double ram) = _layTaiHeThong();
                    CheDoVideo cheDoMoi = dieuTiet.DanhGia(DateTime.UtcNow, stopwatch.Elapsed.TotalMilliseconds, cpu, ram);
                    if (cheDoMoi != video.CheDo)
                    {
                        CheDoVideo cheDoCu = video.CheDo;
                        await video.DisposeAsync().ConfigureAwait(false);
                        video = await ThuMoVideoAsync(huyBo, cheDoMoi).ConfigureAwait(false);
                        if (video is null)
                        {
                            // Không mở được chế độ mới: thử lại chế độ cũ để không mất stream.
                            dieuTiet.DatLai(cheDoCu);
                            video = await ThuMoVideoAsync(huyBo, cheDoCu).ConfigureAwait(false);
                        }
                        if (video is null)
                            throw new IOException("Bộ mã hóa video đã dừng.");
                        dauTien = true;
                    }
                }
                else
                {
                    await Task.Delay(10, huyBo).ConfigureAwait(false);
                }
            }
        }
        finally
        {
            if (video is not null) await video.DisposeAsync().ConfigureAwait(false);
        }
    }

    private static async Task<NguonVideoManHinh?> ThuMoVideoAsync(CancellationToken huyBo, CheDoVideo cheDo)
    {
        if (TienTrinhVideo.TimFFmpeg() is null) return null;
        try { return await NguonVideoManHinh.MoAsync(huyBo, cheDo).ConfigureAwait(false); }
        catch (Exception loi) when (!huyBo.IsCancellationRequested &&
            loi is InvalidOperationException or IOException or System.ComponentModel.Win32Exception)
        {
            // Chọn JPEG trước khi bắt tay nếu FFmpeg có mặt nhưng không mở được bộ mã hóa.
            Debug.WriteLine($"Không mở được H.264 ({cheDo}): {loi.Message}");
            return null;
        }
    }
}
