namespace GiamSatTuXa.DungChung.MoHinh;

/// <summary>
/// Đại diện cho hàm áp dụng một thay đổi lên bản ghi telemetry dùng chung.
/// Collector gọi capNhat(data =&gt; { ... }); luồng gửi khoá bản ghi trong lúc áp dụng.
/// </summary>
public delegate void CapNhatTelemetry(Action<TelemetryData> capNhat);

/// <summary>
/// Interface chung cho mọi bộ thu thập của Client Agent. Mỗi collector có chu kỳ riêng,
/// chạy độc lập; lỗi của collector này không làm dừng collector khác.
/// </summary>
public interface ITelemetryCollector
{
    string Ten { get; }

    TimeSpan ChuKy { get; }

    /// <summary>
    /// Collector ghi kết quả qua callback để luồng gửi có thể khoá bản ghi chung trong thời gian ngắn.
    /// </summary>
    Task CollectAsync(CapNhatTelemetry capNhat, CancellationToken huyBo = default);
}
