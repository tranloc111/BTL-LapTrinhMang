using GiamSatTuXa.QuanTri.GiaoDien;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri;

/// <summary>
/// Trang chi tiết một thiết bị: nhận dạng, phần cứng, kết nối, lịch sử và thao tác quản trị.
/// </summary>
public sealed class FrmChiTietThietBi : Form
{
    private readonly PhienNguoiDung _phien;
    private readonly string _maThietBi;
    private readonly bool _coQuyenSua;
    private readonly Label _lblTieuDe = new();
    private readonly Label _lblTrangThai = new();
    private readonly TableLayoutPanel _noiNhanDang = new();
    private readonly TableLayoutPanel _noiPhanCung = new();
    private readonly TableLayoutPanel _noiKetNoi = new();
    private readonly DataGridView _bangGui = new();
    private readonly DataGridView _bangCanhBao = new();
    private readonly ComboBox _cboNhom = new();
    private readonly Label _lblThongBaoQuyen = new();
    private readonly Button _btnDoiTen = UiTheme.TaoNutPhu("Đổi tên hiển thị");
    private readonly Button _btnGanNhom = UiTheme.TaoNutPhu("Gán nhóm");
    private readonly Button _btnThuHoi = UiTheme.TaoNutPhu("Thu hồi quyền kết nối");
    private readonly Button _btnXoa = UiTheme.TaoNutPhu("Xóa thiết bị");
    private IReadOnlyList<NhomThietBi> _nhom = Array.Empty<NhomThietBi>();
    private ThietBiChiTiet? _chiTiet;

    public FrmChiTietThietBi(PhienNguoiDung phien, string maThietBi)
    {
        _phien = phien;
        _maThietBi = maThietBi;
        _coQuyenSua = QuyenHan.QuanLyThietBi(phien.VaiTro);

        Text = $"Chi tiết thiết bị · {maThietBi}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = UiTheme.NenPhu;
        Font = UiTheme.ChuThuong9;
        ClientSize = new Size(900, 716);

        XayDungGiaoDien();

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        TaiLai();
    }

    public event EventHandler? SuKienThayDoi;

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        Rectangle vung = Screen.FromControl(this).WorkingArea;
        int le = LogicalToDeviceUnits(24);
        if (ClientSize.Width <= vung.Width - le && ClientSize.Height <= vung.Height - le)
        {
            return;
        }

