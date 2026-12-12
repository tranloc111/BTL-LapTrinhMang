#nullable enable

namespace GiamSatTuXa.MayKhach.Forms;

partial class FormConnection
{
    private System.ComponentModel.IContainer? components;

    // Header
    private Panel _header = null!;
    private TableLayoutPanel _bangHeader = null!;
    private Label _logo = null!;
    private TableLayoutPanel _bangTieuDe = null!;
    private Label _tieuDe = null!;
    private Label _phuDe = null!;

    // Thân form: bố cục TableLayoutPanel, không tọa độ tuyệt đối.
    private TableLayoutPanel _bangChinh = null!;
    private Label _nhanMuc1 = null!;
    private Label _nhanIp = null!;
    private OIpTextBox _txtIp = null!;
    private Label _nhanPort = null!;
    private TableLayoutPanel _hangPort = null!;
    private OIpTextBox _txtPort = null!;
    private Label _goiYPort = null!;
    private Label _nhanMuc2 = null!;
    private Panel _khungGhepNoi = null!;
    private TableLayoutPanel _bangGhepNoi = null!;
    private TrangThaiDot _dotGhepNoi = null!;
    private Label _lblGhepNoi = null!;
    private Label _lblGhepNoiChiTiet = null!;
    private Label _nhanMuc3 = null!;
    private Panel _khungKetNoi = null!;
    private TableLayoutPanel _bangKetNoi = null!;
    private TrangThaiDot _dotTrangThai = null!;
    private Label _lblTieuDeTrangThai = null!;
    private Label _lblTrangThai = null!;
    private ProgressBar _tienTrinh = null!;
    private TableLayoutPanel _hangNut = null!;
    private Button _btnKetNoi = null!;
    private Button _btnHuyKetNoi = null!;
    private Button _btnAn = null!;

    // Footer
    private Panel _footer = null!;
    private Label _phienBan = null!;

    // Khay
    private NotifyIcon _khay = null!;
    private ContextMenuStrip _menuKhay = null!;
    private ToolStripMenuItem _mnuTrangThai = null!;
    private ToolStripMenuItem _mnuMoLai = null!;
    private ToolStripMenuItem _mnuThoat = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // ClientSize/MinimumSize đặt trước khi tạo control (theo chuẩn designer).
        // AutoScaleDimensions/AutoScaleMode để CUỐI: WinForms scale ngay khi set
        // các property này — nếu đặt đầu thì scale chạy lúc chưa có control,
        // AutoScaleDimensions bị "tiêu" (đã = 192) và các control tạo sau bị bỏ qua.
        ClientSize = new Size(440, 580);
        MinimumSize = new Size(440, 580);
        Font = new Font("Segoe UI", 9.5F);

