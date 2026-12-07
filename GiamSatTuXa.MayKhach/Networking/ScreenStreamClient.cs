using System.Net.Sockets;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayKhach.Config;

namespace GiamSatTuXa.MayKhach.Networking;

/// <summary>
/// Cổng màn hình: gửi bắt tay JSON chứa token, sau đó các khung [4 byte độ dài][JPEG].
/// Chỉ chạy khi Agent đã được duyệt; tự reconnect khi đứt stream.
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
        int lanThatBai = 0;
        while (!huyBo.IsCancellationRequested)
        {
            if (!_cauHinh.DaDuyet)
            {
                try
                {
                    await Task.Delay(1000, huyBo).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }

                continue;
            }

            bool loiStream = false;
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(_cauHinh.IpAddress, _cauHinh.ScreenPort, huyBo).ConfigureAwait(false);
                using NetworkStream luong = client.GetStream();

                var batTay = new ThongDiep
                {
                    Loai = LoaiThongDiep.ManHinh,
                    Token = _cauHinh.PairingToken,
                    DeviceCode = _cauHinh.DeviceCode,
                    DoPhanGiai = "1920 x 1080",
                    NguoiDung = Environment.UserName
                };
                await XuLyGoiTinTcp.GuiJsonAsync(luong, batTay, huyBo).ConfigureAwait(false);

                // Đọc ack bắt tay. Nếu Server từ chối thì ném lỗi với đúng thông báo
                // thay vì để socket bị đóng rồi báo lỗi socket thô khó hiểu.
                ThongDiep? phanHoi = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo)
                    .ConfigureAwait(false);
                if (phanHoi is null || !phanHoi.ThanhCong)
                {
                    throw new InvalidOperationException(
                        phanHoi?.ThongBao is { Length: > 0 } bao
                            ? bao
                            : "Server không phản hồi bắt tay màn hình.");
                }

                lanThatBai = 0;

                BaoTrangThai(
                    LoaiTrangThai.DangGiamSatManHinh,
                    "Đang được giám sát màn hình.");
                GiamSat = true;

                while (!huyBo.IsCancellationRequested && _cauHinh.DaDuyet)
                {
                    byte[]? jpeg = await _chupJpeg(huyBo).ConfigureAwait(false);
                    if (jpeg is not null && jpeg.Length > 0)
                    {
                        await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(luong, jpeg, huyBo).ConfigureAwait(false);
                    }

                    try
                    {
                        await Task.Delay(2000, huyBo).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                    }
                }
            }
            catch (OperationCanceledException) when (huyBo.IsCancellationRequested)
            {
                break;
            }
            catch (Exception loi)
            {
                // Lỗi stream màn hình KHÔNG phải lỗi kết nối dữ liệu: dùng LoaiManHinh
                // để Form chỉ cập nhật chi tiết/footer, không bật lại nút Kết nối.
                loiStream = true;
                lanThatBai++;
                BaoTrangThai(
                    LoaiTrangThai.LoiManHinh,
                    $"Stream màn hình tạm dừng: {loi.Message}. Thử lại sau {Math.Min(30, 2 * lanThatBai)} giây.");
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(Math.Min(30, 2 * lanThatBai)), huyBo)
                        .ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }
            }
            finally
            {
                if (GiamSat)
                {
                    GiamSat = false;

                    // Khi đã phát LoaiManHinh thì không phát KetThucGiamSat nữa:
                    // nếu không, thông điệp lỗi (gồm nguyên nhân) sẽ bị ghi đè
                    // bằng thông điệp chung chung "Đã kết thúc phiên xem màn hình".
                    if (!loiStream)
                    {
                        BaoTrangThai(LoaiTrangThai.KetThucGiamSat, "Đã kết thúc phiên xem màn hình.");
                    }
                }
            }
        }
    }

    public bool GiamSat { get; private set; }

    private void BaoTrangThai(LoaiTrangThai loai, string thongBao) =>
        TrangThaiThayDoi?.Invoke(this, new TrangThaiEventArgs(loai, thongBao));
}
