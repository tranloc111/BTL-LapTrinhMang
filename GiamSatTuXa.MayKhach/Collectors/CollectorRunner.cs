using GiamSatTuXa.DungChung.MoHinh;

namespace GiamSatTuXa.MayKhach.Collectors;

/// <summary>
/// Khởi động mỗi Collector bằng một PeriodicTimer riêng. Mỗi vòng và mỗi collector đều có
/// try/catch riêng: lỗi ở một nguồn không làm dừng các nguồn khác hay toàn Agent.
/// </summary>
public sealed class CollectorRunner
{
    private readonly IReadOnlyList<ITelemetryCollector> _collectors;
    private readonly TelemetryAggregator _kho;
    private CancellationTokenSource? _huyBo;
    private Task[] _cacTacVu = Array.Empty<Task>();

    public CollectorRunner(IReadOnlyList<ITelemetryCollector> collectors, TelemetryAggregator kho)
    {
        _collectors = collectors;
        _kho = kho;
    }

    public event EventHandler<string>? LoiCollector;

    public void BatDau()
    {
        if (_huyBo is not null)
        {
            return;
        }

        _huyBo = new CancellationTokenSource();
        _cacTacVu = _collectors
            .Select(collector => Task.Run(() => VongAsync(collector, _huyBo.Token), CancellationToken.None))
            .ToArray();
    }

    public async Task DungAsync()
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

        foreach (ITelemetryCollector collector in _collectors)
        {
            if (collector is IDisutableBoSung boSung)
            {
                boSung.Dung();
            }
        }

        _huyBo.Dispose();
        _huyBo = null;
    }

    private async Task VongAsync(ITelemetryCollector collector, CancellationToken huyBo)
    {
        using var timer = new PeriodicTimer(collector.ChuKy);
        while (!huyBo.IsCancellationRequested)
        {
            try
            {
                await collector.CollectAsync(_kho.CapNhat, huyBo).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (huyBo.IsCancellationRequested)
            {
                break;
            }
            catch (Exception loi)
            {
                LoiCollector?.Invoke(this, $"{collector.Ten}: {loi.GetType().Name}: {loi.Message}");
            }

            try
            {
                await timer.WaitForNextTickAsync(huyBo).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}

/// <summary>Collector cần dọn tài nguyên riêng (hook bàn phím/chuột) khi dừng Agent.</summary>
public interface IDisutableBoSung
{
    void Dung();
}
