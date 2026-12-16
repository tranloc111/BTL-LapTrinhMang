using System.Net.Sockets;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.MoHinh;
using GiamSatTuXa.MayKhach.Config;
using GiamSatTuXa.MayKhach.Pairing;

namespace GiamSatTuXa.MayKhach.Networking;

/// <summary>
/// Kết nối cổng dữ liệu của Server: [4 byte độ dài big-endian][JSON ThongDiep].
/// Tự kết nối lại theo lũy thừa khi mất kết nối; bắn sự kiện trạng thái cho Form.
/// </summary>
public sealed class ClientTcp
{
    private readonly CauHinhClient _cauHinh;
    private readonly DichVuGhepNoiClient _ghepNoi;
    private readonly Func<TelemetryData> _layDuLieu;
    private readonly SemaphoreSlim _tinHieuGuiNgay = new(0, 1);
    private ThongTinDangKy? _dangKy;

    public ClientTcp(
        CauHinhClient cauHinh,
        DichVuGhepNoiClient ghepNoi,
        Func<TelemetryData> layDuLieu)
    {
        _cauHinh = cauHinh;
        _ghepNoi = ghepNoi;
        _layDuLieu = layDuLieu;
    }

    public event EventHandler<TrangThaiEventArgs>? TrangThaiThayDoi;

    /// <summary>Phản hồi từ Server, dùng để cập nhật ngưỡng cảnh báo cục bộ và quyền ghi keylog.</summary>
    public event Action<ThongDiep>? XuLyPhanHoi;

    /// <summary>Đánh thức vòng gửi để đẩy telemetry ngay (ví dụ vừa có đoạn gõ mới).</summary>
    public void GuiNgay()
    {
        try
        {
            _tinHieuGuiNgay.Release();
        }
        catch (SemaphoreFullException)
        {
            // Đã có tín hiệu chờ sẵn — lần gửi tới sẽ lấy dữ liệu mới nhất.
        }
    }

