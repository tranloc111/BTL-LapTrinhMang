using GiamSatTuXa.QuanTri.GiaoDien;

namespace GiamSatTuXa.QuanTri;

/// <summary>
/// Hộp thoại nhập một chuỗi ngắn (đổi tên nhóm, đổi tên hiển thị thiết bị).
/// Dựng hoàn toàn trong mã nguồn nên không cần file designer.
/// </summary>
public sealed class FrmNhapGiaTri : Form
{
    private readonly OTextBox _oGiaTri = new();
    private readonly Label _lblLoi = new();
    private readonly Button _btnLuu = UiTheme.TaoNutChinh("Lưu thay đổi");
    private readonly int _chieuDaiToiDa;

    public FrmNhapGiaTri(string tieuDe, string nhan, string giaTriBanDau, int chieuDaiToiDa = 80)
    {
        _chieuDaiToiDa = Math.Max(1, chieuDaiToiDa);

        Text = tieuDe;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = UiTheme.NenChinh;
        Font = UiTheme.ChuThuong9;
        ClientSize = new Size(460, 212);

        XayDungGiaoDien(nhan, giaTriBanDau);

        // Khai báo sau khi dựng xong để AutoScale áp dụng cho toàn bộ cây điều khiển.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
    }

    public string GiaTri => _oGiaTri.GiaTri.Trim();

    private void XayDungGiaoDien(string nhan, string giaTriBanDau)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = UiTheme.NenChinh,
            Padding = new Padding(24, 20, 24, 20)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 5; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        _oGiaTri.GiaTri = giaTriBanDau;
        _oGiaTri.Height = 44;
        _oGiaTri.Dock = DockStyle.Fill;
        _oGiaTri.Margin = new Padding(0, 0, 0, 6);

        _lblLoi.Font = UiTheme.ChuThuong9;
        _lblLoi.ForeColor = UiTheme.Do;
        _lblLoi.AutoSize = true;
        _lblLoi.Margin = new Padding(0, 2, 0, 2);
        _lblLoi.Visible = false;

        _btnLuu.Height = 40;
        _btnLuu.Width = 130;
        _btnLuu.Dock = DockStyle.None;
        _btnLuu.Margin = new Padding(8, 0, 0, 0);
        _btnLuu.Click += BtnLuu_Click;

        var btnHuy = UiTheme.TaoNutPhu("Hủy bỏ");
        btnHuy.Height = 40;
        btnHuy.Width = 100;
        btnHuy.Dock = DockStyle.None;
        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.Margin = new Padding(0);

        var flowNut = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            BackColor = UiTheme.NenChinh,
            Margin = new Padding(0, 6, 0, 0)
        };
        flowNut.Controls.Add(_btnLuu);
        flowNut.Controls.Add(btnHuy);

        layout.Controls.Add(new Label
        {
            Text = this.Text,
            Font = UiTheme.ChuNuaDam15,
            ForeColor = UiTheme.ChuChinh,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4)
        }, 0, 0);

        layout.Controls.Add(new Label
        {
            Text = nhan,
            Font = UiTheme.ChuDam85,
            ForeColor = UiTheme.ChuPhu,
            AutoSize = true,
            Margin = new Padding(0, 4, 0, 8)
        }, 0, 1);

        layout.Controls.Add(_oGiaTri, 0, 2);
        layout.Controls.Add(_lblLoi, 0, 3);
        layout.Controls.Add(flowNut, 0, 4);

        Controls.Add(layout);
        AcceptButton = _btnLuu;
        CancelButton = btnHuy;
    }

    private void BtnLuu_Click(object? sender, EventArgs e)
    {
        string giaTri = GiaTri;
        if (giaTri.Length == 0)
        {
            HienLoi("Không được để trống.");
            return;
        }

        if (giaTri.Length > _chieuDaiToiDa)
        {
            HienLoi($"Tối đa {_chieuDaiToiDa} ký tự.");
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void HienLoi(string thongDiep)
    {
        _lblLoi.Text = thongDiep;
        _lblLoi.Visible = true;
    }
}
