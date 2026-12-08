using System.Drawing.Printing;
using System.Net;
using System.Text;
using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Báo cáo tổng hợp theo thiết bị/nhóm/khoảng thời gian/loại dữ liệu.
/// Xuất Excel (.xls dạng bảng HTML tương thích Excel), CSV và in qua PrintPreviewDocument.
/// </summary>
public partial class UcBaoCao : UcTrangCoBan
{
    private readonly TheChiSoNho[] _kpi = new TheChiSoNho[3];
    private readonly BieuDoDuong _bieuDoTaiNguyen = new();
    private readonly BieuDoNho _bieuDoOnline = new();
    private readonly BieuDoNho _bieuDoCanhBao = new();
    private readonly ComboBox _cboThietBi = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboNhom = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboKhoang = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboLoai = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Button _btnExcel = UiTheme.TaoNutPhu("Xuất Excel");
    private readonly Button _btnCsv = UiTheme.TaoNutPhu("Xuất CSV");
    private readonly Button _btnIn = UiTheme.TaoNutPhu("In báo cáo");
    private readonly Label _lblDem = new();
    private IReadOnlyList<MauTaiNguyen> _mau = Array.Empty<MauTaiNguyen>();
    private string[] _cotHienTai = Array.Empty<string>();
    private List<string[]> _hang = new();
    private int _dongIn;

    public UcBaoCao()
        : base(
            "Báo cáo",
            "Tổng hợp tài nguyên, cảnh báo và hoạt động theo thiết bị/nhóm; xuất Excel, CSV hoặc in.")
    {
        InitializeComponent();
        TaoDieuKhien();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        layoutGoc.RowStyles[1].Height = LogicalToDeviceUnits(100);
        TaiLai();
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

        _bieuDoTaiNguyen.Dock = DockStyle.Fill;
        _bieuDoOnline.Dock = DockStyle.Fill;
        _bieuDoCanhBao.Dock = DockStyle.Fill;
        layoutBieuDo.Controls.Add(_bieuDoTaiNguyen, 0, 0);
        layoutBieuDo.Controls.Add(_bieuDoOnline, 1, 0);
        layoutBieuDo.Controls.Add(_bieuDoCanhBao, 2, 0);

        thanhCongCu.Controls.Add(TaoNhan("Thiết bị"));
        _cboThietBi.Items.Add("Tất cả thiết bị");
        foreach (ThietBiChiTiet thietBi in KhoDichVu.GiamSat.LayChiTietThietBi())
        {
            _cboThietBi.Items.Add(thietBi.TenHienThi);
        }
        _cboThietBi.SelectedIndex = 0;
        _cboThietBi.SelectedIndexChanged += (_, _) => TaiLai();
        ChuanHoaCombo(_cboThietBi, 185);
        thanhCongCu.Controls.Add(_cboThietBi);

        thanhCongCu.Controls.Add(TaoNhan("Nhóm"));
        _cboNhom.Items.Add("Tất cả nhóm");
        foreach (NhomThietBi nhom in KhoDichVu.GiamSat.LayNhomThietBi())
        {
            _cboNhom.Items.Add(nhom.Ten);
        }
        _cboNhom.SelectedIndex = 0;
        _cboNhom.SelectedIndexChanged += (_, _) => TaiLai();
        ChuanHoaCombo(_cboNhom, 130);
        thanhCongCu.Controls.Add(_cboNhom);

        thanhCongCu.Controls.Add(TaoNhan("Khoảng"));
        _cboKhoang.Items.AddRange(new object[] { "1 giờ", "24 giờ", "7 ngày" });
        _cboKhoang.SelectedIndex = 1;
        _cboKhoang.SelectedIndexChanged += (_, _) => TaiLai();
        ChuanHoaCombo(_cboKhoang, 96);
        thanhCongCu.Controls.Add(_cboKhoang);

        thanhCongCu.Controls.Add(TaoNhan("Loại"));
        _cboLoai.Items.AddRange(new object[] { "Tài nguyên", "Cảnh báo", "Hoạt động" });
        _cboLoai.SelectedIndex = 0;
        _cboLoai.SelectedIndexChanged += (_, _) => TaiLai();
        ChuanHoaCombo(_cboLoai, 110);
        thanhCongCu.Controls.Add(_cboLoai);

        ChuanHoaNut(_btnLamMoi, 90);
        _btnLamMoi.Click += BtnLamMoi_Click;
        thanhCongCu.Controls.Add(_btnLamMoi);

        thanhCongCu.SetFlowBreak(_cboLoai, true);
        ChuanHoaNut(_btnExcel, 110);
        _btnExcel.Click += BtnExcel_Click;
        thanhCongCu.Controls.Add(_btnExcel);

        ChuanHoaNut(_btnCsv, 100);
        _btnCsv.Click += BtnCsv_Click;
        thanhCongCu.Controls.Add(_btnCsv);

        ChuanHoaNut(_btnIn, 110);
        _btnIn.Click += BtnIn_Click;
        thanhCongCu.Controls.Add(_btnIn);

        _btnExcel.Enabled = _btnCsv.Enabled = _btnIn.Enabled = QuyenHan.XuatBaoCao(VaiTro.Admin);

        _lblDem.Font = UiTheme.ChuThuong9;
        _lblDem.ForeColor = UiTheme.ChuMo;
        _lblDem.AutoSize = true;
        _lblDem.Margin = new Padding(8, 12, 0, 4);
        thanhCongCu.Controls.Add(_lblDem);

        UiTheme.DinhDangBang(bangTongHop);
    }

