using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Cảnh báo: tách nguồn Client/Server, chi tiết nguyên nhân - thông số - lịch sử,
/// xác nhận/xử lý/đóng và cập nhật badge Topbar + nhật ký hệ thống.
/// </summary>
public partial class UcCanhBao : UcTrangCoBan, ICapNhatTrucTiep
{
    private readonly PhienNguoiDung _phien;
    private readonly TheKpi[] _kpi = new TheKpi[4];
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Label _lblDem = new();
    private readonly Label _lblKetQua = new();
    private readonly Button _btnXacNhan = UiTheme.TaoNutPhu("Xác nhận");
    private readonly Button _btnDaXuLy = UiTheme.TaoNutChinh("Đánh dấu đã xử lý");
    private readonly Button _btnDong = UiTheme.TaoNutPhu("Đóng cảnh báo");
    private readonly Label _lblLyDo = new();
    private readonly Label _lblThongSo = new();
    private readonly Label _lblLichSu = new();
    private IReadOnlyList<CanhBao> _tatCa = Array.Empty<CanhBao>();
    private CanhBao? _dangChon;
    private DateTime _lanTaiTrucTiep = DateTime.MinValue;

    public UcCanhBao(PhienNguoiDung phien)
        : base(
            "Cảnh báo",
            "Cảnh báo từ Client và Server; xem chi tiết, xác nhận, xử lý hoặc đóng theo quyền điều hành.")
    {
        _phien = phien;

        InitializeComponent();
        TaoDieuKhien();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        layoutGoc.RowStyles[0].Height = LogicalToDeviceUnits(100);
        layoutGoc.RowStyles[6].Height = LogicalToDeviceUnits(190);
        TaiLai();
    }