        ClientSize = new Size(
            Math.Max(LogicalToDeviceUnits(520), Math.Min(ClientSize.Width, vung.Width - le)),
            Math.Max(LogicalToDeviceUnits(420), Math.Min(ClientSize.Height, vung.Height - le)));
        Location = new Point(
            vung.Left + Math.Max(0, (vung.Width - Width) / 2),
            vung.Top + Math.Max(0, (vung.Height - Height) / 2));
    }

    private void XayDungGiaoDien()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(20, 14, 20, 10),
            BackColor = UiTheme.NenPhu
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var dau = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.NenPhu,
            Margin = new Padding(0, 0, 0, 12)
        };
        dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        dau.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _lblTieuDe.Font = UiTheme.ChuNuaDam15;
        _lblTieuDe.ForeColor = UiTheme.ChuChinh;
        _lblTieuDe.AutoSize = true;

        _lblTrangThai.Font = UiTheme.ChuDam9;
        _lblTrangThai.ForeColor = UiTheme.XanhLa;
        _lblTrangThai.AutoSize = true;
        _lblTrangThai.Margin = new Padding(12, 6, 0, 0);

        dau.Controls.Add(_lblTieuDe, 0, 0);
        dau.Controls.Add(_lblTrangThai, 1, 0);
        layout.Controls.Add(dau, 0, 0);

        var luoi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = UiTheme.NenPhu
        };
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));

        luoi.Controls.Add(TaoThe("Thông tin nhận dạng", _noiNhanDang), 0, 0);
        luoi.Controls.Add(TaoThe("Thông số phần cứng", _noiPhanCung), 1, 0);
        luoi.Controls.Add(TaoThe("Trạng thái kết nối", _noiKetNoi), 0, 1);
        luoi.Controls.Add(TaoThe("Lịch sử gửi dữ liệu", TaoBang(_bangGui, "ThoiGian", "KetQua", "ChiSo")), 1, 1);
        luoi.Controls.Add(TaoThe("Lịch sử cảnh báo", TaoBang(_bangCanhBao, "ThoiGian", "NoiDung", "MucDo")), 0, 2);
        luoi.Controls.Add(TaoThe("Thao tác quản trị", TaoKhuThaoTac()), 1, 2);
        layout.Controls.Add(luoi, 0, 1);

        var btnDong = UiTheme.TaoNutPhu("Đóng");
        btnDong.Height = 34;
        btnDong.Width = 110;
        btnDong.Dock = DockStyle.Right;
        btnDong.DialogResult = DialogResult.OK;
        layout.Controls.Add(btnDong, 0, 2);

        Controls.Add(layout);
        CancelButton = btnDong;
    }

    private BoGocPanel TaoThe(string tieuDe, Control noiDung)
    {
        var the = new BoGocPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 10),
            Padding = new Padding(14, 10, 14, 10)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTheme.NenChinh
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        // Dựng ở hệ toạ độ 96 DPI; PerformAutoScale sẽ quy đổi theo DPI thực tế.
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.Controls.Add(new Label
        {
            Text = tieuDe,
            Font = UiTheme.ChuDam10,
            ForeColor = UiTheme.ChuChinh,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        noiDung.Dock = DockStyle.Fill;
        layout.Controls.Add(noiDung, 0, 1);

        the.Controls.Add(layout);
        return the;
    }

    private static DataGridView TaoBang(DataGridView bang, params string[] cot)
    {
        UiTheme.DinhDangBang(bang);
        foreach (string ten in cot)
        {
            bang.Columns.Add(ten, ten switch
            {
                "ThoiGian" => "Thời gian",
                "KetQua" => "Kết quả",
                "ChiSo" => "Chỉ số gửi",
                "NoiDung" => "Nội dung",
                "MucDo" => "Mức độ",
                _ => ten
            });
        }

        foreach (DataGridViewColumn cotBang in bang.Columns)
        {
            cotBang.FillWeight = cotBang.Name switch
            {
                "ThoiGian" => 112,
                "KetQua" => 90,
                "ChiSo" => 120,
                "NoiDung" => 150,
                "MucDo" => 80,
                _ => 100
            };
        }

        return bang;
    }

    private Control TaoKhuThaoTac()
    {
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

        _lblThongBaoQuyen.Text = "Chỉ quản trị viên được thay đổi thông tin thiết bị.";
        _lblThongBaoQuyen.Font = UiTheme.ChuThuong85;
        _lblThongBaoQuyen.ForeColor = UiTheme.ChuPhu;
        _lblThongBaoQuyen.AutoSize = true;
        _lblThongBaoQuyen.Visible = !_coQuyenSua;
        layout.Controls.Add(_lblThongBaoQuyen, 0, 0);

        _cboNhom.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboNhom.Font = UiTheme.ChuThuong9;
        _cboNhom.Dock = DockStyle.Fill;
        _cboNhom.Margin = new Padding(2, 4, 2, 4);
        _cboNhom.Visible = _coQuyenSua;

        foreach (Button nut in new[] { _btnDoiTen, _btnGanNhom, _btnThuHoi, _btnXoa })
        {
            nut.Dock = DockStyle.Fill;
            nut.Margin = new Padding(2, 4, 2, 4);
            nut.Visible = _coQuyenSua;
        }

        _btnXoa.ForeColor = UiTheme.Do;
        _btnThuHoi.ForeColor = UiTheme.Cam;
        _btnDoiTen.Click += BtnDoiTen_Click;
        _btnGanNhom.Click += BtnGanNhom_Click;
        _btnThuHoi.Click += BtnThuHoi_Click;
        _btnXoa.Click += BtnXoa_Click;

        var hang = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = UiTheme.NenChinh,
            Padding = new Padding(0, 2, 0, 0)
        };
        hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        for (int i = 0; i < 3; i++)
        {
            hang.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        }

        hang.Controls.Add(_cboNhom, 0, 0);
        hang.Controls.Add(_btnGanNhom, 1, 0);
        hang.Controls.Add(_btnDoiTen, 0, 1);
        hang.Controls.Add(_btnThuHoi, 1, 1);
        hang.Controls.Add(_btnXoa, 0, 2);
        layout.Controls.Add(hang, 0, 1);

        return layout;
    }

    private void TaiLai()
    {
        ThietBiChiTiet? chiTiet = KhoDichVu.GiamSat.LayChiTietThietBi(_maThietBi);
        if (chiTiet is null)
        {
            _lblTieuDe.Text = "Thiết bị không còn tồn tại";
            return;
        }

        _chiTiet = chiTiet;
        _nhom = KhoDichVu.GiamSat.LayNhomThietBi();
        string tenNhom = chiTiet.MaNhom is null
            ? "Chưa phân nhóm"
            : _nhom.FirstOrDefault(n => n.Ma == chiTiet.MaNhom)?.Ten ?? "Chưa phân nhóm";

        _lblTieuDe.Text = $"{chiTiet.TenHienThi}  ·  {chiTiet.Ma}";
        _lblTrangThai.Text = chiTiet.DuocPhepKetNoi
            ? MoTa.TenTrangThai(chiTiet.TrangThai)
            : "Đã thu hồi quyền kết nối";
        _lblTrangThai.ForeColor = UiTheme.MauTheoTrangThai(_lblTrangThai.Text);

        DungThongTin(_noiNhanDang,
            ("Tên máy tính", chiTiet.TenHienThi),
            ("Tên máy (Windows)", chiTiet.TenMay),
            ("Mã thiết bị", chiTiet.Ma),
            ("Người dùng Windows", chiTiet.NguoiDungWindows),
            ("Địa chỉ IP", chiTiet.DiaChiIp),
            ("Nhóm thiết bị", tenNhom),
            ("Hệ điều hành", chiTiet.HeDieuHanh));

        string dia = chiTiet.DanhSachODia.Count == 0
            ? "Chưa thu thập"
            : $"{chiTiet.DanhSachODia.Count} ổ · {chiTiet.DanhSachODia.Sum(d => d.TongGB):0} GB · còn {chiTiet.DanhSachODia.Sum(d => d.TrongGB):0} GB";
        DungThongTin(_noiPhanCung,
            ("Bộ xử lý", chiTiet.TenCpu),
            ("Nhân / luồng", $"{chiTiet.SoNhan} / {chiTiet.SoLuong}"),
            ("Tốc độ", $"{chiTiet.TocDoGhz:0.0} GHz"),
            ("RAM", $"{chiTiet.RamDangDungGB:0.0} / {chiTiet.TongRamGB:0} GB"),
            ("Ổ đĩa", dia.Length == 0 ? "Chưa thu thập" : dia),
            ("Card đồ họa", chiTiet.TenGpu),
            ("Bộ nhớ GPU", chiTiet.BoNhoGpuMB is null ? "Không có" : $"{chiTiet.BoNhoGpuMB:0} MB"));

        ThietBi? thietBi = KhoDichVu.GiamSat.LayThietBi().FirstOrDefault(t => t.Ma == _maThietBi);
        DungThongTin(_noiKetNoi,
            ("Trạng thái", _lblTrangThai.Text),
            ("CPU", $"{thietBi?.Cpu:0}%"),
            ("RAM", $"{thietBi?.Ram:0}%"),
            ("Lần gửi cuối", chiTiet.ThoiGianGuiCuoi.ToString("HH:mm:ss dd/MM")));

        _bangGui.Rows.Clear();
        foreach (LichSuGuiDuLieu dong in chiTiet.LichSuGui.Take(10))
        {
            int chiSo = _bangGui.Rows.Add(
                dong.ThoiGian.ToString("HH:mm dd/MM"),
                dong.ThanhCong ? "Thành công" : "Thất bại",
                dong.ThanhCong ? $"CPU {dong.Cpu:0}% · RAM {dong.Ram:0}%" : "—");
            _bangGui.Rows[chiSo].Height = LogicalToDeviceUnits(28);
            _bangGui.Rows[chiSo].Cells["KetQua"].Style.ForeColor =
                dong.ThanhCong ? UiTheme.XanhLa : UiTheme.Do;
        }

        _bangCanhBao.Rows.Clear();
        if (chiTiet.LichSuCanhBao.Count == 0)
        {
            int chiSoTrong = _bangCanhBao.Rows.Add("—", "Không có cảnh báo", "—");
            _bangCanhBao.Rows[chiSoTrong].Height = LogicalToDeviceUnits(28);
            _bangCanhBao.Rows[chiSoTrong].DefaultCellStyle.ForeColor = UiTheme.ChuMo;
        }

        foreach (CanhBao canhBao in chiTiet.LichSuCanhBao.Take(10))
        {
            int chiSo = _bangCanhBao.Rows.Add(
                canhBao.ThoiGian.ToString("HH:mm:ss dd/MM"),
                canhBao.NoiDung,
                MoTa.TenMucDo(canhBao.MucDo));
            _bangCanhBao.Rows[chiSo].Height = LogicalToDeviceUnits(28);
            _bangCanhBao.Rows[chiSo].Cells["MucDo"].Style.ForeColor =
                UiTheme.MauTheoTrangThai(MoTa.TenMucDo(canhBao.MucDo));
        }

        _bangGui.ClearSelection();
        _bangCanhBao.ClearSelection();

        if (_coQuyenSua)
        {
            _cboNhom.Items.Clear();
            _cboNhom.Items.Add("Chưa phân nhóm");
            foreach (NhomThietBi nhom in _nhom)
            {
                _cboNhom.Items.Add(nhom.Ten);
            }

            _cboNhom.SelectedItem = tenNhom;
            _btnThuHoi.Enabled = chiTiet.DuocPhepKetNoi;
        }
    }

    private void DungThongTin(TableLayoutPanel layout, params (string Nhan, string GiaTri)[] cacDong)
    {
        layout.Controls.Clear();
        layout.RowCount = cacDong.Length;
        layout.RowStyles.Clear();
        if (layout.ColumnStyles.Count == 0)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(122)));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        }
        else
        {
            layout.ColumnStyles[0].Width = LogicalToDeviceUnits(122);
        }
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
                TextAlign = ContentAlignment.MiddleLeft
            }, 1, i);
        }
    }

    private void BtnDoiTen_Click(object? sender, EventArgs e)
    {
        if (_chiTiet is null)
        {
            return;
        }

        using var hopThoai = new FrmNhapGiaTri(
            "Đổi tên hiển thị",
            "Tên hiển thị mới",
            _chiTiet.TenHienThi,
            60);

        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.DoiTenThietBi(_maThietBi, hopThoai.GiaTri);
        if (!ThongBao(ketQua))
        {
            return;
        }

        GhiNhatKy("Sửa thiết bị", ketQua.ThongDiep, MucNhatKy.ThongTin);
        TaiLai();
        SuKienThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private void BtnGanNhom_Click(object? sender, EventArgs e)
    {
        string? maNhom = null;
        if (_cboNhom.SelectedItem is string tenNhom && tenNhom != "Chưa phân nhóm")
        {
            maNhom = _nhom.FirstOrDefault(n => n.Ten == tenNhom)?.Ma;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.GanThietBiVaoNhom(_maThietBi, maNhom);
        if (!ThongBao(ketQua))
        {
            return;
        }

        GhiNhatKy("Gán nhóm", ketQua.ThongDiep, MucNhatKy.ThongTin);
        TaiLai();
        SuKienThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private void BtnThuHoi_Click(object? sender, EventArgs e)
    {
        DialogResult xacNhan = MessageBox.Show(
            this,
            $"Thu hồi quyền kết nối của {_maThietBi}? Thiết bị sẽ chuyển sang Offline.",
            "Xác nhận thu hồi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.ThuHoiQuyenKetNoi(_maThietBi);
        if (!ThongBao(ketQua))
        {
            return;
        }

        GhiNhatKy("Thu hồi thiết bị", ketQua.ThongDiep, MucNhatKy.CanhBao);
        TaiLai();
        SuKienThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private void BtnXoa_Click(object? sender, EventArgs e)
    {
        DialogResult xacNhan = MessageBox.Show(
            this,
            $"Xóa {_maThietBi} khỏi danh sách quản lý? Thao tác này không thể hoàn tác trong phiên hiện tại.",
            "Xác nhận xóa thiết bị",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        KetQuaThaoTac ketQua = KhoDichVu.GiamSat.XoaThietBi(_maThietBi);
        if (!ThongBao(ketQua))
        {
            return;
        }

        GhiNhatKy("Xóa thiết bị", ketQua.ThongDiep, MucNhatKy.CanhBao);
        SuKienThayDoi?.Invoke(this, EventArgs.Empty);
        DialogResult = DialogResult.OK;
        Close();
    }

    private bool ThongBao(KetQuaThaoTac ketQua)
    {
        if (!ketQua.ThanhCong)
        {
            MessageBox.Show(this, ketQua.ThongDiep, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        return ketQua.ThanhCong;
    }

    private void GhiNhatKy(string nguon, string noiDung, MucNhatKy muc) =>
        KhoDichVu.NhatKy.Ghi(nguon, noiDung, _phien.TenDangNhap, muc, _phien.VaiTro);
}
