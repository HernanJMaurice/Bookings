using Bookings.Application.Abstractions;
using Bookings.Contracts;
using Bookings.Infrastructure.Persistence;
using System.Text.Json;

namespace Bookings.Infrastructure.Outbox
{
    internal sealed class IntegrationEventOutbox : IIntegrationEventOutbox
    {
        private readonly BookingsDbContext _context;

        public IntegrationEventOutbox(BookingsDbContext context) {
            _context = context;
        }

        public void Add(IIntegrationEvent integrationEvent) {
            ArgumentNullException.ThrowIfNull(integrationEvent);

            Type eventType = integrationEvent.GetType();

            OutboxMessage message = new OutboxMessage(
                integrationEvent.EventId,
                eventType.FullName!,
                JsonSerializer.Serialize(integrationEvent, eventType, OutboxSerialization.Options),
                integrationEvent.OccurredAtUtc,
                integrationEvent.CorrelationId);

            _context.OutboxMessages.Add(message);
        }
    }
}
