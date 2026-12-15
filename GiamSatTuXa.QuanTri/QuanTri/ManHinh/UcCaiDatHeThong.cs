using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Cài đặt hệ thống: 5 nhóm cấu hình (Server, thu thập, cảnh báo, bảo mật, quyền riêng tư).
/// Mỗi nhóm lưu và khôi phục mặc định độc lập; chỉ Admin được thay đổi, Operator chỉ đọc.
/// </summary>
public partial class UcCaiDatHeThong : UcTrangCoBan
{
    private readonly PhienNguoiDung _phien;
    private readonly bool _coQuyen;
    private readonly List<Control> _dieuKhienCoTheSua = new();
    private readonly List<Button> _nutQuanTri = new();
    private readonly Dictionary<string, Label> _ketQua = new();

    private readonly ComboBox _oIp = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _oCong = TaoSo(1, 65534, 9100);
    private readonly Label _lblDichVu = new();
    private CauHinhMayChu? _daLuu;

    private readonly NumericUpDown _oChuKyGui = TaoSo(1, 3600, 1);
    private readonly NumericUpDown _oChuKyDashboard = TaoSo(1, 300, 1);
    private readonly CheckBox _chkCpu = TaoCheck("CPU");
    private readonly CheckBox _chkRam = TaoCheck("RAM");
    private readonly CheckBox _chkDisk = TaoCheck("Ổ đĩa");
    private readonly CheckBox _chkMang = TaoCheck("Mạng");
    private readonly NumericUpDown _oSoNgayLuu = TaoSo(1, 3650, 90);

    private readonly NumericUpDown _oNguongCpu = TaoSo(1, 100, 90);
    private readonly NumericUpDown _oNguongRam = TaoSo(1, 100, 92);
    private readonly NumericUpDown _oNguongDisk = TaoSo(1, 100, 95);
    private readonly NumericUpDown _oPhutOffline = TaoSo(1, 1440, 3);

    private readonly CheckBox _chkXacThuc = TaoCheck("Bắt buộc xác thực tài khoản");
    private readonly CheckBox _chkPhanQuyen = TaoCheck("Phân quyền theo vai trò");
    private readonly CheckBox _chkNhatKyTruyCap = TaoCheck("Ghi nhật ký truy cập");
    private readonly NumericUpDown _oSoLanSai = TaoSo(3, 20, 5);
    private readonly NumericUpDown _oPhutKhoa = TaoSo(1, 1440, 1);

    private readonly NumericUpDown _oNgayTaiNguyen = TaoSo(1, 3650, 90);
    private readonly NumericUpDown _oNgayNhatKy = TaoSo(1, 3650, 365);
    private readonly NumericUpDown _oNgayNhapLieu = TaoSo(1, 3650, 30);
    private readonly NumericUpDown _oNgayPhienManHinh = TaoSo(1, 3650, 30);
    private readonly CheckBox _chkThongBaoThuHoi = TaoCheck("Thông báo cho người bị thu hồi quyền giám sát");
    private readonly ComboBox _cboKenhThongBao = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    private TableLayoutPanel _layoutNhom = null!;
    private bool _dangTai;

    public UcCaiDatHeThong()
        : this(new PhienNguoiDung
        {
            TenDangNhap = "admin",
            TenHienThi = "Quản trị viên",
            VaiTro = VaiTro.Admin
        })
    {
    }

    public UcCaiDatHeThong(PhienNguoiDung phien)
        : base(
            "Cài đặt hệ thống",
            "Kết nối Server, thu thập dữ liệu, ngưỡng cảnh báo, bảo mật và chính sách quyền riêng tư.")
    {
        _phien = phien;
        _coQuyen = QuyenHan.CaiDatHeThong(phien.VaiTro);

        InitializeComponent();
        TaoGiaoDien();
        DatQuyen();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        layoutGoc.RowStyles[0].Height = LogicalToDeviceUnits(64);
        TaiLai();
    }

    private void TaoGiaoDien()
    {
        _layoutNhom = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 0,
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = UiTheme.NenPhu,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        _layoutNhom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelCuon.Controls.Add(_layoutNhom);

        TaoTheMayChu();
        TaoTheThuThap();
        TaoTheCanhBao();
        TaoTheBaoMat();
        TaoTheQuyenRiengTu();

        _lblDichVu.AutoSize = true;
        _lblDichVu.Font = UiTheme.ChuDam9;
        _lblDichVu.Anchor = AnchorStyles.Left;
        _lblDichVu.Margin = new Padding(0, 2, 0, 10);
    }

