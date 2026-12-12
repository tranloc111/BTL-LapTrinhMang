#nullable enable

using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri.ManHinh
{
    partial class UcTrangCoBan
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            layoutGoc = new TableLayoutPanel();
            layoutDau = new TableLayoutPanel();
            lblTieuDe = new Label();
            lblMoTa = new Label();
            panelNoiDung = new Panel();
            layoutGoc.SuspendLayout();
            layoutDau.SuspendLayout();
            SuspendLayout();
            // 
            // layoutGoc
            // 
            layoutGoc.ColumnCount = 1;
            layoutGoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGoc.Controls.Add(layoutDau, 0, 0);
            layoutGoc.Controls.Add(panelNoiDung, 0, 1);
            layoutGoc.Dock = DockStyle.Fill;
            layoutGoc.Location = new Point(24, 20);
            layoutGoc.Margin = new Padding(0);
            layoutGoc.Name = "layoutGoc";
            layoutGoc.RowCount = 2;
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutGoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGoc.Size = new Size(752, 460);
            layoutGoc.TabIndex = 0;
            // 
            // layoutDau
            // 
            layoutDau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutDau.AutoSize = true;
            layoutDau.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layoutDau.ColumnCount = 1;
            layoutDau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutDau.Controls.Add(lblTieuDe, 0, 0);
            layoutDau.Controls.Add(lblMoTa, 0, 1);
            layoutDau.Location = new Point(0, 0);
            layoutDau.Margin = new Padding(0);
            layoutDau.Name = "layoutDau";
            layoutDau.RowCount = 2;
            layoutDau.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutDau.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutDau.Size = new Size(752, 52);
            layoutDau.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = UiTheme.ChuNuaDam15;
            lblTieuDe.ForeColor = UiTheme.ChuChinh;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Margin = new Padding(0, 0, 0, 2);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(120, 28);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Tiêu đề trang";
            // 
            // lblMoTa
            // 
            lblMoTa.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblMoTa.Font = UiTheme.ChuThuong95;
            lblMoTa.ForeColor = UiTheme.ChuPhu;
            lblMoTa.Location = new Point(0, 30);
            lblMoTa.Margin = new Padding(0);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(752, 22);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Mô tả ngắn về màn hình.";
            // 
            // panelNoiDung
            // 
            panelNoiDung.Dock = DockStyle.Fill;
            panelNoiDung.Location = new Point(0, 66);
            panelNoiDung.Margin = new Padding(0, 14, 0, 0);
            panelNoiDung.Name = "panelNoiDung";
            panelNoiDung.Size = new Size(752, 394);
            panelNoiDung.TabIndex = 1;
            // 
            // UcTrangCoBan
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.NenPhu;
            Controls.Add(layoutGoc);
            Name = "UcTrangCoBan";
            Padding = new Padding(24, 20, 24, 20);
            Size = new Size(800, 500);
            layoutGoc.ResumeLayout(false);
            layoutGoc.PerformLayout();
            layoutDau.ResumeLayout(false);
            layoutDau.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutGoc = null!;
        private TableLayoutPanel layoutDau = null!;
        private Label lblTieuDe = null!;
        private Label lblMoTa = null!;
        private Panel panelNoiDung = null!;
    }
}
