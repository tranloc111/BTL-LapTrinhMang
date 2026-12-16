using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri;

/// <summary>
/// Hộp thoại tạo tài khoản mới hoặc chỉnh sửa họ tên/vai trò.
/// Tài khoản mới dùng mật khẩu tạm và có cờ bắt buộc đổi mật khẩu ở lần đăng nhập đầu.
/// </summary>
public sealed class FrmTaiKhoan : Form
{
    private readonly TaiKhoanNguoiDung? _taiKhoan;
    private readonly bool _taoMoi;
    private readonly bool _khoaVaiTro;
    private readonly OTextBox _oTenDangNhap = new() { GoiY = "Ví dụ: nguyen.van.an" };
    private readonly OTextBox _oHoTen = new() { GoiY = "Họ và tên đầy đủ" };
    private readonly OTextBox _oMatKhau = new() { SuDungMatKhau = true, GoiY = "Ít nhất 6 ký tự" };
    private readonly OTextBox _oXacNhan = new() { SuDungMatKhau = true, GoiY = "Nhập lại mật khẩu tạm" };
    private readonly ComboBox _cboVaiTro = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox _chkBaoDoi = new();
    private readonly Label _lblLoi = new();
    private readonly Button _btnLuu = UiTheme.TaoNutChinh("Tạo tài khoản");

    public FrmTaiKhoan()
        : this(null, false)
    {
    }

    public FrmTaiKhoan(TaiKhoanNguoiDung? taiKhoan, bool khoaVaiTro = false)
    {
        _taiKhoan = taiKhoan;
        _taoMoi = taiKhoan is null;
        _khoaVaiTro = khoaVaiTro;

        Text = _taoMoi ? "Tạo tài khoản mới" : "Chỉnh sửa tài khoản";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = UiTheme.NenChinh;
        Font = UiTheme.ChuThuong9;
        ClientSize = new Size(560, _taoMoi ? 660 : 480);

        XayDungGiaoDien();

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
    }

    public string TenDangNhap => _oTenDangNhap.GiaTri.Trim();

    public string HoTen => _oHoTen.GiaTri.Trim();

    public GiamSatTuXa.QuanTri.Services.VaiTro VaiTro =>
        _cboVaiTro.SelectedItem is GiamSatTuXa.QuanTri.Services.VaiTro vaiTro
            ? vaiTro
            : GiamSatTuXa.QuanTri.Services.VaiTro.Operator;

    public string MatKhauTam => _oMatKhau.GiaTri;

    public bool BatBuocDoiMatKhau => _chkBaoDoi.Checked;

    private void XayDungGiaoDien()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 0,
            BackColor = UiTheme.NenChinh,
            Padding = new Padding(26, 22, 26, 20)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        ThemHang(layout, TaoTieuDe());
        ThemHang(layout, TaoMoTa());

        _oTenDangNhap.GiaTri = _taiKhoan?.TenDangNhap ?? string.Empty;
        _oTenDangNhap.Enabled = _taoMoi;
        _oHoTen.GiaTri = _taiKhoan?.HoTen ?? string.Empty;

        _cboVaiTro.Items.Add(GiamSatTuXa.QuanTri.Services.VaiTro.Admin);
        _cboVaiTro.Items.Add(GiamSatTuXa.QuanTri.Services.VaiTro.Operator);
        _cboVaiTro.SelectedItem = _taiKhoan?.VaiTro ?? GiamSatTuXa.QuanTri.Services.VaiTro.Operator;
        _cboVaiTro.Enabled = !_khoaVaiTro;
        _cboVaiTro.Dock = DockStyle.Fill;
        _cboVaiTro.Font = UiTheme.ChuThuong10;
        _cboVaiTro.Margin = new Padding(0, 0, 0, 8);

        ThemHang(layout, TaoNhan("TÊN ĐĂNG NHẬP"));
        ThemHang(layout, TaoO(_oTenDangNhap));
        ThemHang(layout, TaoNhan("HỌ VÀ TÊN"));
        ThemHang(layout, TaoO(_oHoTen));
        ThemHang(layout, TaoNhan("VAI TRÒ"));
        ThemHang(layout, _cboVaiTro);

        if (_taoMoi)
        {
            ThemHang(layout, TaoNhan("MẬT KHẨU TẠM THỜI"));
            ThemHang(layout, TaoO(_oMatKhau));
            ThemHang(layout, TaoNhan("XÁC NHẬN MẬT KHẨU TẠM"));
            ThemHang(layout, TaoO(_oXacNhan));
        }

