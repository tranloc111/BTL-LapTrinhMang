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
    // Chỉ bỏ ảnh đã giải mã. Nếu nơi nhận bận, vẫn phải đọc stdout liên tục để
    // FFmpeg không bị chặn ở đầu ra và giữ lại cả chuỗi khung hình cũ.
    private readonly Channel<Bitmap> _anhMoi = Channel.CreateBounded<Bitmap>(new BoundedChannelOptions(1)
    {
        FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true, SingleWriter = true
    }, static anhCu => anhCu.Dispose());
    private readonly Task _ghi, _doc, _phat;
    private readonly Action<Bitmap> _nhanAnh;
    private long _lanNhan = Environment.TickCount64;
    private bool _choKhoa;

    /// <param name="fpsGioiHan">
    /// Giới hạn đầu ra theo số luồng trên lưới (0 = lấy toàn bộ khung nguồn).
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
        // Lọc trước khi đổi sang BGRA. Xuất rawvideo một luồng để tránh giữ lại
        // khung đã giải mã trong hàng đợi của các luồng mã hóa đầu ra.
        string boLoc = fpsGioiHan > 0 ? $"fps={fpsGioiHan},format=bgra" : "format=bgra";
        args.AddRange(new[] { "-f", "h264", "-i", "pipe:0", "-an", "-fps_mode", "passthrough",
            "-vf", boLoc, "-threads", "1", "-f", "rawvideo", "-pix_fmt", "bgra", "pipe:1" });
        _tienTrinh = new TienTrinhVideo(args, _huy.Token);
        _ghi = GhiAsync();
        _phat = PhatAsync();
        // Pipe của Process trên Windows là đồng bộ. Đọc trên luồng riêng để mỗi lần
        // đọc một phần của ảnh BGRA không phải chờ ThreadPool. Hủy sẽ đóng FFmpeg.
        _doc = Task.Factory.StartNew(DocAnh, CancellationToken.None,
            TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }

    public bool DaDung => _ghi.IsCompleted || _doc.IsCompleted || _phat.IsCompleted
        || Environment.TickCount64 - Volatile.Read(ref _lanNhan) > 5000;

    /// <summary>
    /// Nạp một access unit. Trả false CHỈ khi decoder đã chết (cần mở phiên mới);
    /// tràn hàng đợi được tự xử lý bằng cách chờ IDR nên luôn trả true khi còn sống.
    /// </summary>
    public bool ThuGui(byte[] khung)
    {
        if (DaDung) return false;
        if (_choKhoa || _choGiaiMa.Reader.Count > 0)
        {
            // Không cần đợi hàng đầy khi đã có IDR mới thay thế cả chuỗi đang chờ.
            if (H264AnnexB.LaKhungKhoa(khung))
            {
                while (_choGiaiMa.Reader.TryRead(out _)) { }
                _choKhoa = false;
            }
            else if (_choKhoa) return true;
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

    private void DocAnh()
    {
        byte[] bgra = new byte[checked(_rong * _cao * 4)];
        try
        {
            while (!_huy.IsCancellationRequested)
            {
                _tienTrinh.DauRa.ReadExactly(bgra);
                var anh = new Bitmap(_rong, _cao, PixelFormat.Format32bppPArgb);
                try
                {
                    BitmapData data = anh.LockBits(new Rectangle(0, 0, _rong, _cao), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
                    try { Marshal.Copy(bgra, 0, data.Scan0, bgra.Length); }
                    finally { anh.UnlockBits(data); }
                }
                catch
                {
                    anh.Dispose();
                    throw;
                }
                Volatile.Write(ref _lanNhan, Environment.TickCount64);
                if (!_anhMoi.Writer.TryWrite(anh)) anh.Dispose();
            }
        }
        catch (IOException) when (_huy.IsCancellationRequested) { }
        catch (EndOfStreamException)
        {
            throw new IOException("Bộ giải mã video đã dừng. " + _tienTrinh.ChiTietLoi);
        }
        finally { _anhMoi.Writer.TryComplete(); }
    }

    private async Task PhatAsync()
    {
        await foreach (Bitmap anh in _anhMoi.Reader.ReadAllAsync().ConfigureAwait(false))
        {
            if (_huy.IsCancellationRequested) anh.Dispose();
            else _nhanAnh(anh);
        }
    }

    public async ValueTask DisposeAsync()
    {
        _huy.Cancel();
        _choGiaiMa.Writer.TryComplete();
        try { await Task.WhenAll(_ghi, _doc, _phat).ConfigureAwait(false); }
        catch (Exception) when (_huy.IsCancellationRequested) { }
        while (_anhMoi.Reader.TryRead(out Bitmap? anh)) anh.Dispose();
        await _tienTrinh.DisposeAsync().ConfigureAwait(false);
        _huy.Dispose();
    }
}
