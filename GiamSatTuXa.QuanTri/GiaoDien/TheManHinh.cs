using System.Drawing.Drawing2D;
using GiamSatTuXa.QuanTri.Services;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>Ô xem trực tiếp: tên thiết bị, trạng thái và vùng video có thể mở lớn.</summary>
internal sealed class TheManHinh : BoGocPanel
{
    private string _ten = "—";
    private string _trangThai = "Chưa chia sẻ";
    private Color _mau = UiTheme.ChuMo;
    private bool _chiTiet;

    public ManHinhGiaLap ManHinh { get; } = new() { Dock = DockStyle.Fill, Margin = new Padding(0) };
    public event EventHandler? YeuCauMo;

    public TheManHinh()
    {
        TabStop = true;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;
        Controls.Add(ManHinh);
        ManHinh.Click += (_, _) => YeuCauMo?.Invoke(this, EventArgs.Empty);
        Click += (_, _) => YeuCauMo?.Invoke(this, EventArgs.Empty);
        MouseEnter += (_, _) => MauVien = UiTheme.Xanh;
        MouseLeave += (_, _) => MauVien = UiTheme.Vien;
        DatCheDo(false);
    }

    public void DatCheDo(bool chiTiet)
    {
        _chiTiet = chiTiet;
        Padding = chiTiet ? new Padding(0) : new Padding(1, LogicalToDeviceUnits(32), 1, 1);
        ManHinh.ChoPhepThuPhong = chiTiet;
        ManHinh.HienThiFps = chiTiet;
        if (chiTiet) ManHinh.FpsGioiHan = 0;
        Cursor = chiTiet ? Cursors.Default : Cursors.Hand;
        ManHinh.Cursor = Cursor;
        Invalidate();
    }

    public void CapNhat(ThietBiChiTiet thietBi, PhienXemManHinh? phien, bool dungXem)
    {
        _ten = thietBi.TenHienThi;
        bool online = thietBi.TrangThai != TrangThaiThietBi.Offline && thietBi.DuocPhepKetNoi;
        bool chiaSe = online && phien is not null;
        _trangThai = !online ? "Offline" : dungXem ? "Đã dừng xem" : chiaSe ? "Đang kết nối" : "Chưa chia sẻ";
        _mau = !online || dungXem ? UiTheme.ChuMo : chiaSe ? UiTheme.XanhLa : UiTheme.Cam;
        AccessibleName = $"{_ten} · {_trangThai} · Mở màn hình";
        ManHinh.GanFrame(phien?.Ma ?? string.Empty, thietBi.Ma, _ten,
            thietBi.NguoiDungWindows, phien?.DoPhanGiai ?? thietBi.DoPhanGiai,
            chiaSe && !dungXem,
            !online ? "Thiết bị đã offline" : dungXem ? "Đã dừng giám sát trên máy Quản trị" : "Thiết bị chưa chia sẻ màn hình");
        Invalidate();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Enter or Keys.Space)
        {
            YeuCauMo?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_chiTiet || Width < LogicalToDeviceUnits(100)) return;
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int cao = Padding.Top;
        int le = LogicalToDeviceUnits(10);
        int cham = LogicalToDeviceUnits(8);
        using (var co = new SolidBrush(_mau)) g.FillEllipse(co, le, (cao - cham) / 2, cham, cham);

        int moRong = LogicalToDeviceUnits(30);
        bool hep = Width < LogicalToDeviceUnits(280);
        string trangThai = hep && _trangThai == "Đang kết nối" ? "Online" : _trangThai;
        int rongNhan = Math.Min(LogicalToDeviceUnits(hep ? 66 : 112), Width / 2);
        var nhan = new Rectangle(Width - moRong - rongNhan - le, LogicalToDeviceUnits(5), rongNhan, cao - LogicalToDeviceUnits(10));
        using (var duong = UiTheme.DuongBoGoc(nhan, 7))
        using (var co = new SolidBrush(Color.FromArgb(22, _mau))) g.FillPath(co, duong);
        TextRenderer.DrawText(g, trangThai, UiTheme.ChuDam85, nhan, _mau,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, _ten, UiTheme.ChuNuaDam9,
            new Rectangle(le + cham + 6, 0, Math.Max(1, nhan.Left - le - cham - 12), cao), UiTheme.ChuChinh,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        int icon = LogicalToDeviceUnits(14);
        BieuTuong.Ve(g, "toan-man-hinh", new Rectangle(Width - moRong + (moRong - icon) / 2, (cao - icon) / 2, icon, icon), UiTheme.XanhDam);
    }
}
