using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Xenon.Runtime.Core;

public sealed class MainThreadDispatcher
{
    private readonly ConcurrentQueue<Action> _queue = new();

    public bool ProfilingEnabled { get; set; }
    public long DrainCount { get; private set; }
    public long ExecutedCount { get; private set; }
    public long TotalTicks { get; private set; }
    public long MinTicks { get; private set; } = long.MaxValue;
    public long MaxTicks { get; private set; }

    public double AvgMs => DrainCount == 0 ? 0 : (TotalTicks * 1000.0 / Stopwatch.Frequency) / DrainCount;
    public double MinMs => DrainCount == 0 || MinTicks == long.MaxValue ? 0 : MinTicks * 1000.0 / Stopwatch.Frequency;
    public double MaxMs => MaxTicks * 1000.0 / Stopwatch.Frequency;

    public int PendingCount => _queue.Count;

    public void Enqueue(Action action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));
        _queue.Enqueue(action);
    }

    public Task RunAsync(Action action)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        Enqueue(() =>
        {
            try
            {
                action();
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });
        return tcs.Task;
    }

    public Task<T> RunAsync<T>(Func<T> func)
    {
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        Enqueue(() =>
        {
            try
            {
                tcs.SetResult(func());
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });
        return tcs.Task;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Drain(int maxPerTick = 256)
    {
        if (_queue.IsEmpty)
            return;

        var start = ProfilingEnabled ? Stopwatch.GetTimestamp() : 0;
        var processed = 0;
        while (processed < maxPerTick && _queue.TryDequeue(out var action))
        {
            processed++;
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Xenon] MainThreadDispatcher error: {ex.Message}");
            }
        }

        if (ProfilingEnabled && processed > 0)
        {
            var elapsed = Stopwatch.GetTimestamp() - start;
            DrainCount++;
            ExecutedCount += processed;
            TotalTicks += elapsed;
            if (elapsed < MinTicks) MinTicks = elapsed;
            if (elapsed > MaxTicks) MaxTicks = elapsed;
        }
    }
}
