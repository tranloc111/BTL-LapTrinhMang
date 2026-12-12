using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Khung hiển thị màn hình Client real-time.
/// - Nhận video H.264/JPEG từ Server qua cổng xem (9102).
/// - Khung mới nhất được vẽ ngay qua BeginInvoke (dồn về 1 lần khi UI bận),
///   FPS đếm khung thực sự được vẽ.
/// - Vẽ giữ tỷ lệ gốc (letterbox), hỗ trợ zoom/pan chuột, hiển thị FPS thực tế.
/// </summary>
public sealed class ManHinhGiaLap : Control
{
    /// <summary>Fps giải mã khi ở chế độ lưới (9 ô); xem lớn lấy toàn bộ khung nguồn.</summary>
    private const int FpsLuoi = 15;

    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly System.Windows.Forms.Timer _frameTimer = new();
    private string _tenThietBi = "—";
    private string _nguoiDung = "—";
    private string _maPhien = "—";
    private string _maThietBi = string.Empty;
    private string _doPhanGiai = "1920 x 1080";
    private bool _dangChiaSe;
    private string _thongBaoDung = "Phiên đã kết thúc";
    private Bitmap? _frameAnh;
    private byte[]? _khungGoc;
    private ManHinhStreamClient? _stream;
    private CancellationTokenSource? _huyStream;
    private string? _maStream;
    private DateTime _luuStream = DateTime.MinValue;

    // Zoom/Pan
    private float _zoom = 1.0f;
    private PointF _pan = PointF.Empty;
    private Point _lastMouse = Point.Empty;
    private bool _dangKeo;

    // FPS counter
    private readonly Queue<DateTime> _khungNhan = new();
    private float _fpsHienThi = 0;
    private readonly object _khoaAnh = new();
    private Bitmap? _anhChoVe;
    private long _soKhungVe;
    private long _soKhungDaDem;
    private string _dinhDangVideo = "";
    private bool _dangDocAnhDuPhong;
    private bool _tamDung;
    private bool _cheDoLuoi;
    private volatile bool _dangKeoVe;
    private LinearGradientBrush? _nenBrush;
    private Size _nenKichThuoc = Size.Empty;
    private IntPtr _hDib;
    private IntPtr _hDibBits;
    private int _dibRong, _dibCao;
    private Bitmap? _dibCua;

    public long SoKhungDaVe { get; private set; }

    /// <summary>Khung đã nhận từ stream (mục tiêu so với SoKhungDaVe để biết mất ở khâu nào).</summary>
    public long SoKhungNhan { get; private set; }
    public DateTime? LanNhanKhung { get; private set; }
    public bool ChoPhepThuPhong { get; set; } = true;
    public bool HienThiFps { get; set; } = true;

    /// <summary>
    /// true = ô lưới: decoder chỉ giải mã 15 fps cho chín luồng cùng chạy không tràn;
    /// false = xem lớn: toàn bộ khung nguồn (30/60 fps). Đổi chế độ sẽ mở lại luồng.
    /// </summary>
    public bool CheDoLuoi
    {
        get => _cheDoLuoi;
        set
        {
            if (_cheDoLuoi == value) return;
            _cheDoLuoi = value;
            // Mở lại luồng để decoder nhận giới hạn fps mới; mất dưới 2 giây,
            // trong lúc đó vẫn hiển thị ảnh cuối cùng.
            if (_huyStream is not null)
            {
                DungStream();
                CapNhatTimer();
            }
        }
    }

    /// <summary>Dừng nhận video nhưng giữ ảnh cuối; tiếp tục sẽ mở lại stream từ khung khóa.</summary>
    public bool TamDung
    {
        get => _tamDung;
        set
        {
            if (_tamDung == value) return;
            _tamDung = value;
            CapNhatTimer();
            lock (_khoaAnh)
            {
                _anhChoVe?.Dispose();
                _anhChoVe = null;
            }
            _khungNhan.Clear();
            _fpsHienThi = 0;
            Invalidate();
        }
    }

    public ManHinhGiaLap()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.Mau("#0F172A");
        _timer.Interval = 15;
        _timer.Tick += Timer_Tick;