    private void ChuanHoaCombo(ComboBox combo, int chieuRong)
    {
        combo.Width = LogicalToDeviceUnits(chieuRong);
        combo.Height = LogicalToDeviceUnits(34);
        combo.Margin = new Padding(0, 3, 8, 4);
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

    private (string? TenMay, string? TenNhom, DateTime Tu, DateTime Den) LayLoc()
    {
        string? tenMay = _cboThietBi.SelectedIndex <= 0 ? null : _cboThietBi.SelectedItem as string;
        string? tenNhom = _cboNhom.SelectedIndex <= 0 ? null : _cboNhom.SelectedItem as string;
        DateTime den = DateTime.Now;
        DateTime tu = _cboKhoang.SelectedIndex switch
        {
            0 => den.AddHours(-1),
            2 => den.AddDays(-7),
            _ => den.AddHours(-24)
        };
        return (tenMay, tenNhom, tu, den);
    }

    private void BtnLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        TaiLai();
    }

    private void TaiLai()
    {
        (string? tenMay, string? tenNhom, DateTime tu, DateTime den) = LayLoc();
        ThietBiChiTiet? thietBi = KhoDichVu.GiamSat.LayChiTietThietBi()?.FirstOrDefault(t => t.TenHienThi == tenMay);
        NhomThietBi? nhom = KhoDichVu.GiamSat.LayNhomThietBi()?.FirstOrDefault(n => n.Ten == tenNhom);
        _mau = KhoDichVu.GiamSat.LayMauTaiNguyen(thietBi?.Ma, nhom?.Ma, tu, den) ?? Array.Empty<MauTaiNguyen>();

        CapNhatThongKe();
        CapNhatBieuDo(tu, den);
        CapNhatBang(tu, den);

        _lblDem.Text = $"{_cboLoai.Text} · {_hang.Count} dòng · {tu:HH:mm dd/MM} → {den:HH:mm dd/MM}";
    }

    private void CapNhatThongKe()
    {
        string Kieu(double trungBinh, double lonNhat, double nhoNhat) =>
            $"TB {trungBinh:0.0} · Max {lonNhat:0.0} · Min {nhoNhat:0.0}";

        if (_mau.Count == 0)
        {
            _kpi[0].Dat("CPU", "—", "Không có dữ liệu", UiTheme.ChuMo);
            _kpi[1].Dat("RAM", "—", "Không có dữ liệu", UiTheme.ChuMo);
            _kpi[2].Dat("Disk", "—", "Không có dữ liệu", UiTheme.ChuMo);
            return;
        }

        _kpi[0].Dat("CPU", Kieu(_mau.Average(m => m.Cpu), _mau.Max(m => m.Cpu), _mau.Min(m => m.Cpu)), "%", UiTheme.Xanh);
        _kpi[1].Dat("RAM", Kieu(_mau.Average(m => m.Ram), _mau.Max(m => m.Ram), _mau.Min(m => m.Ram)), "%", UiTheme.XanhLa);
        _kpi[2].Dat("Disk", Kieu(_mau.Average(m => m.Disk), _mau.Max(m => m.Disk), _mau.Min(m => m.Disk)), "%", UiTheme.Cam);
    }

