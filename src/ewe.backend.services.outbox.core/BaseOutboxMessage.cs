using System.Diagnostics;
using ewe.backend.services.outbox.core.Enums;
using MassTransit;

namespace ewe.backend.services.outbox.core;

/// <summary>
/// Base message object
/// </summary>
public abstract class BaseOutboxMessage : IOutboxMessage
{
    public Guid Id { get; set; }
    public long EnqueueTime { get; set; }
    public long? DequeueTime { get; set; }
    public int DequeueCount { get; set; }
    public OutboxMessageState MessageState { get; set; }
    public string? SessionId { get; set; }
    public string PayloadType { get; set; } = default!;
    public string Subject { get; set; } = default!;
    public TraceInfo? TraceInfo { get; set; }
    public string? LastError { get; set; }

    public BaseOutboxMessage()
    {
        Id = NewId.NextGuid();
        EnqueueTime = DateTime.UtcNow.ToBinary();
        TraceInfo = new TraceInfo(Activity.Current?.TraceId.ToString(), Activity.Current?.SpanId.ToString());
    }
}