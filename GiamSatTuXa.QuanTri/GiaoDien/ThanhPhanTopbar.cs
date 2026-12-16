using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Ô tìm kiếm nhanh trên topbar: viền bo góc, icon kính lúp và phím Enter để tìm.
/// </summary>
public sealed class OTimKiem : Control
{
    private readonly TextBox _oNhap;
    private bool _dangFocus;

    public OTimKiem()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.NenChinh;
        Cursor = Cursors.IBeam;

        _oNhap = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = UiTheme.ChuThuong9,
            BackColor = UiTheme.NenChinh,
            ForeColor = UiTheme.ChuChinh,
            PlaceholderText = "Tìm kiếm nhanh thiết bị, nội dung…"
        };

        _oNhap.GotFocus += (_, _) =>
        {
            _dangFocus = true;
            Invalidate();
        };

        _oNhap.LostFocus += (_, _) =>
        {
            _dangFocus = false;
            Invalidate();
        };

        _oNhap.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;
            SuKienTimKiem?.Invoke(this, EventArgs.Empty);
        };

        Controls.Add(_oNhap);

        Size = new Size(280, 40);
    }

    public event EventHandler? SuKienTimKiem;

    public string TuKhoa => _oNhap.Text.Trim();

    public void Xoa()
    {
        _oNhap.Clear();
    }

    public void FocusO()
    {
        _oNhap.Focus();
    }

    protected override void OnClick(EventArgs e)
    {
        _oNhap.Focus();
        base.OnClick(e);
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);

        int le = LogicalToDeviceUnits(12);
        int x = le + LogicalToDeviceUnits(18) + LogicalToDeviceUnits(8);
        int cao = _oNhap.PreferredHeight;
        _oNhap.SetBounds(x, Math.Max(0, (Height - cao) / 2), Math.Max(10, Width - x - le), cao);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? UiTheme.NenChinh);

        var khung = new RectangleF(0.5F, 0.5F, Width - 1F, Height - 1F);
        using (GraphicsPath duong = UiTheme.DuongBoGoc(khung, 8))
        using (var co = new SolidBrush(UiTheme.NenChinh))
        using (var but = new Pen(_dangFocus ? UiTheme.Xanh : UiTheme.Vien))
        {
            e.Graphics.FillPath(co, duong);
            e.Graphics.DrawPath(but, duong);
        }

        int coIcon = LogicalToDeviceUnits(16);
        BieuTuong.Ve(
            e.Graphics,
            "timkiem",
            new Rectangle(LogicalToDeviceUnits(12), (Height - coIcon) / 2, coIcon, coIcon),
            _dangFocus ? UiTheme.Xanh : UiTheme.ChuMo,
            1.6F);
    }
}

/// <summary>
/// Nút chuông thông báo kèm badge số lượng cảnh báo chưa xử lý.
/// </summary>
public sealed class NutChuong : Control
{
    private int _soLuong;
    private bool _dangHover;

