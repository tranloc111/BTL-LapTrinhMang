using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Khung danh sách dùng chung: thẻ trắng + thanh công cụ + DataGridView phẳng.
/// Dữ liệu lấy từ IDichVuGiamSat theo khoá màn hình, UI không chứa dữ liệu cứng.
/// </summary>
public abstract class UcDanhSachCoBan : UcTrangCoBan, ITimKiemNhanh
{
    private readonly string _khoaManHinh;
    private readonly string _tenKhuVuc;
    private DataGridView _bang = null!;
    private Label _lblDem = null!;
    private BangDuLieu _duLieu = BangDuLieu.Rong;
    private List<string[]> _tatCaDong = new();

    protected UcDanhSachCoBan(string khoaManHinh, string tieuDe, string moTa, string tenKhuVuc)
        : base(tieuDe, moTa)
    {
        _khoaManHinh = khoaManHinh;
        _tenKhuVuc = tenKhuVuc;
    }

    protected override void XayDungNoiDung()
    {
        var the = new BoGocPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTheme.NenChinh,
            Padding = new Padding(18, 12, 18, 10)
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var thanhCongCu = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0)
        };

        thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        thanhCongCu.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblKhuVuc = new Label
        {
            Text = _tenKhuVuc,
            Font = UiTheme.ChuNuaDam11,
            ForeColor = UiTheme.ChuChinh,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 0, 8)
        };

        var flow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0)
        };

        var nutLamMoi = UiTheme.TaoNutPhu("Làm mới");
        nutLamMoi.Height = LogicalToDeviceUnits(34);
        nutLamMoi.Width = LogicalToDeviceUnits(100);
        nutLamMoi.Margin = new Padding(0, 4, 0, 4);
        nutLamMoi.Click += NutLamMoi_Click;

        _lblDem = new Label
        {
            AutoSize = true,
            Font = UiTheme.ChuThuong85,
            ForeColor = UiTheme.ChuMo,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 12, 10, 0)
        };

        flow.Controls.Add(nutLamMoi);
        flow.Controls.Add(_lblDem);

        thanhCongCu.Controls.Add(lblKhuVuc, 0, 0);
        thanhCongCu.Controls.Add(flow, 1, 0);

        _bang = new DataGridView { Margin = new Padding(0, 4, 0, 0) };
        UiTheme.DinhDangBang(_bang);
        _bang.CellFormatting += Bang_CellFormatting;

        var lblGhiChu = new Label
        {
            Text = "Nguồn dữ liệu: IDichVuGiamSat (mô phỏng) · Bấm Làm mới để cập nhật",
            Font = UiTheme.ChuThuong85,
            ForeColor = UiTheme.ChuMo,
            AutoSize = true,
            Margin = new Padding(0, 8, 0, 0)
        };

        layout.Controls.Add(thanhCongCu, 0, 0);
        layout.Controls.Add(_bang, 0, 1);
        layout.Controls.Add(lblGhiChu, 0, 2);

        the.Controls.Add(layout);
        VungNoiDung.Controls.Add(the);

        TaiLai();
    }

    public void TimKiem(string tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
        {
            DungDong(_tatCaDong, false);
            return;
        }

        List<string[]> ketQua = _tatCaDong
            .Where(dong => dong.Any(o => o.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)))
            .ToList();

        DungDong(ketQua, true);
    }

    private void NutLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        TaiLai();
    }

    private void TaiLai()
    {
        _duLieu = KhoDichVu.GiamSat.LayBang(_khoaManHinh);
        _tatCaDong = _duLieu.Dong.ToList();

        _bang.Columns.Clear();
        foreach (string cot in _duLieu.Cot)
        {
            int chiSo = _bang.Columns.Add(cot, cot);
            _bang.Columns[chiSo].FillWeight = cot is "Nội dung" or "Tên thiết bị" or "Tên báo cáo" ? 220 : 100;
        }

        DungDong(_tatCaDong, false);
    }

    private void DungDong(IReadOnlyList<string[]> dong, bool dangLoc)
    {
        int caoDong = Math.Max(LogicalToDeviceUnits(30), _bang.Font.Height + LogicalToDeviceUnits(10));

        _bang.SuspendLayout();
        _bang.Rows.Clear();

        foreach (string[] duLieuDong in dong)
        {
            int chiSo = _bang.Rows.Add(duLieuDong);
            _bang.Rows[chiSo].Height = caoDong;
        }

        _bang.ResumeLayout();
        _lblDem.Text = dangLoc
            ? $"{dong.Count}/{_tatCaDong.Count} bản ghi"
            : $"{dong.Count} bản ghi · {DateTime.Now:HH:mm:ss}";
    }

    private void Bang_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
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
