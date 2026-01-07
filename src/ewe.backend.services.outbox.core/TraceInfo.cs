namespace ewe.backend.services.outbox.core;

public class TraceInfo
{
    public string? TraceId { get; set; }
    public string? SpanId { get; set; }

    public TraceInfo(string? traceId, string? spanId)
    {
        TraceId = traceId;
        SpanId = spanId;
    }
}