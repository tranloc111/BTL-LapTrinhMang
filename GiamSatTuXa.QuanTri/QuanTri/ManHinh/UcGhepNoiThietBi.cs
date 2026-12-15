using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Ghép nối thiết bị: thông tin kết nối Server, danh sách yêu cầu chờ duyệt
/// và danh sách thiết bị đã ghép nối. Thao tác chỉ dành cho Admin.
/// </summary>
public partial class UcGhepNoiThietBi : UcTrangCoBan, ITimKiemNhanh
{
    private readonly PhienNguoiDung _phien;
    private readonly bool _coQuyenDuyet;
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private ThongTinMayChu? _mayChu;
    private IReadOnlyList<YeuCauGhepNoi> _tatCa = Array.Empty<YeuCauGhepNoi>();
    private string _tuKhoa = string.Empty;

    public UcGhepNoiThietBi(PhienNguoiDung phien)
        : base(
            "Ghép nối thiết bị",
            "Phê duyệt yêu cầu ghép nối, cấp mã thiết bị nội bộ và thu hồi quyền ghép nối.")
    {
        _phien = phien;
        _coQuyenDuyet = QuyenHan.DuyetGhepNoi(phien.VaiTro);

        InitializeComponent();
        TaoThongTinMayChu();
        TaoBangYeuCau();
        TaoBangDaGhep();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // Chiều cao tuyệt đối trong Designer không được AutoScale quy đổi khi dựng UC lúc chạy.
        // Gán lại ở hệ toạ độ logic rồi để LogicalToDeviceUnits nhân theo DPI hiện tại.
        layoutGoc.RowStyles[0].SizeType = SizeType.Absolute;
        layoutGoc.RowStyles[0].Height = LogicalToDeviceUnits(108);
        TaiLai();
    }

    public void TimKiem(string tuKhoa)
    {
        _tuKhoa = tuKhoa.Trim();
        TaiLai();
    }

    private void TaoThongTinMayChu()
    {
        _btnLamMoi.Margin = new Padding(LogicalToDeviceUnits(8), 0, 0, 0);
        _btnLamMoi.Anchor = AnchorStyles.None;
        _btnLamMoi.Click += BtnLamMoi_Click;
    }

    internal void CapNhatMayChu(ThongTinMayChu mayChu)
    {
        if (_mayChu == mayChu) return;
        _mayChu = mayChu;

        // Kích thước đặt sau khi form đã auto-scale để tránh nhân đôi theo DPI.
        _btnLamMoi.Size = new Size(LogicalToDeviceUnits(88), LogicalToDeviceUnits(40));

        layoutMayChu.SuspendLayout();
        foreach (var the in layoutMayChu.Controls.OfType<BoGocPanel>().ToArray()) the.Dispose();
        layoutMayChu.Controls.Add(TaoTheThongTin(
            "Địa chỉ IP Server", mayChu.DiaChiIp, "maychu", UiTheme.XanhDam,
            mayChu.DangChay ? "IP đang lắng nghe" : "IP đã cấu hình"), 0, 0);
        layoutMayChu.Controls.Add(TaoTheThongTin(
            "Cổng kết nối", mayChu.Cong.ToString(), "khoa", UiTheme.Xanh,
            $"Máy chủ v{mayChu.PhienBan}"), 1, 0);
        layoutMayChu.Controls.Add(TaoTheThongTin(
            "Trạng thái dịch vụ",
            mayChu.DangChay ? "Đang chạy" : "Gián đoạn",
            mayChu.DangChay ? "tich" : "canhbao",
            mayChu.DangChay ? UiTheme.XanhLa : UiTheme.Do,
            mayChu.DangChay ? "Sẵn sàng nhận yêu cầu ghép nối" : "Kiểm tra dịch vụ Server Controller"), 2, 0);
        if (_btnLamMoi.Parent is null) layoutMayChu.Controls.Add(_btnLamMoi, 3, 0);
        layoutMayChu.ResumeLayout();
    }

