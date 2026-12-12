using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Hoạt động người dùng: mỗi máy đang mở ứng dụng/cửa sổ nào, kèm dòng thời gian
/// các cửa sổ gần nhất. Chỉ đọc tên tiến trình và tiêu đề cửa sổ, không đọc nội dung.
/// </summary>
public partial class UcHoatDongNguoiDung : UcTrangCoBan, ITimKiemNhanh, ICapNhatTrucTiep
{
    private const int SoDongChiTietToiDa = 2000;

    private static readonly HashSet<string> TrinhDuyet = new(StringComparer.OrdinalIgnoreCase)
    {
        "chrome", "msedge", "firefox", "brave", "opera", "coc_coc", "vivaldi", "safari"
    };

    private static readonly HashSet<string> UngDungSoanThao = new(StringComparer.OrdinalIgnoreCase)
    {
        "winword", "excel", "powerpnt", "notepad", "notepad++", "wordpad", "soffice"
    };

    private static readonly HashSet<string> UngDungHop = new(StringComparer.OrdinalIgnoreCase)
    {
        "teams", "ms-teams", "zoom", "slack", "skype", "zalo", "discord"
    };

    private static readonly HashSet<string> UngDungLapTrinh = new(StringComparer.OrdinalIgnoreCase)
    {
        "code", "devenv", "rider64", "idea64", "pycharm64", "sublime_text"
    };

    private static readonly (string Khoa, string MoTa)[] TrangWeb =
    {
        ("youtube", "Xem YouTube"),
        ("netflix", "Xem Netflix"),
        ("tiktok", "Xem TikTok"),
        ("facebook", "Dùng Facebook"),
        ("messenger", "Trò chuyện Messenger"),
        ("zalo", "Trò chuyện Zalo"),
        ("discord", "Trò chuyện Discord"),
        ("teams", "Họp trên Teams"),
        ("gmail", "Kiểm tra Gmail"),
        ("outlook", "Kiểm tra Outlook"),
        ("google docs", "Làm việc trên Google Docs"),
        ("google sheets", "Làm việc trên Google Sheets"),
        ("google drive", "Làm việc trên Google Drive"),
        ("github", "Lập trình trên GitHub"),
        ("stack overflow", "Tra cứu Stack Overflow"),
        ("chatgpt", "Hỏi ChatGPT"),
        ("shopee", "Mua sắm trên Shopee"),
        ("google", "Tìm kiếm Google")
    };

    private static readonly (string Khoa, string MoTa)[] TrangWebNgan =
    {
        ("youtube", "YouTube"),
        ("netflix", "Netflix"),
        ("tiktok", "TikTok"),
        ("facebook", "Facebook"),
        ("messenger", "Messenger"),
        ("zalo", "Zalo"),
        ("discord", "Discord"),
        ("teams", "Teams"),
        ("gmail", "Gmail"),
        ("outlook", "Outlook"),
        ("google docs", "Google Docs"),
        ("google sheets", "Google Sheets"),
        ("google drive", "Google Drive"),
        ("github", "GitHub"),
        ("stack overflow", "Stack Overflow"),
        ("chatgpt", "ChatGPT"),
        ("shopee", "Shopee"),
        ("google", "Google")
    };

    private static readonly string[] HauToCuaSo =
    {
        " - Google Chrome", " - Microsoft Edge", " - Mozilla Firefox", " - Brave",
        " - Opera", " - Cốc Cốc", " - Vivaldi", " — Mozilla Firefox",
        " - Microsoft Word", " - Word", " - Microsoft Excel", " - Excel",
        " - Microsoft PowerPoint", " - PowerPoint", " - Microsoft Teams",
        " - Visual Studio Code", " - File Explorer", " - Notepad"
    };