    public async Task ChayAsync(CancellationToken huyBo)
    {
        int lanThatBai = 0;
        while (!huyBo.IsCancellationRequested)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(_cauHinh.IpAddress, _cauHinh.DataPort, huyBo).ConfigureAwait(false);
                using NetworkStream luong = client.GetStream();
                lanThatBai = 0;
                bool daXacNhan = false;

                while (!huyBo.IsCancellationRequested)
                {
                    ThongDiep phanHoi;
                    if (_cauHinh.DaDuyet)
                    {
                        TelemetryData duLieu = _layDuLieu();
                        duLieu.DeviceCode = _cauHinh.DeviceCode;
                        duLieu.MachineCode = _cauHinh.MachineCode;

                        var goi = new ThongDiep
                        {
                            Loai = LoaiThongDiep.ThongSo,
                            Token = _cauHinh.PairingToken,
                            DeviceCode = _cauHinh.DeviceCode,
                            ThongSo = duLieu
                        };

                        await XuLyGoiTinTcp.GuiJsonAsync(luong, goi, huyBo).ConfigureAwait(false);
                        phanHoi = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo).ConfigureAwait(false)
                            ?? new ThongDiep { ThanhCong = false, ThongBao = "Server không phản hồi." };

                        XuLyPhanHoi?.Invoke(phanHoi);
                        if (phanHoi.ThanhCong && phanHoi.Loai == LoaiThongDiep.PhanHoi &&
                            phanHoi.DeviceCode == _cauHinh.DeviceCode)
                        {
                            if (!daXacNhan)
                            {
                                daXacNhan = true;
                                BaoTrangThai(LoaiTrangThai.DaKetNoi,
                                    $"Bạn có thể chia sẻ màn hình chính với máy chủ {_cauHinh.IpAddress}.");
                            }
                        }
                        else
                        {
                            daXacNhan = false;
                            if (phanHoi.TrangThai == "revoked") _ghepNoi.DatLai(_cauHinh);
                            BaoTrangThai(LoaiTrangThai.KetNoiThatBai, phanHoi.TrangThai == "revoked"
                                ? "Quyền giám sát đã bị thu hồi." : phanHoi.ThongBao);
                        }

                        await ChoGuiAsync(huyBo).ConfigureAwait(false);
                    }
                    else
                    {
                        _dangKy ??= _ghepNoi.TaoThongTinMay(
                            (client.Client.RemoteEndPoint as System.Net.IPEndPoint)?.Address.ToString()
                            ?? _cauHinh.IpAddress);

                        var yeuCau = new ThongDiep
                        {
                            Loai = LoaiThongDiep.GhepNoi,
                            MaYeuCau = string.IsNullOrWhiteSpace(_cauHinh.MaYeuCau) ? null : _cauHinh.MaYeuCau,
                            DangKy = _dangKy
                        };

                        await XuLyGoiTinTcp.GuiJsonAsync(luong, yeuCau, huyBo).ConfigureAwait(false);
                        phanHoi = await XuLyGoiTinTcp.NhanJsonAsync<ThongDiep>(luong, huyBo).ConfigureAwait(false)
                            ?? new ThongDiep { ThanhCong = false, ThongBao = "Server không phản hồi." };

                        XuLyPhanHoi?.Invoke(phanHoi);
                        bool daDuyet = _ghepNoi.ApDungPhanHoi(phanHoi, _cauHinh);

                        if (daDuyet)
                        {
                            BaoTrangThai(LoaiTrangThai.DangKetNoi, "Đã ghép nối, đang xác nhận kết nối dữ liệu...");
                        }
                        else if (phanHoi.TrangThai == "rejected")
                        {
                            BaoTrangThai(LoaiTrangThai.KetNoiThatBai, "Yêu cầu ghép nối bị từ chối, đang gửi lại.");
                        }
                        else if (phanHoi.TrangThai == "revoked")
                        {
                            BaoTrangThai(LoaiTrangThai.KetNoiThatBai, "Quyền ghép nối đã bị thu hồi, đang gửi lại.");
                        }
                        else
                        {
                            BaoTrangThai(
                                LoaiTrangThai.DangChoDuyet,
                                phanHoi.ThongBao.Length > 0
                                    ? phanHoi.ThongBao
                                    : "Đang chờ quản trị viên phê duyệt...");
                        }

                        await Delay(3, huyBo).ConfigureAwait(false);
                    }
                }
            }
            catch (OperationCanceledException) when (huyBo.IsCancellationRequested)
            {
                break;
            }
            catch (SocketException loi)
            {
                lanThatBai++;
                BaoTrangThai(
                    LoaiTrangThai.KetNoiThatBai,
                    $"Kết nối thất bại ({loi.Message}). Đang thử lại sau {DoTre(lanThatBai)} giây.");
                await Delay(DoTre(lanThatBai), huyBo).ConfigureAwait(false);
            }
            catch (Exception loi)
            {
                lanThatBai++;
                BaoTrangThai(
                    LoaiTrangThai.KetNoiThatBai,
                    $"{loi.GetType().Name}: {loi.Message}. Đang thử lại sau {DoTre(lanThatBai)} giây.");
                await Delay(DoTre(lanThatBai), huyBo).ConfigureAwait(false);
            }
        }
    }

    private static int DoTre(int lanThatBai) => Math.Min(30, 2 * Math.Max(1, lanThatBai));

    /// <summary>Chờ đủ nhịp gửi hoặc bị đánh thức sớm khi có dữ liệu cần đẩy ngay.</summary>
    private async Task ChoGuiAsync(CancellationToken huyBo)
    {
        TimeSpan nhip = TimeSpan.FromSeconds(Math.Max(1, _cauHinh.ChuKyGuiGiay));
        try
        {
            await _tinHieuGuiNgay.WaitAsync(nhip, huyBo).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private static async Task Delay(int giay, CancellationToken huyBo)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(giay), huyBo).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void BaoTrangThai(LoaiTrangThai loai, string thongBao) =>
        TrangThaiThayDoi?.Invoke(this, new TrangThaiEventArgs(loai, thongBao));
}
