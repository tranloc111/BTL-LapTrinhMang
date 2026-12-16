using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri;

/// <summary>
/// Hộp thoại đổi mật khẩu. Giao diện tĩnh dựng trong mã nguồn, không có file designer
/// vì đây là hộp thoại nhỏ, một mục đích.
/// </summary>
public sealed class FrmDoiMatKhau : Form
{
    private readonly PhienNguoiDung _phien;
    private readonly bool _batBuoc;
    private readonly OTextBox _oMatKhauCu = new() { SuDungMatKhau = true, GoiY = "Nhập mật khẩu hiện tại" };
    private readonly OTextBox _oMatKhauMoi = new() { SuDungMatKhau = true, GoiY = "Ít nhất 6 ký tự" };
    private readonly OTextBox _oXacNhan = new() { SuDungMatKhau = true, GoiY = "Nhập lại mật khẩu mới" };
    private readonly Label _lblLoi = new();
    private readonly Button _btnLuu = UiTheme.TaoNutChinh("Lưu thay đổi");

    public FrmDoiMatKhau(PhienNguoiDung phien, bool batBuoc = false)
    {
        _phien = phien;
        _batBuoc = batBuoc;

        Text = batBuoc ? "Đổi mật khẩu bắt buộc" : "Đổi mật khẩu";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ControlBox = !batBuoc;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = UiTheme.NenChinh;
        Font = UiTheme.ChuThuong9;
        ClientSize = new Size(480, 438);

        XayDungGiaoDien();

        // Đặt sau khi dựng xong điều khiển để PerformAutoScale áp dụng cho toàn bộ cây giao diện.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
    }

    private void XayDungGiaoDien()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9,
            BackColor = UiTheme.NenChinh,
            Padding = new Padding(24, 20, 24, 20)
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 9; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        var lblTieuDe = new Label
        {
            Text = _batBuoc ? "Đổi mật khẩu bắt buộc" : "Đổi mật khẩu",
            Font = UiTheme.ChuNuaDam18,
            ForeColor = UiTheme.ChuChinh,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 2)
        };

        var lblMoTa = new Label
        {
            Text = _batBuoc
                ? $"Tài khoản {_phien.TenDangNhap} đang dùng mật khẩu tạm. Hãy đặt mật khẩu riêng trước khi tiếp tục."
                : $"Cập nhật mật khẩu cho tài khoản {_phien.TenDangNhap}.",
            Font = UiTheme.ChuThuong95,
            ForeColor = _batBuoc ? UiTheme.Cam : UiTheme.ChuPhu,
            AutoSize = false,
            Height = 24,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 16)
        };

        _lblLoi.Font = UiTheme.ChuThuong9;
        _lblLoi.ForeColor = UiTheme.Do;
        _lblLoi.Height = 34;
        _lblLoi.Dock = DockStyle.Fill;
        _lblLoi.TextAlign = ContentAlignment.MiddleLeft;
        _lblLoi.Margin = new Padding(0, 2, 0, 2);
        _lblLoi.Visible = false;

        _btnLuu.Height = 40;
        _btnLuu.Width = 130;
        _btnLuu.Dock = DockStyle.None;
        _btnLuu.Margin = new Padding(8, 0, 0, 0);
        _btnLuu.Click += BtnLuu_Click;

        var btnHuy = UiTheme.TaoNutPhu("Hủy bỏ");
        btnHuy.Height = 40;
        btnHuy.Width = 100;
        btnHuy.Dock = DockStyle.None;
        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.Margin = new Padding(0);
        btnHuy.Visible = !_batBuoc;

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

        layout.Controls.Add(lblTieuDe, 0, 0);
        layout.Controls.Add(lblMoTa, 0, 1);
        layout.Controls.Add(TaoNhan("MẬT KHẨU HIỆN TẠI"), 0, 2);
        layout.Controls.Add(TaoO(_oMatKhauCu), 0, 3);
        layout.Controls.Add(TaoNhan("MẬT KHẨU MỚI"), 0, 4);
        layout.Controls.Add(TaoO(_oMatKhauMoi), 0, 5);
        layout.Controls.Add(TaoNhan("XÁC NHẬN MẬT KHẨU MỚI"), 0, 6);
        layout.Controls.Add(TaoO(_oXacNhan), 0, 7);

        var panelDuoi = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0, 2, 0, 0)
        };
        panelDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelDuoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelDuoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelDuoi.Controls.Add(_lblLoi, 0, 0);
        panelDuoi.Controls.Add(flowNut, 0, 1);
        layout.Controls.Add(panelDuoi, 0, 8);

        Controls.Add(layout);
        AcceptButton = _btnLuu;

        if (!_batBuoc)
        {
            CancelButton = btnHuy;
        }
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

    private async void BtnLuu_Click(object? sender, EventArgs e)
    {
        AnLoi();

        string cu = _oMatKhauCu.GiaTri;
        string moi = _oMatKhauMoi.GiaTri;
        string xacNhan = _oXacNhan.GiaTri;

        if (cu.Length == 0 || moi.Length == 0 || xacNhan.Length == 0)
        {
            HienLoi("Vui lòng nhập đầy đủ các trường mật khẩu.");
            return;
        }

        if (!string.Equals(moi, xacNhan, StringComparison.Ordinal))
        {
            HienLoi("Mật khẩu mới và xác nhận mật khẩu không khớp.");
            return;
        }

        if (moi.Length < 6)
        {
            HienLoi("Mật khẩu mới phải có ít nhất 6 ký tự.");
            return;
        }

        _btnLuu.Enabled = false;
        _btnLuu.Text = "Đang lưu…";

        try
        {
            KetQuaDoiMatKhau ketQua = await KhoDichVu.XacThuc.DoiMatKhauAsync(_phien.TenDangNhap, cu, moi);
            if (!ketQua.ThanhCong)
            {
                HienLoi(ketQua.ThongDiep);
                _oMatKhauCu.DatLai();
                _oMatKhauCu.FocusO();
                return;
            }

            KhoDichVu.NhatKy.GhiSuKien(
                "Xác thực",
                _batBuoc
                    ? $"{_phien.TenDangNhap} đổi mật khẩu tạm thành công"
                    : $"{_phien.TenDangNhap} đổi mật khẩu thành công",
                _phien.TenDangNhap,
                _phien.VaiTro,
                NhomNhatKy.DangNhapDangXuat);

            MessageBox.Show(
                this,
                ketQua.ThongDiep,
                "Đổi mật khẩu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception)
        {
            HienLoi("Không thể kết nối tới Server, vui lòng kiểm tra lại.");
        }
        finally
        {
            _btnLuu.Enabled = true;
            _btnLuu.Text = "Lưu thay đổi";
        }
    }

    private void HienLoi(string thongDiep)
    {
        _lblLoi.Text = thongDiep;
        _lblLoi.Visible = true;
    }

    private void AnLoi()
    {
        _lblLoi.Text = string.Empty;
        _lblLoi.Visible = false;
    }
}
