using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.ManHinh;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri;

public partial class FrmMain : Form
{
    private sealed record MucDieuHuong(
        string Nhom,
        string Ma,
        string TieuDe,
        string BieuTuong,
        Func<PhienNguoiDung, UserControl> Tao,
        Func<VaiTro, bool> ChoPhep);

    private readonly PhienNguoiDung _phien;
    private readonly List<MucDieuHuong> _dsMuc;
    private readonly Dictionary<string, NavItemControl> _navTheoMa = new();
    private readonly List<Control> _thuTuSidebar = new();
    private readonly System.Windows.Forms.Timer _timerTrangThai = new();
    private readonly LocCuonChuot _locCuonChuot;

    private OTimKiem _timKiem = null!;
    private NutChuong _nutChuong = null!;
    private ChiBaoMayChu _chiBao = null!;
    private NutTaiKhoan _nutTaiKhoan = null!;
    private UserControl? _ucHienTai;
    private string _maHienTai = string.Empty;

    public FrmMain(PhienNguoiDung phien)
    {
        _phien = phien;

        _dsMuc = new List<MucDieuHuong>
        {
            new("Tổng quan", "tong-quan", "Tổng quan", "tongquan", p => new UcTongQuan(), _ => true),
            new("Thiết bị", "thiet-bi", "Quản lý thiết bị", "thietbi", p => new UcQuanLyThietBi(p), _ => true),
            new("Thiết bị", "ghep-noi", "Ghép nối thiết bị", "ghepnoi", p => new UcGhepNoiThietBi(p), QuyenHan.DuyetGhepNoi),
            new("Thiết bị", "phan-cung", "Thông tin phần cứng", "phan-cung", p => new UcThongTinPhanCung(), _ => true),
            new("Giám sát", "tai-nguyen", "Giám sát tài nguyên", "tainguyen", p => new UcGiamSatTaiNguyen(), _ => true),
            new("Giám sát", "man-hinh", "Giám sát màn hình", "man-hinh", p => new UcGiamSatManHinh(p), QuyenHan.XemGiamSat),
            new("Giám sát", "tien-trinh", "Tiến trình và mạng", "tiendo", p => new UcTienTrinhVaMang(), _ => true),
            new("Giám sát", "hoat-dong", "Hoạt động người dùng", "nguoidung", p => new UcHoatDongNguoiDung(), _ => true),
            new("Giám sát", "go-phim", "Lịch sử gõ phím", "nhaplieu", p => new UcLichSuGoPhim(p), _ => true),
            new("Quản trị", "canh-bao", "Cảnh báo", "canhbao", p => new UcCanhBao(p), QuyenHan.XuLyCanhBao),
            new("Quản trị", "bao-cao", "Báo cáo", "baocao", p => new UcBaoCao(), QuyenHan.XuatBaoCao),
            // Operator vẫn mở được để xem, nhưng màn hình tự khóa toàn bộ thao tác quản trị.
            new("Quản trị", "nguoi-dung", "Quản lý người dùng", "nguoidung", p => new UcQuanLyNguoiDung(p), _ => true),
            new("Hệ thống", "cai-dat", "Cài đặt hệ thống", "caidat", p => new UcCaiDatHeThong(p), _ => true),
            new("Hệ thống", "nhat-ky", "Nhật ký hệ thống", "nhatky", p => new UcNhatKyHeThong(p), _ => true)
        };

        InitializeComponent();
        lblPhienBan.Text = $"v{Program.PhienBan}";

        KeyPreview = true;

        _locCuonChuot = new LocCuonChuot(panelDieuHuong);
        Application.AddMessageFilter(_locCuonChuot);
        FormClosed += (_, _) => Application.RemoveMessageFilter(_locCuonChuot);

        WindowState = FormWindowState.Maximized;
        TaoTopbar();
        TaoSidebar();
        ChonMuc("tong-quan");

        CapNhatChuKyDashboard();
        _timerTrangThai.Tick += TimerTrangThai_Tick;
        _timerTrangThai.Start();

        // Nhận sự kiện "vừa có dữ liệu mới" từ Server để màn hình đang mở làm mới
        // tức thời, thay vì chỉ chờ chu kỳ timer.
        DichVuCapNhatTrucTiep.HienTai.CoDuLieuMoi += KhiCoDuLieuMoi;
        if (QuyenHan.XemGiamSat(_phien.VaiTro)) DichVuCapNhatTrucTiep.HienTai.BatDau();

        KhoDichVu.CauHinh.ThayDoi += CauHinh_ThayDoi;
        FormClosed += (_, _) => KhoDichVu.CauHinh.ThayDoi -= CauHinh_ThayDoi;
        FormClosed += (_, _) =>
        {
            DichVuCapNhatTrucTiep.HienTai.CoDuLieuMoi -= KhiCoDuLieuMoi;
            DichVuCapNhatTrucTiep.HienTai.Dung();
            KhoDichVuDungChung.DongPhienXem();
        };
    }