    private void CapNhatBieuDo(DateTime tu, DateTime den)
    {
        if (_mau.Count == 0)
        {
            _bieuDoTaiNguyen.DatDuLieu(Array.Empty<ChiSoTaiNguyen>());
            _bieuDoOnline.DatDuLieu(Array.Empty<double>(), Array.Empty<DateTime>(), "Online/Offline", "thiết bị", UiTheme.XanhLa);
            _bieuDoCanhBao.DatDuLieu(Array.Empty<double>(), Array.Empty<DateTime>(), "Số cảnh báo", "cảnh báo", UiTheme.Do);
            return;
        }

        int soNhom = Math.Min(24, Math.Max(1, (int)Math.Ceiling((den - tu).TotalHours)));
        var diem = new List<ChiSoTaiNguyen>();
        for (int i = 0; i < soNhom; i++)
        {
            DateTime batDau = tu.Add((den - tu) * i / soNhom);
            DateTime ketThuc = tu.Add((den - tu) * (i + 1) / soNhom);
            List<MauTaiNguyen> nhom = _mau.Where(m => m.ThoiGian >= batDau && m.ThoiGian <= ketThuc).ToList();
            if (nhom.Count == 0)
            {
                continue;
            }

            diem.Add(new ChiSoTaiNguyen(
                ketThuc,
                Math.Round(nhom.Average(m => m.Cpu), 1),
                Math.Round(nhom.Average(m => m.Ram), 1),
                Math.Round(nhom.Average(m => m.Disk), 1),
                Math.Round(nhom.Average(m => m.DownloadMbps), 1)));
        }
        _bieuDoTaiNguyen.DatDuLieu(diem);

        IReadOnlyList<DiemOnlineOffline> online = KhoDichVu.GiamSat.LayLichSuOnlineOfflineTheoKhoang(tu, den) ?? Array.Empty<DiemOnlineOffline>();
        _bieuDoOnline.DatDuLieu(
            online.Select(d => (double)d.Offline).ToList(),
            online.Select(d => d.ThoiGian).ToList(),
            "Thiết bị Offline theo thời gian",
            "thiết bị",
            UiTheme.Do);

        bool theoNgay = (den - tu).TotalHours > 24;
        var canhBao = (KhoDichVu.GiamSat.LayTatCaCanhBao() ?? Array.Empty<CanhBao>())
            .Where(c => c.ThoiGian >= tu && c.ThoiGian <= den)
            .GroupBy(c => theoNgay ? c.ThoiGian.Date : c.ThoiGian.AddMinutes(-c.ThoiGian.Minute))
            .OrderBy(g => g.Key)
            .ToList();

        _bieuDoCanhBao.DatDuLieu(
            canhBao.Select(g => (double)g.Count()).ToList(),
            canhBao.Select(g => g.Key).ToList(),
            "Số lượng cảnh báo theo thời gian",
            "cảnh báo",
            UiTheme.Cam);
    }

