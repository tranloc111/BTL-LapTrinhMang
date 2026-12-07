#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcQuanLyThietBi
    {
        /// <summary>
        /// Khung tĩnh của trang. Mọi điều khiển động, dữ liệu và sự kiện nằm trong UcQuanLyThietBi.cs.
        /// </summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            layoutKpi = new TableLayoutPanel();
            thanhCongCu = new FlowLayoutPanel();
            bangThietBi = new DataGridView();
            lblDem = new Label();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(layoutKpi, 0, 0);
            layoutGoc.Controls.Add(thanhCongCu, 0, 1);
            layoutGoc.Controls.Add(bangThietBi, 0, 2);
            layoutGoc.Controls.Add(lblDem, 0, 3);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 4;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.Size = new Size(752, 394);
            // 
            // layoutKpi
            // 
            layoutKpi.ColumnCount = 4;
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            layoutKpi.Dock = DockStyle.Fill;
            layoutKpi.Location = new Point(0, 0);
            layoutKpi.Margin = new Padding(0, 0, 0, 14);
            layoutKpi.Name = "layoutKpi";
            layoutKpi.RowCount = 1;
            layoutKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutKpi.Size = new Size(752, 98);
            // 
            // thanhCongCu
            // 
            thanhCongCu.AutoSize = true;
            thanhCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhCongCu.BackColor = UiTheme.NenChinh;
            thanhCongCu.Dock = DockStyle.Fill;
            thanhCongCu.FlowDirection = FlowDirection.LeftToRight;
            thanhCongCu.Location = new Point(0, 126);
            thanhCongCu.Margin = new Padding(0);
            thanhCongCu.Name = "thanhCongCu";
            thanhCongCu.Size = new Size(752, 42);
            thanhCongCu.WrapContents = false;
            // 
            // bangThietBi
            // 
            bangThietBi.Dock = DockStyle.Fill;
            bangThietBi.Location = new Point(0, 174);
            bangThietBi.Margin = new Padding(0);
            bangThietBi.Name = "bangThietBi";
            bangThietBi.Size = new Size(752, 190);
            // 
            // lblDem
            // 
            lblDem.AutoSize = true;
            lblDem.Font = UiTheme.ChuThuong85;
            lblDem.ForeColor = UiTheme.ChuMo;
            lblDem.Location = new Point(0, 370);
            lblDem.Margin = new Padding(0, 8, 0, 0);
            lblDem.Name = "lblDem";
            lblDem.Size = new Size(100, 18);
            lblDem.Text = "0 thiết bị";
            // 
            // UcQuanLyThietBi
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcQuanLyThietBi";
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private TableLayoutPanel layoutKpi = null!;
        private FlowLayoutPanel thanhCongCu = null!;
        private DataGridView bangThietBi = null!;
        private Label lblDem = null!;
    }
}
