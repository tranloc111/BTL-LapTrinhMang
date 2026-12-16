#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcCanhBao
    {
        /// <summary>Khung tĩnh; thống kê, 2 bảng nguồn và chi tiết xử lý nằm trong UcCanhBao.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            layoutThongKe = new TableLayoutPanel();
            thanhCongCu = new FlowLayoutPanel();
            lblTieuDeClient = new Label();
            bangThietBi = new DataGridView();
            lblTieuDeServer = new Label();
            bangHeThong = new DataGridView();
            panelChiTiet = new Panel();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(layoutThongKe, 0, 0);
            layoutGoc.Controls.Add(thanhCongCu, 0, 1);
            layoutGoc.Controls.Add(lblTieuDeClient, 0, 2);
            layoutGoc.Controls.Add(bangThietBi, 0, 3);
            layoutGoc.Controls.Add(lblTieuDeServer, 0, 4);
            layoutGoc.Controls.Add(bangHeThong, 0, 5);
            layoutGoc.Controls.Add(panelChiTiet, 0, 6);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 7;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            layoutGoc.Size = new Size(752, 394);
            // 
            // layoutThongKe
            // 
            layoutThongKe.ColumnCount = 4;
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutThongKe.Dock = DockStyle.Fill;
            layoutThongKe.Location = new Point(0, 0);
            layoutThongKe.Margin = new Padding(0, 0, 0, 10);
            layoutThongKe.Name = "layoutThongKe";
            layoutThongKe.RowCount = 1;
            layoutThongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutThongKe.Size = new Size(752, 90);
            // 
            // thanhCongCu
            // 
            thanhCongCu.AutoSize = true;
            thanhCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhCongCu.BackColor = UiTheme.NenChinh;
            thanhCongCu.Dock = DockStyle.Fill;
            thanhCongCu.FlowDirection = FlowDirection.LeftToRight;
            thanhCongCu.Location = new Point(0, 100);
            thanhCongCu.Margin = new Padding(0, 0, 0, 8);
            thanhCongCu.Name = "thanhCongCu";
            thanhCongCu.Size = new Size(752, 44);
            thanhCongCu.WrapContents = true;
            // 
            // lblTieuDeClient
            // 
            lblTieuDeClient.AutoSize = true;
            lblTieuDeClient.Font = UiTheme.ChuNuaDam11;
            lblTieuDeClient.ForeColor = UiTheme.ChuChinh;
            lblTieuDeClient.Location = new Point(0, 152);
            lblTieuDeClient.Margin = new Padding(0, 0, 0, 6);
            lblTieuDeClient.Name = "lblTieuDeClient";
            lblTieuDeClient.Text = "Cảnh báo thiết bị (nguồn Client)";
            // 
            // bangThietBi
            // 
            bangThietBi.Dock = DockStyle.Fill;
            bangThietBi.Location = new Point(0, 180);
            bangThietBi.Margin = new Padding(0, 0, 0, 8);
            bangThietBi.Name = "bangThietBi";
            bangThietBi.Size = new Size(752, 120);
            // 
            // lblTieuDeServer
            // 
            lblTieuDeServer.AutoSize = true;
            lblTieuDeServer.Font = UiTheme.ChuNuaDam11;
            lblTieuDeServer.ForeColor = UiTheme.ChuChinh;
            lblTieuDeServer.Location = new Point(0, 308);
            lblTieuDeServer.Margin = new Padding(0, 0, 0, 6);
            lblTieuDeServer.Name = "lblTieuDeServer";
            lblTieuDeServer.Text = "Cảnh báo hệ thống (nguồn Server)";
            // 
            // bangHeThong
            // 
            bangHeThong.Dock = DockStyle.Fill;
            bangHeThong.Location = new Point(0, 336);
            bangHeThong.Margin = new Padding(0, 0, 0, 8);
            bangHeThong.Name = "bangHeThong";
            bangHeThong.Size = new Size(752, 80);
            // 
            // panelChiTiet
            // 
            panelChiTiet.BackColor = UiTheme.NenChinh;
            panelChiTiet.Dock = DockStyle.Fill;
            panelChiTiet.Location = new Point(0, 424);
            panelChiTiet.Margin = new Padding(0);
            panelChiTiet.Name = "panelChiTiet";
            panelChiTiet.Size = new Size(752, 180);
            // 
            // UcCanhBao
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcCanhBao";
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private TableLayoutPanel layoutThongKe = null!;
        private FlowLayoutPanel thanhCongCu = null!;
        private Label lblTieuDeClient = null!;
        private DataGridView bangThietBi = null!;
        private Label lblTieuDeServer = null!;
        private DataGridView bangHeThong = null!;
        private Panel panelChiTiet = null!;
    }
}
