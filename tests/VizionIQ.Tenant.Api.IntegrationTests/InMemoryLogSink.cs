using System.Collections.Concurrent;
using Serilog.Core;
using Serilog.Events;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class InMemoryLogSink : ILogEventSink
{
    private readonly ConcurrentQueue<LogEvent> _events = new();

    public IReadOnlyCollection<LogEvent> Events =>
        _events.ToArray();

    public void Emit(LogEvent logEvent)
    {
        _events.Enqueue(logEvent);
    }
}