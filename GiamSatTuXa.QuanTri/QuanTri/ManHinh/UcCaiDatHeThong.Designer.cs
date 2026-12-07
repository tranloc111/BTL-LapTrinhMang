#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcCaiDatHeThong
    {
        /// <summary>Khung tĩnh; các thẻ cấu hình được dựng trong UcCaiDatHeThong.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            panelThongBao = new BoGocPanel();
            lblThongBao = new Label();
            panelCuon = new Panel();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            panelThongBao.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(panelThongBao, 0, 0);
            layoutGoc.Controls.Add(panelCuon, 0, 1);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 2;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.Size = new Size(752, 394);
            // 
            // panelThongBao
            // 
            panelThongBao.BackColor = UiTheme.XanhNhat;
            panelThongBao.BanKinh = 8;
            panelThongBao.Dock = DockStyle.Fill;
            panelThongBao.Margin = new Padding(0, 0, 0, 12);
            panelThongBao.Name = "panelThongBao";
            panelThongBao.Padding = new Padding(14, 10, 14, 10);
            panelThongBao.Size = new Size(752, 52);
            // 
            // lblThongBao
            // 
            lblThongBao.BackColor = UiTheme.XanhNhat;
            lblThongBao.Dock = DockStyle.Fill;
            lblThongBao.Font = UiTheme.ChuThuong95;
            lblThongBao.ForeColor = UiTheme.XanhDam;
            lblThongBao.Location = new Point(14, 10);
            lblThongBao.Margin = new Padding(0);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(724, 32);
            lblThongBao.Text = "Cấu hình dùng chung cho toàn hệ thống.";
            lblThongBao.TextAlign = ContentAlignment.MiddleLeft;
            panelThongBao.Controls.Add(lblThongBao);
            // 
            // panelCuon
            // 
            panelCuon.AutoScroll = true;
            panelCuon.BackColor = UiTheme.NenPhu;
            panelCuon.Dock = DockStyle.Fill;
            panelCuon.Location = new Point(0, 76);
            panelCuon.Margin = new Padding(0);
            panelCuon.Name = "panelCuon";
            panelCuon.Size = new Size(752, 318);
            // 
            // UcCaiDatHeThong
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcCaiDatHeThong";
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            panelThongBao.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private BoGocPanel panelThongBao = null!;
        private Label lblThongBao = null!;
        private Panel panelCuon = null!;
    }
}