    private void TaoTheMayChu()
    {
        TableLayoutPanel noiDung = TaoKhungThe(
            DichVuCauHinh.NhomMayChu,
            "Cấu hình Server",
            "Chọn IP LAN để máy khác kết nối. Địa chỉ 127.0.0.1 và ::1 chỉ dùng trên máy này.",
            out Label ketQua);

        _oIp.Width = LogicalToDeviceUnits(350);
        _oIp.Font = UiTheme.ChuThuong10;
        _oIp.DropDown += (_, _) => NapDiaChi(_oIp.Text);
        ThemTruong(noiDung, "Địa chỉ IP của Server", _oIp);

        _oCong.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Cổng dữ liệu TCP", _oCong);

        ThemTruong(noiDung, "Trạng thái dịch vụ", _lblDichVu);

        ThemChanThe(noiDung, DichVuCauHinh.NhomMayChu, ketQua);
    }

    private void TaoTheThuThap()
    {
        TableLayoutPanel noiDung = TaoKhungThe(
            DichVuCauHinh.NhomThuThap,
            "Thu thập dữ liệu",
            "Chu kỳ gửi dữ liệu của Client, chu kỳ tự cập nhật Dashboard, thông số được phép thu thập và chính sách lưu trữ.",
            out Label ketQua);

        _oChuKyGui.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Chu kỳ gửi dữ liệu của Client (giây)", _oChuKyGui);

        _oChuKyDashboard.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Chu kỳ cập nhật Dashboard (giây)", _oChuKyDashboard);
        ThemGhiChu(noiDung, "Chu kỳ này áp dụng ngay cho bộ tự cập nhật của màn hình Tổng quan.");

        var nhomThongSo = TaoHangCheck(_chkCpu, _chkRam, _chkDisk, _chkMang);
        ThemTruong(noiDung, "Thông số được phép thu thập", nhomThongSo);

        _oSoNgayLuu.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Chính sách lưu trữ dữ liệu (ngày)", _oSoNgayLuu);

        ThemChanThe(noiDung, DichVuCauHinh.NhomThuThap, ketQua);
    }

    private void TaoTheCanhBao()
    {
        TableLayoutPanel noiDung = TaoKhungThe(
            DichVuCauHinh.NhomCanhBao,
            "Cảnh báo",
            "Ngưỡng tài nguyên phát sinh cảnh báo và thời gian xác định thiết bị Offline.",
            out Label ketQua);

        _oNguongCpu.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Ngưỡng cảnh báo CPU (%)", _oNguongCpu);

        _oNguongRam.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Ngưỡng cảnh báo RAM (%)", _oNguongRam);

        _oNguongDisk.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Ngưỡng cảnh báo dung lượng ổ đĩa (%)", _oNguongDisk);

        _oPhutOffline.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Thời gian xác định thiết bị Offline (phút)", _oPhutOffline);

        ThemChanThe(noiDung, DichVuCauHinh.NhomCanhBao, ketQua);
    }

    private void TaoTheBaoMat()
    {
        TableLayoutPanel noiDung = TaoKhungThe(
            DichVuCauHinh.NhomBaoMat,
            "Bảo mật",
            "Xác thực tài khoản, phân quyền theo vai trò, nhật ký truy cập và chính sách khóa khi đăng nhập sai.",
            out Label ketQua);

        var nhomTuyChon = TaoHangCheck(_chkXacThuc, _chkPhanQuyen, _chkNhatKyTruyCap);
        ThemTruong(noiDung, "Chính sách bảo mật", nhomTuyChon);

        _oSoLanSai.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Số lần đăng nhập sai tối đa", _oSoLanSai);

        _oPhutKhoa.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Thời gian khóa tạm khi sai quá số lần (phút)", _oPhutKhoa);

        ThemChanThe(noiDung, DichVuCauHinh.NhomBaoMat, ketQua);
    }

