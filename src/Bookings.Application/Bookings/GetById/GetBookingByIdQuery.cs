using Mediator;

namespace Bookings.Application.Bookings.GetById
{
    public sealed record GetBookingByIdQuery(Guid Id) : IRequest<BookingDetailsDto?>;
}
