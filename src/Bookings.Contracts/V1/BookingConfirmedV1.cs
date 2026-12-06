namespace Bookings.Contracts.V1
{
    public sealed record BookingConfirmedV1(
        Guid EventId,
        DateTimeOffset OccurredAtUtc,
        string CorrelationId,
        Guid BookingId,
        string ResourceId,
        DateTimeOffset Start,
        DateTimeOffset End,
        string CustomerEmail
    ) : IIntegrationEvent;
}