    private readonly ComboBox _cboNguoiDung = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboKhoang = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtTuKhoa = new();
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Label _lblDem = new();
    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = 5000 };

    private readonly PhienNguoiDung? _phien;
    private IReadOnlyList<HoatDongNguoiDung> _tatCa = Array.Empty<HoatDongNguoiDung>();
    private IReadOnlyList<PhienHoatDongNguoiDung> _phienMay = Array.Empty<PhienHoatDongNguoiDung>();
    private HoatDongNguoiDung? _dangChon;
    private bool _dangTai;
    private bool _daGhiNhatKy;
    private DateTime _lanTaiTrucTiep = DateTime.MinValue;

    public UcHoatDongNguoiDung()
        : this(null)
    {
    }

    public UcHoatDongNguoiDung(PhienNguoiDung? phien)
        : base(
            "Hoạt động người dùng",
            "Mỗi máy đang mở ứng dụng/cửa sổ nào.")
    {
        _phien = phien;
        InitializeComponent();
        TaoDieuKhien();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        layoutChiTiet.RowStyles[0].Height = LogicalToDeviceUnits(24);
        layoutChiTiet.RowStyles[1].Height = LogicalToDeviceUnits(30);
        layoutChiTiet.RowStyles[2].Height = LogicalToDeviceUnits(22);

        _dongHo.Tick += (_, _) =>
        {
            if (Visible)
            {
                TaiLai(giuChon: true);
            }
        };
        _dongHo.Start();

        TaiLai(giuChon: false);

        if (!_daGhiNhatKy && _phien is not null)
        {
            _daGhiNhatKy = true;
            KhoDichVu.NhatKy.GhiSuKien(
                "Hoạt động người dùng",
                $"{_phien.TenDangNhap} xem hoạt động ứng dụng/cửa sổ của máy trạm",
                _phien.TenDangNhap,
                _phien.VaiTro,
                NhomNhatKy.ThongKeNhapLieu);
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _dongHo.Stop();
        _dongHo.Dispose();
        base.OnHandleDestroyed(e);
    }

    public void TimKiem(string tuKhoa)
    {
        string tuKhoaMoi = tuKhoa.Trim();
        if (!string.Equals(_txtTuKhoa.Text, tuKhoaMoi, StringComparison.Ordinal))
        {
            _txtTuKhoa.Text = tuKhoaMoi;
        }

        TaiLai(giuChon: true);
    }

    private void TaoDieuKhien()
    {
        _cboNguoiDung.Items.Add("Mọi người dùng");
        _cboNguoiDung.SelectedIndex = 0;
        _cboNguoiDung.SelectedIndexChanged += (_, _) =>
        {
            if (!_dangTai)
            {
                TaiLai(giuChon: true);
            }
        };
        _cboNguoiDung.Width = LogicalToDeviceUnits(120);
        _cboNguoiDung.Margin = new Padding(0, 3, 6, 4);
        thanhCongCu.Controls.Add(_cboNguoiDung);

        _cboKhoang.Items.AddRange(new object[] { "1 giờ", "24 giờ", "7 ngày", "30 ngày" });
        _cboKhoang.SelectedIndex = 1;
        _cboKhoang.SelectedIndexChanged += (_, _) =>
        {
            if (!_dangTai)
            {
                TaiLai(giuChon: true);
            }
        };
        _cboKhoang.Width = LogicalToDeviceUnits(80);
        _cboKhoang.Margin = new Padding(0, 3, 6, 4);
        thanhCongCu.Controls.Add(_cboKhoang);

        _txtTuKhoa.Width = LogicalToDeviceUnits(132);
        _txtTuKhoa.PlaceholderText = "Tìm máy, ứng dụng...";
        _txtTuKhoa.Margin = new Padding(0, 4, 6, 4);
        _txtTuKhoa.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiLai(giuChon: true);
            }
        };
        thanhCongCu.Controls.Add(_txtTuKhoa);

        _btnLamMoi.Size = new Size(LogicalToDeviceUnits(68), LogicalToDeviceUnits(36));
        _btnLamMoi.Margin = new Padding(0, 3, 6, 4);
        _btnLamMoi.Click += (_, _) =>
        {
            KhoDichVu.GiamSat.LamMoi();
            TaiLai(giuChon: true);
        };
        thanhCongCu.Controls.Add(_btnLamMoi);

        _lblDem.Font = UiTheme.ChuThuong9;
        _lblDem.ForeColor = UiTheme.ChuMo;
        _lblDem.AutoSize = true;
        _lblDem.Margin = new Padding(2, 10, 0, 4);
        thanhCongCu.Controls.Add(_lblDem);

        UiTheme.DinhDangBang(bangThietBi);
        string[] cotThietBi = { "Máy", "Đang làm" };
        string[] tenCot = { "MayNguoiDung", "DangLam" };
        int[] trongSo = { 220, 180 };
        for (int i = 0; i < cotThietBi.Length; i++)
        {
            int chiSo = bangThietBi.Columns.Add(tenCot[i], cotThietBi[i]);
            bangThietBi.Columns[chiSo].FillWeight = trongSo[i];
        }
        bangThietBi.CurrentCellChanged += BangThietBi_CurrentCellChanged;
        bangThietBi.CellFormatting += BangThietBi_CellFormatting;
        bangThietBi.CellToolTipTextNeeded += BangThietBi_CellToolTipTextNeeded;

        UiTheme.DinhDangBang(bangDongHoatDong);
        string[] cotDong = { "Lúc", "Đang làm gì", "Cửa sổ / tab" };
        string[] tenCotDong = { "ThoiGianDong", "DangLamDong", "CuaSoDong" };
        int[] trongSoDong = { 64, 190, 216 };
        for (int i = 0; i < cotDong.Length; i++)
        {
            int chiSo = bangDongHoatDong.Columns.Add(tenCotDong[i], cotDong[i]);
            bangDongHoatDong.Columns[chiSo].FillWeight = trongSoDong[i];
        }
        bangDongHoatDong.CellToolTipTextNeeded += BangDongHoatDong_CellToolTipTextNeeded;

        lblChiTiet.Text = "Chọn một thiết bị ở danh sách bên trái để xem hoạt động.";
        lblHoatDong.Text = "—";
        lblCuaSo.Text = string.Empty;
        _lblDem.Text = "0 máy";
    }

    private void TaiLai(bool giuChon)
    {
        (DateTime tu, DateTime den) = LayKhoang();
        _tatCa = KhoDichVu.GiamSat.LayHoatDongGanNhat(tu, den);
        _phienMay = KhoDichVu.GiamSat.LayPhienHoatDongNguoiDung();
        NapBoLocNguoiDung();

        DungBangThietBi(giuChon ? _dangChon?.MaThietBi : null);

        int dangHoatDong = _tatCa.Count(LaDangHoatDong);
        _lblDem.Text = $"{_tatCa.Count:N0} máy · {dangHoatDong:N0} hoạt động";
    }

    /// <summary>Server báo vừa ghi dữ liệu mới: làm mới danh sách, giữ dòng đang chọn.</summary>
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
        TaiLai(giuChon: true);
    }

    private void NapBoLocNguoiDung()
    {
        string? dangChon = _cboNguoiDung.SelectedItem as string;
        _dangTai = true;
        foreach (string taiKhoan in _phienMay
                     .Select(p => p.TaiKhoanWindows)
                     .Concat(_tatCa.Select(t => t.TaiKhoanWindows))
                     .Where(t => !string.IsNullOrWhiteSpace(t) && t != "—")
                     .Distinct(StringComparer.CurrentCultureIgnoreCase)
                     .OrderBy(t => t, StringComparer.CurrentCultureIgnoreCase))
        {
            if (!_cboNguoiDung.Items.Contains(taiKhoan))
            {
                _cboNguoiDung.Items.Add(taiKhoan);
            }
        }

        if (dangChon is not null && _cboNguoiDung.Items.Contains(dangChon))
        {
            _cboNguoiDung.SelectedItem = dangChon;
        }
        else if (_cboNguoiDung.SelectedIndex < 0)
        {
            _cboNguoiDung.SelectedIndex = 0;
        }
        _dangTai = false;
    }

    private void DungBangThietBi(string? maDangChon)
    {
        IEnumerable<HoatDongNguoiDung> nguon = LocDanhSach();
        int caoDong = Math.Max(LogicalToDeviceUnits(26), bangThietBi.Font.Height + LogicalToDeviceUnits(6));
        int chiSoChon = -1;

        _dangTai = true;
        bangThietBi.SuspendLayout();
        bangThietBi.Rows.Clear();
        foreach (HoatDongNguoiDung muc in nguon)
        {
            int chiSo = bangThietBi.Rows.Add(
                MayNguoiDung(muc),
                MoTaNgan(muc));
            bangThietBi.Rows[chiSo].Height = caoDong;
            bangThietBi.Rows[chiSo].Tag = muc;

            if (maDangChon is not null && string.Equals(muc.MaThietBi, maDangChon, StringComparison.Ordinal))
            {
                chiSoChon = chiSo;
            }
        }
        bangThietBi.ResumeLayout();
        bangThietBi.ClearSelection();

        if (bangThietBi.Rows.Count > 0)
        {
            if (chiSoChon < 0)
            {
                chiSoChon = 0;
            }

            bangThietBi.CurrentCell = bangThietBi.Rows[chiSoChon].Cells[0];
            bangThietBi.Rows[chiSoChon].Selected = true;
        }
        _dangTai = false;

        if (bangThietBi.Rows.Count == 0)
        {
            _dangChon = null;
            HienThiChiTietRong(_tatCa.Count == 0
                ? "Chưa có dữ liệu hoạt động — cập nhật client."
                : "Không có hoạt động nào khớp bộ lọc.");
            return;
        }

        _dangChon = bangThietBi.Rows[chiSoChon].Tag as HoatDongNguoiDung;
        TaiChiTiet();
    }

    private IEnumerable<HoatDongNguoiDung> LocDanhSach()
    {
        string? nguoiDung = _cboNguoiDung.SelectedIndex <= 0 ? null : _cboNguoiDung.SelectedItem as string;
        string tuKhoa = _txtTuKhoa.Text.Trim();

        return _tatCa.Where(t =>
            (nguoiDung is null
                || t.TaiKhoanWindows.Contains(nguoiDung, StringComparison.CurrentCultureIgnoreCase))
            && (tuKhoa.Length == 0
                || t.TenThietBi.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.TaiKhoanWindows.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || TenUngDung(t.TienTrinh).Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || MoTaHoatDong(t).Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.TieuDeCuaSo.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)));
    }

    private void BangThietBi_CurrentCellChanged(object? sender, EventArgs e)
    {
        if (_dangTai || bangThietBi.CurrentRow?.Tag is not HoatDongNguoiDung muc)
        {
            return;
        }

        if (_dangChon is not null && string.Equals(_dangChon.MaThietBi, muc.MaThietBi, StringComparison.Ordinal))
        {
            return;
        }

        _dangChon = muc;
        TaiChiTiet();
    }

    private void BangThietBi_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
    {
        if (e.RowIndex < 0 || bangThietBi.Rows[e.RowIndex].Tag is not HoatDongNguoiDung muc)
        {
            return;
        }

        e.ToolTipText = bangThietBi.Columns[e.ColumnIndex].Name == "DangLam"
            ? MoTaHoatDong(muc)
            : $"{muc.TenThietBi} · {HienThiNguoiDung(muc.TaiKhoanWindows)}";
    }

    private void TaiChiTiet()
    {
        if (_dangChon is null)
        {
            HienThiChiTietRong("Chọn một thiết bị ở danh sách bên trái để xem hoạt động.");
            return;
        }

        (DateTime tu, DateTime den) = LayKhoang();
        IReadOnlyList<HoatDongNguoiDung> ds = KhoDichVu.GiamSat.LayLichSuHoatDong(
            _dangChon.MaThietBi,
            tu,
            den,
            SoDongChiTietToiDa);

        HoatDongNguoiDung moiNhat = ds.Count > 0 ? ds[0] : _dangChon;
        lblChiTiet.Text = $"{_dangChon.TenThietBi} · {HienThiNguoiDung(_dangChon.TaiKhoanWindows)}";
        lblHoatDong.Text = MoTaHoatDong(moiNhat);

        string cuaSo = string.IsNullOrWhiteSpace(moiNhat.TieuDeCuaSo)
            ? "Không đọc được tiêu đề cửa sổ"
            : moiNhat.TieuDeCuaSo.Trim();
        lblCuaSo.Text = $"{cuaSo} · {ThoiGianNgan(moiNhat.ThoiDiem)} · {TrangThaiText(moiNhat)}";

        int caoDong = Math.Max(LogicalToDeviceUnits(26), bangDongHoatDong.Font.Height + LogicalToDeviceUnits(6));
        bangDongHoatDong.SuspendLayout();
        bangDongHoatDong.Rows.Clear();
        foreach (HoatDongNguoiDung muc in ds)
        {
            int chiSo = bangDongHoatDong.Rows.Add(
                muc.ThoiDiem.ToString("HH:mm"),
                MoTaHoatDong(muc),
                HienThiChuoi(muc.TieuDeCuaSo));
            bangDongHoatDong.Rows[chiSo].Height = caoDong;
            bangDongHoatDong.Rows[chiSo].Tag = muc;
        }
        bangDongHoatDong.ResumeLayout();
        bangDongHoatDong.ClearSelection();
    }

    private void BangDongHoatDong_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
    {
        if (e.RowIndex >= 0
            && bangDongHoatDong.Rows[e.RowIndex].Tag is HoatDongNguoiDung muc)
        {
            e.ToolTipText = $"{muc.ThoiDiem:HH:mm:ss dd/MM/yyyy} · {MoTaHoatDong(muc)}";
        }
    }

    private void HienThiChiTietRong(string thongBao)
    {
        lblChiTiet.Text = thongBao;
        lblHoatDong.Text = string.Empty;
        lblCuaSo.Text = string.Empty;
        bangDongHoatDong.Rows.Clear();
    }

    private void BangThietBi_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is not string || e.CellStyle is null
            || bangThietBi.Columns[e.ColumnIndex].Name != "DangLam"
            || e.RowIndex < 0
            || bangThietBi.Rows[e.RowIndex].Tag is not HoatDongNguoiDung muc)
        {
            return;
        }

        e.CellStyle.ForeColor = muc.IdleSeconds >= 300
            ? UiTheme.Cam
            : DateTime.Now - muc.ThoiDiem <= TimeSpan.FromMinutes(3)
                ? UiTheme.XanhLa
                : UiTheme.ChuMo;
        e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
    }

    private (DateTime Tu, DateTime Den) LayKhoang()
    {
        DateTime den = DateTime.Now;
        return _cboKhoang.SelectedIndex switch
        {
            0 => (den.AddHours(-1), den),
            2 => (den.AddDays(-7), den),
            3 => (den.AddDays(-30), den),
            _ => (den.AddHours(-24), den)
        };
    }

    private static string MayNguoiDung(HoatDongNguoiDung muc)
    {
        string nguoiDung = muc.TaiKhoanWindows.Trim();
        return string.IsNullOrWhiteSpace(nguoiDung) || nguoiDung == "—"
            ? muc.TenThietBi
            : $"{muc.TenThietBi} · {nguoiDung}";
    }

    private static string TenTienTrinh(string tienTrinh) =>
        string.IsNullOrWhiteSpace(tienTrinh)
            ? string.Empty
            : Path.GetFileNameWithoutExtension(tienTrinh.Trim());

    private static bool LaTrinhDuyet(string tienTrinh) => TrinhDuyet.Contains(TenTienTrinh(tienTrinh));

    private static string TenUngDung(string tienTrinh)
    {
        string ten = TenTienTrinh(tienTrinh);
        return ten.ToLowerInvariant() switch
        {
            "chrome" => "Google Chrome",
            "msedge" => "Microsoft Edge",
            "firefox" => "Mozilla Firefox",
            "brave" => "Brave",
            "opera" => "Opera",
            "coc_coc" => "Cốc Cốc",
            "vivaldi" => "Vivaldi",
            "safari" => "Safari",
            "winword" => "Microsoft Word",
            "excel" => "Microsoft Excel",
            "powerpnt" => "Microsoft PowerPoint",
            "outlook" => "Microsoft Outlook",
            "teams" or "ms-teams" => "Microsoft Teams",
            "code" => "Visual Studio Code",
            "devenv" => "Visual Studio",
            "explorer" => "File Explorer",
            "notepad" => "Notepad",
            "notepad++" => "Notepad++",
            "cmd" => "Command Prompt",
            "powershell" or "pwsh" => "PowerShell",
            "windowsterminal" => "Windows Terminal",
            "zalo" => "Zalo",
            "discord" => "Discord",
            "spotify" => "Spotify",
            "vlc" => "VLC",
            "acrobat" or "acrord32" => "Adobe Acrobat",
            "winrar" => "WinRAR",
            "taskmgr" => "Task Manager",
            "sqlservr" => "SQL Server",
            _ => ten
        };
    }

    private static string TenNgan(string tienTrinh)
    {
        string ten = TenTienTrinh(tienTrinh);
        return ten.ToLowerInvariant() switch
        {
            "chrome" => "Chrome",
            "msedge" => "Edge",
            "firefox" => "Firefox",
            "brave" => "Brave",
            "opera" => "Opera",
            "coc_coc" => "Cốc Cốc",
            "vivaldi" => "Vivaldi",
            "winword" => "Word",
            "excel" => "Excel",
            "powerpnt" => "PowerPoint",
            "outlook" => "Outlook",
            "teams" or "ms-teams" => "Teams",
            "code" => "VS Code",
            "devenv" => "Visual Studio",
            "explorer" => "Explorer",
            "notepad" => "Notepad",
            "powershell" or "pwsh" => "PowerShell",
            _ => TenUngDung(tienTrinh)
        };
    }

    private static string MoTaNgan(HoatDongNguoiDung muc)
    {
        string app = TenNgan(muc.TienTrinh);
        string ten = TenTienTrinh(muc.TienTrinh);
        string gon = RutGonTieuDe(muc.TieuDeCuaSo);

        if (LaTrinhDuyet(muc.TienTrinh))
        {
            string? trang = TimTrangWebNgan(gon);
            if (trang is not null)
            {
                return $"{trang} · {app}";
            }

            return gon.Length == 0 || LaTrangTrung(gon)
                ? $"Lướt web · {app}"
                : $"{Cat(gon, 20)} · {app}";
        }

        if (string.Equals(ten, "explorer", StringComparison.OrdinalIgnoreCase))
        {
            return gon.Length > 0 && !string.Equals(gon, "File Explorer", StringComparison.CurrentCultureIgnoreCase)
                ? $"Thư mục {Cat(gon, 16)}"
                : "Duyệt tệp";
        }

        return gon.Length == 0
            || string.Equals(gon, app, StringComparison.CurrentCultureIgnoreCase)
            || string.Equals(gon, TenUngDung(muc.TienTrinh), StringComparison.CurrentCultureIgnoreCase)
            ? app
            : $"{app} · {Cat(gon, 18)}";
    }

    private static string MoTaHoatDong(HoatDongNguoiDung muc) =>
        MoTaHoatDong(muc.TienTrinh, muc.TieuDeCuaSo);

    private static string MoTaHoatDong(string tienTrinh, string tieuDe)
    {
        string app = TenUngDung(tienTrinh);
        string ten = TenTienTrinh(tienTrinh);
        string gon = RutGonTieuDe(tieuDe);

        if (LaTrinhDuyet(tienTrinh))
        {
            string? trang = TimTrangWeb(gon);
            if (trang is not null)
            {
                return $"{trang} trên {app}";
            }

            if (gon.Length == 0 || LaTrangTrung(gon))
            {
                return $"Mở trang mới trên {app}";
            }

            return $"Mở \"{Cat(gon, 44)}\" trên {app}";
        }

        if (UngDungSoanThao.Contains(ten))
        {
            return gon.Length > 0 && !string.Equals(gon, app, StringComparison.CurrentCultureIgnoreCase)
                ? $"Soạn \"{Cat(gon, 44)}\" trong {app}"
                : $"Soạn thảo trong {app}";
        }

        if (UngDungHop.Contains(ten))
        {
            return gon.Length > 0 && !string.Equals(gon, app, StringComparison.CurrentCultureIgnoreCase)
                ? $"Họp/trò chuyện \"{Cat(gon, 40)}\" trên {app}"
                : $"Họp/trò chuyện trên {app}";
        }

        if (UngDungLapTrinh.Contains(ten))
        {
            return gon.Length > 0 && !string.Equals(gon, app, StringComparison.CurrentCultureIgnoreCase)
                ? $"Lập trình \"{Cat(gon, 40)}\" trong {app}"
                : $"Lập trình trong {app}";
        }

        if (string.Equals(ten, "explorer", StringComparison.OrdinalIgnoreCase))
        {
            return gon.Length > 0 && !string.Equals(gon, "File Explorer", StringComparison.CurrentCultureIgnoreCase)
                ? $"Mở thư mục \"{Cat(gon, 40)}\""
                : "Duyệt tệp trong File Explorer";
        }

        return gon.Length > 0 && !string.Equals(gon, app, StringComparison.CurrentCultureIgnoreCase)
            ? $"Làm việc \"{Cat(gon, 40)}\" trong {app}"
            : $"Dùng {app}";
    }

    private static string? TimTrangWebNgan(string tieuDe)
    {
        foreach ((string khoa, string moTa) in TrangWebNgan)
        {
            if (tieuDe.Contains(khoa, StringComparison.CurrentCultureIgnoreCase))
            {
                return moTa;
            }
        }

        return null;
    }

    private static string? TimTrangWeb(string tieuDe)
    {
        foreach ((string khoa, string moTa) in TrangWeb)
        {
            if (tieuDe.Contains(khoa, StringComparison.CurrentCultureIgnoreCase))
            {
                return moTa;
            }
        }

        return null;
    }

    private static string RutGonTieuDe(string? tieuDe)
    {
        string ketQua = (tieuDe ?? string.Empty).Trim();
        foreach (string hauTo in HauToCuaSo)
        {
            if (ketQua.EndsWith(hauTo, StringComparison.CurrentCultureIgnoreCase))
            {
                ketQua = ketQua[..^hauTo.Length].Trim();
                break;
            }
        }

        return ketQua;
    }

    private static bool LaTrangTrung(string tieuDe) =>
        string.Equals(tieuDe, "New Tab", StringComparison.CurrentCultureIgnoreCase)
        || string.Equals(tieuDe, "Trang mới", StringComparison.CurrentCultureIgnoreCase)
        || string.Equals(tieuDe, "About:blank", StringComparison.CurrentCultureIgnoreCase);

    private static bool LaDangHoatDong(HoatDongNguoiDung muc) =>
        TrangThaiText(muc) == "Đang hoạt động";

    private static string TrangThaiText(HoatDongNguoiDung muc)
    {
        if (muc.IdleSeconds >= 300)
        {
            return "Rời máy";
        }

        return DateTime.Now - muc.ThoiDiem <= TimeSpan.FromMinutes(3)
            ? "Đang hoạt động"
            : "Không hoạt động";
    }

    private static string ThoiGianNgan(DateTime thoiDiem)
    {
        TimeSpan daQua = DateTime.Now - thoiDiem;
        if (daQua < TimeSpan.FromMinutes(1))
        {
            return "vừa xong";
        }

        if (daQua < TimeSpan.FromHours(1))
        {
            return $"{daQua.Minutes} phút trước";
        }

        return thoiDiem.Date == DateTime.Today
            ? thoiDiem.ToString("HH:mm")
            : thoiDiem.ToString("HH:mm dd/MM");
    }

    private static string HienThiChuoi(string giaTri) =>
        string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri.Trim();

    private static string HienThiNguoiDung(string giaTri) =>
        string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri.Trim();

    private static string Cat(string giaTri, int doDai) =>
        giaTri.Length <= doDai ? giaTri : giaTri[..(doDai - 1)].TrimEnd() + "…";
}
