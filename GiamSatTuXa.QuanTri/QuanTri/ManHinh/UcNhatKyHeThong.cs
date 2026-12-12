using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Nhật ký hệ thống: lọc theo thời gian, nhóm sự kiện và tài khoản.
/// Nhóm "Thao tác quản trị viên" luôn được ghi nhận và không có thao tác nào tắt được.
/// </summary>
public partial class UcNhatKyHeThong : UcTrangCoBan, ITimKiemNhanh
{
    private static readonly NhomNhatKy?[] NhomTheoCombo =
    {
        null,
        NhomNhatKy.DangNhapDangXuat,
        NhomNhatKy.KetNoiClient,
        NhomNhatKy.GhepNoiThietBi,
        NhomNhatKy.ThayDoiCauHinh,
        NhomNhatKy.ThaoTacQuanTri,
        NhomNhatKy.CanhBaoServer,
        NhomNhatKy.PhienChiaSeManHinh,
        NhomNhatKy.ThongKeNhapLieu
    };

    private readonly PhienNguoiDung _phien;
    private readonly OTextBox _oTimKiem = new() { GoiY = "Tìm tài khoản, thiết bị, nội dung..." };
    private readonly ComboBox _cboNhom = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboTaiKhoan = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboKhoang = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtpTu = new();
    private readonly DateTimePicker _dtpDen = new();
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly List<(NhomNhatKy? Nhom, Button Nut)> _chip = new();
    private IReadOnlyList<BanGhiNhatKy> _dangHienThi = Array.Empty<BanGhiNhatKy>();
    private bool _dangTai;

    public UcNhatKyHeThong()
        : this(new PhienNguoiDung
        {
            TenDangNhap = "admin",
            TenHienThi = "Quản trị viên",
            VaiTro = VaiTro.Admin
        })
    {
    }

    public UcNhatKyHeThong(PhienNguoiDung phien)
        : base(
            "Nhật ký hệ thống",
            "Đăng nhập, kết nối Client, ghép nối, thay đổi cấu hình, thao tác quản trị, cảnh báo và phiên chia sẻ màn hình.")
    {
        _phien = phien;

        InitializeComponent();
        TaoDieuKhien();
        TaoCotBang();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        layoutGoc.RowStyles[0].Height = LogicalToDeviceUnits(62);
        lblThongBao.Text = "Nhóm \"Thao tác quản trị viên\" luôn được ghi nhận và không thể tắt, kể cả bởi Admin. "
            + "Nhật ký chỉ hiển thị ai xem và khi nào, không có nội dung ký tự. "
            + $"Đang xem: {_phien.TenDangNhap} ({GiamSatTuXa.QuanTri.Services.MoTa.TenVaiTro(_phien.VaiTro)}).";
        CapNhatDanhSachTaiKhoan();
        TaiLai();
    }

    public void TimKiem(string tuKhoa)
    {
        _oTimKiem.GiaTri = tuKhoa;
        TaiLai();
    }

    private void TaoDieuKhien()
    {
        TaoChip();
        TaoThanhLoc();

        _cboNhom.SelectedIndex = 0;
        _cboKhoang.SelectedIndex = 2;

        _cboNhom.SelectedIndexChanged += CboNhom_SelectedIndexChanged;
        _cboTaiKhoan.SelectedIndexChanged += (_, _) =>
        {
            if (!_dangTai)
            {
                TaiLai();
            }
        };
        _cboKhoang.SelectedIndexChanged += CboKhoang_SelectedIndexChanged;
        _dtpTu.ValueChanged += (_, _) =>
        {
            if (!_dangTai && _cboKhoang.SelectedIndex == 4)
            {
                TaiLai();
            }
        };
        _dtpDen.ValueChanged += (_, _) =>
        {
            if (!_dangTai && _cboKhoang.SelectedIndex == 4)
            {
                TaiLai();
            }
        };
        _btnLamMoi.Click += (_, _) =>
        {
            CapNhatDanhSachTaiKhoan();
            TaiLai();
        };

        CapNhatChipTheoCombo();
        DatKhoangTheoCombo();
    }

