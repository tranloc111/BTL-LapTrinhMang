using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Panel nền trắng bo góc, viền mảnh — đơn vị hiển thị cơ bản của các thẻ nội dung.
/// </summary>
public class BoGocPanel : Panel
{
    private int _banKinh = 10;
    private Color _mauVien = UiTheme.Vien;
    private bool _coVien = true;

    public BoGocPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.NenThe;
    }

    [DefaultValue(10)]
    public int BanKinh
    {
        get => _banKinh;
        set
        {
            _banKinh = Math.Max(0, value);
            Invalidate();
        }
    }

    public Color MauVien
    {
        get => _mauVien;
        set
        {
            _mauVien = value;
            Invalidate();
        }
    }

    [DefaultValue(true)]
    public bool CoVien
    {
        get => _coVien;
        set
        {
            _coVien = value;
            Invalidate();
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Color nenNgoai = Parent?.BackColor ?? UiTheme.NenPhu;
        if (nenNgoai == Color.Transparent)
        {
            nenNgoai = UiTheme.NenPhu;
        }

        e.Graphics.Clear(nenNgoai);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var khung = new RectangleF(0.5F, 0.5F, Width - 1F, Height - 1F);
        if (khung.Width <= 0 || khung.Height <= 0)
        {
            return;
        }

        using GraphicsPath duong = UiTheme.DuongBoGoc(khung, _banKinh);
        using var co = new SolidBrush(BackColor);
        e.Graphics.FillPath(co, duong);

        if (_coVien)
        {
            using var but = new Pen(_mauVien);
            e.Graphics.DrawPath(but, duong);
        }
    }
}

/// <summary>
/// Ô icon vuông bo góc, dùng trong thẻ KPI và các khối thông tin.
/// </summary>
public sealed class BieuTuongIcon : Control
{
    private string _khoa = "thietbi";
    private Color _mau = UiTheme.XanhDam;
    private Color _mauNen = UiTheme.XanhNhat;

    public BieuTuongIcon()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor, true);

        Size = new Size(40, 40);
        BackColor = Color.Transparent;
    }

    public string Khoa
    {
        get => _khoa;
        set
        {
            _khoa = value;
            Invalidate();
        }
    }

    public Color Mau
    {
        get => _mau;
        set
        {
            _mau = value;
            Invalidate();
        }
    }

    public Color MauNen
    {
        get => _mauNen;
        set
        {
            _mauNen = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 8 || Height < 8)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using (GraphicsPath duong = UiTheme.DuongBoGoc(new RectangleF(0, 0, Width - 1F, Height - 1F), Width * 0.32F))
        using (var co = new SolidBrush(_mauNen))
        {
            e.Graphics.FillPath(co, duong);
        }

        int le = (int)(Width * 0.28F);
        BieuTuong.Ve(
            e.Graphics,
            _khoa,
            new Rectangle(le, le, Width - 2 * le, Height - 2 * le),
            _mau,
            Math.Max(1.4F, Width / 15F));
    }
}
