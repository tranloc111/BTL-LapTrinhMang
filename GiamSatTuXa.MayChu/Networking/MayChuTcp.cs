using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading.Channels;
using GiamSatTuXa.DungChung.DichVu;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.Kho;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayChu.DataProvider;
using GiamSatTuXa.MayChu.Ingestion;
using GiamSatTuXa.MayChu.NhatKy;
using GiamSatTuXa.MayChu.Pairing;
using GiamSatTuXa.MayChu.Storage;

namespace GiamSatTuXa.MayChu.Networking;

/// <summary>
/// Server TCP thuần: cổng dữ liệu nhận JSON đóng gói [4-byte length][payload],
/// cổng màn hình nhận bắt tay JSON rồi các khung JPEG hoặc H.264 Annex B.
/// Mỗi client chạy trong try/catch riêng nên một kết nối lỗi không làm sập Server.
/// </summary>
public sealed class MayChuTcp
{
    public static string PhienBan { get; } = typeof(MayChuTcp).Assembly.GetName().Version!.ToString(3);

    private static readonly TimeSpan NhipNhipTim = TimeSpan.FromSeconds(10);

    private readonly UngDungOptions _tuyChon;
    private readonly KhoDuLieu _kho;
    private readonly GhiNhatKyMayChu _nhatKy;
    private readonly DichVuGhepNoi _ghepNoi;
    private readonly DichVuThuThap _thuThap;
    private readonly QuanLyLuuTru _luuTru;
    private readonly NhaCungCapDuLieu _nhaCungCap;

    private readonly ConcurrentDictionary<string, byte> _ketNoi = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, long> _soGoiTheoThietBi = new(StringComparer.Ordinal);
    private readonly object _khoaKetNoiDuLieu = new();
    private readonly Dictionary<string, string> _thietBiTheoKetNoi = new(StringComparer.Ordinal);
    private readonly TrungTamKhungManHinh _trungTam = new();
    private readonly TrungTamSuKienDuLieu _suKien = new();
    private readonly object _khoaTacVu = new();
    private readonly List<Task> _tacVuKetNoi = new();
    private long _soGoiThongSo;
    private long _soKhungAnh;
    private long _soLoi;

    public MayChuTcp(UngDungOptions tuyChon, KhoDuLieu kho, GhiNhatKyMayChu nhatKy)
    {
        _tuyChon = tuyChon;
        _kho = kho;
        _nhatKy = nhatKy;
        _ghepNoi = new DichVuGhepNoi(kho.GiamSat, kho.ThietBi, kho.CauHinh, nhatKy);
        _thuThap = new DichVuThuThap(
            kho.GiamSat,
            kho.ThietBi,
            kho.GiamSat,
            kho.CauHinh,
            kho.GiamSat,
            kho.GiamSat,
            nhatKy);
        _luuTru = new QuanLyLuuTru(kho);
        _nhaCungCap = new NhaCungCapDuLieu(
            kho,
            kho.CauHinh.Get(),
            tuyChon.ServerAddress);
    }

