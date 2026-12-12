using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Giám sát tài nguyên theo thiết bị/nhóm: 8 thông số, biểu đồ đường GDI+,
/// lọc thời gian và bảng lịch sử có phân trang.
/// </summary>
public partial class UcGiamSatTaiNguyen : UcTrangCoBan, ICapNhatTrucTiep
{
    private sealed record DinhNghiaChiSo(
        string Nhan,
        string DonVi,
        Color Mau,
        string BieuTuong,
        Func<MauTaiNguyen, double> Chon,
        Func<MauTaiNguyen, string>? HienThi = null);

    private readonly DinhNghiaChiSo[] _danhSachChiSo =
    {
        new("CPU Usage", "%", UiTheme.Xanh, "tainguyen", m => m.Cpu),
        new("RAM Usage", "%", UiTheme.XanhLa, "phan-cung", m => m.Ram),
        new("Disk Usage", "%", UiTheme.Cam, "maychu", m => m.Disk),
        new("Disk Read", "MB/s", UiTheme.Tim, "thietbi", m => m.DocDiaMBs),
        new("Disk Write", "MB/s", UiTheme.XanhDam, "nhatky", m => m.GhiDiaMBs),
        new("Network Upload", "Mbps", UiTheme.Mau("#0EA5E9"), "tiendo", m => m.UploadMbps),
        new("Network Download", "Mbps", UiTheme.Mau("#7C3AED"), "ghepnoi", m => m.DownloadMbps),
        new("Uptime", "giờ", UiTheme.XanhLa, "baocao", m => m.Uptime.TotalHours,
            m => $"{m.Uptime.Days:0}d {m.Uptime.Hours:00}:{m.Uptime.Minutes:00}")
    };

    private readonly TheChiSoNho[] _cacThe;
    private readonly BieuDoNho[] _cacBieuDo;
    private readonly ComboBox _cboDoiTuong = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboKhoang = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtTu = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm dd/MM" };
    private readonly DateTimePicker _dtDen = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm dd/MM" };
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Label _lblTomTat = new();
    private readonly Button _btnTruoc = UiTheme.TaoNutPhu("Trước");
    private readonly Button _btnSau = UiTheme.TaoNutPhu("Sau");
    private readonly Label _lblTrang = new();
    private readonly ComboBox _cboSoDong = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private DateTime _lanTaiTrucTiep = DateTime.MinValue;
    private IReadOnlyList<MauTaiNguyen> _duLieu = Array.Empty<MauTaiNguyen>();
    private int _trang = 1;

    public UcGiamSatTaiNguyen()
        : base(
            "Giám sát tài nguyên",
            "CPU, RAM, đĩa, băng thông mạng và uptime theo thời gian thực với lịch sử đã lưu trữ.")
    {
        _cacThe = new TheChiSoNho[_danhSachChiSo.Length];
        _cacBieuDo = new BieuDoNho[_danhSachChiSo.Length];

        InitializeComponent();
        TaoDieuKhien();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // RowStyle tuyệt đối không tự scale khi UC dựng lúc chạy.
        layoutGoc.RowStyles[1].Height = LogicalToDeviceUnits(170);
        TaiLai();
    }