    private void CapNhatBang(DateTime tu, DateTime den)
    {
        IReadOnlyList<ThietBiChiTiet> chiTiet = KhoDichVu.GiamSat.LayChiTietThietBi() ?? Array.Empty<ThietBiChiTiet>();
        IReadOnlyList<CanhBao> canhBao = KhoDichVu.GiamSat.LayTatCaCanhBao() ?? Array.Empty<CanhBao>();
        IReadOnlyList<PhienHoatDongNguoiDung> phien = KhoDichVu.GiamSat.LayPhienHoatDongNguoiDung() ?? Array.Empty<PhienHoatDongNguoiDung>();
        IReadOnlyList<PhienNhapLieu> nhapLieu = KhoDichVu.GiamSat.LayPhienNhapLieu(null, null, tu, den) ?? Array.Empty<PhienNhapLieu>();
        canhBao = canhBao.Where(c => c.ThoiGian >= tu && c.ThoiGian <= den).ToList();

        _hang = new List<string[]>();
        bangTongHop.Columns.Clear();

        switch (_cboLoai.SelectedIndex)
        {
            case 1:
            {
                _cotHienTai = new[] { "Thiết bị", "Tổng cảnh báo", "Nghiêm trọng", "Cần chú ý", "Chưa xử lý", "Đã xử lý" };
                foreach (ThietBiChiTiet thietBi in chiTiet)
                {
                    List<CanhBao> cuaMay = canhBao.Where(c => c.MaThietBi == thietBi.Ma).ToList();
                    if (_cboThietBi.SelectedIndex > 0 && thietBi.TenHienThi != _cboThietBi.SelectedItem as string)
                    {
                        continue;
                    }

                    _hang.Add(new[]
                    {
                        thietBi.TenHienThi,
                        cuaMay.Count.ToString(),
                        cuaMay.Count(c => c.MucDo == MucDoCanhBao.NghiemTrong).ToString(),
                        cuaMay.Count(c => c.MucDo == MucDoCanhBao.CanhBao).ToString(),
                        cuaMay.Count(c => !c.DaXuLy).ToString(),
                        cuaMay.Count(c => c.DaXuLy).ToString()
                    });
                }
                break;
            }

            case 2:
            {
                _cotHienTai = new[] { "Thiết bị", "Người dùng", "Số phiên", "Tổng thời lượng (giờ)", "Tổng sự kiện" };
                foreach (ThietBiChiTiet thietBi in chiTiet)
                {
                    if (_cboThietBi.SelectedIndex > 0 && thietBi.TenHienThi != _cboThietBi.SelectedItem as string)
                    {
                        continue;
                    }

                    List<PhienHoatDongNguoiDung> phienMay = phien.Where(p => p.TenThietBi == thietBi.TenHienThi).ToList();
                    int suKien = nhapLieu.Where(p => p.TenThietBi == thietBi.TenHienThi).Sum(p => p.SoSuKien);
                    TimeSpan tong = TimeSpan.FromTicks(phienMay.Sum(p => p.ThoiLuong.Ticks));
                    _hang.Add(new[]
                    {
                        thietBi.TenHienThi,
                        thietBi.NguoiDungWindows,
                        phienMay.Count.ToString(),
                        $"{tong.TotalHours:0.0}",
                        suKien.ToString("N0")
                    });
                }
                break;
            }

            default:
            {
                _cotHienTai = new[]
                {
                    "Thiết bị", "Nhóm thiết bị", "CPU TB (%)", "CPU Max (%)", "RAM TB (%)",
                    "RAM Max (%)", "Disk TB (%)", "Disk Max (%)", "Tỷ lệ Online (%)", "Số cảnh báo"
                };
                foreach (IGrouping<string, MauTaiNguyen> nhomMay in _mau.GroupBy(m => m.MaThietBi).OrderBy(g => g.Key))
                {
                    List<MauTaiNguyen> mauMay = nhomMay.ToList();
                    ThietBiChiTiet? chiTietMay = chiTiet.FirstOrDefault(c => c.Ma == nhomMay.Key);
                    if (chiTietMay is null || (_cboThietBi.SelectedIndex > 0 && chiTietMay.TenHienThi != _cboThietBi.SelectedItem as string))
                    {
                        continue;
                    }

                    _hang.Add(new[]
                    {
                        chiTietMay.TenHienThi,
                        chiTiet.FirstOrDefault(c => c.Ma == chiTietMay.MaNhom)?.TenHienThi ?? "Chưa phân nhóm",
                        $"{mauMay.Average(m => m.Cpu):0.0}",
                        $"{mauMay.Max(m => m.Cpu):0.0}",
                        $"{mauMay.Average(m => m.Ram):0.0}",
                        $"{mauMay.Max(m => m.Ram):0.0}",
                        $"{mauMay.Average(m => m.Disk):0.0}",
                        $"{mauMay.Max(m => m.Disk):0.0}",
                        $"{100D * mauMay.Count(m => m.Cpu > 0) / mauMay.Count:0.0}",
                        canhBao.Count(c => c.MaThietBi == chiTietMay.Ma).ToString()
                    });
                }
                break;
            }
        }

        for (int i = 0; i < _cotHienTai.Length; i++)
        {
            int chiSo = bangTongHop.Columns.Add(_cotHienTai[i], _cotHienTai[i]);
            bangTongHop.Columns[chiSo].FillWeight = i == 0 ? 150 : 100;
        }

        int caoDong = Math.Max(LogicalToDeviceUnits(28), bangTongHop.Font.Height + LogicalToDeviceUnits(8));
        bangTongHop.SuspendLayout();
        bangTongHop.Rows.Clear();
        foreach (string[] dong in _hang)
        {
            int chiSo = bangTongHop.Rows.Add(dong);
            bangTongHop.Rows[chiSo].Height = caoDong;
        }
        bangTongHop.ResumeLayout();
        bangTongHop.ClearSelection();
    }

