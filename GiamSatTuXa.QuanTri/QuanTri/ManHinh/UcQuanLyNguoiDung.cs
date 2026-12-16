using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.ManHinh;

/// <summary>
/// Quản lý người dùng: thống kê tài khoản, danh sách, tạo/sửa/khóa/mở khóa/đặt lại mật khẩu/xóa.
/// Operator chỉ được xem; mọi nút quản trị bị khóa ngay trên giao diện.
/// </summary>
public partial class UcQuanLyNguoiDung : UcTrangCoBan, ITimKiemNhanh
{
    private readonly PhienNguoiDung _phien;
    private readonly TheKpi[] _kpi = new TheKpi[4];
    private readonly OTextBox _oTimKiem = new() { GoiY = "Tìm tên đăng nhập hoặc họ tên..." };
    private readonly ComboBox _cboVaiTro = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnTao = UiTheme.TaoNutChinh("Tạo tài khoản");
    private readonly Button _btnSua = UiTheme.TaoNutPhu("Chỉnh sửa");
    private readonly Button _btnKhoa = UiTheme.TaoNutPhu("Khóa tài khoản");
    private readonly Button _btnDatLai = UiTheme.TaoNutPhu("Đặt lại mật khẩu");
    private readonly Button _btnXoa = UiTheme.TaoNutPhu("Xóa tài khoản");
    private readonly Button _btnLamMoi = UiTheme.TaoNutPhu("Làm mới");
    private readonly Label _lblKetQua = new();
    private readonly bool _coQuyen;
    private IReadOnlyList<TaiKhoanNguoiDung> _tatCa = Array.Empty<TaiKhoanNguoiDung>();
    private TaiKhoanNguoiDung? _dangChon;
    private bool _dangTai;

    public UcQuanLyNguoiDung()
        : this(new PhienNguoiDung
        {
            TenDangNhap = "admin",
            TenHienThi = "Quản trị viên",
            VaiTro = VaiTro.Admin
        })
    {
    }

    public UcQuanLyNguoiDung(PhienNguoiDung phien)
        : base(
            "Quản lý người dùng",
            "Tài khoản quản trị, vai trò, thời gian tạo, lần đăng nhập gần nhất và trạng thái khóa.")
    {
        _phien = phien;
        _coQuyen = QuyenHan.QuanLyNguoiDung(phien.VaiTro);

        InitializeComponent();
        TaoDieuKhien();
        TaoCotBang();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        layoutGoc.RowStyles[0].Height = LogicalToDeviceUnits(112);
        TaiLai();
    }

    public void TimKiem(string tuKhoa)
    {
        _oTimKiem.GiaTri = tuKhoa;
        ApDungLoc();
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
            layoutKpi.Controls.Add(_kpi[i], i, 0);
        }

        _oTimKiem.Height = LogicalToDeviceUnits(40);
        _oTimKiem.Width = LogicalToDeviceUnits(240);
        _oTimKiem.Margin = new Padding(0, 2, 8, 4);
        _oTimKiem.SuKienThayDoi += (_, _) => ApDungLoc();

        _cboVaiTro.Items.AddRange(new object[] { "Tất cả vai trò", "Admin", "Operator" });
        _cboVaiTro.SelectedIndex = 0;
        _cboTrangThai.Items.AddRange(new object[]
        {
            "Tất cả trạng thái",
            GiamSatTuXa.QuanTri.Services.MoTa.TenTrangThaiTaiKhoan(TrangThaiTaiKhoan.DangHoatDong),
            GiamSatTuXa.QuanTri.Services.MoTa.TenTrangThaiTaiKhoan(TrangThaiTaiKhoan.TamKhoa),
            GiamSatTuXa.QuanTri.Services.MoTa.TenTrangThaiTaiKhoan(TrangThaiTaiKhoan.NgungHoatDong)
        });
        _cboTrangThai.SelectedIndex = 0;

