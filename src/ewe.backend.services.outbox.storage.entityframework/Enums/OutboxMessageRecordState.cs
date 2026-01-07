namespace ewe.backend.services.outbox.storage.entityframework.Enums;

public enum OutboxMessageRecordState
{
    Pending = 0,
    Processed = 1,
    Error = 2,
    DeadLetterQeue = 3
}