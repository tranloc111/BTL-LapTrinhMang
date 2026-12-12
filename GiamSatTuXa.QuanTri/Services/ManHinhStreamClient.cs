using System.Net.Sockets;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Phiên xem màn hình real-time của Quản trị: kết nối cổng xem của Server
/// (mặc định 9102), bắt tay JSON loại "xem-man-hinh" rồi nhận liên tục các khung
/// [4 byte độ dài][H.264/JPEG] Server đẩy thẳng từ bộ nhớ, không qua CSDL.
/// Tự kết nối lại khi đứt; mọi lỗi được nuốt và thử lại với backoff, không làm sập UI.
/// </summary>
public sealed class ManHinhStreamClient
{
    /// <summary>Ảnh đã giải mã; bên nhận sở hữu và phải Dispose ảnh.</summary>
    public event EventHandler<Bitmap>? KhungMoi;
    public event EventHandler<string>? DinhDangThayDoi;

    public async Task ChayAsync(string maThietBi, CancellationToken huyBo)
    {
        int lanThatBai = 0;
        bool dungGpu = true;
        while (!huyBo.IsCancellationRequested)
        {
            try
            {
                UngDungOptions tuyChon = CauHinhUngDung.Doc();
                using var client = new TcpClient();
                await client.ConnectAsync(tuyChon.ServerAddress, tuyChon.ViewPort, huyBo)
                    .ConfigureAwait(false);
                client.NoDelay = true;
                using NetworkStream luong = client.GetStream();

                await XuLyGoiTinTcp.GuiJsonAsync(
                        luong,
                        new ThongDiep
                        {
                            Loai = LoaiThongDiep.XemManHinh,
                            DeviceCode = maThietBi
                        },
                        huyBo)
                    .ConfigureAwait(false);

                ThongDiep? phanHoi = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo)
                    .ConfigureAwait(false);
                if (phanHoi is null || !phanHoi.ThanhCong)
                {
                    throw new InvalidOperationException(
                        phanHoi?.ThongBao is { Length: > 0 } bao
                            ? bao
                            : "Server không phản hồi bắt tay xem màn hình.");
                }

                lanThatBai = 0;
                bool h264 = phanHoi.CodecManHinh == H264AnnexB.Codec;
                DinhDangThayDoi?.Invoke(this, h264 ? "H.264 · " + (dungGpu ? "GPU" : "CPU") : "JPEG");
                await using var giaiMa = h264
                    ? new BoGiaiMaVideo(phanHoi.ChieuRongKhung, phanHoi.ChieuCaoKhung, NhanAnh, huyBo, dungGpu)
                    : null;

                while (!huyBo.IsCancellationRequested)
                {
                    byte[]? khung = await XuLyGoiTinTcp
                        .NhanKhungNhiPhanAsync(luong, XuLyGoiTinTcp.KichThuocToiDaAnh, huyBo)
                        .ConfigureAwait(false);
                    if (khung is null)
                    {
                        break;
                    }

                    if (giaiMa is not null)
                    {
                        if (!giaiMa.ThuGui(khung))
                        {
                            // Khởi động lại decoder/phiên xem để nhận lại IDR; không tích hàng đợi.
                            if (giaiMa.DaDung) dungGpu = false;
                            throw new IOException("Bộ giải mã không theo kịp luồng video.");
                        }
                    }
                    else
                    {
                        using var ms = new MemoryStream(khung);
                        using var anh = Image.FromStream(ms);
                        NhanAnh(new Bitmap(anh));
                    }
                }
            }
            catch (OperationCanceledException) when (huyBo.IsCancellationRequested)
            {
                break;
            }
            catch (Exception)
            {
                // Mất kết nối Server hoặc phiên xem bị đóng: tự thử lại sau,
                // lỗi stream không được làm sập UI (đường dự phòng đọc CSDL giữ hình).
                lanThatBai++;
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(Math.Min(5, lanThatBai)), huyBo)
                        .ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }
            }
        }
    }

    private void NhanAnh(Bitmap anh)
    {
        EventHandler<Bitmap>? nhan = KhungMoi;
        if (nhan is null) anh.Dispose();
        else nhan.Invoke(this, anh);
    }
}
