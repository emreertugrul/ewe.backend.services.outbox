namespace ewe.backend.services.outbox.core;

/// <summary>
/// Message object used by the Outbox system. Holds event object as the Payload property.
/// </summary>
/// <typeparam name="T"></typeparam>
public class OutboxMessage<T> : BaseOutboxMessage
{
    public T Payload { get; set; } = default!;

    #region Constructors
    public OutboxMessage() : base() { }
    public OutboxMessage(T payload, string subject) : this()
    {
        Payload = payload;
        Subject = subject;
    }
    public OutboxMessage(T payload, string subject, string? sessionId) : this(payload, subject) => SessionId = sessionId;
    public OutboxMessage(T payload, string subject, string? sessionId, TraceInfo? traceInfo) : this(payload, subject, sessionId) => TraceInfo = traceInfo ?? TraceInfo;
    #endregion
}