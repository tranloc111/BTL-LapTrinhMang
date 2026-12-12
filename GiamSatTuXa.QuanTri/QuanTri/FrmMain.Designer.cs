#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            _timerTrangThai?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            panelSidebar = new ThanhBen();
            panelDieuHuong = new PanelCuonMuot();
            panelChan = new Panel();
            lblPhienBan = new Label();
            panelLogo = new Panel();
            logoNho = new LogoNetMonitor();
            lblTenApp = new Label();
            lblPhuApp = new Label();
            layoutPhai = new TableLayoutPanel();
            thanhTren = new ThanhTren();
            layoutTop = new TableLayoutPanel();
            lblTieuDeTrang = new Label();
            flowPhai = new FlowLayoutPanel();
            panelNoiDung = new Panel();
            layoutGoc.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelChan.SuspendLayout();
            panelLogo.SuspendLayout();
            layoutPhai.SuspendLayout();
            thanhTren.SuspendLayout();
            layoutTop.SuspendLayout();
            SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 2;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(panelSidebar, 0, 0);
            layoutGoc.Controls.Add(layoutPhai, 1, 0);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 1;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.Size = new Size(1440, 900);
            layoutGoc.TabIndex = 0;
            // 
            // panelSidebar
            // 
            panelSidebar.Controls.Add(panelDieuHuong);
            panelSidebar.Controls.Add(panelChan);
            panelSidebar.Controls.Add(panelLogo);
            panelSidebar.Dock = DockStyle.Fill;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Margin = new Padding(0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(280, 900);
            panelSidebar.TabIndex = 0;
            // 
            // panelDieuHuong
            // 
            panelDieuHuong.Dock = DockStyle.Fill;
            panelDieuHuong.Location = new Point(0, 72);
            panelDieuHuong.Margin = new Padding(0);
            panelDieuHuong.Name = "panelDieuHuong";
            panelDieuHuong.Padding = new Padding(12, 8, 12, 8);
            panelDieuHuong.Size = new Size(280, 776);
            panelDieuHuong.TabIndex = 1;
            // 
            // panelChan
            // 
            panelChan.Controls.Add(lblPhienBan);
            panelChan.Dock = DockStyle.Bottom;
            panelChan.Location = new Point(0, 848);
            panelChan.Margin = new Padding(0);
            panelChan.Name = "panelChan";
            panelChan.Size = new Size(280, 52);
            panelChan.TabIndex = 2;
            // 
            // lblPhienBan
            // 
            lblPhienBan.Dock = DockStyle.Fill;
            lblPhienBan.Font = UiTheme.ChuThuong85;
            lblPhienBan.ForeColor = UiTheme.ChuMo;
            lblPhienBan.Location = new Point(0, 0);
            lblPhienBan.Name = "lblPhienBan";
            lblPhienBan.Padding = new Padding(20, 0, 20, 0);
            lblPhienBan.Size = new Size(280, 52);
            lblPhienBan.TabIndex = 0;
            lblPhienBan.Text = "v1.0.0 · Dữ liệu mô phỏng";
            lblPhienBan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelLogo
            // 
            panelLogo.Controls.Add(logoNho);
            panelLogo.Controls.Add(lblTenApp);
            panelLogo.Controls.Add(lblPhuApp);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Margin = new Padding(0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(280, 72);
            panelLogo.TabIndex = 0;
            // 
            // logoNho
            // 
            logoNho.BackColor = Color.Transparent;
            logoNho.Location = new Point(20, 18);
            logoNho.Name = "logoNho";
            logoNho.Size = new Size(36, 36);
            logoNho.TabIndex = 0;
            // 
            // lblTenApp
            // 
            lblTenApp.AutoSize = true;
            lblTenApp.Font = UiTheme.ChuNuaDam12;
            lblTenApp.ForeColor = UiTheme.ChuChinh;
            lblTenApp.Location = new Point(64, 15);
            lblTenApp.Name = "lblTenApp";
            lblTenApp.Size = new Size(119, 21);
            lblTenApp.TabIndex = 1;
            lblTenApp.Text = "NetMonitorPro";
            // 
            // lblPhuApp
            // 
            lblPhuApp.AutoSize = true;
            lblPhuApp.Font = UiTheme.ChuThuong85;
            lblPhuApp.ForeColor = UiTheme.ChuMo;
            lblPhuApp.Location = new Point(65, 37);
            lblPhuApp.Name = "lblPhuApp";
            lblPhuApp.Size = new Size(92, 15);
            lblPhuApp.TabIndex = 2;
            lblPhuApp.Text = "Server Controller";
            // 
            // layoutPhai
            // 
            layoutPhai.ColumnCount = 1;
            layoutPhai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPhai.Controls.Add(thanhTren, 0, 0);
            layoutPhai.Controls.Add(panelNoiDung, 0, 1);
            layoutPhai.Dock = DockStyle.Fill;
            layoutPhai.Location = new Point(280, 0);
            layoutPhai.Margin = new Padding(0);
            layoutPhai.Name = "layoutPhai";
            layoutPhai.RowCount = 2;
            layoutPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            layoutPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPhai.Size = new Size(1160, 900);
            layoutPhai.TabIndex = 1;
            // 
            // thanhTren
            // 
            thanhTren.Controls.Add(layoutTop);
            thanhTren.Dock = DockStyle.Fill;
            thanhTren.Location = new Point(0, 0);
            thanhTren.Margin = new Padding(0);
            thanhTren.Name = "thanhTren";
            thanhTren.Padding = new Padding(24, 0, 16, 0);
            thanhTren.Size = new Size(1160, 64);
            thanhTren.TabIndex = 0;
            // 
            // layoutTop
            // 
            layoutTop.ColumnCount = 2;
            layoutTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layoutTop.Controls.Add(lblTieuDeTrang, 0, 0);
            layoutTop.Controls.Add(flowPhai, 1, 0);
            layoutTop.Dock = DockStyle.Fill;
            layoutTop.Location = new Point(24, 0);
            layoutTop.Margin = new Padding(0);
            layoutTop.Name = "layoutTop";
            layoutTop.RowCount = 1;
            layoutTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutTop.Size = new Size(1120, 64);
            layoutTop.TabIndex = 0;
            // 
            // lblTieuDeTrang
            // 
            lblTieuDeTrang.Dock = DockStyle.Fill;
            lblTieuDeTrang.Font = UiTheme.ChuNuaDam12;
            lblTieuDeTrang.ForeColor = UiTheme.ChuChinh;
            lblTieuDeTrang.Location = new Point(0, 0);
            lblTieuDeTrang.Margin = new Padding(0);
            lblTieuDeTrang.Name = "lblTieuDeTrang";
            lblTieuDeTrang.Padding = new Padding(4, 0, 0, 0);
            lblTieuDeTrang.Size = new Size(600, 64);
            lblTieuDeTrang.TabIndex = 0;
            lblTieuDeTrang.Text = "Tổng quan";
            lblTieuDeTrang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flowPhai
            // 
            flowPhai.Anchor = AnchorStyles.Right;
            flowPhai.AutoSize = true;
            flowPhai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowPhai.BackColor = UiTheme.NenChinh;
            flowPhai.FlowDirection = FlowDirection.RightToLeft;
            flowPhai.Location = new Point(820, 0);
            flowPhai.Margin = new Padding(0);
            flowPhai.Name = "flowPhai";
            flowPhai.Padding = new Padding(0, 10, 0, 10);
            flowPhai.Size = new Size(300, 64);
            flowPhai.TabIndex = 1;
            flowPhai.WrapContents = false;
            // 
            // panelNoiDung
            // 
            panelNoiDung.BackColor = UiTheme.NenPhu;
            panelNoiDung.Dock = DockStyle.Fill;
            panelNoiDung.Location = new Point(0, 64);
            panelNoiDung.Margin = new Padding(0);
            panelNoiDung.Name = "panelNoiDung";
            panelNoiDung.Size = new Size(1160, 836);
            panelNoiDung.TabIndex = 1;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.NenPhu;
            ClientSize = new Size(1440, 900);
            Controls.Add(layoutGoc);
            DoubleBuffered = true;
            Font = UiTheme.ChuThuong9;
            MinimumSize = new Size(1024, 680);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NetMonitorPro · Bảng điều khiển quản trị";
            layoutGoc.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            panelChan.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelLogo.PerformLayout();
            layoutPhai.ResumeLayout(false);
            thanhTren.ResumeLayout(false);
            layoutTop.ResumeLayout(false);
            layoutTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutGoc = null!;
        private ThanhBen panelSidebar = null!;
        private PanelCuonMuot panelDieuHuong = null!;
        private Panel panelChan = null!;
        private Label lblPhienBan = null!;
        private Panel panelLogo = null!;
        private LogoNetMonitor logoNho = null!;
        private Label lblTenApp = null!;
        private Label lblPhuApp = null!;
        private TableLayoutPanel layoutPhai = null!;
        private ThanhTren thanhTren = null!;
        private TableLayoutPanel layoutTop = null!;
        private Label lblTieuDeTrang = null!;
        private FlowLayoutPanel flowPhai = null!;
        private Panel panelNoiDung = null!;
    }
}
