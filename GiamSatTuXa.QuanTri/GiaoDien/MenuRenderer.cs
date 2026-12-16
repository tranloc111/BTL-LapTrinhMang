namespace GiamSatTuXa.QuanTri.GiaoDien;

public sealed class BangMauMenu : ProfessionalColorTable
{
    public override Color MenuItemSelected => UiTheme.XanhNhat;

    public override Color MenuItemSelectedGradientBegin => UiTheme.XanhNhat;

    public override Color MenuItemSelectedGradientEnd => UiTheme.XanhNhat;

    public override Color MenuItemBorder => UiTheme.XanhNhat;

    public override Color MenuItemPressedGradientBegin => UiTheme.NenChinh;

    public override Color MenuItemPressedGradientEnd => UiTheme.NenChinh;

    public override Color MenuBorder => UiTheme.Vien;

    public override Color ToolStripDropDownBackground => UiTheme.NenChinh;

    public override Color ImageMarginGradientBegin => UiTheme.NenChinh;

    public override Color ImageMarginGradientMiddle => UiTheme.NenChinh;

    public override Color ImageMarginGradientEnd => UiTheme.NenChinh;

    public override Color SeparatorDark => UiTheme.Vien;

    public override Color SeparatorLight => UiTheme.Vien;
}

/// <summary>
/// Renderer menu ngữ cảnh theo bảng màu light mode của ứng dụng.
/// </summary>
public sealed class TrinhDienMenu : ToolStripProfessionalRenderer
{
    public TrinhDienMenu() : base(new BangMauMenu())
    {
        RoundedEdges = false;
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        using var but = new Pen(UiTheme.Vien);
        Rectangle khung = e.AffectedBounds;
        e.Graphics.DrawRectangle(but, 0, 0, khung.Width - 1, khung.Height - 1);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        if (e.Item is null)
        {
            base.OnRenderItemText(e);
            return;
        }

        if (!e.Item.Enabled)
        {
            e.TextColor = UiTheme.ChuMo;
        }
        else if (e.Item.Selected)
        {
            e.TextColor = UiTheme.XanhDam;
        }
        else
        {
            e.TextColor = e.Item.ForeColor;
        }

        base.OnRenderItemText(e);
    }
}