    private void TaoChip()
    {
        var luaChon = new (NhomNhatKy? Nhom, string Chu)[]
        {
            (null, "Tất cả"),
            (NhomNhatKy.DangNhapDangXuat, "Đăng nhập / đăng xuất"),
            (NhomNhatKy.KetNoiClient, "Kết nối Client"),
            (NhomNhatKy.GhepNoiThietBi, "Ghép nối thiết bị"),
            (NhomNhatKy.ThayDoiCauHinh, "Thay đổi cấu hình"),
            (NhomNhatKy.ThaoTacQuanTri, "Thao tác quản trị"),
            (NhomNhatKy.CanhBaoServer, "Cảnh báo Server"),
            (NhomNhatKy.PhienChiaSeManHinh, "Chia sẻ màn hình"),
            (NhomNhatKy.ThongKeNhapLieu, "Hoạt động nhập liệu")
        };

        foreach ((NhomNhatKy? nhom, string chu) in luaChon)
        {
            Button nut = UiTheme.TaoNutPhu(chu);
            nut.AutoSize = true;
            nut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            nut.Dock = DockStyle.None;
            nut.Height = LogicalToDeviceUnits(34);
            nut.Padding = new Padding(LogicalToDeviceUnits(12), 0, LogicalToDeviceUnits(12), 0);
            nut.Margin = new Padding(0, 0, LogicalToDeviceUnits(8), LogicalToDeviceUnits(6));
            nut.Click += (_, _) => ChonChip(nhom);
            flowNhom.Controls.Add(nut);
            _chip.Add((nhom, nut));
        }
    }

    private void TaoThanhLoc()
    {
        _oTimKiem.Height = LogicalToDeviceUnits(40);
        _oTimKiem.Width = LogicalToDeviceUnits(240);
        _oTimKiem.Margin = new Padding(0, 2, LogicalToDeviceUnits(10), LogicalToDeviceUnits(8));
        _oTimKiem.SuKienThayDoi += (_, _) =>
        {
            if (!_dangTai)
            {
                TaiLai();
            }
        };

        _cboNhom.Items.AddRange(new object[]
        {
            "Tất cả sự kiện",
            GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(NhomNhatKy.DangNhapDangXuat),
            GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(NhomNhatKy.KetNoiClient),
            GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(NhomNhatKy.GhepNoiThietBi),
            GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(NhomNhatKy.ThayDoiCauHinh),
            GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(NhomNhatKy.ThaoTacQuanTri),
            GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(NhomNhatKy.CanhBaoServer),
            GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(NhomNhatKy.PhienChiaSeManHinh),
            GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(NhomNhatKy.ThongKeNhapLieu)
        });
        ChuanHoaCombo(_cboNhom, 220);

        _cboTaiKhoan.Items.Add("Tất cả tài khoản");
        _cboTaiKhoan.SelectedIndex = 0;
        ChuanHoaCombo(_cboTaiKhoan, 180);

        _cboKhoang.Items.AddRange(new object[]
        {
            "Hôm nay",
            "7 ngày qua",
            "30 ngày qua",
            "Toàn bộ",
            "Tùy chọn"
        });
        ChuanHoaCombo(_cboKhoang, 140);

        ChuanHoaNgay(_dtpTu);
        ChuanHoaNgay(_dtpDen);
        _dtpTu.Value = DateTime.Today.AddDays(-29);
        _dtpDen.Value = DateTime.Today;
        _dtpTu.Enabled = false;
        _dtpDen.Enabled = false;

        _btnLamMoi.AutoSize = false;
        _btnLamMoi.Dock = DockStyle.None;
        _btnLamMoi.Width = LogicalToDeviceUnits(90);
        _btnLamMoi.Height = LogicalToDeviceUnits(40);
        _btnLamMoi.Margin = new Padding(0, 2, LogicalToDeviceUnits(8), LogicalToDeviceUnits(8));

        flowLoc.Controls.Add(_oTimKiem);
        flowLoc.Controls.Add(TaoNhan("Nhóm sự kiện"));
        flowLoc.Controls.Add(_cboNhom);
        flowLoc.Controls.Add(TaoNhan("Tài khoản"));
        flowLoc.Controls.Add(_cboTaiKhoan);
        flowLoc.Controls.Add(TaoNhan("Từ ngày"));
        flowLoc.Controls.Add(_dtpTu);
        flowLoc.Controls.Add(TaoNhan("Đến ngày"));
        flowLoc.Controls.Add(_dtpDen);
        flowLoc.Controls.Add(_cboKhoang);
        flowLoc.Controls.Add(_btnLamMoi);
    }