    public bool YeuCauDangXuat { get; private set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        // Kích thước tối thiểu tính theo DPI nhưng không vượt vùng làm việc thực tế.
        Rectangle vung = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(
            Math.Min(LogicalToDeviceUnits(1000), vung.Width),
            Math.Min(LogicalToDeviceUnits(640), vung.Height));
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.F)
        {
            _timKiem.FocusO();
            e.SuppressKeyPress = true;
            return;
        }

        base.OnKeyDown(e);
    }

    private void TaoTopbar()
    {
        _nutTaiKhoan = new NutTaiKhoan
        {
            Ten = _phien.TenHienThi,
            VaiTro = MoTa.TenVaiTro(_phien.VaiTro),
            Size = new Size(LogicalToDeviceUnits(198), LogicalToDeviceUnits(44)),
            Margin = new Padding(LogicalToDeviceUnits(8), LogicalToDeviceUnits(10), 0, LogicalToDeviceUnits(10))
        };
        _nutTaiKhoan.SuKienBam += (_, _) => MoMenuTaiKhoan();

        _nutChuong = new NutChuong
        {
            Size = new Size(LogicalToDeviceUnits(42), LogicalToDeviceUnits(42)),
            Margin = new Padding(LogicalToDeviceUnits(8), LogicalToDeviceUnits(11), 0, LogicalToDeviceUnits(11))
        };
        _nutChuong.SuKienBam += (_, _) => ChonMuc("canh-bao");

        _chiBao = new ChiBaoMayChu
        {
            DangChay = KhoDichVu.GiamSat.MayChuDangChay,
            Size = new Size(LogicalToDeviceUnits(132), LogicalToDeviceUnits(42)),
            Margin = new Padding(LogicalToDeviceUnits(8), LogicalToDeviceUnits(11), 0, LogicalToDeviceUnits(11))
        };

        _timKiem = new OTimKiem
        {
            Size = new Size(LogicalToDeviceUnits(280), LogicalToDeviceUnits(40)),
            Margin = new Padding(LogicalToDeviceUnits(8), LogicalToDeviceUnits(12), 0, LogicalToDeviceUnits(12))
        };
        _timKiem.SuKienTimKiem += (_, _) => TimKiemNhanh();

        flowPhai.Controls.Add(_nutTaiKhoan);
        flowPhai.Controls.Add(_chiBao);
        flowPhai.Controls.Add(_nutChuong);
        flowPhai.Controls.Add(_timKiem);

        CapNhatChuong();
    }

    private void TaoSidebar()
    {
        string? nhomHienTai = null;

        foreach (MucDieuHuong muc in _dsMuc)
        {
            if (!muc.ChoPhep(_phien.VaiTro))
            {
                continue;
            }

            if (nhomHienTai != muc.Nhom)
            {
                nhomHienTai = muc.Nhom;
                var nhanNhom = new Label
                {
                    Text = muc.Nhom.ToUpperInvariant(),
                    Font = UiTheme.ChuDam85,
                    ForeColor = UiTheme.ChuMo,
                    BackColor = UiTheme.NenChinh,
                    Height = LogicalToDeviceUnits(30),
                    Padding = new Padding(LogicalToDeviceUnits(12), LogicalToDeviceUnits(8), 0, 0),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                panelDieuHuong.Controls.Add(nhanNhom);
                _thuTuSidebar.Add(nhanNhom);
            }

            var mucDieuHuong = new NavItemControl
            {
                TieuDe = muc.TieuDe,
                MaBieuTuong = muc.BieuTuong,
                Height = LogicalToDeviceUnits(42)
            };

            mucDieuHuong.SuKienChon += (_, _) => ChonMuc(muc.Ma);
            panelDieuHuong.Controls.Add(mucDieuHuong);
            _thuTuSidebar.Add(mucDieuHuong);
            _navTheoMa[muc.Ma] = mucDieuHuong;
        }

        panelDieuHuong.SuKienCuon += (_, _) => BoTriSidebar();
        BoTriSidebar();
        panelDieuHuong.ClientSizeChanged += (_, _) => BoTriSidebar();
    }

    private void BoTriSidebar()
    {
        int tongCao = 0;

        foreach (Control muc in _thuTuSidebar)
        {
            tongCao += muc.Height + 2;
        }

        panelDieuHuong.DatNoiDungCao(tongCao);

        int duTru = panelDieuHuong.HienThanCuon ? LogicalToDeviceUnits(12) : 0;
        int rong = Math.Max(LogicalToDeviceUnits(80), panelDieuHuong.ClientSize.Width - 2 - duTru);
        int y = 0;

        foreach (Control muc in _thuTuSidebar)
        {
            muc.SetBounds(0, y - panelDieuHuong.ViTriCuon, rong, muc.Height);
            y += muc.Height + 2;
        }
    }

    private void ChonMuc(string ma)
    {
        MucDieuHuong? muc = _dsMuc.FirstOrDefault(m => m.Ma == ma);
        if (muc is null || !muc.ChoPhep(_phien.VaiTro))
        {
            return;
        }

        if (_maHienTai == ma && _ucHienTai is not null)
        {
            return;
        }

        panelNoiDung.SuspendLayout();

        if (_ucHienTai is not null)
        {
            _ucHienTai.Dispose();
            _ucHienTai = null;
        }

        _ucHienTai = muc.Tao(_phien);
        _ucHienTai.Dock = DockStyle.Fill;
        panelNoiDung.Controls.Add(_ucHienTai);
        panelNoiDung.ResumeLayout();

        _maHienTai = ma;
        lblTieuDeTrang.Text = muc.TieuDe;

        KhoDichVu.NhatKy.GhiThaoTacQuanTri($"Mở màn hình \"{muc.TieuDe}\"", _phien);

        foreach (KeyValuePair<string, NavItemControl> cap in _navTheoMa)
        {
            cap.Value.DangChon = cap.Key == ma;
        }

        if (_navTheoMa.TryGetValue(ma, out NavItemControl? nav))
        {
            panelDieuHuong.CuonToi(nav.Top + panelDieuHuong.ViTriCuon, nav.Height);
        }

        _timKiem.Xoa();
    }

    private void TimKiemNhanh()
    {
        if (_ucHienTai is ITimKiemNhanh manHinh)
        {
            manHinh.TimKiem(_timKiem.TuKhoa);
        }
    }

    private void MoMenuTaiKhoan()
    {
        var menu = new ContextMenuStrip
        {
            Renderer = new TrinhDienMenu(),
            ShowImageMargin = false,
            Font = UiTheme.ChuThuong95,
            BackColor = UiTheme.NenChinh,
            Padding = new Padding(0, 4, 0, 4)
        };

        var tieuDe = new ToolStripMenuItem($"{_phien.TenHienThi} · {MoTa.TenVaiTro(_phien.VaiTro)}")
        {
            Enabled = false,
            Font = UiTheme.ChuDam9,
            ForeColor = UiTheme.ChuPhu,
            Padding = new Padding(12, 6, 12, 6)
        };

        var doiMatKhau = new ToolStripMenuItem("Đổi mật khẩu")
        {
            Padding = new Padding(12, 6, 12, 6)
        };
        doiMatKhau.Click += (_, _) => MoDoiMatKhau();

        var dangXuat = new ToolStripMenuItem("Đăng xuất")
        {
            ForeColor = UiTheme.Do,
            Padding = new Padding(12, 6, 12, 6)
        };
        dangXuat.Click += (_, _) => DangXuat();

        menu.Items.Add(tieuDe);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(doiMatKhau);
        menu.Items.Add(dangXuat);

        menu.Show(_nutTaiKhoan, new Point(_nutTaiKhoan.Width, _nutTaiKhoan.Height));
    }

    private void MoDoiMatKhau()
    {
        using var hopThoai = new FrmDoiMatKhau(_phien);
        hopThoai.ShowDialog(this);
    }

    private void DangXuat()
    {
        DialogResult traLoi = MessageBox.Show(
            this,
            "Bạn có chắc muốn đăng xuất khỏi NetMonitorPro?",
            "Xác nhận đăng xuất",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (traLoi != DialogResult.Yes)
        {
            return;
        }

        KhoDichVu.NhatKy.GhiSuKien(
            "Xác thực",
            $"{_phien.TenDangNhap} đăng xuất khỏi hệ thống",
            _phien.TenDangNhap,
            _phien.VaiTro,
            NhomNhatKy.DangNhapDangXuat);

        YeuCauDangXuat = true;
        Close();
    }

    /// <summary>Cập nhật badge cảnh báo ngay sau khi màn hình Cảnh báo xử lý một cảnh báo.</summary>
    public void LamMoiSoCanhBao() => CapNhatChuong();

    private void CapNhatChuong()
    {
        _nutChuong.SoLuong = KhoDichVu.GiamSat.SoCanhBaoChuaXuLy;
    }

    private void TimerTrangThai_Tick(object? sender, EventArgs e)
    {
        ThongTinMayChu mayChu = KhoDichVu.GiamSat.LayThongTinMayChu();
        _chiBao.DangChay = mayChu.DangChay;
        if (_ucHienTai is UcGhepNoiThietBi ghepNoi) ghepNoi.CapNhatMayChu(mayChu);
        if (_ucHienTai is UcCaiDatHeThong caiDat) caiDat.CapNhatMayChu(mayChu);
        if (!DichVuCapNhatTrucTiep.HienTai.DangKetNoi)
            (_ucHienTai as ICapNhatTrucTiep)?.KhiCoDuLieuMoi();
        CapNhatChuong();
    }

    /// <summary>Đồng bộ chu kỳ timer trạng thái với "Chu kỳ cập nhật Dashboard" trong Cài đặt hệ thống.</summary>
    private void CapNhatChuKyDashboard()
    {
        int giay = Math.Clamp(KhoDichVu.CauHinh.HienTai.ThuThap.ChuKyDashboardGiay, 1, 300);
        _timerTrangThai.Interval = giay * 1000;
    }

    /// <summary>
    /// Server vừa ghi dữ liệu mới: chuyển về UI thread rồi làm mới badge cảnh báo và
    /// màn hình đang mở (nếu màn hình đó hỗ trợ cập nhật trực tiếp).
    /// </summary>
    private void KhiCoDuLieuMoi(object? sender, EventArgs e)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        try
        {
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed)
                {
                    return;
                }

                CapNhatChuong();
                (_ucHienTai as ICapNhatTrucTiep)?.KhiCoDuLieuMoi();
            }));
        }
        catch (InvalidOperationException)
        {
            // Cửa sổ đang đóng — bỏ qua nhịp cập nhật cuối.
        }
    }

    private void CauHinh_ThayDoi(object? sender, EventArgs e) => CapNhatChuKyDashboard();

    /// <summary>
    /// Định tuyến lăn chuột về sidebar kể cả khi con trỏ nằm trên mục điều hướng,
    /// vì WinForms mặc định gửi WM_MOUSEWHEEL cho control đang giữ focus.
    /// </summary>
    private sealed class LocCuonChuot : IMessageFilter
    {
        private const int WmMouseWheel = 0x020A;

        private readonly PanelCuonMuot _panel;

        public LocCuonChuot(PanelCuonMuot panel)
        {
            _panel = panel;
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WmMouseWheel || !_panel.IsHandleCreated)
            {
                return false;
            }

            if (_panel.FindForm() is not { } form || !form.ContainsFocus)
            {
                return false;
            }

            long lp = m.LParam.ToInt64();
            var diem = new Point(
                unchecked((short)(lp & 0xFFFF)),
                unchecked((short)((lp >> 16) & 0xFFFF)));

            if (!_panel.RectangleToScreen(_panel.ClientRectangle).Contains(diem))
            {
                return false;
            }

            int delta = unchecked((short)((m.WParam.ToInt64() >> 16) & 0xFFFF));
            _panel.Cuon(delta);
            return true;
        }
    }
}
