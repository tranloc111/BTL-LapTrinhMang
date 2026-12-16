using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Panel thương hiệu nền gradient xanh của trang đăng nhập, kèm hoạ tiết tròn mờ.
/// </summary>
public sealed class PanelThuongHieu : Panel
{
    public PanelThuongHieu()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw, true);

        BackColor = UiTheme.XanhDam;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Rectangle khung = ClientRectangle;
        if (khung.Width <= 0 || khung.Height <= 0)
        {
            return;
        }

        using (var gradient = new LinearGradientBrush(khung, UiTheme.Xanh, UiTheme.Mau("#1E3A8A"), 90F))
        {
            e.Graphics.FillRectangle(gradient, khung);
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using (var quang = new SolidBrush(Color.FromArgb(20, Color.White)))
        {
            e.Graphics.FillEllipse(quang, khung.Width - 160, -110, 340, 340);
        }

        using (var quang = new SolidBrush(Color.FromArgb(14, Color.White)))
        {
            e.Graphics.FillEllipse(quang, -120, khung.Height - 210, 360, 360);
        }
    }
}
