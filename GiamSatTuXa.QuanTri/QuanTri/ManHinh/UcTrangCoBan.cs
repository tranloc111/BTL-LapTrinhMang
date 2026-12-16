namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Khung trang chuẩn: tiêu đề, mô tả và vùng nội dung cho mọi màn hình con.
/// </summary>
public partial class UcTrangCoBan : UserControl
{
    private bool _daXayDungNoiDung;

    public UcTrangCoBan()
    {
        InitializeComponent();
    }

    protected UcTrangCoBan(string tieuDe, string moTa) : this()
    {
        TieuDeTrang = tieuDe;
        MoTa = moTa;
    }

    public string TieuDeTrang
    {
        get => lblTieuDe.Text;
        set => lblTieuDe.Text = value;
    }

    public string MoTa
    {
        get => lblMoTa.Text;
        set => lblMoTa.Text = value;
    }

    protected Panel VungNoiDung => panelNoiDung;

    protected virtual void XayDungNoiDung()
    {
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (_daXayDungNoiDung)
        {
            return;
        }

        _daXayDungNoiDung = true;
        XayDungNoiDung();
    }
}
