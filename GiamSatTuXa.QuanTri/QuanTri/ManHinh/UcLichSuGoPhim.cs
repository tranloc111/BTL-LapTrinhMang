using System.Text;
using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Lịch sử gõ phím: liệt kê từng máy có nội dung gõ phím, chọn một máy để xem
/// toàn bộ nội dung đã gõ theo cửa sổ/ứng dụng và thời gian. Không tự động làm mới.
/// </summary>
public partial class UcLichSuGoPhim : UcTrangCoBan, ITimKiemNhanh
{
    private const int SoDoanChiTietToiDa = 5000;

    private readonly TheChiSoNho[] _kpi = new TheChiSoNho[4];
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
    private bool _dangTai;
    private bool _daGhiNhatKy;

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
            Text = "Chọn một máy bên trái để xem toàn bộ nội dung đã gõ; dữ liệu lấy theo khoảng thời gian đang chọn.",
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

    private void TaiDanhSach(bool giuChon)
    {
        string? nguoiDung = _cboNguoiDung.SelectedIndex <= 0 ? null : _cboNguoiDung.SelectedItem as string;
        (DateTime tu, DateTime den) = LayKhoang();
        string tuKhoa = _txtTuKhoa.Text.Trim();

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
        string tuKhoa = _txtTuKhoa.Text.Trim();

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
            return;
        }

        txtNoiDung.Text = TaoVanBan(ds);
        txtNoiDung.SelectionStart = 0;
        txtNoiDung.SelectionLength = 0;
        _btnSaoChep.Enabled = true;

        DateTime dau = ds.Min(t => t.ThoiDiem);
        DateTime cuoi = ds.Max(t => t.ThoiDiem);
        _lblChiTietDem.Text = ds.Count >= SoDoanChiTietToiDa
            ? $"Từ {dau:HH:mm dd/MM} đến {cuoi:HH:mm dd/MM} · hiển thị {SoDoanChiTietToiDa:N0} đoạn gần nhất"
            : $"Từ {dau:HH:mm dd/MM} đến {cuoi:HH:mm dd/MM}";
    }

    private void HienThiChiTietRong(string thongBao)
    {
        lblChiTiet.Text = thongBao;
        txtNoiDung.Clear();
        _btnSaoChep.Enabled = false;
        _lblChiTietDem.Text = string.Empty;
    }

    /// <summary>
    /// Ghép các đoạn đã lưu thành một mạch nội dung dễ đọc: mỗi lần đổi cửa sổ/ứng dụng
    /// in một dòng tiêu đề, sau đó nối liền nội dung gõ của các đoạn cùng cửa sổ.
    /// </summary>
    private static string TaoVanBan(IReadOnlyList<NhatKyPhim> danhSach)
    {
        var boDem = new StringBuilder();
        string? nhomTruoc = null;

        foreach (NhatKyPhim doan in danhSach.OrderBy(t => t.ThoiDiem).ThenBy(t => t.Ma))
        {
            string nhom = doan.UngDung + "\u0001" + doan.TieuDeCuaSo;
            if (!string.Equals(nhom, nhomTruoc, StringComparison.Ordinal))
            {
                if (boDem.Length > 0)
                {
                    boDem.AppendLine();
                }

                boDem.Append("── ")
                    .Append(doan.ThoiDiem.ToString("HH:mm:ss dd/MM"))
                    .Append(" · ")
                    .Append(HienThiChuoi(doan.UngDung))
                    .Append(" · ")
                    .Append(HienThiChuoi(doan.TieuDeCuaSo))
                    .AppendLine(" ──");
                nhomTruoc = nhom;
            }

            boDem.Append(doan.NoiDung);
            if (doan.NoiDung.Length > 0)
            {
                char cuoi = doan.NoiDung[^1];
                if (cuoi != '\n' && cuoi != '\r')
                {
                    boDem.Append(' ');
                }
            }
        }

        return boDem.ToString().TrimEnd();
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
