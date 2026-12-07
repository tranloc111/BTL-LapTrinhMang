#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcGiamSatManHinh
    {
        /// <summary>Khung tĩnh; danh sách, frame màn hình, phiên và sự kiện dựng trong UcGiamSatManHinh.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            thanhCongCu = new FlowLayoutPanel();
            bangThietBi = new DataGridView();
            layoutNoiDung = new TableLayoutPanel();
            panelManHinh = new Panel();
            layoutThongTin = new TableLayoutPanel();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            layoutNoiDung.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 2;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330F));
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(thanhCongCu, 0, 0);
            layoutGoc.Controls.Add(bangThietBi, 0, 1);
            layoutGoc.Controls.Add(layoutNoiDung, 1, 1);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 2;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.Size = new Size(752, 394);
            layoutGoc.SetColumnSpan(thanhCongCu, 2);
            // 
            // thanhCongCu
            // 
            thanhCongCu.AutoSize = true;
            thanhCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhCongCu.BackColor = UiTheme.NenPhu;
            thanhCongCu.Dock = DockStyle.Fill;
            thanhCongCu.FlowDirection = FlowDirection.LeftToRight;
            thanhCongCu.Location = new Point(0, 0);
            thanhCongCu.Margin = new Padding(0, 0, 0, 12);
            thanhCongCu.Name = "thanhCongCu";
            thanhCongCu.Size = new Size(752, 44);
            thanhCongCu.WrapContents = true;
            // 
            // bangThietBi
            // 
            bangThietBi.Dock = DockStyle.Fill;
            bangThietBi.Location = new Point(0, 56);
            bangThietBi.Margin = new Padding(0, 0, 12, 0);
            bangThietBi.Name = "bangThietBi";
            bangThietBi.Size = new Size(318, 338);
            // 
            // layoutNoiDung
            // 
            layoutNoiDung.ColumnCount = 1;
            layoutNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutNoiDung.Controls.Add(panelManHinh, 0, 0);
            layoutNoiDung.Controls.Add(layoutThongTin, 0, 1);
            layoutNoiDung.Dock = DockStyle.Fill;
            layoutNoiDung.Location = new Point(342, 56);
            layoutNoiDung.Margin = new Padding(0);
            layoutNoiDung.Name = "layoutNoiDung";
            layoutNoiDung.RowCount = 2;
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 68F));
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
            layoutNoiDung.Size = new Size(410, 338);
            // 
            // panelManHinh
            // 
            panelManHinh.BackColor = UiTheme.Mau("#0F172A");
            panelManHinh.Dock = DockStyle.Fill;
            panelManHinh.Location = new Point(0, 0);
            panelManHinh.Margin = new Padding(0, 0, 0, 10);
            panelManHinh.Name = "panelManHinh";
            panelManHinh.Size = new Size(410, 220);
            // 
            // layoutThongTin
            // 
            layoutThongTin.BackColor = UiTheme.NenChinh;
            layoutThongTin.ColumnCount = 2;
            layoutThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            layoutThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutThongTin.Dock = DockStyle.Fill;
            layoutThongTin.Location = new Point(0, 230);
            layoutThongTin.Margin = new Padding(0);
            layoutThongTin.Name = "layoutThongTin";
            layoutThongTin.Padding = new Padding(14, 10, 14, 10);
            layoutThongTin.RowCount = 6;
            layoutThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 16.67F));
            layoutThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 16.67F));
            layoutThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            layoutThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 16.67F));
            layoutThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 16.67F));
            layoutThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            layoutThongTin.Size = new Size(410, 108);
            // 
            // UcGiamSatManHinh
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcGiamSatManHinh";
            Size = new Size(800, 500);
            layoutThongTin.ResumeLayout(false);
            layoutNoiDung.ResumeLayout(false);
            layoutGoc.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private FlowLayoutPanel thanhCongCu = null!;
        private DataGridView bangThietBi = null!;
        private TableLayoutPanel layoutNoiDung = null!;
        private Panel panelManHinh = null!;
        private TableLayoutPanel layoutThongTin = null!;
    }
}
