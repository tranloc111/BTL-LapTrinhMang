using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>
/// Chụp màn hình định kỳ và nén JPEG khi có phiên xem. Luồng stream riêng gọi
/// ChupJpegAsync để gửi khung qua cổng 9101. Ảnh được co về kích thước tối đa
/// (mặc định 1280x720) trước khi nén để đạt ~30 khung/giây; bao gồm con trỏ chuột.
/// </summary>
public sealed class ScreenCaptureCollector : ITelemetryCollector
{
    private readonly object _khoa = new();
    private byte[]? _khungCuoi;

    /// <summary>Kích thước tối đa của khung trước khi nén (giúp lên ~30 fps).</summary>
    private const int MaxWidth = 1280;
    private const int MaxHeight = 720;

    [StructLayout(LayoutKind.Sequential)]
    private struct Point { public int X; public int Y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct CursorInfo
    {
        public int cbSize;
        public int flags;
        public IntPtr hCursor;
        public Point ptScreenPos;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetCursorInfo(out CursorInfo pci);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DrawIconEx(IntPtr hdc, int xLeft, int yTop, IntPtr hIcon,
        int cxWidth, int cyHeight, int istepIfAniCur, IntPtr hbrFlickerFreeDraw, int diFlags);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetIconInfo(IntPtr hIcon, out IconInfo piconinfo);

    [StructLayout(LayoutKind.Sequential)]
    private struct IconInfo
    {
        public bool fIcon;
        public int xHotspot;
        public int yHotspot;
        public IntPtr hbmMask;
        public IntPtr hbmColor;
    }

    private const int CURSOR_SHOWING = 0x00000001;
    private const int DI_NORMAL = 0x0003;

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

            // Kích thước xuất ra: giữ nguyên nếu nhỏ, ngược lại co về MaxWidth/MaxHeight.
            int outWidth = vung.Width;
            int outHeight = vung.Height;
            bool canhNho = vung.Width > MaxWidth || vung.Height > MaxHeight;
            if (canhNho)
            {
                double tyLe = Math.Min((double)MaxWidth / vung.Width, (double)MaxHeight / vung.Height);
                outWidth = Math.Max(1, (int)Math.Round(vung.Width * tyLe));
                outHeight = Math.Max(1, (int)Math.Round(vung.Height * tyLe));
            }

            using var bitmapFull = new Bitmap(vung.Width, vung.Height, PixelFormat.Format24bppRgb);
            using (var veFull = Graphics.FromImage(bitmapFull))
            {
                veFull.CopyFromScreen(vung.Location, System.Drawing.Point.Empty, vung.Size);
            }

            using var bitmap = canhNho
                ? new Bitmap(outWidth, outHeight, PixelFormat.Format24bppRgb)
                : new Bitmap(bitmapFull);

            using (var ve = Graphics.FromImage(bitmap))
            {
                if (canhNho)
                {
                    ve.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    ve.DrawImage(bitmapFull, new Rectangle(0, 0, outWidth, outHeight));
                    ve.InterpolationMode = InterpolationMode.Default;
                }

                // Vẽ con trỏ chuột nếu đang hiển thị (tọa độ đã được co tỉ lệ).
                CursorInfo ci = default;
                ci.cbSize = Marshal.SizeOf<CursorInfo>();
                if (GetCursorInfo(out ci) && (ci.flags & CURSOR_SHOWING) != 0 && ci.hCursor != IntPtr.Zero)
                {
                    double sx = (double)outWidth / vung.Width;
                    double sy = (double)outHeight / vung.Height;
                    int x = (int)Math.Round((ci.ptScreenPos.X - vung.Left) * sx);
                    int y = (int)Math.Round((ci.ptScreenPos.Y - vung.Top) * sy);
                    DrawIconEx(ve.GetHdc(), x, y, ci.hCursor, 0, 0, 0, IntPtr.Zero, DI_NORMAL);
                    ve.ReleaseHdc();
                }
            }

            ImageCodecInfo codec = ImageCodecInfo.GetImageEncoders()
                .First(t => t.MimeType == "image/jpeg");
            using var thamSo = new EncoderParameters(1);
            thamSo.Param[0] = new EncoderParameter(Encoder.Quality, 70L);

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
