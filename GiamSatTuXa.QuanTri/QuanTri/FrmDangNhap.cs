using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri;

public partial class FrmDangNhap : Form
{
    private readonly System.Windows.Forms.Timer _timerDemNguoc = new();
    private bool _dangXuLy;
    private bool _dangDemNguoc;
    private int _giayConLai;

    public FrmDangNhap()
    {
        InitializeComponent();
        lblPhienBan.Text = $"Phiên bản {Program.PhienBan}";

        _timerDemNguoc.Interval = 1000;
        _timerDemNguoc.Tick += TimerDemNguoc_Tick;
    }

    public PhienNguoiDung? Phien { get; private set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        CoGiaoDienTheoManHinh();

        string? tenDaLuu = LuuPhienDangNhap.DocTenDangNhap();
        if (!string.IsNullOrWhiteSpace(tenDaLuu))
        {
            oTenDangNhap.GiaTri = tenDaLuu;
            chkGhiNho.Checked = true;
            oMatKhau.FocusO();
        }
        else
        {
            oTenDangNhap.FocusO();
        }
    }

    /// <summary>
    /// Ở tỉ lệ DPI lớn trên màn hình nhỏ, form gốc có thể cao hơn vùng làm việc.
    /// Khi đó ẩn panel thương hiệu và thu form về đúng vùng hiển thị để không bị cắt nội dung.
    /// </summary>
    private void CoGiaoDienTheoManHinh()
    {
        Rectangle vung = Screen.FromControl(this).WorkingArea;
        int le = LogicalToDeviceUnits(24);

        if (ClientSize.Width <= vung.Width - le && ClientSize.Height <= vung.Height - le)
        {
            return;
        }

        panelTrai.Visible = false;
        layoutGoc.ColumnStyles[0].Width = 0F;

        int rong = Math.Min(ClientSize.Width, Math.Max(LogicalToDeviceUnits(420), vung.Width - le));
        int cao = Math.Min(ClientSize.Height, Math.Max(LogicalToDeviceUnits(480), vung.Height - le));

        ClientSize = new Size(rong, cao);
        Location = new Point(
            vung.Left + Math.Max(0, (vung.Width - Width) / 2),
            vung.Top + Math.Max(0, (vung.Height - Height) / 2));
    }

    private async void btnDangNhap_Click(object? sender, EventArgs e)
    {
        if (_dangXuLy || _dangDemNguoc)
        {
            return;
        }

        string tenDangNhap = oTenDangNhap.GiaTri.Trim();
        string matKhau = oMatKhau.GiaTri;
        AnLoi();

        if (tenDangNhap.Length == 0 || matKhau.Length == 0)
        {
            HienLoi("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
            return;
        }

        _dangXuLy = true;
        btnDangNhap.Enabled = false;
        btnDangNhap.Text = "Đang đăng nhập…";

        try
        {
            KetQuaXacThuc ketQua = await KhoDichVu.XacThuc.DangNhapAsync(tenDangNhap, matKhau);

            switch (ketQua.KetQua)
            {
                case KetQuaDangNhap.ThanhCong when ketQua.Phien is not null:
                {
                    PhienNguoiDung phien = ketQua.Phien;

                    if (phien.BatBuocDoiMatKhau)
                    {
                        using var doiMatKhau = new FrmDoiMatKhau(phien, batBuoc: true);
                        if (doiMatKhau.ShowDialog(this) != DialogResult.OK)
                        {
                            HienLoi("Bạn phải đổi mật khẩu tạm trước khi sử dụng hệ thống.");
                            KhoDichVu.NhatKy.GhiSuKien(
                                "Xác thực",
                                $"{phien.TenDangNhap} hủy đổi mật khẩu tạm nên chưa vào hệ thống",
                                phien.TenDangNhap,
                                phien.VaiTro,
                                NhomNhatKy.DangNhapDangXuat,
                                "Thất bại");
                            return;
                        }

                        phien = new PhienNguoiDung
                        {
                            TenDangNhap = phien.TenDangNhap,
                            TenHienThi = phien.TenHienThi,
                            VaiTro = phien.VaiTro,
                            BatBuocDoiMatKhau = false
                        };
                    }

                    if (chkGhiNho.Checked)
                    {
                        LuuPhienDangNhap.Luu(tenDangNhap);
                    }
                    else
                    {
                        LuuPhienDangNhap.Xoa();
                    }

                    Phien = phien;
                    KhoDichVu.NhatKy.GhiSuKien(
                        "Xác thực",
                        $"{phien.TenDangNhap} đăng nhập thành công",
                        phien.TenDangNhap,
                        phien.VaiTro,
                        NhomNhatKy.DangNhapDangXuat);
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                case KetQuaDangNhap.SaiThongTin:
                    HienLoi("Tên đăng nhập hoặc mật khẩu không đúng");
                    oMatKhau.DatLai();
                    oMatKhau.FocusO();
                    break;

                case KetQuaDangNhap.LoiKetNoi:
                    HienLoi("Không thể kết nối tới Server, vui lòng kiểm tra lại");
                    break;

                case KetQuaDangNhap.DangBiKhoa:
                    HienLoi("Tên đăng nhập hoặc mật khẩu không đúng");
                    BatDauDemNguoc(ketQua.GiayConLai);
                    break;

                case KetQuaDangNhap.TaiKhoanBiKhoa:
                    HienLoi("Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên hệ thống.");
                    oMatKhau.DatLai();
                    break;
            }
        }
        catch (Exception)
        {
            HienLoi("Không thể kết nối tới Server, vui lòng kiểm tra lại");
        }
        finally
        {
            _dangXuLy = false;

            if (!_dangDemNguoc)
            {
                btnDangNhap.Enabled = true;
                btnDangNhap.Text = "Đăng nhập";
            }
        }
    }

    private void BatDauDemNguoc(int soGiay)
    {
        _giayConLai = Math.Max(1, soGiay);
        _dangDemNguoc = true;

        btnDangNhap.Enabled = false;
        btnDangNhap.Text = $"Thử lại sau {_giayConLai}s";
        oTenDangNhap.Enabled = false;
        oMatKhau.Enabled = false;
        _timerDemNguoc.Start();
    }

    private void TimerDemNguoc_Tick(object? sender, EventArgs e)
    {
        _giayConLai--;

        if (_giayConLai > 0)
        {
            btnDangNhap.Text = $"Thử lại sau {_giayConLai}s";
            return;
        }

        _timerDemNguoc.Stop();
        _dangDemNguoc = false;
        btnDangNhap.Enabled = true;
        btnDangNhap.Text = "Đăng nhập";
        oTenDangNhap.Enabled = true;
        oMatKhau.Enabled = true;
        oMatKhau.DatLai();
        oMatKhau.FocusO();
        AnLoi();
    }

    private void HienLoi(string thongDiep)
    {
        lblLoi.Text = thongDiep;
        lblLoi.Visible = true;
    }

    private void AnLoi()
    {
        lblLoi.Text = string.Empty;
        lblLoi.Visible = false;
    }

    private void linkQuenMatKhau_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        MessageBox.Show(
            this,
            "Vui lòng liên hệ quản trị viên hệ thống để đặt lại mật khẩu.\nHotline nội bộ: 1800 6868 (nhánh 2).",
            "Quên mật khẩu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void chkGiaLapLoi_CheckedChanged(object? sender, EventArgs e)
    {
        KhoDichVu.XacThuc.GiaLapLoiKetNoi = chkGiaLapLoi.Checked;
    }

    private void FrmDangNhap_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _timerDemNguoc.Stop();
    }
}