    private BoGocPanel TaoTheThongTin(string nhan, string giaTri, string khoa, Color mau, string phu)
    {
        var the = new BoGocPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, LogicalToDeviceUnits(10), LogicalToDeviceUnits(10)),
            Padding = new Padding(LogicalToDeviceUnits(12))
        };

        var luoi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0)
        };
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(52)));
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Ô icon vuông cố định 40x40 (logic), neo trái - trên để TableLayoutPanel không
        // tự ép chiều cao; margin trên 17 logic căn giữa icon theo chiều dọc của thẻ.
        var icon = new BieuTuongIcon
        {
            Khoa = khoa,
            Mau = mau,
            MauNen = Color.FromArgb(26, mau),
            Size = new Size(LogicalToDeviceUnits(40), LogicalToDeviceUnits(40)),
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            Margin = new Padding(0, LogicalToDeviceUnits(17), LogicalToDeviceUnits(12), 0)
        };

        var chu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0)
        };
        chu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chu.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(18)));
        chu.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(28)));
        chu.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(18)));

        chu.Controls.Add(new Label
        {
            Text = nhan,
            Font = UiTheme.ChuDam85,
            ForeColor = UiTheme.ChuPhu,
            AutoSize = false,
            Dock = DockStyle.Fill,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        chu.Controls.Add(new Label
        {
            Text = giaTri,
            Font = UiTheme.ChuNuaDam12,
            ForeColor = mau,
            AutoSize = false,
            Dock = DockStyle.Fill,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);

        chu.Controls.Add(new Label
        {
            Text = phu,
            Font = UiTheme.ChuThuong85,
            ForeColor = UiTheme.ChuMo,
            AutoSize = false,
            Dock = DockStyle.Fill,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 2);

        luoi.Controls.Add(icon, 0, 0);
        luoi.Controls.Add(chu, 1, 0);
        the.Controls.Add(luoi);
        return the;
    }

    private void TaoBangYeuCau()
    {
        UiTheme.DinhDangBang(bangChoDuyet);
        bangChoDuyet.Columns.Add("Ma", "Mã yêu cầu");
        bangChoDuyet.Columns.Add("TenMay", "Tên máy");
        bangChoDuyet.Columns.Add("Ip", "Địa chỉ IP");
        bangChoDuyet.Columns.Add("ThoiGian", "Thời điểm gửi");

        var pheDuyet = new DataGridViewButtonColumn
        {
            Name = "PheDuyet",
            HeaderText = "Phê duyệt",
            Text = "Phê duyệt",
            UseColumnTextForButtonValue = true,
            FlatStyle = FlatStyle.Flat,
            Visible = _coQuyenDuyet
        };
        pheDuyet.DefaultCellStyle.ForeColor = UiTheme.XanhDam;
        pheDuyet.DefaultCellStyle.SelectionForeColor = UiTheme.XanhDam;

        var tuChoi = new DataGridViewButtonColumn
        {
            Name = "TuChoi",
            HeaderText = "Từ chối",
            Text = "Từ chối",
            UseColumnTextForButtonValue = true,
            FlatStyle = FlatStyle.Flat,
            Visible = _coQuyenDuyet
        };
        tuChoi.DefaultCellStyle.ForeColor = UiTheme.Do;
        tuChoi.DefaultCellStyle.SelectionForeColor = UiTheme.Do;

        bangChoDuyet.Columns.Add(pheDuyet);
        bangChoDuyet.Columns.Add(tuChoi);
        bangChoDuyet.Columns["Ma"]!.FillWeight = 55;
        bangChoDuyet.Columns["TenMay"]!.FillWeight = 125;
        bangChoDuyet.Columns["Ip"]!.FillWeight = 85;
        bangChoDuyet.Columns["ThoiGian"]!.FillWeight = 105;
        bangChoDuyet.Columns["PheDuyet"]!.FillWeight = 70;
        bangChoDuyet.Columns["TuChoi"]!.FillWeight = 60;
        bangChoDuyet.CellClick += BangChoDuyet_CellClick;
    }

    private void TaoBangDaGhep()
    {
        UiTheme.DinhDangBang(bangDaGhep);
        bangDaGhep.Columns.Add("TenThietBi", "Tên thiết bị");
        bangDaGhep.Columns.Add("Ma", "Mã thiết bị");
        bangDaGhep.Columns.Add("Ip", "Địa chỉ IP");
        bangDaGhep.Columns.Add("ThoiGian", "Thời gian ghép nối");
        bangDaGhep.Columns.Add("TrangThai", "Trạng thái kết nối");

        var thuHoi = new DataGridViewButtonColumn
        {
            Name = "ThuHoi",
            HeaderText = "Thu hồi",
            Text = "Thu hồi",
            UseColumnTextForButtonValue = true,
            FlatStyle = FlatStyle.Flat,
            Visible = _coQuyenDuyet
        };
        thuHoi.DefaultCellStyle.ForeColor = UiTheme.Cam;
        thuHoi.DefaultCellStyle.SelectionForeColor = UiTheme.Cam;

        bangDaGhep.Columns.Add(thuHoi);
        bangDaGhep.Columns["TenThietBi"]!.FillWeight = 120;
        bangDaGhep.Columns["Ma"]!.FillWeight = 55;
        bangDaGhep.Columns["Ip"]!.FillWeight = 85;
        bangDaGhep.Columns["ThoiGian"]!.FillWeight = 105;
        bangDaGhep.Columns["TrangThai"]!.FillWeight = 80;
        bangDaGhep.Columns["ThuHoi"]!.FillWeight = 65;
        bangDaGhep.CellFormatting += Bang_CellFormatting;
        bangDaGhep.CellClick += BangDaGhep_CellClick;
    }

    private void TaiLai()
    {
        CapNhatMayChu(KhoDichVu.GiamSat.LayThongTinMayChu());
        _tatCa = KhoDichVu.GiamSat.LayYeuCauGhepNoi();

        int choDuyet = _tatCa.Count(y => y.TrangThai == TrangThaiGhepNoi.ChoDuyet);
        int daGhep = _tatCa.Count(y => y.TrangThai == TrangThaiGhepNoi.DaDuyet);

        DungBang(bangChoDuyet, _tatCa.Where(y => y.TrangThai == TrangThaiGhepNoi.ChoDuyet).ToList());
        DungBang(bangDaGhep, _tatCa.Where(y => y.TrangThai == TrangThaiGhepNoi.DaDuyet).ToList());

        lblChoDuyet.Text = $"Yêu cầu ghép nối · {choDuyet} chờ duyệt";
        lblDaGhep.Text = $"Thiết bị đã ghép nối · {daGhep} thiết bị";
        lblDem.Text = $"Tổng {_tatCa.Count} hồ sơ ghép nối · cập nhật {DateTime.Now:HH:mm:ss}";
    }

    private void DungBang(DataGridView bang, IReadOnlyList<YeuCauGhepNoi> danhSach)
    {
        int caoDong = Math.Max(LogicalToDeviceUnits(30), bang.Font.Height + LogicalToDeviceUnits(10));
        bang.SuspendLayout();
        bang.Rows.Clear();

        IEnumerable<YeuCauGhepNoi> nguon = _tuKhoa.Length == 0
            ? danhSach
            : danhSach.Where(y =>
                y.TenMay.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || y.DiaChiIp.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || y.Ma.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                || (y.MaThietBi?.Contains(_tuKhoa, StringComparison.CurrentCultureIgnoreCase) ?? false));

        foreach (YeuCauGhepNoi yeuCau in nguon)
        {
            int chiSo = bang == bangChoDuyet
                ? bang.Rows.Add(
                    yeuCau.Ma,
                    yeuCau.TenMay,
                    yeuCau.DiaChiIp,
                    yeuCau.ThoiGian.ToString("HH:mm:ss dd/MM"),
                    "Phê duyệt",
                    "Từ chối")
                : bang.Rows.Add(
                    yeuCau.TenMay,
                    yeuCau.MaThietBi ?? "—",
                    yeuCau.DiaChiIp,
                    yeuCau.ThoiGian.ToString("HH:mm:ss dd/MM"),
                    TrangThaiKetNoi(yeuCau.MaThietBi),
                    "Thu hồi");

            bang.Rows[chiSo].Tag = yeuCau;
            bang.Rows[chiSo].Height = caoDong;
        }

        bang.ResumeLayout();
    }

    private static string TrangThaiKetNoi(string? maThietBi)
    {
        if (maThietBi is null)
        {
            return "—";
        }

        ThietBi? thietBi = KhoDichVu.GiamSat.LayThietBi().FirstOrDefault(t => t.Ma == maThietBi);
        return thietBi is null ? "Không còn quản lý" : Services.MoTa.TenTrangThai(thietBi.TrangThai);
    }

    private void BangChoDuyet_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (!_coQuyenDuyet || e.RowIndex < 0 || bangChoDuyet.Rows[e.RowIndex].Tag is not YeuCauGhepNoi yeuCau)
        {
            return;
        }

        string cot = bangChoDuyet.Columns[e.ColumnIndex].Name;
        if (cot != "PheDuyet" && cot != "TuChoi")
        {
            return;
        }

        KetQuaThaoTac ketQua = cot == "PheDuyet"
            ? KhoDichVu.GiamSat.PheDuyetGhepNoi(yeuCau.Ma)
            : KhoDichVu.GiamSat.TuChoiGhepNoi(yeuCau.Ma);

        GhiNhatKy(
            cot == "PheDuyet" ? "Phê duyệt ghép nối" : "Từ chối ghép nối",
            ketQua.ThongDiep,
            cot == "PheDuyet" ? MucNhatKy.ThongTin : MucNhatKy.CanhBao);

        ThongBao(ketQua);
        TaiLai();
    }

    private void BangDaGhep_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (!_coQuyenDuyet || e.RowIndex < 0 || bangDaGhep.Columns[e.ColumnIndex].Name != "ThuHoi"
            || bangDaGhep.Rows[e.RowIndex].Tag is not YeuCauGhepNoi yeuCau)
        {
            return;
        }

        DialogResult xacNhan = MessageBox.Show(
            this,
            $"Thu hồi quyền ghép nối của {yeuCau.TenMay} ({yeuCau.MaThietBi})?",
            "Xác nhận thu hồi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.ThuHoiGhepNoi(yeuCau.Ma);
        GhiNhatKy("Thu hồi ghép nối", ketQua.ThongDiep, MucNhatKy.CanhBao);
        ThongBao(ketQua);
        TaiLai();
    }

    private void BtnLamMoi_Click(object? sender, EventArgs e) => TaiLai();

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

    private void ThongBao(KetQuaThaoTac ketQua) => MessageBox.Show(
        this,
        ketQua.ThongDiep,
        ketQua.ThanhCong ? "Hoàn tất" : "Không thể thực hiện",
        MessageBoxButtons.OK,
        ketQua.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

    private void GhiNhatKy(string nguon, string noiDung, MucNhatKy muc) =>
        KhoDichVu.NhatKy.Ghi(nguon, noiDung, _phien.TenDangNhap, muc, _phien.VaiTro);
}
