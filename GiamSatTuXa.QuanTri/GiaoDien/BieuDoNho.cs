using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Biểu đồ đường nhỏ cho một thông số tài nguyên. Vẽ bằng GDI+, mọi pen/brush
/// đều nằm trong using nên không rò rỉ tài nguyên khi reload hoặc resize.
/// </summary>
public sealed class BieuDoNho : Control
{
    private IReadOnlyList<double> _giaTri = Array.Empty<double>();
    private IReadOnlyList<DateTime> _thoiGian = Array.Empty<DateTime>();
    private string _tieuDe = string.Empty;
    private string _donVi = string.Empty;
    private Color _mau = UiTheme.Xanh;

    public BieuDoNho()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.NenChinh;
        Margin = new Padding(6);
    }

    public void DatDuLieu(
        IReadOnlyList<double> giaTri,
        IReadOnlyList<DateTime> thoiGian,
        string tieuDe,
        string donVi,
        Color mau)
    {
        _giaTri = giaTri ?? Array.Empty<double>();
        _thoiGian = thoiGian ?? Array.Empty<DateTime>();
        _tieuDe = tieuDe;
        _donVi = donVi;
        _mau = mau;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 80 || Height < 70)
        {
            return;
        }

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        var khungTieuDe = new Rectangle(
            LogicalToDeviceUnits(8),
            LogicalToDeviceUnits(3),
            Width - LogicalToDeviceUnits(16),
            LogicalToDeviceUnits(16));
        TextRenderer.DrawText(
            g,
            _tieuDe,
            UiTheme.ChuDam85,
            khungTieuDe,
            UiTheme.ChuPhu,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        var khungGiaTri = new Rectangle(
            LogicalToDeviceUnits(8),
            LogicalToDeviceUnits(18),
            Width - LogicalToDeviceUnits(16),
            LogicalToDeviceUnits(20));
        string chuGiaTri = _giaTri.Count == 0
            ? "—"
            : $"{_giaTri[^1]:0.0} {_donVi}";
        TextRenderer.DrawText(
            g,
            chuGiaTri,
            UiTheme.ChuNuaDam12,
            khungGiaTri,
            _mau,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        int le = LogicalToDeviceUnits(8);
        int tren = LogicalToDeviceUnits(42);
        int duoi = LogicalToDeviceUnits(16);
        var vung = new Rectangle(le, tren, Width - 2 * le, Height - tren - duoi);
        if (vung.Width < 30 || vung.Height < 24)
        {
            return;
        }

        using (var butVien = new Pen(UiTheme.Vien))
        {
            g.DrawRectangle(butVien, vung);
            for (int i = 1; i < 3; i++)
            {
                int y = vung.Top + vung.Height * i / 3;
                g.DrawLine(butVien, vung.Left, y, vung.Right, y);
            }
        }

        if (_giaTri.Count == 0)
        {
            TextRenderer.DrawText(
                g,
                "Chưa có dữ liệu",
                UiTheme.ChuThuong85,
                vung,
                UiTheme.ChuMo,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        double lonNhat = Math.Max(1D, _giaTri.Max() * 1.15D);
        int soDiem = Math.Min(_giaTri.Count, 240);
        int batDau = _giaTri.Count - soDiem;
        var diem = new PointF[soDiem];

        for (int i = 0; i < soDiem; i++)
        {
            double giaTri = _giaTri[batDau + i];
            float x = soDiem == 1
                ? vung.Left + vung.Width / 2F
                : vung.Left + vung.Width * i / (soDiem - 1F);
            float y = vung.Bottom - (float)(Math.Clamp(giaTri, 0D, lonNhat) / lonNhat) * vung.Height;
            diem[i] = new PointF(x, y);
        }

        if (soDiem > 2)
        {
            using var co = new SolidBrush(Color.FromArgb(26, _mau));
            var da = new PointF[diem.Length + 2];
            da[0] = new PointF(diem[0].X, vung.Bottom);
            Array.Copy(diem, 0, da, 1, diem.Length);
            da[^1] = new PointF(diem[^1].X, vung.Bottom);
            g.FillPolygon(co, da);
        }

        using (var but = new Pen(_mau, 2F)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        })
        {
            if (soDiem >= 3)
            {
                g.DrawCurve(but, diem, 0.35F);
            }
            else if (soDiem >= 2)
            {
                // DrawLines cần ít nhất 2 điểm; với 1 điểm chỉ vẽ chấm ở phía dưới.
                g.DrawLines(but, diem);
            }
        }

        using (var coDiem = new SolidBrush(_mau))
        {
            PointF cuoi = diem[^1];
            g.FillEllipse(coDiem, cuoi.X - 2.5F, cuoi.Y - 2.5F, 5F, 5F);
        }

        if (_thoiGian.Count > 0)
        {
            string nhanDau = _thoiGian[batDau].ToString("HH:mm dd/MM");
            string nhanCuoi = _thoiGian[^1].ToString("HH:mm dd/MM");
            TextRenderer.DrawText(
                g,
                nhanDau,
                UiTheme.ChuThuong85,
                new Rectangle(vung.Left, vung.Bottom + LogicalToDeviceUnits(2), vung.Width / 2, duoi),
                UiTheme.ChuMo,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(
                g,
                nhanCuoi,
                UiTheme.ChuThuong85,
                new Rectangle(vung.Left + vung.Width / 2, vung.Bottom + LogicalToDeviceUnits(2), vung.Width / 2, duoi),
                UiTheme.ChuMo,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }
    }
}
