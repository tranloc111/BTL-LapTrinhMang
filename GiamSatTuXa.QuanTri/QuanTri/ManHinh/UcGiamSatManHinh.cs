using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>Lưới video trực tiếp và chế độ xem lớn trong cùng trang.</summary>
public partial class UcGiamSatManHinh : UcTrangCoBan, ICapNhatTrucTiep, ITimKiemNhanh
{
    private sealed record LuaChon(string? Ma, string Ten)
    {
        public override string ToString() => Ten;
    }

    private readonly PhienNguoiDung _phien;
    private readonly ComboBox _cboNhom = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboLuoi = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Button _btnGiamSat = UiTheme.TaoNutChinh("Dừng giám sát");
    private readonly Button _btnQuayLai = UiTheme.TaoNutChinh("Quay lại 3 × 3");
    private readonly Button _btnToanManHinh = UiTheme.TaoNutPhu("Toàn màn hình");
    private readonly Button _btnTamDung = UiTheme.TaoNutPhu("Tạm dừng");
    private readonly Button _btnDung = UiTheme.TaoNutPhu("Dừng giám sát");
    private readonly Button _btnTruoc = UiTheme.TaoNutPhu("‹");
    private readonly Button _btnSau = UiTheme.TaoNutPhu("›");
    private readonly Label _lblSoLuong = TaoNhan();
    private readonly Label _lblCapNhat = TaoNhan();
    private readonly Label _lblKetNoi = TaoNhan();
    private readonly Label _lblTrang = TaoNhan();
    private readonly Dictionary<string, Label> _giaTri = new(StringComparer.Ordinal);
    private readonly Dictionary<string, TheManHinh> _cacO = new(StringComparer.Ordinal);
    private readonly HashSet<string> _dungRieng = new(StringComparer.Ordinal);
    private readonly System.Windows.Forms.Timer _timerDongBo = new();
    private readonly Label _trong = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
        Font = UiTheme.ChuThuong10, ForeColor = UiTheme.ChuPhu, BackColor = UiTheme.NenPhu };
    private IReadOnlyList<ThietBiChiTiet> _thietBi = Array.Empty<ThietBiChiTiet>();
    private Dictionary<string, PhienXemManHinh> _cacPhien = new(StringComparer.Ordinal);
    private string? _maDangXem;
    private string _tuKhoa = string.Empty;
    private string _boCuc = string.Empty;
    private bool _dungTatCa;
    private bool _dangTai;
    private bool _dangDoiBoLoc;
    private int _trang;
    private Form? _toanManHinh;
    private DateTime _lanTai = DateTime.MinValue;

    public UcGiamSatManHinh(PhienNguoiDung phien)
        : base("Giám sát màn hình", "Xem màn hình máy tính từ xa theo thời gian thực")
    {
        _phien = phien;
        InitializeComponent();
        Padding = new Padding(16, 12, 16, 12);
        TaoDieuKhien();
        layoutGoc.SizeChanged += (_, _) => BoTriCacThanh();
        _timerDongBo.Interval = 1000;
        _timerDongBo.Tick += (_, _) => TaiLai();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        TaiLai();
        _timerDongBo.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timerDongBo.Dispose();
            _toanManHinh?.Close();
            foreach (TheManHinh o in _cacO.Values) o.Dispose();
            _cacO.Clear();
            _trong.Dispose();
            foreach (Image anh in _anhNut) anh.Dispose();
        }
        base.Dispose(disposing);
    }

    private readonly List<Image> _anhNut = new();

    private void TaoDieuKhien()
    {
        ChuanHoaCombo(_cboNhom, 185, "Nhóm thiết bị");
        ChuanHoaCombo(_cboTrangThai, 170, "Trạng thái thiết bị");
        ChuanHoaCombo(_cboLuoi, 100, "Bố cục lưới");
        _cboNhom.Items.Add(new LuaChon(null, "Tất cả thiết bị"));
        _cboNhom.SelectedIndex = 0;
        _cboTrangThai.Items.AddRange(new object[] { "Đang hoạt động", "Tất cả trạng thái", "Offline" });
        _cboTrangThai.SelectedIndex = 0;
        _cboLuoi.Items.AddRange(new object[] { "2 × 2", "3 × 3", "4 × 4" });
        _cboLuoi.SelectedIndex = 1;
        thanhBoLoc.Controls.AddRange(new Control[] { _cboNhom, _cboTrangThai, _cboLuoi });
        _cboNhom.SelectedIndexChanged += BoLocThayDoi;
        _cboTrangThai.SelectedIndexChanged += BoLocThayDoi;
        _cboLuoi.SelectedIndexChanged += BoLocThayDoi;

        ChuanHoaNut(_btnLamMoi, 112, "lam-moi");
        ChuanHoaNut(_btnGiamSat, 156, "dung", true);
        _btnLamMoi.Click += (_, _) => TaiLai();
        _btnGiamSat.Click += (_, _) => DoiGiamSatTatCa();
        thanhTacVu.Controls.AddRange(new Control[] { _btnLamMoi, _btnGiamSat });

        ThemThongTin("Thiết bị đang xem", "thietbi", 165);
        ThemThongTin("Người dùng", "nguoidung", 160);
        ThemThongTin("Trạng thái", "ghepnoi", 150);
        ThemThongTin("Độ phân giải", "man-hinh", 145);
        ThemThongTin("Thời gian bắt đầu", "baocao", 180);
        ChuanHoaNut(_btnQuayLai, 154, "tongquan", true);
        _btnQuayLai.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        _btnQuayLai.Click += (_, _) => QuayLaiLuoi();
        thanhChiTiet.Controls.Add(_btnQuayLai, 1, 0);

        ChuanHoaNut(_btnToanManHinh, 145, "toan-man-hinh");
        ChuanHoaNut(_btnTamDung, 123, "tam-dung");
        ChuanHoaNut(_btnDung, 145, "dung");
        _btnDung.ForeColor = UiTheme.Do;
        _btnToanManHinh.Click += (_, _) => MoToanManHinh();
        _btnTamDung.Click += (_, _) => DoiTamDung();
        _btnDung.Click += (_, _) => DoiDungRieng();
        ChuanHoaNut(_btnTruoc, 32);
        ChuanHoaNut(_btnSau, 32);
        _btnTruoc.Click += (_, _) => { _trang--; HienThi(); };
        _btnSau.Click += (_, _) => { _trang++; HienThi(); };
        thongTinTrangThai.Controls.AddRange(new Control[] { _lblSoLuong, _lblCapNhat, _lblKetNoi });
        tacVuTrangThai.Controls.AddRange(new Control[] { _btnTruoc, _lblTrang, _btnSau, _btnToanManHinh, _btnTamDung, _btnDung });
        panelManHinh.Controls.Add(_trong);
        _trong.Visible = false;
        HienThiCheDo();
    }

    private void ChuanHoaCombo(ComboBox combo, int rong, string ten)
    {
        combo.Width = LogicalToDeviceUnits(rong);
        combo.Font = UiTheme.ChuThuong10;
        combo.FlatStyle = FlatStyle.Flat;
        combo.BackColor = UiTheme.NenChinh;
        combo.ForeColor = UiTheme.ChuChinh;
        combo.Margin = new Padding(0, 5, 12, 5);
        combo.AccessibleName = ten;
    }

    private void ChuanHoaNut(Button nut, int rong, string? icon = null, bool chinh = false)
    {
        nut.Dock = DockStyle.None;
        nut.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        nut.Size = new Size(LogicalToDeviceUnits(rong), LogicalToDeviceUnits(36));
        nut.Margin = new Padding(6, 0, 0, 0);
        nut.TextImageRelation = TextImageRelation.ImageBeforeText;
        if (icon is null) return;
        var anh = new Bitmap(LogicalToDeviceUnits(16), LogicalToDeviceUnits(16));
        using (Graphics g = Graphics.FromImage(anh)) BieuTuong.Ve(g, icon, new Rectangle(1, 1, anh.Width - 2, anh.Height - 2), chinh ? Color.White : UiTheme.XanhDam);
        nut.Image = anh;
        _anhNut.Add(anh);
    }

    private static Label TaoNhan() => new()
    {
        AutoSize = true, Font = UiTheme.ChuThuong85, ForeColor = UiTheme.XanhDam,
        Margin = new Padding(0, 10, 18, 8)
    };

    private void ThemThongTin(string ten, string icon, int rong)
    {
        var khoi = new Panel { Size = new Size(LogicalToDeviceUnits(rong), LogicalToDeviceUnits(48)), Margin = new Padding(0, 0, 8, 0) };
        var bieuTuong = new BieuTuongIcon { Khoa = icon, Size = new Size(LogicalToDeviceUnits(32), LogicalToDeviceUnits(32)), Location = new Point(0, LogicalToDeviceUnits(8)), MauNen = UiTheme.NenChinh };
        var nhan = new Label { Text = ten, Font = UiTheme.ChuThuong85, ForeColor = UiTheme.ChuPhu, AutoEllipsis = true,
            Bounds = new Rectangle(LogicalToDeviceUnits(38), 0, khoi.Width - LogicalToDeviceUnits(40), LogicalToDeviceUnits(20)) };
        var giaTri = new Label { Text = "—", Font = UiTheme.ChuNuaDam10, ForeColor = UiTheme.ChuChinh, AutoEllipsis = true,
            Bounds = new Rectangle(LogicalToDeviceUnits(38), LogicalToDeviceUnits(23), khoi.Width - LogicalToDeviceUnits(40), LogicalToDeviceUnits(24)) };
        _giaTri.Add(ten, giaTri);
        khoi.Controls.AddRange(new Control[] { bieuTuong, nhan, giaTri });
        thongTinPhien.Controls.Add(khoi);
    }

    private void BoLocThayDoi(object? sender, EventArgs e)
    {
        if (_dangDoiBoLoc) return;
        _trang = 0;
        HienThi();
    }

    public void TimKiem(string tuKhoa)
    {
        _tuKhoa = tuKhoa.Trim();
        _trang = 0;
        HienThi();
    }

    public void KhiCoDuLieuMoi()
    {
        if (DateTime.UtcNow - _lanTai >= TimeSpan.FromSeconds(1)) TaiLai();
    }

    private async void TaiLai()
    {
        if (_dangTai || !Visible || IsDisposed) return;
        _dangTai = true;
        _lanTai = DateTime.UtcNow;
        try
        {
            // Đọc SQLite mỗi giây trên luồng nền để không chặn WinForms vẽ video.
            var dichVu = KhoDichVu.GiamSat;
            var (thietBi, phien, nhom) = await Task.Run(() =>
            {
                var danhSach = dichVu.LayChiTietThietBi().Where(t => t.DuocPhepKetNoi).ToList();
                var dangPhat = dichVu.LayPhienXemManHinh()
                    .Where(p => p.TrangThai == TrangThaiPhienManHinh.DangChiaSe)
                    .GroupBy(p => p.MaThietBi).ToDictionary(g => g.Key, g => g.OrderByDescending(p => p.ThoiDiemBatDau).First(), StringComparer.Ordinal);
                return (danhSach, dangPhat, dichVu.LayNhomThietBi());
            });
            if (IsDisposed || Disposing || !Visible) return;
            _thietBi = thietBi;
            _cacPhien = phien;
            CapNhatNhom(nhom);
            HienThi();
        }
        catch (Exception loi) when (loi is not OutOfMemoryException)
        {
            if (IsDisposed || Disposing) return;
            _lblKetNoi.Text = "Không thể cập nhật danh sách thiết bị";
            _lblKetNoi.ForeColor = UiTheme.Do;
        }
        finally { _dangTai = false; }
    }

    private void CapNhatNhom(IReadOnlyList<NhomThietBi> nhom)
    {
        string? maCu = (_cboNhom.SelectedItem as LuaChon)?.Ma;
        var danhSach = new[] { new LuaChon(null, "Tất cả thiết bị") }.Concat(nhom.Select(n => new LuaChon(n.Ma, n.Ten))).ToArray();
        if (_cboNhom.Items.Cast<LuaChon>().SequenceEqual(danhSach)) return;
        _dangDoiBoLoc = true;
        try
        {
            _cboNhom.Items.Clear();
            _cboNhom.Items.AddRange(danhSach);
            _cboNhom.SelectedIndex = Math.Max(0, Array.FindIndex(danhSach, n => n.Ma == maCu));
        }
        finally { _dangDoiBoLoc = false; }
    }

    private int CanhLuoi => _cboLuoi.SelectedIndex switch { 0 => 2, 2 => 4, _ => 3 };
    private bool DungXem(string ma) => _dungTatCa || _dungRieng.Contains(ma);

    private void HienThi()
    {
        if (IsDisposed) return;
        HienThiCheDo();
        if (_maDangXem is not null) HienThiChiTiet();
        else HienThiLuoi();
        CapNhatThanhTrangThai();
        BoTriCacThanh();
    }

    // TableLayoutPanel đo AutoSize trước khi cấp chiều rộng cho FlowLayoutPanel,
    // làm các thanh bị tính thành nhiều hàng ở DPI cao. Tính hàng theo chiều rộng thực.
    private void BoTriCacThanh()
    {
        int rong = layoutGoc.ClientSize.Width;
        if (rong <= 0) return;
        bool chiTiet = _maDangXem is not null;
        int caoCongCu = ChieuCaoThanh(thanhCongCu, thanhBoLoc, thanhTacVu);
        int caoChiTiet = ChieuCaoThanh(thanhChiTiet, thongTinPhien, null);
        int caoTrangThai = ChieuCaoThanh(thanhTrangThai, thongTinTrangThai, tacVuTrangThai);
        layoutGoc.RowStyles[0].Height = chiTiet ? 0 : caoCongCu + thanhCongCu.Margin.Vertical;
        layoutGoc.RowStyles[1].Height = chiTiet ? caoChiTiet + thanhChiTiet.Margin.Vertical : 0;
        layoutGoc.RowStyles[3].Height = caoTrangThai + thanhTrangThai.Margin.Vertical;

        int ChieuCaoThanh(TableLayoutPanel thanh, FlowLayoutPanel trai, FlowLayoutPanel? phai)
        {
            int rongPhai = phai is null ? _btnQuayLai.Width + _btnQuayLai.Margin.Horizontal
                : phai.Controls.Cast<Control>().Where(c => c.Visible).Sum(c => c.Width + c.Margin.Horizontal);
            int caoPhai = phai is null ? _btnQuayLai.Height :
                phai.Controls.Cast<Control>().Where(c => c.Visible).Select(c => c.Height + c.Margin.Vertical).DefaultIfEmpty(0).Max();
            int rongTrai = Math.Max(1, rong - thanh.Padding.Horizontal - rongPhai);
            int x = 0, caoHang = 0, cao = 0;
            foreach (Control c in trai.Controls)
            {
                if (trai == thongTinTrangThai && !c.Visible) continue;
                int w = c.Width + c.Margin.Horizontal;
                int h = c.Height + c.Margin.Vertical;
                if (x > 0 && x + w > rongTrai) { cao += caoHang; x = 0; caoHang = 0; }
                x += w;
                caoHang = Math.Max(caoHang, h);
            }
            return Math.Max(caoPhai, cao + caoHang) + thanh.Padding.Vertical;
        }
    }

    private void HienThiCheDo()
    {
        bool chiTiet = _maDangXem is not null;
        thanhCongCu.Visible = !chiTiet;
        thanhChiTiet.Visible = chiTiet;
        if (!chiTiet) luoiManHinh.Visible = true;
        _btnToanManHinh.Visible = _btnTamDung.Visible = _btnDung.Visible = chiTiet;
        _btnQuayLai.Text = $"Quay lại {CanhLuoi} × {CanhLuoi}";
    }

    private void HienThiLuoi()
    {
        string? nhom = (_cboNhom.SelectedItem as LuaChon)?.Ma;
        var loc = _thietBi.Where(t => (nhom is null || t.MaNhom == nhom)
            && (_cboTrangThai.SelectedIndex == 1 || (_cboTrangThai.SelectedIndex == 2) == (t.TrangThai == TrangThaiThietBi.Offline))
            && (t.TenHienThi.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.Ma.Contains(_tuKhoa, StringComparison.OrdinalIgnoreCase)
                || t.NguoiDungWindows.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)))
            .OrderBy(t => t.TenHienThi, StringComparer.CurrentCultureIgnoreCase).ToList();
        int sucChua = CanhLuoi * CanhLuoi;
        int soTrang = Math.Max(1, (loc.Count + sucChua - 1) / sucChua);
        _trang = Math.Clamp(_trang, 0, soTrang - 1);
        var hienThi = loc.Skip(_trang * sucChua).Take(sucChua).ToList();
        string boCuc = $"{CanhLuoi}|" + string.Join("|", hienThi.Select(t => t.Ma));
        if (_boCuc != boCuc)
        {
            panelManHinh.SuspendLayout();
            luoiManHinh.SuspendLayout();
            try
            {
                luoiManHinh.Controls.Clear();
                DonCacO(hienThi.Select(t => t.Ma).ToHashSet(StringComparer.Ordinal));
                luoiManHinh.ColumnStyles.Clear();
                luoiManHinh.RowStyles.Clear();
                luoiManHinh.ColumnCount = CanhLuoi;
                luoiManHinh.RowCount = CanhLuoi;
                for (int i = 0; i < CanhLuoi; i++)
                {
                    luoiManHinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / CanhLuoi));
                    luoiManHinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / CanhLuoi));
                }
                for (int i = 0; i < hienThi.Count; i++)
                {
                    TheManHinh o = LayO(hienThi[i].Ma);
                    o.DatCheDo(false);
                    o.Margin = new Padding(0, 0, i % CanhLuoi == CanhLuoi - 1 ? 0 : LogicalToDeviceUnits(10), i / CanhLuoi == CanhLuoi - 1 ? 0 : LogicalToDeviceUnits(10));
                    luoiManHinh.Controls.Add(o, i % CanhLuoi, i / CanhLuoi);
                }
                _boCuc = boCuc;
            }
            finally { luoiManHinh.ResumeLayout(); panelManHinh.ResumeLayout(); }
        }
        // Chia tải theo số luồng thực sự mở trên trang, không tính các ô trống/offline.
        bool DangPhat(ThietBiChiTiet t) => t.TrangThai != TrangThaiThietBi.Offline
            && !DungXem(t.Ma) && _cacPhien.ContainsKey(t.Ma);
        int fps = hienThi.Count(DangPhat) switch { <= 1 => 0, <= 4 => 30, _ => 15 };
        foreach (ThietBiChiTiet t in hienThi)
        {
            TheManHinh o = LayO(t.Ma);
            if (DangPhat(t) && o.ManHinh.FpsGioiHan != fps) o.ManHinh.FpsGioiHan = fps;
            CapNhatO(o, t);
        }
        _trong.Text = _thietBi.Count == 0 ? "Chưa có thiết bị được ghép nối.\nDuyệt thiết bị tại mục Ghép nối thiết bị để bắt đầu."
            : "Không có thiết bị phù hợp với bộ lọc.\nThử chọn Tất cả trạng thái hoặc thay đổi từ khóa tìm kiếm.";
        _trong.Visible = hienThi.Count == 0;
        if (_trong.Visible) _trong.BringToFront();
        _lblSoLuong.Text = $"Đang hiển thị {hienThi.Count} / {loc.Count} thiết bị";
        _lblTrang.Text = $"{_trang + 1} / {soTrang}";
        _btnTruoc.Visible = _btnSau.Visible = _lblTrang.Visible = soTrang > 1;
        _btnTruoc.Enabled = _trang > 0;
        _btnSau.Enabled = _trang < soTrang - 1;
        _btnGiamSat.Text = _dungTatCa ? "Bắt đầu giám sát" : "Dừng giám sát";
    }

    private TheManHinh LayO(string ma)
    {
        if (_cacO.TryGetValue(ma, out TheManHinh? o)) return o;
        o = new TheManHinh { Dock = DockStyle.Fill, Name = "manHinh_" + ma };
        o.YeuCauMo += (_, _) => MoChiTiet(ma);
        _cacO.Add(ma, o);
        return o;
    }

    private void DonCacO(HashSet<string> giu)
    {
        foreach (string ma in _cacO.Keys.Where(ma => !giu.Contains(ma)).ToList())
        {
            _cacO[ma].Dispose();
            _cacO.Remove(ma);
        }
    }

    private void CapNhatO(TheManHinh o, ThietBiChiTiet t)
    {
        _cacPhien.TryGetValue(t.Ma, out PhienXemManHinh? phien);
        o.CapNhat(t, phien, DungXem(t.Ma));
    }

    private void MoChiTiet(string ma)
    {
        if (_maDangXem is not null) return;
        _maDangXem = ma;
        _boCuc = string.Empty;
        GhiNhatKy("Mở màn hình", $"Xem màn hình thiết bị {ma}.");
        HienThi();
    }

    private void HienThiChiTiet()
    {
        string ma = _maDangXem!;
        DonCacO(new HashSet<string>(StringComparer.Ordinal) { ma });
        TheManHinh o = LayO(ma);
        if (_toanManHinh is null && o.Parent != panelManHinh)
        {
            o.DatCheDo(true);
            o.Margin = new Padding(0);
            panelManHinh.Controls.Add(o);
            o.BringToFront();
        }
        // Chuyển ô đang xem khỏi lưới trước khi ẩn để không ngắt luồng của ô này.
        luoiManHinh.Visible = false;
        _trong.Visible = false;
        ThietBiChiTiet? t = _thietBi.FirstOrDefault(t => t.Ma == ma);
        _cacPhien.TryGetValue(ma, out PhienXemManHinh? phien);
        if (t is not null) CapNhatO(o, t);
        else o.ManHinh.DangChiaSe = false;
        _giaTri["Thiết bị đang xem"].Text = t?.TenHienThi ?? ma;
        _giaTri["Người dùng"].Text = t?.NguoiDungWindows ?? "—";
        _giaTri["Độ phân giải"].Text = phien?.DoPhanGiai ?? t?.DoPhanGiai ?? "—";
        _giaTri["Thời gian bắt đầu"].Text = phien?.ThoiDiemBatDau.ToString("HH:mm:ss  dd/MM/yyyy") ?? "—";
        string trangThai = t is null || t.TrangThai == TrangThaiThietBi.Offline ? "Offline"
            : DungXem(ma) ? "Đã dừng xem" : o.ManHinh.TamDung ? "Tạm dừng" : phien is null ? "Chưa chia sẻ" : "Đang kết nối";
        _giaTri["Trạng thái"].Text = trangThai;
        _giaTri["Trạng thái"].ForeColor = trangThai == "Đang kết nối" ? UiTheme.XanhLa : UiTheme.ChuPhu;
        _btnTamDung.Text = o.ManHinh.TamDung ? "Tiếp tục" : "Tạm dừng";
        _btnTamDung.Enabled = o.ManHinh.DangChiaSe;
        _btnDung.Text = DungXem(ma) ? "Bắt đầu xem" : "Dừng giám sát";
        _btnTruoc.Visible = _btnSau.Visible = _lblTrang.Visible = false;
        TimeSpan thoiLuong = phien is null ? TimeSpan.Zero : DateTime.Now - phien.ThoiDiemBatDau;
        _lblSoLuong.Text = $"Phiên giám sát: {(int)Math.Max(0, thoiLuong.TotalHours):00}:{thoiLuong.Minutes:00}:{thoiLuong.Seconds:00}";
    }

    private void CapNhatThanhTrangThai()
    {
        ManHinhGiaLap[] cacManHinh = _cacO.Values.Select(o => o.ManHinh).ToArray();
        DateTime? capNhat = cacManHinh.Select(m => m.LanNhanKhung).Max();
        _lblCapNhat.Text = capNhat is { } at ? $"Cập nhật: {at:HH:mm:ss}" : "Chưa nhận khung hình";
        bool dung = _maDangXem is { } ma ? DungXem(ma) : _dungTatCa;
        bool tamDung = cacManHinh.Length == 1 && cacManHinh[0].TamDung;
        bool coHinhMoi = capNhat is { } moi && DateTime.Now - moi < TimeSpan.FromSeconds(3);
        _lblKetNoi.Text = dung ? "■ Đã dừng giám sát" : tamDung ? "Ⅱ Tạm dừng" : coHinhMoi ? "● Kết nối ổn định" : "● Đang chờ hình ảnh";
        _lblKetNoi.ForeColor = coHinhMoi && !dung && !tamDung ? UiTheme.XanhLa : UiTheme.ChuPhu;
    }

    private void QuayLaiLuoi()
    {
        _maDangXem = null;
        foreach (TheManHinh o in _cacO.Values) o.ManHinh.TamDung = false;
        _boCuc = string.Empty;
        HienThi();
    }

    private void DoiGiamSatTatCa()
    {
        _dungTatCa = !_dungTatCa;
        if (!_dungTatCa) _dungRieng.Clear();
        GhiNhatKy("Giám sát màn hình", _dungTatCa ? "Dừng xem lưới màn hình trên Quản trị." : "Tiếp tục xem lưới màn hình trên Quản trị.");
        HienThi();
    }

    private void DoiTamDung()
    {
        if (_maDangXem is null || !_cacO.TryGetValue(_maDangXem, out TheManHinh? o)) return;
        o.ManHinh.TamDung = !o.ManHinh.TamDung;
        HienThi();
    }

    private void DoiDungRieng()
    {
        if (_maDangXem is null) return;
        if (_dungTatCa)
        {
            _dungRieng.UnionWith(_thietBi.Select(t => t.Ma));
            _dungTatCa = false;
            _dungRieng.Remove(_maDangXem);
        }
        else if (!_dungRieng.Remove(_maDangXem)) _dungRieng.Add(_maDangXem);
        if (_cacO.TryGetValue(_maDangXem, out TheManHinh? o)) o.ManHinh.TamDung = false;
        GhiNhatKy("Giám sát màn hình", $"{(DungXem(_maDangXem) ? "Dừng" : "Tiếp tục")} xem thiết bị {_maDangXem} trên Quản trị.");
        HienThi();
    }

    private void MoToanManHinh()
    {
        if (_maDangXem is null || _toanManHinh is not null || !_cacO.TryGetValue(_maDangXem, out TheManHinh? o)) return;
        var cuaSo = new Form { Text = "NetMonitorPro · " + _giaTri["Thiết bị đang xem"].Text,
            FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.Manual,
            Bounds = Screen.FromControl(this).Bounds, BackColor = Color.Black, KeyPreview = true };
        _toanManHinh = cuaSo;
        var thoat = UiTheme.TaoNutPhu("Thoát toàn màn hình · Esc");
        thoat.Dock = DockStyle.Top;
        thoat.Height = LogicalToDeviceUnits(36);
        thoat.Click += (_, _) => cuaSo.Close();
        cuaSo.Controls.Add(o);
        cuaSo.Controls.Add(thoat);
        cuaSo.KeyDown += (_, e) => { if (e.KeyCode is Keys.Escape or Keys.F11) cuaSo.Close(); };
        cuaSo.FormClosing += (_, _) =>
        {
            cuaSo.Controls.Remove(o);
            if (!IsDisposed && !Disposing) panelManHinh.Controls.Add(o);
            _toanManHinh = null;
        };
        cuaSo.FormClosed += (_, _) => { if (!IsDisposed && !Disposing) HienThi(); };
        cuaSo.Show(FindForm());
    }

    private void GhiNhatKy(string nguon, string noiDung) =>
        KhoDichVu.NhatKy.Ghi(nguon, noiDung, _phien.TenDangNhap, MucNhatKy.ThongTin, _phien.VaiTro);
}
