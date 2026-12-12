using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Channels;
using GiamSatTuXa.DungChung.GiaoThuc;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Giải mã H.264 bằng D3D11VA; chuyển BGRA về WinForms, giữ đúng một ảnh chờ vẽ.
/// Khi hàng đợi tràn (nhiều luồng cùng lúc, máy yếu) thì bỏ backlog và đồng bộ lại
/// ở IDR tiếp theo NGAY TRONG decoder: không ném lỗi, không kết nối lại phiên.
/// </summary>
public sealed class BoGiaiMaVideo : IAsyncDisposable
{
    private readonly TienTrinhVideo _tienTrinh;
    private readonly int _rong, _cao;
    private readonly Channel<byte[]> _choGiaiMa = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(32)
    {
        FullMode = BoundedChannelFullMode.Wait, SingleReader = false, SingleWriter = false
    });
    private readonly CancellationTokenSource _huy;
    private readonly Task _ghi, _doc;
    private readonly Action<Bitmap> _nhanAnh;
    private readonly System.Diagnostics.Stopwatch _tuLanNhan = System.Diagnostics.Stopwatch.StartNew();
    private volatile bool _choKhoa;

    /// <param name="fpsGioiHan">
    /// Giới hạn khung giải mã ra pipe (0 = lấy toàn bộ). Ô lưới dùng 15 fps để 9
    /// decoder cùng chạy không bị tràn; xem lớn dùng toàn bộ khung của nguồn.
    /// </param>
    public BoGiaiMaVideo(int rong, int cao, Action<Bitmap> nhanAnh, CancellationToken huyBo, bool dungGpu, int fpsGioiHan = 0)
    {
        if (rong < 2 || rong > 1920 || cao < 2 || cao > 1080)
            throw new InvalidDataException("Kích thước video không hợp lệ.");
        _rong = rong; _cao = cao; _nhanAnh = nhanAnh;
        _huy = CancellationTokenSource.CreateLinkedTokenSource(huyBo);
        var args = new List<string> { "-hide_banner", "-loglevel", "error", "-nostdin",
            "-probesize", "32", "-analyzeduration", "0", "-flags", "low_delay" };
        if (dungGpu) args.AddRange(new[] { "-hwaccel", "d3d11va" });
        // fps (nếu có) chạy TRƯỚC format=bgra: chỉ tải về CPU số khung thực sự vẽ,
        // cắt một nửa chi phí pipe + Bitmap cho mỗi ô lưới.
        string boLoc = fpsGioiHan > 0 ? $"fps={fpsGioiHan},format=bgra" : "format=bgra";
        args.AddRange(new[] { "-f", "h264", "-i", "pipe:0", "-an", "-fps_mode", "passthrough",
            "-vf", boLoc, "-threads", "2", "-f", "rawvideo", "-pix_fmt", "bgra", "pipe:1" });
        _tienTrinh = new TienTrinhVideo(args, _huy.Token);
        _ghi = GhiAsync();
        _doc = DocAsync();
    }

    public bool DaDung => _ghi.IsCompleted || _doc.IsCompleted || _tuLanNhan.Elapsed > TimeSpan.FromSeconds(5);

    /// <summary>
    /// Nạp một access unit. Trả false CHỈ khi decoder đã chết (cần mở phiên mới);
    /// tràn hàng đợi được tự xử lý bằng cách chờ IDR nên luôn trả true khi còn sống.
    /// </summary>
    public bool ThuGui(byte[] khung)
    {
        if (DaDung) return false;
        if (_choKhoa)
        {
            // Đang chờ IDR sau lần tràn trước: bỏ P-frame cho đến khi có khung khóa.
            if (!H264AnnexB.LaKhungKhoa(khung)) return true;
            while (_choGiaiMa.Reader.TryRead(out _)) { }
            _choKhoa = false;
        }
        if (_choGiaiMa.Writer.TryWrite(khung)) return true;

        // Hàng đợi đầy: bỏ ngay backlog (khung mới nhất nếu là IDR được giữ lại),
        // không kết nối lại — mất tối đa một chu kỳ IDR (1 giây) để đồng bộ.
        while (_choGiaiMa.Reader.TryRead(out _)) { }
        if (H264AnnexB.LaKhungKhoa(khung))
        {
            _choGiaiMa.Writer.TryWrite(khung);
            return true;
        }
        _choKhoa = true;
        return true;
    }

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
