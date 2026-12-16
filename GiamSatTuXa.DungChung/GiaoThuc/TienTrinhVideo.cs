using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace GiamSatTuXa.DungChung.GiaoThuc;

/// <summary>Chạy FFmpeg bằng pipe; luôn thu stderr và dừng tiến trình khi hủy/thoát ứng dụng.</summary>
public sealed class TienTrinhVideo : IAsyncDisposable
{
    private readonly Process _tienTrinh;
    private readonly SafeFileHandle? _job;
    private readonly Task _docLoi;
    private readonly Queue<string> _loi = new();
    private readonly CancellationTokenRegistration _dangKy;

    public Stream DauRa => _tienTrinh.StandardOutput.BaseStream;
    public Stream DauVao => _tienTrinh.StandardInput.BaseStream;
    public string ChiTietLoi { get { lock (_loi) return string.Join(Environment.NewLine, _loi); } }

    public static string? TimFFmpeg()
    {
        string? cauHinh = Environment.GetEnvironmentVariable("GIAMSATTUXA_FFMPEG");
        if (!string.IsNullOrWhiteSpace(cauHinh) && File.Exists(cauHinh)) return cauHinh;
        string dongGoi = Path.Combine(AppContext.BaseDirectory, "ffmpeg", "ffmpeg.exe");
        if (File.Exists(dongGoi)) return dongGoi;
        foreach (string thuMuc in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            string tep = Path.Combine(thuMuc.Trim('"'), "ffmpeg.exe");
            if (File.Exists(tep)) return tep;
        }
        return null;
    }

    public TienTrinhVideo(IEnumerable<string> thamSo, CancellationToken huyBo)
    {
        var thongTin = new ProcessStartInfo(TimFFmpeg()
            ?? throw new FileNotFoundException("Thiếu FFmpeg. Chạy tools/ChuanBi-FFmpeg.ps1 rồi build lại."))
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true
        };
        foreach (string tham in thamSo) thongTin.ArgumentList.Add(tham);
        _tienTrinh = Process.Start(thongTin) ?? throw new InvalidOperationException("Không khởi động được FFmpeg.");
        _job = GanJob(_tienTrinh);
        _docLoi = Task.Run(async () =>
        {
            while (await _tienTrinh.StandardError.ReadLineAsync().ConfigureAwait(false) is { } dong)
            {
                lock (_loi)
                {
                    _loi.Enqueue(dong);
                    while (_loi.Count > 24) _loi.Dequeue();
                }
            }
        });
        _dangKy = huyBo.Register(Dung);
    }

    private void Dung()
    {
        try { if (!_tienTrinh.HasExited) _tienTrinh.Kill(entireProcessTree: true); }
        catch (InvalidOperationException) { }
        catch (System.ComponentModel.Win32Exception) { }
    }

    public async ValueTask DisposeAsync()
    {
        _dangKy.Dispose();
        Dung();
        await _tienTrinh.WaitForExitAsync().ConfigureAwait(false);
        await _docLoi.ConfigureAwait(false);
        _job?.Dispose();
        _tienTrinh.Dispose();
    }

    // Kill-on-close cũng dọn FFmpeg khi Client/Quản trị bị kill đột ngột.
    private static SafeFileHandle? GanJob(Process tienTrinh)
    {
        if (!OperatingSystem.IsWindows()) return null;
        SafeFileHandle job = CreateJobObject(IntPtr.Zero, null);
        var gioiHan = new JobExtendedLimit { BasicLimitInformation = new JobBasicLimit { LimitFlags = 0x2000 } };
        if (job.IsInvalid || !SetInformationJobObject(job, 9, ref gioiHan, (uint)Marshal.SizeOf<JobExtendedLimit>())
            || !AssignProcessToJobObject(job, tienTrinh.Handle))
        {
            job.Dispose();
            return null;
        }
        return job;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct JobBasicLimit
    {
        public long PerProcessUserTimeLimit, PerJobUserTimeLimit;
        public uint LimitFlags;
        public UIntPtr MinimumWorkingSetSize, MaximumWorkingSetSize;
        public uint ActiveProcessLimit;
        public UIntPtr Affinity;
        public uint PriorityClass, SchedulingClass;
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct IoCounters { public ulong A, B, C, D, E, F; }
    [StructLayout(LayoutKind.Sequential)]
    private struct JobExtendedLimit
    {
        public JobBasicLimit BasicLimitInformation;
        public IoCounters IoInfo;
        public UIntPtr ProcessMemoryLimit, JobMemoryLimit, PeakProcessMemoryUsed, PeakJobMemoryUsed;
    }
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern SafeFileHandle CreateJobObject(IntPtr attributes, string? name);
    [DllImport("kernel32.dll")]
    private static extern bool SetInformationJobObject(SafeFileHandle job, int infoClass, ref JobExtendedLimit info, uint length);
    [DllImport("kernel32.dll")]
    private static extern bool AssignProcessToJobObject(SafeFileHandle job, IntPtr process);
}
