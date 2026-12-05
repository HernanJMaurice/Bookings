using Mediator;

namespace Bookings.Application.Bookings.Confirm
{
    public sealed record ConfirmBookingCommand(Guid Id) : IRequest;
}
