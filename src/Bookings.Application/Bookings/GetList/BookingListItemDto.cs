using Bookings.Domain;

namespace Bookings.Application.Bookings.GetList
{
    public sealed record BookingListItemDto(
        Guid Id,
        string ResourceId,
        string CustomerName,
        DateTimeOffset Start,
        DateTimeOffset End,
        BookingStatus Status);
}
