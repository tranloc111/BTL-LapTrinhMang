using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Khung hiển thị màn hình Client real-time.
/// - Nhận video H.264/JPEG từ Server qua cổng xem (9102).
/// - Chỉ giữ ảnh mới nhất, không dồn BeginInvoke; FPS đếm khung thực sự được vẽ.
/// - Vẽ giữ tỷ lệ gốc (letterbox), hỗ trợ zoom/pan chuột, hiển thị FPS thực tế.
/// </summary>
public sealed class ManHinhGiaLap : Control
{
    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly System.Windows.Forms.Timer _frameTimer = new();
    private string _tenThietBi = "—";
    private string _nguoiDung = "—";
    private string _maPhien = "—";
    private string _maThietBi = string.Empty;
    private string _doPhanGiai = "1920 x 1080";
    private bool _dangChiaSe;
    private string _thongBaoDung = "Phiên đã kết thúc";
    private Image? _frameAnh;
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

    public long SoKhungDaVe { get; private set; }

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
        _maPhien = maPhien;
        _maThietBi = maThietBi;
        _tenThietBi = tenThietBi;
        _nguoiDung = nguoiDung;
        _doPhanGiai = doPhanGiai;
        _thongBaoDung = string.IsNullOrWhiteSpace(thongBaoDung) ? "Phiên đã kết thúc" : thongBaoDung;
        DangChiaSe = dangChiaSe;
    }

    private void XoaKhungHinh()
    {
        _frameAnh?.Dispose();
        _frameAnh = null;
        _khungGoc = null;
        _khungNhan.Clear();
        _fpsHienThi = 0;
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

            DungStream();
            XoaKhungHinh();
        }

        base.Dispose(disposing);
    }

    private void CapNhatTimer()
    {
        bool bat = _dangChiaSe && Visible && !DesignMode;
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
        _ = Task.Run(() => client.ChayAsync(ma, cts.Token));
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

        cts?.Cancel();
    }

    private void DinhDang_ThayDoi(object? sender, string dinhDang)
    {
        if (ReferenceEquals(sender, _stream)) _dinhDangVideo = dinhDang;
    }

    private void KhungMoi_Nhan(object? sender, Bitmap anh)
    {
        lock (_khoaAnh)
        {
            if (IsDisposed || !_dangChiaSe || !ReferenceEquals(sender, _stream))
            {
                anh.Dispose();
                return;
            }
            _anhChoVe?.Dispose();
            _anhChoVe = anh;
        }
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        Bitmap? moi;
        lock (_khoaAnh) { moi = _anhChoVe; _anhChoVe = null; }
        if (moi is not null)
        {
            _frameAnh?.Dispose();
            _frameAnh = moi;
            _luuStream = DateTime.Now;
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
        if (_dangDocAnhDuPhong || !_dangChiaSe || string.IsNullOrWhiteSpace(_maThietBi))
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
            if (IsDisposed || !_dangChiaSe || _maThietBi != maThietBi || _maPhien != maPhien)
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
        if (_frameAnh is null) return;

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
        if (e.Button == MouseButtons.Middle || (e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control))
        {
            _dangKeo = true;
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
        if (e.Button == MouseButtons.Middle || (e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control))
        {
            _dangKeo = false;
            Cursor = Cursors.Default;
        }
    }

    protected override void OnDoubleClick(EventArgs e)
    {
        base.OnDoubleClick(e);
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

        // Nền gradient tối
        using (var nen = new LinearGradientBrush(
            new Rectangle(Point.Empty, Size),
            UiTheme.Mau("#0F172A"),
            UiTheme.Mau("#1E293B"),
            LinearGradientMode.ForwardDiagonal))
        {
            g.FillRectangle(nen, new Rectangle(0, 0, Width, Height));
        }

        // Vùng hiển thị ảnh: chiếm gần như toàn bộ control, trừ thanh header/footer mỏng
        int le = LogicalToDeviceUnits(8);
        int caoHeader = Math.Max(LogicalToDeviceUnits(24), Height / 14);
        int caoFooter = Math.Max(LogicalToDeviceUnits(22), Height / 16);
        Rectangle vungAnh = new Rectangle(le, caoHeader + 4, Width - 2 * le, Height - caoHeader - caoFooter - 8);

        if (_dangChiaSe && _frameAnh is not null)
        {
            // Vẽ giữ đúng tỷ lệ gốc (letterbox) với interpolation chất lượng cao
            Rectangle khung = VungFit(vungAnh, _frameAnh.Size);
            g.InterpolationMode = InterpolationMode.Bilinear;
            g.PixelOffsetMode = PixelOffsetMode.Default;
            g.DrawImage(_frameAnh, khung);
            if (_soKhungDaDem != _soKhungVe)
            {
                _soKhungDaDem = _soKhungVe;
                SoKhungDaVe++;
                _khungNhan.Enqueue(DateTime.UtcNow);
            }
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

        // Header nhỏ gọn: phiên · thiết bị · người dùng | zoom | FPS
        using (var headerBrush = new SolidBrush(Color.FromArgb(200, 15, 23, 42)))
        {
            g.FillRectangle(headerBrush, 0, 0, Width, caoHeader);
        }

        string tieuDe = $"{_maPhien} · {_tenThietBi} · {_nguoiDung}";
        TextRenderer.DrawText(
            g,
            tieuDe,
            UiTheme.ChuDam85,
            new Rectangle(le, 0, Width - 2 * le - 120, caoHeader),
            Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        string zoomText = $"{_zoom * 100:0}%";
        TextRenderer.DrawText(
            g,
            zoomText,
            UiTheme.ChuDam85,
            new Rectangle(Width - le - 110, 0, 50, caoHeader),
            Color.FromArgb(200, 220, 226, 232),
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        // Badge FPS nhỏ góc trên phải
        string fpsText = $"{_fpsHienThi:0} fps";
        Size fpsSize = TextRenderer.MeasureText(fpsText, UiTheme.ChuThuong85);
        Rectangle fpsBadge = new Rectangle(
            Width - le - fpsSize.Width - 14,
            4,
            fpsSize.Width + 12,
            Math.Max(caoHeader - 8, 20));
        Color fpsMau = _fpsHienThi >= 24 ? UiTheme.XanhLa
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

        // Footer: độ phân giải | giờ | hint
        using (var footerBrush = new SolidBrush(Color.FromArgb(210, 15, 23, 42)))
        {
            g.FillRectangle(footerBrush, 0, Height - caoFooter, Width, caoFooter);
        }

        string dongHo = $"{_doPhanGiai}   {_dinhDangVideo}   {DateTime.Now:HH:mm:ss}";
        TextRenderer.DrawText(
            g,
            dongHo,
            UiTheme.ChuThuong85,
            new Rectangle(le, Height - caoFooter, Width - 2 * le - 200, caoFooter),
            Color.FromArgb(220, 226, 232),
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        string hint = "Lăn chuột: zoom • Giữ giữa/chuột+Ctrl: pan • Double-click: reset";
        TextRenderer.DrawText(
            g,
            hint,
            UiTheme.ChuThuong85,
            new Rectangle(le, Height - caoFooter, Width - 2 * le, caoFooter),
            Color.FromArgb(150, 220, 226, 232),
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }
}
