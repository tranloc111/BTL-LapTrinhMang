#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcGiamSatTaiNguyen
    {
        /// <summary>Khung tĩnh của trang; dữ liệu, biểu đồ và sự kiện nằm trong UcGiamSatTaiNguyen.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            thanhLoc = new FlowLayoutPanel();
            layoutChiSo = new TableLayoutPanel();
            layoutBieuDo = new TableLayoutPanel();
            bangLichSu = new DataGridView();
            thanhPhanTrang = new FlowLayoutPanel();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(thanhLoc, 0, 0);
            layoutGoc.Controls.Add(layoutChiSo, 0, 1);
            layoutGoc.Controls.Add(layoutBieuDo, 0, 2);
            layoutGoc.Controls.Add(bangLichSu, 0, 3);
            layoutGoc.Controls.Add(thanhPhanTrang, 0, 4);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 5;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.Size = new Size(752, 394);
            // 
            // thanhLoc
            // 
            thanhLoc.AutoSize = true;
            thanhLoc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhLoc.BackColor = UiTheme.NenChinh;
            thanhLoc.Dock = DockStyle.Fill;
            thanhLoc.FlowDirection = FlowDirection.LeftToRight;
            thanhLoc.Location = new Point(0, 0);
            thanhLoc.Margin = new Padding(0);
            thanhLoc.Name = "thanhLoc";
            thanhLoc.Size = new Size(752, 44);
            thanhLoc.WrapContents = true;
            // 
            // layoutChiSo
            // 
            layoutChiSo.ColumnCount = 4;
            layoutChiSo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutChiSo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutChiSo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutChiSo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutChiSo.Dock = DockStyle.Fill;
            layoutChiSo.Location = new Point(0, 52);
            layoutChiSo.Margin = new Padding(0, 0, 0, 8);
            layoutChiSo.Name = "layoutChiSo";
            layoutChiSo.RowCount = 2;
            layoutChiSo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutChiSo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutChiSo.Size = new Size(752, 192);
            // 
            // layoutBieuDo
            // 
            layoutBieuDo.ColumnCount = 4;
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutBieuDo.Dock = DockStyle.Fill;
            layoutBieuDo.Location = new Point(0, 252);
            layoutBieuDo.Margin = new Padding(0, 0, 0, 8);
            layoutBieuDo.Name = "layoutBieuDo";
            layoutBieuDo.RowCount = 2;
            layoutBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutBieuDo.Size = new Size(752, 200);
            // 
            // bangLichSu
            // 
            bangLichSu.Dock = DockStyle.Fill;
            bangLichSu.Location = new Point(0, 460);
            bangLichSu.Margin = new Padding(0);
            bangLichSu.Name = "bangLichSu";
            bangLichSu.Size = new Size(752, 150);
            // 
            // thanhPhanTrang
            // 
            thanhPhanTrang.AutoSize = true;
            thanhPhanTrang.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhPhanTrang.BackColor = UiTheme.NenChinh;
            thanhPhanTrang.Dock = DockStyle.Fill;
            thanhPhanTrang.FlowDirection = FlowDirection.LeftToRight;
            thanhPhanTrang.Location = new Point(0, 610);
            thanhPhanTrang.Margin = new Padding(0);
            thanhPhanTrang.Name = "thanhPhanTrang";
            thanhPhanTrang.Size = new Size(752, 42);
            thanhPhanTrang.WrapContents = false;
            // 
            // UcGiamSatTaiNguyen
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcGiamSatTaiNguyen";
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private FlowLayoutPanel thanhLoc = null!;
        private TableLayoutPanel layoutChiSo = null!;
        private TableLayoutPanel layoutBieuDo = null!;
        private DataGridView bangLichSu = null!;
        private FlowLayoutPanel thanhPhanTrang = null!;
    }
}
