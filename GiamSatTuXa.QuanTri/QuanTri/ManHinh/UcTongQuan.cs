using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Dashboard tổng quan: KPI, biểu đồ tài nguyên, trạng thái thiết bị, top thiết bị và cảnh báo.
/// </summary>
public partial class UcTongQuan : UserControl, ITimKiemNhanh, ICapNhatTrucTiep
{
    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly TheKpi[] _theKpi = new TheKpi[5];
    private List<ThietBi> _thietBiDayDu = new();
    private List<CanhBao> _canhBaoDayDu = new();
    private bool _dangCapNhat;

    public UcTongQuan()
    {
        InitializeComponent();

        TaoTheKpi();
        TaoCotBang();

        bangThietBi.CellFormatting += BangThietBi_CellFormatting;
        bangCanhBao.CellFormatting += BangCanhBao_CellFormatting;

        _timer.Interval = Math.Clamp(KhoDichVu.CauHinh.HienTai.ThuThap.ChuKyDashboardGiay, 1, 300) * 1000;
        _timer.Tick += Timer_Tick;

        KhoDichVu.CauHinh.ThayDoi += CauHinh_ThayDoi;
        Disposed += (_, _) => KhoDichVu.CauHinh.ThayDoi -= CauHinh_ThayDoi;
    }

    private void CauHinh_ThayDoi(object? sender, EventArgs e)
    {
        _timer.Interval = Math.Clamp(KhoDichVu.CauHinh.HienTai.ThuThap.ChuKyDashboardGiay, 1, 300) * 1000;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        CapNhat();
        _timer.Start();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);

        if (Visible && IsHandleCreated)
        {
            _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }

    public void TimKiem(string tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
        {
            DungBangThietBi(_thietBiDayDu.Take(8).ToList());
            DungBangCanhBao(_canhBaoDayDu.Take(8).ToList());
            return;
        }

        List<ThietBi> thietBi = _thietBiDayDu
            .Where(t => t.Ma.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                        || t.Ten.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                        || t.DiaChiIp.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase))
            .Take(8)
            .ToList();

