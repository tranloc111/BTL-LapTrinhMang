using System.Drawing;
using GiamSatTuXa.DungChung.GiaoThuc;

namespace GiamSatTuXa.MayKhach.Networking;

/// <summary>Chế độ mã hóa video chia sẻ màn hình.</summary>
public enum CheDoVideo
{
    /// <summary>60 FPS / 5000 kbit/s — mặc định cho máy và mạng đủ nhanh.</summary>
    Cao,
    /// <summary>30 FPS / 2500 kbit/s — tự động chuyển khi máy yếu hoặc mạng nghẽn.</summary>
    TietKiem
}

/// <summary>Desktop Duplication qua FFmpeg, H.264 không B-frame, IDR mỗi giây.</summary>
public sealed class NguonVideoManHinh : IAsyncDisposable
{
    public const int SoKhungGiayCao = 60;
    public const int SoKhungGiayTietKiem = 30;

    private readonly TienTrinhVideo _tienTrinh;
    private readonly IAsyncEnumerator<byte[]> _khung;
    public byte[] KhungDau { get; }
    public Size KichThuoc { get; }
    public string BoMaHoa { get; }
    public CheDoVideo CheDo { get; }
    public int SoKhungGiay => CheDo == CheDoVideo.Cao ? SoKhungGiayCao : SoKhungGiayTietKiem;

    private NguonVideoManHinh(TienTrinhVideo tienTrinh, IAsyncEnumerator<byte[]> khung,
        byte[] khungDau, Size kichThuoc, string boMaHoa, CheDoVideo cheDo)
    {
        _tienTrinh = tienTrinh; _khung = khung;
        KhungDau = khungDau; KichThuoc = kichThuoc; BoMaHoa = boMaHoa;
        CheDo = cheDo;
    }

    public static async Task<NguonVideoManHinh> MoAsync(CancellationToken huyBo, CheDoVideo cheDo = CheDoVideo.Cao)
    {
        Rectangle vung = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
        double tyLe = Math.Min(1, Math.Min(1280.0 / vung.Width, 720.0 / vung.Height));
        var kichThuoc = new Size(Math.Max(2, (int)(vung.Width * tyLe) / 2 * 2),
            Math.Max(2, (int)(vung.Height * tyLe) / 2 * 2));
        string? loiCuoi = null;
        foreach (string boMaHoa in new[] { "h264_amf", "h264_nvenc", "h264_qsv", "libx264" })
        {
            huyBo.ThrowIfCancellationRequested();
            var tienTrinh = new TienTrinhVideo(TaoThamSo(boMaHoa, kichThuoc, cheDo), huyBo);
            var khung = H264AnnexB.DocKhungAsync(tienTrinh.DauRa, huyBo).GetAsyncEnumerator(huyBo);
            Task<bool> docDau = khung.MoveNextAsync().AsTask();
            bool daMo = false;
            try
            {
                using var han = CancellationTokenSource.CreateLinkedTokenSource(huyBo);
                han.CancelAfter(TimeSpan.FromSeconds(6));
                bool coKhung = await docDau.WaitAsync(han.Token).ConfigureAwait(false);
                if (coKhung)
                {
                    daMo = true;
                    return new NguonVideoManHinh(tienTrinh, khung, khung.Current, kichThuoc, boMaHoa, cheDo);
                }
                loiCuoi = tienTrinh.ChiTietLoi;
            }
            catch (OperationCanceledException) when (!huyBo.IsCancellationRequested)
            {
                loiCuoi = "Quá thời gian khởi tạo bộ mã hóa " + boMaHoa;
            }
            catch (Exception loi) when (!huyBo.IsCancellationRequested)
            {
                loiCuoi = loi.Message + " " + tienTrinh.ChiTietLoi;
            }
            finally
            {
                if (!daMo)
                {
                    await tienTrinh.DisposeAsync().ConfigureAwait(false);
                    try { await docDau.ConfigureAwait(false); }
                    catch (Exception) { }
                    await khung.DisposeAsync().ConfigureAwait(false);
                }
            }
        }
        throw new InvalidOperationException("Không khởi tạo được Desktop Duplication/H.264. " + loiCuoi);
    }

    public async Task<byte[]?> DocKhungAsync() =>
        await _khung.MoveNextAsync().ConfigureAwait(false) ? _khung.Current : null;

    private static IEnumerable<string> TaoThamSo(string boMaHoa, Size kichThuoc, CheDoVideo cheDo)
    {
        int fps = cheDo == CheDoVideo.Cao ? SoKhungGiayCao : SoKhungGiayTietKiem;
        string bitrate = cheDo == CheDoVideo.Cao ? "5000k" : "2500k";
        var args = new List<string>
        {
            "-hide_banner", "-loglevel", "warning", "-nostdin",
            "-f", "lavfi", "-i", $"ddagrab=framerate={fps}:draw_mouse=1",
            "-vf", $"hwdownload,format=bgra,scale={kichThuoc.Width}:{kichThuoc.Height}:flags=fast_bilinear,format=nv12",
            "-an", "-c:v", boMaHoa, "-b:v", bitrate, "-g", fps.ToString(), "-bf", "0"
        };
        args.AddRange(boMaHoa switch
        {
            "h264_amf" => new[] { "-usage", "ultralowlatency", "-quality", "speed", "-rc", "cbr", "-header_spacing", fps.ToString(), "-async_depth", "1", "-latency", "1", "-aud", "0", "-forced_idr", "1" },
            "h264_nvenc" => new[] { "-preset", "p1", "-tune", "ull", "-zerolatency", "1", "-rc", "cbr", "-forced-idr", "1" },
            "h264_qsv" => new[] { "-preset", "veryfast", "-async_depth", "1", "-look_ahead", "0", "-repeat_pps", "1", "-forced_idr", "1" },
            _ => new[] { "-preset", "ultrafast", "-tune", "zerolatency", "-x264-params", "repeat-headers=1:scenecut=0" }
        });
        // Chuẩn hóa đúng một AUD/frame; một số encoder tự thêm AUD dù bitstream filter cũng thêm.
        args.AddRange(new[] { "-force_key_frames", "expr:gte(t,n_forced*1)",
            "-bsf:v", "h264_metadata=aud=remove,h264_metadata=aud=insert",
            "-flush_packets", "1", "-f", "h264", "pipe:1" });
        return args;
    }

    public async ValueTask DisposeAsync()
    {
        await _tienTrinh.DisposeAsync().ConfigureAwait(false);
        await _khung.DisposeAsync().ConfigureAwait(false);
    }
}
