namespace Bookings.Notifications.Worker.Persistence
{
    // Notificación simulada registrada (§6.4): una fila por evento de integración recibido (única por EventId, CA11).
    public sealed class Notification
    {
        public Guid Id { get; private set; }
        public Guid EventId { get; private set; }
        public string Type { get; private set; } = null!;
        public Guid BookingId { get; private set; }
        public string ResourceId { get; private set; } = null!;
        public string CustomerEmail { get; private set; } = null!;
        public DateTimeOffset Start { get; private set; }
        public DateTimeOffset End { get; private set; }
        public string? Reason { get; private set; }
        public string Message { get; private set; } = null!;
        public string CorrelationId { get; private set; } = null!;
        public DateTimeOffset OccurredAtUtc { get; private set; }
        public DateTimeOffset CreatedAtUtc { get; private set; }

        private Notification() { }

        public Notification(Guid eventId, string type, Guid bookingId, string resourceId, string customerEmail,
            DateTimeOffset start, DateTimeOffset end, string? reason, string message, string correlationId,
            DateTimeOffset occurredAtUtc, DateTimeOffset createdAtUtc) {
            Id = Guid.NewGuid();
            EventId = eventId;
            Type = type;
            BookingId = bookingId;
            ResourceId = resourceId;
            CustomerEmail = customerEmail;
            Start = start;
            End = end;
            Reason = reason;
            Message = message;
            CorrelationId = correlationId;
            OccurredAtUtc = occurredAtUtc;
            CreatedAtUtc = createdAtUtc;
        }
    }
}
