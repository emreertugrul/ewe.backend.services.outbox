using System.ComponentModel.DataAnnotations;
using ewe.backend.services.outbox.storage.entityframework.Enums;

namespace ewe.backend.services.outbox.storage.entityframework;

/// <summary>
/// Database entity used by the Outbox system to store outbox messages.
/// </summary>
public partial class OutboxMessageRecord
{
    [Key]
    public Guid Id { get; set; }
    public byte[] Payload { get; set; } = default!;
    public long EnqueueTime { get; set; }
    public long? DequeueTime { get; set; }
    public int DequeueCount { get; set; }
    public OutboxMessageRecordState MessageState { get; set; }
    public string? LastError { get; set; }
    public string PayloadType { get; set; } = default!;
    public string Subject { get; set; } = default!;
    public string? SessionId { get; set; }
    public string? LockKey { get; set; }
    public long? LockExpire { get; set; }
    public string? TraceId { get; set; }
}