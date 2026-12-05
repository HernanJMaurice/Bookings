using Bookings.Domain;

namespace Bookings.Application.Bookings.GetById
{
    public sealed record BookingDetailsDto(
        Guid Id,
        string ResourceId,
        string CustomerName,
        string CustomerEmail,
        DateTimeOffset Start,
        DateTimeOffset End,
        BookingStatus Status,
        string? CancellationReason,
        DateTimeOffset CreatedAt,
        DateTimeOffset? ConfirmedAt,
        DateTimeOffset? CancelledAt);
}
