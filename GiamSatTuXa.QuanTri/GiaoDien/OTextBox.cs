namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Ô nhập liệu bo góc, viền đổi màu khi focus; hỗ trợ chế độ mật khẩu có nút hiện/ẩn.
/// </summary>
public class OTextBox : BoGocPanel
{
    private readonly TextBox _oNhap;
    private readonly Button _nutMatKhau;
    private bool _dangHienMatKhau;

    public OTextBox()
    {
        BanKinh = 8;
        BackColor = UiTheme.NenChinh;
        Height = 44;
        Padding = new Padding(14, 10, 14, 10);

        _oNhap = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Font = UiTheme.ChuThuong10,
            BackColor = UiTheme.NenChinh,
            ForeColor = UiTheme.ChuChinh
        };

        _oNhap.GotFocus += (_, _) => MauVien = UiTheme.Xanh;
        _oNhap.LostFocus += (_, _) => MauVien = UiTheme.Vien;
        _oNhap.TextChanged += (_, _) => SuKienThayDoi?.Invoke(this, EventArgs.Empty);

        _nutMatKhau = new Button
        {
            Text = "Hiện",
            Dock = DockStyle.Right,
            Width = 46,
            FlatStyle = FlatStyle.Flat,
            BackColor = UiTheme.NenChinh,
            ForeColor = UiTheme.XanhDam,
            Font = UiTheme.ChuThuong85,
            Cursor = Cursors.Hand,
            TabStop = false,
            Visible = false,
            UseVisualStyleBackColor = false
        };

        _nutMatKhau.FlatAppearance.BorderSize = 0;
        _nutMatKhau.FlatAppearance.MouseOverBackColor = UiTheme.XanhNhat;
        _nutMatKhau.Click += (_, _) =>
        {
            _dangHienMatKhau = !_dangHienMatKhau;
            _oNhap.UseSystemPasswordChar = !_dangHienMatKhau;
            _nutMatKhau.Text = _dangHienMatKhau ? "Ẩn" : "Hiện";
            _oNhap.Focus();
            _oNhap.SelectionStart = _oNhap.TextLength;
        };

        Controls.Add(_oNhap);
        Controls.Add(_nutMatKhau);
    }

    public event EventHandler? SuKienThayDoi;

    public string GiaTri
    {
        get => _oNhap.Text;
        set => _oNhap.Text = value;
    }

    public string GoiY
    {
        get => _oNhap.PlaceholderText;
        set => _oNhap.PlaceholderText = value;
    }

    public bool SuDungMatKhau
    {
        get => _oNhap.UseSystemPasswordChar;
        set
        {
            _oNhap.UseSystemPasswordChar = value;
            _nutMatKhau.Visible = value;
            Padding = value ? new Padding(14, 10, 8, 10) : new Padding(14, 10, 14, 10);
        }
    }

    public void DatLai()
    {
        _oNhap.Clear();
    }

    public void FocusO()
    {
        _oNhap.Focus();
    }

    public void ChonHet()
    {
        _oNhap.SelectAll();
    }
}
