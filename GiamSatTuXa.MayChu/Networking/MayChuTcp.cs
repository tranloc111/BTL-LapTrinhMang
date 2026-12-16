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

    private static readonly TimeSpan NhipKiemTraCauHinh = TimeSpan.FromSeconds(1);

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
        _nhaCungCap = new NhaCungCapDuLieu(kho);
    }

    public async Task ChayAsync(CancellationToken huyBo = default)
    {
        using var nguonLienKet = CancellationTokenSource.CreateLinkedTokenSource(huyBo);
        try
        {
            _nhatKy.ThongTin($"GiamSatTuXa.MayChu v{PhienBan} đã khởi động. DB={_kho.Database.DuongDan}.");
            await VongLapNhipTimAsync(nguonLienKet.Token).ConfigureAwait(false);
        }
        finally
        {
            nguonLienKet.Cancel();
            await DungNhanAsync().ConfigureAwait(false);
            foreach (var cong in _cacCong) cong.Stop();
            _cacCong.Clear();
            Task[] conLai;
            lock (_khoaTacVu) conLai = _tacVuKetNoi.ToArray();
            await Task.WhenAll(conLai).ConfigureAwait(false);
            _nhatKy.ThongTin("Máy chủ đã dừng lắng nghe.");
        }
    }

    private readonly List<TcpListener> _cacCong = new();
    private readonly List<Task> _tacVuNhan = new();
    private CancellationTokenSource? _huyNhan;
    private sealed record DiaChiNghe(string Ip, int DuLieu, int ManHinh);

    private async Task DungNhanAsync()
    {
        if (_huyNhan is null) return;
        _huyNhan.Cancel();
        await Task.WhenAll(_tacVuNhan).ConfigureAwait(false);
        _tacVuNhan.Clear();
        _huyNhan.Dispose();
        _huyNhan = null;
    }

    private async Task DoiDiaChiAsync(DiaChiNghe moi, CancellationToken huyBo)
    {
        string? loi = DiaChiMayChu.KiemTra(moi.Ip, moi.DuLieu, moi.ManHinh, _tuyChon.ViewPort);
        if (loi is not null) throw new ArgumentException(loi);
        var ip = IPAddress.Parse(moi.Ip);
        int[] cong = { moi.DuLieu, moi.ManHinh, _tuyChon.ViewPort };

        // Chỉ thay các cổng đã đổi. Nếu không mở được cả bộ, giữ nguyên các listener cũ.
        var tiepTheo = new List<TcpListener>();
        try
        {
            foreach (int so in cong)
            {
                var dich = new IPEndPoint(ip, so);
                var cu = _cacCong.FirstOrDefault(c => c.LocalEndpoint.Equals(dich));
                var nghe = cu ?? new TcpListener(dich);
                tiepTheo.Add(nghe);
                if (cu is null) nghe.Start(so == moi.DuLieu ? 128 : 32);
            }

            // Chỉ dọn phiên cũ sau lần mở đủ ba cổng đầu tiên, trước khi nhận Client.
            // Server khởi động trùng hoặc đổi IP không được đóng phiên đang chạy.
            if (_cacCong.Count == 0) _kho.GiamSat.EndAllSharingSessions();
        }
        catch
        {
            foreach (var nghe in tiepTheo.Except(_cacCong)) nghe.Stop();
            throw;
        }

        // Cổng dùng lại có thể đổi vai trò. Chỉ hủy các lệnh Accept, giữ các phiên đã nhận.
        await DungNhanAsync().ConfigureAwait(false);
        foreach (var cu in _cacCong.Except(tiepTheo)) cu.Stop();
        _cacCong.Clear();
        _cacCong.AddRange(tiepTheo);
        _huyNhan = CancellationTokenSource.CreateLinkedTokenSource(huyBo);
        var huyNhan = _huyNhan.Token;
        _tacVuNhan.Add(VongLapNhanAsync(tiepTheo[0], "dữ liệu", XuLyPhienDuLieuAsync, huyNhan, huyBo));
        _tacVuNhan.Add(VongLapNhanAsync(tiepTheo[1], "màn hình", XuLyPhienManHinhAsync, huyNhan, huyBo));
        _tacVuNhan.Add(VongLapNhanAsync(tiepTheo[2], "xem màn hình", XuLyPhienXemManHinhAsync, huyNhan, huyBo));
        _nhatKy.ThongTin($"Lắng nghe tại {ip} (data {moi.DuLieu}, screen {moi.ManHinh}, view {_tuyChon.ViewPort}).");
    }

    private async Task VongLapNhanAsync(
        TcpListener langNghe,
        string tenCong,
        Func<TcpClient, string, CancellationToken, Task> xuLy,
        CancellationToken huyNhan,
        CancellationToken huyBo)
    {
        while (!huyNhan.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await langNghe.AcceptTcpClientAsync(huyNhan).ConfigureAwait(false);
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
                await Task.Delay(500).ConfigureAwait(false);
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
                    && !_thietBiTheoKetNoi.ContainsValue(maThietBi))
                {
                    DongKenhHinh(maThietBi);
                    if (_luuTru.GhiNgatKetNoi(maThietBi))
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
        TrungTamKhungManHinh.PhienPhat phienPhat;
        lock (_khoaKetNoiDuLieu)
        {
            phienPhat = _trungTam.BatDau(maThietBi, batTay);
        }
        using var huyPhat = CancellationTokenSource.CreateLinkedTokenSource(huyBo, phienPhat.KetThuc);
        // JPEG cũ chỉ lưu ảnh tham chiếu ở nền; đọc socket không chờ SQLite.
        var anhLuu = Channel.CreateBounded<(DateTime At, byte[] Jpeg)>(new BoundedChannelOptions(1)
        {
            FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true, SingleWriter = true
        });
        Task luuAnh = Task.Run(async () =>
        {
            await foreach (var anh in anhLuu.Reader.ReadAllAsync(huyBo).ConfigureAwait(false))
            {
                try
                {
                    _kho.GiamSat.InsertFrame(maThietBi, anh.At, anh.Jpeg);
                }
                catch (Exception loi)
                {
                    // Một khung lỗi ghi (SQLite bận/đầy đĩa) không được giết task lưu:
                    // bỏ qua khung đó, ghi nhật ký rồi tiếp tục với khung kế tiếp.
                    _nhatKy.Loi(
                        $"Không lưu được ảnh tham chiếu của thiết bị {maThietBi}, bỏ qua khung này.",
                        loi,
                        "Networking",
                        maThietBi);
                }
            }
        }, CancellationToken.None);

        // Bọc try/finally: Client bị tắt đột ngột (kill tiến trình, rút mạng) làm đọc
        // socket ném IOException thay vì trả null — vẫn phải đóng phiên chia sẻ còn treo.
        try
        {
            while (!huyBo.IsCancellationRequested)
            {
                byte[]? khung = await XuLyGoiTinTcp
                    .NhanKhungNhiPhanAsync(luong, XuLyGoiTinTcp.KichThuocToiDaAnh, huyPhat.Token)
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

                if (!daTaoPhien)
                {
                    lock (_khoaKetNoiDuLieu)
                    {
                        if (!ReferenceEquals(_trungTam.Tim(maThietBi), phienPhat)) break;
                        _kho.GiamSat.EnsureStreamingSession(
                            maThietBi,
                            batTay.NguoiDung ?? "—",
                            batTay.DoPhanGiai ?? "—");
                    }
                    daTaoPhien = true;
                    _suKien.Phat(new ThongDiep
                    {
                        Loai = LoaiThongDiep.CapNhatDuLieu,
                        ThanhCong = true,
                        DeviceCode = maThietBi
                    });
                }

                phienPhat.Gui(khung);
                Interlocked.Increment(ref _soKhungAnh);
                // Mốc của cả ảnh JPEG đầu tiên phải thuộc phiên vừa mở.
                DateTime now = DateTime.Now;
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
            lock (_khoaKetNoiDuLieu)
            {
                if (_trungTam.KetThuc(maThietBi, phienPhat)) KetThucPhienChiaSe(maThietBi);
            }
            anhLuu.Writer.TryComplete();
            try { await luuAnh.ConfigureAwait(false); }
            catch (OperationCanceledException) { }
            catch (Exception loi)
            {
                _nhatKy.Loi($"Lỗi ở luồng lưu ảnh tham chiếu của thiết bị {maThietBi}.", loi, "Networking", maThietBi);
            }
        }
    }

    // Gọi trong khóa kết nối để gói dữ liệu của lần nối lại không bị lẫn với phiên cũ.
    private void DongKenhHinh(string maThietBi)
    {
        if (_trungTam.Tim(maThietBi) is { } phien) _trungTam.KetThuc(maThietBi, phien);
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

        string? phien = _kho.PhienXem.DungVe(batTay);
        if (phien is null)
        {
            await XuLyGoiTinTcp.GuiJsonAsync(luong, new ThongDiep
            {
                Loai = LoaiThongDiep.PhanHoi,
                ThanhCong = false,
                ThongBao = "Cần đăng nhập bằng tài khoản quản trị còn hiệu lực."
            }, huyBo).ConfigureAwait(false);
            return;
        }

        using var nguon = CancellationTokenSource.CreateLinkedTokenSource(huyBo);
        Task kiemTra = TheoDoiQuyenXemAsync(phien, nguon);
        try
        {
            await PhatDuLieuXemAsync(luong, batTay, maKetNoi, diaChiTuXa, nguon.Token).ConfigureAwait(false);
        }
        finally
        {
            nguon.Cancel();
            await kiemTra.ConfigureAwait(false);
        }
    }

    private async Task TheoDoiQuyenXemAsync(string phien, CancellationTokenSource nguon)
    {
        try
        {
            using var nhip = new PeriodicTimer(TimeSpan.FromSeconds(1));
            while (await nhip.WaitForNextTickAsync(nguon.Token).ConfigureAwait(false))
            {
                if (!_kho.PhienXem.ConQuyen(phien)) break;
            }
        }
        catch (OperationCanceledException) when (nguon.IsCancellationRequested) { }
        finally
        {
            nguon.Cancel();
        }
    }

    private async Task PhatDuLieuXemAsync(NetworkStream luong, ThongDiep batTay,
        string maKetNoi, string diaChiTuXa, CancellationToken huyBo)
    {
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
        DiaChiNghe? dangNghe = null;
        DiaChiNghe? daBaoLoi = null;
        for (int giay = 0; !huyBo.IsCancellationRequested; giay++)
        {
            if (giay > 0)
            {
                await Task.Delay(NhipKiemTraCauHinh, huyBo).ConfigureAwait(false);
            }

            SystemConfiguration cauHinh = _kho.CauHinh.Get(_tuyChon);
            var moi = new DiaChiNghe(cauHinh.ServerAddress, cauHinh.DataPort, cauHinh.ScreenPort);
            bool doi = moi != dangNghe;
            if (doi)
            {
                try
                {
                    await DoiDiaChiAsync(moi, huyBo).ConfigureAwait(false);
                    dangNghe = moi;
                }
                catch (Exception loi) when (loi is ArgumentException or SocketException)
                {
                    if (moi != daBaoLoi)
                    {
                        string trangThai = dangNghe is null ? "Chưa mở cổng" : $"Vẫn nghe tại {dangNghe.Ip}:{dangNghe.DuLieu}";
                        _nhatKy.Loi($"Không thể nghe tại {moi.Ip} ({moi.DuLieu}/{moi.ManHinh}/{_tuyChon.ViewPort}). {trangThai}, sẽ thử lại.", loi);
                    }
                    daBaoLoi = moi;
                }
            }

            if (dangNghe == moi) daBaoLoi = null;
            if (dangNghe is null) continue;
            if ((doi && dangNghe == moi) || giay % 10 == 0)
                _luuTru.GhiNhipTim(dangNghe.Ip, dangNghe.DuLieu, dangNghe.ManHinh, PhienBan);

            if (giay == 0) InTrangThai();
            if (giay == 0 || giay % 10 != 0) continue;
            if (giay % 30 == 0)
            {
                _luuTru.GhiAnhTrangThai();
                InTrangThai();
            }

            // Kiểm tra mỗi nhịp; ngưỡng Offline vẫn lấy từ cấu hình hệ thống.
            IReadOnlyList<string> matKetNoi;
            lock (_khoaKetNoiDuLieu)
            {
                matKetNoi = _luuTru.XacDinhOffline(cauHinh);
                foreach (string ma in matKetNoi) DongKenhHinh(ma);
            }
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

            if (giay % 3600 == 0)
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
