using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Một mục điều hướng trên sidebar: icon vector, nhãn, trạng thái hover/active.
/// </summary>
public sealed class NavItemControl : Control
{
    private string _tieuDe = string.Empty;
    private string _bieuTuong = "tongquan";
    private bool _dangChon;
    private bool _dangHover;

    public NavItemControl()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        Height = 42;
        BackColor = UiTheme.NenChinh;
        Cursor = Cursors.Hand;
        TabStop = false;
    }

    public event EventHandler? SuKienChon;

    public string TieuDe
    {
        get => _tieuDe;
        set
        {
            _tieuDe = value;
            Invalidate();
        }
    }

    public string MaBieuTuong
    {
        get => _bieuTuong;
        set
        {
            _bieuTuong = value;
            Invalidate();
        }
    }

    public bool DangChon
    {
        get => _dangChon;
        set
        {
            if (_dangChon == value)
            {
                return;
            }

            _dangChon = value;
            Invalidate();
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _dangHover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _dangHover = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            SuKienChon?.Invoke(this, EventArgs.Empty);
        }

        base.OnMouseDown(e);
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        (Parent as PanelCuonMuot)?.Cuon(e.Delta);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? UiTheme.NenChinh);

        Color mauNen = _dangChon
            ? UiTheme.XanhNhat
            : _dangHover
                ? UiTheme.Hover
                : UiTheme.NenChinh;

        using (GraphicsPath duong = UiTheme.DuongBoGoc(new RectangleF(0, 0, Width - 1F, Height - 1F), 8))
        using (var co = new SolidBrush(mauNen))
        {
            e.Graphics.FillPath(co, duong);
        }

        if (_dangChon)
        {
            using var vach = new SolidBrush(UiTheme.XanhDam);
            e.Graphics.FillRectangle(vach, 0, LogicalToDeviceUnits(10), LogicalToDeviceUnits(3), Height - LogicalToDeviceUnits(20));
        }

        Color mauChu = _dangChon ? UiTheme.XanhDam : UiTheme.ChuPhu;
        int le = LogicalToDeviceUnits(14);
        int coIcon = LogicalToDeviceUnits(18);

        BieuTuong.Ve(
            e.Graphics,
            _bieuTuong,
            new Rectangle(le, (Height - coIcon) / 2, coIcon, coIcon),
            mauChu,
            Math.Max(1.3F, coIcon / 12F));

        int xChu = le + coIcon + LogicalToDeviceUnits(10);
        var khungChu = new Rectangle(xChu, 0, Math.Max(1, Width - xChu - LogicalToDeviceUnits(6)), Height);

        TextRenderer.DrawText(
            e.Graphics,
            _tieuDe,
            _dangChon ? UiTheme.ChuNuaDam9 : UiTheme.ChuThuong95,
            khungChu,
            mauChu,
            TextFormatFlags.Left |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix);
    }
}
