using System.Net;
using GiamSatTuXa.MayKhach.DichVu;
using GiamSatTuXa.MayKhach.Networking;

namespace GiamSatTuXa.MayKhach.Forms;

/// <summary>
/// code-behind UI thuần: gọi ClientAgent, cập nhật control theo sự kiện trạng thái.
/// Không có logic kết nối, không có await, không có logic phức tạp ở đây.
/// </summary>
public partial class FormConnection : Form
{
    private readonly ClientAgent _agent;

    public FormConnection(ClientAgent agent)
    {
        InitializeComponent();
        _agent = agent;
        _txtIp.Text = agent.CauHinh.IpAddress;
        _txtPort.Text = agent.CauHinh.DataPort.ToString();

        _btnKetNoi.Click += NutKetNoi_Click;
        _btnHuyKetNoi.Click += NutHuyKetNoi_Click;
        _btnAn.Click += NutAn_Click;
        _mnuTrangThai.Click += MenuTrangThai_Click;
        _mnuMoLai.Click += MenuMoLai_Click;
        _mnuThoat.Click += MenuThoat_Click;
        _agent.TrangThaiThayDoi += Agent_TrangThai;
        _agent.TrangThaiCanhBaoThayDoi += Agent_CanhBao;

        CapNhatFooter("Chưa kết nối");
        CapNhatMucGhepNoi();
        CapNhatTrangThai(agent.TrangThaiHienTai);
    }

    private async void NutKetNoi_Click(object? sender, EventArgs e)
    {
        switch (_agent.TrangThaiHienTai.Loai)
        {
            case LoaiTrangThai.DangMoChiaSe:
            case LoaiTrangThai.DangGiamSatManHinh:
                _btnKetNoi.Enabled = false;
                _agent.DungChiaSe();
                return;
            case LoaiTrangThai.DaKetNoi:
            case LoaiTrangThai.LoiManHinh:
                _agent.BatDauChiaSe();
                return;
        }

        if (!IPAddress.TryParse(_txtIp.Text.Trim(), out _) ||
            !int.TryParse(_txtPort.Text.Trim(), out int port) ||
            port is < 1 or > 65534)
        {
            CapNhatTrangThai(new TrangThaiEventArgs(
                LoaiTrangThai.KetNoiThatBai,
                "Địa chỉ IP hoặc cổng không hợp lệ."));
            return;
        }

        _agent.LuuDiaChi(_txtIp.Text, port);
        if (_agent.TrangThaiHienTai.Loai is LoaiTrangThai.KetNoiThatBai or LoaiTrangThai.DaNgat)
        {
            // Vòng kết nối lại đang chờ backoff: dừng vòng cũ để thử ngay địa chỉ mới.
            await _agent.NgatKetNoiAsync().ConfigureAwait(true);
        }
        _agent.BatDauKetNoi();
    }

    private async void NutHuyKetNoi_Click(object? sender, EventArgs e)
    {
        _btnHuyKetNoi.Enabled = false;
        _btnKetNoi.Enabled = false;
        await _agent.NgatKetNoiAsync().ConfigureAwait(false);
        // NgatKetNoiAsync đã cập nhật UI qua sự kiện trạng thái (Chưa kết nối → ẩn nút Huỷ).
        // Không chạm control trực tiếp sau await: có thể chạy trên luồng nền do ConfigureAwait(false).
    }

    private void NutAn_Click(object? sender, EventArgs e)
    {
        if (_agent.TrangThaiHienTai.Loai is not (LoaiTrangThai.DangMoChiaSe or LoaiTrangThai.DangGiamSatManHinh)) Hide();
    }

    private void MenuTrangThai_Click(object? sender, EventArgs e) =>
        _khay.ShowBalloonTip(3000, "Trạng thái kết nối", _lblTrangThai.Text, ToolTipIcon.Info);

    private void MenuMoLai_Click(object? sender, EventArgs e)
    {
        Show();
        BringToFront();
    }

    private void MenuThoat_Click(object? sender, EventArgs e) => _agent.Thoat();

    private void Agent_TrangThai(object? sender, TrangThaiEventArgs suKien) =>
        BaoUI(() => CapNhatTrangThai(suKien));

    /// <summary>
    /// Cảnh báo KHÔNG phải lỗi kết nối (lỗi Collector, lỗi stream màn hình):
    /// chỉ cập nhật dòng chi tiết + footer + icon khay. Không đổi tiêu đề,
    /// không đổi màu chấm, không bật lại nút Kết nối — vì cổng 9100 vẫn ổn định.
    /// </summary>
    private void Agent_CanhBao(object? sender, TrangThaiEventArgs suKien) =>
        BaoUI(() =>
        {
            if (IsDisposed || _agent.TrangThaiHienTai.Loai is LoaiTrangThai.DangMoChiaSe or LoaiTrangThai.DangGiamSatManHinh or LoaiTrangThai.LoiManHinh)
            {
                return;
            }

            _lblTrangThai.Text = suKien.ThongBao;
            DatBieuTuong(SystemIcons.Warning, suKien.ThongBao);
            CapNhatFooter(suKien.Loai == LoaiTrangThai.LoiManHinh
                ? "Chưa xem được màn hình"
                : "Một nguồn dữ liệu bị gián đoạn");
        });

