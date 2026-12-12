using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Quản lý thiết bị: thẻ thống kê, danh sách 10 cột, tìm kiếm/lọc/sắp xếp,
/// quản lý nhóm và mở trang chi tiết thiết bị.
/// </summary>
public partial class UcQuanLyThietBi : UcTrangCoBan, ITimKiemNhanh, ICapNhatTrucTiep
{
    private readonly PhienNguoiDung _phien;
    private readonly TheKpi[] _kpi = new TheKpi[4];
    private readonly OTextBox _oTimKiem = new() { GoiY = "Tìm theo tên máy, mã thiết bị, IP..." };
    private readonly ComboBox _cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboNhom = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboSapXep = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnXemChiTiet = UiTheme.TaoNutPhu("Xem chi tiết");
    private readonly Button _btnQuanLyNhom = UiTheme.TaoNutPhu("Quản lý nhóm");
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private IReadOnlyList<ThietBiChiTiet> _tatCa = Array.Empty<ThietBiChiTiet>();

    public UcQuanLyThietBi(PhienNguoiDung phien)
        : base(
            "Quản lý thiết bị",
            "Danh sách máy trạm đã đăng ký, nhóm thiết bị, kết nối và thời gian gửi dữ liệu gần nhất.")
    {
        _phien = phien;

        InitializeComponent();
        TaoTheKpi();
        TaoThanhCongCu();
        TaoCotBang();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // RowStyle tuyệt đối không được AutoScale theo DPI, tự quy đổi trước khi xếp thẻ KPI.
        layoutGoc.RowStyles[0].Height = LogicalToDeviceUnits(112);
        TaiLai();
    }

    public void TimKiem(string tuKhoa)
    {
        _oTimKiem.GiaTri = tuKhoa;
        ApDungLoc();
    }

    private void TaoTheKpi()
    {
        for (int i = 0; i < _kpi.Length; i++)
        {
            var the = new TheKpi
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, i == _kpi.Length - 1 ? 0 : 12, 0)
            };