    private string TieuDeXuat() =>
        $"Báo cáo {_cboLoai.Text} · thiết bị {_cboThietBi.Text} · nhóm {_cboNhom.Text} · khoảng {_cboKhoang.Text} · {DateTime.Now:HH:mm dd/MM/yyyy}";

    private void BtnExcel_Click(object? sender, EventArgs e)
    {
        using var hop = new SaveFileDialog
        {
            Filter = "Excel workbook (*.xls)|*.xls",
            FileName = $"bao-cao-{DateTime.Now:yyyyMMdd-HHmm}.xls"
        };
        if (hop.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
        sb.AppendLine("<head><meta charset=\"utf-8\"></head><body>");
        sb.AppendLine($"<h2>{WebUtility.HtmlEncode(TieuDeXuat())}</h2>");
        sb.AppendLine("<table border=\"1\" cellspacing=\"0\">");
        sb.AppendLine("<tr>" + string.Concat(_cotHienTai.Select(c => $"<th>{WebUtility.HtmlEncode(c)}</th>")) + "</tr>");
        foreach (string[] dong in _hang)
        {
            sb.AppendLine("<tr>" + string.Concat(dong.Select(c => $"<td>{WebUtility.HtmlEncode(c)}</td>")) + "</tr>");
        }
        sb.AppendLine("</table></body></html>");
        File.WriteAllText(hop.FileName, sb.ToString(), Encoding.UTF8);
    }

    private void BtnCsv_Click(object? sender, EventArgs e)
    {
        using var hop = new SaveFileDialog
        {
            Filter = "CSV (*.csv)|*.csv",
            FileName = $"bao-cao-{DateTime.Now:yyyyMMdd-HHmm}.csv"
        };
        if (hop.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", _cotHienTai.Select(EscapeCsv)));
        foreach (string[] dong in _hang)
        {
            sb.AppendLine(string.Join(",", dong.Select(EscapeCsv)));
        }
        File.WriteAllText(hop.FileName, sb.ToString(), new UTF8Encoding(true));
    }

    private static string EscapeCsv(string giaTri) =>
        "\"" + giaTri.Replace("\"", "\"\"") + "\"";

    private void BtnIn_Click(object? sender, EventArgs e)
    {
        using var taiLieu = new PrintDocument { DocumentName = "NetMonitorPro - Báo cáo" };
        taiLieu.PrintPage += TaiLieu_PrintPage;
        _dongIn = 0;

        using var xemTruoc = new PrintPreviewDialog { Document = taiLieu, WindowState = FormWindowState.Maximized };
        xemTruoc.ShowDialog(this);
    }

    private void TaiLieu_PrintPage(object sender, PrintPageEventArgs e)
    {
        using var fontTieuDe = new Font("Segoe UI", 14F, FontStyle.Bold);
        using var fontThuong = new Font("Segoe UI", 9F);
        using var fontDam = new Font("Segoe UI", 9F, FontStyle.Bold);

        if (e.Graphics is null)
        {
            return;
        }

        float x = e.MarginBounds.Left;
        float y = e.MarginBounds.Top;
        e.Graphics.DrawString(TieuDeXuat(), fontTieuDe, Brushes.Black, x, y);
        y += 34;

        int soDong = Math.Max(1, (int)((e.MarginBounds.Bottom - y - 30) / 24F));
        float chieuCaoCot = e.MarginBounds.Width / Math.Max(1, _cotHienTai.Length);

        for (int i = 0; i < _cotHienTai.Length; i++)
        {
            e.Graphics.DrawString(_cotHienTai[i], fontDam, Brushes.Black, x + i * chieuCaoCot, y);
        }
        y += 26;

        while (_dongIn < _hang.Count && soDong > 0)
        {
            string[] dong = _hang[_dongIn];
            for (int i = 0; i < Math.Min(dong.Length, _cotHienTai.Length); i++)
            {
                e.Graphics.DrawString(dong[i], fontThuong, Brushes.Black, x + i * chieuCaoCot, y);
            }
            y += 24;
            _dongIn++;
            soDong--;
        }

        e.HasMorePages = _dongIn < _hang.Count;
    }
}
