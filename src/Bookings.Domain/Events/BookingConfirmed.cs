using Bookings.Domain.Abstractions;

namespace Bookings.Domain.Events
{
    public sealed record BookingConfirmed(
        BookingId BookingId,
        ResourceId ResourceId,
        DateRange DateRange,
        Customer Customer,
        DateTimeOffset OccurredAt) : IDomainEvent;
}
