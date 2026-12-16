#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcGiamSatManHinh
    {
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            thanhCongCu = new TableLayoutPanel();
            thanhBoLoc = new FlowLayoutPanel();
            thanhTacVu = new FlowLayoutPanel();
            thanhChiTiet = new TableLayoutPanel();
            thongTinPhien = new FlowLayoutPanel();
            panelManHinh = new Panel();
            luoiManHinh = new TableLayoutPanel();
            thanhTrangThai = new TableLayoutPanel();
            thongTinTrangThai = new FlowLayoutPanel();
            tacVuTrangThai = new FlowLayoutPanel();
            layoutGoc.SuspendLayout();
            thanhCongCu.SuspendLayout();
            thanhChiTiet.SuspendLayout();
            thanhTrangThai.SuspendLayout();
            SuspendLayout();

            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.RowCount = 4;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layoutGoc.Controls.Add(thanhCongCu, 0, 0);
            layoutGoc.Controls.Add(thanhChiTiet, 0, 1);
            layoutGoc.Controls.Add(panelManHinh, 0, 2);
            layoutGoc.Controls.Add(thanhTrangThai, 0, 3);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";

            thanhCongCu.ColumnCount = 2;
            thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanhCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            thanhCongCu.RowCount = 1;
            thanhCongCu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            thanhCongCu.Controls.Add(thanhBoLoc, 0, 0);
            thanhCongCu.Controls.Add(thanhTacVu, 1, 0);
            thanhCongCu.AutoSize = false;
            thanhCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhCongCu.Dock = DockStyle.Fill;
            thanhCongCu.BackColor = UiTheme.NenChinh;
            thanhCongCu.Padding = new Padding(10, 8, 10, 8);
            thanhCongCu.Margin = new Padding(0, 0, 0, 10);

            thanhBoLoc.AutoSize = false;
            thanhBoLoc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhBoLoc.Dock = DockStyle.Fill;
            thanhBoLoc.Margin = new Padding(0);
            thanhBoLoc.WrapContents = true;
            thanhTacVu.AutoSize = true;
            thanhTacVu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhTacVu.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            thanhTacVu.Margin = new Padding(0);
            thanhTacVu.WrapContents = false;

            thanhChiTiet.ColumnCount = 2;
            thanhChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanhChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            thanhChiTiet.RowCount = 1;
            thanhChiTiet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            thanhChiTiet.Controls.Add(thongTinPhien, 0, 0);
            thanhChiTiet.AutoSize = false;
            thanhChiTiet.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhChiTiet.Dock = DockStyle.Fill;
            thanhChiTiet.BackColor = UiTheme.NenChinh;
            thanhChiTiet.Padding = new Padding(10, 8, 10, 8);
            thanhChiTiet.Margin = new Padding(0, 0, 0, 8);
            thanhChiTiet.Visible = false;
            thongTinPhien.AutoSize = false;
            thongTinPhien.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thongTinPhien.Dock = DockStyle.Fill;
            thongTinPhien.Margin = new Padding(0);
            thongTinPhien.WrapContents = true;

            panelManHinh.Dock = DockStyle.Fill;
            panelManHinh.Margin = new Padding(0);
            panelManHinh.BackColor = UiTheme.NenPhu;
            panelManHinh.Controls.Add(luoiManHinh);
            luoiManHinh.Dock = DockStyle.Fill;
            luoiManHinh.Margin = new Padding(0);
            luoiManHinh.BackColor = UiTheme.NenPhu;

            thanhTrangThai.ColumnCount = 2;
            thanhTrangThai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thanhTrangThai.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            thanhTrangThai.RowCount = 1;
            thanhTrangThai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            thanhTrangThai.Controls.Add(thongTinTrangThai, 0, 0);
            thanhTrangThai.Controls.Add(tacVuTrangThai, 1, 0);
            thanhTrangThai.AutoSize = false;
            thanhTrangThai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhTrangThai.Dock = DockStyle.Fill;
            thanhTrangThai.BackColor = UiTheme.XanhNhat;
            thanhTrangThai.Padding = new Padding(10, 6, 10, 6);
            thanhTrangThai.Margin = new Padding(0, 10, 0, 0);
            thongTinTrangThai.AutoSize = false;
            thongTinTrangThai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thongTinTrangThai.Dock = DockStyle.Fill;
            thongTinTrangThai.Margin = new Padding(0);
            thongTinTrangThai.WrapContents = true;
            tacVuTrangThai.AutoSize = true;
            tacVuTrangThai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tacVuTrangThai.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            tacVuTrangThai.Margin = new Padding(0);
            tacVuTrangThai.WrapContents = false;

            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcGiamSatManHinh";
            Size = new Size(1100, 720);
            layoutGoc.ResumeLayout(false);
            layoutGoc.PerformLayout();
            thanhCongCu.ResumeLayout(false);
            thanhCongCu.PerformLayout();
            thanhChiTiet.ResumeLayout(false);
            thanhChiTiet.PerformLayout();
            thanhTrangThai.ResumeLayout(false);
            thanhTrangThai.PerformLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private TableLayoutPanel thanhCongCu = null!;
        private FlowLayoutPanel thanhBoLoc = null!;
        private FlowLayoutPanel thanhTacVu = null!;
        private TableLayoutPanel thanhChiTiet = null!;
        private FlowLayoutPanel thongTinPhien = null!;
        private Panel panelManHinh = null!;
        private TableLayoutPanel luoiManHinh = null!;
        private TableLayoutPanel thanhTrangThai = null!;
        private FlowLayoutPanel thongTinTrangThai = null!;
        private FlowLayoutPanel tacVuTrangThai = null!;
    }
}
