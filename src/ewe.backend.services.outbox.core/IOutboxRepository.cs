using ewe.backend.services.outbox.core.Enums;

namespace ewe.backend.services.outbox.core;

   /// <summary>
    /// Provides Outbox Store implementation.
    /// </summary>
    public interface IOutboxRepository
    {
        /// <summary>
        /// Updates payload, message state and error of an already existing outbox message
        /// </summary>
        /// <typeparam name="TPayload"></typeparam>
        /// <param name="message"></param>
        /// <returns></returns>
        Task UpdatePayload<TPayload>(OutboxMessage<TPayload> message) where TPayload : class;

        /// <summary>
        /// Write a single Outbox message with a payload into the message store.
        /// </summary>
        /// <typeparam name="TPayload">Event type</typeparam>
        /// <param name="message"></param>
        /// <returns></returns>
        Task Write<TPayload>(OutboxMessage<TPayload> message) where TPayload : class;

        /// <summary>
        /// Write a batch of Outbox messages with payloads into the message store.
        /// </summary>
        /// <typeparam name="TPayload"></typeparam>
        /// <param name="messages"></param>
        /// <returns></returns>
        Task Write<TPayload>(IEnumerable<OutboxMessage<TPayload>> messages) where TPayload : class;

        /// <summary>
        /// Locks a number of messages in the Outbox store for later retrieval.
        /// </summary>
        /// <param name="lockKey">Unique lock key</param>
        /// <param name="lockExpire">Time when the lock will expire. Once lock is expired, others can retrieve these messages</param>
        /// <param name="limitRows">Number of messages to lock</param>
        /// <returns></returns>
        Task<int> LockMessages(string lockKey, TimeSpan lockExpire, int limitRows, params OutboxMessageState[] messageStates);

        /// <summary>
        /// This method use together with LockMessages in order to lock and retrieve locked messages.
        /// </summary>
        /// <param name="lockKey">Unique lock key that was used to lock the messages</param>
        /// <returns></returns>
        Task<IEnumerable<OutboxMessage<byte[]>>> GetLockedMessages(string lockKey);

        /// <summary>
        /// Use this method to set the state of a message.
        /// Set state to Processed if the message was processed correcly by the IOutboxMessageProcessor implementation
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="newState"></param>
        /// <returns></returns>
        Task ChangeMessageState(string messageId, OutboxMessageState newState);

        /// <summary>
        /// Use this method to set the state of a message.
        /// Set state to Processed if the message was processed correcly by the IOutboxMessageProcessor implementation
        /// Set state to Error if the message could not be processed and retry is exhausted.
        /// Set state to Error if the message could not be processed and retry is exhausted.
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="newState"></param>
        /// <param name="errorMessage"></param>
        /// <returns></returns>
        Task ChangeMessageState(string messageId, OutboxMessageState newState, string errorMessage);

        Task ChangeMessageState(string messageId, OutboxMessageState newState, string errorMessage, byte[] payload);

        /// <summary>
        /// Deletes the messages whose state is set as Processed.
        /// </summary>
        /// <param name="deleteCount">Number of records to delete. Null value will attempt to delete all records</param>
        /// <returns>Number of messages deleted</returns>
        Task<int> DeleteDeliveredMessages(int? deleteCount);

        /// <summary>
        /// Reads messages from the message store, supports paging
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="take"></param>
        /// <param name="skip"></param>
        /// <returns></returns>
        Task<IEnumerable<OutboxMessage<byte[]>>> Read(int take = 10, int skip = 0);
    }