        List<CanhBao> canhBao = _canhBaoDayDu
            .Where(c => c.Ma.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                        || c.MaThietBi.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                        || c.NoiDung.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase))
            .Take(8)
            .ToList();

        DungBangThietBi(thietBi);
        DungBangCanhBao(canhBao);
    }

    private void TaoTheKpi()
    {
        for (int i = 0; i < _theKpi.Length; i++)
        {
            var the = new TheKpi
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, i == _theKpi.Length - 1 ? 0 : 12, 0)
            };

            _theKpi[i] = the;
            layoutKpi.Controls.Add(the, i, 0);
        }
    }

    private void TaoCotBang()
    {
        UiTheme.DinhDangBang(bangThietBi);
        UiTheme.DinhDangBang(bangCanhBao);

        bangThietBi.Columns.Add("Ma", "Mã");
        bangThietBi.Columns.Add("Ten", "Thiết bị");
        bangThietBi.Columns.Add("Cpu", "CPU");
        bangThietBi.Columns.Add("Ram", "RAM");
        bangThietBi.Columns.Add("TrangThai", "Trạng thái");

        bangThietBi.Columns["Ma"]!.FillWeight = 55;
        bangThietBi.Columns["Ten"]!.FillWeight = 170;
        bangThietBi.Columns["Cpu"]!.FillWeight = 55;
        bangThietBi.Columns["Ram"]!.FillWeight = 55;
        bangThietBi.Columns["TrangThai"]!.FillWeight = 85;

        bangCanhBao.Columns.Add("ThoiGian", "Thời gian");
        bangCanhBao.Columns.Add("ThietBi", "Thiết bị");
        bangCanhBao.Columns.Add("NoiDung", "Nội dung");
        bangCanhBao.Columns.Add("MucDo", "Mức độ");

        bangCanhBao.Columns["ThoiGian"]!.FillWeight = 100;
        bangCanhBao.Columns["ThietBi"]!.FillWeight = 75;
        bangCanhBao.Columns["NoiDung"]!.FillWeight = 150;
        bangCanhBao.Columns["MucDo"]!.FillWeight = 115;
    }

    private void CapNhat()
    {
        // Sự kiện trực tiếp có thể dồn dập khi nhiều Client cùng gửi: bỏ nhịp nếu
        // lần đọc trước chưa xong để UI không bị xếp hàng.
        if (_dangCapNhat)
        {
            return;
        }

        _dangCapNhat = true;
        try
        {
            ThongKeTongQuan thongKe = KhoDichVu.GiamSat.LayThongKe();

            _theKpi[0].Dat(
                "Tổng thiết bị",
                "thietbi",
                thongKe.TongThietBi.ToString(),
                "Toàn bộ thiết bị đã đăng ký",
                UiTheme.ChuPhu,
                UiTheme.XanhDam);

            _theKpi[1].Dat(
                "Đang Online",
                "maychu",
                thongKe.Online.ToString(),
                $"{PhanTram(thongKe.Online, thongKe.TongThietBi)}% tổng thiết bị",
                UiTheme.XanhLa,
                UiTheme.XanhLa);

            _theKpi[2].Dat(
                "Đang Offline",
                "ghepnoi",
                thongKe.Offline.ToString(),
                "Cần kiểm tra kết nối",
                UiTheme.Do,
                UiTheme.Do);

            _theKpi[3].Dat(
                "Có cảnh báo",
                "canhbao",
                thongKe.CoCanhBao.ToString(),
                $"{KhoDichVu.GiamSat.SoCanhBaoChuaXuLy} cảnh báo chưa xử lý",
                UiTheme.Cam,
                UiTheme.Cam);

            _theKpi[4].Dat(
                "Phiên giám sát",
                "tiendo",
                thongKe.PhienGiamSat.ToString(),
                "Đang hoạt động",
                UiTheme.Xanh,
                UiTheme.Tim);

            bieuDoTaiNguyen.DatDuLieu(KhoDichVu.GiamSat.LayLichSuTaiNguyen(24));
            bieuDoOnline.DatDuLieu(KhoDichVu.GiamSat.LayLichSuOnlineOffline(24));

            _thietBiDayDu = KhoDichVu.GiamSat.LayThietBi()
                .OrderByDescending(t => Math.Max(t.Cpu, t.Ram))
                .ToList();

            _canhBaoDayDu = KhoDichVu.GiamSat.LayCanhBaoMoiNhat(12).ToList();

            DungBangThietBi(_thietBiDayDu.Take(8).ToList());
            DungBangCanhBao(_canhBaoDayDu.Take(8).ToList());

            lblCapNhat.Text = $"Cập nhật lúc {DateTime.Now:HH:mm:ss} · Đồng bộ thời gian thực";
        }
        finally
        {
            _dangCapNhat = false;
        }
    }

    private void DungBangThietBi(IReadOnlyList<ThietBi> danhSach)
    {
        bangThietBi.Rows.Clear();

        foreach (ThietBi thietBi in danhSach)
        {
            bangThietBi.Rows.Add(
                thietBi.Ma,
                thietBi.Ten,
                $"{thietBi.Cpu:0}%",
                $"{thietBi.Ram:0}%",
                MoTa.TenTrangThai(thietBi.TrangThai));
        }
    }

    private void DungBangCanhBao(IReadOnlyList<CanhBao> danhSach)
    {
        bangCanhBao.Rows.Clear();

        foreach (CanhBao canhBao in danhSach)
        {
            bangCanhBao.Rows.Add(
                canhBao.ThoiGian.ToString("HH:mm dd/MM"),
                canhBao.MaThietBi,
                canhBao.NoiDung,
                MoTa.TenMucDo(canhBao.MucDo));
        }
    }

    private void BangThietBi_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (bangThietBi.Columns[e.ColumnIndex].Name != "TrangThai" || e.Value is not string trangThai)
        {
            return;
        }

        Color mau = UiTheme.MauTheoTrangThai(trangThai);
        e.CellStyle!.ForeColor = mau;
        e.CellStyle.SelectionForeColor = mau;
        e.CellStyle.Font = UiTheme.ChuDam9;
    }

    private void BangCanhBao_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (bangCanhBao.Columns[e.ColumnIndex].Name != "MucDo" || e.Value is not string mucDo)
        {
            return;
        }

        Color mau = UiTheme.MauTheoTrangThai(mucDo);
        e.CellStyle!.ForeColor = mau;
        e.CellStyle.SelectionForeColor = mau;
        e.CellStyle.Font = UiTheme.ChuDam9;
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        CapNhat();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        CapNhat();
    }

    /// <summary>Server báo vừa ghi dữ liệu mới: làm mới ngay nếu Dashboard đang hiển thị.</summary>
    public void KhiCoDuLieuMoi()
    {
        if (Visible && !IsDisposed)
        {
            CapNhat();
        }
    }

    private static int PhanTram(int phan, int tong) =>
        tong <= 0 ? 0 : (int)Math.Round(phan * 100D / tong);
}
