#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcGhepNoiThietBi
    {
        /// <summary>Khung tĩnh; dữ liệu và sự kiện được gán trong UcGhepNoiThietBi.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            layoutMayChu = new TableLayoutPanel();
            layoutDanhSach = new TableLayoutPanel();
            lblChoDuyet = new Label();
            lblDaGhep = new Label();
            bangChoDuyet = new DataGridView();
            bangDaGhep = new DataGridView();
            lblDem = new Label();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            layoutMayChu.SuspendLayout();
            layoutDanhSach.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(layoutMayChu, 0, 0);
            layoutGoc.Controls.Add(layoutDanhSach, 0, 1);
            layoutGoc.Controls.Add(lblDem, 0, 2);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 3;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.Size = new Size(752, 394);
            // 
            // layoutMayChu
            // 
            layoutMayChu.BackColor = UiTheme.NenPhu;
            layoutMayChu.ColumnCount = 4;
            layoutMayChu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layoutMayChu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layoutMayChu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.32F));
            layoutMayChu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layoutMayChu.Dock = DockStyle.Fill;
            layoutMayChu.Location = new Point(0, 0);
            layoutMayChu.Margin = new Padding(0);
            layoutMayChu.Name = "layoutMayChu";
            layoutMayChu.RowCount = 1;
            layoutMayChu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMayChu.Size = new Size(752, 96);
            // 
            // layoutDanhSach
            // 
            layoutDanhSach.ColumnCount = 1;
            layoutDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutDanhSach.Controls.Add(lblChoDuyet, 0, 0);
            layoutDanhSach.Controls.Add(bangChoDuyet, 0, 1);
            layoutDanhSach.Controls.Add(lblDaGhep, 0, 2);
            layoutDanhSach.Controls.Add(bangDaGhep, 0, 3);
            layoutDanhSach.Dock = DockStyle.Fill;
            layoutDanhSach.Location = new Point(0, 108);
            layoutDanhSach.Margin = new Padding(0);
            layoutDanhSach.Name = "layoutDanhSach";
            layoutDanhSach.RowCount = 4;
            layoutDanhSach.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            layoutDanhSach.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            layoutDanhSach.Size = new Size(752, 260);
            // 
            // lblChoDuyet
            // 
            lblChoDuyet.AutoSize = true;
            lblChoDuyet.Font = UiTheme.ChuNuaDam11;
            lblChoDuyet.ForeColor = UiTheme.ChuChinh;
            lblChoDuyet.Location = new Point(0, 0);
            lblChoDuyet.Margin = new Padding(0, 0, 10, 8);
            lblChoDuyet.Name = "lblChoDuyet";
            lblChoDuyet.Size = new Size(160, 24);
            lblChoDuyet.Text = "Yêu cầu ghép nối";
            // 
            // lblDaGhep
            // 
            lblDaGhep.AutoSize = true;
            lblDaGhep.Font = UiTheme.ChuNuaDam11;
            lblDaGhep.ForeColor = UiTheme.ChuChinh;
            lblDaGhep.Location = new Point(0, 136);
            lblDaGhep.Margin = new Padding(0, 14, 0, 8);
            lblDaGhep.Name = "lblDaGhep";
            lblDaGhep.Size = new Size(160, 24);
            lblDaGhep.Text = "Thiết bị đã ghép nối";
            // 
            // bangChoDuyet
            // 
            bangChoDuyet.Dock = DockStyle.Fill;
            bangChoDuyet.Location = new Point(0, 32);
            bangChoDuyet.Margin = new Padding(0, 0, 0, 0);
            bangChoDuyet.Name = "bangChoDuyet";
            bangChoDuyet.Size = new Size(752, 96);
            // 
            // bangDaGhep
            // 
            bangDaGhep.Dock = DockStyle.Fill;
            bangDaGhep.Location = new Point(0, 168);
            bangDaGhep.Margin = new Padding(0, 0, 0, 0);
            bangDaGhep.Name = "bangDaGhep";
            bangDaGhep.Size = new Size(752, 132);
            // 
            // lblDem
            // 
            lblDem.AutoSize = true;
            lblDem.Font = UiTheme.ChuThuong85;
            lblDem.ForeColor = UiTheme.ChuMo;
            lblDem.Location = new Point(0, 382);
            lblDem.Margin = new Padding(0, 8, 0, 0);
            lblDem.Name = "lblDem";
            lblDem.Size = new Size(120, 18);
            lblDem.Text = "0 yêu cầu";
            // 
            // UcGhepNoiThietBi
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcGhepNoiThietBi";
            Size = new Size(800, 500);
            layoutDanhSach.ResumeLayout(false);
            layoutMayChu.ResumeLayout(false);
            layoutGoc.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private TableLayoutPanel layoutMayChu = null!;
        private TableLayoutPanel layoutDanhSach = null!;
        private Label lblChoDuyet = null!;
        private Label lblDaGhep = null!;
        private DataGridView bangChoDuyet = null!;
        private DataGridView bangDaGhep = null!;
        private Label lblDem = null!;
    }
}