    private void TaoDieuKhien()
    {
        thanhLoc.Padding = new Padding(0, 0, 0, 6);

        _cboDoiTuong.Items.Add("Tất cả thiết bị");
        foreach (ThietBi thietBi in KhoDichVu.GiamSat.LayThietBi())
        {
            _cboDoiTuong.Items.Add($"D:{thietBi.Ma} · {thietBi.Ten}");
        }

        foreach (NhomThietBi nhom in KhoDichVu.GiamSat.LayNhomThietBi())
        {
            _cboDoiTuong.Items.Add($"N:{nhom.Ma} · {nhom.Ten}");
        }

        _cboDoiTuong.SelectedIndex = 0;
        _cboKhoang.Items.AddRange(new object[] { "1 giờ", "6 giờ", "24 giờ", "7 ngày", "Tùy chỉnh" });
        _cboKhoang.SelectedIndex = 2;

        _dtTu.Value = DateTime.Now.AddHours(-1);
        _dtDen.Value = DateTime.Now;
        _dtTu.Visible = false;
        _dtDen.Visible = false;

        ChuanHoaCombo(_cboDoiTuong, 250);
        ChuanHoaCombo(_cboKhoang, 110);
        _dtTu.Width = LogicalToDeviceUnits(122);
        _dtTu.Height = LogicalToDeviceUnits(34);
        _dtTu.Margin = new Padding(0, 3, 8, 4);
        _dtDen.Width = LogicalToDeviceUnits(122);
        _dtDen.Height = LogicalToDeviceUnits(34);
        _dtDen.Margin = new Padding(0, 3, 8, 4);

        _btnLamMoi.Size = new Size(LogicalToDeviceUnits(90), LogicalToDeviceUnits(40));
        _btnLamMoi.Margin = new Padding(0, 2, 8, 4);
        _btnLamMoi.Click += BtnLamMoi_Click;

        _lblTomTat.Font = UiTheme.ChuThuong85;
        _lblTomTat.ForeColor = UiTheme.ChuMo;
        _lblTomTat.AutoSize = true;
        _lblTomTat.Margin = new Padding(4, 12, 0, 4);

        thanhLoc.Controls.Add(TaoNhan("Đối tượng"));
        thanhLoc.Controls.Add(_cboDoiTuong);
        thanhLoc.Controls.Add(TaoNhan("Khoảng"));
        thanhLoc.Controls.Add(_cboKhoang);
        thanhLoc.SetFlowBreak(_cboKhoang, true);
        thanhLoc.Controls.Add(_dtTu);
        thanhLoc.Controls.Add(_dtDen);
        thanhLoc.Controls.Add(_btnLamMoi);
        thanhLoc.Controls.Add(_lblTomTat);

        _cboKhoang.SelectedIndexChanged += CboKhoang_SelectedIndexChanged;
        _cboDoiTuong.SelectedIndexChanged += (_, _) => TaiLai();

        for (int i = 0; i < _danhSachChiSo.Length; i++)
        {
            var the = new TheChiSoNho
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(
                    0,
                    i < 4 ? 0 : LogicalToDeviceUnits(10),
                    i % 4 == 3 ? 0 : LogicalToDeviceUnits(10),
                    0)
            };
            _cacThe[i] = the;
            layoutChiSo.Controls.Add(the, i % 4, i / 4);

            var bieuDo = new BieuDoNho
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(
                    i % 4 == 3 ? 0 : LogicalToDeviceUnits(6),
                    i < 4 ? 0 : LogicalToDeviceUnits(6),
                    i % 4 == 3 ? 0 : LogicalToDeviceUnits(6),
                    0)
            };
            _cacBieuDo[i] = bieuDo;
            layoutBieuDo.Controls.Add(bieuDo, i % 4, i / 4);
        }

        UiTheme.DinhDangBang(bangLichSu);
        string[] tieuDe =
        {
            "Thời gian", "Thiết bị", "CPU (%)", "RAM (%)", "Ổ đĩa (%)",
            "Đọc đĩa (MB/s)", "Ghi đĩa (MB/s)", "Upload (Mbps)", "Download (Mbps)", "Uptime"
        };
        int[] trongSo = { 115, 125, 55, 55, 55, 80, 80, 80, 90, 80 };
        for (int i = 0; i < tieuDe.Length; i++)
        {
            int chiSo = bangLichSu.Columns.Add(tieuDe[i], tieuDe[i]);
            bangLichSu.Columns[chiSo].FillWeight = trongSo[i];
        }

        _btnTruoc.Size = new Size(LogicalToDeviceUnits(76), LogicalToDeviceUnits(34));
        _btnTruoc.Margin = new Padding(0, 4, 8, 0);
        _btnTruoc.Click += BtnTruoc_Click;
        _btnSau.Size = new Size(LogicalToDeviceUnits(76), LogicalToDeviceUnits(34));
        _btnSau.Margin = new Padding(0, 4, 8, 0);
        _btnSau.Click += BtnSau_Click;

        _lblTrang.Font = UiTheme.ChuDam9;
        _lblTrang.ForeColor = UiTheme.ChuPhu;
        _lblTrang.AutoSize = true;
        _lblTrang.Margin = new Padding(8, 11, 16, 0);

        _cboSoDong.Items.AddRange(new object[] { 20, 50, 100 });
        _cboSoDong.SelectedIndex = 0;
        _cboSoDong.Width = LogicalToDeviceUnits(70);
        _cboSoDong.Height = LogicalToDeviceUnits(34);
        _cboSoDong.Margin = new Padding(0, 4, 0, 0);
        _cboSoDong.SelectedIndexChanged += (_, _) => { _trang = 1; DungBang(); };

        thanhPhanTrang.Controls.Add(_btnTruoc);
        thanhPhanTrang.Controls.Add(_lblTrang);
        thanhPhanTrang.Controls.Add(_btnSau);
        thanhPhanTrang.Controls.Add(TaoNhan("Dòng/trang"));
        thanhPhanTrang.Controls.Add(_cboSoDong);
    }

    private ComboBox ChuanHoaCombo(ComboBox combo, int chieuRong)
    {
        combo.Width = LogicalToDeviceUnits(chieuRong);
        combo.Height = LogicalToDeviceUnits(34);
        combo.Margin = new Padding(0, 3, 8, 4);
        return combo;
    }

    private static Label TaoNhan(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuDam85,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = true,
        Margin = new Padding(6, 12, 4, 4)
    };

    private void CboKhoang_SelectedIndexChanged(object? sender, EventArgs e)
    {
        bool tuyChinh = _cboKhoang.SelectedIndex == 4;
        _dtTu.Visible = tuyChinh;
        _dtDen.Visible = tuyChinh;
        if (tuyChinh)
        {
            _dtTu.Value = DateTime.Now.AddHours(-12);
            _dtDen.Value = DateTime.Now;
        }

        TaiLai();
    }

    private (string? Ma, string? Nhom) LayDoiTuong()
    {
        string? giaTri = _cboDoiTuong.SelectedItem as string;
        if (giaTri is null || giaTri == "Tất cả thiết bị")
        {
            return (null, null);
        }

        return giaTri.StartsWith("D:", StringComparison.Ordinal)
            ? (giaTri[2..].Split(" · ")[0], null)
            : (null, giaTri[2..].Split(" · ")[0]);
    }

    private (DateTime Tu, DateTime Den) LayKhoangThoiGian()
    {
        if (_cboKhoang.SelectedIndex == 4)
        {
            DateTime tu = _dtTu.Value;
            DateTime den = _dtDen.Value;
            return tu <= den ? (tu, den) : (den, tu);
        }

        DateTime ketThuc = DateTime.Now;
        return _cboKhoang.SelectedIndex switch
        {
            0 => (ketThuc.AddHours(-1), ketThuc),
            1 => (ketThuc.AddHours(-6), ketThuc),
            3 => (ketThuc.AddDays(-7), ketThuc),
            _ => (ketThuc.AddHours(-24), ketThuc)
        };
    }

    private void BtnLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        TaiLai();
    }

    private void TaiLai(bool giuTrang = false)
    {
        (string? ma, string? nhom) = LayDoiTuong();
        (DateTime tu, DateTime den) = LayKhoangThoiGian();
        _duLieu = KhoDichVu.GiamSat.LayMauTaiNguyen(ma, nhom, tu, den);
        _lblTomTat.Text = $"{_duLieu.Count} mẫu · {tu:HH:mm dd/MM} → {den:HH:mm dd/MM}";

        MauTaiNguyen? moiNhat = _duLieu.FirstOrDefault();
        if (moiNhat is null)
        {
            for (int i = 0; i < _danhSachChiSo.Length; i++)
            {
                _cacThe[i].Dat(_danhSachChiSo[i].Nhan, "—", "Không có dữ liệu", UiTheme.ChuMo);
                _cacBieuDo[i].DatDuLieu(Array.Empty<double>(), Array.Empty<DateTime>(), _danhSachChiSo[i].Nhan, _danhSachChiSo[i].DonVi, _danhSachChiSo[i].Mau);
            }
        }
        else
        {
            IReadOnlyList<MauTaiNguyen> theoThoiGian = _duLieu.OrderBy(m => m.ThoiGian).ToList();
            IReadOnlyList<MauTaiNguyen> mauVe = GopMau(theoThoiGian, 240);

            for (int i = 0; i < _danhSachChiSo.Length; i++)
            {
                DinhNghiaChiSo dinhNghia = _danhSachChiSo[i];
                double giaTri = dinhNghia.Chon(moiNhat);
                string chuGiaTri = dinhNghia.HienThi is null
                    ? $"{giaTri:0.0}{dinhNghia.DonVi}"
                    : dinhNghia.HienThi(moiNhat);
                double trungBinh = theoThoiGian.Average(dinhNghia.Chon);
                string chuPhu = dinhNghia.HienThi is null
                    ? $"TB {trungBinh:0.0} {dinhNghia.DonVi}"
                    : "Thời gian chạy liên tục";

                _cacThe[i].Dat(dinhNghia.Nhan, chuGiaTri, chuPhu, dinhNghia.Mau);
                _cacBieuDo[i].DatDuLieu(
                    mauVe.Select(dinhNghia.Chon).ToList(),
                    mauVe.Select(m => m.ThoiGian).ToList(),
                    dinhNghia.Nhan,
                    dinhNghia.DonVi,
                    dinhNghia.Mau);
            }
        }

        if (!giuTrang)
        {
            _trang = 1;
        }

        DungBang();
    }

    /// <summary>
    /// Server báo vừa ghi dữ liệu mới: làm mới số liệu và biểu đồ, giữ nguyên trang
    /// hiện tại. Giới hạn 2 giây/lần để truy vấn khoảng thời gian dài không bị dồn dập.
    /// </summary>
    public void KhiCoDuLieuMoi()
    {
        if (!Visible || IsDisposed)
        {
            return;
        }

        DateTime bayGio = DateTime.UtcNow;
        if (bayGio - _lanTaiTrucTiep < TimeSpan.FromSeconds(2))
        {
            return;
        }

        _lanTaiTrucTiep = bayGio;
        TaiLai(giuTrang: true);
    }

    private static IReadOnlyList<MauTaiNguyen> GopMau(IReadOnlyList<MauTaiNguyen> nguon, int toiDa)
    {
        if (nguon.Count <= toiDa)
        {
            return nguon;
        }

        var ketQua = new List<MauTaiNguyen>(toiDa);
        for (int i = 0; i < toiDa; i++)
        {
            int chiSo = (int)Math.Round(i * (nguon.Count - 1D) / (toiDa - 1D));
            ketQua.Add(nguon[chiSo]);
        }

        return ketQua;
    }

    private void DungBang()
    {
        int soDong = (int)_cboSoDong.SelectedItem!;
        int tongTrang = Math.Max(1, (int)Math.Ceiling(_duLieu.Count / (double)soDong));
        _trang = Math.Clamp(_trang, 1, tongTrang);

        int caoDong = Math.Max(LogicalToDeviceUnits(28), bangLichSu.Font.Height + LogicalToDeviceUnits(8));
        bangLichSu.SuspendLayout();
        bangLichSu.Rows.Clear();

        foreach (MauTaiNguyen mau in _duLieu.Skip((_trang - 1) * soDong).Take(soDong))
        {
            int chiSo = bangLichSu.Rows.Add(
                mau.ThoiGian.ToString("HH:mm:ss dd/MM"),
                mau.MaThietBi,
                $"{mau.Cpu:0.0}",
                $"{mau.Ram:0.0}",
                $"{mau.Disk:0.0}",
                $"{mau.DocDiaMBs:0.0}",
                $"{mau.GhiDiaMBs:0.0}",
                $"{mau.UploadMbps:0.0}",
                $"{mau.DownloadMbps:0.0}",
                $"{mau.Uptime.Days:0}d {mau.Uptime.Hours:00}:{mau.Uptime.Minutes:00}");
            bangLichSu.Rows[chiSo].Height = caoDong;
        }

        bangLichSu.ResumeLayout();
        bangLichSu.ClearSelection();
        _lblTrang.Text = $"Trang {_trang}/{tongTrang} · {_duLieu.Count} mẫu";
        _btnTruoc.Enabled = _trang > 1;
        _btnSau.Enabled = _trang < tongTrang;
    }

    private void BtnTruoc_Click(object? sender, EventArgs e)
    {
        _trang--;
        DungBang();
    }

    private void BtnSau_Click(object? sender, EventArgs e)
    {
        _trang++;
        DungBang();
    }
}
