using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Giám sát màn hình: danh sách thiết bị Online, frame màn hình giả lập (đơn hoặc lưới),
/// thông tin phiên và các thao tác mở/kết thúc phiên. Chỉ quan sát, không điều khiển từ xa.
/// </summary>
public partial class UcGiamSatManHinh : UcTrangCoBan, ICapNhatTrucTiep
{
    private readonly PhienNguoiDung _phien;
    private readonly ComboBox _cboCheDo = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Button _btnMoPhien = UiTheme.TaoNutChinh("Mở phiên xem");
    private readonly Button _btnKetThuc = UiTheme.TaoNutPhu("Kết thúc phiên");
    private readonly Label _lblDem = new();
    private readonly Label _lblKetQua = new();
    private readonly Dictionary<string, Label> _giaTri = new(StringComparer.Ordinal);
    private readonly System.Windows.Forms.Timer _timerDongBo = new();
    private IReadOnlyList<ThietBiChiTiet> _thietBi = Array.Empty<ThietBiChiTiet>();
    private IReadOnlyList<PhienXemManHinh> _cacPhien = Array.Empty<PhienXemManHinh>();
    private PhienXemManHinh? _phienDangChon;
    private string _maThietBiDangChon = string.Empty;
    private string _chuKyDuLieu = string.Empty;
    private string _chuKyKhung = string.Empty;
    private DateTime _lanTaiTrucTiep = DateTime.MinValue;
    private bool _dangDungBang;

    public UcGiamSatManHinh(PhienNguoiDung phien)
        : base(
            "Giám sát màn hình",
            "Xem màn hình máy trạm theo phiên; chỉ quan sát và ghi nhận nhật ký, không điều khiển máy tính từ xa.")
    {
        _phien = phien;

        InitializeComponent();
        TaoDieuKhien();

        // Dự phòng cả sự kiện cuối bị gộp nhịp hoặc kênh đẩy tạm mất.
        _timerDongBo.Interval = 1000;
        _timerDongBo.Tick += (_, _) =>
        {
            if (Visible && !IsDisposed)
            {
                TaiLai();
            }
        };
        _timerDongBo.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timerDongBo.Stop();
            _timerDongBo.Dispose();
        }

        base.Dispose(disposing);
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

        string chuKy = TaoChuKyDuLieu();
        bool thayDoi = !string.Equals(chuKy, _chuKyDuLieu, StringComparison.Ordinal);
        _chuKyDuLieu = chuKy;

        if (thayDoi)
        {
            DungBangThietBi();
            CapNhatPhienDangChon();
            CapNhatThongTin();
            HienThiManHinh();
        }

