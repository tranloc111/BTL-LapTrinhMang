using System.Runtime.InteropServices;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>
/// ĐẾM SỰ KIỆN BÀN PHÍM/CHUỘT — KHÔNG ĐỌC NỘI DUNG.
/// Hook chỉ tăng bộ đếm khi có KEYDOWN/MOUSEDOWN/WHEEL; KHÔNG gọi MapVirtualKey/
/// ToUnicode, KHÔNG lưu scan code, KHÔNG giữ buffer ký tự, KHÔNG map ra ký tự nào.
/// Dữ liệu gửi đi là số lượng sự kiện trong kỳ, không phải nội dung người dùng gõ.
/// </summary>
public sealed class InputActivityCollector : ITelemetryCollector, IDisutableBoSung, IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WhMouseLl = 14;
    private const int WmKeyDown = 0x0100;
    private const int WmSysKeyDown = 0x0104;
    private const int WmLButtonDown = 0x0201;
    private const int WmRButtonDown = 0x0204;
    private const int WmMButtonDown = 0x0207;
    private const int WmMouseWheel = 0x020A;
    private const int WmQuit = 0x0012;

    private readonly HookProc _banPhimCallback;
    private readonly HookProc _chuotCallback;
    private readonly DateTime _batDau = DateTime.Now;
    private readonly string _maPhien = $"IN-{Environment.MachineName}-{Guid.NewGuid():N}"[..28];

    private IntPtr _banPhimHook;
    private IntPtr _chuotHook;
    private Thread? _luong;
    private uint _maLuong;
    private long _demTrongKy;
    private long _tongSuKien;
    private bool _dangChay;
    private bool _daHuy;

    public InputActivityCollector()
    {
        _banPhimCallback = XuLyBanPhim;
        _chuotCallback = XuLyChuot;
    }

    public string Ten => "Hoạt động nhập liệu";

    public TimeSpan ChuKy => TimeSpan.FromSeconds(5);

    public void BatDau()
    {
        if (_dangChay)
        {
            return;
        }

        _dangChay = true;
        _luong = new Thread(VongHook)
        {
            IsBackground = true,
            Name = "InputActivityCollector"
        };
        _luong.Start();
    }

    public Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default)
    {
        int suKien = (int)Math.Min(int.MaxValue, Interlocked.Exchange(ref _demTrongKy, 0));
        long tong = Interlocked.Add(ref _tongSuKien, suKien);

        capNhat(data =>
        {
            data.InputPoints.Add(new InputPointSample
            {
                RecordedAt = DateTime.Now,
                EventCount = suKien
            });

            data.InputSessions = new List<InputSessionSample>
            {
                new()
                {
                    Id = _maPhien,
                    UserName = Environment.UserName,
                    StartedAt = _batDau,
                    EventCount = (int)Math.Min(int.MaxValue, tong),
                    DurationSeconds = Math.Max(0, (long)(DateTime.Now - _batDau).TotalSeconds),
                    Status = "Đang hoạt động"
                }
            };
        });

        return Task.CompletedTask;
    }

    public void Dung() => Dispose();

    public void Dispose()
    {
        if (_daHuy)
        {
            return;
        }

        _daHuy = true;
        if (_maLuong != 0)
        {
            PostThreadMessage(_maLuong, WmQuit, IntPtr.Zero, IntPtr.Zero);
        }

        if (_banPhimHook != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_banPhimHook);
        }

        if (_chuotHook != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_chuotHook);
        }
    }

    private void VongHook()
    {
        _maLuong = GetCurrentThreadId();
        IntPtr module = GetModuleHandle(null);
        _banPhimHook = SetWindowsHookEx(WhKeyboardLl, _banPhimCallback, module, 0);
        _chuotHook = SetWindowsHookEx(WhMouseLl, _chuotCallback, module, 0);

        var thongDiep = new Msg();
        while (!_daHuy && GetMessage(out thongDiep, IntPtr.Zero, 0, 0) > 0)
        {
            // Chỉ cần một message loop để hook low-level hoạt động; nội dung message bị bỏ qua.
        }

        Dispose();
    }

    private IntPtr XuLyBanPhim(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && (wParam == (IntPtr)WmKeyDown || wParam == (IntPtr)WmSysKeyDown))
        {
            Interlocked.Increment(ref _demTrongKy);
        }

        return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
    }

    private IntPtr XuLyChuot(int nCode, IntPtr wParam, IntPtr lParam)
    {
        long loai = wParam.ToInt64();
        if (nCode >= 0 &&
            (loai == WmLButtonDown || loai == WmRButtonDown ||
             loai == WmMButtonDown || loai == WmMouseWheel))
        {
            Interlocked.Increment(ref _demTrongKy);
        }

        return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
    }

    private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct Msg
    {
        public IntPtr Hwnd;
        public uint Message;
        public IntPtr WParam;
        public IntPtr LParam;
        public uint Time;
        public Point Pt;
        public uint LPrivate;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, HookProc callback, IntPtr hMod, uint threadId);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hook);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hook, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr GetModuleHandle(string? moduleName);

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetMessage(out Msg msg, IntPtr hwnd, uint min, uint max);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PostThreadMessage(uint threadId, uint msg, IntPtr wParam, IntPtr lParam);
}
