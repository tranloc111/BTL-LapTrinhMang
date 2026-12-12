using System.Collections.Concurrent;
using System.Threading.Channels;
using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayChu.Networking;

/// <summary>
/// Trung tâm sự kiện dữ liệu trực tiếp: Server phát một sự kiện gọn ngay sau khi ghi
/// xong telemetry; các phiên "theo dõi dữ liệu" của Quản trị (cổng xem 9102) nhận được
/// qua bộ nhớ nên Dashboard cập nhật gần như tức thời thay vì chờ chu kỳ polling.
/// Mỗi phiên có hàng đợi giới hạn, phiên chậm bị bỏ sự kiện cũ (DropOldest).
/// </summary>
public sealed class TrungTamSuKienDuLieu
{
    private readonly ConcurrentDictionary<Guid, Channel<ThongDiep>> _nghe = new();

    /// <summary>Đăng ký một phiên theo dõi; trả về kênh đọc sự kiện và mã để huỷ.</summary>
    public Channel<ThongDiep> DangKy(out Guid maDangKy)
    {
        maDangKy = Guid.NewGuid();
        var kenh = Channel.CreateBounded<ThongDiep>(new BoundedChannelOptions(256)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true
        });

        _nghe[maDangKy] = kenh;
        return kenh;
    }

    public void HuyDangKy(Guid maDangKy)
    {
        if (_nghe.TryRemove(maDangKy, out Channel<ThongDiep>? kenh))
        {
            kenh.Writer.TryComplete();
        }
    }

    /// <summary>Phát sự kiện cho mọi phiên đang theo dõi (không chặn luồng ghi telemetry).</summary>
    public void Phat(ThongDiep suKien)
    {
        foreach (Channel<ThongDiep> kenh in _nghe.Values)
        {
            kenh.Writer.TryWrite(suKien);
        }
    }
}
