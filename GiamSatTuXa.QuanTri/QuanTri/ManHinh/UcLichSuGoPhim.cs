using System.Runtime.InteropServices;
using System.Text;
using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Lịch sử gõ phím: liệt kê từng máy có nội dung gõ phím, chọn một máy để xem
/// toàn bộ nội dung đã gõ theo cửa sổ/ứng dụng và thời gian. Tự làm mới khi
/// Server ghi dữ liệu mới; đoạn mới nhất luôn nằm ở đầu.
/// </summary>
public partial class UcLichSuGoPhim : UcTrangCoBan, ITimKiemNhanh, ICapNhatTrucTiep
{
    private const int SoDoanChiTietToiDa = 5000;
    private const int EM_GETSCROLLPOS = 0x04DD;
    private const int EM_SETSCROLLPOS = 0x04DE;

    private static readonly TimeSpan NhipCapNhatToiThieu = TimeSpan.FromMilliseconds(300);

    private readonly TheChiSoNho[] _kpi = new TheChiSoNho[4];
    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = 1000 };
    private readonly ComboBox _cboNguoiDung = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboKhoang = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtTuKhoa = new();
    private readonly Button _btnTaiLai = UiTheme.TaoNutPhu("Tải lại");
    private readonly Button _btnSaoChep = UiTheme.TaoNutPhu("Sao chép");
    private readonly Label _lblDem = new();
    private readonly Label _lblChiTietDem = new();

    private readonly PhienNguoiDung? _phien;
    private IReadOnlyList<NhatKyPhimTheoThietBi> _danhSach = Array.Empty<NhatKyPhimTheoThietBi>();
    private NhatKyPhimTheoThietBi? _dangChon;
    private string? _maChiTietDangHien;
    private bool _dangTai;
    private bool _daGhiNhatKy;
    private string _tuKhoaDaApDung = string.Empty;
    private DateTime _lanTaiTrucTiep = DateTime.MinValue;

    public UcLichSuGoPhim()
        : this(null)
    {
    }

    public UcLichSuGoPhim(PhienNguoiDung? phien)
        : base(
            "Lịch sử gõ phím",
            "Chọn một thiết bị để xem toàn bộ nội dung đã gõ theo cửa sổ và thời gian.")
    {
        _phien = phien;

        InitializeComponent();
        TaoDieuKhien();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        layoutGoc.RowStyles[1].Height = LogicalToDeviceUnits(100);

        _dongHo.Tick += (_, _) =>
        {
            if (CoTheTaiTuDong())
            {
                TaiDanhSach(giuChon: true, apDungTuKhoa: false);
            }
        };
        _dongHo.Start();

        TaiDanhSach(giuChon: false);

        if (!_daGhiNhatKy && _phien is not null)
        {
            _daGhiNhatKy = true;
            KhoDichVu.NhatKy.GhiSuKien(
                "Lịch sử gõ phím",
                $"{_phien.TenDangNhap} xem nội dung gõ phím theo thiết bị",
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

    /// <summary>Server vừa ghi dữ liệu mới: làm mới danh sách và nội dung đang xem.</summary>
    public void KhiCoDuLieuMoi()
    {
        if (!CoTheTaiTuDong())
        {
            return;
        }

        DateTime bayGio = DateTime.UtcNow;
        if (bayGio - _lanTaiTrucTiep < NhipCapNhatToiThieu)
        {
            return;
        }

        _lanTaiTrucTiep = bayGio;
        TaiDanhSach(giuChon: true, apDungTuKhoa: false);
    }

    /// <summary>Không tự nạp lại khi trang đang ẩn.</summary>
    private bool CoTheTaiTuDong() => Visible && !IsDisposed;

    public void TimKiem(string tuKhoa)
    {
        string tuKhoaMoi = tuKhoa.Trim();
        if (!string.Equals(_txtTuKhoa.Text, tuKhoaMoi, StringComparison.Ordinal))
        {
            _txtTuKhoa.Text = tuKhoaMoi;
        }

        TaiDanhSach(giuChon: true);
    }

    private void TaoDieuKhien()
    {
        for (int i = 0; i < _kpi.Length; i++)
        {
            _kpi[i] = new TheChiSoNho
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, i == _kpi.Length - 1 ? 0 : LogicalToDeviceUnits(10), 0)
            };
            layoutThongKe.Controls.Add(_kpi[i], i, 0);
        }

        thanhCongCu.Controls.Add(TaoNhan("Người dùng"));
        _cboNguoiDung.Items.Add("Tất cả người dùng");
        foreach (PhienHoatDongNguoiDung phien in KhoDichVu.GiamSat.LayPhienHoatDongNguoiDung())
        {
            if (!_cboNguoiDung.Items.Contains(phien.TaiKhoanWindows))
            {
                _cboNguoiDung.Items.Add(phien.TaiKhoanWindows);
            }
        }
        _cboNguoiDung.SelectedIndex = 0;
        _cboNguoiDung.SelectedIndexChanged += (_, _) =>
        {
            if (!_dangTai)
            {
                TaiDanhSach(giuChon: true);
            }
        };
        ChuanHoaCombo(_cboNguoiDung, 170);
        thanhCongCu.Controls.Add(_cboNguoiDung);

        thanhCongCu.Controls.Add(TaoNhan("Khoảng"));
        _cboKhoang.Items.AddRange(new object[] { "1 giờ", "24 giờ", "7 ngày", "30 ngày" });
        _cboKhoang.SelectedIndex = 2;
        _cboKhoang.SelectedIndexChanged += (_, _) =>
        {
            if (!_dangTai)
            {
                TaiDanhSach(giuChon: true);
            }
        };
        ChuanHoaCombo(_cboKhoang, 110);
        thanhCongCu.Controls.Add(_cboKhoang);

        thanhCongCu.Controls.Add(TaoNhan("Từ khoá"));
        _txtTuKhoa.Width = LogicalToDeviceUnits(240);
        _txtTuKhoa.PlaceholderText = "Tìm trong nội dung, cửa sổ, ứng dụng...";
        _txtTuKhoa.Margin = new Padding(0, 4, 8, 4);
        _txtTuKhoa.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSach(giuChon: true);
            }
        };
        thanhCongCu.Controls.Add(_txtTuKhoa);

        _btnTaiLai.Size = new Size(LogicalToDeviceUnits(90), LogicalToDeviceUnits(36));
        _btnTaiLai.Margin = new Padding(0, 3, 10, 4);
        _btnTaiLai.Click += (_, _) =>
        {
            KhoDichVu.GiamSat.LamMoi();
            TaiDanhSach(giuChon: true);
        };
        thanhCongCu.Controls.Add(_btnTaiLai);

        _lblDem.Font = UiTheme.ChuThuong9;
        _lblDem.ForeColor = UiTheme.ChuMo;
        _lblDem.AutoSize = true;
        _lblDem.Margin = new Padding(6, 10, 0, 4);
        thanhCongCu.Controls.Add(_lblDem);

        thanhCongCu.SetFlowBreak(_lblDem, true);
        var ghiChuNgan = new Label
        {
            Text = "Chọn một máy bên trái để xem toàn bộ nội dung đã gõ; dữ liệu tự cập nhật khi có đoạn mới, mới nhất ở trên. Các đoạn liên tiếp trong cùng ứng dụng được viết liền, chuyển ứng dụng mới tách khối.",
            Font = UiTheme.ChuDam85,
            ForeColor = UiTheme.XanhDam,
            AutoSize = true,
            Margin = new Padding(0, 0, 12, 0)
        };
        thanhCongCu.Controls.Add(ghiChuNgan);

        UiTheme.DinhDangBang(bangThietBi);
        string[] tieuDe = { "Thiết bị", "Người dùng", "Đoạn", "Số phím", "Gần nhất" };
        int[] trongSo = { 140, 110, 55, 70, 105 };
        for (int i = 0; i < tieuDe.Length; i++)
        {
            int chiSo = bangThietBi.Columns.Add(tieuDe[i], tieuDe[i]);
            bangThietBi.Columns[chiSo].FillWeight = trongSo[i];
        }
        bangThietBi.CurrentCellChanged += BangThietBi_SelectionChanged;

        lblChiTiet.Text = "Chọn một thiết bị ở danh sách bên trái để xem nội dung đã gõ.";
        txtNoiDung.Font = new Font("Consolas", 10F);

        _btnSaoChep.Size = new Size(LogicalToDeviceUnits(100), LogicalToDeviceUnits(32));
        _btnSaoChep.Margin = new Padding(0, 0, 8, 0);
        _btnSaoChep.Enabled = false;
        _btnSaoChep.Click += BtnSaoChep_Click;
        thanhChiTiet.Controls.Add(_btnSaoChep);

        _lblChiTietDem.Font = UiTheme.ChuThuong9;
        _lblChiTietDem.ForeColor = UiTheme.ChuMo;
        _lblChiTietDem.AutoSize = true;
        _lblChiTietDem.Margin = new Padding(6, 7, 0, 0);
        thanhChiTiet.Controls.Add(_lblChiTietDem);
    }

    private void TaiDanhSach(bool giuChon, bool apDungTuKhoa = true)
    {
        string? nguoiDung = _cboNguoiDung.SelectedIndex <= 0 ? null : _cboNguoiDung.SelectedItem as string;
        (DateTime tu, DateTime den) = LayKhoang();
        if (apDungTuKhoa)
        {
            _tuKhoaDaApDung = _txtTuKhoa.Text.Trim();
        }

        string tuKhoa = _tuKhoaDaApDung;

        _danhSach = KhoDichVu.GiamSat.LayNhatKyPhimTheoThietBi(tu, den, tuKhoa.Length == 0 ? null : tuKhoa);
        if (nguoiDung is not null)
        {
            _danhSach = _danhSach
                .Where(t => t.TenNguoiDung.Contains(nguoiDung, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        string? maDangChon = giuChon ? _dangChon?.MaThietBi : null;
        CapNhatKpi();
        DungBangThietBi(maDangChon);

        _lblDem.Text = $"{_danhSach.Count:N0} thiết bị · cập nhật {DateTime.Now:HH:mm:ss}";
    }

    private void CapNhatKpi()
    {
        int tongDoan = _danhSach.Sum(t => t.SoDoan);
        int tongPhim = _danhSach.Sum(t => t.SoPhim);
        DateTime? ganNhat = _danhSach.Count == 0 ? null : _danhSach.Max(t => t.LanCuoi);

        _kpi[0].Dat("Thiết bị có dữ liệu", _danhSach.Count.ToString("N0"), "trong khoảng đã chọn", UiTheme.XanhDam);
        _kpi[1].Dat("Tổng đoạn gõ", tongDoan.ToString("N0"), "nội dung đã ghi nhận", UiTheme.Xanh);
        _kpi[2].Dat("Tổng số phím", tongPhim.ToString("N0"), "trên các đoạn đã lọc", UiTheme.Cam);
        _kpi[3].Dat(
            "Lần gõ gần nhất",
            ganNhat?.ToString("HH:mm dd/MM") ?? "—",
            ganNhat is null ? "chưa có dữ liệu" : "theo thời điểm ghi nhận",
            UiTheme.Tim);
    }

    private void DungBangThietBi(string? maDangChon)
    {
        int caoDong = Math.Max(LogicalToDeviceUnits(28), bangThietBi.Font.Height + LogicalToDeviceUnits(8));
        int chiSoChon = -1;

        _dangTai = true;
        bangThietBi.SuspendLayout();
        bangThietBi.Rows.Clear();
        foreach (NhatKyPhimTheoThietBi muc in _danhSach)
        {
            int chiSo = bangThietBi.Rows.Add(
                muc.TenThietBi,
                HienThiNguoiDung(muc.TenNguoiDung),
                muc.SoDoan.ToString("N0"),
                muc.SoPhim.ToString("N0"),
                muc.LanCuoi.ToString("HH:mm:ss dd/MM"));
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
            HienThiChiTietRong("Không có thiết bị nào có nội dung gõ phím trong khoảng đã chọn.");
            return;
        }

        _dangChon = bangThietBi.Rows[chiSoChon].Tag as NhatKyPhimTheoThietBi;
        TaiChiTiet();
    }

    private void BangThietBi_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dangTai || bangThietBi.CurrentRow?.Tag is not NhatKyPhimTheoThietBi muc)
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

    private void TaiChiTiet()
    {
        if (_dangChon is null)
        {
            HienThiChiTietRong("Chọn một thiết bị ở danh sách bên trái để xem nội dung đã gõ.");
            return;
        }

        string? nguoiDung = _cboNguoiDung.SelectedIndex <= 0 ? null : _cboNguoiDung.SelectedItem as string;
        (DateTime tu, DateTime den) = LayKhoang();
        string tuKhoa = _tuKhoaDaApDung;

        IReadOnlyList<NhatKyPhim> ds = KhoDichVu.GiamSat.LayNhatKyPhim(
            _dangChon.MaThietBi,
            tu,
            den,
            tuKhoa.Length == 0 ? null : tuKhoa,
            SoDoanChiTietToiDa);

        if (nguoiDung is not null)
        {
            ds = ds
                .Where(t => t.TenNguoiDung.Contains(nguoiDung, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        int tongPhim = ds.Sum(t => t.SoPhim);
        lblChiTiet.Text = $"{_dangChon.TenThietBi} · {ds.Count:N0} đoạn · {tongPhim:N0} phím";

        if (ds.Count == 0)
        {
            txtNoiDung.Clear();
            _btnSaoChep.Enabled = false;
            _lblChiTietDem.Text = "Chưa có dữ liệu trong khoảng đã chọn";
            _maChiTietDangHien = _dangChon.MaThietBi;
            return;
        }

        string vanBan = TaoVanBan(ds);
        bool cungMay = string.Equals(_maChiTietDangHien, _dangChon.MaThietBi, StringComparison.Ordinal);
        if (!string.Equals(txtNoiDung.Text, vanBan, StringComparison.Ordinal))
        {
            int chonBatDau = txtNoiDung.SelectionStart;
            int chonDai = txtNoiDung.SelectionLength;
            DiemCuon cuon = LayDiemCuon();

            txtNoiDung.Text = vanBan;
            if (cungMay && chonBatDau <= vanBan.Length)
            {
                txtNoiDung.Select(chonBatDau, Math.Min(chonDai, vanBan.Length - chonBatDau));
                DatDiemCuon(cuon);
            }
            else
            {
                txtNoiDung.SelectionStart = 0;
                txtNoiDung.SelectionLength = 0;
            }
        }

        _maChiTietDangHien = _dangChon.MaThietBi;
        _btnSaoChep.Enabled = true;

        DateTime dau = ds.Min(t => t.ThoiDiem);
        DateTime cuoi = ds.Max(t => t.ThoiDiem);
        _lblChiTietDem.Text = ds.Count >= SoDoanChiTietToiDa
            ? $"Từ {dau:HH:mm dd/MM} đến {cuoi:HH:mm dd/MM} · hiển thị {SoDoanChiTietToiDa:N0} đoạn gần nhất · mới nhất ở trên"
            : $"Từ {dau:HH:mm dd/MM} đến {cuoi:HH:mm dd/MM} · mới nhất ở trên";
    }

    private void HienThiChiTietRong(string thongBao)
    {
        lblChiTiet.Text = thongBao;
        txtNoiDung.Clear();
        _btnSaoChep.Enabled = false;
        _lblChiTietDem.Text = string.Empty;
        _maChiTietDangHien = null;
    }

    /// <summary>
    /// Ghép các đoạn đã lưu thành lịch sử dễ đọc: các đoạn liên tiếp trong cùng một
    /// ứng dụng được nối liền thành một khối; chỉ tách khối khi chuyển sang ứng dụng khác.
    /// Khối mới nhất đứng đầu, nội dung trong mỗi khối vẫn theo đúng thứ tự gõ.
    /// </summary>
    private static string TaoVanBan(IReadOnlyList<NhatKyPhim> danhSach)
    {
        var nhom = new List<NhomNoiDung>();
        NhomNoiDung? hienTai = null;

        foreach (NhatKyPhim doan in danhSach.OrderBy(t => t.ThoiDiem).ThenBy(t => t.Ma))
        {
            string ungDung = HienThiChuoi(doan.UngDung);
            if (hienTai is null
                || !string.Equals(hienTai.UngDung, ungDung, StringComparison.CurrentCultureIgnoreCase))
            {
                hienTai = new NhomNoiDung(ungDung, doan.ThoiDiem);
                nhom.Add(hienTai);
            }

            hienTai.Them(doan);
        }

        var boDem = new StringBuilder();
        for (int i = nhom.Count - 1; i >= 0; i--)
        {
            NhomNoiDung muc = nhom[i];
            if (boDem.Length > 0)
            {
                boDem.AppendLine();
            }

            boDem.Append("── ")
                .Append(muc.MoTaThoiGian())
                .Append(" · ")
                .Append(muc.UngDung);
            if (!string.IsNullOrWhiteSpace(muc.TieuDeCuaSo))
            {
                boDem.Append(" · ").Append(muc.TieuDeCuaSo);
            }

            boDem.AppendLine(" ──");
            boDem.AppendLine(muc.NoiDung.ToString().Trim());
        }

        return boDem.ToString().TrimEnd();
    }

    private sealed class NhomNoiDung
    {
        public NhomNoiDung(string ungDung, DateTime thoiDiem)
        {
            UngDung = ungDung;
            BatDau = thoiDiem;
            KetThuc = thoiDiem;
        }

        public string UngDung { get; }

        public DateTime BatDau { get; }

        public DateTime KetThuc { get; private set; }

        public string TieuDeCuaSo { get; private set; } = string.Empty;

        public StringBuilder NoiDung { get; } = new();

        public void Them(NhatKyPhim doan)
        {
            KetThuc = doan.ThoiDiem;
            if (!string.IsNullOrWhiteSpace(doan.TieuDeCuaSo))
            {
                TieuDeCuaSo = doan.TieuDeCuaSo.Trim();
            }

            if (NoiDung.Length > 0)
            {
                char cuoi = NoiDung[^1];
                if (cuoi != '\n' && cuoi != '\r' && cuoi != ' ')
                {
                    NoiDung.Append(' ');
                }
            }

            NoiDung.Append(doan.NoiDung);
        }

        public string MoTaThoiGian()
        {
            if (BatDau == KetThuc)
            {
                return KetThuc.ToString("HH:mm:ss dd/MM");
            }

            return BatDau.Date == KetThuc.Date
                ? $"{BatDau:HH:mm:ss} – {KetThuc:HH:mm:ss dd/MM}"
                : $"{BatDau:HH:mm:ss dd/MM} – {KetThuc:HH:mm:ss dd/MM}";
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DiemCuon
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr cuaSo, int thongDiep, IntPtr thamSo, ref DiemCuon duLieu);

    private DiemCuon LayDiemCuon()
    {
        var diem = new DiemCuon();
        if (txtNoiDung.IsHandleCreated)
        {
            SendMessage(txtNoiDung.Handle, EM_GETSCROLLPOS, IntPtr.Zero, ref diem);
        }

        return diem;
    }

    private void DatDiemCuon(DiemCuon diem)
    {
        if (txtNoiDung.IsHandleCreated && !txtNoiDung.IsDisposed)
        {
            SendMessage(txtNoiDung.Handle, EM_SETSCROLLPOS, IntPtr.Zero, ref diem);
        }
    }

    private static string HienThiChuoi(string giaTri) =>
        string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri.Trim();

    private static string HienThiNguoiDung(string giaTri) =>
        string.IsNullOrWhiteSpace(giaTri)
            ? "—"
            : giaTri.Replace(",", ", ", StringComparison.Ordinal).Trim();

    private void BtnSaoChep_Click(object? sender, EventArgs e)
    {
        if (txtNoiDung.TextLength == 0)
        {
            return;
        }

        try
        {
            Clipboard.SetText(txtNoiDung.Text);
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            // Clipboard có thể bị ứng dụng khác giữ; bỏ qua để không làm sập UI.
        }
    }

    private (DateTime Tu, DateTime Den) LayKhoang()
    {
        DateTime den = DateTime.Now;
        return _cboKhoang.SelectedIndex switch
        {
            0 => (den.AddHours(-1), den),
            1 => (den.AddHours(-24), den),
            3 => (den.AddDays(-30), den),
            _ => (den.AddDays(-7), den)
        };
    }

    private void ChuanHoaCombo(ComboBox combo, int chieuRong)
    {
        combo.Width = LogicalToDeviceUnits(chieuRong);
        combo.Height = LogicalToDeviceUnits(34);
        combo.Margin = new Padding(0, 3, 8, 4);
    }

    private static Label TaoNhan(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuDam85,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = true,
        Margin = new Padding(6, 12, 4, 4)
    };
}
