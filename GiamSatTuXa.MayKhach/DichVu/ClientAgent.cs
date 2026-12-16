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
    private readonly object _khoaPhien = new();
    private CancellationTokenSource? _huyBo;
    private CancellationTokenSource? _huyChiaSe;
    private Task _tacVuDuLieu = Task.CompletedTask;
    private Task _tacVuManHinh = Task.CompletedTask;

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
        _clientTcp.XuLyPhanHoi += phanHoi =>
        {
            _canhBao.CapNhatNguong(phanHoi);
            ApDungChuKyGui(phanHoi);
            _keylog.DatChoPhepGhi(_cauHinh.DaDuyet);
        };
        _streamManHinh = new ScreenStreamClient(
            _cauHinh,
            ct => _chupManHinh.ChupJpegAsync(ct),
            () => (_khoTelemetry.GiaTriCpu(), _khoTelemetry.GiaTriRam()));

        TrangThaiHienTai = _cauHinh.DaDuyet
            ? new TrangThaiEventArgs(
                LoaiTrangThai.DangKetNoi,
                $"Đã lưu GUID {_cauHinh.DeviceCode}, đang kết nối lại...")
            : new TrangThaiEventArgs(
                LoaiTrangThai.ChuaKetNoi,
                "Chưa có GUID ghép nối. Nhấn Kết nối để gửi yêu cầu.");

        _trangThaiKetNoi = TrangThaiHienTai;
    }

    public event EventHandler<TrangThaiEventArgs>? TrangThaiThayDoi;

    /// <summary>
    /// Cảnh báo từ Collector, tách riêng khỏi trạng thái kết nối và chia sẻ màn hình.
    /// </summary>
    public event EventHandler<TrangThaiEventArgs>? TrangThaiCanhBaoThayDoi;

    public event EventHandler? YeuCauThoat;

    public TrangThaiEventArgs TrangThaiHienTai { get; private set; }

    public CauHinhClient CauHinh => _cauHinh;

    public bool DaDuyet => _cauHinh.DaDuyet;

    public bool DangGiamSatManHinh => TrangThaiHienTai.Loai == LoaiTrangThai.DangGiamSatManHinh;

    public void KhoiDong()
    {
        // Chỉ ghi keylog khi đã được Admin duyệt (DaDuyet). Trước đó hook vẫn chạy
        // nhưng GhiPhim bỏ qua và buffer luôn rỗng, không đệm dữ liệu chờ duyệt.
        // DatChoPhepGhi được đồng bộ lại ở mỗi phản hồi Server (xem constructor).
        _keylog.DatChoPhepGhi(_cauHinh.DaDuyet);
        _clientTcp.TrangThaiThayDoi += (_, suKien) =>
        {
            lock (_khoaPhien)
            {
                if (_huyBo is not { IsCancellationRequested: false }) return;
                _trangThaiKetNoi = suKien;
                if (suKien.Loai != LoaiTrangThai.DaKetNoi)
                {
                    _huyChiaSe?.Cancel();
                    _trangThaiManHinh = null;
                    // Mất kết nối đã xác nhận: giữ nguyên DatChoPhepGhi theo DaDuyet
                    // (đã xử lý ở XuLyPhanHoi), không tự chặn khi chỉ là rớt mạng tạm.
                }
                PhatHienThi();
            }
        };

        _streamManHinh.TrangThaiThayDoi += (_, suKien) =>
        {
            lock (_khoaPhien)
            {
                if (_huyChiaSe is not { IsCancellationRequested: false }) return;
                _trangThaiManHinh = suKien;
                PhatHienThi();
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
        lock (_khoaPhien)
        {
            if (_huyBo is not null) return;
            _huyBo = new CancellationTokenSource();
            CancellationToken token = _huyBo.Token;
            _trangThaiKetNoi = new TrangThaiEventArgs(LoaiTrangThai.DangKetNoi, "Đang kết nối tới Server...");
            _tacVuDuLieu = Task.Run(() => _clientTcp.ChayAsync(token));
            PhatHienThi();
        }
    }

    /// <summary>Mỗi lần chia sẻ cần thao tác tại Client trên kết nối dữ liệu đã xác nhận.</summary>
    public void BatDauChiaSe()
    {
        lock (_khoaPhien)
        {
            if (_huyBo is not { IsCancellationRequested: false } || _huyChiaSe is not null ||
                !DaDuyet || _trangThaiKetNoi.Loai != LoaiTrangThai.DaKetNoi) return;

            var nguon = CancellationTokenSource.CreateLinkedTokenSource(_huyBo.Token);
            _huyChiaSe = nguon;
            _trangThaiManHinh = new TrangThaiEventArgs(LoaiTrangThai.DangMoChiaSe,
                $"Đang mở phiên chia sẻ với {_cauHinh.IpAddress} trên cổng {_cauHinh.ScreenPort}...");
            _tacVuManHinh = Task.Run(() => ChiaSeAsync(nguon));
            PhatHienThi();
        }
    }

    public void DungChiaSe()
    {
        lock (_khoaPhien) _huyChiaSe?.Cancel();
    }

    private async Task ChiaSeAsync(CancellationTokenSource nguon)
    {
        TrangThaiEventArgs? canhBao = null;
        try
        {
            await _streamManHinh.ChayAsync(nguon.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (nguon.IsCancellationRequested) { }
        catch (Exception loi) when (loi is not OutOfMemoryException)
        {
            string chiTiet = loi switch
            {
                OperationCanceledException => $"Quá thời gian chờ cổng màn hình {_cauHinh.ScreenPort}. Hãy thử lại.",
                System.Net.Sockets.SocketException or IOException =>
                    $"Không liên lạc được với máy chủ. Kiểm tra cổng màn hình {_cauHinh.ScreenPort}.",
                _ => loi.Message
            };
            canhBao = new TrangThaiEventArgs(LoaiTrangThai.LoiManHinh, chiTiet);
        }
        finally
        {
            lock (_khoaPhien)
            {
                _trangThaiManHinh = nguon.IsCancellationRequested ? null : canhBao;
                _huyChiaSe = null;
                nguon.Dispose();
                if (_huyBo is { IsCancellationRequested: false }) PhatHienThi();
            }
        }
    }

    /// <summary>
    /// Ngắt kết nối mạng (cả 2 cổng) nhưng KHÔNG thoát ứng dụng. Sau khi gọi,
    /// người dùng có thể bấm "Kết nối" lại để kết nối trở lại.
    /// </summary>
    public async Task NgatKetNoiAsync()
    {
        CancellationTokenSource nguon;
        Task dung;
        lock (_khoaPhien)
        {
            if (_huyBo is null) return;
            nguon = _huyBo;
            nguon.Cancel();
            dung = Task.WhenAll(_tacVuDuLieu, _tacVuManHinh);
        }
        try { await dung.ConfigureAwait(false); }
        catch (OperationCanceledException) when (nguon.IsCancellationRequested) { }
        lock (_khoaPhien)
        {
            if (!ReferenceEquals(_huyBo, nguon)) return;
            nguon.Dispose();
            _huyBo = null;
            _trangThaiManHinh = null;
            _trangThaiKetNoi = new TrangThaiEventArgs(
                LoaiTrangThai.ChuaKetNoi,
                "Đã huỷ kết nối. Nhấn Kết nối để kết nối lại.");
            PhatHienThi();
        }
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
        await NgatKetNoiAsync().ConfigureAwait(false);
        await _runner.DungAsync().ConfigureAwait(false);
        _nhapLieu.Dung();
    }

    /// <summary>
    /// Ưu tiên trạng thái chia sẻ, trở về trạng thái kết nối sau khi người dùng dừng.
    /// </summary>
    private void PhatHienThi()
    {
        TrangThaiEventArgs hienThi = _trangThaiManHinh ?? _trangThaiKetNoi;

        if (hienThi.Loai == TrangThaiHienTai.Loai && hienThi.ThongBao == TrangThaiHienTai.ThongBao)
        {
            return;
        }

        TrangThaiHienTai = hienThi;
        TrangThaiThayDoi?.Invoke(this, hienThi);
    }
}
