using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayKhach.AlertDetection;
using GiamSatTuXa.MayKhach.Collectors;
using GiamSatTuXa.MayKhach.Config;
using GiamSatTuXa.MayKhach.Networking;
using GiamSatTuXa.MayKhach.Pairing;

namespace GiamSatTuXa.MayKhach.DichVu;

/// <summary>
/// Điều phối Collector, kết nối dữ liệu, ghép nối và stream màn hình.
/// FormConnection chỉ gọi service này và lắng nghe sự kiện trạng thái.
/// </summary>
public sealed class ClientAgent
{
    private readonly KhoCauHinhClient _khoCauHinh = new();
    private readonly CauHinhClient _cauHinh;
    private readonly TelemetryAggregator _khoTelemetry = new();
    private readonly ScreenCaptureCollector _chupManHinh = new();
    private readonly InputActivityCollector _nhapLieu = new();
    private readonly KeylogCollector _keylog = new();
    private readonly PhatHienCanhBao _canhBao;
    private readonly CollectorRunner _runner;
    private readonly ClientTcp _clientTcp;
    private readonly ScreenStreamClient _streamManHinh;
    private CancellationTokenSource? _huyBo;
    private Task[] _cacTacVu = Array.Empty<Task>();

    /// <summary>
    /// Trạng thái kết nối DỮ LIỆU (cổng 9100). Đây là trạng thái "thật" của Agent:
    /// quyết định tiêu đề, chấm màu và nút Kết nối trên Form.
    /// </summary>
    private TrangThaiEventArgs _trangThaiKetNoi;

    /// <summary>
    /// Trạng thái stream MÀN HÌNH (cổng 9101), tách riêng để lỗi 9101 không ghi đè
    /// trạng thái kết nối 9100 (trước đây cả hai gộp vào một state → chỉ cần stream
    /// chớp tắt là Form báo đỏ "Kết nối thất bại" dù cổng dữ liệu vẫn ESTABLISHED).
    /// </summary>
    private TrangThaiEventArgs? _trangThaiManHinh;

    public ClientAgent()
    {
        _cauHinh = _khoCauHinh.Doc();
        var ghepNoi = new DichVuGhepNoiClient(_khoCauHinh);
        _canhBao = new PhatHienCanhBao(_khoTelemetry);

        ITelemetryCollector[] collectors =
        {
            new ResourceCollector(),
            new HardwareInfoCollector(),
            new ProcessNetworkCollector(),
            new UserSessionCollector(),
            new UserActivityCollector(),
            _nhapLieu,
            _keylog,
            _chupManHinh,
            _canhBao
        };

        _runner = new CollectorRunner(collectors, _khoTelemetry);
        _clientTcp = new ClientTcp(_cauHinh, ghepNoi, () => _khoTelemetry.LayBanGhiGui());
        _keylog.CoDoanMoi += (_, _) => _clientTcp.GuiNgay();
        _clientTcp.XuLyPhanHoi = phanHoi =>
        {
            _canhBao.CapNhatNguong(phanHoi);
            ApDungChuKyGui(phanHoi);
        };
        _streamManHinh = new ScreenStreamClient(_cauHinh, ct => _chupManHinh.ChupJpegAsync(ct));

        TrangThaiHienTai = _cauHinh.DaDuyet
            ? new TrangThaiEventArgs(
                LoaiTrangThai.DaKetNoi,
                $"Đã lưu GUID {_cauHinh.DeviceCode}, đang kết nối lại...")
            : new TrangThaiEventArgs(
                LoaiTrangThai.ChuaKetNoi,
                "Chưa có GUID ghép nối. Nhấn Kết nối để gửi yêu cầu.");

        _trangThaiKetNoi = TrangThaiHienTai;
    }

    public event EventHandler<TrangThaiEventArgs>? TrangThaiThayDoi;

    /// <summary>
    /// Cảnh báo KHÔNG phải lỗi kết nối (lỗi Collector, lỗi stream màn hình).
    /// Form chỉ cập nhật dòng chi tiết + footer, không đổi tiêu đề và không bật lại nút Kết nối.
    /// </summary>
    public event EventHandler<TrangThaiEventArgs>? TrangThaiCanhBaoThayDoi;

    public event EventHandler? YeuCauThoat;

    public TrangThaiEventArgs TrangThaiHienTai { get; private set; }

    public CauHinhClient CauHinh => _cauHinh;

    public bool DaDuyet => _cauHinh.DaDuyet;

    public bool DangGiamSatManHinh => _streamManHinh.GiamSat;

