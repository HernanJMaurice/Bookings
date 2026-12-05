using Mediator;

namespace Bookings.Application.Bookings.Cancel
{
    public sealed record CancelBookingCommand(Guid Id, string? Reason) : IRequest;
}
