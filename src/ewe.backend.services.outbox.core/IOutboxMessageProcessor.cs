namespace ewe.backend.services.outbox.core;

public interface IOutboxMessageProcessor
{
    Task Run(CancellationToken cancellationToken);
}