    private void ChuanHoaCombo(ComboBox combo, int chieuRong)
    {
        combo.Width = LogicalToDeviceUnits(chieuRong);
        combo.Height = LogicalToDeviceUnits(32);
        combo.Font = UiTheme.ChuThuong9;
        combo.Margin = new Padding(0, 4, LogicalToDeviceUnits(10), LogicalToDeviceUnits(8));
    }

    private void ChuanHoaNgay(DateTimePicker chonNgay)
    {
        chonNgay.Format = DateTimePickerFormat.Custom;
        chonNgay.CustomFormat = "dd/MM/yyyy";
        chonNgay.Font = UiTheme.ChuThuong9;
        chonNgay.Width = LogicalToDeviceUnits(130);
        chonNgay.Height = LogicalToDeviceUnits(32);
        chonNgay.Margin = new Padding(0, 4, LogicalToDeviceUnits(10), LogicalToDeviceUnits(8));
    }

    private Label TaoNhan(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuDam85,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = true,
        Margin = new Padding(LogicalToDeviceUnits(6), LogicalToDeviceUnits(12), LogicalToDeviceUnits(4), 0)
    };

    private void TaoCotBang()
    {
        UiTheme.DinhDangBang(bangNhatKy);

        bangNhatKy.Columns.Add("ThoiGian", "Thời gian");
        bangNhatKy.Columns.Add("TaiKhoan", "Tài khoản thực hiện");
        bangNhatKy.Columns.Add("VaiTro", "Vai trò");
        bangNhatKy.Columns.Add("ThietBi", "Thiết bị liên quan");
        bangNhatKy.Columns.Add("LoaiSuKien", "Loại sự kiện");
        bangNhatKy.Columns.Add("KetQua", "Kết quả");
        bangNhatKy.Columns.Add("NoiDung", "Nội dung mô tả");

        int[] trongSo = { 180, 130, 140, 95, 150, 100, 230 };
        for (int i = 0; i < trongSo.Length; i++)
        {
            bangNhatKy.Columns[i].FillWeight = trongSo[i];
        }

        bangNhatKy.CellFormatting += Bang_CellFormatting;
        bangNhatKy.CellDoubleClick += Bang_CellDoubleClick;
    }

    private void ChonChip(NhomNhatKy? nhom)
    {
        _dangTai = true;
        _cboNhom.SelectedIndex = ChiSoCuaNhom(nhom);
        _dangTai = false;

        CapNhatChipTheoCombo();
        TaiLai();
    }

