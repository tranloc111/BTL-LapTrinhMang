using System.Drawing.Drawing2D;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Biểu đồ đường đa chuỗi (CPU, RAM, Ổ đĩa, Mạng) vẽ bằng GDI+.
/// </summary>
public sealed class BieuDoDuong : Control
{
    private static readonly (string Ten, Func<ChiSoTaiNguyen, double> Chon, Color Mau)[] Chuoi =
    {
        ("CPU", d => d.Cpu, UiTheme.Xanh),
        ("RAM", d => d.Ram, UiTheme.XanhLa),
        ("Ổ đĩa", d => d.Disk, UiTheme.Cam),
        ("Mạng", d => d.Mang, UiTheme.Tim)
    };

    private IReadOnlyList<ChiSoTaiNguyen> _duLieu = Array.Empty<ChiSoTaiNguyen>();

    public BieuDoDuong()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.NenChinh;
    }

    public void DatDuLieu(IReadOnlyList<ChiSoTaiNguyen> duLieu)
    {
        _duLieu = duLieu;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        int le = LogicalToDeviceUnits(38);
        int phai = LogicalToDeviceUnits(8);
        int tren = LogicalToDeviceUnits(28);
        int duoi = LogicalToDeviceUnits(24);
        var vung = new Rectangle(le, tren, Width - le - phai, Height - tren - duoi);

        if (vung.Width < 60 || vung.Height < 50)
        {
            return;
        }

        VeLuoi(g, vung);
        VeChuThich(g, vung);

        if (_duLieu.Count == 0)
        {
            TextRenderer.DrawText(
                g,
                "Chưa có dữ liệu tài nguyên",
                UiTheme.ChuThuong9,
                vung,
                UiTheme.ChuMo,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        foreach (var chuoi in Chuoi)
        {
            VeMotChuoi(g, vung, chuoi.Chon, chuoi.Mau);
        }
    }

    private void VeLuoi(Graphics g, Rectangle vung)
    {
        int le = LogicalToDeviceUnits(38);
        using var butLuoi = new Pen(UiTheme.Mau("#EDF1F7"));
        using var butTruc = new Pen(UiTheme.Vien);

        for (int i = 0; i <= 4; i++)
        {
            int y = vung.Top + vung.Height * i / 4;
            g.DrawLine(butLuoi, vung.Left, y, vung.Right, y);
            TextRenderer.DrawText(
                g,
                (100 - i * 25).ToString(),
                UiTheme.ChuThuong85,
                new Rectangle(0, y - LogicalToDeviceUnits(8), le - LogicalToDeviceUnits(8), LogicalToDeviceUnits(16)),
                UiTheme.ChuMo,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }

        g.DrawLine(butTruc, vung.Left, vung.Bottom, vung.Right, vung.Bottom);

        if (_duLieu.Count < 2)
        {
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            int chiSo = (int)Math.Round(i * (_duLieu.Count - 1) / 3D);
            float x = vung.Left + vung.Width * chiSo / (_duLieu.Count - 1F);
            string nhan = _duLieu[chiSo].ThoiGian.ToString("HH:mm");
            var khung = new Rectangle((int)x - LogicalToDeviceUnits(24), vung.Bottom + LogicalToDeviceUnits(4), LogicalToDeviceUnits(48), LogicalToDeviceUnits(18));
            khung.X = Math.Clamp(khung.X, 0, Math.Max(0, Width - khung.Width));
            TextRenderer.DrawText(g, nhan, UiTheme.ChuThuong85, khung, UiTheme.ChuMo, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    private static void VeChuThich(Graphics g, Rectangle vung)
    {
        int x = vung.Right;

        for (int i = Chuoi.Length - 1; i >= 0; i--)
        {
            var chuoi = Chuoi[i];
            Size co = TextRenderer.MeasureText(chuoi.Ten, UiTheme.ChuThuong85);
            x -= co.Width;

            if (x < vung.Left)
            {
                return;
            }

            TextRenderer.DrawText(
                g,
                chuoi.Ten,
                UiTheme.ChuThuong85,
                new Rectangle(x, 0, co.Width, vung.Top),
                UiTheme.ChuPhu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            using var but = new Pen(chuoi.Mau, 2.4F);
            g.DrawLine(but, x - 16, vung.Top / 2, x - 5, vung.Top / 2);
            x -= 24;
        }
    }

    private void VeMotChuoi(Graphics g, Rectangle vung, Func<ChiSoTaiNguyen, double> chon, Color mau)
    {
        int soDiem = _duLieu.Count;
        var diem = new PointF[soDiem];

        for (int i = 0; i < soDiem; i++)
        {
            float x = soDiem == 1
                ? vung.Left + vung.Width / 2F
                : vung.Left + vung.Width * i / (soDiem - 1F);

            double giaTri = Math.Clamp(chon(_duLieu[i]), 0, 100);
            float y = vung.Bottom - (float)(giaTri / 100D) * vung.Height;
            diem[i] = new PointF(x, y);
        }

        using var but = new Pen(mau, 2.2F)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        if (soDiem >= 3)
        {
            g.DrawCurve(but, diem, 0.35F);
        }
        else if (soDiem >= 2)
        {
            // DrawLines cần ít nhất 2 điểm; với 1 điểm chỉ vẽ chấm ở phía dưới.
            g.DrawLines(but, diem);
        }

        using var co = new SolidBrush(mau);
        g.FillEllipse(co, diem[^1].X - 3F, diem[^1].Y - 3F, 6F, 6F);
    }
}

/// <summary>
/// Biểu đồ cột chồng Online/Offline theo thời gian.
/// </summary>
public sealed class BieuDoCotChong : Control
{
    private IReadOnlyList<DiemOnlineOffline> _duLieu = Array.Empty<DiemOnlineOffline>();

    public BieuDoCotChong()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.NenChinh;
    }

    public void DatDuLieu(IReadOnlyList<DiemOnlineOffline> duLieu)
    {
        _duLieu = duLieu;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        int le = LogicalToDeviceUnits(34);
        int phai = LogicalToDeviceUnits(8);
        int tren = LogicalToDeviceUnits(28);
        int duoi = LogicalToDeviceUnits(24);
        var vung = new Rectangle(le, tren, Width - le - phai, Height - tren - duoi);

        if (vung.Width < 60 || vung.Height < 50)
        {
            return;
        }

        VeChuThich(g, vung);

        int tongLonNhat = _duLieu.Count == 0 ? 4 : Math.Max(4, _duLieu.Max(d => d.Online + d.Offline));
        int moc = Math.Max(4, (int)Math.Ceiling(tongLonNhat / 4D) * 4);

        using var butLuoi = new Pen(UiTheme.Mau("#EDF1F7"));
        using var butTruc = new Pen(UiTheme.Vien);

        for (int i = 0; i <= 4; i++)
        {
            int y = vung.Top + vung.Height * i / 4;
            g.DrawLine(butLuoi, vung.Left, y, vung.Right, y);
            int giaTri = moc - moc * i / 4;
            TextRenderer.DrawText(
                g,
                giaTri.ToString(),
                UiTheme.ChuThuong85,
                new Rectangle(0, y - LogicalToDeviceUnits(8), le - LogicalToDeviceUnits(8), LogicalToDeviceUnits(16)),
                UiTheme.ChuMo,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }

        g.DrawLine(butTruc, vung.Left, vung.Bottom, vung.Right, vung.Bottom);

        if (_duLieu.Count == 0)
        {
            TextRenderer.DrawText(
                g,
                "Chưa có dữ liệu trạng thái",
                UiTheme.ChuThuong9,
                vung,
                UiTheme.ChuMo,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        float buoc = vung.Width / (float)_duLieu.Count;
        float rongCot = Math.Max(LogicalToDeviceUnits(4), buoc * 0.58F);

        using var coOnline = new SolidBrush(UiTheme.XanhLa);
        using var coOffline = new SolidBrush(UiTheme.Mau("#F87171"));

        for (int i = 0; i < _duLieu.Count; i++)
        {
            DiemOnlineOffline diem = _duLieu[i];
            float x = vung.Left + buoc * i + (buoc - rongCot) / 2F;
            float caoOnline = vung.Height * (float)diem.Online / moc;
            float caoOffline = vung.Height * (float)diem.Offline / moc;

            g.FillRectangle(coOnline, x, vung.Bottom - caoOnline, rongCot, caoOnline);
            g.FillRectangle(coOffline, x, vung.Bottom - caoOnline - caoOffline, rongCot, caoOffline);
        }

        for (int i = 0; i < 4; i++)
        {
            int chiSo = (int)Math.Round(i * (_duLieu.Count - 1) / 3D);
            float x = vung.Left + buoc * chiSo + buoc / 2F;
            string nhan = _duLieu[chiSo].ThoiGian.ToString("HH:mm");
            var khung = new Rectangle((int)x - LogicalToDeviceUnits(24), vung.Bottom + LogicalToDeviceUnits(4), LogicalToDeviceUnits(48), LogicalToDeviceUnits(18));
            khung.X = Math.Clamp(khung.X, 0, Math.Max(0, Width - khung.Width));
            TextRenderer.DrawText(g, nhan, UiTheme.ChuThuong85, khung, UiTheme.ChuMo, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    private static void VeChuThich(Graphics g, Rectangle vung)
    {
        (string Ten, Color Mau)[] muc = { ("Online", UiTheme.XanhLa), ("Offline", UiTheme.Mau("#F87171")) };
        int x = vung.Right;

        for (int i = muc.Length - 1; i >= 0; i--)
        {
            Size co = TextRenderer.MeasureText(muc[i].Ten, UiTheme.ChuThuong85);
            x -= co.Width;

            if (x < vung.Left)
            {
                return;
            }

            TextRenderer.DrawText(
                g,
                muc[i].Ten,
                UiTheme.ChuThuong85,
                new Rectangle(x, 0, co.Width, vung.Top),
                UiTheme.ChuPhu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            using var but = new Pen(muc[i].Mau, 2.4F);
            g.DrawLine(but, x - 16, vung.Top / 2, x - 5, vung.Top / 2);
            x -= 24;
        }
    }
}