    private void TaoTheQuyenRiengTu()
    {
        TableLayoutPanel noiDung = TaoKhungThe(
            DichVuCauHinh.NhomQuyenRiengTu,
            "Quyền riêng tư",
            "Thời gian lưu trữ theo từng loại dữ liệu và chính sách thông báo khi thu hồi quyền giám sát.",
            out Label ketQua);

        _oNgayTaiNguyen.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Lưu dữ liệu tài nguyên (ngày)", _oNgayTaiNguyen);

        _oNgayNhatKy.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Lưu nhật ký hệ thống (ngày)", _oNgayNhatKy);

        _oNgayNhapLieu.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Lưu thống kê hoạt động nhập liệu (ngày)", _oNgayNhapLieu);

        _oNgayPhienManHinh.Width = LogicalToDeviceUnits(140);
        ThemTruong(noiDung, "Lưu phiên chia sẻ màn hình (ngày)", _oNgayPhienManHinh);

        _chkThongBaoThuHoi.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(8));
        ThemTruong(noiDung, "Khi thu hồi quyền giám sát", _chkThongBaoThuHoi);

        _cboKenhThongBao.Width = LogicalToDeviceUnits(360);
        _cboKenhThongBao.Font = UiTheme.ChuThuong10;
        _cboKenhThongBao.Margin = new Padding(0, 0, 0, 10);
        _cboKenhThongBao.Items.AddRange(new object[]
        {
            "Thông báo trong ứng dụng",
            "Thông báo trong ứng dụng + email quản trị",
            "Email quản trị",
            "Không gửi thông báo"
        });
        ThemTruong(noiDung, "Kênh thông báo", _cboKenhThongBao);

