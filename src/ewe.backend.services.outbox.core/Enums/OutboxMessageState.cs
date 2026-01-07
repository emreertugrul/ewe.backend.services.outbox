namespace ewe.backend.services.outbox.core.Enums;

public enum OutboxMessageState
{
    Pending = 0,
    Processed = 1,
    Error = 2,
    DeadLetterQeue = 3
}