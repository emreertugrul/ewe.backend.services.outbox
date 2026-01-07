using ewe.backend.services.outbox.core.Enums;

namespace ewe.backend.services.outbox.core;


    /// <summary>
    /// Send reliable messages to the event bus through the outbox using this library.
    /// </summary>
    public interface IOutboxClient
    {
        /// <summary>
        /// Send an updated payload that will retry to serialize and update the existing message with the new payload, state and error message
        /// </summary>
        /// <typeparam name="TPayload"></typeparam>
        /// <param name="id">Id of the message to update</param>
        /// <param name="subject"></param>
        /// <param name="payload">New payload</param>
        /// <returns></returns>
        Task SendUpdate<TPayload>(Guid id, string subject, TPayload payload, string? sessionId) where TPayload : class;

        /// <summary>
        /// Send any event or message to the event bus through outbox using this method.
        /// This method should be surrounded by the same database transaction
        /// that is used to save event related object to gurantee atomicity of outbox.
        /// </summary>
        /// <typeparam name="TPayload"></typeparam>
        /// <param name="payload">Event object that will be put into the event bus by outbox processor.</param>
        /// <param name="subject">Topic which the payload will be delivered on the event bus.</param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task Send<TPayload>(TPayload payload, string subject, string? sessionId = null, TraceInfo? traceInfo = null) where TPayload : class;

        /// <summary>
        /// Send multiple events to the event bus through outbox using this method. Ordering inside the list is not guaranteed.
        /// This method should be surrounded by the same database transaction
        /// that is used to save event related object to gurantee atomicity of outbox.
        /// </summary>
        /// <typeparam name="TPayload"></typeparam>
        /// <param name="payloads">List of event objects that will be put into the event bus by outbox processor.</param>
        /// <param name="subject">Topic which the payloads will be delivered on the event bus.</param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task Send<TPayload>(IEnumerable<TPayload> payloads, string subject, string? sessionId = null, TraceInfo? traceInfo = null) where TPayload : class;

        /// <summary>
        /// Continuously receives and returns messages in batch with Pending and Error states to process from OutboxStore, when they are available.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        IAsyncEnumerable<IEnumerable<OutboxMessage<byte[]>>> ReceiveMessagesToProcess(CancellationToken cancellationToken);

        /// <summary>
        /// Continuously receives and returns messages in batch from DeadLetter states to process from OutboxStore, when they are available.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        IAsyncEnumerable<IEnumerable<OutboxMessage<byte[]>>> ReceiveDLQMessagesToProcess(CancellationToken cancellationToken);

        /// <summary>
        /// Use this method to mark a message as delivered after successfully processing the message or mark it as error if the message was not processed successfully.
        /// </summary>
        /// <param name="messageId">Message to mark</param>
        /// <param name="state">New state of the message</param>
        /// <returns></returns>
        Task SetMessageState(string messageId, OutboxMessageState state);

        /// <summary>
        /// Use this method to mark a message as delivered after successfully processing the message or mark it as error if the message was not processed successfully.
        /// </summary>
        /// <param name="messageId">Message to mark</param>
        /// <param name="state">New state of the message</param>
        /// <param name="errorMessage">Error message if there is any</param>
        /// <returns></returns>
        Task SetMessageState(string messageId, OutboxMessageState state, string errorMessage);

        /// <summary>
        /// Housekeeping method to delete message records that are marked as Delievered. CAUTION: This is hard delete, no turning back.
        /// </summary>
        /// <param name="deleteCount">Number of records to delete for batching. Null will attempt to delete all delivered messages.</param>
        /// <returns>Number of messages deleted.</returns>
        Task<int> DeleteDeliveredMessages(int? deleteCount);

        /// <summary>
        /// Peeks messages from the outbox store without removing them. Supports paging and the payload is returned as string.
        /// </summary>
        /// <param name="take"></param>
        /// <param name="skip"></param>
        /// <returns></returns>
        Task<IEnumerable<OutboxMessage<byte[]>>> Peek(int take = 10, int skip = 0);
    }