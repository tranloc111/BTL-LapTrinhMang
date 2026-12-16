#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcBaoCao
    {
        /// <summary>Khung tĩnh; bộ lọc, biểu đồ, bảng tổng hợp và xuất dữ liệu nằm trong UcBaoCao.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            thanhCongCu = new FlowLayoutPanel();
            layoutThongKe = new TableLayoutPanel();
            layoutBieuDo = new TableLayoutPanel();
            bangTongHop = new DataGridView();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(thanhCongCu, 0, 0);
            layoutGoc.Controls.Add(layoutThongKe, 0, 1);
            layoutGoc.Controls.Add(layoutBieuDo, 0, 2);
            layoutGoc.Controls.Add(bangTongHop, 0, 3);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 4;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            layoutGoc.Size = new Size(752, 394);
            // 
            // thanhCongCu
            // 
            thanhCongCu.AutoSize = true;
            thanhCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhCongCu.BackColor = UiTheme.NenChinh;
            thanhCongCu.Dock = DockStyle.Fill;
            thanhCongCu.FlowDirection = FlowDirection.LeftToRight;
            thanhCongCu.Location = new Point(0, 0);
            thanhCongCu.Margin = new Padding(0, 0, 0, 10);
            thanhCongCu.Name = "thanhCongCu";
            thanhCongCu.Size = new Size(752, 44);
            thanhCongCu.WrapContents = true;
            // 
            // layoutThongKe
            // 
            layoutThongKe.ColumnCount = 3;
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layoutThongKe.Dock = DockStyle.Fill;
            layoutThongKe.Location = new Point(0, 54);
            layoutThongKe.Margin = new Padding(0, 0, 0, 10);
            layoutThongKe.Name = "layoutThongKe";
            layoutThongKe.RowCount = 1;
            layoutThongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutThongKe.Size = new Size(752, 90);
            // 
            // layoutBieuDo
            // 
            layoutBieuDo.ColumnCount = 3;
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layoutBieuDo.Dock = DockStyle.Fill;
            layoutBieuDo.Location = new Point(0, 154);
            layoutBieuDo.Margin = new Padding(0, 0, 0, 10);
            layoutBieuDo.Name = "layoutBieuDo";
            layoutBieuDo.RowCount = 1;
            layoutBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutBieuDo.Size = new Size(752, 120);
            // 
            // bangTongHop
            // 
            bangTongHop.Dock = DockStyle.Fill;
            bangTongHop.Location = new Point(0, 284);
            bangTongHop.Margin = new Padding(0);
            bangTongHop.Name = "bangTongHop";
            bangTongHop.Size = new Size(752, 90);
            // 
            // UcBaoCao
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcBaoCao";
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private FlowLayoutPanel thanhCongCu = null!;
        private TableLayoutPanel layoutThongKe = null!;
        private TableLayoutPanel layoutBieuDo = null!;
        private DataGridView bangTongHop = null!;
    }
}