    public async Task ChayAsync(CancellationToken huyBo = default)
    {
        // Server vừa khởi động: mọi kết nối của lần chạy trước đã đứt, đóng các phiên
        // chia sẻ màn hình còn treo trước khi nhận kết nối mới.
        _kho.GiamSat.EndAllSharingSessions();

        // Lắng nghe trên mọi giao diện mạng để máy khách trong LAN kết nối được.
        // ServerAddress chỉ là địa chỉ mặc định ghi vào cấu hình Client, không giới hạn cổng lắng nghe.
        var langNgheDuLieu = new TcpListener(IPAddress.Any, _tuyChon.DataPort);
        var langNgheManHinh = new TcpListener(IPAddress.Any, _tuyChon.ScreenPort);
        var langNgheXem = new TcpListener(IPAddress.Any, _tuyChon.ViewPort);

        try
        {
            langNgheDuLieu.Start(128);
            langNgheManHinh.Start(32);
            langNgheXem.Start(32);
        }
        catch (SocketException loi)
        {
            _nhatKy.Loi(
                $"Không mở được cổng TCP {_tuyChon.DataPort}/{_tuyChon.ScreenPort}/{_tuyChon.ViewPort}. " +
                "Kiểm tra cổng đang bị chiếm hoặc địa chỉ IP cấu hình.",
                loi);
            throw;
        }

        _nhatKy.ThongTin(
            $"GiamSatTuXa.MayChu v{PhienBan} đã khởi động. " +
            $"Data=0.0.0.0:{_tuyChon.DataPort}, " +
            $"Screen=0.0.0.0:{_tuyChon.ScreenPort}, " +
            $"View=0.0.0.0:{_tuyChon.ViewPort} (mọi giao diện mạng), " +
            $"DB={_kho.Database.DuongDan}.");
        _luuTru.GhiNhipTim(_tuyChon.DataPort, _tuyChon.ScreenPort, PhienBan);
        InTrangThai();

        using var nguonLienKet = CancellationTokenSource.CreateLinkedTokenSource(huyBo);

        Task nhanDuLieu = VongLapNhanAsync(
            langNgheDuLieu,
            "dữ liệu",
            XuLyPhienDuLieuAsync,
            nguonLienKet.Token);
        Task nhanManHinh = VongLapNhanAsync(
            langNgheManHinh,
            "màn hình",
            XuLyPhienManHinhAsync,
            nguonLienKet.Token);
        Task nhanXem = VongLapNhanAsync(
            langNgheXem,
            "xem màn hình",
            XuLyPhienXemManHinhAsync,
            nguonLienKet.Token);
        Task nhipTim = VongLapNhipTimAsync(nguonLienKet.Token);

        try
        {
            await Task.WhenAll(nhanDuLieu, nhanManHinh, nhanXem, nhipTim).ConfigureAwait(false);
        }
        finally
        {
            nguonLienKet.Cancel();
            langNgheDuLieu.Stop();
            langNgheManHinh.Stop();
            langNgheXem.Stop();
            Task[] conLai;
            lock (_khoaTacVu) conLai = _tacVuKetNoi.ToArray();
            await Task.WhenAll(conLai).ConfigureAwait(false);
            _nhatKy.ThongTin("Máy chủ đã dừng lắng nghe.");
        }
    }