        // ---------------------------------------------------------------- Header
        _header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = Color.FromArgb(30, 58, 138),
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };
        _bangHeader = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = new Padding(20, 6, 16, 6),
            ColumnCount = 2,
            RowCount = 1
        };
        _bangHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        _bangHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _bangHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _logo = new Label
        {
            Name = "lblLogo",
            Text = "◉",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            Size = new Size(48, 48),
            AutoSize = false,
            Margin = Padding.Empty,
            Anchor = AnchorStyles.None,
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Cột chữ: 3 hàng để căn giữa dọc tuyệt đối (50% / nội dung / 50%).
        _bangTieuDe = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            ColumnCount = 1,
            RowCount = 4
        };
        _bangTieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _bangTieuDe.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        _bangTieuDe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _bangTieuDe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _bangTieuDe.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        _tieuDe = new Label
        {
            Name = "lblAppName",
            Text = "NetMonitorPro",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            AutoSize = true,
            Margin = Padding.Empty,
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _phuDe = new Label
        {
            Name = "lblSubtitle",
            Text = "CLIENT AGENT",
            ForeColor = Color.FromArgb(191, 219, 254),
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            Margin = new Padding(0, 5, 0, 0),
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _bangTieuDe.Controls.Add(_tieuDe, 0, 1);
        _bangTieuDe.Controls.Add(_phuDe, 0, 2);
        _bangHeader.Controls.Add(_logo, 0, 0);
        _bangHeader.Controls.Add(_bangTieuDe, 1, 0);
        _header.Controls.Add(_bangHeader);

        // ---------------------------------------------------------------- Thân form
        _bangChinh = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(24, 14, 24, 10),
            Margin = Padding.Empty,
            ColumnCount = 1,
            RowCount = 16
        };
        _bangChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.AutoSize));    // 0: tiêu đề mục 1
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.AutoSize));    // 1: nhãn IP
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F)); // 2: ô IP
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F)); // 3: cách
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.AutoSize));    // 4: nhãn Port
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F)); // 5: ô Port + gợi ý
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F)); // 6: cách
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.AutoSize));    // 7: tiêu đề mục 2
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F)); // 8: khung ghép nối
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F)); // 9: cách
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.AutoSize));    // 10: tiêu đề mục 3
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F)); // 11: khung trạng thái kết nối
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F)); // 12: tiến trình
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 13: khoảng đỡ
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // 14: nút
        _bangChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F)); // 15: cách footer

        // -- Mục B: cấu hình Server
        _nhanMuc1 = TaoNhanMuc("CẤU HÌNH KẾT NỐI SERVER");
        _nhanIp = TaoNhan("Địa chỉ IP Server");
        _txtIp = new OIpTextBox
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Font = new Font("Segoe UI", 9.5F),
            TabIndex = 0
        };
        _nhanPort = TaoNhan("Cổng kết nối (Port)");
        _hangPort = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            ColumnCount = 2,
            RowCount = 1
        };
        _hangPort.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        _hangPort.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _hangPort.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _txtPort = new OIpTextBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 0),
            Font = new Font("Segoe UI", 9.5F),
            TabIndex = 1
        };
        _goiYPort = new Label
        {
            Text = "Mặc định: 9100",
            ForeColor = Color.FromArgb(107, 114, 128),
            Font = new Font("Segoe UI", 8.5F),
            AutoSize = true,
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            Margin = new Padding(4, 9, 0, 0)
        };
        _hangPort.Controls.Add(_txtPort, 0, 0);
        _hangPort.Controls.Add(_goiYPort, 1, 0);

        // -- Mục C: trạng thái ghép nối
        _nhanMuc2 = TaoNhanMuc("TRẠNG THÁI GHÉP NỐI");
        _khungGhepNoi = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(243, 244, 246),
            Margin = Padding.Empty,
            Padding = new Padding(12, 10, 12, 10)
        };
        _bangGhepNoi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            ColumnCount = 2,
            RowCount = 3
        };
        _bangGhepNoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
        _bangGhepNoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _bangGhepNoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _bangGhepNoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _bangGhepNoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _dotGhepNoi = new TrangThaiDot
        {
            Mau = Color.FromArgb(156, 163, 175),
            Margin = new Padding(0, 4, 0, 0),
            Anchor = AnchorStyles.Left | AnchorStyles.Top
        };
        _lblGhepNoi = new Label
        {
            Text = "Chưa có GUID ghép nối",
            ForeColor = Color.FromArgb(17, 24, 39),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            AutoSize = true,
            Margin = Padding.Empty,
            Anchor = AnchorStyles.Left | AnchorStyles.Top
        };
        _lblGhepNoiChiTiet = new Label
        {
            Text = "Nhấn Kết nối để gửi yêu cầu ghép nối tới Server.",
            ForeColor = Color.FromArgb(107, 114, 128),
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            Margin = new Padding(0, 3, 0, 0),
            Anchor = AnchorStyles.Left | AnchorStyles.Top
        };
        _bangGhepNoi.Controls.Add(_dotGhepNoi, 0, 0);
        _bangGhepNoi.SetRowSpan(_dotGhepNoi, 2);
        _bangGhepNoi.Controls.Add(_lblGhepNoi, 1, 0);
        _bangGhepNoi.Controls.Add(_lblGhepNoiChiTiet, 1, 1);
        _khungGhepNoi.Controls.Add(_bangGhepNoi);

        // -- Mục D: trạng thái kết nối
        _nhanMuc3 = TaoNhanMuc("TRẠNG THÁI KẾT NỐI");
        _khungKetNoi = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(243, 244, 246),
            Margin = Padding.Empty,
            Padding = new Padding(12, 10, 12, 10)
        };
        _bangKetNoi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            ColumnCount = 2,
            RowCount = 3
        };
        _bangKetNoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
        _bangKetNoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _bangKetNoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _bangKetNoi.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        _bangKetNoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _dotTrangThai = new TrangThaiDot
        {
            Mau = Color.FromArgb(156, 163, 175),
            Margin = new Padding(0, 4, 0, 0),
            Anchor = AnchorStyles.Left | AnchorStyles.Top
        };
        _lblTieuDeTrangThai = new Label
        {
            Text = "Chưa kết nối",
            ForeColor = Color.FromArgb(17, 24, 39),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            AutoSize = true,
            Margin = Padding.Empty,
            Anchor = AnchorStyles.Left | AnchorStyles.Top
        };
        _lblTrangThai = new Label
        {
            Text = "Nhấn Kết nối để bắt đầu gửi dữ liệu giám sát tới Server.",
            ForeColor = Color.FromArgb(55, 65, 81),
            Font = new Font("Segoe UI", 9F),
            AutoSize = false,
            Dock = DockStyle.Fill,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            AutoEllipsis = true
        };
        _bangKetNoi.Controls.Add(_dotTrangThai, 0, 0);
        _bangKetNoi.SetRowSpan(_dotTrangThai, 2);
        _bangKetNoi.Controls.Add(_lblTieuDeTrangThai, 1, 0);
        _bangKetNoi.Controls.Add(_lblTrangThai, 1, 1);
        _khungKetNoi.Controls.Add(_bangKetNoi);

        _tienTrinh = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 24,
            Margin = Padding.Empty,
            Visible = false
        };

        // -- Mục E: nút thao tác
        _hangNut = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            ColumnCount = 3,
            RowCount = 1
        };
        _hangNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _hangNut.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _hangNut.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _hangNut.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _btnKetNoi = new Button
        {
            Name = "btnKetNoi",
            Text = "Kết nối",
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 0),
            Cursor = Cursors.Hand,
            TabIndex = 2,
            UseVisualStyleBackColor = false
        };
        _btnKetNoi.FlatAppearance.BorderSize = 0;
        _btnHuyKetNoi = new Button
        {
            Name = "btnHuyKetNoi",
            Text = "Huỷ kết nối",
            BackColor = Color.FromArgb(239, 68, 68),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 12, 0),
            Cursor = Cursors.Hand,
            TabIndex = 3,
            Visible = false,
            UseVisualStyleBackColor = false
        };
        _btnHuyKetNoi.FlatAppearance.BorderSize = 0;
        _btnAn = new Button
        {
            Name = "btnAn",
            Text = "Ẩn xuống khay",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(107, 114, 128),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Underline),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = Padding.Empty,
            Visible = false,
            Cursor = Cursors.Hand,
            TabIndex = 4
        };
        _btnAn.FlatAppearance.BorderSize = 0;
        _hangNut.Controls.Add(_btnKetNoi, 0, 0);
        _hangNut.Controls.Add(_btnHuyKetNoi, 1, 0);
        _hangNut.Controls.Add(_btnAn, 2, 0);

        _bangChinh.Controls.Add(_nhanMuc1, 0, 0);
        _bangChinh.Controls.Add(_nhanIp, 0, 1);
        _bangChinh.Controls.Add(_txtIp, 0, 2);
        _bangChinh.Controls.Add(_nhanPort, 0, 4);
        _bangChinh.Controls.Add(_hangPort, 0, 5);
        _bangChinh.Controls.Add(_nhanMuc2, 0, 7);
        _bangChinh.Controls.Add(_khungGhepNoi, 0, 8);
        _bangChinh.Controls.Add(_nhanMuc3, 0, 10);
        _bangChinh.Controls.Add(_khungKetNoi, 0, 11);
        _bangChinh.Controls.Add(_tienTrinh, 0, 12);
        _bangChinh.Controls.Add(_hangNut, 0, 14);

        // ---------------------------------------------------------------- Footer
        _footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 28,
            BackColor = Color.FromArgb(249, 250, 251),
            Margin = Padding.Empty,
            Padding = new Padding(12, 0, 12, 0)
        };
        _phienBan = new Label
        {
            Text = "Client Agent",
            ForeColor = Color.FromArgb(107, 114, 128),
            Font = new Font("Segoe UI", 8.5F),
            Dock = DockStyle.Fill,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = Padding.Empty
        };
        _footer.Controls.Add(_phienBan);

        // ---------------------------------------------------------------- Khay
        _menuKhay = new ContextMenuStrip(components);
        _mnuTrangThai = new ToolStripMenuItem { Text = "Trạng thái kết nối" };
        _mnuMoLai = new ToolStripMenuItem { Text = "Mở lại cửa sổ cấu hình" };
        _mnuThoat = new ToolStripMenuItem { Text = "Thoát" };
        _menuKhay.Items.AddRange(new ToolStripItem[] { _mnuTrangThai, _mnuMoLai, _mnuThoat });
        _khay = new NotifyIcon(components)
        {
            Icon = SystemIcons.Application,
            Text = "NetMonitorPro Client Agent",
            ContextMenuStrip = _menuKhay,
            Visible = true
        };

        // Thứ tự Add quyết định Dock: add fill trước, bottom, rồi top (top dock trước).
        Controls.Add(_bangChinh);
        Controls.Add(_footer);
        Controls.Add(_header);

        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "NetMonitorPro — Client Agent";

        // Scale DPI phải chạy SAU khi toàn bộ control đã được tạo:
        // set AutoScaleMode/AutoScaleDimensions sẽ kích hoạt scale ngay lập tức;
        // nếu đặt ở đầu method thì scale chạy lúc chưa có control (AutoScaleDimensions
        // bị cập nhật = 192 luôn) và mọi control tạo sau bị bỏ qua → không scale.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ResumeLayout(false);
        PerformAutoScale();
    }

    private static Label TaoNhanMuc(string text) => new()
    {
        Text = text,
        ForeColor = Color.FromArgb(30, 58, 138),
        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        AutoSize = true,
        Margin = new Padding(0, 0, 0, 8)
    };

    private static Label TaoNhan(string text) => new()
    {
        Text = text,
        ForeColor = Color.FromArgb(55, 65, 81),
        Font = new Font("Segoe UI", 9.5F),
        AutoSize = true,
        Margin = new Padding(0, 0, 0, 6)
    };
}
