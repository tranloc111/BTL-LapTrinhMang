using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Thông tin phần cứng theo từng nhóm: máy tính, CPU, RAM, ổ đĩa, GPU,
/// hệ điều hành, màn hình &amp; mạng và thiết bị ngoại vi.
/// </summary>
public partial class UcThongTinPhanCung : UcTrangCoBan, ITimKiemNhanh
{
    private readonly ComboBox _cboThietBi = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _lblTrangThai = new();
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly TableLayoutPanel _noiMayTinh = TaoNoiDong();
    private readonly TableLayoutPanel _noiCpu = TaoNoiDong();
    private readonly TableLayoutPanel _noiRam = TaoNoiDong();
    private readonly DataGridView _bangODia = new();
    private readonly TableLayoutPanel _noiGpu = TaoNoiDong();
    private readonly TableLayoutPanel _noiHeDieuHanh = TaoNoiDong();
    private readonly TableLayoutPanel _noiManHinh = TaoNoiDong();
    private readonly Label _noiNgoaiVien = new();
    private readonly TableLayoutPanel _noiGhiChu = TaoNoiDong();
    private IReadOnlyList<ThietBiChiTiet> _danhSach = Array.Empty<ThietBiChiTiet>();
    private int _soCot;

    public UcThongTinPhanCung()
        : base(
            "Thông tin phần cứng",
            "Cấu hình phần cứng và thông tin nhận dạng của từng máy trạm trong hệ thống.")
    {
        InitializeComponent();
        TaoBoChon();
        TaoLuoiThe();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        layoutGoc.RowStyles[0].Height = LogicalToDeviceUnits(58);
        panelThe.Resize += (_, _) => SapXepThe(ChonSoCot());
        SapXepThe(ChonSoCot());
        TaiLai();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (IsHandleCreated)
        {
            SapXepThe(ChonSoCot());
        }
    }

    public void TimKiem(string tuKhoa)
    {
        if (tuKhoa.Trim().Length == 0)
        {
            return;
        }

        int chiSo = -1;
        for (int i = 0; i < _danhSach.Count; i++)
        {
            ThietBiChiTiet t = _danhSach[i];
            if (t.TenHienThi.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.Ma.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.DiaChiIp.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.TenCpu.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase))
            {
                chiSo = i;
                break;
            }
        }