    private void TaoDieuKhien()
    {
        for (int i = 0; i < _kpi.Length; i++)
        {
            _kpi[i] = new TheKpi
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, i == _kpi.Length - 1 ? 0 : LogicalToDeviceUnits(12), 0)
            };
            layoutThongKe.Controls.Add(_kpi[i], i, 0);
        }

        _btnLamMoi.Size = new Size(LogicalToDeviceUnits(90), LogicalToDeviceUnits(40));
        _btnLamMoi.Margin = new Padding(0, 2, 10, 4);
        _btnLamMoi.Click += BtnLamMoi_Click;
        thanhCongCu.Controls.Add(_btnLamMoi);

        _lblDem.Font = UiTheme.ChuThuong9;
        _lblDem.ForeColor = UiTheme.ChuMo;
        _lblDem.AutoSize = true;
        _lblDem.Margin = new Padding(8, 12, 12, 4);
        thanhCongCu.Controls.Add(_lblDem);

        _lblKetQua.Font = UiTheme.ChuDam85;
        _lblKetQua.ForeColor = UiTheme.ChuMo;
        _lblKetQua.AutoSize = true;
        _lblKetQua.Margin = new Padding(0, 12, 0, 4);
        thanhCongCu.Controls.Add(_lblKetQua);

        ChuanBang(bangThietBi, true);
        ChuanBang(bangHeThong, false);

        TaoKhuChiTiet();
    }

    private void ChuanBang(DataGridView bang, bool nguonClient)
    {
        UiTheme.DinhDangBang(bang);
        if (nguonClient)
        {
            bang.Columns.Add("Ma", "Mã cảnh báo");
            bang.Columns.Add("ThietBi", "Tên thiết bị");
            bang.Columns.Add("Loai", "Loại cảnh báo");
            bang.Columns.Add("MucDo", "Mức độ nghiêm trọng");
            bang.Columns.Add("ThoiGian", "Thời gian phát sinh");
            bang.Columns.Add("GiaTri", "Giá trị ghi nhận");
            bang.Columns.Add("TrangThai", "Trạng thái xử lý");
            int[] trongSo = { 65, 125, 100, 90, 105, 80, 90 };
            for (int i = 0; i < trongSo.Length; i++)
            {
                bang.Columns[i].FillWeight = trongSo[i];
            }
        }
        else
        {
            bang.Columns.Add("Ma", "Mã cảnh báo");
            bang.Columns.Add("Nguon", "Nguồn");
            bang.Columns.Add("Loai", "Loại cảnh báo hệ thống");
            bang.Columns.Add("MucDo", "Mức độ nghiêm trọng");
            bang.Columns.Add("ThoiGian", "Thời gian phát sinh");
            bang.Columns.Add("GiaTri", "Giá trị ghi nhận");
            bang.Columns.Add("TrangThai", "Trạng thái xử lý");
            int[] trongSo = { 65, 65, 125, 90, 105, 80, 90 };
            for (int i = 0; i < trongSo.Length; i++)
            {
                bang.Columns[i].FillWeight = trongSo[i];
            }
        }

        bang.CellFormatting += Bang_CellFormatting;
        bang.SelectionChanged += Bang_SelectionChanged;
    }

    private void TaoKhuChiTiet()
    {
        var noiDung = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0),
            Padding = new Padding(LogicalToDeviceUnits(12))
        };
        noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(160)));
        noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 3; i++)
        {
            noiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        }

        _lblLyDo.Dat("Nguyên nhân", noiDung, 0);
        _lblThongSo.Dat("Thông số tại thời điểm", noiDung, 1);
        _lblLichSu.Dat("Lịch sử liên quan", noiDung, 2);

        var nut = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.TopDown,
            Width = LogicalToDeviceUnits(190),
            Padding = new Padding(LogicalToDeviceUnits(8)),
            WrapContents = false
        };

        ChuanHoaNut(_btnXacNhan, 170);
        _btnXacNhan.Click += BtnXacNhan_Click;
        nut.Controls.Add(_btnXacNhan);

        ChuanHoaNut(_btnDaXuLy, 170);
        _btnDaXuLy.Click += BtnDaXuLy_Click;
        nut.Controls.Add(_btnDaXuLy);

        ChuanHoaNut(_btnDong, 170);
        _btnDong.Click += BtnDong_Click;
        nut.Controls.Add(_btnDong);

        var khung = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0)
        };
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.Controls.Add(noiDung, 0, 0);
        khung.Controls.Add(nut, 1, 0);
        panelChiTiet.Controls.Add(khung);
    }

    private void ChuanHoaNut(Button nut, int chieuRong)
    {
        nut.Dock = DockStyle.None;
        nut.Width = LogicalToDeviceUnits(chieuRong);
        nut.Height = LogicalToDeviceUnits(38);
        nut.Margin = new Padding(0, 6, 0, 6);
        nut.Enabled = QuyenHan.XuLyCanhBao(_phien.VaiTro);
    }

    private void BtnLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        TaiLai();
    }

    /// <summary>
    /// Server báo vừa ghi dữ liệu mới: cảnh báo mới có thể vừa phát sinh, làm mới danh
    /// sách và giữ nguyên cảnh báo đang chọn. Giới hạn 1 giây/lần.
    /// </summary>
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
        TaiLai();
    }

    private void TaiLai()
    {
        string maDangChon = _dangChon?.Ma ?? string.Empty;
        _tatCa = KhoDichVu.GiamSat.LayTatCaCanhBao();

        int nghiemTrong = _tatCa.Count(c => c.MucDo == MucDoCanhBao.NghiemTrong);
        int canhBao = _tatCa.Count(c => c.MucDo == MucDoCanhBao.CanhBao);
        int chuaXuLy = _tatCa.Count(c => !c.DaXuLy);

        _kpi[0].Dat("Tổng số cảnh báo", "canhbao", _tatCa.Count.ToString(), "Client + Server", UiTheme.ChuMo, UiTheme.XanhDam);
        _kpi[1].Dat("Cảnh báo nghiêm trọng", "canhbao", nghiemTrong.ToString(), "cần xử lý ngay", UiTheme.Do, UiTheme.Do);
        _kpi[2].Dat("Cảnh báo cần chú ý", "chuong", canhBao.ToString(), "mức cảnh báo", UiTheme.Cam, UiTheme.Cam);
        _kpi[3].Dat("Cảnh báo chưa xử lý", "tich", chuaXuLy.ToString(), "badge Topbar", UiTheme.Do, UiTheme.Do);

        DungBang(bangThietBi, _tatCa.Where(c => c.Nguon == "Client").ToList());
        DungBang(bangHeThong, _tatCa.Where(c => c.Nguon == "Server").ToList());
        _lblDem.Text = $"{_tatCa.Count} cảnh báo · {chuaXuLy} chưa xử lý · cập nhật {DateTime.Now:HH:mm:ss}";

        _dangChon = _tatCa.FirstOrDefault(c => c.Ma == maDangChon)
            ?? _tatCa.FirstOrDefault();
        HienThiChiTiet();
        CapNhatBadge();
    }

    private void DungBang(DataGridView bang, IReadOnlyList<CanhBao> danhSach)
    {
        int caoDong = Math.Max(LogicalToDeviceUnits(28), bang.Font.Height + LogicalToDeviceUnits(8));
        bang.SuspendLayout();
        bang.Rows.Clear();
        foreach (CanhBao canhBao in danhSach)
        {
            int chiSo = bang.Rows.Add(
                canhBao.Ma,
                canhBao.MaThietBi == "SERVER" ? "Máy chủ Server Controller" : TenThietBi(canhBao.MaThietBi),
                canhBao.Loai,
                Services.MoTa.TenMucDo(canhBao.MucDo),
                canhBao.ThoiGian.ToString("HH:mm:ss dd/MM"),
                canhBao.GiaTriGhiNhan,
                canhBao.TrangThaiXuLy);
            bang.Rows[chiSo].Tag = canhBao;
            bang.Rows[chiSo].Height = caoDong;
        }
        bang.ResumeLayout();
        bang.ClearSelection();
    }

    private static string TenThietBi(string ma) =>
        KhoDichVu.GiamSat.LayChiTietThietBi(ma)?.TenHienThi ?? ma;

    private void Bang_SelectionChanged(object? sender, EventArgs e)
    {
        var bang = sender as DataGridView;
        if (bang?.CurrentRow?.Tag is not CanhBao canhBao)
        {
            return;
        }

        _dangChon = canhBao;
        HienThiChiTiet();
    }

    private void HienThiChiTiet()
    {
        CanhBao? canhBao = _dangChon;
        _lblLyDo.Text = canhBao is null ? "—" : canhBao.LyDo;
        _lblThongSo.Text = canhBao is null ? "—" : canhBao.ThongSoTaiThoiDiem;
        _lblLichSu.Text = canhBao is null
            ? "—"
            : string.Join(Environment.NewLine, canhBao.LichSuLienQuan ?? Array.Empty<string>());

        bool coTheXuLy = canhBao is not null && QuyenHan.XuLyCanhBao(_phien.VaiTro);
        _btnXacNhan.Enabled = coTheXuLy && canhBao!.TrangThaiXuLy == "Chưa xử lý";
        _btnDaXuLy.Enabled = coTheXuLy && !canhBao!.DaXuLy;
        _btnDong.Enabled = coTheXuLy && !canhBao!.DaXuLy;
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

    private void BtnXacNhan_Click(object? sender, EventArgs e) =>
        ThaoTac("Xác nhận cảnh báo", KhoDichVu.GiamSat.XacNhanCanhBao);

    private void BtnDaXuLy_Click(object? sender, EventArgs e) =>
        ThaoTac("Xử lý cảnh báo", KhoDichVu.GiamSat.DanhDauDaXuLyCanhBao);

    private void BtnDong_Click(object? sender, EventArgs e) =>
        ThaoTac("Đóng cảnh báo", KhoDichVu.GiamSat.DongCanhBao);

    private void ThaoTac(string nguon, Func<string, string, KetQuaThaoTac> thaoTac)
    {
        if (_dangChon is null)
        {
            return;
        }

        CanhBao canhBao = _dangChon;
        KetQuaThaoTac ketQua = thaoTac(canhBao.Ma, _phien.TenDangNhap);
        _lblKetQua.Text = ketQua.ThongDiep;
        _lblKetQua.ForeColor = ketQua.ThanhCong ? UiTheme.XanhLa : UiTheme.Do;

        KhoDichVu.NhatKy.GhiThaoTacQuanTri(
            $"{nguon}: {ketQua.ThongDiep} Mã {canhBao.Ma} · {canhBao.Loai} · thiết bị {canhBao.MaThietBi} · "
                + $"thời điểm {canhBao.ThoiGian:HH:mm:ss dd/MM}",
            _phien,
            canhBao.MaThietBi,
            ketQua.ThanhCong ? "Thành công" : "Thất bại");

        TaiLai();
    }

    private void CapNhatBadge()
    {
        if (ParentForm is FrmMain main)
        {
            main.LamMoiSoCanhBao();
        }
    }
}

internal static class NhanGiaoDienCanhBao
{
    /// <summary>Gán cặp nhãn tiêu đề/giá trị vào một hàng của lưới chi tiết.</summary>
    public static void Dat(this Label nhan, string tieuDe, TableLayoutPanel luoi, int hang)
    {
        luoi.Controls.Add(new Label
        {
            Text = tieuDe,
            Font = UiTheme.ChuDam85,
            ForeColor = UiTheme.ChuPhu,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 2, 8, 2)
        }, 0, hang);

        nhan.Font = UiTheme.ChuThuong9;
        nhan.ForeColor = UiTheme.ChuChinh;
        nhan.AutoSize = false;
        nhan.Dock = DockStyle.Fill;
        nhan.Margin = new Padding(0, 2, 0, 2);
        luoi.Controls.Add(nhan, 1, hang);
    }
}
