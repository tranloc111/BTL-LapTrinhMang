using System.Net.Sockets;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayKhach.Config;

namespace GiamSatTuXa.MayKhach.Networking;

/// <summary>
/// Một phiên do người dùng mở trên Client. Khi phiên kết thúc, người dùng có thể chia sẻ lại.
/// </summary>
public sealed class ScreenStreamClient
{
    private readonly CauHinhClient _cauHinh;
    private readonly Func<CancellationToken, Task<byte[]?>> _chupJpeg;

    public ScreenStreamClient(CauHinhClient cauHinh, Func<CancellationToken, Task<byte[]?>> chupJpeg)
    {
        _cauHinh = cauHinh;
        _chupJpeg = chupJpeg;
    }

    public event EventHandler<TrangThaiEventArgs>? TrangThaiThayDoi;

    public async Task ChayAsync(CancellationToken huyBo)
    {
        huyBo.ThrowIfCancellationRequested();
        if (!_cauHinh.DaDuyet) throw new InvalidOperationException("Thiết bị chưa được duyệt ghép nối.");
        string ma = _cauHinh.DeviceCode;
        string token = _cauHinh.PairingToken;
        var manHinh = Screen.PrimaryScreen ?? throw new InvalidOperationException("Không tìm thấy màn hình chính.");
        await using var video = await ThuMoVideoAsync(huyBo).ConfigureAwait(false);
        huyBo.ThrowIfCancellationRequested();
        var batTay = new ThongDiep
        {
            Loai = LoaiThongDiep.ManHinh, Token = token, DeviceCode = ma,
            DoPhanGiai = $"{manHinh.Bounds.Width} x {manHinh.Bounds.Height}",
            NguoiDung = Environment.UserName,
            CodecManHinh = video is null ? "jpeg" : H264AnnexB.Codec,
            ChieuRongKhung = video?.KichThuoc.Width ?? 0,
            ChieuCaoKhung = video?.KichThuoc.Height ?? 0,
            KhungHinhGiay = video is null ? 0 : NguonVideoManHinh.SoKhungGiay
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
        while (_cauHinh.DaDuyet && _cauHinh.DeviceCode == ma && _cauHinh.PairingToken == token)
        {
            huyBo.ThrowIfCancellationRequested();
            byte[]? khung = video is null ? await _chupJpeg(huyBo).ConfigureAwait(false)
                : dauTien ? video.KhungDau : await video.DocKhungAsync().ConfigureAwait(false);
            if (khung is not { Length: > 0 })
                throw new InvalidOperationException("Không lấy được khung hình. Kiểm tra màn hình chính rồi thử lại.");

            han.CancelAfter(TimeSpan.FromSeconds(2));
            await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(luong, khung, han.Token).ConfigureAwait(false);
            han.CancelAfter(Timeout.InfiniteTimeSpan);
            if (dauTien)
            {
                dauTien = false;
                string dinhDang = video is null ? "JPEG dự phòng" : $"H.264 · {video.BoMaHoa}";
                TrangThaiThayDoi?.Invoke(this, new TrangThaiEventArgs(LoaiTrangThai.DangGiamSatManHinh,
                    $"Đang chia sẻ màn hình chính với {_cauHinh.IpAddress} ({dinhDang})."));
            }
            if (video is null) await Task.Delay(10, huyBo).ConfigureAwait(false);
        }
    }

    private static async Task<NguonVideoManHinh?> ThuMoVideoAsync(CancellationToken huyBo)
    {
        if (TienTrinhVideo.TimFFmpeg() is null) return null;
        try { return await NguonVideoManHinh.MoAsync(huyBo).ConfigureAwait(false); }
        catch (Exception loi) when (!huyBo.IsCancellationRequested &&
            loi is InvalidOperationException or IOException or System.ComponentModel.Win32Exception)
        {
            // Chọn JPEG trước khi bắt tay nếu FFmpeg có mặt nhưng không mở được bộ mã hóa.
            System.Diagnostics.Debug.WriteLine($"Không mở được H.264: {loi.Message}");
            return null;
        }
    }
}