    private async Task VongLapNhanAsync(
        TcpListener langNghe,
        string tenCong,
        Func<TcpClient, string, CancellationToken, Task> xuLy,
        CancellationToken huyBo)
    {
        while (!huyBo.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await langNghe.AcceptTcpClientAsync(huyBo).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException loi)
            {
                Interlocked.Increment(ref _soLoi);
                _nhatKy.Loi($"Lỗi chấp nhận kết nối trên cổng {tenCong}.", loi, "Networking");
                await Task.Delay(500, huyBo).ConfigureAwait(false);
                continue;
            }

            string maKetNoi = Guid.NewGuid().ToString("N");
            _ketNoi.TryAdd(maKetNoi, 0);
            client.NoDelay = true;

            Task tacVu = Task.Run(async () =>
            {
                try
                {
                    await xuLy(client, maKetNoi, huyBo).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception loi)
                {
                    Interlocked.Increment(ref _soLoi);
                    _nhatKy.Loi(
                        $"Phiên kết nối {maKetNoi} trên cổng {tenCong} gặp lỗi; " +
                        "các Client khác không bị ảnh hưởng.",
                        loi,
                        "Networking");
                }
                finally
                {
                    _ketNoi.TryRemove(maKetNoi, out _);
                    client.Dispose();
                }
            }, CancellationToken.None);
            lock (_khoaTacVu)
            {
                _tacVuKetNoi.RemoveAll(t => t.IsCompleted);
                _tacVuKetNoi.Add(tacVu);
            }
        }
    }

    private async Task XuLyPhienDuLieuAsync(
        TcpClient client,
        string maKetNoi,
        CancellationToken huyBo)
    {
        string diaChiTuXa = DiaChiTuXa(client);
        _nhatKy.ThongTin($"Client {maKetNoi} kết nối cổng dữ liệu từ {diaChiTuXa}.", "Networking");

        using NetworkStream luong = client.GetStream();
        try
        {
            while (!huyBo.IsCancellationRequested)
            {
                ThongDiep? goiTin = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo).ConfigureAwait(false);
                if (goiTin is null)
                {
                    break;
                }

                ThongDiep phanHoi;
                // Ghi telemetry và ghi nhận chủ kết nối trong cùng khóa với thao tác
                // ngắt kết nối, tránh kết nối cũ đánh Offline một Client vừa nối lại.
                lock (_khoaKetNoiDuLieu)
                {
                    phanHoi = goiTin.Loai switch
                    {
                        LoaiThongDiep.GhepNoi => _ghepNoi.XuLy(goiTin, diaChiTuXa),
                        LoaiThongDiep.ThongSo => XuLyThongSo(goiTin, diaChiTuXa),
                        _ => new ThongDiep
                        {
                            Loai = LoaiThongDiep.PhanHoi,
                            ThanhCong = false,
                            ThongBao = $"Loại thông điệp không được hỗ trợ: {goiTin.Loai}"
                        }
                    };

                    if (goiTin.Loai == LoaiThongDiep.ThongSo
                        && phanHoi.ThanhCong
                        && !string.IsNullOrWhiteSpace(phanHoi.DeviceCode))
                    {
                        _thietBiTheoKetNoi[maKetNoi] = phanHoi.DeviceCode;
                    }
                }

                await XuLyGoiTinTcp.GuiJsonAsync(luong, phanHoi, huyBo).ConfigureAwait(false);
            }
        }
        finally
        {
            lock (_khoaKetNoiDuLieu)
            {
                if (_thietBiTheoKetNoi.Remove(maKetNoi, out string? maThietBi)
                    && !_thietBiTheoKetNoi.ContainsValue(maThietBi)
                    && _luuTru.GhiNgatKetNoi(maThietBi))
                {
                    _suKien.Phat(new ThongDiep
                    {
                        Loai = LoaiThongDiep.CapNhatDuLieu,
                        ThanhCong = true,
                        DeviceCode = maThietBi
                    });
                }
            }

            _nhatKy.ThongTin($"Client {maKetNoi} đã ngắt cổng dữ liệu.", "Networking");
        }
    }

    private ThongDiep XuLyThongSo(ThongDiep goiTin, string diaChiTuXa)
    {
        ThongDiep ketQua = _thuThap.XuLy(goiTin, diaChiTuXa);
        if (!ketQua.ThanhCong)
        {
            Interlocked.Increment(ref _soLoi);
            return ketQua;
        }

        Interlocked.Increment(ref _soGoiThongSo);
        if (!string.IsNullOrWhiteSpace(ketQua.DeviceCode))
        {
            // Dữ liệu đã ghi xong vào CSDL: đẩy sự kiện ngay cho Dashboard Quản trị
            // (qua bộ nhớ) để màn hình làm mới tức thời, không chờ chu kỳ polling.
            _suKien.Phat(new ThongDiep
            {
                Loai = LoaiThongDiep.CapNhatDuLieu,
                ThanhCong = true,
                DeviceCode = ketQua.DeviceCode
            });

            long soLan = _soGoiTheoThietBi.AddOrUpdate(ketQua.DeviceCode, 1, (_, cu) => cu + 1);
            if (soLan == 1 || soLan % 60 == 0)
            {
                TelemetryData? thongSo = goiTin.ThongSo;
                _nhatKy.ThongTin(
                    $"[{ketQua.DeviceCode}] CPU {thongSo?.CpuPercent:0.#}% • RAM {thongSo?.RamPercent:0.#}% • " +
                    $"Ổ đĩa {thongSo?.DiskPercent:0.#}% • Uptime {thongSo?.UptimeSeconds / 3600:0.#}h " +
                    $"(gói thứ {soLan}).",
                    "Thu thập",
                    ketQua.DeviceCode);
            }
        }

        return ketQua;
    }

    private async Task XuLyPhienManHinhAsync(
        TcpClient client,
        string maKetNoi,
        CancellationToken huyBo)
    {
        string diaChiTuXa = DiaChiTuXa(client);
        using NetworkStream luong = client.GetStream();

        ThongDiep? batTay = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo).ConfigureAwait(false);
        if (batTay is null || !string.Equals(batTay.Loai, LoaiThongDiep.ManHinh, StringComparison.Ordinal))
        {
            _nhatKy.CanhBao($"Client {maKetNoi} gửi bắt tay màn hình không hợp lệ.", "Networking");
            return;
        }

        string? token = batTay.Token?.Trim();
        string? maThietBi = string.IsNullOrWhiteSpace(token)
            ? null
            : _kho.ThietBi.FindDeviceCodeByToken(token);

        if (maThietBi is null && !string.IsNullOrWhiteSpace(token))
        {
            PairingRequestRecord? phep = _kho.GiamSat.FindByToken(token);
            if (phep is not null && phep.State == PairingState.Approved)
            {
                maThietBi = phep.DeviceCode;
            }
        }

        if (string.IsNullOrWhiteSpace(maThietBi) || !_kho.ThietBi.IsAllowed(maThietBi))
        {
            await XuLyGoiTinTcp.GuiJsonAsync(
                luong,
                new ThongDiep
                {
                    Loai = LoaiThongDiep.PhanHoi,
                    ThanhCong = false,
                    ThongBao = "Token màn hình không hợp lệ hoặc thiết bị chưa được duyệt."
                },
                huyBo).ConfigureAwait(false);
            return;
        }

        bool h264 = batTay.CodecManHinh == H264AnnexB.Codec;
        if ((!string.IsNullOrEmpty(batTay.CodecManHinh) && !h264 && batTay.CodecManHinh != "jpeg")
            || (h264 && (batTay.ChieuRongKhung < 2 || batTay.ChieuRongKhung > 1920
                || batTay.ChieuCaoKhung < 2 || batTay.ChieuCaoKhung > 1080)))
        {
            await XuLyGoiTinTcp.GuiJsonAsync(luong, new ThongDiep
            {
                Loai = LoaiThongDiep.PhanHoi, ThanhCong = false,
                ThongBao = "Định dạng video không được hỗ trợ."
            }, huyBo).ConfigureAwait(false);
            return;
        }

        _nhatKy.ThongTin(
            $"Client {maKetNoi} bắt đầu stream màn hình cho {maThietBi} từ {diaChiTuXa}.",
            "Networking",
            maThietBi);

        // Ack bắt tay: Client đọc mẩu này trước khi gửi khung, để phân biệt
        // "Server chấp nhận" với "Server từ chối và sắp đóng socket".
        await XuLyGoiTinTcp.GuiJsonAsync(
            luong,
            new ThongDiep
            {
                Loai = LoaiThongDiep.PhanHoi,
                ThanhCong = true,
                DeviceCode = maThietBi,
                ThongBao = "Bắt đầu stream màn hình."
            },
            huyBo).ConfigureAwait(false);

        bool daTaoPhien = false;
        DateTime khungTruoc = DateTime.MinValue;
        TrungTamKhungManHinh.PhienPhat phienPhat = _trungTam.BatDau(maThietBi, batTay);
        // JPEG cũ chỉ lưu ảnh tham chiếu ở nền; đọc socket không chờ SQLite.
        var anhLuu = Channel.CreateBounded<(DateTime At, byte[] Jpeg)>(new BoundedChannelOptions(1)
        {
            FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true, SingleWriter = true
        });
        Task luuAnh = Task.Run(async () =>
        {
            await foreach (var anh in anhLuu.Reader.ReadAllAsync(huyBo).ConfigureAwait(false))
                _kho.GiamSat.InsertFrame(maThietBi, anh.At, anh.Jpeg);
        }, CancellationToken.None);

        // Bọc try/finally: Client bị tắt đột ngột (kill tiến trình, rút mạng) làm đọc
        // socket ném IOException thay vì trả null — vẫn phải đóng phiên chia sẻ còn treo.
        try
        {
            while (!huyBo.IsCancellationRequested)
            {
                byte[]? khung = await XuLyGoiTinTcp
                    .NhanKhungNhiPhanAsync(luong, XuLyGoiTinTcp.KichThuocToiDaAnh, huyBo)
                    .ConfigureAwait(false);

                if (khung is null)
                {
                    break;
                }

                if (h264 ? !H264AnnexB.CoNal(khung, 9)
                    : khung.Length < 4 || khung[0] != 0xFF || khung[1] != 0xD8)
                {
                    throw new InvalidDataException($"Khung màn hình từ {maKetNoi} sai định dạng.");
                }

                // Đẩy thẳng cho các phiên xem đang chờ (không qua CSDL) để xem mượt.
                phienPhat.Gui(khung);
                Interlocked.Increment(ref _soKhungAnh);

                DateTime now = DateTime.Now;
                if (!daTaoPhien)
                {
                    _kho.GiamSat.EnsureStreamingSession(
                        maThietBi,
                        batTay.NguoiDung ?? "—",
                        batTay.DoPhanGiai ?? "—");
                    daTaoPhien = true;
                    _suKien.Phat(new ThongDiep
                    {
                        Loai = LoaiThongDiep.CapNhatDuLieu,
                        ThanhCong = true,
                        DeviceCode = maThietBi
                    });
                }

                if (!h264 && now - khungTruoc >= TimeSpan.FromSeconds(2))
                {
                    khungTruoc = now;
                    anhLuu.Writer.TryWrite((now, khung));
                }
            }
        }
        finally
        {
            _nhatKy.ThongTin($"Client {maKetNoi} đã dừng stream màn hình.", "Networking", maThietBi);
            if (_trungTam.KetThuc(maThietBi, phienPhat)) KetThucPhienChiaSe(maThietBi);
            anhLuu.Writer.TryComplete();
            try { await luuAnh.ConfigureAwait(false); }
            catch (OperationCanceledException) { }
        }
    }

    /// <summary>
    /// Client ngắt stream màn hình (thoát ứng dụng, mất mạng): đóng các phiên "đang
    /// chia sẻ" còn treo của thiết bị rồi báo Quản trị làm mới ngay, để màn hình không
    /// tiếp tục hiển thị khung hình cũ của máy đã offline.
    /// </summary>
    private void KetThucPhienChiaSe(string maThietBi)
    {
        try
        {
            int soPhien = _kho.GiamSat.EndSharingSessions(new[] { maThietBi });
            if (soPhien == 0)
            {
                return;
            }

            _nhatKy.ThongTin(
                $"Đã kết thúc {soPhien} phiên chia sẻ màn hình của {maThietBi} do Client ngắt kết nối.",
                "Networking",
                maThietBi);
            _suKien.Phat(new ThongDiep
            {
                Loai = LoaiThongDiep.CapNhatDuLieu,
                ThanhCong = true,
                DeviceCode = maThietBi
            });
        }
        catch (Exception loi)
        {
            _nhatKy.Loi(
                $"Không kết thúc được phiên chia sẻ màn hình của {maThietBi}.",
                loi,
                "Networking");
        }
    }

    /// <summary>
    /// Phiên xem màn hình của Quản trị (cổng xem): bắt tay JSON loại "xem-man-hinh"
    /// chứa mã thiết bị, rồi đẩy liên tục các access unit H.264/khung JPEG từ
    /// <see cref="TrungTamKhungManHinh"/> — đi thẳng qua bộ nhớ, không qua CSDL.
    /// Mỗi kết nối xử lý riêng; lỗi người xem không ảnh hưởng Client hay phiên khác.
    /// </summary>
    private async Task XuLyPhienXemManHinhAsync(
        TcpClient client,
        string maKetNoi,
        CancellationToken huyBo)
    {
        string diaChiTuXa = DiaChiTuXa(client);
        using NetworkStream luong = client.GetStream();

        ThongDiep? batTay = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo).ConfigureAwait(false);
        if (batTay is null)
        {
            return;
        }

        // Phiên "theo dõi dữ liệu" của Quản trị: Server đẩy sự kiện ngay khi ghi xong
        // telemetry để Dashboard làm mới tức thời (không chờ chu kỳ polling).
        if (string.Equals(batTay.Loai, LoaiThongDiep.TheoDoiDuLieu, StringComparison.Ordinal))
        {
            await TheoDoiDuLieuTrucTiepAsync(luong, diaChiTuXa, huyBo).ConfigureAwait(false);
            return;
        }

        string? maThietBi = batTay.DeviceCode?.Trim();
        TrungTamKhungManHinh.PhienPhat? phienPhat = string.IsNullOrWhiteSpace(maThietBi)
            ? null : _trungTam.Tim(maThietBi);
        bool tonTai = phienPhat is not null
            && _kho.ThietBi.GetDevices().Any(t => t.Code == maThietBi && t.State != DeviceState.Offline);

        await XuLyGoiTinTcp.GuiJsonAsync(
            luong,
            new ThongDiep
            {
                Loai = LoaiThongDiep.PhanHoi,
                ThanhCong = tonTai,
                ThongBao = tonTai ? "Bắt đầu xem màn hình." : "Thiết bị chưa có luồng màn hình trực tiếp.",
                CodecManHinh = phienPhat?.DinhDang.CodecManHinh ?? "jpeg",
                ChieuRongKhung = phienPhat?.DinhDang.ChieuRongKhung ?? 0,
                ChieuCaoKhung = phienPhat?.DinhDang.ChieuCaoKhung ?? 0,
                KhungHinhGiay = phienPhat?.DinhDang.KhungHinhGiay ?? 0
            },
            huyBo).ConfigureAwait(false);

        if (!tonTai || maThietBi is null || phienPhat is null)
        {
            _nhatKy.CanhBao(
                $"Phiên xem {maKetNoi} từ {diaChiTuXa} yêu cầu thiết bị không tồn tại.",
                "Networking");
            return;
        }

        _nhatKy.ThongTin(
            $"Quản trị {diaChiTuXa} bắt đầu xem màn hình {maThietBi}.",
            "Networking",
            maThietBi);

        TrungTamKhungManHinh.DangKyXem nghe = phienPhat.DangKy();
        try
        {
            await foreach (byte[] khung in nghe.Kenh.Reader.ReadAllAsync(huyBo).ConfigureAwait(false))
            {
                using var hanGui = CancellationTokenSource.CreateLinkedTokenSource(huyBo);
                hanGui.CancelAfter(TimeSpan.FromSeconds(2));
                await XuLyGoiTinTcp.GuiKhungNhiPhanAsync(luong, khung, hanGui.Token).ConfigureAwait(false);
            }
        }
        catch (IOException)
        {
            // Người xem đóng kết nối giữa chừng — không phải lỗi.
        }
        catch (SocketException)
        {
            // Mất kết nối người xem — không phải lỗi.
        }
        catch (ObjectDisposedException)
        {
            // Socket đã bị đóng bởi thao tác hủy — không phải lỗi.
        }
        catch (OperationCanceledException)
        {
            // Quá 2 giây không gửi xong (người xem không đọc) hoặc phiên bị hủy:
            // đóng phiên xem này; người xem tự kết nối lại, Server không bị ảnh hưởng.
        }
        finally
        {
            phienPhat.HuyDangKy(nghe);
            _nhatKy.ThongTin(
                $"Quản trị {diaChiTuXa} đã dừng xem màn hình {maThietBi}.",
                "Networking",
                maThietBi);
        }
    }

    /// <summary>
    /// Phiên theo dõi dữ liệu trực tiếp: sau khi bắt tay, Server đẩy một sự kiện JSON
    /// gọn mỗi khi có telemetry mới được ghi xong. Toàn bộ đi qua bộ nhớ nên độ trễ
    /// gần như bằng 0 (chỉ là một vòng ghi socket).
    /// </summary>
    private async Task TheoDoiDuLieuTrucTiepAsync(
        NetworkStream luong,
        string diaChiTuXa,
        CancellationToken huyBo)
    {
        await XuLyGoiTinTcp.GuiJsonAsync(
            luong,
            new ThongDiep
            {
                Loai = LoaiThongDiep.PhanHoi,
                ThanhCong = true,
                ThongBao = "Đã đăng ký theo dõi dữ liệu trực tiếp."
            },
            huyBo).ConfigureAwait(false);

        _nhatKy.ThongTin(
            $"Quản trị {diaChiTuXa} bắt đầu theo dõi dữ liệu trực tiếp.",
            "Networking");

        Channel<ThongDiep> kenh = _suKien.DangKy(out Guid maDangKy);
        try
        {
            await foreach (ThongDiep suKien in kenh.Reader.ReadAllAsync(huyBo).ConfigureAwait(false))
            {
                await XuLyGoiTinTcp.GuiJsonAsync(luong, suKien, huyBo).ConfigureAwait(false);
            }
        }
        catch (IOException)
        {
            // Quản trị đóng kết nối giữa chừng — không phải lỗi.
        }
        catch (SocketException)
        {
            // Mất kết nối Quản trị — không phải lỗi.
        }
        catch (ObjectDisposedException)
        {
            // Socket đã bị đóng bởi thao tác hủy — không phải lỗi.
        }
        finally
        {
            _suKien.HuyDangKy(maDangKy);
            _nhatKy.ThongTin(
                $"Quản trị {diaChiTuXa} đã dừng theo dõi dữ liệu trực tiếp.",
                "Networking");
        }
    }

    private async Task VongLapNhipTimAsync(CancellationToken huyBo)
    {
        int lan = 0;
        while (!huyBo.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(NhipNhipTim, huyBo).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            lan++;
            SystemConfiguration cauHinh = _kho.CauHinh.Get();
            _luuTru.GhiNhipTim(_tuyChon.DataPort, _tuyChon.ScreenPort, PhienBan);

            if (lan % 3 == 0)
            {
                _luuTru.GhiAnhTrangThai();
                InTrangThai();
            }

            // Kiểm tra mỗi nhịp; ngưỡng Offline vẫn lấy từ cấu hình hệ thống.
            IReadOnlyList<string> matKetNoi = _luuTru.XacDinhOffline(cauHinh);
            foreach (string ma in matKetNoi)
            {
                _nhatKy.CanhBao($"Thiết bị {ma} chuyển sang Offline do hết heartbeat.", "Thu thập", ma);
                // Báo Quản trị làm mới ngay khi thiết bị vừa mất kết nối.
                _suKien.Phat(new ThongDiep
                {
                    Loai = LoaiThongDiep.CapNhatDuLieu,
                    ThanhCong = true,
                    DeviceCode = ma
                });
            }

            if (lan % 360 == 0)
            {
                _luuTru.DonDep(cauHinh);
            }
        }
    }

    private void InTrangThai()
    {
        IDashboardDataProvider bangDieuKhien = _nhaCungCap.Dashboard();
        DashboardStatistics thongKe = bangDieuKhien.GetStatistics();
        int choDuyet = ((IPairingRepository)_kho.GiamSat).GetAll().Count(t => t.State == PairingState.Pending);

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine(
            $"{DateTime.Now:HH:mm:ss} | THẢO MÁY: {thongKe.TotalDevices} • Online {thongKe.Online} • " +
            $"Offline {thongKe.Offline} • Cảnh báo {thongKe.Warning} | Chờ duyệt {choDuyet} | " +
            $"Cảnh báo chưa xử lý {thongKe.UnresolvedAlerts} | Kết nối {_ketNoi.Count} | " +
            $"Gói telemetry {_soGoiThongSo} | Khung ảnh {_soKhungAnh} | Lỗi {_soLoi}");
        Console.ResetColor();
    }

    private static string DiaChiTuXa(TcpClient client)
    {
        try
        {
            return client.Client.RemoteEndPoint?.ToString() ?? "—";
        }
        catch (ObjectDisposedException)
        {
            return "—";
        }
    }
}
