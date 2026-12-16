using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri;

/// <summary>
/// Quản lý nhóm thiết bị: tạo/đổi tên/xóa nhóm và gán hoặc bỏ gán thiết bị.
/// Mọi thay đổi đi qua IDichVuGiamSat và được ghi vào nhật ký chung.
/// </summary>
public sealed class FrmQuanLyNhom : Form
{
    private readonly PhienNguoiDung _phien;
    private readonly bool _coQuyenSua;
    private readonly DataGridView _bangNhom = new();
    private readonly DataGridView _bangThietBi = new();
    private readonly DataGridViewComboBoxColumn _cotNhom = new();
    private IReadOnlyList<NhomThietBi> _nhom = Array.Empty<NhomThietBi>();
    private IReadOnlyList<ThietBiChiTiet> _chiTiet = Array.Empty<ThietBiChiTiet>();
    private bool _dangTai;

    public FrmQuanLyNhom(PhienNguoiDung phien)
    {
        _phien = phien;
        _coQuyenSua = QuyenHan.QuanLyThietBi(phien.VaiTro);

        Text = "Quản lý nhóm thiết bị";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        ShowInTaskbar = false;
        BackColor = UiTheme.NenPhu;
        Font = UiTheme.ChuThuong9;
        ClientSize = new Size(920, 600);

        XayDungGiaoDien();

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        TaiLai();
    }

    /// <summary>Phát ra sau mỗi thay đổi để màn hình thiết bị cập nhật bảng ngay.</summary>
    public event EventHandler? SuKienThayDoi;

