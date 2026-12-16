using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Logo NetMonitorPro vẽ trực tiếp bằng GDI+ (bo góc + icon màn hình).
/// </summary>
public sealed class LogoNetMonitor : Control
{
    public LogoNetMonitor()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor, true);

        Size = new Size(48, 48);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using GraphicsPath duong = UiTheme.DuongBoGoc(new RectangleF(0, 0, Width - 1F, Height - 1F), Width * 0.28F);
        using var co = new LinearGradientBrush(
            new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)),
            UiTheme.Xanh,
            UiTheme.XanhDam,
            55F);

        e.Graphics.FillPath(co, duong);

        int le = (int)(Width * 0.26F);
        BieuTuong.Ve(
            e.Graphics,
            "man-hinh",
            new Rectangle(le, le, Width - 2 * le, Height - 2 * le),
            Color.White,
            Math.Max(1.5F, Width / 22F));
    }
}

/// <summary>
/// Panel cuộn dọc cho sidebar: thanh cuộn mảnh tự vẽ, bước cuộn nhỏ và hỗ trợ kéo thanh cuộn.
/// </summary>
public sealed class PanelCuonMuot : Panel
{
    private int _noiDungCao;
    private int _viTriCuon;
    private bool _dangKeo;
    private int _diemKeoBatDau;
    private int _viTriKeoBatDau;

    public PanelCuonMuot()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.NenChinh;
    }

    public event EventHandler? SuKienCuon;

    public int ViTriCuon => _viTriCuon;

    public bool HienThanCuon => _noiDungCao > ClientSize.Height;

    public void DatNoiDungCao(int cao)
    {
        _noiDungCao = Math.Max(0, cao);
        CapNhatViTri(_viTriCuon);
        Invalidate();
    }

    public void Cuon(int delta)
    {
        if (delta == 0)
        {
            return;
        }

        int buoc = LogicalToDeviceUnits(52) * Math.Sign(delta);
        CapNhatViTri(_viTriCuon + buoc);
    }

    public void CuonToi(int viTriNoiDung, int caoMuc)
    {
        if (_viTriCuon > viTriNoiDung)
        {
            CapNhatViTri(viTriNoiDung);
            return;
        }

        int cuoiMuc = viTriNoiDung + caoMuc;
        if (_viTriCuon + ClientSize.Height < cuoiMuc)
        {
            CapNhatViTri(cuoiMuc - ClientSize.Height);
        }
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        Cuon(e.Delta);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && TinhThanCuon(out int x, out _, out int rong, out _)
            && e.X >= x - LogicalToDeviceUnits(4) && e.X <= x + rong)
        {
            _dangKeo = true;
            _diemKeoBatDau = e.Y;
            _viTriKeoBatDau = _viTriCuon;
            Capture = true;
            Invalidate();
        }

        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (!_dangKeo || !TinhThanCuon(out _, out _, out _, out int caoThan))
        {
            base.OnMouseMove(e);
            return;
        }

        int le = LogicalToDeviceUnits(3);
        int quangDuong = Math.Max(1, ClientSize.Height - 2 * le - caoThan);
        int toiDa = Math.Max(0, _noiDungCao - ClientSize.Height);
        int dich = _viTriKeoBatDau + (int)((long)(e.Y - _diemKeoBatDau) * toiDa / quangDuong);

        CapNhatViTri(dich);
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (_dangKeo)
        {
            _dangKeo = false;
            Capture = false;
            Invalidate();
        }

        base.OnMouseUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (!TinhThanCuon(out int x, out int y, out int rong, out int cao))
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using GraphicsPath duong = UiTheme.DuongBoGoc(new RectangleF(x, y, rong, cao), rong / 2F);
        using var co = new SolidBrush(Color.FromArgb(_dangKeo ? 170 : 90, 100, 116, 139));
        e.Graphics.FillPath(co, duong);
    }

    private bool TinhThanCuon(out int x, out int y, out int rong, out int cao)
    {
        rong = LogicalToDeviceUnits(6);
        x = Width - rong - LogicalToDeviceUnits(3);
        y = 0;
        cao = 0;

        if (_noiDungCao <= ClientSize.Height || ClientSize.Height <= 0)
        {
            return false;
        }

        int le = LogicalToDeviceUnits(3);
        int chieuCaoRay = Math.Max(1, ClientSize.Height - 2 * le);
        cao = Math.Max(LogicalToDeviceUnits(28), (int)((long)chieuCaoRay * ClientSize.Height / _noiDungCao));

        int toiDa = Math.Max(1, _noiDungCao - ClientSize.Height);
        y = le + (int)((long)(chieuCaoRay - cao) * _viTriCuon / toiDa);
        return true;
    }

    private void CapNhatViTri(int viTri)
    {
        int toiDa = Math.Max(0, _noiDungCao - ClientSize.Height);
        int moi = Math.Clamp(viTri, 0, toiDa);

        if (moi == _viTriCuon)
        {
            return;
        }

        _viTriCuon = moi;
        Invalidate();
        SuKienCuon?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>
/// Thanh trên cùng có đường kẻ phân cách 1px màu viền.
/// </summary>
public sealed class ThanhTren : Panel
{
    public ThanhTren()
    {
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = UiTheme.NenChinh;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var but = new Pen(UiTheme.Vien);
        e.Graphics.DrawLine(but, 0, Height - 1, Width, Height - 1);
    }
}

/// <summary>
/// Vách ngăn dọc 1px giữa sidebar và vùng nội dung.
/// </summary>
public sealed class ThanhBen : Panel
{
    public ThanhBen()
    {
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = UiTheme.NenChinh;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var but = new Pen(UiTheme.Vien);
        e.Graphics.DrawLine(but, Width - 1, 0, Width - 1, Height);
    }
}
