using Mediator;

namespace Bookings.Application.Bookings.Create
{
    public sealed record CreateBookingCommand(string ResourceId, string CustomerName, string CustomerEmail, DateTimeOffset Start, DateTimeOffset End) : IRequest<Guid>;
}