        CapNhatDongDem();
    }

    /// <summary>
    /// Server báo vừa có dữ liệu mới hoặc thiết bị vừa chuyển Offline: làm mới danh sách
    /// và trạng thái phiên ngay, giới hạn 1 giây/lần để không dựng lại UI liên tục.
    /// </summary>
    public void KhiCoDuLieuMoi()
    {
        if (!Visible || IsDisposed)
        {
            return;
        }

        DateTime bayGio = DateTime.UtcNow;
        if (bayGio - _lanTaiTrucTiep < TimeSpan.FromSeconds(1))
        {
            return;
        }

        _lanTaiTrucTiep = bayGio;
        TaiLai();
    }

    private string TaoChuKyDuLieu()
    {
        string thietBi = string.Join(
            ";",
            _thietBi.OrderBy(t => t.Ma, StringComparer.Ordinal)
                .Select(t => $"{t.Ma}|{t.TenHienThi}|{t.TrangThai}|{t.NguoiDungWindows}"));
        string phien = string.Join(
            ";",
            _cacPhien.OrderBy(p => p.Ma, StringComparer.Ordinal)
                .Select(p => $"{p.Ma}|{p.MaThietBi}|{p.TrangThai}|{p.TenNguoiDung}|{p.DoPhanGiai}|{p.ThoiDiemKetThuc:O}"));
        return thietBi + "#" + phien;
    }

    /// <summary>Phiên chỉ thực sự xem được khi đang chia sẻ và thiết bị còn kết nối.</summary>
    private bool PhienDangHoatDong(PhienXemManHinh phien) =>
        phien.TrangThai == TrangThaiPhienManHinh.DangChiaSe
        && _thietBi.Any(t => t.Ma == phien.MaThietBi && t.TrangThai != TrangThaiThietBi.Offline);

    private void CapNhatPhienDangChon()
    {
        string? maPhienCu = _phienDangChon?.Ma;
        _phienDangChon = _cacPhien.FirstOrDefault(p =>
            p.MaThietBi == _maThietBiDangChon && PhienDangHoatDong(p));
        // Giữ thông báo kết thúc của máy đang chọn, không giữ người dùng máy Offline.
        _phienDangChon ??= _cacPhien.FirstOrDefault(p =>
            p.Ma == maPhienCu && p.MaThietBi == _maThietBiDangChon);
    }

    private void DungBangThietBi()
    {
        string maGiuc = _maThietBiDangChon;
        _dangDungBang = true;
        bangThietBi.SuspendLayout();
        try
        {
            bangThietBi.Rows.Clear();
            // Chỉ liệt kê máy đang kết nối để không giữ người dùng của phiên cũ.
            foreach (ThietBiChiTiet thietBi in _thietBi.Where(t => t.TrangThai != TrangThaiThietBi.Offline))
            {
                int chiSo = bangThietBi.Rows.Add(
                    thietBi.TenHienThi,
                    thietBi.NguoiDungWindows,
                    Services.MoTa.TenTrangThai(thietBi.TrangThai));
                bangThietBi.Rows[chiSo].Tag = thietBi;
                bangThietBi.Rows[chiSo].Height = Math.Max(
                    LogicalToDeviceUnits(28),
                    bangThietBi.Font.Height + LogicalToDeviceUnits(8));
            }
            bangThietBi.ClearSelection();

            if (bangThietBi.Rows.Count > 0)
            {
                DataGridViewRow? dong = maGiuc.Length > 0
                    ? bangThietBi.Rows
                        .Cast<DataGridViewRow>()
                        .FirstOrDefault(r => r.Tag is ThietBiChiTiet t && t.Ma == maGiuc)
                    : null;

                dong ??= bangThietBi.Rows[0];
                bangThietBi.CurrentCell = dong.Cells[0];
                dong.Selected = true;
                _maThietBiDangChon = ((ThietBiChiTiet)dong.Tag!).Ma;
            }
            else
            {
                _maThietBiDangChon = string.Empty;
            }
        }
        finally
        {
            bangThietBi.ResumeLayout();
            _dangDungBang = false;
        }
    }

    private void CapNhatDongDem()
    {
        int online = _thietBi.Count(t => t.TrangThai != TrangThaiThietBi.Offline);
        int dangChiaSe = _cacPhien.Count(PhienDangHoatDong);
        _lblDem.Text = $"{online} thiết bị Online · {dangChiaSe} phiên đang chia sẻ · cập nhật {DateTime.Now:HH:mm:ss}";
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
        if (_dangDungBang || bangThietBi.CurrentRow?.Tag is not ThietBiChiTiet thietBi)
        {
            return;
        }

        _maThietBiDangChon = thietBi.Ma;
        // Bám theo thiết bị đang chọn: chỉ hiển thị phiên đang chia sẻ của chính máy đó,
        // không giữ khung hình của máy khác khi người dùng đổi lựa chọn.
        _phienDangChon = _cacPhien.FirstOrDefault(
            p => p.MaThietBi == thietBi.Ma && p.TrangThai == TrangThaiPhienManHinh.DangChiaSe);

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
        _giaTri["Thời gian kết thúc phiên"].Text = phien?.ThoiDiemKetThuc?.ToString("HH:mm:ss dd/MM") ?? "—";

        ThietBiChiTiet? thietBiPhien = phien is null
            ? null
            : _thietBi.FirstOrDefault(t => t.Ma == phien.MaThietBi);
        bool phienDangChiaSe = phien?.TrangThai == TrangThaiPhienManHinh.DangChiaSe;
        bool thietBiOnline = thietBiPhien is not null
            && thietBiPhien.TrangThai != TrangThaiThietBi.Offline;
        bool dangHoatDong = phienDangChiaSe && thietBiOnline;

        // Phiên "đang chia sẻ" của máy đã offline phải hiển thị là mất kết nối,
        // không tiếp tục báo xanh như còn xem được.
        _giaTri["Trạng thái chia sẻ"].Text = phien is null
            ? "Chưa có phiên"
            : !phienDangChiaSe
                ? Services.MoTa.TenTrangThaiPhien(phien.TrangThai)
                : !thietBiOnline
                    ? "Thiết bị đã offline"
                    : Services.MoTa.TenTrangThaiPhien(phien.TrangThai);
        _giaTri["Trạng thái chia sẻ"].ForeColor = dangHoatDong ? UiTheme.XanhLa : UiTheme.ChuMo;

        ThietBiChiTiet? thietBiChon = _thietBi.FirstOrDefault(t => t.Ma == _maThietBiDangChon);
        bool chonOnline = thietBiChon is not null
            && thietBiChon.TrangThai != TrangThaiThietBi.Offline;
        bool daCoPhien = _cacPhien.Any(p =>
            p.MaThietBi == _maThietBiDangChon && p.TrangThai == TrangThaiPhienManHinh.DangChiaSe);

        _btnMoPhien.Enabled = chonOnline && !daCoPhien;
        _btnKetThuc.Enabled = phienDangChiaSe;
    }

    private void HienThiManHinh()
    {
        if (_cboCheDo.SelectedIndex == 0)
        {
            HienThiMotManHinh();
            return;
        }

        HienThiLuoiManHinh();
    }

    private void HienThiMotManHinh()
    {
        if (_phienDangChon is null)
        {
            string chuKyTrong = "trong|" + _maThietBiDangChon;
            if (_chuKyKhung != chuKyTrong)
            {
                XoaNoiDungManHinh(chuKyTrong);
                panelManHinh.Controls.Add(TaoThongBao(_maThietBiDangChon.Length == 0
                    ? "Không có thiết bị Online để giám sát."
                    : "Chưa có phiên xem màn hình được chọn."));
            }
            return;
        }

        PhienXemManHinh phien = _phienDangChon;
        bool dangHoatDong = PhienDangHoatDong(phien);
        string chuKy = $"don|{phien.Ma}|{dangHoatDong}";

        // Cùng phiên/cùng trạng thái thì cập nhật tại chỗ — không dựng lại control,
        // nhờ vậy stream màn hình không bị khởi động lại ở mỗi nhịp làm mới.
        if (_chuKyKhung == chuKy
            && panelManHinh.Controls.Count == 1
            && panelManHinh.Controls[0] is ManHinhGiaLap khungCu)
        {
            khungCu.GanFrame(
                phien.Ma,
                phien.MaThietBi,
                phien.TenThietBi,
                phien.TenNguoiDung,
                phien.DoPhanGiai,
                dangHoatDong,
                ThongBaoDung(phien));
            return;
        }

        XoaNoiDungManHinh(chuKy);
        var khung = new ManHinhGiaLap { Dock = DockStyle.Fill };
        khung.GanFrame(
            phien.Ma,
            phien.MaThietBi,
            phien.TenThietBi,
            phien.TenNguoiDung,
            phien.DoPhanGiai,
            dangHoatDong,
            ThongBaoDung(phien));
        panelManHinh.Controls.Add(khung);
    }

    private string ThongBaoDung(PhienXemManHinh phien)
    {
        ThietBiChiTiet? thietBi = _thietBi.FirstOrDefault(t => t.Ma == phien.MaThietBi);
        return thietBi is null || thietBi.TrangThai == TrangThaiThietBi.Offline
            ? "Thiết bị đã offline"
            : "Phiên đã kết thúc";
    }

    private void HienThiLuoiManHinh()
    {
        List<PhienXemManHinh> dangChiaSe = _cacPhien.Where(PhienDangHoatDong).ToList();

        if (dangChiaSe.Count == 0)
        {
            if (_chuKyKhung != "luoi-trong")
            {
                XoaNoiDungManHinh("luoi-trong");
                panelManHinh.Controls.Add(TaoThongBao("Không có phiên đang chia sẻ để hiển thị dạng lưới."));
            }
            return;
        }

        string chuKy = "luoi|" + string.Join(
            "|",
            dangChiaSe.Select(p => $"{p.Ma}:{p.TenNguoiDung}:{p.DoPhanGiai}"));
        if (_chuKyKhung == chuKy)
        {
            return;
        }

        XoaNoiDungManHinh(chuKy);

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
            khung.GanFrame(
                phien.Ma,
                phien.MaThietBi,
                phien.TenThietBi,
                phien.TenNguoiDung,
                phien.DoPhanGiai,
                true);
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

    private void XoaNoiDungManHinh(string chuKy)
    {
        foreach (Control con in panelManHinh.Controls.Cast<Control>().ToList())
        {
            con.Dispose();
        }

        panelManHinh.Controls.Clear();
        _chuKyKhung = chuKy;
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
