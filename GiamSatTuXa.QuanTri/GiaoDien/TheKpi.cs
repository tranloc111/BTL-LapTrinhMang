namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Thẻ KPI: icon màu, nhãn, giá trị lớn và dòng phụ.
/// </summary>
public sealed class TheKpi : BoGocPanel
{
    private readonly BieuTuongIcon _icon;
    private readonly Label _nhan;
    private readonly Label _giaTri;
    private readonly Label _phu;

    public TheKpi()
    {
        Padding = new Padding(0);

        _icon = new BieuTuongIcon();
        _nhan = new Label
        {
            AutoSize = false,
            AutoEllipsis = true,
            BackColor = UiTheme.NenChinh,
            ForeColor = UiTheme.ChuPhu,
            Font = UiTheme.ChuThuong9,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _giaTri = new Label
        {
            AutoSize = false,
            AutoEllipsis = true,
            BackColor = UiTheme.NenChinh,
            ForeColor = UiTheme.ChuChinh,
            Font = UiTheme.ChuNuaDam21,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _phu = new Label
        {
            AutoSize = false,
            AutoEllipsis = true,
            BackColor = UiTheme.NenChinh,
            ForeColor = UiTheme.ChuMo,
            Font = UiTheme.ChuThuong85,
            TextAlign = ContentAlignment.MiddleLeft
        };

        Controls.Add(_icon);
        Controls.Add(_nhan);
        Controls.Add(_giaTri);
        Controls.Add(_phu);
    }

    public void Dat(string nhan, string khoaBieuTuong, string giaTri, string phu, Color mauPhu, Color mauBieuTuong)
    {
        _nhan.Text = nhan;
        _icon.Khoa = khoaBieuTuong;
        _icon.Mau = mauBieuTuong;
        _icon.MauNen = Color.FromArgb(26, mauBieuTuong);
        _giaTri.Text = giaTri;
        _phu.Text = phu;
        _phu.ForeColor = mauPhu;
        Invalidate();
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);

        int le = LogicalToDeviceUnits(16);
        int coIcon = LogicalToDeviceUnits(40);
        int xChu = le + coIcon + LogicalToDeviceUnits(12);
        int rongChu = Math.Max(LogicalToDeviceUnits(40), Width - xChu - le);

        _icon.SetBounds(le, le, coIcon, coIcon);
        _nhan.SetBounds(xChu, le + LogicalToDeviceUnits(1), rongChu, LogicalToDeviceUnits(18));
        _giaTri.SetBounds(xChu, le + LogicalToDeviceUnits(19), rongChu, LogicalToDeviceUnits(38));
        _phu.SetBounds(le, Height - LogicalToDeviceUnits(28), Math.Max(LogicalToDeviceUnits(40), Width - 2 * le), LogicalToDeviceUnits(18));
    }
}
