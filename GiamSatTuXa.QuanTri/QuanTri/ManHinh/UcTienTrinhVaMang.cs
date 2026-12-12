using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Tiến trình và mạng theo thiết bị. Luật thiết kế: chỉ quan sát/thống kê —
/// không có nút diệt tiến trình hay điều khiển máy tính từ xa.
/// </summary>
public partial class UcTienTrinhVaMang : UcTrangCoBan, ITimKiemNhanh
{
    private readonly ComboBox _cboThietBi = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Label _lblDem = new();
    private readonly Label _lblLuuY = new();
    private IReadOnlyList<ThongTinTienTrinh> _tatCaTienTrinh = Array.Empty<ThongTinTienTrinh>();
    private IReadOnlyList<ThongTinCardMang> _tatCaCard = Array.Empty<ThongTinCardMang>();
    private string _tuKhoa = string.Empty;

    public UcTienTrinhVaMang()
        : base(
            "Tiến trình và mạng",
            "Quan sát tiến trình đang chạy và thống kê card mạng của từng máy trạm.")
    {
        InitializeComponent();
        TaoDieuKhien();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        TaiLai();
    }

    public void TimKiem(string tuKhoa)
    {
        _tuKhoa = tuKhoa.Trim();
        DungBang();
    }

    private void TaoDieuKhien()
    {
        thanhCongCu.Padding = new Padding(0, 0, 0, 4);

        thanhCongCu.Controls.Add(TaoNhan("Thiết bị"));
        _cboThietBi.Width = LogicalToDeviceUnits(270);
        _cboThietBi.Height = LogicalToDeviceUnits(34);
        _cboThietBi.Margin = new Padding(0, 3, 10, 4);
        foreach (ThietBi thietBi in KhoDichVu.GiamSat.LayThietBi())
        {
            _cboThietBi.Items.Add($"{thietBi.Ma} · {thietBi.Ten}");
        }
        _cboThietBi.SelectedIndex = 0;
        _cboThietBi.SelectedIndexChanged += (_, _) => TaiLai();
        thanhCongCu.Controls.Add(_cboThietBi);

        _btnLamMoi.Size = new Size(LogicalToDeviceUnits(90), LogicalToDeviceUnits(40));
        _btnLamMoi.Margin = new Padding(0, 2, 10, 4);
        _btnLamMoi.Click += BtnLamMoi_Click;
        thanhCongCu.Controls.Add(_btnLamMoi);

        _lblDem.Font = UiTheme.ChuThuong9;
        _lblDem.ForeColor = UiTheme.ChuMo;
        _lblDem.AutoSize = true;
        _lblDem.Margin = new Padding(8, 12, 12, 4);
        thanhCongCu.Controls.Add(_lblDem);

        thanhCongCu.SetFlowBreak(_lblDem, true);
        _lblLuuY.Text = "Lưu ý: giao diện chỉ phục vụ quan sát và thống kê. "
            + "KHÔNG có chức năng diệt/kết thúc tiến trình hay điều khiển máy tính từ xa.";
        _lblLuuY.Font = UiTheme.ChuDam9;
        _lblLuuY.ForeColor = UiTheme.XanhDam;
        _lblLuuY.AutoSize = true;
        _lblLuuY.Margin = new Padding(0, 0, 10, 0);
        thanhCongCu.Controls.Add(_lblLuuY);

        UiTheme.DinhDangBang(bangTienTrinh);
        bangTienTrinh.Columns.Add("Ten", "Tên tiến trình");
        bangTienTrinh.Columns.Add("Pid", "PID");
        bangTienTrinh.Columns.Add("Cpu", "Mức sử dụng CPU");
        bangTienTrinh.Columns.Add("Ram", "Mức sử dụng RAM");
        bangTienTrinh.Columns.Add("TrangThai", "Trạng thái tiến trình");
        int[] trongSoProcess = { 150, 65, 95, 105, 110 };
        for (int i = 0; i < trongSoProcess.Length; i++)
        {
            bangTienTrinh.Columns[i].FillWeight = trongSoProcess[i];
        }
        bangTienTrinh.CellFormatting += Bang_CellFormatting;

        UiTheme.DinhDangBang(bangMang);
        bangMang.Columns.Add("Ten", "Tên card mạng");
        bangMang.Columns.Add("Ip", "Địa chỉ IP");
        bangMang.Columns.Add("Mac", "Địa chỉ MAC");
        bangMang.Columns.Add("Upload", "Tốc độ Upload");
        bangMang.Columns.Add("Download", "Tốc độ Download");
        bangMang.Columns.Add("Tong", "Tổng gửi/nhận");
        int[] trongSoMang = { 90, 90, 120, 100, 110, 130 };
        for (int i = 0; i < trongSoMang.Length; i++)
        {
            bangMang.Columns[i].FillWeight = trongSoMang[i];
        }
    }

