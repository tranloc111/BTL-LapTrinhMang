#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcTongQuan
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            _timer?.Stop();
            _timer?.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            layoutDau = new TableLayoutPanel();
            layoutTieuDe = new TableLayoutPanel();
            lblTieuDe = new Label();
            lblCapNhat = new Label();
            btnLamMoi = new Button();
            layoutKpi = new TableLayoutPanel();
            layoutBieuDo = new TableLayoutPanel();
            theTaiNguyen = new BoGocPanel();
            layoutTheTaiNguyen = new TableLayoutPanel();
            lblTieuDeTaiNguyen = new Label();
            lblPhuTaiNguyen = new Label();
            bieuDoTaiNguyen = new BieuDoDuong();
            theOnline = new BoGocPanel();
            layoutTheOnline = new TableLayoutPanel();
            lblTieuDeOnline = new Label();
            lblPhuOnline = new Label();
            bieuDoOnline = new BieuDoCotChong();
            layoutDuoi = new TableLayoutPanel();
            theThietBi = new BoGocPanel();
            layoutTheThietBi = new TableLayoutPanel();
            lblTieuDeThietBi = new Label();
            lblPhuThietBi = new Label();
            bangThietBi = new DataGridView();
            theCanhBao = new BoGocPanel();
            layoutTheCanhBao = new TableLayoutPanel();
            lblTieuDeCanhBao = new Label();
            lblPhuCanhBao = new Label();
            bangCanhBao = new DataGridView();
            layoutGoc.SuspendLayout();
            layoutDau.SuspendLayout();
            layoutTieuDe.SuspendLayout();
            layoutBieuDo.SuspendLayout();
            theTaiNguyen.SuspendLayout();
            layoutTheTaiNguyen.SuspendLayout();
            theOnline.SuspendLayout();
            layoutTheOnline.SuspendLayout();
            layoutDuoi.SuspendLayout();
            theThietBi.SuspendLayout();
            layoutTheThietBi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bangThietBi).BeginInit();
            theCanhBao.SuspendLayout();
            layoutTheCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bangCanhBao).BeginInit();
            SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(layoutDau, 0, 0);
            layoutGoc.Controls.Add(layoutKpi, 0, 1);
            layoutGoc.Controls.Add(layoutBieuDo, 0, 2);
            layoutGoc.Controls.Add(layoutDuoi, 0, 3);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(24, 20);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 4;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 122F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            layoutGoc.Size = new Size(1052, 760);
            layoutGoc.TabIndex = 0;
            // 
            // layoutDau
            // 
            layoutDau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutDau.AutoSize = true;
            layoutDau.ColumnCount = 2;
            layoutDau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutDau.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layoutDau.Controls.Add(layoutTieuDe, 0, 0);
            layoutDau.Controls.Add(btnLamMoi, 1, 0);
            layoutDau.Location = new Point(0, 0);
            layoutDau.Margin = new Padding(0, 0, 0, 14);
            layoutDau.Name = "layoutDau";
            layoutDau.RowCount = 1;
            layoutDau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutDau.Size = new Size(1052, 42);
            layoutDau.TabIndex = 0;
            // 
            // layoutTieuDe
            // 
            layoutTieuDe.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutTieuDe.AutoSize = true;
            layoutTieuDe.ColumnCount = 1;
            layoutTieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTieuDe.Controls.Add(lblTieuDe, 0, 0);
            layoutTieuDe.Controls.Add(lblCapNhat, 0, 1);
            layoutTieuDe.Location = new Point(0, 0);
            layoutTieuDe.Margin = new Padding(0);
            layoutTieuDe.Name = "layoutTieuDe";
            layoutTieuDe.RowCount = 2;
            layoutTieuDe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTieuDe.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTieuDe.Size = new Size(932, 42);
            layoutTieuDe.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = UiTheme.ChuNuaDam15;
            lblTieuDe.ForeColor = UiTheme.ChuChinh;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Margin = new Padding(0, 0, 0, 2);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(190, 28);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Tổng quan hệ thống";
            // 
            // lblCapNhat
            // 
            lblCapNhat.AutoSize = true;
            lblCapNhat.Font = UiTheme.ChuThuong85;
            lblCapNhat.ForeColor = UiTheme.ChuPhu;
            lblCapNhat.Location = new Point(0, 30);
            lblCapNhat.Margin = new Padding(0);
            lblCapNhat.Name = "lblCapNhat";
            lblCapNhat.Size = new Size(260, 15);
            lblCapNhat.TabIndex = 1;
            lblCapNhat.Text = "Cập nhật lúc --:--:-- · Nguồn: IDichVuGiamSat";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Right;
            btnLamMoi.BackColor = UiTheme.NenChinh;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderColor = UiTheme.Vien;
            btnLamMoi.FlatAppearance.BorderSize = 1;
            btnLamMoi.FlatAppearance.MouseOverBackColor = UiTheme.XanhNhat;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = UiTheme.ChuNuaDam9;
            btnLamMoi.ForeColor = UiTheme.XanhDam;
            btnLamMoi.Location = new Point(952, 4);
            btnLamMoi.Margin = new Padding(12, 4, 0, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 34);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // layoutKpi
            // 
            layoutKpi.ColumnCount = 5;
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layoutKpi.Dock = DockStyle.Fill;
            layoutKpi.Location = new Point(0, 56);
            layoutKpi.Margin = new Padding(0, 0, 0, 14);
            layoutKpi.Name = "layoutKpi";
            layoutKpi.RowCount = 1;
            layoutKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutKpi.Size = new Size(1052, 108);
            layoutKpi.TabIndex = 1;
            // 
            // layoutBieuDo
            // 
            layoutBieuDo.ColumnCount = 2;
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            layoutBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            layoutBieuDo.Controls.Add(theTaiNguyen, 0, 0);
            layoutBieuDo.Controls.Add(theOnline, 1, 0);
            layoutBieuDo.Dock = DockStyle.Fill;
            layoutBieuDo.Location = new Point(0, 178);
            layoutBieuDo.Margin = new Padding(0, 0, 0, 14);
            layoutBieuDo.Name = "layoutBieuDo";
            layoutBieuDo.RowCount = 1;
            layoutBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutBieuDo.Size = new Size(1052, 247);
            layoutBieuDo.TabIndex = 2;
            // 
            // theTaiNguyen
            // 
            theTaiNguyen.Controls.Add(layoutTheTaiNguyen);
            theTaiNguyen.Dock = DockStyle.Fill;
            theTaiNguyen.Location = new Point(0, 0);
            theTaiNguyen.Margin = new Padding(0, 0, 7, 0);
            theTaiNguyen.Name = "theTaiNguyen";
            theTaiNguyen.Size = new Size(603, 247);
            theTaiNguyen.TabIndex = 0;
            // 
            // layoutTheTaiNguyen
            // 
            layoutTheTaiNguyen.ColumnCount = 1;
            layoutTheTaiNguyen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTheTaiNguyen.Controls.Add(lblTieuDeTaiNguyen, 0, 0);
            layoutTheTaiNguyen.Controls.Add(lblPhuTaiNguyen, 0, 1);
            layoutTheTaiNguyen.Controls.Add(bieuDoTaiNguyen, 0, 2);
            layoutTheTaiNguyen.Dock = DockStyle.Fill;
            layoutTheTaiNguyen.Location = new Point(0, 0);
            layoutTheTaiNguyen.Margin = new Padding(0);
            layoutTheTaiNguyen.Name = "layoutTheTaiNguyen";
            layoutTheTaiNguyen.Padding = new Padding(16, 12, 16, 10);
            layoutTheTaiNguyen.RowCount = 3;
            layoutTheTaiNguyen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTheTaiNguyen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTheTaiNguyen.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutTheTaiNguyen.Size = new Size(603, 247);
            layoutTheTaiNguyen.TabIndex = 0;
            // 
            // lblTieuDeTaiNguyen
            // 
            lblTieuDeTaiNguyen.AutoSize = true;
            lblTieuDeTaiNguyen.Font = UiTheme.ChuNuaDam11;
            lblTieuDeTaiNguyen.ForeColor = UiTheme.ChuChinh;
            lblTieuDeTaiNguyen.Location = new Point(16, 12);
            lblTieuDeTaiNguyen.Margin = new Padding(0, 0, 0, 2);
            lblTieuDeTaiNguyen.Name = "lblTieuDeTaiNguyen";
            lblTieuDeTaiNguyen.Size = new Size(196, 20);
            lblTieuDeTaiNguyen.TabIndex = 0;
            lblTieuDeTaiNguyen.Text = "Tài nguyên toàn hệ thống";
            // 
            // lblPhuTaiNguyen
            // 
            lblPhuTaiNguyen.AutoSize = true;
            lblPhuTaiNguyen.Font = UiTheme.ChuThuong85;
            lblPhuTaiNguyen.ForeColor = UiTheme.ChuPhu;
            lblPhuTaiNguyen.Location = new Point(16, 34);
            lblPhuTaiNguyen.Margin = new Padding(0, 0, 0, 0);
            lblPhuTaiNguyen.Name = "lblPhuTaiNguyen";
            lblPhuTaiNguyen.Size = new Size(190, 15);
            lblPhuTaiNguyen.TabIndex = 1;
            lblPhuTaiNguyen.Text = "CPU · RAM · Ổ đĩa · Mạng (%)";
            // 
            // bieuDoTaiNguyen
            // 
            bieuDoTaiNguyen.Dock = DockStyle.Fill;
            bieuDoTaiNguyen.Location = new Point(16, 57);
            bieuDoTaiNguyen.Margin = new Padding(0, 8, 0, 0);
            bieuDoTaiNguyen.Name = "bieuDoTaiNguyen";
            bieuDoTaiNguyen.Size = new Size(571, 180);
            bieuDoTaiNguyen.TabIndex = 2;
            // 
            // theOnline
            // 
            theOnline.Controls.Add(layoutTheOnline);
            theOnline.Dock = DockStyle.Fill;
            theOnline.Location = new Point(617, 0);
            theOnline.Margin = new Padding(7, 0, 0, 0);
            theOnline.Name = "theOnline";
            theOnline.Size = new Size(435, 247);
            theOnline.TabIndex = 1;
            // 
            // layoutTheOnline
            // 
            layoutTheOnline.ColumnCount = 1;
            layoutTheOnline.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTheOnline.Controls.Add(lblTieuDeOnline, 0, 0);
            layoutTheOnline.Controls.Add(lblPhuOnline, 0, 1);
            layoutTheOnline.Controls.Add(bieuDoOnline, 0, 2);
            layoutTheOnline.Dock = DockStyle.Fill;
            layoutTheOnline.Location = new Point(0, 0);
            layoutTheOnline.Margin = new Padding(0);
            layoutTheOnline.Name = "layoutTheOnline";
            layoutTheOnline.Padding = new Padding(16, 12, 16, 10);
            layoutTheOnline.RowCount = 3;
            layoutTheOnline.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTheOnline.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTheOnline.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutTheOnline.Size = new Size(435, 247);
            layoutTheOnline.TabIndex = 0;
            // 
            // lblTieuDeOnline
            // 
            lblTieuDeOnline.AutoSize = true;
            lblTieuDeOnline.Font = UiTheme.ChuNuaDam11;
            lblTieuDeOnline.ForeColor = UiTheme.ChuChinh;
            lblTieuDeOnline.Location = new Point(16, 12);
            lblTieuDeOnline.Margin = new Padding(0, 0, 0, 2);
            lblTieuDeOnline.Name = "lblTieuDeOnline";
            lblTieuDeOnline.Size = new Size(168, 20);
            lblTieuDeOnline.TabIndex = 0;
            lblTieuDeOnline.Text = "Trạng thái thiết bị";
            // 
            // lblPhuOnline
            // 
            lblPhuOnline.AutoSize = true;
            lblPhuOnline.Font = UiTheme.ChuThuong85;
            lblPhuOnline.ForeColor = UiTheme.ChuPhu;
            lblPhuOnline.Location = new Point(16, 34);
            lblPhuOnline.Margin = new Padding(0);
            lblPhuOnline.Name = "lblPhuOnline";
            lblPhuOnline.Size = new Size(210, 15);
            lblPhuOnline.TabIndex = 1;
            lblPhuOnline.Text = "Số lượng Online / Offline theo thời gian";
            // 
            // bieuDoOnline
            // 
            bieuDoOnline.Dock = DockStyle.Fill;
            bieuDoOnline.Location = new Point(16, 57);
            bieuDoOnline.Margin = new Padding(0, 8, 0, 0);
            bieuDoOnline.Name = "bieuDoOnline";
            bieuDoOnline.Size = new Size(403, 180);
            bieuDoOnline.TabIndex = 2;
            // 
            // layoutDuoi
            // 
            layoutDuoi.ColumnCount = 2;
            layoutDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            layoutDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            layoutDuoi.Controls.Add(theThietBi, 0, 0);
            layoutDuoi.Controls.Add(theCanhBao, 1, 0);
            layoutDuoi.Dock = DockStyle.Fill;
            layoutDuoi.Location = new Point(0, 439);
            layoutDuoi.Margin = new Padding(0);
            layoutDuoi.Name = "layoutDuoi";
            layoutDuoi.RowCount = 1;
            layoutDuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutDuoi.Size = new Size(1052, 321);
            layoutDuoi.TabIndex = 3;
            // 
            // theThietBi
            // 
            theThietBi.Controls.Add(layoutTheThietBi);
            theThietBi.Dock = DockStyle.Fill;
            theThietBi.Location = new Point(0, 0);
            theThietBi.Margin = new Padding(0, 0, 7, 0);
            theThietBi.Name = "theThietBi";
            theThietBi.Size = new Size(582, 321);
            theThietBi.TabIndex = 0;
            // 
            // layoutTheThietBi
            // 
            layoutTheThietBi.ColumnCount = 1;
            layoutTheThietBi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTheThietBi.Controls.Add(lblTieuDeThietBi, 0, 0);
            layoutTheThietBi.Controls.Add(lblPhuThietBi, 0, 1);
            layoutTheThietBi.Controls.Add(bangThietBi, 0, 2);
            layoutTheThietBi.Dock = DockStyle.Fill;
            layoutTheThietBi.Location = new Point(0, 0);
            layoutTheThietBi.Margin = new Padding(0);
            layoutTheThietBi.Name = "layoutTheThietBi";
            layoutTheThietBi.Padding = new Padding(16, 12, 16, 10);
            layoutTheThietBi.RowCount = 3;
            layoutTheThietBi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTheThietBi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTheThietBi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutTheThietBi.Size = new Size(582, 321);
            layoutTheThietBi.TabIndex = 0;
            // 
            // lblTieuDeThietBi
            // 
            lblTieuDeThietBi.AutoSize = true;
            lblTieuDeThietBi.Font = UiTheme.ChuNuaDam11;
            lblTieuDeThietBi.ForeColor = UiTheme.ChuChinh;
            lblTieuDeThietBi.Location = new Point(16, 12);
            lblTieuDeThietBi.Margin = new Padding(0, 0, 0, 2);
            lblTieuDeThietBi.Name = "lblTieuDeThietBi";
            lblTieuDeThietBi.Size = new Size(228, 20);
            lblTieuDeThietBi.TabIndex = 0;
            lblTieuDeThietBi.Text = "Thiết bị sử dụng tài nguyên cao";
            // 
            // lblPhuThietBi
            // 
            lblPhuThietBi.AutoSize = true;
            lblPhuThietBi.Font = UiTheme.ChuThuong85;
            lblPhuThietBi.ForeColor = UiTheme.ChuPhu;
            lblPhuThietBi.Location = new Point(16, 34);
            lblPhuThietBi.Margin = new Padding(0);
            lblPhuThietBi.Name = "lblPhuThietBi";
            lblPhuThietBi.Size = new Size(240, 15);
            lblPhuThietBi.TabIndex = 1;
            lblPhuThietBi.Text = "Sắp xếp giảm dần theo CPU và RAM";
            // 
            // bangThietBi
            // 
            bangThietBi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            bangThietBi.Dock = DockStyle.Fill;
            bangThietBi.Location = new Point(16, 57);
            bangThietBi.Margin = new Padding(0, 8, 0, 0);
            bangThietBi.Name = "bangThietBi";
            bangThietBi.Size = new Size(550, 254);
            bangThietBi.TabIndex = 2;
            // 
            // theCanhBao
            // 
            theCanhBao.Controls.Add(layoutTheCanhBao);
            theCanhBao.Dock = DockStyle.Fill;
            theCanhBao.Location = new Point(596, 0);
            theCanhBao.Margin = new Padding(7, 0, 0, 0);
            theCanhBao.Name = "theCanhBao";
            theCanhBao.Size = new Size(456, 321);
            theCanhBao.TabIndex = 1;
            // 
            // layoutTheCanhBao
            // 
            layoutTheCanhBao.ColumnCount = 1;
            layoutTheCanhBao.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTheCanhBao.Controls.Add(lblTieuDeCanhBao, 0, 0);
            layoutTheCanhBao.Controls.Add(lblPhuCanhBao, 0, 1);
            layoutTheCanhBao.Controls.Add(bangCanhBao, 0, 2);
            layoutTheCanhBao.Dock = DockStyle.Fill;
            layoutTheCanhBao.Location = new Point(0, 0);
            layoutTheCanhBao.Margin = new Padding(0);
            layoutTheCanhBao.Name = "layoutTheCanhBao";
            layoutTheCanhBao.Padding = new Padding(16, 12, 16, 10);
            layoutTheCanhBao.RowCount = 3;
            layoutTheCanhBao.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTheCanhBao.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutTheCanhBao.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutTheCanhBao.Size = new Size(456, 321);
            layoutTheCanhBao.TabIndex = 0;
            // 
            // lblTieuDeCanhBao
            // 
            lblTieuDeCanhBao.AutoSize = true;
            lblTieuDeCanhBao.Font = UiTheme.ChuNuaDam11;
            lblTieuDeCanhBao.ForeColor = UiTheme.ChuChinh;
            lblTieuDeCanhBao.Location = new Point(16, 12);
            lblTieuDeCanhBao.Margin = new Padding(0, 0, 0, 2);
            lblTieuDeCanhBao.Name = "lblTieuDeCanhBao";
            lblTieuDeCanhBao.Size = new Size(140, 20);
            lblTieuDeCanhBao.TabIndex = 0;
            lblTieuDeCanhBao.Text = "Cảnh báo mới nhất";
            // 
            // lblPhuCanhBao
            // 
            lblPhuCanhBao.AutoSize = true;
            lblPhuCanhBao.Font = UiTheme.ChuThuong85;
            lblPhuCanhBao.ForeColor = UiTheme.ChuPhu;
            lblPhuCanhBao.Location = new Point(16, 34);
            lblPhuCanhBao.Margin = new Padding(0);
            lblPhuCanhBao.Name = "lblPhuCanhBao";
            lblPhuCanhBao.Size = new Size(230, 15);
            lblPhuCanhBao.TabIndex = 1;
            lblPhuCanhBao.Text = "Cảnh báo chưa xử lý trong 24 giờ gần nhất";
            // 
            // bangCanhBao
            // 
            bangCanhBao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            bangCanhBao.Dock = DockStyle.Fill;
            bangCanhBao.Location = new Point(16, 57);
            bangCanhBao.Margin = new Padding(0, 8, 0, 0);
            bangCanhBao.Name = "bangCanhBao";
            bangCanhBao.Size = new Size(424, 254);
            bangCanhBao.TabIndex = 2;
            // 
            // UcTongQuan
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.NenPhu;
            Controls.Add(layoutGoc);
            Name = "UcTongQuan";
            Padding = new Padding(24, 20, 24, 20);
            Size = new Size(1100, 800);
            layoutGoc.ResumeLayout(false);
            layoutGoc.PerformLayout();
            layoutDau.ResumeLayout(false);
            layoutDau.PerformLayout();
            layoutTieuDe.ResumeLayout(false);
            layoutTieuDe.PerformLayout();
            layoutBieuDo.ResumeLayout(false);
            theTaiNguyen.ResumeLayout(false);
            layoutTheTaiNguyen.ResumeLayout(false);
            layoutTheTaiNguyen.PerformLayout();
            theOnline.ResumeLayout(false);
            layoutTheOnline.ResumeLayout(false);
            layoutTheOnline.PerformLayout();
            layoutDuoi.ResumeLayout(false);
            theThietBi.ResumeLayout(false);
            layoutTheThietBi.ResumeLayout(false);
            layoutTheThietBi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bangThietBi).EndInit();
            theCanhBao.ResumeLayout(false);
            layoutTheCanhBao.ResumeLayout(false);
            layoutTheCanhBao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bangCanhBao).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutGoc = null!;
        private TableLayoutPanel layoutDau = null!;
        private TableLayoutPanel layoutTieuDe = null!;
        private Label lblTieuDe = null!;
        private Label lblCapNhat = null!;
        private Button btnLamMoi = null!;
        private TableLayoutPanel layoutKpi = null!;
        private TableLayoutPanel layoutBieuDo = null!;
        private BoGocPanel theTaiNguyen = null!;
        private TableLayoutPanel layoutTheTaiNguyen = null!;
        private Label lblTieuDeTaiNguyen = null!;
        private Label lblPhuTaiNguyen = null!;
        private BieuDoDuong bieuDoTaiNguyen = null!;
        private BoGocPanel theOnline = null!;
        private TableLayoutPanel layoutTheOnline = null!;
        private Label lblTieuDeOnline = null!;
        private Label lblPhuOnline = null!;
        private BieuDoCotChong bieuDoOnline = null!;
        private TableLayoutPanel layoutDuoi = null!;
        private BoGocPanel theThietBi = null!;
        private TableLayoutPanel layoutTheThietBi = null!;
        private Label lblTieuDeThietBi = null!;
        private Label lblPhuThietBi = null!;
        private DataGridView bangThietBi = null!;
        private BoGocPanel theCanhBao = null!;
        private TableLayoutPanel layoutTheCanhBao = null!;
        private Label lblTieuDeCanhBao = null!;
        private Label lblPhuCanhBao = null!;
        private DataGridView bangCanhBao = null!;
    }
}