        ThemChanThe(noiDung, DichVuCauHinh.NhomQuyenRiengTu, ketQua);
    }

    private TableLayoutPanel TaoKhungThe(
        string ma,
        string tieuDe,
        string moTa,
        out Label ketQua)
    {
        var the = new BoGocPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = UiTheme.NenChinh,
            Padding = new Padding(LogicalToDeviceUnits(18)),
            Margin = new Padding(0, 0, LogicalToDeviceUnits(12), LogicalToDeviceUnits(12))
        };

        var noiDung = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = UiTheme.NenChinh,
            ColumnCount = 2,
            RowCount = 0,
            Margin = new Padding(0)
        };
        noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));

        var lblTieuDe = new Label
        {
            Text = tieuDe,
            Font = UiTheme.ChuDam12,
            ForeColor = UiTheme.ChuChinh,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 2)
        };
        ThemHangRong(noiDung);
        noiDung.Controls.Add(lblTieuDe, 0, 0);
        noiDung.SetColumnSpan(lblTieuDe, 2);

        var lblMoTa = new Label
        {
            Text = moTa,
            Font = UiTheme.ChuThuong9,
            ForeColor = UiTheme.ChuPhu,
            AutoSize = false,
            Dock = DockStyle.Fill,
            Height = LogicalToDeviceUnits(20),
            AutoEllipsis = true,
            Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(10))
        };
        ThemHangRong(noiDung);
        noiDung.Controls.Add(lblMoTa, 0, 1);
        noiDung.SetColumnSpan(lblMoTa, 2);

        ketQua = new Label
        {
            AutoSize = true,
            Font = UiTheme.ChuDam85,
            ForeColor = UiTheme.ChuMo,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 0, LogicalToDeviceUnits(8), 0)
        };
        _ketQua[ma] = ketQua;

        the.Controls.Add(noiDung);
        int hang = _layoutNhom.RowCount;
        _layoutNhom.RowCount = hang + 1;
        _layoutNhom.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layoutNhom.Controls.Add(the, 0, hang);

        return noiDung;
    }

    private void ThemChanThe(TableLayoutPanel noiDung, string ma, Label ketQua)
    {
        var btnLuu = UiTheme.TaoNutChinh("Lưu thay đổi");
        btnLuu.AutoSize = false;
        btnLuu.Dock = DockStyle.None;
        btnLuu.Width = LogicalToDeviceUnits(130);
        btnLuu.Height = LogicalToDeviceUnits(38);
        btnLuu.Margin = new Padding(LogicalToDeviceUnits(8), 0, 0, 0);
        btnLuu.Click += (_, _) => LuuNhom(ma);

        var btnMacDinh = UiTheme.TaoNutPhu("Khôi phục mặc định");
        btnMacDinh.AutoSize = false;
        btnMacDinh.Dock = DockStyle.None;
        btnMacDinh.Width = LogicalToDeviceUnits(160);
        btnMacDinh.Height = LogicalToDeviceUnits(38);
        btnMacDinh.Margin = new Padding(LogicalToDeviceUnits(8), 0, 0, 0);
        btnMacDinh.Click += (_, _) => KhoiPhucNhom(ma);

        _nutQuanTri.Add(btnLuu);
        _nutQuanTri.Add(btnMacDinh);

        var flowNut = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0)
        };
        flowNut.Controls.Add(btnLuu);
        flowNut.Controls.Add(btnMacDinh);

        var chan = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0, LogicalToDeviceUnits(4), 0, 0)
        };
        chan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chan.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        chan.Controls.Add(ketQua, 0, 0);
        chan.Controls.Add(flowNut, 1, 0);

        ThemHangRong(noiDung);
        noiDung.Controls.Add(chan, 0, noiDung.RowCount - 1);
        noiDung.SetColumnSpan(chan, 2);
    }

    private void ThemTruong(TableLayoutPanel noiDung, string nhan, Control dieuKhien, bool rong = false)
    {
        var lbl = new Label
        {
            Text = nhan,
            Font = UiTheme.ChuThuong95,
            ForeColor = UiTheme.ChuPhu,
            AutoSize = false,
            Dock = DockStyle.Fill,
            Height = LogicalToDeviceUnits(22),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, LogicalToDeviceUnits(12), LogicalToDeviceUnits(10))
        };

        if (rong)
        {
            dieuKhien.Dock = DockStyle.Fill;
        }
        else
        {
            dieuKhien.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        }

        dieuKhien.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(10));

        ThemHangRong(noiDung);
        int hang = noiDung.RowCount - 1;
        noiDung.Controls.Add(lbl, 0, hang);
        noiDung.Controls.Add(dieuKhien, 1, hang);

        _dieuKhienCoTheSua.Add(dieuKhien);
    }

    private void ThemGhiChu(TableLayoutPanel noiDung, string noiDungGhiChu)
    {
        var lbl = new Label
        {
            Text = noiDungGhiChu,
            Font = UiTheme.ChuThuong85,
            ForeColor = UiTheme.ChuMo,
            AutoSize = false,
            Dock = DockStyle.Fill,
            Height = LogicalToDeviceUnits(18),
            AutoEllipsis = true,
            Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(8))
        };

        ThemHangRong(noiDung);
        int hang = noiDung.RowCount - 1;
        noiDung.Controls.Add(lbl, 0, hang);
        noiDung.SetColumnSpan(lbl, 2);
    }

    private static void ThemHangRong(TableLayoutPanel noiDung)
    {
        int hang = noiDung.RowCount;
        noiDung.RowCount = hang + 1;
        noiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
    }

    private FlowLayoutPanel TaoHangCheck(params CheckBox[] luaChon)
    {
        var flow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(10))
        };

        foreach (CheckBox chk in luaChon)
        {
            chk.Margin = new Padding(0, 0, LogicalToDeviceUnits(18), LogicalToDeviceUnits(8));
            flow.Controls.Add(chk);
        }

        return flow;
    }

    private static NumericUpDown TaoSo(decimal min, decimal max, decimal giaTri) => new()
    {
        Minimum = min,
        Maximum = max,
        Value = giaTri,
        DecimalPlaces = 0,
        ThousandsSeparator = false,
        Font = UiTheme.ChuThuong10,
        BackColor = UiTheme.NenChinh,
        ForeColor = UiTheme.ChuChinh,
        BorderStyle = BorderStyle.FixedSingle,
        TextAlign = HorizontalAlignment.Right,
        Margin = new Padding(0)
    };

    private static CheckBox TaoCheck(string chu) => new()
    {
        Text = chu,
        AutoSize = true,
        Font = UiTheme.ChuThuong95,
        ForeColor = UiTheme.ChuChinh,
        Margin = new Padding(0)
    };

    private void DatQuyen()
    {
        foreach (Control dieuKhien in _dieuKhienCoTheSua)
        {
            dieuKhien.Enabled = _coQuyen;
        }

        foreach (Button nut in _nutQuanTri)
        {
            nut.Enabled = _coQuyen;
        }

        if (!_coQuyen)
        {
            _oIp.BackColor = UiTheme.NenPhu;
        }
    }

    private void NapDiaChi(string daChon)
    {
        _oIp.Items.Clear();
        foreach (var ip in DiaChiMayChu.LayDanhSach()) _oIp.Items.Add(ip.ToString());
        _oIp.SelectedItem = daChon;
    }

    private void TaiLai()
    {
        _dangTai = true;

        CauHinhHeThong cauHinh = KhoDichVu.CauHinh.HienTai;

        _daLuu = cauHinh.MayChu;
        NapDiaChi(cauHinh.MayChu.DiaChiIp);
        _oCong.Value = Math.Clamp(cauHinh.MayChu.Cong, 1, 65534);

        _oChuKyGui.Value = Math.Clamp(cauHinh.ThuThap.ChuKyGuiGiay, 1, 3600);
        _oChuKyDashboard.Value = Math.Clamp(cauHinh.ThuThap.ChuKyDashboardGiay, 1, 300);
        _chkCpu.Checked = cauHinh.ThuThap.ThuCpu;
        _chkRam.Checked = cauHinh.ThuThap.ThuRam;
        _chkDisk.Checked = cauHinh.ThuThap.ThuDisk;
        _chkMang.Checked = cauHinh.ThuThap.ThuMang;
        _oSoNgayLuu.Value = Math.Clamp(cauHinh.ThuThap.SoNgayLuuTru, 1, 3650);

        _oNguongCpu.Value = Math.Clamp((decimal)cauHinh.CanhBao.NguongCpu, 1, 100);
        _oNguongRam.Value = Math.Clamp((decimal)cauHinh.CanhBao.NguongRam, 1, 100);
        _oNguongDisk.Value = Math.Clamp((decimal)cauHinh.CanhBao.NguongDisk, 1, 100);
        _oPhutOffline.Value = Math.Clamp(cauHinh.CanhBao.PhutXacDinhOffline, 1, 1440);

        _chkXacThuc.Checked = cauHinh.BaoMat.BatBuocXacThuc;
        _chkPhanQuyen.Checked = cauHinh.BaoMat.PhanQuyenTheoVaiTro;
        _chkNhatKyTruyCap.Checked = cauHinh.BaoMat.GhiNhatKyTruyCap;
        _oSoLanSai.Value = Math.Clamp(cauHinh.BaoMat.SoLanSaiToiDa, 3, 20);
        _oPhutKhoa.Value = Math.Clamp(cauHinh.BaoMat.PhutKhoa, 1, 1440);

        _oNgayTaiNguyen.Value = Math.Clamp(cauHinh.QuyenRiengTu.NgayLuuTaiNguyen, 1, 3650);
        _oNgayNhatKy.Value = Math.Clamp(cauHinh.QuyenRiengTu.NgayLuuNhatKy, 1, 3650);
        _oNgayNhapLieu.Value = Math.Clamp(cauHinh.QuyenRiengTu.NgayLuuNhapLieu, 1, 3650);
        _oNgayPhienManHinh.Value = Math.Clamp(cauHinh.QuyenRiengTu.NgayLuuPhienManHinh, 1, 3650);
        _chkThongBaoThuHoi.Checked = cauHinh.QuyenRiengTu.ThongBaoKhiThuHoi;

        string kenh = cauHinh.QuyenRiengTu.KenhThongBao;
        if (!_cboKenhThongBao.Items.Contains(kenh))
        {
            _cboKenhThongBao.Items.Add(kenh);
        }

        _cboKenhThongBao.SelectedItem = kenh;
        _cboKenhThongBao.Enabled = _coQuyen;
        _chkThongBaoThuHoi.Enabled = _coQuyen;

        CapNhatMayChu(KhoDichVu.GiamSat.LayThongTinMayChu());

        lblThongBao.Text = _coQuyen
            ? $"Cập nhật lần cuối {cauHinh.CapNhatLuc:HH:mm:ss dd/MM/yyyy} bởi {cauHinh.NguoiCapNhat} · "
                + $"Chu kỳ Dashboard hiện tại {cauHinh.ThuThap.ChuKyDashboardGiay}s · Chỉ Admin được lưu thay đổi."
            : $"Chế độ chỉ đọc · Operator không được lưu hoặc khôi phục cấu hình. "
                + $"Cập nhật lần cuối {cauHinh.CapNhatLuc:HH:mm:ss dd/MM/yyyy} bởi {cauHinh.NguoiCapNhat}.";

        _dangTai = false;
    }

    internal void CapNhatMayChu(ThongTinMayChu mayChu)
    {
        bool choApDung = mayChu.DangChay && _daLuu is not null &&
            (mayChu.DiaChiIp != _daLuu.DiaChiIp || mayChu.Cong != _daLuu.Cong ||
             mayChu.CongManHinh != _daLuu.CongManHinh);
        _lblDichVu.Text = choApDung
            ? $"● Chưa áp dụng. IP {mayChu.DiaChiIp}, cổng dữ liệu {mayChu.Cong}, màn hình {mayChu.CongManHinh}."
            : mayChu.DangChay ? "● Đang chạy" : "● Đã dừng";
        _lblDichVu.ForeColor = choApDung ? UiTheme.Cam : mayChu.DangChay ? UiTheme.XanhLa : UiTheme.Do;
    }

    private void LuuNhom(string ma)
    {
        if (!_coQuyen || _dangTai)
        {
            return;
        }

        CauHinhHeThong hienTai = KhoDichVu.CauHinh.HienTai;
        CauHinhHeThong moi = ma switch
        {
            DichVuCauHinh.NhomMayChu => hienTai with
            {
                MayChu = hienTai.MayChu with
                {
                    DiaChiIp = _oIp.Text,
                    Cong = (int)_oCong.Value,
                    // Client suy cổng màn hình từ cổng dữ liệu khi nhập cổng mới.
                    CongManHinh = _oCong.Value == hienTai.MayChu.Cong
                        ? hienTai.MayChu.CongManHinh : (int)_oCong.Value + 1
                }
            },
            DichVuCauHinh.NhomThuThap => hienTai with
            {
                ThuThap = new CauHinhThuThap(
                    (int)_oChuKyGui.Value,
                    (int)_oChuKyDashboard.Value,
                    _chkCpu.Checked,
                    _chkRam.Checked,
                    _chkDisk.Checked,
                    _chkMang.Checked,
                    (int)_oSoNgayLuu.Value)
            },
            DichVuCauHinh.NhomCanhBao => hienTai with
            {
                CanhBao = new CauHinhCanhBao(
                    (double)_oNguongCpu.Value,
                    (double)_oNguongRam.Value,
                    (double)_oNguongDisk.Value,
                    (int)_oPhutOffline.Value)
            },
            DichVuCauHinh.NhomBaoMat => hienTai with
            {
                BaoMat = new CauHinhBaoMat(
                    _chkXacThuc.Checked,
                    _chkPhanQuyen.Checked,
                    _chkNhatKyTruyCap.Checked,
                    (int)_oSoLanSai.Value,
                    (int)_oPhutKhoa.Value)
            },
            DichVuCauHinh.NhomQuyenRiengTu => hienTai with
            {
                QuyenRiengTu = new CauHinhQuyenRiengTu(
                    (int)_oNgayTaiNguyen.Value,
                    (int)_oNgayNhatKy.Value,
                    (int)_oNgayNhapLieu.Value,
                    (int)_oNgayPhienManHinh.Value,
                    _chkThongBaoThuHoi.Checked,
                    _cboKenhThongBao.SelectedItem?.ToString() ?? string.Empty)
            },
            _ => hienTai
        };

        KetQuaThaoTac ketQua = KhoDichVu.CauHinh.Luu(moi, _phien.TenDangNhap, _phien.VaiTro);
        TaiLai();
        HienKetQua(ma, ketQua);
    }

    private void KhoiPhucNhom(string ma)
    {
        if (!_coQuyen || _dangTai)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.CauHinh.KhoiPhucMacDinh(ma, _phien.TenDangNhap, _phien.VaiTro);
        TaiLai();
        HienKetQua(ma, ketQua);
    }

    private void HienKetQua(string ma, KetQuaThaoTac ketQua)
    {
        if (!_ketQua.TryGetValue(ma, out Label? nhan))
        {
            return;
        }

        nhan.Text = ketQua.ThongDiep;
        nhan.ForeColor = ketQua.ThanhCong ? UiTheme.XanhLa : UiTheme.Do;
    }
}