        _chkBaoDoi.Text = "Bắt buộc đổi mật khẩu ở lần đăng nhập đầu tiên";
        _chkBaoDoi.Checked = _taoMoi || _taiKhoan!.BatBuocDoiMatKhau;
        _chkBaoDoi.Enabled = _taoMoi;
        _chkBaoDoi.Font = UiTheme.ChuThuong9;
        _chkBaoDoi.ForeColor = UiTheme.ChuPhu;
        _chkBaoDoi.AutoSize = true;
        _chkBaoDoi.Margin = new Padding(0, 2, 0, 10);
        ThemHang(layout, _chkBaoDoi);

        _lblLoi.Font = UiTheme.ChuThuong9;
        _lblLoi.ForeColor = UiTheme.Do;
        _lblLoi.AutoSize = false;
        _lblLoi.Height = LogicalToDeviceUnits(28);
        _lblLoi.Dock = DockStyle.Fill;
        _lblLoi.TextAlign = ContentAlignment.MiddleLeft;
        _lblLoi.Visible = false;
        _lblLoi.Margin = new Padding(0, 0, 0, 4);
        ThemHang(layout, _lblLoi);

        _btnLuu.AutoSize = false;
        _btnLuu.Dock = DockStyle.None;
        _btnLuu.Width = LogicalToDeviceUnits(150);
        _btnLuu.Height = LogicalToDeviceUnits(42);
        _btnLuu.Text = _taoMoi ? "Tạo tài khoản" : "Lưu thay đổi";
        _btnLuu.Margin = new Padding(LogicalToDeviceUnits(8), 0, 0, 0);
        _btnLuu.Click += BtnLuu_Click;

        var btnHuy = UiTheme.TaoNutPhu("Hủy bỏ");
        btnHuy.AutoSize = false;
        btnHuy.Dock = DockStyle.None;
        btnHuy.Width = LogicalToDeviceUnits(100);
        btnHuy.Height = LogicalToDeviceUnits(42);
        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.Margin = new Padding(0);

