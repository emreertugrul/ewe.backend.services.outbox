using ewe.backend.services.outbox.core.Enums;

namespace ewe.backend.services.outbox.core;

public interface IOutboxMessage
{
    public Guid Id { get; set; }
    public long EnqueueTime { get; set; }
    public long? DequeueTime { get; set; }
    public int DequeueCount { get; set; }
    public OutboxMessageState MessageState { get; set; }
    public string? SessionId { get; set; }
    public string PayloadType { get; set; }
    public string Subject { get; set; }
    public string? LastError { get; set; }
    public TraceInfo? TraceInfo { get; set; }
}