    private void XayDungGiaoDien()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(20, 16, 20, 16),
            BackColor = UiTheme.NenPhu
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(new Label
        {
            Text = "Tổ chức thiết bị theo nhóm phục vụ lọc và phân quyền giám sát.",
            Font = UiTheme.ChuNuaDam12,
            ForeColor = UiTheme.ChuPhu,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12)
        }, 0, 0);

        var tab = new TabControl { Dock = DockStyle.Fill, Font = UiTheme.ChuThuong95 };
        tab.TabPages.Add(TaoTrangNhom());
        tab.TabPages.Add(TaoTrangGan());
        layout.Controls.Add(tab, 0, 1);

        var btnDong = UiTheme.TaoNutPhu("Đóng");
        btnDong.Height = 38;
        btnDong.Width = 120;
        btnDong.Dock = DockStyle.Right;
        btnDong.DialogResult = DialogResult.OK;
        layout.Controls.Add(btnDong, 0, 2);

        Controls.Add(layout);
        CancelButton = btnDong;
    }

    private TabPage TaoTrangNhom()
    {
        var trang = new TabPage("Nhóm thiết bị") { BackColor = UiTheme.NenChinh, Padding = new Padding(12) };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTheme.NenChinh
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0, 0, 0, 8)
        };

        var btnThem = UiTheme.TaoNutChinh("Thêm nhóm");
        btnThem.Dock = DockStyle.None;
        btnThem.Width = 130;
        btnThem.Height = 38;
        btnThem.Enabled = _coQuyenSua;
        btnThem.Click += BtnThem_Click;

        var btnDoiTen = UiTheme.TaoNutPhu("Đổi tên nhóm");
        btnDoiTen.Height = 38;
        btnDoiTen.Width = 140;
        btnDoiTen.Enabled = _coQuyenSua;
        btnDoiTen.Click += BtnDoiTen_Click;

        var btnXoa = UiTheme.TaoNutPhu("Xóa nhóm");
        btnXoa.Height = 38;
        btnXoa.Width = 120;
        btnXoa.Enabled = _coQuyenSua;
        btnXoa.ForeColor = UiTheme.Do;
        btnXoa.Click += BtnXoa_Click;

        flow.Controls.Add(btnThem);
        flow.Controls.Add(btnDoiTen);
        flow.Controls.Add(btnXoa);

        UiTheme.DinhDangBang(_bangNhom);
        _bangNhom.Columns.Add("Ma", "Mã nhóm");
        _bangNhom.Columns.Add("Ten", "Tên nhóm");
        _bangNhom.Columns.Add("SoLuong", "Số thiết bị");
        _bangNhom.Columns["Ma"]!.FillWeight = 70;
        _bangNhom.Columns["Ten"]!.FillWeight = 180;
        _bangNhom.Columns["SoLuong"]!.FillWeight = 80;
        _bangNhom.CellFormatting += Bang_CellFormatting;

        layout.Controls.Add(flow, 0, 0);
        layout.Controls.Add(_bangNhom, 0, 1);
        trang.Controls.Add(layout);
        return trang;
    }

    private TabPage TaoTrangGan()
    {
        var trang = new TabPage("Gán thiết bị vào nhóm") { BackColor = UiTheme.NenChinh, Padding = new Padding(12) };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTheme.NenChinh
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layout.Controls.Add(new Label
        {
            Text = "Chọn nhóm ở cột cuối để gán; chọn \"Chưa phân nhóm\" để bỏ gán.",
            Font = UiTheme.ChuThuong9,
            ForeColor = UiTheme.ChuPhu,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        }, 0, 0);

        UiTheme.DinhDangBang(_bangThietBi);
        _bangThietBi.Columns.Add("Ma", "Mã thiết bị");
        _bangThietBi.Columns.Add("Ten", "Tên máy tính");
        _bangThietBi.Columns.Add("HienTai", "Nhóm hiện tại");

        _cotNhom.Name = "ChonNhom";
        _cotNhom.HeaderText = "Gán vào nhóm";
        _cotNhom.ReadOnly = !_coQuyenSua;
        _bangThietBi.Columns.Add(_cotNhom);
        _bangThietBi.Columns["Ma"]!.FillWeight = 60;
        _bangThietBi.Columns["Ten"]!.FillWeight = 170;
        _bangThietBi.Columns["HienTai"]!.FillWeight = 110;
        _bangThietBi.Columns["ChonNhom"]!.FillWeight = 120;
        _bangThietBi.CellValueChanged += BangThietBi_CellValueChanged;

        layout.Controls.Add(_bangThietBi, 0, 1);
        trang.Controls.Add(layout);
        return trang;
    }

    private void TaiLai()
    {
        _dangTai = true;
        _nhom = KhoDichVu.GiamSat.LayNhomThietBi();
        _chiTiet = KhoDichVu.GiamSat.LayChiTietThietBi();

        _bangNhom.Rows.Clear();
        foreach (NhomThietBi nhom in _nhom)
        {
            int soLuong = _chiTiet.Count(c => c.MaNhom == nhom.Ma);
            _bangNhom.Rows.Add(nhom.Ma, nhom.Ten, soLuong.ToString());
        }

        _cotNhom.Items.Clear();
        _cotNhom.Items.Add("Chưa phân nhóm");
        foreach (NhomThietBi nhom in _nhom)
        {
            _cotNhom.Items.Add(nhom.Ten);
        }

        _bangThietBi.Rows.Clear();
        foreach (ThietBiChiTiet chiTiet in _chiTiet)
        {
            string tenNhom = TenNhom(chiTiet.MaNhom);
            _bangThietBi.Rows.Add(chiTiet.Ma, chiTiet.TenHienThi, tenNhom, tenNhom);
        }

        _dangTai = false;
    }

    private string TenNhom(string? maNhom) =>
        maNhom is null ? "Chưa phân nhóm" : _nhom.FirstOrDefault(n => n.Ma == maNhom)?.Ten ?? "Chưa phân nhóm";

    private void BtnThem_Click(object? sender, EventArgs e)
    {
        using var hopThoai = new FrmNhapGiaTri("Thêm nhóm thiết bị", "Tên nhóm mới", string.Empty, 40);
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.ThemMotNhom(hopThoai.GiaTri);
        ThongBao(ketQua);
        if (!ketQua.ThanhCong)
        {
            return;
        }

        GhiNhatKy("Thêm nhóm", ketQua.ThongDiep, MucNhatKy.ThongTin);
        TaiLai();
        SuKienThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private void BtnDoiTen_Click(object? sender, EventArgs e)
    {
        if (_bangNhom.CurrentRow is null || _bangNhom.CurrentRow.Index < 0)
        {
            MessageBox.Show(this, "Vui lòng chọn nhóm cần đổi tên.", "Quản lý nhóm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string ma = _bangNhom.CurrentRow.Cells["Ma"].Value?.ToString() ?? string.Empty;
        string tenCu = _bangNhom.CurrentRow.Cells["Ten"].Value?.ToString() ?? string.Empty;

        using var hopThoai = new FrmNhapGiaTri("Đổi tên nhóm", "Tên nhóm mới", tenCu, 40);
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.DoiTenNhom(ma, hopThoai.GiaTri);
        ThongBao(ketQua);
        if (!ketQua.ThanhCong)
        {
            return;
        }

        GhiNhatKy("Sửa nhóm", ketQua.ThongDiep, MucNhatKy.ThongTin);
        TaiLai();
        SuKienThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private void BtnXoa_Click(object? sender, EventArgs e)
    {
        if (_bangNhom.CurrentRow is null || _bangNhom.CurrentRow.Index < 0)
        {
            MessageBox.Show(this, "Vui lòng chọn nhóm cần xóa.", "Quản lý nhóm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string ma = _bangNhom.CurrentRow.Cells["Ma"].Value?.ToString() ?? string.Empty;
        string ten = _bangNhom.CurrentRow.Cells["Ten"].Value?.ToString() ?? string.Empty;

        DialogResult xacNhan = MessageBox.Show(
            this,
            $"Xóa nhóm \"{ten}\"? Thiết bị trong nhóm sẽ chuyển sang chưa phân nhóm.",
            "Xác nhận xóa nhóm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.XoaNhom(ma);
        ThongBao(ketQua);
        if (!ketQua.ThanhCong)
        {
            return;
        }

        GhiNhatKy("Xóa nhóm", ketQua.ThongDiep, MucNhatKy.CanhBao);
        TaiLai();
        SuKienThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private void BangThietBi_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (_dangTai || e.RowIndex < 0 || _bangThietBi.Columns[e.ColumnIndex].Name != "ChonNhom")
        {
            return;
        }

        DataGridViewRow dong = _bangThietBi.Rows[e.RowIndex];
        string maThietBi = dong.Cells["Ma"].Value?.ToString() ?? string.Empty;
        string tenNhom = dong.Cells["ChonNhom"].Value?.ToString() ?? "Chưa phân nhóm";
        string? maNhom = tenNhom == "Chưa phân nhóm"
            ? null
            : _nhom.FirstOrDefault(n => n.Ten == tenNhom)?.Ma;

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.GanThietBiVaoNhom(maThietBi, maNhom);
        if (!ketQua.ThanhCong)
        {
            ThongBao(ketQua);
            TaiLai();
            return;
        }

        GhiNhatKy("Gán nhóm", ketQua.ThongDiep, MucNhatKy.ThongTin);
        TaiLai();
        SuKienThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private static void Bang_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == 2 && e.Value is string soLuong && int.TryParse(soLuong, out int so) && so == 0)
        {
            e.CellStyle!.ForeColor = UiTheme.ChuMo;
        }
    }

    private void ThongBao(KetQuaThaoTac ketQua)
    {
        MessageBox.Show(
            this,
            ketQua.ThongDiep,
            ketQua.ThanhCong ? "Hoàn tất" : "Không thể thực hiện",
            MessageBoxButtons.OK,
            ketQua.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private void GhiNhatKy(string nguon, string noiDung, MucNhatKy muc) =>
        KhoDichVu.NhatKy.Ghi(nguon, noiDung, _phien.TenDangNhap, muc, _phien.VaiTro);
}