        ChuanHoaCombo(_cboVaiTro, 130);
        ChuanHoaCombo(_cboTrangThai, 150);
        _cboVaiTro.SelectedIndexChanged += (_, _) => ApDungLoc();
        _cboTrangThai.SelectedIndexChanged += (_, _) => ApDungLoc();

        ChuanHoaNut(_btnTao, 130, true);
        _btnTao.Click += BtnTao_Click;
        _btnTao.Enabled = _coQuyen;

        ChuanHoaNut(_btnSua, 100);
        _btnSua.Click += BtnSua_Click;

        ChuanHoaNut(_btnKhoa, 120);
        _btnKhoa.Click += BtnKhoa_Click;

        ChuanHoaNut(_btnDatLai, 130);
        _btnDatLai.Click += BtnDatLai_Click;

        ChuanHoaNut(_btnXoa, 100);
        _btnXoa.Click += BtnXoa_Click;

        ChuanHoaNut(_btnLamMoi, 90);
        _btnLamMoi.Click += BtnLamMoi_Click;

        thanhCongCu.Controls.Add(_oTimKiem);
        thanhCongCu.Controls.Add(TaoNhan("Vai trò"));
        thanhCongCu.Controls.Add(_cboVaiTro);
        thanhCongCu.Controls.Add(TaoNhan("Trạng thái"));
        thanhCongCu.Controls.Add(_cboTrangThai);
        thanhCongCu.SetFlowBreak(_cboTrangThai, true);
        thanhCongCu.Controls.Add(_btnTao);
        thanhCongCu.Controls.Add(_btnSua);
        thanhCongCu.Controls.Add(_btnKhoa);
        thanhCongCu.Controls.Add(_btnDatLai);
        thanhCongCu.Controls.Add(_btnXoa);
        thanhCongCu.Controls.Add(_btnLamMoi);

        _lblKetQua.Font = UiTheme.ChuDam85;
        _lblKetQua.ForeColor = UiTheme.ChuMo;
        _lblKetQua.AutoSize = true;
        _lblKetQua.Margin = new Padding(8, 12, 0, 4);
        thanhCongCu.Controls.Add(_lblKetQua);

        if (!_coQuyen)
        {
            _lblKetQua.Text = "Chế độ chỉ đọc · Operator không được tạo/sửa/khóa/xóa tài khoản";
            _lblKetQua.ForeColor = UiTheme.Cam;
        }

