using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Giám sát màn hình: danh sách thiết bị Online, frame màn hình giả lập (đơn hoặc lưới),
/// thông tin phiên và các thao tác mở/kết thúc phiên. Chỉ quan sát, không điều khiển từ xa.
/// </summary>
public partial class UcGiamSatManHinh : UcTrangCoBan
{
    private readonly PhienNguoiDung _phien;
    private readonly ComboBox _cboCheDo = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Button _btnMoPhien = UiTheme.TaoNutChinh("Mở phiên xem");
    private readonly Button _btnKetThuc = UiTheme.TaoNutPhu("Kết thúc phiên");
    private readonly Label _lblDem = new();
    private readonly Label _lblKetQua = new();
    private readonly Dictionary<string, Label> _giaTri = new(StringComparer.Ordinal);
    private IReadOnlyList<ThietBiChiTiet> _thietBi = Array.Empty<ThietBiChiTiet>();
    private IReadOnlyList<PhienXemManHinh> _cacPhien = Array.Empty<PhienXemManHinh>();
    private PhienXemManHinh? _phienDangChon;
    private string _maThietBiDangChon = string.Empty;

    public UcGiamSatManHinh(PhienNguoiDung phien)
        : base(
            "Giám sát màn hình",
            "Xem màn hình máy trạm theo phiên; chỉ quan sát và ghi nhận nhật ký, không điều khiển máy tính từ xa.")
    {
        _phien = phien;

        InitializeComponent();
        TaoDieuKhien();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // Kích thước tuyệt đối trong Designer không tự scale khi UC dựng lúc chạy.
        layoutGoc.ColumnStyles[0].Width = LogicalToDeviceUnits(330);
        layoutNoiDung.RowStyles[1].Height = LogicalToDeviceUnits(200);
        layoutThongTin.ColumnStyles[0].Width = LogicalToDeviceUnits(150);
        TaiLai();
    }

