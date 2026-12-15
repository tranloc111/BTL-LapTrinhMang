using System.Net.Sockets;
using GiamSatTuXa.DungChung.GiaoThuc;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.QuanTri.Services;

/// <summary>
/// Cầu nối dữ liệu trực tiếp giữa Server và Quản trị: mở một kết nối tới cổng xem và
/// giữ suốt phiên làm việc. Mỗi khi Server ghi xong telemetry, Quản trị nhận sự kiện
/// ngay qua bộ nhớ nên màn hình làm mới tức thời, không phải chờ chu kỳ polling.
/// Sự kiện được gộp theo nhịp tối thiểu để UI không bị làm mới quá dày khi nhiều
/// Client cùng gửi; mất kết nối thì tự thử lại ở nền, lỗi không làm sập UI.
/// </summary>
public sealed class DichVuCapNhatTrucTiep
{
    private static readonly TimeSpan NhipToiThieu = TimeSpan.FromMilliseconds(250);

    private readonly object _khoa = new();
    private readonly object _khoaNhip = new();
    private CancellationTokenSource? _nguonHuy;
    private Task? _vongChay;
    private DateTime _lanPhat = DateTime.MinValue;

    public static DichVuCapNhatTrucTiep HienTai { get; } = new();

    /// <summary>Phát trên luồng nền (đã gộp nhịp) mỗi khi có dữ liệu mới từ Server.</summary>
    public event EventHandler? CoDuLieuMoi;

    public bool DangKetNoi { get; private set; }

    /// <summary>Bắt đầu (hoặc khởi động lại sau đăng xuất) vòng theo dõi nền.</summary>
    public void BatDau()
    {
        lock (_khoa)
        {
            if (_vongChay is { IsCompleted: false })
            {
                return;
            }

            _nguonHuy?.Dispose();
            _nguonHuy = new CancellationTokenSource();
            CancellationToken huyBo = _nguonHuy.Token;
            _vongChay = Task.Run(() => ChayAsync(huyBo));
        }
    }

    /// <summary>Dừng vòng theo dõi (khi đóng cửa sổ Quản trị).</summary>
    public void Dung()
    {
        CancellationTokenSource? nguon;
        Task? chay;
        lock (_khoa)
        {
            nguon = _nguonHuy;
            chay = _vongChay;
            _nguonHuy = null;
            _vongChay = null;
        }

        nguon?.Cancel();

        try
        {
            chay?.Wait(TimeSpan.FromSeconds(2));
        }
        catch (AggregateException)
        {
            // Vòng chạy đã kết thúc do hủy — không phải lỗi.
        }

        nguon?.Dispose();
    }

    private async Task ChayAsync(CancellationToken huyBo)
    {
        int lanThatBai = 0;
        while (!huyBo.IsCancellationRequested)
        {
            try
            {
                UngDungOptions tuyChon = CauHinhUngDung.Doc();
                using var client = new TcpClient { NoDelay = true };
                await client.ConnectAsync(KhoDichVuDungChung.Dashboard.GetServerInfo().Address, tuyChon.ViewPort, huyBo)
                    .ConfigureAwait(false);
                using NetworkStream luong = client.GetStream();

                await XuLyGoiTinTcp.GuiJsonAsync(
                        luong,
                        KhoDichVuDungChung.TaoBatTayXem(LoaiThongDiep.TheoDoiDuLieu),
                        huyBo)
                    .ConfigureAwait(false);

                ThongDiep? phanHoi = await XuLyGoiTinTcp
                    .NhanJsonAsync<ThongDiep>(luong, huyBo)
                    .ConfigureAwait(false);
                if (phanHoi is null || !phanHoi.ThanhCong)
                {
                    throw new InvalidOperationException(
                        phanHoi?.ThongBao is { Length: > 0 } bao
                            ? bao
                            : "Server không phản hồi bắt tay theo dõi dữ liệu.");
                }

                lanThatBai = 0;
                DangKetNoi = true;

                while (!huyBo.IsCancellationRequested)
                {
                    ThongDiep? suKien = await XuLyGoiTinTcp
                        .NhanJsonAsync<ThongDiep>(luong, huyBo)
                        .ConfigureAwait(false);
                    if (suKien is null)
                    {
                        break;
                    }

                    if (string.Equals(suKien.Loai, LoaiThongDiep.CapNhatDuLieu, StringComparison.Ordinal))
                    {
                        PhatNeuDuNhip();
                    }
                }
            }
            catch (OperationCanceledException) when (huyBo.IsCancellationRequested)
            {
                break;
            }
            catch (Exception)
            {
                // Server chưa chạy / vừa khởi động lại: thử lại ở nền với backoff ngắn.
                lanThatBai++;
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(Math.Min(5, lanThatBai)), huyBo)
                        .ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }
            }
            finally
            {
                DangKetNoi = false;
            }
        }
    }

    private void PhatNeuDuNhip()
    {
        lock (_khoaNhip)
        {
            DateTime bayGio = DateTime.UtcNow;
            if (bayGio - _lanPhat < NhipToiThieu)
            {
                return;
            }

            _lanPhat = bayGio;
        }

        CoDuLieuMoi?.Invoke(this, EventArgs.Empty);
    }
}
