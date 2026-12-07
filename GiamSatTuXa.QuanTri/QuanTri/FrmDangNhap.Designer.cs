#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            _timerDemNguoc?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            panelTrai = new PanelThuongHieu();
            logo = new LogoNetMonitor();
            lblThuongHieu = new Label();
            lblPhuDe = new Label();
            lblGioiThieu = new Label();
            lblDiemNhanh = new Label();
            lblPhienBan = new Label();
            panelPhai = new Panel();
            layoutCanGiua = new TableLayoutPanel();
            layoutNoiDung = new TableLayoutPanel();
            lblChao = new Label();
            lblMoTa = new Label();
            lblNhanTen = new Label();
            oTenDangNhap = new OTextBox();
            lblNhanMatKhau = new Label();
            oMatKhau = new OTextBox();
            layoutGhiNho = new TableLayoutPanel();
            chkGhiNho = new CheckBox();
            linkQuenMatKhau = new LinkLabel();
            lblLoi = new Label();
            btnDangNhap = new Button();
            lblDemo = new Label();
            chkGiaLapLoi = new CheckBox();
            layoutGoc.SuspendLayout();
            panelTrai.SuspendLayout();
            panelPhai.SuspendLayout();
            layoutCanGiua.SuspendLayout();
            layoutNoiDung.SuspendLayout();
            layoutGhiNho.SuspendLayout();
            SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 2;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(panelTrai, 0, 0);
            layoutGoc.Controls.Add(panelPhai, 1, 0);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 1;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.Size = new Size(900, 560);
            layoutGoc.TabIndex = 0;
            // 
            // panelTrai
            // 
            panelTrai.Controls.Add(logo);
            panelTrai.Controls.Add(lblThuongHieu);
            panelTrai.Controls.Add(lblPhuDe);
            panelTrai.Controls.Add(lblGioiThieu);
            panelTrai.Controls.Add(lblDiemNhanh);
            panelTrai.Controls.Add(lblPhienBan);
            panelTrai.Dock = DockStyle.Fill;
            panelTrai.Location = new Point(0, 0);
            panelTrai.Margin = new Padding(0);
            panelTrai.Name = "panelTrai";
            panelTrai.Size = new Size(380, 560);
            panelTrai.TabIndex = 0;
            // 
            // logo
            // 
            logo.BackColor = Color.Transparent;
            logo.Location = new Point(40, 44);
            logo.Name = "logo";
            logo.Size = new Size(56, 56);
            logo.TabIndex = 0;
            // 
            // lblThuongHieu
            // 
            lblThuongHieu.AutoSize = true;
            lblThuongHieu.BackColor = Color.Transparent;
            lblThuongHieu.Font = UiTheme.ChuNuaDam22;
            lblThuongHieu.ForeColor = Color.White;
            lblThuongHieu.Location = new Point(38, 114);
            lblThuongHieu.Name = "lblThuongHieu";
            lblThuongHieu.Size = new Size(190, 41);
            lblThuongHieu.TabIndex = 1;
            lblThuongHieu.Text = "NetMonitorPro";
            // 
            // lblPhuDe
            // 
            lblPhuDe.AutoSize = true;
            lblPhuDe.BackColor = Color.Transparent;
            lblPhuDe.Font = UiTheme.ChuNuaDam10;
            lblPhuDe.ForeColor = Color.FromArgb(191, 219, 254);
            lblPhuDe.Location = new Point(42, 158);
            lblPhuDe.Name = "lblPhuDe";
            lblPhuDe.Size = new Size(133, 19);
            lblPhuDe.TabIndex = 2;
            lblPhuDe.Text = "Server Controller";
            // 
            // lblGioiThieu
            // 
            lblGioiThieu.BackColor = Color.Transparent;
            lblGioiThieu.Font = UiTheme.ChuThuong10;
            lblGioiThieu.ForeColor = Color.FromArgb(219, 234, 254);
            lblGioiThieu.Location = new Point(40, 216);
            lblGioiThieu.Name = "lblGioiThieu";
            lblGioiThieu.Size = new Size(300, 64);
            lblGioiThieu.TabIndex = 3;
            lblGioiThieu.Text = "Bảng điều khiển giám sát tập trung cho hệ thống máy trạm nội bộ của doanh nghiệp.";
            // 
            // lblDiemNhanh
            // 
            lblDiemNhanh.BackColor = Color.Transparent;
            lblDiemNhanh.Font = UiTheme.ChuThuong95;
            lblDiemNhanh.ForeColor = Color.White;
            lblDiemNhanh.Location = new Point(40, 300);
            lblDiemNhanh.Name = "lblDiemNhanh";
            lblDiemNhanh.Size = new Size(300, 136);
            lblDiemNhanh.TabIndex = 4;
            lblDiemNhanh.Text = "•   Giám sát tài nguyên theo thời gian thực\r\n\r\n•   Cảnh báo và xử lý sự cố tập trung\r\n\r\n•   Phân quyền Admin / Operator rõ ràng";
            // 
            // lblPhienBan
            // 
            lblPhienBan.AutoSize = true;
            lblPhienBan.BackColor = Color.Transparent;
            lblPhienBan.Font = UiTheme.ChuThuong85;
            lblPhienBan.ForeColor = Color.FromArgb(147, 197, 253);
            lblPhienBan.Location = new Point(40, 504);
            lblPhienBan.Name = "lblPhienBan";
            lblPhienBan.Size = new Size(231, 15);
            lblPhienBan.TabIndex = 5;
            lblPhienBan.Text = "Phiên bản 1.0.0 · Dữ liệu mô phỏng (Mock)";
            // 
            // panelPhai
            // 
            panelPhai.BackColor = UiTheme.NenChinh;
            panelPhai.Controls.Add(layoutCanGiua);
            panelPhai.Dock = DockStyle.Fill;
            panelPhai.Location = new Point(380, 0);
            panelPhai.Margin = new Padding(0);
            panelPhai.Name = "panelPhai";
            panelPhai.Size = new Size(520, 560);
            panelPhai.TabIndex = 1;
            // 
            // layoutCanGiua
            // 
            layoutCanGiua.ColumnCount = 1;
            layoutCanGiua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCanGiua.Controls.Add(layoutNoiDung, 0, 1);
            layoutCanGiua.Dock = DockStyle.Fill;
            layoutCanGiua.Location = new Point(0, 0);
            layoutCanGiua.Margin = new Padding(0);
            layoutCanGiua.Name = "layoutCanGiua";
            layoutCanGiua.RowCount = 3;
            layoutCanGiua.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutCanGiua.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutCanGiua.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutCanGiua.Size = new Size(520, 560);
            layoutCanGiua.TabIndex = 0;
            // 
            // layoutNoiDung
            // 
            layoutNoiDung.Anchor = AnchorStyles.None;
            layoutNoiDung.AutoSize = true;
            layoutNoiDung.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layoutNoiDung.ColumnCount = 1;
            layoutNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            layoutNoiDung.Controls.Add(lblChao, 0, 0);
            layoutNoiDung.Controls.Add(lblMoTa, 0, 1);
            layoutNoiDung.Controls.Add(lblNhanTen, 0, 2);
            layoutNoiDung.Controls.Add(oTenDangNhap, 0, 3);
            layoutNoiDung.Controls.Add(lblNhanMatKhau, 0, 4);
            layoutNoiDung.Controls.Add(oMatKhau, 0, 5);
            layoutNoiDung.Controls.Add(layoutGhiNho, 0, 6);
            layoutNoiDung.Controls.Add(lblLoi, 0, 7);
            layoutNoiDung.Controls.Add(btnDangNhap, 0, 8);
            layoutNoiDung.Controls.Add(lblDemo, 0, 9);
            layoutNoiDung.Controls.Add(chkGiaLapLoi, 0, 10);
            layoutNoiDung.Location = new Point(80, 96);
            layoutNoiDung.Margin = new Padding(0);
            layoutNoiDung.Name = "layoutNoiDung";
            layoutNoiDung.RowCount = 11;
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutNoiDung.Size = new Size(360, 368);
            layoutNoiDung.TabIndex = 0;
            // 
            // lblChao
            // 
            lblChao.AutoSize = true;
            lblChao.Font = UiTheme.ChuNuaDam20;
            lblChao.ForeColor = UiTheme.ChuChinh;
            lblChao.Location = new Point(0, 0);
            lblChao.Margin = new Padding(0, 0, 0, 4);
            lblChao.Name = "lblChao";
            lblChao.Size = new Size(238, 37);
            lblChao.TabIndex = 0;
            lblChao.Text = "Chào mừng trở lại";
            // 
            // lblMoTa
            // 
            lblMoTa.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblMoTa.Font = UiTheme.ChuThuong95;
            lblMoTa.ForeColor = UiTheme.ChuPhu;
            lblMoTa.Location = new Point(0, 41);
            lblMoTa.Margin = new Padding(0, 0, 0, 20);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(360, 34);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Đăng nhập vào bảng điều khiển NetMonitorPro để tiếp tục.";
            // 
            // lblNhanTen
            // 
            lblNhanTen.AutoSize = true;
            lblNhanTen.Font = UiTheme.ChuDam85;
            lblNhanTen.ForeColor = UiTheme.ChuPhu;
            lblNhanTen.Location = new Point(0, 95);
            lblNhanTen.Margin = new Padding(0, 0, 0, 6);
            lblNhanTen.Name = "lblNhanTen";
            lblNhanTen.Size = new Size(110, 15);
            lblNhanTen.TabIndex = 2;
            lblNhanTen.Text = "TÊN ĐĂNG NHẬP";
            // 
            // oTenDangNhap
            // 
            oTenDangNhap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            oTenDangNhap.GoiY = "Nhập tên đăng nhập";
            oTenDangNhap.Location = new Point(0, 116);
            oTenDangNhap.Margin = new Padding(0, 0, 0, 14);
            oTenDangNhap.Name = "oTenDangNhap";
            oTenDangNhap.Size = new Size(360, 44);
            oTenDangNhap.TabIndex = 3;
            // 
            // lblNhanMatKhau
            // 
            lblNhanMatKhau.AutoSize = true;
            lblNhanMatKhau.Font = UiTheme.ChuDam85;
            lblNhanMatKhau.ForeColor = UiTheme.ChuPhu;
            lblNhanMatKhau.Location = new Point(0, 174);
            lblNhanMatKhau.Margin = new Padding(0, 0, 0, 6);
            lblNhanMatKhau.Name = "lblNhanMatKhau";
            lblNhanMatKhau.Size = new Size(74, 15);
            lblNhanMatKhau.TabIndex = 4;
            lblNhanMatKhau.Text = "MẬT KHẨU";
            // 
            // oMatKhau
            // 
            oMatKhau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            oMatKhau.GoiY = "Nhập mật khẩu";
            oMatKhau.Location = new Point(0, 195);
            oMatKhau.Margin = new Padding(0, 0, 0, 10);
            oMatKhau.Name = "oMatKhau";
            oMatKhau.Size = new Size(360, 44);
            oMatKhau.SuDungMatKhau = true;
            oMatKhau.TabIndex = 5;
            // 
            // layoutGhiNho
            // 
            layoutGhiNho.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutGhiNho.ColumnCount = 2;
            layoutGhiNho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            layoutGhiNho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            layoutGhiNho.Controls.Add(chkGhiNho, 0, 0);
            layoutGhiNho.Controls.Add(linkQuenMatKhau, 1, 0);
            layoutGhiNho.Location = new Point(0, 249);
            layoutGhiNho.Margin = new Padding(0, 0, 0, 4);
            layoutGhiNho.Name = "layoutGhiNho";
            layoutGhiNho.RowCount = 1;
            layoutGhiNho.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGhiNho.Size = new Size(360, 25);
            layoutGhiNho.TabIndex = 6;
            // 
            // chkGhiNho
            // 
            chkGhiNho.Anchor = AnchorStyles.Left;
            chkGhiNho.AutoSize = true;
            chkGhiNho.Cursor = Cursors.Hand;
            chkGhiNho.Font = UiTheme.ChuThuong9;
            chkGhiNho.ForeColor = UiTheme.ChuPhu;
            chkGhiNho.Location = new Point(0, 3);
            chkGhiNho.Margin = new Padding(0);
            chkGhiNho.Name = "chkGhiNho";
            chkGhiNho.Size = new Size(130, 19);
            chkGhiNho.TabIndex = 0;
            chkGhiNho.Text = "Ghi nhớ đăng nhập";
            // 
            // linkQuenMatKhau
            // 
            linkQuenMatKhau.ActiveLinkColor = UiTheme.Xanh;
            linkQuenMatKhau.Anchor = AnchorStyles.Right;
            linkQuenMatKhau.AutoSize = true;
            linkQuenMatKhau.Font = UiTheme.ChuThuong9;
            linkQuenMatKhau.LinkBehavior = LinkBehavior.HoverUnderline;
            linkQuenMatKhau.LinkColor = UiTheme.XanhDam;
            linkQuenMatKhau.Location = new Point(282, 3);
            linkQuenMatKhau.Margin = new Padding(0);
            linkQuenMatKhau.Name = "linkQuenMatKhau";
            linkQuenMatKhau.Size = new Size(78, 19);
            linkQuenMatKhau.TabIndex = 1;
            linkQuenMatKhau.TabStop = true;
            linkQuenMatKhau.Text = "Quên mật khẩu?";
            linkQuenMatKhau.VisitedLinkColor = UiTheme.XanhDam;
            linkQuenMatKhau.LinkClicked += linkQuenMatKhau_LinkClicked;
            // 
            // lblLoi
            // 
            lblLoi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblLoi.Font = UiTheme.ChuThuong9;
            lblLoi.ForeColor = UiTheme.Do;
            lblLoi.Location = new Point(0, 278);
            lblLoi.Margin = new Padding(0, 0, 0, 4);
            lblLoi.Name = "lblLoi";
            lblLoi.Size = new Size(360, 32);
            lblLoi.TabIndex = 7;
            lblLoi.TextAlign = ContentAlignment.MiddleLeft;
            lblLoi.Visible = false;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnDangNhap.BackColor = UiTheme.XanhDam;
            btnDangNhap.Cursor = Cursors.Hand;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnDangNhap.FlatAppearance.MouseOverBackColor = UiTheme.Xanh;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = UiTheme.ChuNuaDam10;
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(0, 314);
            btnDangNhap.Margin = new Padding(0, 0, 0, 14);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(360, 44);
            btnDangNhap.TabIndex = 8;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // lblDemo
            // 
            lblDemo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblDemo.Font = UiTheme.ChuThuong85;
            lblDemo.ForeColor = UiTheme.ChuMo;
            lblDemo.Location = new Point(0, 372);
            lblDemo.Margin = new Padding(0, 0, 0, 2);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(360, 30);
            lblDemo.TabIndex = 9;
            lblDemo.Text = "Tài khoản demo: admin / Admin@123 · operator / Operator@123";
            // 
            // chkGiaLapLoi
            // 
            chkGiaLapLoi.Anchor = AnchorStyles.Left;
            chkGiaLapLoi.AutoSize = true;
            chkGiaLapLoi.Cursor = Cursors.Hand;
            chkGiaLapLoi.Font = UiTheme.ChuThuong85;
            chkGiaLapLoi.ForeColor = UiTheme.ChuMo;
            chkGiaLapLoi.Location = new Point(0, 404);
            chkGiaLapLoi.Margin = new Padding(0, 4, 0, 0);
            chkGiaLapLoi.Name = "chkGiaLapLoi";
            chkGiaLapLoi.Size = new Size(228, 19);
            chkGiaLapLoi.TabIndex = 10;
            chkGiaLapLoi.Text = "Giả lập lỗi kết nối tới Server (kiểm thử)";
            chkGiaLapLoi.CheckedChanged += chkGiaLapLoi_CheckedChanged;
            // 
            // FrmDangNhap
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.NenChinh;
            ClientSize = new Size(900, 560);
            Controls.Add(layoutGoc);
            DoubleBuffered = true;
            Font = UiTheme.ChuThuong9;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NetMonitorPro · Đăng nhập";
            AcceptButton = btnDangNhap;
            FormClosed += FrmDangNhap_FormClosed;
            layoutGoc.ResumeLayout(false);
            panelTrai.ResumeLayout(false);
            panelTrai.PerformLayout();
            panelPhai.ResumeLayout(false);
            layoutCanGiua.ResumeLayout(false);
            layoutCanGiua.PerformLayout();
            layoutNoiDung.ResumeLayout(false);
            layoutNoiDung.PerformLayout();
            layoutGhiNho.ResumeLayout(false);
            layoutGhiNho.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutGoc = null!;
        private PanelThuongHieu panelTrai = null!;
        private LogoNetMonitor logo = null!;
        private Label lblThuongHieu = null!;
        private Label lblPhuDe = null!;
        private Label lblGioiThieu = null!;
        private Label lblDiemNhanh = null!;
        private Label lblPhienBan = null!;
        private Panel panelPhai = null!;
        private TableLayoutPanel layoutCanGiua = null!;
        private TableLayoutPanel layoutNoiDung = null!;
        private Label lblChao = null!;
        private Label lblMoTa = null!;
        private Label lblNhanTen = null!;
        private OTextBox oTenDangNhap = null!;
        private Label lblNhanMatKhau = null!;
        private OTextBox oMatKhau = null!;
        private TableLayoutPanel layoutGhiNho = null!;
        private CheckBox chkGhiNho = null!;
        private LinkLabel linkQuenMatKhau = null!;
        private Label lblLoi = null!;
        private Button btnDangNhap = null!;
        private Label lblDemo = null!;
        private CheckBox chkGiaLapLoi = null!;
    }
}
