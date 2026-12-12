using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Channels;
using GiamSatTuXa.DungChung.GiaoThuc;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>Giải mã H.264 bằng D3D11VA; chuyển BGRA về WinForms, giữ đúng một ảnh chờ vẽ.</summary>
public sealed class BoGiaiMaVideo : IAsyncDisposable
{
    private readonly TienTrinhVideo _tienTrinh;
    private readonly int _rong, _cao;
    private readonly Channel<byte[]> _choGiaiMa = Channel.CreateBounded<byte[]>(8);
    private readonly CancellationTokenSource _huy;
    private readonly Task _ghi, _doc;
    private readonly Action<Bitmap> _nhanAnh;
    private readonly System.Diagnostics.Stopwatch _tuLanNhan = System.Diagnostics.Stopwatch.StartNew();

    public BoGiaiMaVideo(int rong, int cao, Action<Bitmap> nhanAnh, CancellationToken huyBo, bool dungGpu)
    {
        if (rong < 2 || rong > 1920 || cao < 2 || cao > 1080)
            throw new InvalidDataException("Kích thước video không hợp lệ.");
        _rong = rong; _cao = cao; _nhanAnh = nhanAnh;
        _huy = CancellationTokenSource.CreateLinkedTokenSource(huyBo);
        var args = new List<string> { "-hide_banner", "-loglevel", "error", "-nostdin",
            "-probesize", "32", "-analyzeduration", "0", "-flags", "low_delay" };
        if (dungGpu) args.AddRange(new[] { "-hwaccel", "d3d11va" });
        args.AddRange(new[] { "-f", "h264", "-i", "pipe:0", "-an", "-fps_mode", "passthrough",
            "-vf", "format=bgra", "-threads", "2", "-f", "rawvideo", "-pix_fmt", "bgra", "pipe:1" });
        _tienTrinh = new TienTrinhVideo(args, _huy.Token);
        _ghi = GhiAsync();
        _doc = DocAsync();
    }

    public bool DaDung => _ghi.IsCompleted || _doc.IsCompleted || _tuLanNhan.Elapsed > TimeSpan.FromSeconds(5);

    public bool ThuGui(byte[] khung) => !DaDung && _choGiaiMa.Writer.TryWrite(khung);

    private async Task GhiAsync()
    {
        try
        {
            await foreach (byte[] khung in _choGiaiMa.Reader.ReadAllAsync(_huy.Token).ConfigureAwait(false))
            {
                await _tienTrinh.DauVao.WriteAsync(khung, _huy.Token).ConfigureAwait(false);
                await _tienTrinh.DauVao.FlushAsync(_huy.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (_huy.IsCancellationRequested) { }
    }

    private async Task DocAsync()
    {
        byte[] bgra = new byte[checked(_rong * _cao * 4)];
        try
        {
            while (!_huy.IsCancellationRequested)
            {
                await _tienTrinh.DauRa.ReadExactlyAsync(bgra, _huy.Token).ConfigureAwait(false);
                var anh = new Bitmap(_rong, _cao, PixelFormat.Format32bppPArgb);
                BitmapData data = anh.LockBits(new Rectangle(0, 0, _rong, _cao), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
                try { Marshal.Copy(bgra, 0, data.Scan0, bgra.Length); }
                finally { anh.UnlockBits(data); }
                _tuLanNhan.Restart();
                _nhanAnh(anh);
            }
        }
        catch (OperationCanceledException) when (_huy.IsCancellationRequested) { }
        catch (EndOfStreamException)
        {
            throw new IOException("Bộ giải mã video đã dừng. " + _tienTrinh.ChiTietLoi);
        }
    }

    public async ValueTask DisposeAsync()
    {
        _huy.Cancel();
        _choGiaiMa.Writer.TryComplete();
        try { await Task.WhenAll(_ghi, _doc).ConfigureAwait(false); }
        catch (Exception) when (_huy.IsCancellationRequested) { }
        await _tienTrinh.DisposeAsync().ConfigureAwait(false);
        _huy.Dispose();
    }
}
