using System.Diagnostics;
using System.Runtime.InteropServices;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>
/// GHI NHẬN HOẠT ĐỘNG: cửa sổ/ứng dụng đang được người dùng sử dụng và thời gian không thao tác.
/// Chỉ đọc tiêu đề cửa sổ và tên tiến trình; không đọc nội dung bên trong cửa sổ.
/// Mẫu mới được gửi khi cửa sổ đổi, hoặc lặp lại mỗi 2 phút để màn hình quản trị biết máy còn hoạt động.
/// </summary>
public sealed class UserActivityCollector : ITelemetryCollector
{
    private static readonly TimeSpan ChuKyGuiLai = TimeSpan.FromMinutes(2);

    private static readonly HashSet<string> TienTrinhHeThong = new(StringComparer.OrdinalIgnoreCase)
    {
        "LockApp.exe",
        "LogonUI.exe",
        "SearchHost.exe",
        "StartMenuExperienceHost.exe",
        "ShellExperienceHost.exe",
        "TextInputHost.exe"
    };

    private string _tieuDeCu = string.Empty;
    private string _tienTrinhCu = string.Empty;
    private DateTime _lanGuiCuoi = DateTime.MinValue;

    public string Ten => "Hoạt động người dùng";

    public TimeSpan ChuKy => TimeSpan.FromSeconds(15);

    public Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default)
    {
        if (huyBo.IsCancellationRequested)
        {
            return Task.CompletedTask;
        }

        IntPtr cuaSo = GetForegroundWindow();
        if (cuaSo == IntPtr.Zero)
        {
            return Task.CompletedTask;
        }

        string tieuDe = LayTieuDe(cuaSo).Trim();
        string tienTrinh = LayTienTrinh(cuaSo).Trim();
        if (tieuDe.Length == 0 && tienTrinh.Length == 0)
        {
            return Task.CompletedTask;
        }

        if (TienTrinhHeThong.Contains(tienTrinh)
            || string.Equals(tieuDe, "Program Manager", StringComparison.OrdinalIgnoreCase)
            || tieuDe == "—")
        {
            return Task.CompletedTask;
        }

        DateTime bayGio = DateTime.Now;
        bool doiCuaSo = !string.Equals(tieuDe, _tieuDeCu, StringComparison.Ordinal)
            || !string.Equals(tienTrinh, _tienTrinhCu, StringComparison.OrdinalIgnoreCase);
        bool denGioGuiLai = bayGio - _lanGuiCuoi >= ChuKyGuiLai;
        if (!doiCuaSo && !denGioGuiLai)
        {
            return Task.CompletedTask;
        }

        _tieuDeCu = tieuDe;
        _tienTrinhCu = tienTrinh;
        _lanGuiCuoi = bayGio;

        var mau = new ActivitySample
        {
            ObservedAt = bayGio,
            ProcessName = tienTrinh,
            WindowTitle = tieuDe,
            IdleSeconds = LaySoGiayKhongThaoTac()
        };

        capNhat(data => data.Activities.Add(mau));
        return Task.CompletedTask;
    }

    private static string LayTieuDe(IntPtr hwnd)
    {
        var boDem = new System.Text.StringBuilder(512);
        GetWindowText(hwnd, boDem, boDem.Capacity);
        return boDem.Length > 0 ? boDem.ToString() : string.Empty;
    }

    private static string LayTienTrinh(IntPtr hwnd)
    {
        try
        {
            GetWindowThreadProcessId(hwnd, out uint pid);
            if (pid == 0)
            {
                return string.Empty;
            }

            using Process tienTrinh = Process.GetProcessById((int)pid);
            return tienTrinh.ProcessName + ".exe";
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static int LaySoGiayKhongThaoTac()
    {
        var thongTin = new LASTINPUTINFO
        {
            cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>()
        };

        if (!GetLastInputInfo(ref thongTin))
        {
            return 0;
        }

        uint daTroi = unchecked((uint)Environment.TickCount) - thongTin.dwTime;
        return daTroi > int.MaxValue ? 0 : (int)(daTroi / 1000);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct LASTINPUTINFO
    {
        public uint cbSize;
        public uint dwTime;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
}
