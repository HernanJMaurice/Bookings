using Bookings.Domain.Abstractions;

namespace Bookings.Domain.Events
{
    public sealed record BookingCancelled(
        BookingId BookingId,
        ResourceId ResourceId,
        DateRange DateRange,
        Customer Customer,
        string? CancellationReason,
        DateTimeOffset OccurredAt) : IDomainEvent;
}