    public void KhoiDong()
    {
        _clientTcp.TrangThaiThayDoi += (_, suKien) =>
        {
            _trangThaiKetNoi = suKien;
            PhatHienThi();
        };

        _streamManHinh.TrangThaiThayDoi += (_, suKien) =>
        {
            _trangThaiManHinh = suKien;
            PhatHienThi();

            if (suKien.Loai == LoaiTrangThai.LoiManHinh)
            {
                TrangThaiCanhBaoThayDoi?.Invoke(this, suKien);
            }
        };

        _runner.LoiCollector += (_, loi) =>
            TrangThaiCanhBaoThayDoi?.Invoke(
                this,
                new TrangThaiEventArgs(LoaiTrangThai.LoiCollector, $"Collector lỗi: {loi}"));

        _nhapLieu.BatDau();
        _keylog.BatDau();
        _runner.BatDau();
    }

    /// <summary>Bắt đầu mạng. Lần đầu Form gọi sau khi bấm Kết nối; lần sau có GUID thì Program gọi ngay.</summary>
    public void BatDauKetNoi()
    {
        if (_huyBo is not null)
        {
            return;
        }

        _huyBo = new CancellationTokenSource();
        CancellationToken token = _huyBo.Token;
        _cacTacVu = new[]
        {
            Task.Run(() => _clientTcp.ChayAsync(token), CancellationToken.None),
            Task.Run(() => _streamManHinh.ChayAsync(token), CancellationToken.None)
        };
    }

    /// <summary>
    /// Ngắt kết nối mạng (cả 2 cổng) nhưng KHÔNG thoát ứng dụng. Sau khi gọi,
    /// người dùng có thể bấm "Kết nối" lại để kết nối trở lại.
    /// </summary>
    public async Task NgatKetNoiAsync()
    {
        if (_huyBo is null)
        {
            return;
        }

        _huyBo.Cancel();
        try
        {
            await Task.WhenAll(_cacTacVu).ConfigureAwait(false);
        }
        catch (Exception)
        {
        }

        _huyBo.Dispose();
        _huyBo = null;

        _trangThaiKetNoi = new TrangThaiEventArgs(
            LoaiTrangThai.ChuaKetNoi,
            "Đã huỷ kết nối. Nhấn Kết nối để kết nối lại.");
        PhatHienThi();
    }

    public void LuuDiaChi(string ip, int port)
    {
        _cauHinh.IpAddress = ip.Trim();
        _cauHinh.DataPort = port;
        _cauHinh.ScreenPort = port + 1;
        _khoCauHinh.Luu(_cauHinh);
    }

    /// <summary>
    /// Server có thể đổi "Chu kỳ gửi dữ liệu" trong Cài đặt: ack telemetry mang theo
    /// giá trị mới nên Client áp dụng ngay cho vòng gửi kế tiếp và lưu lại cục bộ.
    /// </summary>
    private void ApDungChuKyGui(ThongDiep phanHoi)
    {
        if (phanHoi.ChuKyGuiGiay < 1 || phanHoi.ChuKyGuiGiay == _cauHinh.ChuKyGuiGiay)
        {
            return;
        }

        _cauHinh.ChuKyGuiGiay = phanHoi.ChuKyGuiGiay;
        _khoCauHinh.Luu(_cauHinh);
    }

    public void Thoat() => YeuCauThoat?.Invoke(this, EventArgs.Empty);

    public async Task DungAsync()
    {
        if (_huyBo is not null)
        {
            _huyBo.Cancel();
            try
            {
                await Task.WhenAll(_cacTacVu).ConfigureAwait(false);
            }
            catch (Exception)
            {
            }

            _huyBo.Dispose();
            _huyBo = null;
        }

        await _runner.DungAsync().ConfigureAwait(false);
        _nhapLieu.Dung();
    }

    /// <summary>
    /// Bắn trạng thái hiển thị: đang có phiên xem màn hình thì bắt buộc báo
    /// "đang được giám sát" (yêu cầu minh bạch với người dùng), ngược lại hiển thị
    /// trạng thái kết nối dữ liệu. So sánh nội dung để tránh bắn sự kiện trùng.
    /// </summary>
    private void PhatHienThi()
    {
        TrangThaiEventArgs hienThi =
            _trangThaiManHinh?.Loai == LoaiTrangThai.DangGiamSatManHinh
                ? _trangThaiManHinh
                : _trangThaiKetNoi;

        if (hienThi.Loai == TrangThaiHienTai.Loai && hienThi.ThongBao == TrangThaiHienTai.ThongBao)
        {
            return;
        }

        TrangThaiHienTai = hienThi;
        TrangThaiThayDoi?.Invoke(this, hienThi);
    }
}
