using System.Collections.Concurrent;

namespace FmIntel.WebViewProbe;

internal sealed class OverlaySynchronizationContext : SynchronizationContext
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> _pending = new();

    public override void Post(SendOrPostCallback callback, object? state) => _pending.Enqueue((callback, state));

    internal void RunPending()
    {
        while (_pending.TryDequeue(out var entry))
        {
            entry.Callback(entry.State);
        }
    }
}
