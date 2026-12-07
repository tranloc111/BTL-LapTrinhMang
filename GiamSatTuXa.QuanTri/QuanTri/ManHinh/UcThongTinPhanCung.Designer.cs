#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcThongTinPhanCung
    {
        /// <summary>Khung tĩnh gồm bộ chọn thiết bị và lưới các thẻ thông tin.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            flowChon = new FlowLayoutPanel();
            panelThe = new Panel();
            layoutThe = new TableLayoutPanel();
            lblCapNhat = new Label();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            panelThe.SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(flowChon, 0, 0);
            layoutGoc.Controls.Add(panelThe, 0, 1);
            layoutGoc.Controls.Add(lblCapNhat, 0, 2);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 3;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.Size = new Size(752, 394);
            // 
            // flowChon
            // 
            flowChon.AutoSize = true;
            flowChon.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowChon.BackColor = UiTheme.NenPhu;
            flowChon.Dock = DockStyle.Fill;
            flowChon.FlowDirection = FlowDirection.LeftToRight;
            flowChon.Location = new Point(0, 0);
            flowChon.Margin = new Padding(0, 0, 0, 10);
            flowChon.Name = "flowChon";
            flowChon.Size = new Size(752, 48);
            flowChon.WrapContents = true;
            // 
            // panelThe
            // 
            panelThe.AutoScroll = true;
            panelThe.Dock = DockStyle.Fill;
            panelThe.Location = new Point(0, 68);
            panelThe.Margin = new Padding(0);
            panelThe.Name = "panelThe";
            panelThe.Size = new Size(752, 300);
            panelThe.Controls.Add(layoutThe);
            // 
            // layoutThe
            // 
            layoutThe.ColumnCount = 3;
            layoutThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layoutThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layoutThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            layoutThe.AutoSize = true;
            layoutThe.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layoutThe.Dock = DockStyle.Top;
            layoutThe.Location = new Point(0, 0);
            layoutThe.Margin = new Padding(0);
            layoutThe.Name = "layoutThe";
            layoutThe.RowCount = 3;
            layoutThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutThe.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            layoutThe.Size = new Size(752, 300);
            // 
            // lblCapNhat
            // 
            lblCapNhat.AutoSize = true;
            lblCapNhat.Font = UiTheme.ChuThuong85;
            lblCapNhat.ForeColor = UiTheme.ChuMo;
            lblCapNhat.Location = new Point(0, 374);
            lblCapNhat.Margin = new Padding(0, 8, 0, 4);
            lblCapNhat.Name = "lblCapNhat";
            lblCapNhat.Size = new Size(360, 18);
            lblCapNhat.Text = "Cập nhật dữ liệu phần cứng";
            // 
            // UcThongTinPhanCung
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcThongTinPhanCung";
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            panelThe.ResumeLayout(false);
            panelThe.PerformLayout();
            layoutThe.ResumeLayout(false);
            layoutThe.PerformLayout();
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private FlowLayoutPanel flowChon = null!;
        private Panel panelThe = null!;
        private TableLayoutPanel layoutThe = null!;
        private Label lblCapNhat = null!;
    }
}