    private void CapNhatTrangThai(TrangThaiEventArgs suKien)
    {
        if (IsDisposed)
        {
            return;
        }

        _lblTrangThai.Text = suKien.ThongBao;
        CapNhatMucGhepNoi();
        // Chỉ khoá địa chỉ khi đang dùng để kết nối/chia sẻ. Ở trạng thái Chưa kết nối,
        // Kết nối thất bại hoặc Mất kết nối, người dùng phải sửa được IP/Port để chuyển sang Server khác.
        _txtIp.ReadOnly = _txtPort.ReadOnly = suKien.Loai is LoaiTrangThai.DangKetNoi
            or LoaiTrangThai.DangChoDuyet
            or LoaiTrangThai.DaKetNoi
            or LoaiTrangThai.LoiManHinh
            or LoaiTrangThai.DangMoChiaSe
            or LoaiTrangThai.DangGiamSatManHinh
            or LoaiTrangThai.KetThucGiamSat;
        _btnHuyKetNoi.Enabled = true;

        switch (suKien.Loai)
        {
            case LoaiTrangThai.ChuaKetNoi:
                _lblTieuDeTrangThai.Text = "Chưa kết nối";
                _dotTrangThai.Mau = Color.FromArgb(156, 163, 175);
                _dotTrangThai.NhipNhay = false;
                _tienTrinh.Visible = false;
                _btnKetNoi.Enabled = true;
                _btnKetNoi.Text = "Kết nối";
                _btnAn.Visible = false;
                _btnHuyKetNoi.Visible = false;
                DatBieuTuong(SystemIcons.Application, "NetMonitorPro Client Agent — chưa kết nối");
                CapNhatFooter("Chưa kết nối");
                break;

            case LoaiTrangThai.DangKetNoi:
                _lblTieuDeTrangThai.Text = "Đang kết nối";
                _dotTrangThai.Mau = Color.FromArgb(156, 163, 175);
                _dotTrangThai.NhipNhay = false;
                _tienTrinh.Visible = true;
                _btnKetNoi.Enabled = false;
                _btnKetNoi.Text = "Đang kết nối...";
                _btnHuyKetNoi.Visible = true;
                CapNhatFooter("Đang kết nối");
                break;

            case LoaiTrangThai.DangChoDuyet:
                _lblTieuDeTrangThai.Text = "Đang chờ phê duyệt";
                _dotTrangThai.Mau = Color.FromArgb(234, 179, 8);
                _dotTrangThai.NhipNhay = true;
                _tienTrinh.Visible = true;
                _btnKetNoi.Enabled = false;
                _btnKetNoi.Text = "Đang chờ duyệt...";
                _btnHuyKetNoi.Visible = true;
                DatBieuTuong(SystemIcons.Warning, "Đang chờ quản trị viên phê duyệt...");
                CapNhatFooter("Đang chờ phê duyệt");
                break;

            case LoaiTrangThai.DaKetNoi:
            case LoaiTrangThai.LoiManHinh:
                _lblTieuDeTrangThai.Text = "Đã kết nối";
                _dotTrangThai.Mau = Color.FromArgb(34, 197, 94);
                _dotTrangThai.NhipNhay = false;
                _tienTrinh.Visible = false;
                _btnKetNoi.Enabled = true;
                _btnKetNoi.Text = "Chia sẻ màn hình";
                _btnAn.Visible = true;
                _btnHuyKetNoi.Visible = true;
                DatBieuTuong(SystemIcons.Application, "NetMonitorPro Client Agent — đã kết nối");
                CapNhatFooter("Đã kết nối");
                if (suKien.Loai == LoaiTrangThai.LoiManHinh)
                {
                    _lblTieuDeTrangThai.Text = "Đã kết nối · Không thể chia sẻ";
                    DatBieuTuong(SystemIcons.Warning, "Chưa chia sẻ được màn hình");
                    CapNhatFooter("Chưa chia sẻ được màn hình");
                }

                break;

            case LoaiTrangThai.KetNoiThatBai:
                _lblTieuDeTrangThai.Text = "Kết nối thất bại";
                _dotTrangThai.Mau = Color.FromArgb(239, 68, 68);
                _dotTrangThai.NhipNhay = false;
                _tienTrinh.Visible = false;
                _btnKetNoi.Enabled = true;
                _btnKetNoi.Text = "Kết nối";
                _btnAn.Visible = _agent.DaDuyet;
                _btnHuyKetNoi.Visible = false;
                DatBieuTuong(SystemIcons.Error, "Kết nối thất bại — mở cửa sổ để xem chi tiết");
                CapNhatFooter("Kết nối thất bại");
                break;

            case LoaiTrangThai.DaNgat:
                _lblTieuDeTrangThai.Text = "Mất kết nối";
                _dotTrangThai.Mau = Color.FromArgb(156, 163, 175);
                _dotTrangThai.NhipNhay = false;
                _tienTrinh.Visible = false;
                _btnKetNoi.Enabled = true;
                _btnKetNoi.Text = "Kết nối";
                _btnHuyKetNoi.Visible = false;
                CapNhatFooter("Mất kết nối");
                break;

            case LoaiTrangThai.DangMoChiaSe:
            case LoaiTrangThai.DangGiamSatManHinh:
                bool dangMo = suKien.Loai == LoaiTrangThai.DangMoChiaSe;
                _lblTieuDeTrangThai.Text = dangMo ? "Đang mở phiên chia sẻ" : "Đang chia sẻ màn hình";
                _dotTrangThai.Mau = Color.FromArgb(234, 179, 8);
                _dotTrangThai.NhipNhay = true;
                _tienTrinh.Visible = dangMo;
                _btnKetNoi.Enabled = true;
                _btnKetNoi.Text = "Dừng chia sẻ";
                _btnAn.Visible = false;
                _btnHuyKetNoi.Visible = true;
                DatBieuTuong(SystemIcons.Warning, _lblTieuDeTrangThai.Text);
                CapNhatFooter(_lblTieuDeTrangThai.Text);
                break;

            case LoaiTrangThai.KetThucGiamSat:
                _lblTieuDeTrangThai.Text = "Đã kết nối";
                _dotTrangThai.Mau = _agent.DaDuyet
                    ? Color.FromArgb(34, 197, 94)
                    : Color.FromArgb(156, 163, 175);
                _dotTrangThai.NhipNhay = false;
                _btnHuyKetNoi.Visible = _agent.DaDuyet;
                DatBieuTuong(SystemIcons.Application, "NetMonitorPro Client Agent");
                CapNhatFooter(_agent.DaDuyet ? "Đã kết nối" : "Chưa kết nối");
                break;

            // Hai trạng thái dưới đây chỉ đến được đây qua đường dự phòng (bảo vệ
            // mặc định). Về mặt logic ClientAgent đã không đưa chúng vào tiêu đề —
            // nếu có vào thì cũng tuyệt đối không được bật lại nút Kết nối.
            case LoaiTrangThai.LoiCollector:
                _tienTrinh.Visible = false;
                _btnKetNoi.Enabled = false;
                _btnKetNoi.Text = _agent.DaDuyet ? "Đã kết nối" : "Kết nối";
                _btnHuyKetNoi.Visible = _agent.DaDuyet;
                CapNhatFooter(_agent.DaDuyet ? "Đã kết nối" : "Chưa kết nối");
                break;
        }
    }

