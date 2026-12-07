using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Khung hiển thị màn hình Client mô phỏng bằng GDI+. Chỉ là frame minh hoạ phục vụ
/// quan sát: vẽ nhẹ, double-buffer và có Timer riêng được dispose cùng control.
/// </summary>
public sealed class ManHinhGiaLap : Control
{
    private readonly System.Windows.Forms.Timer _timer = new();
    private int _nhịp;
    private string _tenThietBi = "—";
    private string _nguoiDung = "—";
    private string _maPhien = "—";
    private string _doPhanGiai = "1920 x 1080";
    private bool _dangChiaSe;
    private int _hatGiong = 1;

    public ManHinhGiaLap()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.Mau("#0F172A");
        _timer.Interval = 400;
        _timer.Tick += Timer_Tick;
    }

    public bool DangChiaSe
    {
        get => _dangChiaSe;
        set
        {
            _dangChiaSe = value;
            CapNhatTimer();
            Invalidate();
        }
    }

    public void GanFrame(string maPhien, string tenThietBi, string nguoiDung, string doPhanGiai, bool dangChiaSe)
    {
        _maPhien = maPhien;
        _tenThietBi = tenThietBi;
        _nguoiDung = nguoiDung;
        _doPhanGiai = doPhanGiai;
        _dangChiaSe = dangChiaSe;
        _hatGiong = Math.Abs(maPhien.GetHashCode()) % 7 + 1;
        CapNhatTimer();
        Invalidate();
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
        }

        base.Dispose(disposing);
    }

    private void CapNhatTimer()
    {
        if (_dangChiaSe && Visible && !DesignMode)
        {
            _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _nhịp++;
        Invalidate();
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

        using (var nen = new LinearGradientBrush(
            new Rectangle(Point.Empty, Size),
            UiTheme.Mau("#0F172A"),
            UiTheme.Mau(_hatGiong % 2 == 0 ? "#1E3A8A" : "#1E293B"),
            LinearGradientMode.ForwardDiagonal))
        {
            g.FillRectangle(nen, new Rectangle(0, 0, Width, Height));
        }

        int le = LogicalToDeviceUnits(10);
        int caoThanh = Math.Max(LogicalToDeviceUnits(26), Height / 6);

        using (var thanh = new SolidBrush(Color.FromArgb(180, 15, 23, 42)))
        {
            g.FillRectangle(thanh, 0, 0, Width, caoThanh);
        }

        string tieuDe = $"{_maPhien} · {_tenThietBi} · {_nguoiDung}";
        TextRenderer.DrawText(
            g,
            tieuDe,
            UiTheme.ChuDam85,
            new Rectangle(le, 0, Width - 2 * le - LogicalToDeviceUnits(88), caoThanh),
            Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        string trangThai = _dangChiaSe ? "ĐANG CHIA SẺ" : "ĐÃ KẾT THÚC";
        Color mauTrangThai = _dangChiaSe ? UiTheme.XanhLa : UiTheme.ChuMo;
        using (var coChip = new SolidBrush(_dangChiaSe ? Color.FromArgb(45, 22, 163, 74) : Color.FromArgb(45, 148, 163, 184)))
        {
            g.FillRectangle(
                coChip,
                Width - le - LogicalToDeviceUnits(84),
                LogicalToDeviceUnits(5),
                LogicalToDeviceUnits(84),
                LogicalToDeviceUnits(18));
        }
        TextRenderer.DrawText(
            g,
            trangThai,
            UiTheme.ChuDam85,
            new Rectangle(Width - le - LogicalToDeviceUnits(84), LogicalToDeviceUnits(5), LogicalToDeviceUnits(84), LogicalToDeviceUnits(18)),
            mauTrangThai,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        VeCuaSo(g, new Rectangle(
            le,
            caoThanh + LogicalToDeviceUnits(10),
            (Width - 2 * le) * 62 / 100,
            (Height - caoThanh) * 54 / 100),
            "Trình duyệt · Báo cáo tài nguyên",
            _hatGiong);

        VeCuaSo(g, new Rectangle(
            le + (Width - 2 * le) * 40 / 100,
            caoThanh + LogicalToDeviceUnits(20),
            (Width - 2 * le) * 58 / 100,
            (Height - caoThanh) * 46 / 100),
            "Bảng tính · Dữ liệu ca làm",
            _hatGiong + 2);

        int caoThanhCongCu = Math.Max(LogicalToDeviceUnits(24), Height / 9);
        using (var coThanh = new SolidBrush(Color.FromArgb(210, 15, 23, 42)))
        {
            g.FillRectangle(coThanh, 0, Height - caoThanhCongCu, Width, caoThanhCongCu);
        }

        string dongHo = $"{_doPhanGiai}   {DateTime.Now:HH:mm:ss}";
        TextRenderer.DrawText(
            g,
            dongHo,
            UiTheme.ChuThuong85,
            new Rectangle(le, Height - caoThanhCongCu, Width - 2 * le, caoThanhCongCu),
            Color.FromArgb(220, 226, 232),
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        if (_dangChiaSe)
        {
            float rong = Width * 0.72F;
            float x = Width * 0.12F + (float)Math.Sin(_nhịp * 0.22 + _hatGiong) * Width * 0.08F;
            float y = Height * 0.5F + (float)Math.Cos(_nhịp * 0.17) * Height * 0.12F;
            using var butConTro = new Pen(Color.White, 2F);
            g.DrawLines(butConTro, new[]
            {
                new PointF(x, y),
                new PointF(x + rong * 0.03F, y + rong * 0.06F),
                new PointF(x + rong * 0.065F, y + rong * 0.035F),
                new PointF(x + rong * 0.045F, y + rong * 0.005F),
                new PointF(x, y)
            });
        }
        else
        {
            using var phu = new SolidBrush(Color.FromArgb(150, 15, 23, 42));
            g.FillRectangle(phu, new Rectangle(0, 0, Width, Height));
            TextRenderer.DrawText(
                g,
                "Phiên đã kết thúc",
                UiTheme.ChuNuaDam12,
                new Rectangle(0, 0, Width, Height),
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    private void VeCuaSo(Graphics g, Rectangle khung, string tieuDe, int hatGiong)
    {
        if (khung.Width < 40 || khung.Height < 40)
        {
            return;
        }

        using (var co = new SolidBrush(Color.FromArgb(248, 255, 255, 255)))
        using (var but = new Pen(UiTheme.Vien))
        {
            g.FillRectangle(co, khung);
            g.DrawRectangle(but, khung);
        }

        int caoTieuDe = Math.Max(LogicalToDeviceUnits(18), khung.Height / 6);
        using (var coTieuDe = new SolidBrush(hatGiong % 2 == 0 ? UiTheme.XanhDam : UiTheme.Xanh))
        {
            g.FillRectangle(coTieuDe, khung.X, khung.Y, khung.Width, caoTieuDe);
        }

        TextRenderer.DrawText(
            g,
            tieuDe,
            UiTheme.ChuThuong85,
            new Rectangle(khung.X + LogicalToDeviceUnits(6), khung.Y, khung.Width - LogicalToDeviceUnits(12), caoTieuDe),
            Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        using var coDong = new SolidBrush(UiTheme.Mau("#E2E8F0"));
        int le = LogicalToDeviceUnits(10);
        int chieuCaoDong = LogicalToDeviceUnits(6);
        int soDong = Math.Max(2, (khung.Height - caoTieuDe) / (chieuCaoDong * 3));
        for (int i = 0; i < soDong; i++)
        {
            int chieuRong = khung.Width - 2 * le - ((i + hatGiong) % 3) * khung.Width / 5;
            if (chieuRong <= 0)
            {
                continue;
            }

            g.FillRectangle(
                coDong,
                khung.X + le,
                khung.Y + caoTieuDe + LogicalToDeviceUnits(10) + i * chieuCaoDong * 3,
                chieuRong,
                chieuCaoDong);
        }
    }
}