    private void CboNhom_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_dangTai)
        {
            return;
        }

        CapNhatChipTheoCombo();
        TaiLai();
    }

    private void CboKhoang_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_dangTai)
        {
            return;
        }

        bool tuyChon = _cboKhoang.SelectedIndex == 4;
        _dtpTu.Enabled = tuyChon;
        _dtpDen.Enabled = tuyChon;

        if (!tuyChon)
        {
            DatKhoangTheoCombo();
        }

        TaiLai();
    }

    private void DatKhoangTheoCombo()
    {
        switch (_cboKhoang.SelectedIndex)
        {
            case 0:
                _dtpTu.Value = DateTime.Today;
                _dtpDen.Value = DateTime.Today;
                break;

            case 1:
                _dtpTu.Value = DateTime.Today.AddDays(-6);
                _dtpDen.Value = DateTime.Today;
                break;

            case 2:
                _dtpTu.Value = DateTime.Today.AddDays(-29);
                _dtpDen.Value = DateTime.Today;
                break;

            default:
                return;
        }
    }

    private void CapNhatChipTheoCombo()
    {
        int chiSo = Math.Clamp(_cboNhom.SelectedIndex, 0, NhomTheoCombo.Length - 1);

        foreach ((NhomNhatKy? nhom, Button nut) in _chip)
        {
            bool chon = ChiSoCuaNhom(nhom) == chiSo;
            nut.BackColor = chon ? UiTheme.XanhDam : UiTheme.NenChinh;
            nut.ForeColor = chon ? Color.White : UiTheme.XanhDam;
            nut.FlatAppearance.BorderColor = chon ? UiTheme.XanhDam : UiTheme.Vien;
            nut.FlatAppearance.MouseOverBackColor = chon ? UiTheme.Xanh : UiTheme.XanhNhat;
        }
    }

    private static int ChiSoCuaNhom(NhomNhatKy? nhom)
    {
        for (int i = 0; i < NhomTheoCombo.Length; i++)
        {
            if (NhomTheoCombo[i] == nhom)
            {
                return i;
            }
        }

        return 0;
    }

    private void CapNhatDanhSachTaiKhoan()
    {
        string? dangChon = _cboTaiKhoan.SelectedItem?.ToString();

        _dangTai = true;
        _cboTaiKhoan.Items.Clear();
        _cboTaiKhoan.Items.Add("Tất cả tài khoản");

        foreach (string taiKhoan in KhoDichVu.NhatKy.LayTatCa()
                     .Select(b => b.NguoiThucHien)
                     .Where(t => !string.IsNullOrWhiteSpace(t))
                     .Distinct(StringComparer.CurrentCultureIgnoreCase)
                     .OrderBy(t => t, StringComparer.CurrentCultureIgnoreCase))
        {
            _cboTaiKhoan.Items.Add(taiKhoan);
        }

        int chiSo = dangChon is null ? 0 : _cboTaiKhoan.Items.IndexOf(dangChon);
        _cboTaiKhoan.SelectedIndex = chiSo < 0 ? 0 : chiSo;
        _dangTai = false;
    }

    private void TaiLai()
    {
        if (_dangTai)
        {
            return;
        }

        (DateTime tu, DateTime den) = LayKhoang();
        NhomNhatKy? nhom = NhomTheoCombo[Math.Clamp(_cboNhom.SelectedIndex, 0, NhomTheoCombo.Length - 1)];
        string? taiKhoan = _cboTaiKhoan.SelectedIndex <= 0
            ? null
            : _cboTaiKhoan.SelectedItem?.ToString();

        _dangHienThi = KhoDichVu.NhatKy.LayTheoLoc(
            tu,
            den,
            nhom,
            taiKhoan,
            _oTimKiem.GiaTri);

        DungBang(_dangHienThi);

        string moTaNhom = nhom is null ? "tất cả nhóm sự kiện" : GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(nhom.Value);
        lblDem.Text = $"{_dangHienThi.Count} bản ghi · {moTaNhom} · "
            + $"cập nhật {DateTime.Now:HH:mm:ss dd/MM/yyyy}";
    }

    private (DateTime Tu, DateTime Den) LayKhoang()
    {
        switch (_cboKhoang.SelectedIndex)
        {
            case 0:
                return (DateTime.Today, DateTime.Today.AddDays(1).AddTicks(-1));

            case 1:
                return (DateTime.Today.AddDays(-6), DateTime.Today.AddDays(1).AddTicks(-1));

            case 2:
                return (DateTime.Today.AddDays(-29), DateTime.Today.AddDays(1).AddTicks(-1));

            case 3:
                return (DateTime.MinValue, DateTime.MaxValue);

            default:
            {
                DateTime tu = _dtpTu.Value.Date;
                DateTime den = _dtpDen.Value.Date.AddDays(1).AddTicks(-1);
                return tu <= den ? (tu, den) : (den.Date, tu.Date.AddDays(1).AddTicks(-1));
            }
        }
    }

    private void DungBang(IReadOnlyList<BanGhiNhatKy> danhSach)
    {
        _dangTai = true;
        int caoDong = Math.Max(LogicalToDeviceUnits(30), bangNhatKy.Font.Height + LogicalToDeviceUnits(10));

        bangNhatKy.SuspendLayout();
        bangNhatKy.Rows.Clear();

        foreach (BanGhiNhatKy banGhi in danhSach)
        {
            int chiSo = bangNhatKy.Rows.Add(
                banGhi.ThoiGian.ToString("HH:mm:ss dd/MM/yyyy"),
                banGhi.NguoiThucHien,
                banGhi.VaiTro is null ? "—" : GiamSatTuXa.QuanTri.Services.MoTa.TenVaiTro(banGhi.VaiTro.Value),
                banGhi.ThietBiLienQuan,
                GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(banGhi.Nhom),
                banGhi.KetQua,
                banGhi.NoiDung);

            bangNhatKy.Rows[chiSo].Tag = banGhi;
            bangNhatKy.Rows[chiSo].Height = caoDong;
        }

        bangNhatKy.ResumeLayout();
        bangNhatKy.ClearSelection();
        _dangTai = false;
    }

    private void Bang_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is not string giaTri || e.CellStyle is null)
        {
            return;
        }

        if (e.ColumnIndex == 5)
        {
            Color mau = UiTheme.MauTheoTrangThai(giaTri);
            if (string.Equals(giaTri, "Thành công", StringComparison.CurrentCultureIgnoreCase))
            {
                mau = UiTheme.XanhLa;
            }
            else if (string.Equals(giaTri, "Thất bại", StringComparison.CurrentCultureIgnoreCase))
            {
                mau = UiTheme.Do;
            }

            e.CellStyle.ForeColor = mau;
            e.CellStyle.SelectionForeColor = mau;
            e.CellStyle.Font = UiTheme.ChuDam85;
            return;
        }

        if (e.ColumnIndex == 2)
        {
            e.CellStyle.ForeColor = giaTri == GiamSatTuXa.QuanTri.Services.MoTa.TenVaiTro(VaiTro.Admin) ? UiTheme.XanhDam : UiTheme.ChuPhu;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            return;
        }

        if (e.ColumnIndex == 0)
        {
            e.CellStyle.ForeColor = UiTheme.ChuPhu;
            e.CellStyle.SelectionForeColor = UiTheme.ChuPhu;
        }
    }

    private void Bang_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || bangNhatKy.Rows[e.RowIndex].Tag is not BanGhiNhatKy banGhi)
        {
            return;
        }

        MessageBox.Show(
            this,
            $"Thời gian: {banGhi.ThoiGian:HH:mm:ss dd/MM/yyyy}\n"
            + $"Tài khoản: {banGhi.NguoiThucHien} ({GiamSatTuXa.QuanTri.Services.MoTa.TenVaiTro(banGhi.VaiTro ?? VaiTro.Operator)})\n"
            + $"Thiết bị: {banGhi.ThietBiLienQuan}\n"
            + $"Loại sự kiện: {GiamSatTuXa.QuanTri.Services.MoTa.TenNhomNhatKy(banGhi.Nhom)}\n"
            + $"Kết quả: {banGhi.KetQua}\n\n{banGhi.NoiDung}",
            "Chi tiết nhật ký",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