        if (chiSo >= 0)
        {
            _cboThietBi.SelectedIndex = chiSo;
        }
    }

    private void TaoBoChon()
    {
        _cboThietBi.Width = LogicalToDeviceUnits(240);
        _cboThietBi.Height = LogicalToDeviceUnits(34);
        _cboThietBi.Margin = new Padding(0, 5, 12, 0);
        _cboThietBi.SelectedIndexChanged += CboThietBi_SelectedIndexChanged;

        _lblTrangThai.Font = UiTheme.ChuDam9;
        _lblTrangThai.ForeColor = UiTheme.XanhLa;
        _lblTrangThai.AutoSize = true;
        _lblTrangThai.Margin = new Padding(0, 13, 8, 0);

        _btnLamMoi.Height = LogicalToDeviceUnits(40);
        _btnLamMoi.Width = LogicalToDeviceUnits(96);
        _btnLamMoi.Margin = new Padding(8, 4, 0, 0);
        _btnLamMoi.Click += BtnLamMoi_Click;

        flowChon.Controls.Add(_cboThietBi);
        flowChon.Controls.Add(_lblTrangThai);
        flowChon.Controls.Add(_btnLamMoi);
    }

    private void TaoLuoiThe()
    {
        UiTheme.DinhDangBang(_bangODia);
        _bangODia.Dock = DockStyle.Top;
        _bangODia.Height = LogicalToDeviceUnits(112);
        _bangODia.MinimumSize = new Size(0, LogicalToDeviceUnits(112));
        _bangODia.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        _bangODia.Columns.Add("Ten", "Ổ đĩa");
        _bangODia.Columns.Add("Tong", "Tổng");
        _bangODia.Columns.Add("DaDung", "Đã dùng");
        _bangODia.Columns.Add("Trong", "Trống");
        _bangODia.Columns["Ten"]!.FillWeight = 70;
        _bangODia.Columns["Tong"]!.FillWeight = 82;
        _bangODia.Columns["DaDung"]!.FillWeight = 82;
        _bangODia.Columns["Trong"]!.FillWeight = 88;

        _noiNgoaiVien.Font = UiTheme.ChuThuong9;
        _noiNgoaiVien.ForeColor = UiTheme.ChuChinh;
        _noiNgoaiVien.AutoSize = true;

        layoutThe.Controls.Add(TaoThe("Máy tính", "thietbi", UiTheme.XanhDam, _noiMayTinh));
        layoutThe.Controls.Add(TaoThe("CPU", "tainguyen", UiTheme.Xanh, _noiCpu));
        layoutThe.Controls.Add(TaoThe("RAM", "phan-cung", UiTheme.Tim, _noiRam));
        layoutThe.Controls.Add(TaoThe("Ổ đĩa", "phan-cung", UiTheme.Cam, _bangODia));
        layoutThe.Controls.Add(TaoThe("GPU", "man-hinh", UiTheme.XanhDam, _noiGpu));
        layoutThe.Controls.Add(TaoThe("Hệ điều hành", "maychu", UiTheme.Xanh, _noiHeDieuHanh));
        layoutThe.Controls.Add(TaoThe("Màn hình và mạng", "man-hinh", UiTheme.Tim, _noiManHinh));
        layoutThe.Controls.Add(TaoThe("Thiết bị ngoại vi", "ghepnoi", UiTheme.XanhLa, _noiNgoaiVien));
        layoutThe.Controls.Add(TaoThe("Nguồn & đồng bộ", "nhatky", UiTheme.ChuMo, _noiGhiChu));
        SapXepThe(ChonSoCot());
    }

    private int ChonSoCot()
    {
        int rong = layoutThe.ClientSize.Width;
        return rong >= LogicalToDeviceUnits(300) * 3 ? 3 : 2;
    }

    private void SapXepThe(int soCot)
    {
        int rong = panelThe.ClientSize.Width;
        if (rong > 0 && layoutThe.MaximumSize.Width != rong)
        {
            layoutThe.MaximumSize = new Size(rong, 0);
        }

        soCot = Math.Clamp(soCot, 1, 3);
        if (soCot == _soCot)
        {
            return;
        }

        _soCot = soCot;
        layoutThe.SuspendLayout();
        layoutThe.ColumnCount = soCot;
        layoutThe.ColumnStyles.Clear();
        layoutThe.RowStyles.Clear();
        for (int i = 0; i < soCot; i++)
        {
            layoutThe.ColumnStyles.Add(new ColumnStyle(
                SizeType.Percent,
                100F / soCot));
        }

        int soDong = (layoutThe.Controls.Count + soCot - 1) / soCot;
        layoutThe.RowCount = soDong;
        for (int i = 0; i < soDong; i++)
        {
            layoutThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        for (int i = 0; i < layoutThe.Controls.Count; i++)
        {
            Control the = layoutThe.Controls[i];
            bool cotCuoi = i % soCot == soCot - 1;
            the.Margin = new Padding(0, 0, cotCuoi ? 0 : 10, 10);
            layoutThe.SetCellPosition(
                the,
                new TableLayoutPanelCellPosition(i % soCot, i / soCot));
        }

        layoutThe.ResumeLayout(true);
    }

    private BoGocPanel TaoThe(string tieuDe, string khoa, Color mau, Control noiDung)
    {
        var the = new BoGocPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 10, 10),
            Padding = new Padding(14, 10, 14, 10)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = UiTheme.NenChinh
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(26)));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(28)));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(new BieuTuongIcon
        {
            Khoa = khoa,
            Mau = mau,
            MauNen = Color.FromArgb(26, mau),
            Size = new Size(LogicalToDeviceUnits(20), LogicalToDeviceUnits(20)),
            Dock = DockStyle.Fill
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Text = tieuDe,
            Font = UiTheme.ChuDam10,
            ForeColor = UiTheme.ChuChinh,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 1, 0);

        noiDung.Dock = noiDung.AutoSize ? DockStyle.Top : DockStyle.Fill;
        layout.SetColumnSpan(noiDung, 2);
        layout.Controls.Add(noiDung, 0, 1);
        the.Controls.Add(layout);
        return the;
    }

    private static TableLayoutPanel TaoNoiDong()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        return layout;
    }

    private void DatNoiDong(TableLayoutPanel layout, params (string Nhan, string GiaTri)[] cacDong)
    {
        layout.Controls.Clear();
        layout.RowStyles.Clear();
        layout.RowCount = cacDong.Length;

        for (int i = 0; i < cacDong.Length; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(22)));
        }

        for (int i = 0; i < cacDong.Length; i++)
        {
            (string nhan, string giaTri) = cacDong[i];
            layout.Controls.Add(new Label
            {
                Text = nhan,
                Font = UiTheme.ChuThuong85,
                ForeColor = UiTheme.ChuMo,
                AutoSize = false,
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, i);
            layout.Controls.Add(new Label
            {
                Text = giaTri,
                Font = UiTheme.ChuThuong9,
                ForeColor = UiTheme.ChuChinh,
                AutoSize = false,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            }, 1, i);
        }
    }

    private void TaiLai()
    {
        int chiSoCu = _cboThietBi.SelectedIndex;
        _danhSach = KhoDichVu.GiamSat.LayChiTietThietBi();

        _cboThietBi.Items.Clear();
        foreach (ThietBiChiTiet t in _danhSach)
        {
            _cboThietBi.Items.Add($"{t.TenHienThi} ({t.Ma})");
        }

        _cboThietBi.SelectedIndex = _danhSach.Count == 0
            ? -1
            : Math.Clamp(chiSoCu, 0, _danhSach.Count - 1);

        HienChiTiet(_cboThietBi.SelectedIndex >= 0 ? _danhSach[_cboThietBi.SelectedIndex] : null);
        lblCapNhat.Text = $"Dữ liệu phần cứng được đồng bộ lúc {DateTime.Now:HH:mm:ss} · {_danhSach.Count} thiết bị";
    }

    private void CboThietBi_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cboThietBi.SelectedIndex >= 0 && _cboThietBi.SelectedIndex < _danhSach.Count)
        {
            HienChiTiet(_danhSach[_cboThietBi.SelectedIndex]);
        }
    }

    private void HienChiTiet(ThietBiChiTiet? t)
    {
        if (t is null)
        {
            _lblTrangThai.Text = "Không có thiết bị";
            _lblTrangThai.ForeColor = UiTheme.ChuMo;
            return;
        }

        _lblTrangThai.Text = $"{t.Ma} · {Services.MoTa.TenTrangThai(t.TrangThai)}";
        _lblTrangThai.ForeColor = UiTheme.MauTheoTrangThai(Services.MoTa.TenTrangThai(t.TrangThai));

        var mayTinh = new List<(string, string)>
        {
            ("Tên máy tính", t.TenHienThi),
            ("Người dùng", ChuoiHoacChuaThuThap(t.NguoiDungWindows)),
            ("Mã thiết bị", t.Ma),
            ("Hệ điều hành", ChuoiHoacChuaThuThap(t.HeDieuHanh))
        };

        if (!string.Equals(t.TenMay, t.TenHienThi, StringComparison.Ordinal))
        {
            mayTinh.Insert(1, ("Tên máy Windows", t.TenMay));
        }

        DatNoiDong(_noiMayTinh, mayTinh.ToArray());

        DatNoiDong(_noiCpu,
            ("Tên bộ xử lý", ChuoiHoacChuaThuThap(t.TenCpu)),
            ("Số nhân", t.SoNhan > 0 ? t.SoNhan.ToString() : "Chưa thu thập"),
            ("Số luồng", t.SoLuong > 0 ? t.SoLuong.ToString() : "Chưa thu thập"),
            ("Tốc độ xử lý", t.TocDoGhz > 0 ? $"{t.TocDoGhz:0.0} GHz" : "Chưa thu thập"));

        bool coRam = t.TongRamGB > 0;
        int tyLeRam = coRam
            ? (int)Math.Clamp(Math.Round(t.RamDangDungGB * 100D / t.TongRamGB), 0, 100)
            : 0;

        DatNoiDong(_noiRam,
            ("Tổng dung lượng", coRam ? $"{t.TongRamGB:0} GB" : "Chưa thu thập"),
            ("Đang sử dụng", coRam ? $"{t.RamDangDungGB:0.0} GB" : "Chưa thu thập"),
            ("Còn trống", coRam ? $"{t.RamTrongGB:0.0} GB" : "Chưa thu thập"),
            ("Tỷ lệ sử dụng", coRam ? $"{tyLeRam}%" : "Chưa thu thập"));

        _bangODia.Rows.Clear();
        if (t.DanhSachODia.Count == 0)
        {
            _bangODia.Rows.Add("Chưa thu thập", "—", "—", "—");
        }
        else
        {
            foreach (ThongTinODia dia in t.DanhSachODia)
            {
                int chiSo = _bangODia.Rows.Add(
                    dia.Ten,
                    $"{dia.TongGB:0} GB",
                    $"{dia.DaDungGB:0} GB",
                    $"{dia.TrongGB:0} GB");
                _bangODia.Rows[chiSo].Height = LogicalToDeviceUnits(26);
            }
        }
        _bangODia.ClearSelection();

        DatNoiDong(_noiGpu,
            ("Tên card đồ họa", ChuoiHoacChuaThuThap(t.TenGpu)),
            ("Bộ nhớ đồ họa", t.BoNhoGpuMB is null ? "Không có/không thu thập" : $"{t.BoNhoGpuMB:0} MB"));

        DatNoiDong(_noiHeDieuHanh,
            ("Phiên bản Windows", ChuoiHoacChuaThuThap(t.PhienBanWindows)),
            ("Kiến trúc", ChuoiHoacChuaThuThap(t.KienTrucHeDieuHanh)),
            ("Ngày cài đặt", t.NgayCaiDat?.ToString("dd/MM/yyyy") ?? "Chưa thu thập được"));

        DatNoiDong(_noiManHinh,
            ("Độ phân giải", ChuoiHoacChuaThuThap(t.DoPhanGiai)),
            ("Số lượng màn hình", t.SoLuongManHinh > 0 ? t.SoLuongManHinh.ToString() : "Chưa thu thập"),
            ("Tên card mạng", ChuoiHoacChuaThuThap(t.TenCardMang)),
            ("Địa chỉ IP", ChuoiHoacChuaThuThap(t.DiaChiIp)));

        _noiNgoaiVien.Text = t.ThietBiNgoaiVien.Count == 0
            ? "Không phát hiện thiết bị ngoại vi."
            : string.Join("\n", t.ThietBiNgoaiVien.Select(x => "• " + x));

        DatNoiDong(_noiGhiChu,
            ("Nguồn dữ liệu", "Client Agent gửi qua máy chủ"),
            ("Đồng bộ gần nhất", t.ThoiGianGuiCuoi.ToString("HH:mm:ss dd/MM")),
            ("Chu kỳ thu thập", "60 giây/lần"),
            ("Mẫu tài nguyên", t.LichSuGui.Count == 0 ? "Chưa có" : $"{t.LichSuGui.Count} mẫu gần nhất"),
            ("Cảnh báo đã ghi", $"{t.LichSuCanhBao.Count} bản ghi"));
    }

    private static string ChuoiHoacChuaThuThap(string? giaTri) =>
        string.IsNullOrWhiteSpace(giaTri) || giaTri == "—" ? "Chưa thu thập" : giaTri;

    private void BtnLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        TaiLai();
    }
}
