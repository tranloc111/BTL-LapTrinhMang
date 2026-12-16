#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcNhatKyHeThong
    {
        /// <summary>Khung tĩnh; bộ lọc và dữ liệu được nạp trong UcNhatKyHeThong.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            panelThongBao = new BoGocPanel();
            lblThongBao = new Label();
            flowNhom = new FlowLayoutPanel();
            flowLoc = new FlowLayoutPanel();
            bangNhatKy = new DataGridView();
            lblDem = new Label();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            panelThongBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bangNhatKy).BeginInit();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(panelThongBao, 0, 0);
            layoutGoc.Controls.Add(flowNhom, 0, 1);
            layoutGoc.Controls.Add(flowLoc, 0, 2);
            layoutGoc.Controls.Add(bangNhatKy, 0, 3);
            layoutGoc.Controls.Add(lblDem, 0, 4);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 5;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.Size = new Size(752, 394);
            // 
            // panelThongBao
            // 
            panelThongBao.BackColor = UiTheme.XanhNhat;
            panelThongBao.BanKinh = 8;
            panelThongBao.Dock = DockStyle.Fill;
            panelThongBao.Margin = new Padding(0, 0, 0, 10);
            panelThongBao.Name = "panelThongBao";
            panelThongBao.Padding = new Padding(14, 8, 14, 8);
            panelThongBao.Size = new Size(752, 52);
            // 
            // lblThongBao
            // 
            lblThongBao.BackColor = UiTheme.XanhNhat;
            lblThongBao.Dock = DockStyle.Fill;
            lblThongBao.Font = UiTheme.ChuThuong95;
            lblThongBao.ForeColor = UiTheme.XanhDam;
            lblThongBao.Location = new Point(14, 8);
            lblThongBao.Margin = new Padding(0);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(724, 36);
            lblThongBao.Text = "Nhật ký thao tác quản trị viên luôn được ghi nhận và không thể tắt.";
            lblThongBao.TextAlign = ContentAlignment.MiddleLeft;
            panelThongBao.Controls.Add(lblThongBao);
            // 
            // flowNhom
            // 
            flowNhom.AutoSize = true;
            flowNhom.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowNhom.BackColor = UiTheme.NenPhu;
            flowNhom.Dock = DockStyle.Fill;
            flowNhom.FlowDirection = FlowDirection.LeftToRight;
            flowNhom.Location = new Point(0, 72);
            flowNhom.Margin = new Padding(0);
            flowNhom.Name = "flowNhom";
            flowNhom.Size = new Size(752, 38);
            flowNhom.WrapContents = true;
            // 
            // flowLoc
            // 
            flowLoc.AutoSize = true;
            flowLoc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLoc.BackColor = UiTheme.NenPhu;
            flowLoc.Dock = DockStyle.Fill;
            flowLoc.FlowDirection = FlowDirection.LeftToRight;
            flowLoc.Location = new Point(0, 110);
            flowLoc.Margin = new Padding(0);
            flowLoc.Name = "flowLoc";
            flowLoc.Size = new Size(752, 48);
            flowLoc.WrapContents = true;
            // 
            // bangNhatKy
            // 
            bangNhatKy.Dock = DockStyle.Fill;
            bangNhatKy.Location = new Point(0, 164);
            bangNhatKy.Margin = new Padding(0, 6, 0, 0);
            bangNhatKy.Name = "bangNhatKy";
            bangNhatKy.Size = new Size(752, 208);
            // 
            // lblDem
            // 
            lblDem.AutoSize = true;
            lblDem.Font = UiTheme.ChuThuong85;
            lblDem.ForeColor = UiTheme.ChuMo;
            lblDem.Location = new Point(0, 380);
            lblDem.Margin = new Padding(0, 8, 0, 0);
            lblDem.Name = "lblDem";
            lblDem.Size = new Size(100, 18);
            lblDem.Text = "0 bản ghi";
            // 
            // UcNhatKyHeThong
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcNhatKyHeThong";
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            layoutGoc.PerformLayout();
            panelThongBao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bangNhatKy).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private BoGocPanel panelThongBao = null!;
        private Label lblThongBao = null!;
        private FlowLayoutPanel flowNhom = null!;
        private FlowLayoutPanel flowLoc = null!;
        private DataGridView bangNhatKy = null!;
        private Label lblDem = null!;
    }
}
