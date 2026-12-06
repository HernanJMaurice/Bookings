using Bookings.Application.Abstractions;
using Bookings.Contracts.V1;
using Bookings.Domain.Events;

namespace Bookings.Application.Bookings.IntegrationEvents
{
    public sealed class BookingConfirmedHandler : IDomainEventHandler<BookingConfirmed>
    {
        private readonly IIntegrationEventOutbox _outbox;
        private readonly ICorrelationContext _correlationContext;

        public BookingConfirmedHandler(IIntegrationEventOutbox outbox, ICorrelationContext correlationContext) {
            _outbox = outbox;
            _correlationContext = correlationContext;
        }

        public Task HandleAsync(BookingConfirmed domainEvent, CancellationToken cancellationToken) {
            BookingConfirmedV1 integrationEvent = new BookingConfirmedV1(
                EventId: Guid.NewGuid(),
                OccurredAtUtc: domainEvent.OccurredAt,
                CorrelationId: _correlationContext.CorrelationId,
                BookingId: domainEvent.BookingId.Value,
                ResourceId: domainEvent.ResourceId.Value,
                Start: domainEvent.DateRange.Start,
                End: domainEvent.DateRange.End,
                CustomerEmail: domainEvent.Customer.Email.Value);

            _outbox.Add(integrationEvent);

            return Task.CompletedTask;
        }
    }
}
