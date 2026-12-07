namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Thẻ thông số tài nguyên dạng compact: tiêu đề, giá trị lớn và dòng phụ.
/// Dùng cho lưới 4x2 trên màn hình giám sát tài nguyên (cao chừng 75 logic).
/// </summary>
public sealed class TheChiSoNho : BoGocPanel
{
    private readonly Label _nhan = new();
    private readonly Label _giaTri = new();
    private readonly Label _phu = new();

    public TheChiSoNho()
    {
        _nhan.Font = UiTheme.ChuDam85;
        _nhan.ForeColor = UiTheme.ChuPhu;
        _nhan.AutoSize = false;
        _nhan.AutoEllipsis = true;
        _nhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        _giaTri.Font = UiTheme.ChuNuaDam12;
        _giaTri.ForeColor = UiTheme.ChuChinh;
        _giaTri.AutoSize = false;
        _giaTri.AutoEllipsis = true;
        _giaTri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        _phu.Font = UiTheme.ChuThuong85;
        _phu.ForeColor = UiTheme.ChuMo;
        _phu.AutoSize = false;
        _phu.AutoEllipsis = true;
        _phu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        Controls.Add(_nhan);
        Controls.Add(_giaTri);
        Controls.Add(_phu);
    }

    public void Dat(string nhan, string giaTri, string phu, Color mau)
    {
        _nhan.Text = nhan;
        _giaTri.Text = giaTri;
        _giaTri.ForeColor = mau;
        _phu.Text = phu;
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);

        int le = LogicalToDeviceUnits(12);
        int chieuRong = Math.Max(LogicalToDeviceUnits(30), Width - 2 * le);
        _nhan.SetBounds(le, LogicalToDeviceUnits(6), chieuRong, LogicalToDeviceUnits(16));
        _giaTri.SetBounds(le, LogicalToDeviceUnits(22), chieuRong, LogicalToDeviceUnits(24));
        _phu.SetBounds(le, LogicalToDeviceUnits(46), chieuRong, LogicalToDeviceUnits(15));
    }
}