    public NutChuong()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        Size = new Size(42, 42);
        BackColor = UiTheme.NenChinh;
        Cursor = Cursors.Hand;
    }

    public event EventHandler? SuKienBam;

    public int SoLuong
    {
        get => _soLuong;
        set
        {
            int moi = Math.Max(0, value);
            if (_soLuong == moi)
            {
                return;
            }

            _soLuong = moi;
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
            SuKienBam?.Invoke(this, EventArgs.Empty);
        }

        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(BackColor);

        if (_dangHover)
        {
            using var coHover = new SolidBrush(UiTheme.Hover);
            e.Graphics.FillEllipse(coHover, 0, 0, Width - 1, Height - 1);
        }

        int coIcon = LogicalToDeviceUnits(20);
        BieuTuong.Ve(
            e.Graphics,
            "chuong",
            new Rectangle((Width - coIcon) / 2, (Height - coIcon) / 2, coIcon, coIcon),
            UiTheme.ChuPhu,
            1.6F);

        if (_soLuong <= 0)
        {
            return;
        }

        string chu = _soLuong > 9 ? "9+" : _soLuong.ToString();
        int duongKinh = LogicalToDeviceUnits(18);
        int x = Width - duongKinh - LogicalToDeviceUnits(2);
        int y = LogicalToDeviceUnits(2);

        using (var coDo = new SolidBrush(UiTheme.Do))
        {
            e.Graphics.FillEllipse(coDo, x, y, duongKinh, duongKinh);
        }

        TextRenderer.DrawText(
            e.Graphics,
            chu,
            UiTheme.ChuDam85,
            new Rectangle(x, y, duongKinh, duongKinh),
            Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

/// <summary>
/// Chỉ báo trạng thái máy chủ: chấm xanh "Đang chạy" / chấm đỏ "Gián đoạn".
/// </summary>
public sealed class ChiBaoMayChu : Control
{
    private bool _dangChay = true;

    public ChiBaoMayChu()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        Size = new Size(132, 42);
        BackColor = UiTheme.NenChinh;
    }

    public bool DangChay
    {
        get => _dangChay;
        set
        {
            if (_dangChay == value)
            {
                return;
            }

            _dangChay = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(BackColor);

        Color mau = _dangChay ? UiTheme.XanhLa : UiTheme.Do;
        int tamX = LogicalToDeviceUnits(12);
        int tamY = Height / 2;
        int banKinh = LogicalToDeviceUnits(4);

        using (var quang = new SolidBrush(Color.FromArgb(40, mau)))
        {
            e.Graphics.FillEllipse(quang, tamX - banKinh * 2, tamY - banKinh * 2, banKinh * 4, banKinh * 4);
        }

        using (var co = new SolidBrush(mau))
        {
            e.Graphics.FillEllipse(co, tamX - banKinh, tamY - banKinh, banKinh * 2, banKinh * 2);
        }

        TextRenderer.DrawText(
            e.Graphics,
            _dangChay ? "Đang chạy" : "Gián đoạn",
            UiTheme.ChuThuong85,
            new Rectangle(tamX + banKinh * 3, 0, Width - tamX - banKinh * 3, Height),
            mau,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }
}

/// <summary>
/// Khu vực tài khoản trên topbar: avatar chữ cái, tên, vai trò và mũi tên mở menu.
/// </summary>
public sealed class NutTaiKhoan : Control
{
    private string _ten = string.Empty;
    private string _vaiTro = string.Empty;
    private bool _dangHover;

    public NutTaiKhoan()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        Size = new Size(198, 44);
        BackColor = UiTheme.NenChinh;
        Cursor = Cursors.Hand;
    }

    public event EventHandler? SuKienBam;

    public string Ten
    {
        get => _ten;
        set
        {
            _ten = value;
            Invalidate();
        }
    }

    public string VaiTro
    {
        get => _vaiTro;
        set
        {
            _vaiTro = value;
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
            SuKienBam?.Invoke(this, EventArgs.Empty);
        }

        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(BackColor);

        if (_dangHover)
        {
            using GraphicsPath duong = UiTheme.DuongBoGoc(new RectangleF(0, 0, Width - 1F, Height - 1F), 8);
            using var coHover = new SolidBrush(UiTheme.Hover);
            e.Graphics.FillPath(coHover, duong);
        }

        int coAvatar = LogicalToDeviceUnits(30);
        int xAvatar = LogicalToDeviceUnits(6);
        int yAvatar = (Height - coAvatar) / 2;

        using (var coAvatarNen = new SolidBrush(UiTheme.XanhNhat))
        {
            e.Graphics.FillEllipse(coAvatarNen, xAvatar, yAvatar, coAvatar, coAvatar);
        }

        string chuVietTat = LayChuVietTat(_ten);
        TextRenderer.DrawText(
            e.Graphics,
            chuVietTat,
            UiTheme.ChuDam9,
            new Rectangle(xAvatar, yAvatar, coAvatar, coAvatar),
            UiTheme.XanhDam,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        int xChu = xAvatar + coAvatar + LogicalToDeviceUnits(9);
        int rongChu = Math.Max(10, Width - xChu - LogicalToDeviceUnits(22));

        TextRenderer.DrawText(
            e.Graphics,
            _ten,
            UiTheme.ChuNuaDam9,
            new Rectangle(xChu, LogicalToDeviceUnits(6), rongChu, LogicalToDeviceUnits(17)),
            UiTheme.ChuChinh,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        TextRenderer.DrawText(
            e.Graphics,
            _vaiTro,
            UiTheme.ChuThuong85,
            new Rectangle(xChu, LogicalToDeviceUnits(23), rongChu, LogicalToDeviceUnits(15)),
            UiTheme.ChuPhu,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        int xMuiTen = Width - LogicalToDeviceUnits(14);
        int yMuiTen = Height / 2;
        using var but = new Pen(UiTheme.ChuMo, 1.4F);
        e.Graphics.DrawLines(but, new[]
        {
            new PointF(xMuiTen - LogicalToDeviceUnits(4), yMuiTen - LogicalToDeviceUnits(2)),
            new PointF(xMuiTen, yMuiTen + LogicalToDeviceUnits(2)),
            new PointF(xMuiTen + LogicalToDeviceUnits(4), yMuiTen - LogicalToDeviceUnits(2))
        });
    }

    private static string LayChuVietTat(string ten)
    {
        string[] tu = ten.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tu.Length == 0)
        {
            return "?";
        }

        if (tu.Length == 1)
        {
            return tu[0][..1].ToUpperInvariant();
        }

        return string.Concat(tu[0][..1], tu[^1][..1]).ToUpperInvariant();
    }
}
