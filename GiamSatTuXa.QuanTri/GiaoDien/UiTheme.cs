using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Bảng màu, font và các helper trình bày dùng chung cho toàn bộ giao diện light mode.
/// </summary>
public static class UiTheme
{
    public static readonly Color NenChinh = Mau("#FFFFFF");
    public static readonly Color NenPhu = Mau("#F4F6F9");
    public static readonly Color NenThe = Mau("#FFFFFF");
    public static readonly Color Vien = Mau("#E2E8F0");
    public static readonly Color XanhDam = Mau("#1D4ED8");
    public static readonly Color Xanh = Mau("#2563EB");
    public static readonly Color XanhNhat = Mau("#EFF6FF");
    public static readonly Color ChuChinh = Mau("#0F172A");
    public static readonly Color ChuPhu = Mau("#64748B");
    public static readonly Color ChuMo = Mau("#94A3B8");
    public static readonly Color XanhLa = Mau("#16A34A");
    public static readonly Color Do = Mau("#DC2626");
    public static readonly Color Cam = Mau("#D97706");
    public static readonly Color Tim = Mau("#7C3AED");
    public static readonly Color Hover = Mau("#F8FAFC");
    public static readonly Color DauBang = Mau("#F8FAFC");
    public static readonly Color DongXenKe = Mau("#FAFBFD");

    public static readonly Font ChuThuong85 = Tao(8.5F, FontStyle.Regular);
    public static readonly Font ChuThuong9 = Tao(9F, FontStyle.Regular);
    public static readonly Font ChuThuong95 = Tao(9.5F, FontStyle.Regular);
    public static readonly Font ChuThuong10 = Tao(10F, FontStyle.Regular);
    public static readonly Font ChuDam85 = Tao(8.5F, FontStyle.Bold);
    public static readonly Font ChuDam9 = Tao(9F, FontStyle.Bold);
    public static readonly Font ChuDam10 = Tao(10F, FontStyle.Bold);
    public static readonly Font ChuDam12 = Tao(12F, FontStyle.Bold);
    public static readonly Font ChuDam14 = Tao(14F, FontStyle.Bold);
    public static readonly Font ChuDam16 = Tao(16F, FontStyle.Bold);

    public static readonly Font ChuNuaDam9 = NuaDam(9F);
    public static readonly Font ChuNuaDam10 = NuaDam(10F);
    public static readonly Font ChuNuaDam11 = NuaDam(11F);
    public static readonly Font ChuNuaDam12 = NuaDam(12F);
    public static readonly Font ChuNuaDam15 = NuaDam(15F);
    public static readonly Font ChuNuaDam18 = NuaDam(18F);
    public static readonly Font ChuNuaDam20 = NuaDam(20F);
    public static readonly Font ChuNuaDam21 = NuaDam(21F);
    public static readonly Font ChuNuaDam22 = NuaDam(22F);

    public static Color Mau(string maMau) => ColorTranslator.FromHtml(maMau);

    public static GraphicsPath DuongBoGoc(RectangleF khung, float banKinh)
    {
        var duong = new GraphicsPath();
        float duongKinh = Math.Min(banKinh * 2F, Math.Min(khung.Width, khung.Height));

        if (duongKinh <= 1F)
        {
            duong.AddRectangle(khung);
            return duong;
        }

        duong.AddArc(khung.X, khung.Y, duongKinh, duongKinh, 180, 90);
        duong.AddArc(khung.Right - duongKinh, khung.Y, duongKinh, duongKinh, 270, 90);
        duong.AddArc(khung.Right - duongKinh, khung.Bottom - duongKinh, duongKinh, duongKinh, 0, 90);
        duong.AddArc(khung.X, khung.Bottom - duongKinh, duongKinh, duongKinh, 90, 90);
        duong.CloseFigure();
        return duong;
    }

    public static Button TaoNutChinh(string chu)
    {
        var nut = new Button
        {
            Text = chu,
            AutoSize = false,
            Height = 44,
            Dock = DockStyle.Fill,
            BackColor = XanhDam,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = ChuNuaDam10,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        nut.FlatAppearance.BorderSize = 0;
        nut.FlatAppearance.MouseOverBackColor = Xanh;
        nut.FlatAppearance.MouseDownBackColor = Mau("#1E40AF");
        return nut;
    }

    public static Button TaoNutPhu(string chu)
    {
        var nut = new Button
        {
            Text = chu,
            AutoSize = false,
            Height = 34,
            Width = 108,
            BackColor = NenChinh,
            ForeColor = XanhDam,
            FlatStyle = FlatStyle.Flat,
            Font = ChuNuaDam9,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Margin = new Padding(8, 0, 0, 0)
        };

        nut.FlatAppearance.BorderSize = 1;
        nut.FlatAppearance.BorderColor = Vien;
        nut.FlatAppearance.MouseOverBackColor = XanhNhat;
        return nut;
    }

    public static void DinhDangBang(DataGridView bang)
    {
        bang.BorderStyle = BorderStyle.None;
        bang.BackgroundColor = NenChinh;
        bang.EnableHeadersVisualStyles = false;
        bang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        bang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        bang.GridColor = Vien;
        bang.RowHeadersVisible = false;
        bang.AllowUserToAddRows = false;
        bang.AllowUserToDeleteRows = false;
        bang.AllowUserToResizeRows = false;
        bang.ReadOnly = true;
        bang.MultiSelect = false;
        bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        bang.ScrollBars = ScrollBars.Vertical;
        bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        bang.RowTemplate.Height = 42;
        bang.Dock = DockStyle.Fill;

        var dauBang = new DataGridViewCellStyle
        {
            BackColor = DauBang,
            ForeColor = ChuPhu,
            SelectionBackColor = DauBang,
            SelectionForeColor = ChuPhu,
            Font = ChuDam85,
            Padding = new Padding(10, 3, 4, 3),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            WrapMode = DataGridViewTriState.True
        };

        var o = new DataGridViewCellStyle
        {
            BackColor = NenChinh,
            ForeColor = ChuChinh,
            SelectionBackColor = XanhNhat,
            SelectionForeColor = XanhDam,
            Font = ChuThuong9,
            Padding = new Padding(10, 0, 4, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            WrapMode = DataGridViewTriState.False
        };

        bang.ColumnHeadersDefaultCellStyle = dauBang;
        bang.DefaultCellStyle = o;
        bang.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = DongXenKe,
            SelectionBackColor = XanhNhat,
            SelectionForeColor = XanhDam
        };
    }

    public static Color MauTheoTrangThai(string giaTri)
    {
        string chuanHoa = giaTri.Trim().ToLowerInvariant();

        if (chuanHoa is "online" or "đang hoạt động" or "hoàn tất" or "đã duyệt" or "đã xử lý" or "thông tin")
        {
            return XanhLa;
        }

        if (chuanHoa is "offline" or "gián đoạn" or "từ chối" or "ngừng hoạt động" or "nghiêm trọng" or "lỗi")
        {
            return Do;
        }

        if (chuanHoa is "cảnh báo" or "chờ duyệt" or "tạm khoá" or "đang tạo" or "chưa xử lý" or "warn")
        {
            return Cam;
        }

        return ChuChinh;
    }

    private static Font Tao(float co, FontStyle kieu) =>
        new("Segoe UI", co, kieu, GraphicsUnit.Point);

    private static Font NuaDam(float co) =>
        new("Segoe UI Semibold", co, FontStyle.Regular, GraphicsUnit.Point);
}
