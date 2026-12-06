namespace Bookings.Infrastructure.Outbox
{
    internal sealed class OutboxMessage
    {
        public Guid EventId { get; private set; }
        public string MessageType { get; private set; } = null!;
        public string Message { get; private set; } = null!;
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? ProcessedAt { get; private set; }
        public int RetryCount { get; private set; }
        public string CorrelationId { get; private set; } = null!;

        private OutboxMessage() { }

        public OutboxMessage(Guid eventId, string messageType, string message, DateTimeOffset createdAt, string correlationId) {
            EventId = eventId;
            MessageType = messageType;
            Message = message;
            CreatedAt = createdAt;
            CorrelationId = correlationId;
        }

        public void MarkAsProcessed(DateTimeOffset now) => ProcessedAt = now;

        public void RegisterFailure() => RetryCount++;
    }
}
