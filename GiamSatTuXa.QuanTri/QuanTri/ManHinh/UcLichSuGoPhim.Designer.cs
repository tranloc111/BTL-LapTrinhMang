#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcLichSuGoPhim
    {
        /// <summary>Khung tĩnh; bộ lọc, KPI, danh sách máy và nội dung chi tiết nạp trong UcLichSuGoPhim.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            thanhCongCu = new FlowLayoutPanel();
            layoutThongKe = new TableLayoutPanel();
            layoutNoiDung = new TableLayoutPanel();
            bangThietBi = new DataGridView();
            layoutChiTiet = new TableLayoutPanel();
            lblChiTiet = new Label();
            thanhChiTiet = new FlowLayoutPanel();
            txtNoiDung = new RichTextBox();
            lblGhiChu = new Label();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            layoutNoiDung.SuspendLayout();
            layoutChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bangThietBi).BeginInit();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(thanhCongCu, 0, 0);
            layoutGoc.Controls.Add(layoutThongKe, 0, 1);
            layoutGoc.Controls.Add(layoutNoiDung, 0, 2);
            layoutGoc.Controls.Add(lblGhiChu, 0, 3);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 4;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.Size = new Size(752, 500);
            // 
            // thanhCongCu
            // 
            thanhCongCu.AutoSize = true;
            thanhCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhCongCu.BackColor = UiTheme.NenChinh;
            thanhCongCu.Dock = DockStyle.Fill;
            thanhCongCu.FlowDirection = FlowDirection.LeftToRight;
            thanhCongCu.Location = new Point(0, 0);
            thanhCongCu.Margin = new Padding(0, 0, 0, 8);
            thanhCongCu.Name = "thanhCongCu";
            thanhCongCu.Size = new Size(752, 44);
            thanhCongCu.WrapContents = true;
            // 
            // layoutThongKe
            // 
            layoutThongKe.ColumnCount = 4;
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutThongKe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutThongKe.Dock = DockStyle.Fill;
            layoutThongKe.Location = new Point(0, 52);
            layoutThongKe.Margin = new Padding(0, 0, 0, 10);
            layoutThongKe.Name = "layoutThongKe";
            layoutThongKe.RowCount = 1;
            layoutThongKe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutThongKe.Size = new Size(752, 86);
            // 
            // layoutNoiDung
            // 
            layoutNoiDung.ColumnCount = 2;
            layoutNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            layoutNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            layoutNoiDung.Controls.Add(bangThietBi, 0, 0);
            layoutNoiDung.Controls.Add(layoutChiTiet, 1, 0);
            layoutNoiDung.Dock = DockStyle.Fill;
            layoutNoiDung.Location = new Point(0, 148);
            layoutNoiDung.Margin = new Padding(0);
            layoutNoiDung.Name = "layoutNoiDung";
            layoutNoiDung.RowCount = 1;
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutNoiDung.Size = new Size(752, 330);
            // 
            // bangThietBi
            // 
            bangThietBi.AllowUserToAddRows = false;
            bangThietBi.AllowUserToDeleteRows = false;
            bangThietBi.AllowUserToResizeRows = false;
            bangThietBi.Dock = DockStyle.Fill;
            bangThietBi.Location = new Point(0, 0);
            bangThietBi.Margin = new Padding(0, 0, 10, 0);
            bangThietBi.MultiSelect = false;
            bangThietBi.Name = "bangThietBi";
            bangThietBi.ReadOnly = true;
            bangThietBi.RowHeadersVisible = false;
            bangThietBi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bangThietBi.Size = new Size(260, 330);
            // 
            // layoutChiTiet
            // 
            layoutChiTiet.ColumnCount = 1;
            layoutChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutChiTiet.Controls.Add(lblChiTiet, 0, 0);
            layoutChiTiet.Controls.Add(thanhChiTiet, 0, 1);
            layoutChiTiet.Controls.Add(txtNoiDung, 0, 2);
            layoutChiTiet.Dock = DockStyle.Fill;
            layoutChiTiet.Location = new Point(270, 0);
            layoutChiTiet.Margin = new Padding(0);
            layoutChiTiet.Name = "layoutChiTiet";
            layoutChiTiet.RowCount = 3;
            layoutChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layoutChiTiet.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutChiTiet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutChiTiet.Size = new Size(482, 330);
            // 
            // lblChiTiet
            // 
            lblChiTiet.Dock = DockStyle.Fill;
            lblChiTiet.Font = UiTheme.ChuDam10;
            lblChiTiet.ForeColor = UiTheme.XanhDam;
            lblChiTiet.Location = new Point(0, 0);
            lblChiTiet.Margin = new Padding(0, 0, 0, 6);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Size = new Size(482, 32);
            lblChiTiet.Text = "Chọn một thiết bị để xem nội dung đã gõ.";
            lblChiTiet.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // thanhChiTiet
            // 
            thanhChiTiet.AutoSize = true;
            thanhChiTiet.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            thanhChiTiet.BackColor = UiTheme.NenChinh;
            thanhChiTiet.Dock = DockStyle.Fill;
            thanhChiTiet.FlowDirection = FlowDirection.LeftToRight;
            thanhChiTiet.Location = new Point(0, 38);
            thanhChiTiet.Margin = new Padding(0, 0, 0, 6);
            thanhChiTiet.Name = "thanhChiTiet";
            thanhChiTiet.Size = new Size(482, 32);
            thanhChiTiet.WrapContents = false;
            // 
            // txtNoiDung
            // 
            txtNoiDung.BackColor = UiTheme.NenPhu;
            txtNoiDung.BorderStyle = BorderStyle.None;
            txtNoiDung.DetectUrls = false;
            txtNoiDung.Dock = DockStyle.Fill;
            txtNoiDung.ForeColor = UiTheme.ChuChinh;
            txtNoiDung.HideSelection = false;
            txtNoiDung.Location = new Point(0, 76);
            txtNoiDung.Margin = new Padding(0);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.ReadOnly = true;
            txtNoiDung.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtNoiDung.Size = new Size(482, 254);
            txtNoiDung.Text = "";
            txtNoiDung.WordWrap = true;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = UiTheme.ChuDam85;
            lblGhiChu.ForeColor = UiTheme.XanhDam;
            lblGhiChu.Location = new Point(0, 488);
            lblGhiChu.Margin = new Padding(0, 10, 0, 0);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Text = "Nội dung gõ phím chỉ dùng cho giám sát nội bộ; dữ liệu lưu theo thời hạn cấu hình và chỉ hiển thị cho tài khoản có quyền.";
            // 
            // UcLichSuGoPhim
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcLichSuGoPhim";
            Size = new Size(800, 560);
            layoutGoc.ResumeLayout(false);
            layoutGoc.PerformLayout();
            layoutNoiDung.ResumeLayout(false);
            layoutChiTiet.ResumeLayout(false);
            layoutChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bangThietBi).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private FlowLayoutPanel thanhCongCu = null!;
        private TableLayoutPanel layoutThongKe = null!;
        private TableLayoutPanel layoutNoiDung = null!;
        private DataGridView bangThietBi = null!;
        private TableLayoutPanel layoutChiTiet = null!;
        private Label lblChiTiet = null!;
        private FlowLayoutPanel thanhChiTiet = null!;
        private RichTextBox txtNoiDung = null!;
        private Label lblGhiChu = null!;
    }
}