            _kpi[i] = the;
            layoutKpi.Controls.Add(the, i, 0);
        }
    }

    private void TaoThanhCongCu()
    {
        thanhCongCu.Dock = DockStyle.Top;
        thanhCongCu.WrapContents = true;
        thanhCongCu.Padding = new Padding(0, 0, 0, 4);

        _oTimKiem.Height = LogicalToDeviceUnits(40);
        _oTimKiem.Width = LogicalToDeviceUnits(260);
        _oTimKiem.Margin = new Padding(0, 0, 8, 4);

        _cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Online", "Offline", "Cảnh báo" });
        _cboTrangThai.SelectedIndex = 0;
        _cboNhom.Items.Add("Tất cả nhóm");
        _cboNhom.SelectedIndex = 0;
        _cboSapXep.Items.AddRange(new object[]
        {
            "Thời gian gửi (mới nhất)", "Thời gian gửi (cũ nhất)", "Tên máy (A–Z)"
        });
        _cboSapXep.SelectedIndex = 0;

        ChuanHoaCombo(_cboTrangThai, 112);
        ChuanHoaCombo(_cboNhom, 140);
        ChuanHoaCombo(_cboSapXep, 170);

        _btnXemChiTiet.Height = LogicalToDeviceUnits(40);
        _btnXemChiTiet.Width = LogicalToDeviceUnits(116);
        _btnXemChiTiet.Margin = new Padding(0, 2, 8, 4);
        _btnXemChiTiet.Enabled = false;
        _btnXemChiTiet.Click += BtnXemChiTiet_Click;

        _btnQuanLyNhom.Height = LogicalToDeviceUnits(40);
        _btnQuanLyNhom.Width = LogicalToDeviceUnits(120);
        _btnQuanLyNhom.Margin = new Padding(0, 2, 8, 4);
        _btnQuanLyNhom.Visible = QuyenHan.QuanLyThietBi(_phien.VaiTro);
        _btnQuanLyNhom.Click += BtnQuanLyNhom_Click;

        _btnLamMoi.Height = LogicalToDeviceUnits(40);
        _btnLamMoi.Width = LogicalToDeviceUnits(90);
        _btnLamMoi.Margin = new Padding(0, 2, 0, 4);
        _btnLamMoi.Click += BtnLamMoi_Click;

        // Hai hàng có chủ đích: hàng trên là tìm kiếm + bộ lọc, hàng dưới là các nút thao tác.
        thanhCongCu.Controls.Add(_oTimKiem);
        thanhCongCu.Controls.Add(TaoNhan("Trạng thái"));
        thanhCongCu.Controls.Add(_cboTrangThai);
        thanhCongCu.Controls.Add(TaoNhan("Nhóm"));
        thanhCongCu.Controls.Add(_cboNhom);
        thanhCongCu.Controls.Add(TaoNhan("Sắp xếp"));
        thanhCongCu.Controls.Add(_cboSapXep);
        thanhCongCu.SetFlowBreak(_cboSapXep, true);
        thanhCongCu.Controls.Add(_btnXemChiTiet);
        thanhCongCu.Controls.Add(_btnQuanLyNhom);
        thanhCongCu.Controls.Add(_btnLamMoi);
    }

    private void ChuanHoaCombo(ComboBox combo, int chieuRong)
    {
        combo.Width = LogicalToDeviceUnits(chieuRong);
        combo.Height = LogicalToDeviceUnits(34);
        combo.Margin = new Padding(0, 3, 8, 4);
        combo.SelectedIndexChanged += ComboLoc_SelectedIndexChanged;
    }

    private static Label TaoNhan(string chu) => new()
    {
        Text = chu,
        Font = UiTheme.ChuDam85,
        ForeColor = UiTheme.ChuPhu,
        AutoSize = true,
        Margin = new Padding(6, 12, 4, 4)
    };

    private void TaoCotBang()
    {
        UiTheme.DinhDangBang(bangThietBi);

        bangThietBi.Columns.Add("TenMay", "Tên máy tính");
        bangThietBi.Columns.Add("Ma", "Mã thiết bị");
        bangThietBi.Columns.Add("Ip", "Địa chỉ IP");
        bangThietBi.Columns.Add("NguoiDung", "Tên người dùng Windows");
        bangThietBi.Columns.Add("HeDieuHanh", "Hệ điều hành");
        bangThietBi.Columns.Add("Cpu", "CPU");
        bangThietBi.Columns.Add("Ram", "RAM");
        bangThietBi.Columns.Add("Nhom", "Nhóm thiết bị");
        bangThietBi.Columns.Add("TrangThai", "Trạng thái kết nối");
        bangThietBi.Columns.Add("ThoiGian", "Thời gian gửi dữ liệu gần nhất");

        int[] trongSo = { 150, 55, 90, 125, 100, 45, 45, 100, 85, 125 };
        for (int i = 0; i < trongSo.Length; i++)
        {
            bangThietBi.Columns[i]!.FillWeight = trongSo[i];
        }

        bangThietBi.CellFormatting += BangThietBi_CellFormatting;
        bangThietBi.CellDoubleClick += BangThietBi_CellDoubleClick;
        bangThietBi.SelectionChanged += BangThietBi_SelectionChanged;
    }

    private void TaiLai()
    {
        string? nhomDangChon = _cboNhom.SelectedItem as string;
        TaiDuLieu();
        CapNhatKpi();

        _cboNhom.Items.Clear();
        _cboNhom.Items.Add("Tất cả nhóm");
        _cboNhom.Items.Add("Chưa phân nhóm");
        foreach (NhomThietBi nhom in KhoDichVu.GiamSat.LayNhomThietBi())
        {
            _cboNhom.Items.Add(nhom.Ten);
        }

        _cboNhom.SelectedItem = _cboNhom.Items.Contains(nhomDangChon) ? nhomDangChon : "Tất cả nhóm";
        ApDungLoc();
    }

    private void TaiDuLieu() => _tatCa = KhoDichVu.GiamSat.LayChiTietThietBi();

    private void CapNhatKpi()
    {
        ThongKeTongQuan thongKe = KhoDichVu.GiamSat.LayThongKe();

        _kpi[0].Dat(
            "Tổng số thiết bị", "thietbi", thongKe.TongThietBi.ToString(),
            "Đã đăng ký trong hệ thống", UiTheme.ChuPhu, UiTheme.XanhDam);
        _kpi[1].Dat(
            "Thiết bị Online", "maychu", thongKe.Online.ToString(),
            $"{PhanTram(thongKe.Online, thongKe.TongThietBi)}% tổng thiết bị", UiTheme.XanhLa, UiTheme.XanhLa);
        _kpi[2].Dat(
            "Thiết bị Offline", "ghepnoi", thongKe.Offline.ToString(),
            "Cần kiểm tra kết nối", UiTheme.Do, UiTheme.Do);
        _kpi[3].Dat(
            "Thiết bị đang có cảnh báo", "canhbao", thongKe.CoCanhBao.ToString(),
            $"{KhoDichVu.GiamSat.SoCanhBaoChuaXuLy} cảnh báo chưa xử lý", UiTheme.Cam, UiTheme.Cam);
    }

    /// <summary>Server báo vừa ghi dữ liệu mới: cập nhật danh sách mà không dựng lại bộ lọc nhóm.</summary>
    public void KhiCoDuLieuMoi()
    {
        if (!Visible || IsDisposed)
        {
            return;
        }

        string? maDangChon = (bangThietBi.CurrentRow?.Tag as ThietBiChiTiet)?.Ma;
        TaiDuLieu();
        CapNhatKpi();
        ApDungLoc();

        if (maDangChon is null)
        {
            return;
        }

        foreach (DataGridViewRow dong in bangThietBi.Rows)
        {
            if (dong.Tag is ThietBiChiTiet thietBi
                && string.Equals(thietBi.Ma, maDangChon, StringComparison.Ordinal))
            {
                bangThietBi.CurrentCell = dong.Cells[0];
                break;
            }
        }
    }

    private void ApDungLoc()
    {
        string tuKhoa = _oTimKiem.GiaTri.Trim();
        string trangThai = _cboTrangThai.SelectedItem?.ToString() ?? "Tất cả";
        string nhom = _cboNhom.SelectedItem?.ToString() ?? "Tất cả nhóm";
        string? maNhomLoc = null;

        if (nhom == "Chưa phân nhóm")
        {
            maNhomLoc = string.Empty;
        }
        else if (nhom != "Tất cả nhóm")
        {
            maNhomLoc = KhoDichVu.GiamSat.LayNhomThietBi()
                .FirstOrDefault(n => n.Ten == nhom)?.Ma;
            if (maNhomLoc is null)
            {
                maNhomLoc = string.Empty;
            }
        }

        IEnumerable<ThietBiChiTiet> truyVan = _tatCa;

        if (tuKhoa.Length > 0)
        {
            truyVan = truyVan.Where(t =>
                t.TenHienThi.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.TenMay.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.Ma.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.DiaChiIp.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || t.NguoiDungWindows.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase));
        }

        if (trangThai != "Tất cả")
        {
            TrangThaiThietBi? canLoc = trangThai switch
            {
                "Online" => TrangThaiThietBi.Online,
                "Offline" => TrangThaiThietBi.Offline,
                "Cảnh báo" => TrangThaiThietBi.CanhBao,
                _ => null
            };

            if (canLoc is not null)
            {
                truyVan = truyVan.Where(t => t.TrangThai == canLoc);
            }
        }

        if (maNhomLoc is not null)
        {
            truyVan = maNhomLoc.Length == 0
                ? truyVan.Where(t => t.MaNhom is null)
                : truyVan.Where(t => t.MaNhom == maNhomLoc);
        }

        List<ThietBiChiTiet> ketQua = _cboSapXep.SelectedIndex switch
        {
            1 => truyVan.OrderBy(t => t.ThoiGianGuiCuoi).ToList(),
            2 => truyVan.OrderBy(t => t.TenHienThi, StringComparer.CurrentCulture).ToList(),
            _ => truyVan.OrderByDescending(t => t.ThoiGianGuiCuoi).ToList()
        };

        DungDong(ketQua);
    }

    private void DungDong(IReadOnlyList<ThietBiChiTiet> danhSach)
    {
        int caoDong = Math.Max(LogicalToDeviceUnits(30), bangThietBi.Font.Height + LogicalToDeviceUnits(10));
        var cacNhom = KhoDichVu.GiamSat.LayNhomThietBi();

        bangThietBi.SuspendLayout();
        bangThietBi.Rows.Clear();

        foreach (ThietBiChiTiet t in danhSach)
        {
            string tenNhom = t.MaNhom is null
                ? "Chưa phân nhóm"
                : cacNhom.FirstOrDefault(n => n.Ma == t.MaNhom)?.Ten ?? "Chưa phân nhóm";

            int chiSo = bangThietBi.Rows.Add(
                t.TenHienThi,
                t.Ma,
                t.DiaChiIp,
                t.NguoiDungWindows,
                t.HeDieuHanh,
                $"{thongKeCpu(t.Ma):0}%",
                $"{thongKeRam(t.Ma):0}%",
                tenNhom,
                Services.MoTa.TenTrangThai(t.TrangThai),
                t.ThoiGianGuiCuoi.ToString("HH:mm:ss dd/MM"));

            bangThietBi.Rows[chiSo].Tag = t;
            bangThietBi.Rows[chiSo].Height = caoDong;
        }

        bangThietBi.ResumeLayout();
        lblDem.Text = $"{danhSach.Count}/{_tatCa.Count} thiết bị · cập nhật {DateTime.Now:HH:mm:ss}";
    }

    private double thongKeCpu(string ma) =>
        KhoDichVu.GiamSat.LayThietBi().FirstOrDefault(t => t.Ma == ma)?.Cpu ?? 0;

    private double thongKeRam(string ma) =>
        KhoDichVu.GiamSat.LayThietBi().FirstOrDefault(t => t.Ma == ma)?.Ram ?? 0;

    private static int PhanTram(int soLuong, int tongSo) =>
        tongSo == 0 ? 0 : (int)Math.Round(soLuong * 100D / tongSo);

    private void BangThietBi_SelectionChanged(object? sender, EventArgs e) =>
        _btnXemChiTiet.Enabled = bangThietBi.CurrentRow is not null && bangThietBi.CurrentRow.Index >= 0;

    private void BangThietBi_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            MoChiTiet();
        }
    }

    private void BtnXemChiTiet_Click(object? sender, EventArgs e) => MoChiTiet();

    private void MoChiTiet()
    {
        if (bangThietBi.CurrentRow?.Tag is not ThietBiChiTiet chiTiet)
        {
            return;
        }

        using var chiTietForm = new FrmChiTietThietBi(_phien, chiTiet.Ma);
        chiTietForm.SuKienThayDoi += (_, _) => TaiLai();
        chiTietForm.ShowDialog(this);
    }

    private void BtnQuanLyNhom_Click(object? sender, EventArgs e)
    {
        using var quanLyNhom = new FrmQuanLyNhom(_phien);
        quanLyNhom.SuKienThayDoi += (_, _) => TaiLai();
        quanLyNhom.ShowDialog(this);
    }

    private void BtnLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        TaiLai();
    }

    private void ComboLoc_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (IsHandleCreated)
        {
            ApDungLoc();
        }
    }

    private static void BangThietBi_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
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