    private void TaoDieuKhien()
    {
        thanhCongCu.Padding = new Padding(0, 0, 0, 4);

        thanhCongCu.Controls.Add(TaoNhan("Chế độ xem"));
        _cboCheDo.Items.AddRange(new object[] { "Màn hình đơn", "Lưới nhiều thiết bị" });
        _cboCheDo.SelectedIndex = 0;
        _cboCheDo.Width = LogicalToDeviceUnits(168);
        _cboCheDo.Height = LogicalToDeviceUnits(34);
        _cboCheDo.Margin = new Padding(0, 3, 12, 4);
        _cboCheDo.SelectedIndexChanged += (_, _) => HienThiManHinh();
        thanhCongCu.Controls.Add(_cboCheDo);

        ChuanHoaNut(_btnMoPhien, 140);
        _btnMoPhien.Click += BtnMoPhien_Click;
        thanhCongCu.Controls.Add(_btnMoPhien);

        ChuanHoaNut(_btnKetThuc, 150);
        _btnKetThuc.Click += BtnKetThuc_Click;
        thanhCongCu.Controls.Add(_btnKetThuc);

        ChuanHoaNut(_btnLamMoi, 90);
        _btnLamMoi.Click += (_, _) => TaiLai();
        thanhCongCu.Controls.Add(_btnLamMoi);

        _lblDem.Font = UiTheme.ChuThuong9;
        _lblDem.ForeColor = UiTheme.ChuPhu;
        _lblDem.AutoSize = true;
        _lblDem.Margin = new Padding(8, 12, 12, 4);
        thanhCongCu.Controls.Add(_lblDem);

        thanhCongCu.SetFlowBreak(_lblDem, true);
        _lblKetQua.Font = UiTheme.ChuThuong85;
        _lblKetQua.ForeColor = UiTheme.ChuMo;
        _lblKetQua.AutoSize = true;
        _lblKetQua.Margin = new Padding(0, 0, 12, 0);
        _lblKetQua.Text = "Chế độ quan sát: không có chức năng diệt tiến trình hay điều khiển máy tính từ xa.";
        thanhCongCu.Controls.Add(_lblKetQua);

        UiTheme.DinhDangBang(bangThietBi);
        bangThietBi.Columns.Add("Ten", "Tên thiết bị");
        bangThietBi.Columns.Add("NguoiDung", "Người dùng đang sử dụng");
        bangThietBi.Columns.Add("TrangThai", "Trạng thái kết nối");
        bangThietBi.Columns["Ten"]!.FillWeight = 130;
        bangThietBi.Columns["NguoiDung"]!.FillWeight = 115;
        bangThietBi.Columns["TrangThai"]!.FillWeight = 80;
        bangThietBi.CellFormatting += BangThietBi_CellFormatting;
        bangThietBi.SelectionChanged += BangThietBi_SelectionChanged;

        string[] nhan =
        {
            "Tên thiết bị", "Tên người dùng", "Độ phân giải màn hình",
            "Thời gian bắt đầu phiên", "Trạng thái chia sẻ", "Thời gian kết thúc phiên"
        };

        for (int i = 0; i < nhan.Length; i++)
        {
            var tieuDe = new Label
            {
                Text = nhan[i],
                Font = UiTheme.ChuDam85,
                ForeColor = UiTheme.ChuPhu,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 1, 6, 1)
            };
            var giaTri = new Label
            {
                Text = "—",
                Font = UiTheme.ChuThuong9,
                ForeColor = UiTheme.ChuChinh,
                AutoSize = false,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 1, 0, 1)
            };
            _giaTri[nhan[i]] = giaTri;
            layoutThongTin.Controls.Add(tieuDe, 0, i);
            layoutThongTin.Controls.Add(giaTri, 1, i);
        }
    }

    private void ChuanHoaNut(Button nut, int chieuRong)
    {
        nut.Dock = DockStyle.None;
        nut.Width = LogicalToDeviceUnits(chieuRong);
        nut.Height = LogicalToDeviceUnits(40);
        nut.Margin = new Padding(0, 2, 10, 4);
    }

    private static Label TaoNhan(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuDam85,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = true,
        Margin = new Padding(6, 12, 4, 4)
    };

    private void TaiLai()
    {
        _thietBi = KhoDichVu.GiamSat.LayChiTietThietBi();
        _cacPhien = KhoDichVu.GiamSat.LayPhienXemManHinh();

        _phienDangChon ??= _cacPhien.FirstOrDefault(p => p.TrangThai == TrangThaiPhienManHinh.DangChiaSe);
        if (_phienDangChon is not null && _maThietBiDangChon.Length == 0)
        {
            _maThietBiDangChon = _phienDangChon.MaThietBi;
        }

        string maGiuc = _maThietBiDangChon;
        bangThietBi.SuspendLayout();
        bangThietBi.Rows.Clear();
        foreach (ThietBiChiTiet thietBi in _thietBi)
        {
            int chiSo = bangThietBi.Rows.Add(thietBi.TenHienThi, thietBi.NguoiDungWindows, Services.MoTa.TenTrangThai(thietBi.TrangThai));
            bangThietBi.Rows[chiSo].Tag = thietBi;
            bangThietBi.Rows[chiSo].Height = Math.Max(LogicalToDeviceUnits(28), bangThietBi.Font.Height + LogicalToDeviceUnits(8));
            if (thietBi.Ma == maGiuc)
            {
                bangThietBi.Rows[chiSo].Selected = true;
            }
        }
        bangThietBi.ResumeLayout();
        bangThietBi.ClearSelection();
        if (maGiuc.Length > 0)
        {
            DataGridViewRow? dong = bangThietBi.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.Tag is ThietBiChiTiet t && t.Ma == maGiuc);
            if (dong is not null)
            {
                dong.Selected = true;
            }
        }

        int online = _thietBi.Count(t => t.TrangThai == TrangThaiThietBi.Online);
        int dangChiaSe = _cacPhien.Count(p => p.TrangThai == TrangThaiPhienManHinh.DangChiaSe);
        _lblDem.Text = $"{_thietBi.Count} thiết bị · {online} Online · {dangChiaSe} phiên đang chia sẻ · cập nhật {DateTime.Now:HH:mm:ss}";

        if (_phienDangChon is not null)
        {
            _phienDangChon = _cacPhien.FirstOrDefault(p => p.Ma == _phienDangChon.Ma) ?? _phienDangChon;
        }

        CapNhatThongTin();
        HienThiManHinh();
    }

    private void BangThietBi_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is not string giaTri || e.CellStyle is null)
        {
            return;
        }

        Color mau = UiTheme.MauTheoTrangThai(giaTri);
        if (mau == UiTheme.ChuChinh)
        {
            return;
        }

        e.CellStyle.ForeColor = mau;
        e.CellStyle.SelectionForeColor = mau;
        e.CellStyle.Font = UiTheme.ChuDam9;
    }

    private void BangThietBi_SelectionChanged(object? sender, EventArgs e)
    {
        if (bangThietBi.CurrentRow?.Tag is not ThietBiChiTiet thietBi)
        {
            return;
        }

        _maThietBiDangChon = thietBi.Ma;
        PhienXemManHinh? phienCuaMay = _cacPhien.FirstOrDefault(
            p => p.MaThietBi == thietBi.Ma && p.TrangThai == TrangThaiPhienManHinh.DangChiaSe);
        if (phienCuaMay is not null || _phienDangChon is null)
        {
            _phienDangChon = phienCuaMay;
        }

        CapNhatThongTin();
        HienThiManHinh();
    }

    private void CapNhatThongTin()
    {
        PhienXemManHinh? phien = _phienDangChon;
        _giaTri["Tên thiết bị"].Text = phien?.TenThietBi ?? "—";
        _giaTri["Tên người dùng"].Text = phien?.TenNguoiDung ?? "—";
        _giaTri["Độ phân giải màn hình"].Text = phien?.DoPhanGiai ?? "—";
        _giaTri["Thời gian bắt đầu phiên"].Text = phien?.ThoiDiemBatDau.ToString("HH:mm:ss dd/MM") ?? "—";
        _giaTri["Trạng thái chia sẻ"].Text = phien is null
            ? "Chưa có phiên"
            : Services.MoTa.TenTrangThaiPhien(phien.TrangThai);
        _giaTri["Thời gian kết thúc phiên"].Text = phien?.ThoiDiemKetThuc?.ToString("HH:mm:ss dd/MM") ?? "—";
        _giaTri["Trạng thái chia sẻ"].ForeColor = phien?.TrangThai == TrangThaiPhienManHinh.DangChiaSe
            ? UiTheme.XanhLa
            : UiTheme.ChuMo;

        ThietBiChiTiet? thietBi = _thietBi.FirstOrDefault(t => t.Ma == _maThietBiDangChon);
        bool coTheMo = thietBi?.TrangThai == TrangThaiThietBi.Online
            && !_cacPhien.Any(p => p.MaThietBi == _maThietBiDangChon && p.TrangThai == TrangThaiPhienManHinh.DangChiaSe);

        _btnMoPhien.Enabled = coTheMo;
        _btnKetThuc.Enabled = phien?.TrangThai == TrangThaiPhienManHinh.DangChiaSe;
    }

    private void HienThiManHinh()
    {
        foreach (Control con in panelManHinh.Controls.Cast<Control>().ToList())
        {
            con.Dispose();
        }

        panelManHinh.Controls.Clear();

        if (_cboCheDo.SelectedIndex == 0)
        {
            if (_phienDangChon is null)
            {
                panelManHinh.Controls.Add(TaoThongBao("Chưa có phiên xem màn hình được chọn."));
                return;
            }

            var khung = new ManHinhGiaLap { Dock = DockStyle.Fill };
            khung.GanFrame(
                _phienDangChon.Ma,
                _phienDangChon.TenThietBi,
                _phienDangChon.TenNguoiDung,
                _phienDangChon.DoPhanGiai,
                _phienDangChon.TrangThai == TrangThaiPhienManHinh.DangChiaSe);
            panelManHinh.Controls.Add(khung);
            return;
        }

        List<PhienXemManHinh> dangChiaSe = _cacPhien
            .Where(p => p.TrangThai == TrangThaiPhienManHinh.DangChiaSe)
            .ToList();

        if (dangChiaSe.Count == 0)
        {
            panelManHinh.Controls.Add(TaoThongBao("Không có phiên đang chia sẻ để hiển thị dạng lưới."));
            return;
        }

        int soCot = (int)Math.Ceiling(Math.Sqrt(dangChiaSe.Count));
        int soHang = (int)Math.Ceiling(dangChiaSe.Count / (double)soCot);
        var luoi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = soCot,
            RowCount = soHang,
            BackColor = UiTheme.NenPhu,
            Margin = new Padding(0)
        };

        for (int i = 0; i < soCot; i++)
        {
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / soCot));
        }

        for (int i = 0; i < soHang; i++)
        {
            luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / soHang));
        }

        for (int i = 0; i < dangChiaSe.Count; i++)
        {
            PhienXemManHinh phien = dangChiaSe[i];
            var khung = new ManHinhGiaLap
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(LogicalToDeviceUnits(5))
            };
            khung.GanFrame(phien.Ma, phien.TenThietBi, phien.TenNguoiDung, phien.DoPhanGiai, true);
            khung.Click += (_, _) =>
            {
                _phienDangChon = phien;
                _maThietBiDangChon = phien.MaThietBi;
                CapNhatThongTin();
            };
            luoi.Controls.Add(khung, i % soCot, i / soCot);
        }

        panelManHinh.Controls.Add(luoi);
    }

    private static Label TaoThongBao(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuThuong9,
        ForeColor = UiTheme.ChuMo,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        BackColor = UiTheme.NenPhu
    };

    private void BtnMoPhien_Click(object? sender, EventArgs e)
    {
        ThietBiChiTiet? thietBi = _thietBi.FirstOrDefault(t => t.Ma == _maThietBiDangChon);
        if (thietBi is null)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.MoPhienXemManHinh(thietBi.Ma, _phien.TenDangNhap);
        if (ketQua.ThanhCong)
        {
            _phienDangChon = KhoDichVu.GiamSat.LayPhienXemManHinh()
                .FirstOrDefault(p => p.MaThietBi == thietBi.Ma && p.TrangThai == TrangThaiPhienManHinh.DangChiaSe);
            GhiNhatKy(
                "Mở phiên màn hình",
                $"{ketQua.ThongDiep} Thiết bị {thietBi.Ma} · tài khoản {_phien.TenDangNhap} · bắt đầu {DateTime.Now:HH:mm:ss dd/MM}",
                MucNhatKy.ThongTin);
        }

        HienThiKetQua(ketQua);
        TaiLai();
    }

    private void BtnKetThuc_Click(object? sender, EventArgs e)
    {
        if (_phienDangChon is null)
        {
            return;
        }

        PhienXemManHinh phien = _phienDangChon;
        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.KetThucPhienXemManHinh(phien.Ma, _phien.TenDangNhap);
        if (ketQua.ThanhCong)
        {
            GhiNhatKy(
                "Kết thúc phiên màn hình",
                $"{ketQua.ThongDiep} Thiết bị {phien.MaThietBi} · tài khoản {phien.TenNguoiDung} · "
                    + $"{phien.ThoiDiemBatDau:HH:mm:ss dd/MM} → {DateTime.Now:HH:mm:ss dd/MM} · người thao tác {_phien.TenDangNhap}",
                MucNhatKy.ThongTin);
        }

        HienThiKetQua(ketQua);
        TaiLai();
    }

    private void HienThiKetQua(KetQuaThaoTac ketQua)
    {
        _lblKetQua.Text = ketQua.ThongDiep;
        _lblKetQua.ForeColor = ketQua.ThanhCong ? UiTheme.XanhLa : UiTheme.Do;
    }

    private void GhiNhatKy(string nguon, string noiDung, MucNhatKy muc) =>
        KhoDichVu.NhatKy.Ghi(nguon, noiDung, _phien.TenDangNhap, muc, _phien.VaiTro);
}
