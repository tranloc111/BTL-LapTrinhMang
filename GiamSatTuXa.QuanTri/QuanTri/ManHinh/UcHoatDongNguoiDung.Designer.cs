#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcHoatDongNguoiDung
    {
        /// <summary>Khung tĩnh; bộ lọc, danh sách máy và dòng hoạt động nạp trong UcHoatDongNguoiDung.cs.</summary>
        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            thanhCongCu = new FlowLayoutPanel();
            layoutNoiDung = new TableLayoutPanel();
            bangThietBi = new DataGridView();
            layoutChiTiet = new TableLayoutPanel();
            lblChiTiet = new Label();
            lblHoatDong = new Label();
            lblCuaSo = new Label();
            bangDongHoatDong = new DataGridView();
            lblGhiChu = new Label();
            SuspendLayout();
            layoutGoc.SuspendLayout();
            layoutNoiDung.SuspendLayout();
            layoutChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bangThietBi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bangDongHoatDong).BeginInit();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(thanhCongCu, 0, 0);
            layoutGoc.Controls.Add(layoutNoiDung, 0, 1);
            layoutGoc.Controls.Add(lblGhiChu, 0, 2);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(0, 0);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 3;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
            // layoutNoiDung
            // 
            layoutNoiDung.ColumnCount = 2;
            layoutNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            layoutNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            layoutNoiDung.Controls.Add(bangThietBi, 0, 0);
            layoutNoiDung.Controls.Add(layoutChiTiet, 1, 0);
            layoutNoiDung.Dock = DockStyle.Fill;
            layoutNoiDung.Location = new Point(0, 52);
            layoutNoiDung.Margin = new Padding(0);
            layoutNoiDung.Name = "layoutNoiDung";
            layoutNoiDung.RowCount = 1;
            layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutNoiDung.Size = new Size(752, 404);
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
            bangThietBi.Size = new Size(306, 404);
            // 
            // layoutChiTiet
            // 
            layoutChiTiet.ColumnCount = 1;
            layoutChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutChiTiet.Controls.Add(lblChiTiet, 0, 0);
            layoutChiTiet.Controls.Add(lblHoatDong, 0, 1);
            layoutChiTiet.Controls.Add(lblCuaSo, 0, 2);
            layoutChiTiet.Controls.Add(bangDongHoatDong, 0, 3);
            layoutChiTiet.Dock = DockStyle.Fill;
            layoutChiTiet.Location = new Point(316, 0);
            layoutChiTiet.Margin = new Padding(0);
            layoutChiTiet.Name = "layoutChiTiet";
            layoutChiTiet.RowCount = 4;
            layoutChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            layoutChiTiet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutChiTiet.Size = new Size(436, 404);
            // 
            // lblChiTiet
            // 
            lblChiTiet.AutoEllipsis = true;
            lblChiTiet.Dock = DockStyle.Fill;
            lblChiTiet.Font = UiTheme.ChuDam10;
            lblChiTiet.ForeColor = UiTheme.ChuChinh;
            lblChiTiet.Location = new Point(0, 0);
            lblChiTiet.Margin = new Padding(0, 0, 0, 2);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Size = new Size(436, 32);
            lblChiTiet.Text = "Chọn một thiết bị để xem hoạt động.";
            lblChiTiet.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHoatDong
            // 
            lblHoatDong.AutoEllipsis = true;
            lblHoatDong.Dock = DockStyle.Fill;
            lblHoatDong.Font = UiTheme.ChuNuaDam11;
            lblHoatDong.ForeColor = UiTheme.XanhDam;
            lblHoatDong.Location = new Point(0, 34);
            lblHoatDong.Margin = new Padding(0, 0, 0, 4);
            lblHoatDong.Name = "lblHoatDong";
            lblHoatDong.Size = new Size(436, 40);
            lblHoatDong.Text = "—";
            lblHoatDong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCuaSo
            // 
            lblCuaSo.AutoEllipsis = true;
            lblCuaSo.Dock = DockStyle.Fill;
            lblCuaSo.Font = UiTheme.ChuThuong85;
            lblCuaSo.ForeColor = UiTheme.ChuMo;
            lblCuaSo.Location = new Point(0, 78);
            lblCuaSo.Margin = new Padding(0, 0, 0, 4);
            lblCuaSo.Name = "lblCuaSo";
            lblCuaSo.Size = new Size(436, 20);
            lblCuaSo.Text = "—";
            lblCuaSo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // bangDongHoatDong
            // 
            bangDongHoatDong.AllowUserToAddRows = false;
            bangDongHoatDong.AllowUserToDeleteRows = false;
            bangDongHoatDong.AllowUserToResizeRows = false;
            bangDongHoatDong.Dock = DockStyle.Fill;
            bangDongHoatDong.Location = new Point(0, 102);
            bangDongHoatDong.Margin = new Padding(0, 4, 0, 0);
            bangDongHoatDong.MultiSelect = false;
            bangDongHoatDong.Name = "bangDongHoatDong";
            bangDongHoatDong.ReadOnly = true;
            bangDongHoatDong.RowHeadersVisible = false;
            bangDongHoatDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bangDongHoatDong.Size = new Size(436, 298);
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = UiTheme.ChuDam85;
            lblGhiChu.ForeColor = UiTheme.XanhDam;
            lblGhiChu.Location = new Point(0, 468);
            lblGhiChu.Margin = new Padding(0, 8, 0, 0);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Text = "Chỉ đọc tên ứng dụng và tiêu đề cửa sổ, không đọc nội dung bên trong.";
            // 
            // UcHoatDongNguoiDung
            // 
            VungNoiDung.Controls.Add(layoutGoc);
            Name = "UcHoatDongNguoiDung";
            Size = new Size(800, 560);
            layoutGoc.ResumeLayout(false);
            layoutGoc.PerformLayout();
            layoutNoiDung.ResumeLayout(false);
            layoutChiTiet.ResumeLayout(false);
            layoutChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bangThietBi).EndInit();
            ((System.ComponentModel.ISupportInitialize)bangDongHoatDong).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutGoc = null!;
        private FlowLayoutPanel thanhCongCu = null!;
        private TableLayoutPanel layoutNoiDung = null!;
        private DataGridView bangThietBi = null!;
        private TableLayoutPanel layoutChiTiet = null!;
        private Label lblChiTiet = null!;
        private Label lblHoatDong = null!;
        private Label lblCuaSo = null!;
        private DataGridView bangDongHoatDong = null!;
        private Label lblGhiChu = null!;
    }
}