        var flowNut = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0, 8, 0, 0)
        };
        flowNut.Controls.Add(_btnLuu);
        flowNut.Controls.Add(btnHuy);
        ThemHang(layout, flowNut);

        Controls.Add(layout);
        AcceptButton = _btnLuu;
        CancelButton = btnHuy;
    }

    private Label TaoTieuDe() => new()
    {
        Text = _taoMoi ? "Tạo tài khoản mới" : "Chỉnh sửa tài khoản",
        Font = UiTheme.ChuNuaDam18,
        ForeColor = UiTheme.ChuChinh,
        AutoSize = true,
        Margin = new Padding(0, 0, 0, 2)
    };

    private Label TaoMoTa() => new()
    {
        Text = _taoMoi
            ? "Tài khoản mới dùng mật khẩu tạm; bật cờ bắt buộc đổi mật khẩu nếu muốn người dùng phải đổi ở lần đăng nhập đầu tiên."
            : $"Cập nhật họ tên và vai trò cho tài khoản {_taiKhoan!.TenDangNhap}.",
        Font = UiTheme.ChuThuong95,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = false,
        Height = LogicalToDeviceUnits(40),
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 0, 0, 12)
    };

    private static Label TaoNhan(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuDam85,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = true,
        Margin = new Padding(0, 6, 0, 6)
    };

    private static OTextBox TaoO(OTextBox o)
    {
        o.Height = 44;
        o.Dock = DockStyle.Fill;
        o.Margin = new Padding(0, 0, 0, 8);
        return o;
    }

    private static void ThemHang(TableLayoutPanel layout, Control control)
    {
        int hang = layout.RowCount;
        layout.RowCount = hang + 1;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(control, 0, hang);
    }

    private void BtnLuu_Click(object? sender, EventArgs e)
    {
        _lblLoi.Visible = false;

        if (TenDangNhap.Length == 0 || HoTen.Length == 0)
        {
            HienLoi("Vui lòng nhập đầy đủ tên đăng nhập và họ tên.");
            return;
        }

        if (_taoMoi)
        {
            if (MatKhauTam.Length < 6)
            {
                HienLoi("Mật khẩu tạm phải có ít nhất 6 ký tự.");
                return;
            }

            if (!string.Equals(MatKhauTam, _oXacNhan.GiaTri, StringComparison.Ordinal))
            {
                HienLoi("Mật khẩu tạm và xác nhận mật khẩu không khớp.");
                return;
            }
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void HienLoi(string thongDiep)
    {
        _lblLoi.Text = thongDiep;
        _lblLoi.Visible = true;
    }
}

/// <summary>Hộp thoại đặt lại mật khẩu tạm cho một tài khoản khác.</summary>
public sealed class FrmDatLaiMatKhau : Form
{
    private readonly TaiKhoanNguoiDung _taiKhoan;
    private readonly OTextBox _oMatKhau = new() { SuDungMatKhau = true, GoiY = "Ít nhất 6 ký tự" };
    private readonly OTextBox _oXacNhan = new() { SuDungMatKhau = true, GoiY = "Nhập lại mật khẩu tạm" };
    private readonly Label _lblLoi = new();
    private readonly Button _btnLuu = UiTheme.TaoNutChinh("Đặt lại mật khẩu");

    public FrmDatLaiMatKhau(TaiKhoanNguoiDung taiKhoan)
    {
        _taiKhoan = taiKhoan;

        Text = "Đặt lại mật khẩu";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = UiTheme.NenChinh;
        Font = UiTheme.ChuThuong9;
        ClientSize = new Size(540, 400);

        XayDungGiaoDien();

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
    }

    public string MatKhauTam => _oMatKhau.GiaTri;

    private void XayDungGiaoDien()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 0,
            BackColor = UiTheme.NenChinh,
            Padding = new Padding(26, 22, 26, 20)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        ThemHang(layout, new Label
        {
            Text = "Đặt lại mật khẩu tạm",
            Font = UiTheme.ChuNuaDam18,
            ForeColor = UiTheme.ChuChinh,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 2)
        });

        ThemHang(layout, new Label
        {
            Text = $"Tài khoản {_taiKhoan.TenDangNhap} sẽ nhận mật khẩu tạm và bắt buộc đổi ở lần đăng nhập tới.",
            Font = UiTheme.ChuThuong95,
            ForeColor = UiTheme.ChuPhu,
            AutoSize = false,
            Height = LogicalToDeviceUnits(44),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 10)
        });

        ThemHang(layout, TaoNhan("MẬT KHẨU TẠM MỚI"));
        ThemHang(layout, TaoO(_oMatKhau));
        ThemHang(layout, TaoNhan("XÁC NHẬN MẬT KHẨU TẠM"));
        ThemHang(layout, TaoO(_oXacNhan));

        _lblLoi.Font = UiTheme.ChuThuong9;
        _lblLoi.ForeColor = UiTheme.Do;
        _lblLoi.AutoSize = false;
        _lblLoi.Height = LogicalToDeviceUnits(28);
        _lblLoi.Dock = DockStyle.Fill;
        _lblLoi.TextAlign = ContentAlignment.MiddleLeft;
        _lblLoi.Visible = false;
        _lblLoi.Margin = new Padding(0, 0, 0, 4);
        ThemHang(layout, _lblLoi);

        _btnLuu.AutoSize = false;
        _btnLuu.Dock = DockStyle.None;
        _btnLuu.Width = LogicalToDeviceUnits(160);
        _btnLuu.Height = LogicalToDeviceUnits(42);
        _btnLuu.Margin = new Padding(LogicalToDeviceUnits(8), 0, 0, 0);
        _btnLuu.Click += BtnLuu_Click;

        var btnHuy = UiTheme.TaoNutPhu("Hủy bỏ");
        btnHuy.AutoSize = false;
        btnHuy.Dock = DockStyle.None;
        btnHuy.Width = LogicalToDeviceUnits(100);
        btnHuy.Height = LogicalToDeviceUnits(42);
        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.Margin = new Padding(0);

        var flowNut = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0, 8, 0, 0)
        };
        flowNut.Controls.Add(_btnLuu);
        flowNut.Controls.Add(btnHuy);
        ThemHang(layout, flowNut);

        Controls.Add(layout);
        AcceptButton = _btnLuu;
        CancelButton = btnHuy;
    }

    private static Label TaoNhan(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuDam85,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = true,
        Margin = new Padding(0, 6, 0, 6)
    };

    private static OTextBox TaoO(OTextBox o)
    {
        o.Height = 44;
        o.Dock = DockStyle.Fill;
        o.Margin = new Padding(0, 0, 0, 8);
        return o;
    }

    private static void ThemHang(TableLayoutPanel layout, Control control)
    {
        int hang = layout.RowCount;
        layout.RowCount = hang + 1;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(control, 0, hang);
    }

    private void BtnLuu_Click(object? sender, EventArgs e)
    {
        _lblLoi.Visible = false;

        if (MatKhauTam.Length < 6)
        {
            _lblLoi.Text = "Mật khẩu tạm phải có ít nhất 6 ký tự.";
            _lblLoi.Visible = true;
            return;
        }

        if (!string.Equals(MatKhauTam, _oXacNhan.GiaTri, StringComparison.Ordinal))
        {
            _lblLoi.Text = "Mật khẩu tạm và xác nhận mật khẩu không khớp.";
            _lblLoi.Visible = true;
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
