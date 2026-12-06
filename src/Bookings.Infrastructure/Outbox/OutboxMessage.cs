namespace Bookings.Infrastructure.Outbox
{
    internal sealed class OutboxMessage
    {
        public const int LastErrorMaxLength = 1000;

        public Guid EventId { get; private set; }
        public string MessageType { get; private set; } = null!;
        public string Message { get; private set; } = null!;
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? ProcessedAt { get; private set; }
        public int RetryCount { get; private set; }
        public string? LastError { get; private set; }
        public DateTimeOffset? NextAttemptAt { get; private set; }   // espera creciente entre intentos (null = cuanto antes)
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

        // El mensaje no se pudo procesar (por ejemplo, JSON ilegible): cuenta un intento, guarda el porqué
        // y no se reintenta antes de nextAttemptAt. Un broker caído NO pasa por acá (no es culpa del mensaje, CA10).
        public void RegisterFailure(string error, DateTimeOffset nextAttemptAt) {
            RetryCount++;
            LastError = error.Length > LastErrorMaxLength ? error[..LastErrorMaxLength] : error;
            NextAttemptAt = nextAttemptAt;
        }
    }
}