    /// <summary>Mục "TRẠNG THÁI GHÉP NỐI": đọc GUID/ma yêu cầu từ cấu hình cục bộ.</summary>
    private void CapNhatMucGhepNoi()
    {
        if (_agent.DaDuyet)
        {
            _dotGhepNoi.Mau = Color.FromArgb(34, 197, 94);
            _dotGhepNoi.NhipNhay = false;
            _lblGhepNoi.Text = "Đã ghép nối";
            _lblGhepNoiChiTiet.Text = $"Mã thiết bị: {_agent.CauHinh.DeviceCode}";
        }
        else if (!string.IsNullOrWhiteSpace(_agent.CauHinh.MaYeuCau))
        {
            _dotGhepNoi.Mau = Color.FromArgb(234, 179, 8);
            _dotGhepNoi.NhipNhay = true;
            _lblGhepNoi.Text = "Chưa có GUID ghép nối";
            _lblGhepNoiChiTiet.Text =
                $"Yêu cầu {_agent.CauHinh.MaYeuCau} đang chờ Server phê duyệt.";
        }
        else
        {
            _dotGhepNoi.Mau = Color.FromArgb(156, 163, 175);
            _dotGhepNoi.NhipNhay = false;
            _lblGhepNoi.Text = "Chưa có GUID ghép nối";
            _lblGhepNoiChiTiet.Text = "Nhấn Kết nối để gửi yêu cầu ghép nối tới Server.";
        }
    }

    private void CapNhatFooter(string trangThai)
    {
        // Bỏ mã commit để số phiên bản vừa với thanh trạng thái.
        string phienBan = Application.ProductVersion.Split('+')[0];
        _phienBan.Text = $"Client Agent v{phienBan}  •  {Environment.MachineName}  •  {trangThai}";
    }

    private void DatBieuTuong(Icon icon, string tooltip)
    {
        _khay.Icon = icon;
        _khay.Text = tooltip.Length <= 127 ? tooltip : tooltip[..126] + "…";
    }

    private void BaoUI(Action capNhat)
    {
        if (IsDisposed)
        {
            return;
        }

        if (!IsHandleCreated)
        {
            // Agent chạy nền nên Form có thể chưa từng được Show() → cửa sổ chính
            // chưa có handle, trong khi các sự kiện trạng thái vẫn đến từ luồng network.
            // Vẫn cập nhật control: khi đó control con cũng chưa có handle nên ghi
            // giá trị là an toàn, và nội dung sẽ đúng ngay khi mở lại từ khay.
            // Nếu return ở đây thì mở lại cửa sổ sẽ thấy trạng thái cũ lúc khởi động.
            capNhat();
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(capNhat);
        }
        else
        {
            capNhat();
        }
    }
}