        _frameTimer.Interval = 400;
        _frameTimer.Tick += FrameTimer_Tick;

        DoubleBuffered = true;
    }

    public bool DangChiaSe
    {
        get => _dangChiaSe;
        set
        {
            bool thayDoi = _dangChiaSe != value;
            _dangChiaSe = value;
            if (thayDoi && !value)
            {
                // Phiên đã kết thúc/thiết bị offline: bỏ khung hình cũ để không hiển thị
                // lại màn hình của máy đã mất kết nối khi khung được dùng lại.
                XoaKhungHinh();
            }

            if (thayDoi)
            {
                CapNhatTimer();
            }

            Invalidate();
        }
    }

    public void GanFrame(
        string maPhien,
        string maThietBi,
        string tenThietBi,
        string nguoiDung,
        string doPhanGiai,
        bool dangChiaSe,
        string? thongBaoDung = null)
    {
        bool doiNguon = _maThietBi != maThietBi || _maPhien != maPhien;
        if (doiNguon)
        {
            DungStream();
            XoaKhungHinh();
            _dinhDangVideo = string.Empty;
            _zoom = 1;
            _pan = PointF.Empty;
        }
        _maPhien = maPhien;
        _maThietBi = maThietBi;
        _tenThietBi = tenThietBi;
        _nguoiDung = nguoiDung;
        _doPhanGiai = doPhanGiai;
        _thongBaoDung = string.IsNullOrWhiteSpace(thongBaoDung) ? "Phiên đã kết thúc" : thongBaoDung;
        DangChiaSe = dangChiaSe;
        if (doiNguon) CapNhatTimer();
    }

    private void XoaKhungHinh()
    {
        _frameAnh?.Dispose();
        _frameAnh = null;
        GiaiPhongDib();
        _khungGoc = null;
        _khungNhan.Clear();
        _fpsHienThi = 0;
        LanNhanKhung = null;
        lock (_khoaAnh)
        {
            _anhChoVe?.Dispose();
            _anhChoVe = null;
        }
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        CapNhatTimer();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Tick -= Timer_Tick;
            _timer.Dispose();

            _frameTimer.Stop();
            _frameTimer.Tick -= FrameTimer_Tick;
            _frameTimer.Dispose();

            _nenBrush?.Dispose();
            _nenBrush = null;
            GiaiPhongDib();

            DungStream();
            XoaKhungHinh();
        }

        base.Dispose(disposing);
    }

    private void CapNhatTimer()
    {
        bool bat = _dangChiaSe && !_tamDung && Visible && !DesignMode && !IsDisposed;
        if (bat)
        {
            _timer.Start();
            _frameTimer.Start();
        }
        else
        {
            _timer.Stop();
            _frameTimer.Stop();
        }

        CapNhatStream(bat);
    }

    /// <summary>
    /// Bật/tắt phiên xem trực tiếp qua Server (cổng xem). Khi stream đang sống thì
    /// bỏ qua polling CSDL; nếu stream đứt quá 2 giây thì tự rơi về đọc khung
    /// từ CSDL (đường dự phòng) để màn hình không bị đen.
    /// </summary>
    private void CapNhatStream(bool bat)
    {
        if (bat && (_huyStream is null || !string.Equals(_maStream, _maThietBi, StringComparison.Ordinal)))
        {
            BatDauStream();
        }
        else if (!bat && _huyStream is not null)
        {
            DungStream();
        }
    }

    private void BatDauStream()
    {
        DungStream();
        if (string.IsNullOrWhiteSpace(_maThietBi))
        {
            return;
        }

        var cts = new CancellationTokenSource();
        var client = new ManHinhStreamClient();
        client.KhungMoi += KhungMoi_Nhan;
        client.DinhDangThayDoi += DinhDang_ThayDoi;

        _huyStream = cts;
        _stream = client;
        _maStream = _maThietBi;
        _luuStream = DateTime.Now;

        string ma = _maThietBi;
        int fps = _cheDoLuoi ? FpsLuoi : 0;
        _ = Task.Run(async () =>
        {
            try { await client.ChayAsync(ma, cts.Token, fps).ConfigureAwait(false); }
            finally { cts.Dispose(); }
        });
    }

    private void DungStream()
    {
        ManHinhStreamClient? client = _stream;
        CancellationTokenSource? cts = _huyStream;
        _stream = null;
        _huyStream = null;
        _maStream = null;

        if (client is not null)
        {
            client.KhungMoi -= KhungMoi_Nhan;
            client.DinhDangThayDoi -= DinhDang_ThayDoi;
        }

        // Tiến trình nhận có thể vừa hoàn tất và giải phóng CTS ở luồng nền.
        try { cts?.Cancel(); }
        catch (ObjectDisposedException) { }
    }

    private void DinhDang_ThayDoi(object? sender, string dinhDang)
    {
        if (ReferenceEquals(sender, _stream)) _dinhDangVideo = dinhDang;
    }

    private void KhungMoi_Nhan(object? sender, Bitmap anh)
    {
        lock (_khoaAnh)
        {
            if (IsDisposed || !_dangChiaSe || _tamDung || !ReferenceEquals(sender, _stream))
            {
                anh.Dispose();
                return;
            }
            SoKhungNhan++;
            _anhChoVe?.Dispose();
            _anhChoVe = anh;
        }
        YeuCauVe();
    }

    /// <summary>
    /// Yêu cầu vẽ NGAY khung vừa nhận thay vì chờ chu kỳ timer 15 ms; các yêu cầu
    /// trong lúc UI đang vẽ được gộp về một lần (chỉ giữ ảnh mới nhất).
    /// </summary>
    private void YeuCauVe()
    {
        if (_dangKeoVe || IsDisposed || !IsHandleCreated) return;
        _dangKeoVe = true;
        try
        {
            BeginInvoke((Action)(() =>
            {
                _dangKeoVe = false;
                if (!IsDisposed) DoiKhungVaVe();
            }));
        }
        catch (InvalidOperationException)
        {
            // Handle bị phá giữa chừng: timer 15ms còn đó nên khung vẫn được vẽ.
            _dangKeoVe = false;
        }
    }

    private void Timer_Tick(object? sender, EventArgs e) => DoiKhungVaVe();

    private void DoiKhungVaVe()
    {
        Bitmap? moi;
        lock (_khoaAnh) { moi = _anhChoVe; _anhChoVe = null; }
        if (moi is not null)
        {
            _frameAnh?.Dispose();
            _frameAnh = moi;
            _luuStream = DateTime.Now;
            LanNhanKhung = _luuStream;
            _khungGoc = null;
            _soKhungVe++;
            Invalidate();
        }
        DateTime now = DateTime.UtcNow;
        while (_khungNhan.Count > 0 && now - _khungNhan.Peek() > TimeSpan.FromSeconds(1))
            _khungNhan.Dequeue();
        _fpsHienThi = _khungNhan.Count;
    }

    private async void FrameTimer_Tick(object? sender, EventArgs e)
    {
        if (_dangDocAnhDuPhong || !_dangChiaSe || _tamDung || string.IsNullOrWhiteSpace(_maThietBi))
        {
            return;
        }

        // Stream trực tiếp đang sống (nhận khung trong 2 giây gần nhất) thì khỏi đọc CSDL.
        if ((DateTime.Now - _luuStream).TotalSeconds < 2)
        {
            return;
        }

        if (_dinhDangVideo.StartsWith("H.264", StringComparison.Ordinal))
        {
            // Video không có ảnh JPEG dự phòng; không tải ảnh cũ của lần chạy trước.
            XoaKhungHinh();
            Invalidate();
            return;
        }

        try
        {
            _dangDocAnhDuPhong = true;
            string maThietBi = _maThietBi;
            string maPhien = _maPhien;
            byte[]? frame = await Task.Run(() => KhoDichVuDungChung.Kho.GiamSat.GetLatestFrame(maThietBi));
            // Trạng thái có thể đã đổi trong lúc đọc CSDL ở nền.
            if (IsDisposed || !_dangChiaSe || _tamDung || !Visible || _maThietBi != maThietBi || _maPhien != maPhien)
            {
                return;
            }

            if (frame is null || frame.Length == 0)
            {
                XoaKhungHinh();
                Invalidate();
                return;
            }

            // Khung chưa đổi thì bỏ qua — tránh giải mã và repaint không cần thiết.
            if (_khungGoc is not null && _khungGoc.AsSpan().SequenceEqual(frame))
            {
                return;
            }

            // Clone sang Bitmap để không phụ thuộc lifetime của MemoryStream.
            using var ms = new MemoryStream(frame);
            using var anhGoc = Image.FromStream(ms);
            var moi = new Bitmap(anhGoc);

            Image? cu = _frameAnh;
            _frameAnh = moi;
            LanNhanKhung = DateTime.Now;
            _soKhungVe++;
            _khungGoc = frame;
            cu?.Dispose();
            Invalidate();
        }
        catch
        {
            // Lỗi đọc frame tạm thời (CSDL lock, chưa có frame): giữ frame cũ.
        }
        finally { _dangDocAnhDuPhong = false; }
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (!ChoPhepThuPhong || _frameAnh is null) return;

        float zoomCu = _zoom;
        float delta = e.Delta > 0 ? 1.15f : 1f / 1.15f;
        _zoom = Math.Clamp(_zoom * delta, 0.25f, 5f);

        // Zoom về vị trí con trỏ: điều chỉnh pan để điểm dưới con trỏ giữ nguyên
        if (zoomCu != _zoom)
        {
            PointF diemTrongAnh = ManHinhSangAnh(e.Location);
            _pan = new PointF(
                _pan.X - (diemTrongAnh.X * (_zoom - zoomCu)),
                _pan.Y - (diemTrongAnh.Y * (_zoom - zoomCu)));
        }
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (ChoPhepThuPhong && (e.Button == MouseButtons.Middle || (e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)))
        {
            _dangKeo = true;
            Capture = true;
            _lastMouse = e.Location;
            Cursor = Cursors.Hand;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_dangKeo && _frameAnh is not null)
        {
            _pan = new PointF(
                _pan.X + (e.X - _lastMouse.X) / _zoom,
                _pan.Y + (e.Y - _lastMouse.Y) / _zoom);
            _lastMouse = e.Location;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_dangKeo)
        {
            _dangKeo = false;
            Capture = false;
            Cursor = Cursors.Default;
        }
    }

    protected override void OnDoubleClick(EventArgs e)
    {
        base.OnDoubleClick(e);
        if (!ChoPhepThuPhong) return;
        // Double-click: reset zoom/pan
        _zoom = 1.0f;
        _pan = PointF.Empty;
        Invalidate();
    }

    private PointF ManHinhSangAnh(Point manHinh)
    {
        if (_frameAnh is null) return PointF.Empty;
        Rectangle khung = VungFit(ClientRectangle, _frameAnh.Size);
        float x = (manHinh.X - khung.X) / _zoom - _pan.X;
        float y = (manHinh.Y - khung.Y) / _zoom - _pan.Y;
        return new PointF(x, y);
    }

    /// <summary>Vẽ hình chữ nhật bo góc.</summary>
    private static void VẽRoundedRect(Graphics g, Brush brush, Rectangle rect, int radius)
    {
        using var path = new GraphicsPath();
        int r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2);
        path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90);
        path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90);
        path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90);
        path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90);
        path.CloseFigure();
        g.FillPath(brush, path);
    }

    /// <summary>
    /// Vẽ ảnh video bằng GDI StretchBlt thay vì GDI+ DrawImage (đo được gấp ~3–10 lần
    /// nhanh hơn trên máy chuẩn). Khung được memcpy vào một DIB section dựng sẵn
    /// (GetHbitmap tạo mới mỗi khung tốn ~3ms — không đủ cho 135 paint/giây ở lưới);
    /// thu nhỏ dùng COLORONCOLOR (0.5ms), giữ tỷ lệ/ngoại lớn dùng HALFTONE cho mịn.
    /// </summary>
    private void VeAnhBangGdi(Graphics g, Bitmap anh, Rectangle dich)
    {
        if (dich.Width <= 0 || dich.Height <= 0) return;
        if (!CopySangDib(anh)) return;

        IntPtr hdc = g.GetHdc();
        try
        {
            IntPtr mem = CreateCompatibleDC(hdc);
            IntPtr cu = SelectObject(mem, _hDib);
            bool thuNho = dich.Width < anh.Width * 9 / 10 || dich.Height < anh.Height * 9 / 10;
            SetStretchBltMode(hdc, thuNho ? 3 /*COLORONCOLOR*/ : 4 /*HALFTONE*/);
            StretchBlt(hdc, dich.X, dich.Y, dich.Width, dich.Height, mem, 0, 0, anh.Width, anh.Height, 0x00CC0020 /*SRCCOPY*/);
            SelectObject(mem, cu);
            DeleteDC(mem);
        }
        finally { g.ReleaseHdc(hdc); }
    }

    /// <summary>
    /// Sao chép pixel khung vào DIB section 32bpp (top-down). DIB và Bitmap đều có
    /// stride = chiều rộng × 4 nên chỉ cần một lần memcpy; đã copy rồi thì bỏ qua.
    /// </summary>
    private bool CopySangDib(Bitmap anh)
    {
        if (_hDib == IntPtr.Zero || _dibRong != anh.Width || _dibCao != anh.Height)
        {
            GiaiPhongDib();
            var tieuDe = new BITMAPINFOHEADER
            {
                biSize = 40,
                biWidth = anh.Width,
                biHeight = -anh.Height, // top-down
                biPlanes = 1,
                biBitCount = 32
            };
            _hDib = CreateDIBSection(IntPtr.Zero, ref tieuDe, 0, out _hDibBits, IntPtr.Zero, 0);
            if (_hDib == IntPtr.Zero) return false;
            _dibRong = anh.Width;
            _dibCao = anh.Height;
        }
        if (ReferenceEquals(_dibCua, anh)) return true;

        try
        {
            BitmapData data = anh.LockBits(
                new Rectangle(0, 0, anh.Width, anh.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppPArgb);
            try
            {
                int doDong = anh.Width * 4;
                if (data.Stride == doDong)
                {
                    RtlMoveMemory(_hDibBits, data.Scan0, doDong * anh.Height);
                }
                else
                {
                    for (int y = 0; y < anh.Height; y++)
                        RtlMoveMemory(IntPtr.Add(_hDibBits, y * doDong), IntPtr.Add(data.Scan0, y * data.Stride), doDong);
                }
            }
            finally { anh.UnlockBits(data); }
            _dibCua = anh;
            return true;
        }
        catch (Exception)
        {
            // Ảnh bị dispose giữa chừng (luồng stream vừa thay khung): bỏ qua khung này.
            return false;
        }
    }

    private void GiaiPhongDib()
    {
        if (_hDib != IntPtr.Zero) { DeleteObject(_hDib); _hDib = IntPtr.Zero; }
        _hDibBits = IntPtr.Zero;
        _dibRong = _dibCao = 0;
        _dibCua = null;
    }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public int biSize, biWidth, biHeight;
        public short biPlanes, biBitCount;
        public int biCompression, biSizeImage, biXPelsPerMeter, biYPelsPerMeter, biClrUsed, biClrImportant;
    }

    [System.Runtime.InteropServices.DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
    [System.Runtime.InteropServices.DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
    [System.Runtime.InteropServices.DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hdc);
    [System.Runtime.InteropServices.DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr obj);
    [System.Runtime.InteropServices.DllImport("gdi32.dll")]
    private static extern int SetStretchBltMode(IntPtr hdc, int mode);
    [System.Runtime.InteropServices.DllImport("gdi32.dll")]
    private static extern bool StretchBlt(IntPtr hdcDest, int xDest, int yDest, int wDest, int hDest, IntPtr hdcSrc, int xSrc, int ySrc, int wSrc, int hSrc, int rop);
    [System.Runtime.InteropServices.DllImport("gdi32.dll")]
    private static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFOHEADER pbmi, uint iUsage, out IntPtr ppvBits, IntPtr hSection, uint dwOffset);
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern void RtlMoveMemory(IntPtr destination, IntPtr source, int length);

    /// <summary>Tính vùng vẽ ảnh giữ đúng tỷ lệ gốc (letterbox) bên trong khung chứa.</summary>
    private Rectangle VungFit(Rectangle chua, Size kichThuoc)
    {
        if (kichThuoc.Width <= 0 || kichThuoc.Height <= 0 || chua.Width <= 0 || chua.Height <= 0)
        {
            return chua;
        }

        double tyLe = Math.Min((double)chua.Width / kichThuoc.Width, (double)chua.Height / kichThuoc.Height);
        int rong = Math.Max(1, (int)Math.Round(kichThuoc.Width * tyLe * _zoom));
        int cao = Math.Max(1, (int)Math.Round(kichThuoc.Height * tyLe * _zoom));
        return new Rectangle(
            chua.X + (chua.Width - rong) / 2 + (int)Math.Round(_pan.X * tyLe * _zoom),
            chua.Y + (chua.Height - cao) / 2 + (int)Math.Round(_pan.Y * tyLe * _zoom),
            rong,
            cao);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 60 || Height < 40)
        {
            return;
        }

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Nền gradient tối — cache theo kích thước, không tạo mới mỗi lần vẽ.
        if (_nenBrush is null || _nenKichThuoc != Size)
        {
            _nenBrush?.Dispose();
            _nenBrush = new LinearGradientBrush(
                new Rectangle(Point.Empty, Size),
                UiTheme.Mau("#0F172A"),
                UiTheme.Mau("#1E293B"),
                LinearGradientMode.ForwardDiagonal);
            _nenKichThuoc = Size;
        }
        g.FillRectangle(_nenBrush, new Rectangle(0, 0, Width, Height));

        // Thanh thông tin thuộc trang chứa; toàn bộ khung này dành cho video.
        Rectangle vungAnh = ClientRectangle;

        if (_dangChiaSe && _frameAnh is not null)
        {
            // Vẽ giữ đúng tỷ lệ gốc (letterbox). GDI+ DrawImage trên máy này rất chậm
            // (~25–70ms/ảnh) nên video đi bằng StretchBlt của GDI (~8ms); badge bo góc
            // vẫn vẽ bằng GDI+ (nhỏ, rẻ). AntiAlias chỉ cần cho badge.
            Rectangle khung = VungFit(vungAnh, _frameAnh.Size);
            g.Flush();
            VeAnhBangGdi(g, _frameAnh, khung);
            if (_soKhungDaDem != _soKhungVe)
            {
                _soKhungDaDem = _soKhungVe;
                SoKhungDaVe++;
                _khungNhan.Enqueue(DateTime.UtcNow);
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.Bilinear;
            g.PixelOffsetMode = PixelOffsetMode.Default;
        }
        else
        {
            using var phu = new SolidBrush(Color.FromArgb(150, 15, 23, 42));
            g.FillRectangle(phu, vungAnh);
            string thongBao = _dangChiaSe ? "Đang chờ hình từ thiết bị..." : _thongBaoDung;
            TextRenderer.DrawText(
                g,
                thongBao,
                UiTheme.ChuThuong9,
                vungAnh,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        if (!HienThiFps) return;

        int le = LogicalToDeviceUnits(8);
        string fpsText = _tamDung ? "Tạm dừng" : $"{_fpsHienThi:0} fps";
        if (_zoom != 1) fpsText = $"{_zoom * 100:0}% · {fpsText}";
        Size fpsSize = TextRenderer.MeasureText(fpsText, UiTheme.ChuThuong85);
        Rectangle fpsBadge = new Rectangle(
            Width - le - fpsSize.Width - LogicalToDeviceUnits(12),
            le,
            fpsSize.Width + LogicalToDeviceUnits(12),
            LogicalToDeviceUnits(24));
        Color fpsMau = _tamDung ? UiTheme.ChuPhu
            : _fpsHienThi >= 24 ? UiTheme.XanhLa
            : _fpsHienThi >= 15 ? UiTheme.Cam
            : UiTheme.Do;
        using (var fpsBrush = new SolidBrush(Color.FromArgb(160, fpsMau.R, fpsMau.G, fpsMau.B)))
        {
            VẽRoundedRect(g, fpsBrush, fpsBadge, 6);
        }
        TextRenderer.DrawText(
            g,
            fpsText,
            UiTheme.ChuDam85,
            new Rectangle(fpsBadge.X + 6, fpsBadge.Y, fpsBadge.Width - 12, fpsBadge.Height),
            Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