    private static Label TaoNhan(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuDam85,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = true,
        Margin = new Padding(6, 12, 4, 4)
    };

    private string MaThietBiDangChon()
    {
        string? giaTri = _cboThietBi.SelectedItem as string;
        return giaTri?.Split(" · ")[0] ?? "MT-01";
    }

    private void BtnLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        TaiLai();
    }

    private void TaiLai()
    {
        string ma = MaThietBiDangChon();
        _tatCaTienTrinh = KhoDichVu.GiamSat.LayTienTrinh(ma);
        _tatCaCard = KhoDichVu.GiamSat.LayCardMang(ma);
        DungBang();
    }

    private void DungBang()
    {
        int caoDong = Math.Max(LogicalToDeviceUnits(28), bangTienTrinh.Font.Height + LogicalToDeviceUnits(8));

        IEnumerable<ThongTinTienTrinh> nguonTienTrinh = _tuKhoa.Length == 0
            ? _tatCaTienTrinh
            : _tatCaTienTrinh.Where(p =>
                p.Ten.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || p.Pid.ToString().Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || p.TrangThai.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase));

        bangTienTrinh.SuspendLayout();
        bangTienTrinh.Rows.Clear();
        foreach (ThongTinTienTrinh tienTrinh in nguonTienTrinh)
        {
            int chiSo = bangTienTrinh.Rows.Add(
                tienTrinh.Ten,
                tienTrinh.Pid.ToString(),
                $"{tienTrinh.Cpu:0.0}%",
                $"{tienTrinh.RamMB:0} MB",
                tienTrinh.TrangThai);
            bangTienTrinh.Rows[chiSo].Height = caoDong;
        }
        bangTienTrinh.ResumeLayout();
        bangTienTrinh.ClearSelection();

        IEnumerable<ThongTinCardMang> nguonMang = _tuKhoa.Length == 0
            ? _tatCaCard
            : _tatCaCard.Where(c =>
                c.Ten.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || c.DiaChiIp.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || c.DiaChiMac.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase));

        bangMang.SuspendLayout();
        bangMang.Rows.Clear();
        foreach (ThongTinCardMang card in nguonMang)
        {
            int chiSo = bangMang.Rows.Add(
                card.Ten,
                card.DiaChiIp,
                card.DiaChiMac,
                $"{card.UploadMbps:0.0} Mbps",
                $"{card.DownloadMbps:0.0} Mbps",
                $"↓ {card.TongNhanMB:0} MB · ↑ {card.TongGuiMB:0} MB");
            bangMang.Rows[chiSo].Height = caoDong;
        }
        bangMang.ResumeLayout();
        bangMang.ClearSelection();

        bool dangLoc = _tuKhoa.Length > 0;
        _lblDem.Text = dangLoc
            ? $"Lọc '{_tuKhoa}': {bangTienTrinh.Rows.Count}/{_tatCaTienTrinh.Count} tiến trình · {bangMang.Rows.Count}/{_tatCaCard.Count} card · cập nhật {DateTime.Now:HH:mm:ss}"
            : $"{bangTienTrinh.Rows.Count} tiến trình · {bangMang.Rows.Count} card mạng · cập nhật {DateTime.Now:HH:mm:ss}";
    }

    private static void Bang_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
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
}
