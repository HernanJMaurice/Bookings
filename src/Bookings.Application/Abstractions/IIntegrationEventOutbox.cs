using Bookings.Contracts;

namespace Bookings.Application.Abstractions
{
    public interface IIntegrationEventOutbox
    {
        void Add(IIntegrationEvent integrationEvent);
    }
}
