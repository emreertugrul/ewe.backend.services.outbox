using System.Runtime.CompilerServices;
using ewe.backend.services.outbox.core.Enums;
using ewe.backend.services.outbox.core.Options;
using Microsoft.Extensions.Options;

namespace ewe.backend.services.outbox.core;


    public class OutboxClient : IOutboxClient
    {
        private readonly IOutboxRepository _outboxRepository;
        private readonly OutboxClientOptions _options;
        private readonly Func<IOutboxRepository> _outboxRepositoryProducer;
        public OutboxClient(IOutboxRepository outboxRepository,
            Func<IOutboxRepository> outboxRepositoryProducer,
            IOptions<OutboxClientOptions> clientOptions)
        {
            _outboxRepository = outboxRepository;
            _outboxRepositoryProducer = outboxRepositoryProducer;
            _options = clientOptions.Value;
        }


        public async Task SendUpdate<TPayload>(Guid id, string subject, TPayload payload, string? sessionId) where TPayload : class
        {
            var message = new OutboxMessage<TPayload>(payload, subject, sessionId)
            {
                Id = id
            };
            await _outboxRepositoryProducer().UpdatePayload(message);
        }

        public async Task Send<TPayload>(TPayload payload, string subject, string? sessionId = null, TraceInfo? traceInfo = null) where TPayload : class
        {
            var message = new OutboxMessage<TPayload>(payload, subject, sessionId, traceInfo);
            await _outboxRepository.Write(message);
        }

        public async Task Send<TPayload>(IEnumerable<TPayload> payloads, string subject, string? sessionId = null, TraceInfo? traceInfo = null) where TPayload : class
        {
            var messages = new List<OutboxMessage<TPayload>>();
            Parallel.ForEach(payloads, p => messages.Add(new OutboxMessage<TPayload>(p, subject, sessionId, traceInfo)));
            await _outboxRepository.Write(messages);
        }

        public async IAsyncEnumerable<IEnumerable<OutboxMessage<byte[]>>> ReceiveMessagesToProcess(
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var repo = _outboxRepositoryProducer();
                var lockKey = Guid.NewGuid().ToString();
                var lockedRows = await repo.LockMessages(lockKey, TimeSpan.FromSeconds(_options.ReceiverOptions.LockExpireSeconds), _options.ReceiverOptions.FetchCount, OutboxMessageState.Pending, OutboxMessageState.Error);
                if (lockedRows != 0)
                {
                    var messages = await repo.GetLockedMessages(lockKey);
                    yield return messages;
                }
                await Task.Delay(_options.ReceiverOptions.FetchDelay, cancellationToken);
            }
        }
        public async IAsyncEnumerable<IEnumerable<OutboxMessage<byte[]>>> ReceiveDLQMessagesToProcess(
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var repo = _outboxRepositoryProducer();
                var lockKey = Guid.NewGuid().ToString();
                var lockedRows = await repo.LockMessages(lockKey, TimeSpan.FromSeconds(_options.ReceiverOptions.LockExpireSeconds), _options.ReceiverOptions.FetchCount, OutboxMessageState.DeadLetterQeue);
                if (lockedRows != 0)
                {
                    var messages = await repo.GetLockedMessages(lockKey);
                    yield return messages;
                }
                await Task.Delay(_options.ReceiverOptions.FetchDelay, cancellationToken);
            }
        }

        public async Task SetMessageState(string messageId, OutboxMessageState state) => await _outboxRepository.ChangeMessageState(messageId, state);
        public async Task SetMessageState(string messageId, OutboxMessageState state, string errorMessage) => await _outboxRepository.ChangeMessageState(messageId, state, errorMessage);
        public async Task<int> DeleteDeliveredMessages(int? deleteCount) => await _outboxRepository.DeleteDeliveredMessages(deleteCount);
        public async Task<IEnumerable<OutboxMessage<byte[]>>> Peek(int take = 10, int skip = 0) => await _outboxRepositoryProducer().Read(take, skip);
    }