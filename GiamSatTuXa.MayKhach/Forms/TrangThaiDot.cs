namespace GiamSatTuXa.MayKhach.Forms;

/// <summary>Chấm trạng thái tròn, tự nhấp nháy khi màu vàng (đang chờ duyệt).</summary>
public sealed class TrangThaiDot : Control
{
    private readonly System.Windows.Forms.Timer _timer = new();

    public TrangThaiDot()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
        Mau = Color.FromArgb(156, 163, 175);
        Size = new Size(14, 14);
        _timer.Interval = 600;
        _timer.Tick += (_, _) => Invalidate();
    }

    public Color Mau { get; set; }

    public bool NhipNhay { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        bool hien = !NhipNhay || _timer.Enabled && DateTime.Now.Millisecond < 500;
        using var brush = new SolidBrush(hien ? Mau : Color.FromArgb(209, 213, 219));
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.FillEllipse(brush, 1, 1, Math.Max(2, Width - 3), Math.Max(2, Height - 3));
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        _timer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
        }

        base.Dispose(disposing);
    }
}