        CapNhatNut();
    }

    private void TaoCotBang()
    {
        UiTheme.DinhDangBang(bangNguoiDung);

        bangNguoiDung.Columns.Add("TenDangNhap", "Tên đăng nhập");
        bangNguoiDung.Columns.Add("HoTen", "Họ và tên");
        bangNguoiDung.Columns.Add("VaiTro", "Vai trò");
        bangNguoiDung.Columns.Add("NgayTao", "Ngày tạo tài khoản");
        bangNguoiDung.Columns.Add("DangNhapGanNhat", "Lần đăng nhập gần nhất");
        bangNguoiDung.Columns.Add("TrangThai", "Trạng thái tài khoản");
        bangNguoiDung.Columns.Add("DoiMatKhau", "Đổi MK lần đầu");

        int[] trongSo = { 120, 170, 80, 100, 125, 120, 90 };
        for (int i = 0; i < trongSo.Length; i++)
        {
            bangNguoiDung.Columns[i].FillWeight = trongSo[i];
        }

        bangNguoiDung.CellFormatting += Bang_CellFormatting;
        bangNguoiDung.SelectionChanged += Bang_SelectionChanged;
        bangNguoiDung.CellDoubleClick += Bang_CellDoubleClick;
    }

    private void ChuanHoaCombo(ComboBox combo, int chieuRong)
    {
        combo.Width = LogicalToDeviceUnits(chieuRong);
        combo.Height = LogicalToDeviceUnits(34);
        combo.Margin = new Padding(0, 3, 8, 4);
    }

    private void ChuanHoaNut(Button nut, int chieuRong, bool chinh = false)
    {
        nut.Dock = DockStyle.None;
        nut.Width = LogicalToDeviceUnits(chieuRong);
        nut.Height = LogicalToDeviceUnits(40);
        nut.Margin = new Padding(0, 2, 8, 4);
        nut.Enabled = _coQuyen;

        if (!chinh)
        {
            nut.BackColor = UiTheme.NenChinh;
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

    private void BtnLamMoi_Click(object? sender, EventArgs e)
    {
        KhoDichVu.GiamSat.LamMoi();
        TaiLai();
    }

    private void TaiLai()
    {
        string? tenDangChon = _dangChon?.TenDangNhap;
        _tatCa = KhoDichVu.NguoiDung.LayTatCa();

        int tong = _tatCa.Count;
        int hoatDong = _tatCa.Count(t => t.TrangThai == TrangThaiTaiKhoan.DangHoatDong);
        int biKhoa = _tatCa.Count(t => t.TrangThai == TrangThaiTaiKhoan.TamKhoa);
        int admin = _tatCa.Count(t => t.VaiTro == VaiTro.Admin);

        _kpi[0].Dat("Tổng số tài khoản", "nguoidung", tong.ToString(), "Toàn bộ tài khoản hệ thống", UiTheme.ChuPhu, UiTheme.XanhDam);
        _kpi[1].Dat("Đang hoạt động", "tich", hoatDong.ToString(), $"{PhanTram(hoatDong, tong)}% tổng tài khoản", UiTheme.XanhLa, UiTheme.XanhLa);
        _kpi[2].Dat("Tài khoản bị khóa", "khoa", biKhoa.ToString(), "Tạm khóa, không thể đăng nhập", UiTheme.Cam, UiTheme.Cam);
        _kpi[3].Dat("Số Admin", "quantri", admin.ToString(), $"{_tatCa.Count(t => t.VaiTro == VaiTro.Admin && t.TrangThai == TrangThaiTaiKhoan.DangHoatDong)} đang hoạt động", UiTheme.XanhDam, UiTheme.XanhDam);

        ApDungLoc();
        _dangChon = _tatCa.FirstOrDefault(t => t.TenDangNhap == tenDangChon);
        if (_dangChon is null)
        {
            bangNguoiDung.ClearSelection();
        }

        CapNhatNut();
    }

    private void ApDungLoc()
    {
        if (_dangTai)
        {
            return;
        }

        string tuKhoa = _oTimKiem.GiaTri.Trim();
        VaiTro? vaiTro = _cboVaiTro.SelectedIndex switch
        {
            1 => VaiTro.Admin,
            2 => VaiTro.Operator,
            _ => null
        };

        TrangThaiTaiKhoan? trangThai = _cboTrangThai.SelectedIndex switch
        {
            1 => TrangThaiTaiKhoan.DangHoatDong,
            2 => TrangThaiTaiKhoan.TamKhoa,
            3 => TrangThaiTaiKhoan.NgungHoatDong,
            _ => null
        };

        List<TaiKhoanNguoiDung> ketQua = _tatCa
            .Where(t => vaiTro is null || t.VaiTro == vaiTro)
            .Where(t => trangThai is null || t.TrangThai == trangThai)
            .Where(t => tuKhoa.Length == 0 ||
                        t.TenDangNhap.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                        t.HoTen.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase))
            .ToList();

        DungBang(ketQua);
    }

    private void DungBang(IReadOnlyList<TaiKhoanNguoiDung> danhSach)
    {
        _dangTai = true;
        int caoDong = Math.Max(LogicalToDeviceUnits(30), bangNguoiDung.Font.Height + LogicalToDeviceUnits(10));

        bangNguoiDung.SuspendLayout();
        bangNguoiDung.Rows.Clear();

        foreach (TaiKhoanNguoiDung taiKhoan in danhSach)
        {
            int chiSo = bangNguoiDung.Rows.Add(
                taiKhoan.TenDangNhap,
                taiKhoan.HoTen,
                taiKhoan.VaiTro.ToString(),
                taiKhoan.NgayTao.ToString("dd/MM/yyyy"),
                taiKhoan.DangNhapGanNhat?.ToString("HH:mm dd/MM/yyyy") ?? "Chưa đăng nhập",
                GiamSatTuXa.QuanTri.Services.MoTa.TenTrangThaiTaiKhoan(taiKhoan.TrangThai),
                taiKhoan.BatBuocDoiMatKhau ? "Có" : "Không");

            bangNguoiDung.Rows[chiSo].Tag = taiKhoan;
            bangNguoiDung.Rows[chiSo].Height = caoDong;
        }

        bangNguoiDung.ResumeLayout();
        bangNguoiDung.ClearSelection();
        _dangTai = false;

        lblDem.Text = $"{danhSach.Count}/{_tatCa.Count} tài khoản · cập nhật {DateTime.Now:HH:mm:ss}";
    }

    private void Bang_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dangTai || bangNguoiDung.CurrentRow?.Tag is not TaiKhoanNguoiDung taiKhoan)
        {
            return;
        }

        _dangChon = taiKhoan;
        CapNhatNut();
    }

    private void Bang_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && _coQuyen)
        {
            BtnSua_Click(sender, EventArgs.Empty);
        }
    }

    private void CapNhatNut()
    {
        if (!_coQuyen)
        {
            _btnTao.Enabled = false;
            _btnSua.Enabled = false;
            _btnKhoa.Enabled = false;
            _btnDatLai.Enabled = false;
            _btnXoa.Enabled = false;
            _btnKhoa.Text = "Khóa tài khoản";
            return;
        }

        bool coChon = _dangChon is not null;
        bool laChinhMinh = coChon &&
                           string.Equals(_dangChon!.TenDangNhap, _phien.TenDangNhap, StringComparison.OrdinalIgnoreCase);

        _btnSua.Enabled = coChon;
        _btnKhoa.Enabled = coChon && !laChinhMinh;
        _btnDatLai.Enabled = coChon && !laChinhMinh;
        _btnXoa.Enabled = coChon && !laChinhMinh;
        _btnKhoa.Text = _dangChon?.TrangThai == TrangThaiTaiKhoan.DangHoatDong
            ? "Khóa tài khoản"
            : "Mở khóa";
    }

    private void Bang_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is not string giaTri || e.CellStyle is null)
        {
            return;
        }

        if (e.ColumnIndex == 5)
        {
            Color mau = UiTheme.MauTheoTrangThai(giaTri);
            if (mau != UiTheme.ChuChinh)
            {
                e.CellStyle.ForeColor = mau;
                e.CellStyle.SelectionForeColor = mau;
                e.CellStyle.Font = UiTheme.ChuDam9;
            }

            return;
        }

        if (e.ColumnIndex == 2)
        {
            e.CellStyle.ForeColor = giaTri == "Admin" ? UiTheme.XanhDam : UiTheme.ChuPhu;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            return;
        }

        if (e.ColumnIndex == 6 && giaTri == "Có")
        {
            e.CellStyle.ForeColor = UiTheme.Cam;
            e.CellStyle.SelectionForeColor = UiTheme.Cam;
            e.CellStyle.Font = UiTheme.ChuDam85;
        }
    }

    private void BtnTao_Click(object? sender, EventArgs e)
    {
        if (!_coQuyen)
        {
            return;
        }

        using var hopThoai = new FrmTaiKhoan();
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.NguoiDung.TaoTaiKhoan(
            hopThoai.TenDangNhap,
            hopThoai.HoTen,
            hopThoai.VaiTro,
            hopThoai.MatKhauTam,
            _phien.TenDangNhap,
            hopThoai.BatBuocDoiMatKhau);

        GhiNhatKy("Tạo tài khoản", ketQua, hopThoai.TenDangNhap);
        HienThiKetQua(ketQua);
        TaiLai();
    }

    private void BtnSua_Click(object? sender, EventArgs e)
    {
        if (!_coQuyen || _dangChon is null)
        {
            return;
        }

        TaiKhoanNguoiDung taiKhoan = _dangChon;
        bool laChinhMinh = string.Equals(taiKhoan.TenDangNhap, _phien.TenDangNhap, StringComparison.OrdinalIgnoreCase);

        using var hopThoai = new FrmTaiKhoan(taiKhoan, khoaVaiTro: laChinhMinh);
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.NguoiDung.CapNhatTaiKhoan(
            taiKhoan.TenDangNhap,
            hopThoai.HoTen,
            hopThoai.VaiTro,
            _phien.TenDangNhap);

        GhiNhatKy("Chỉnh sửa tài khoản", ketQua, taiKhoan.TenDangNhap);
        HienThiKetQua(ketQua);
        TaiLai();
    }

    private void BtnKhoa_Click(object? sender, EventArgs e)
    {
        if (!_coQuyen || _dangChon is null)
        {
            return;
        }

        TaiKhoanNguoiDung taiKhoan = _dangChon;
        bool dangHoatDong = taiKhoan.TrangThai == TrangThaiTaiKhoan.DangHoatDong;
        string cauHoi = dangHoatDong
            ? $"Khóa tài khoản \"{taiKhoan.TenDangNhap}\"? Người dùng sẽ không thể đăng nhập cho đến khi được mở khóa."
            : $"Mở khóa tài khoản \"{taiKhoan.TenDangNhap}\"?";

        if (MessageBox.Show(this, cauHoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        KetQuaThaoTac ketQua = dangHoatDong
            ? KhoDichVu.NguoiDung.KhoaTaiKhoan(taiKhoan.TenDangNhap, _phien.TenDangNhap)
            : KhoDichVu.NguoiDung.MoKhoaTaiKhoan(taiKhoan.TenDangNhap, _phien.TenDangNhap);

        GhiNhatKy(dangHoatDong ? "Khóa tài khoản" : "Mở khóa tài khoản", ketQua, taiKhoan.TenDangNhap);
        HienThiKetQua(ketQua);
        TaiLai();
    }

    private void BtnDatLai_Click(object? sender, EventArgs e)
    {
        if (!_coQuyen || _dangChon is null)
        {
            return;
        }

        TaiKhoanNguoiDung taiKhoan = _dangChon;
        using var hopThoai = new FrmDatLaiMatKhau(taiKhoan);
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.NguoiDung.DatLaiMatKhau(
            taiKhoan.TenDangNhap,
            hopThoai.MatKhauTam,
            _phien.TenDangNhap);

        GhiNhatKy("Đặt lại mật khẩu tạm", ketQua, taiKhoan.TenDangNhap);
        HienThiKetQua(ketQua);
        TaiLai();
    }

    private void BtnXoa_Click(object? sender, EventArgs e)
    {
        if (!_coQuyen || _dangChon is null)
        {
            return;
        }

        TaiKhoanNguoiDung taiKhoan = _dangChon;
        if (MessageBox.Show(
                this,
                $"Xóa vĩnh viễn tài khoản \"{taiKhoan.TenDangNhap}\"? Thao tác này không thể hoàn tác.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.NguoiDung.XoaTaiKhoan(taiKhoan.TenDangNhap, _phien.TenDangNhap);
        GhiNhatKy("Xóa tài khoản", ketQua, taiKhoan.TenDangNhap);
        HienThiKetQua(ketQua);
        TaiLai();
    }

    private void GhiNhatKy(string hanhDong, KetQuaThaoTac ketQua, string tenTaiKhoan) =>
        KhoDichVu.NhatKy.GhiThaoTacQuanTri(
            $"{hanhDong}: {ketQua.ThongDiep} (tài khoản đích: {tenTaiKhoan})",
            _phien,
            null,
            ketQua.ThanhCong ? "Thành công" : "Thất bại");

    private void HienThiKetQua(KetQuaThaoTac ketQua)
    {
        _lblKetQua.Text = ketQua.ThongDiep;
        _lblKetQua.ForeColor = ketQua.ThanhCong ? UiTheme.XanhLa : UiTheme.Do;
    }

    private static string PhanTram(int phan, int tong) =>
        tong <= 0 ? "0" : (100D * phan / tong).ToString("0");
}
