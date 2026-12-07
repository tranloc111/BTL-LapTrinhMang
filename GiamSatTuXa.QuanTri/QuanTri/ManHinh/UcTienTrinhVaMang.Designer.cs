#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcTienTrinhVaMang
    {
        /// <summary>Khung tĩnh; dữ liệu tiến trình/mạng và sự kiện nằm trong UcTienTrinhVaMang.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            thanhCongCu = new FlowLayoutPanel();
            lblTieuDeTienTrinh = new Label();
            bangTienTrinh = new DataGridView();
            lblTieuDeMang = new Label();
            bangMang = new DataGridView();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(thanhCongCu, 0, 0);
            layoutGoc.Controls.Add(lblTieuDeTienTrinh, 0, 1);
            layoutGoc.Controls.Add(bangTienTrinh, 0, 2);
            layoutGoc.Controls.Add(lblTieuDeMang, 0, 3);
            layoutGoc.Controls.Add(bangMang, 0, 4);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 5;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            layoutGoc.Size = new Size(752, 394);
            // 
            // thanhCongCu
            // 
            thanhCongCu.AutoSize = true;
            thanhCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhCongCu.BackColor = UiTheme.NenPhu;
            thanhCongCu.Dock = DockStyle.Fill;
            thanhCongCu.FlowDirection = FlowDirection.LeftToRight;
            thanhCongCu.Location = new Point(0, 0);
            thanhCongCu.Margin = new Padding(0, 0, 0, 10);
            thanhCongCu.Name = "thanhCongCu";
            thanhCongCu.Size = new Size(752, 44);
            thanhCongCu.WrapContents = true;
            // 
            // lblTieuDeTienTrinh
            // 
            lblTieuDeTienTrinh.AutoSize = true;
            lblTieuDeTienTrinh.Font = UiTheme.ChuNuaDam11;
            lblTieuDeTienTrinh.ForeColor = UiTheme.ChuChinh;
            lblTieuDeTienTrinh.Location = new Point(0, 54);
            lblTieuDeTienTrinh.Margin = new Padding(0, 0, 0, 8);
            lblTieuDeTienTrinh.Name = "lblTieuDeTienTrinh";
            lblTieuDeTienTrinh.Text = "Tiến trình đang chạy · chỉ quan sát";
            // 
            // bangTienTrinh
            // 
            bangTienTrinh.Dock = DockStyle.Fill;
            bangTienTrinh.Location = new Point(0, 84);
            bangTienTrinh.Margin = new Padding(0, 0, 0, 10);
            bangTienTrinh.Name = "bangTienTrinh";
            bangTienTrinh.Size = new Size(752, 150);
            // 
            // lblTieuDeMang
            // 
            lblTieuDeMang.AutoSize = true;
            lblTieuDeMang.Font = UiTheme.ChuNuaDam11;
            lblTieuDeMang.ForeColor = UiTheme.ChuChinh;
            lblTieuDeMang.Location = new Point(0, 244);
            lblTieuDeMang.Margin = new Padding(0, 0, 0, 8);
            lblTieuDeMang.Name = "lblTieuDeMang";
            lblTieuDeMang.Text = "Card mạng · chỉ thống kê";
            // 
            // bangMang
            // 
            bangMang.Dock = DockStyle.Fill;
            bangMang.Location = new Point(0, 274);
            bangMang.Margin = new Padding(0);
            bangMang.Name = "bangMang";
            bangMang.Size = new Size(752, 120);
            // 
            // UcTienTrinhVaMang
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcTienTrinhVaMang";
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private FlowLayoutPanel thanhCongCu = null!;
        private Label lblTieuDeTienTrinh = null!;
        private DataGridView bangTienTrinh = null!;
        private Label lblTieuDeMang = null!;
        private DataGridView bangMang = null!;
    }
}
