using System.Drawing;
using System.Drawing.Imaging;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>
/// Chụp màn hình định kỳ và nén JPEG khi có phiên xem. Luồng stream riêng gọi
/// ChupJpegAsync để gửi khung qua cổng 9101. Thông tin phần cứng (độ phân giải,
/// số màn hình) do HardwareInfoCollector phụ trách — không đọc trùng ở đây.
/// </summary>
public sealed class ScreenCaptureCollector : ITelemetryCollector
{
    private readonly object _khoa = new();
    private byte[]? _khungCuoi;

    public string Ten => "Màn hình";

    public TimeSpan ChuKy => TimeSpan.FromSeconds(30);

    public Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default) =>
        Task.CompletedTask;

    public Task<byte[]?> ChupJpegAsync(CancellationToken huyBo = default)
    {
        if (huyBo.IsCancellationRequested)
        {
            return Task.FromResult<byte[]?>(null);
        }

        try
        {
            var manHinh = System.Windows.Forms.Screen.PrimaryScreen;
            if (manHinh is null)
            {
                return Task.FromResult<byte[]?>(null);
            }

            Rectangle vung = manHinh.Bounds;
            using var bitmap = new Bitmap(vung.Width, vung.Height, PixelFormat.Format24bppRgb);
            using (var ve = Graphics.FromImage(bitmap))
            {
                ve.CopyFromScreen(vung.Location, Point.Empty, vung.Size);
            }

            ImageCodecInfo codec = ImageCodecInfo.GetImageEncoders()
                .First(t => t.MimeType == "image/jpeg");
            using var thamSo = new EncoderParameters(1);
            thamSo.Param[0] = new EncoderParameter(Encoder.Quality, 72L);

            using var boDem = new MemoryStream();
            bitmap.Save(boDem, codec, thamSo);

            lock (_khoa)
            {
                _khungCuoi = boDem.ToArray();
            }

            return Task.FromResult<byte[]?>(_khungCuoi);
        }
        catch (Exception)
        {
            // Màn hình có thể không chụp được (session khóa/headless): giữ khung cũ nếu có.
            lock (_khoa)
            {
                return Task.FromResult(_khungCuoi);
            }
        }
    }
}
