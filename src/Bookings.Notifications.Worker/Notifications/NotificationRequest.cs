namespace Bookings.Notifications.Worker.Notifications
{
    // Lo que necesita el registrador, común a confirmación y cancelación.
    public sealed record NotificationRequest(
        Guid EventId,
        string Type,
        Guid BookingId,
        string ResourceId,
        string CustomerEmail,
        DateTimeOffset Start,
        DateTimeOffset End,
        string? Reason,
        string CorrelationId,
        DateTimeOffset OccurredAtUtc);
}
