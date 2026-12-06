using Bookings.Application.Abstractions;
using Bookings.Contracts.V1;
using Bookings.Domain.Events;

namespace Bookings.Application.Bookings.IntegrationEvents
{
    public sealed class BookingCancelledHandler : IDomainEventHandler<BookingCancelled>
    {
        private readonly IIntegrationEventOutbox _outbox;
        private readonly ICorrelationContext _correlationContext;

        public BookingCancelledHandler(IIntegrationEventOutbox outbox, ICorrelationContext correlationContext) {
            _outbox = outbox;
            _correlationContext = correlationContext;
        }

        public Task HandleAsync(BookingCancelled domainEvent, CancellationToken cancellationToken) {
            BookingCancelledV1 integrationEvent = new BookingCancelledV1(
                EventId: Guid.NewGuid(),
                OccurredAtUtc: domainEvent.OccurredAt,
                CorrelationId: _correlationContext.CorrelationId,
                BookingId: domainEvent.BookingId.Value,
                ResourceId: domainEvent.ResourceId.Value,
                Start: domainEvent.DateRange.Start,
                End: domainEvent.DateRange.End,
                CustomerEmail: domainEvent.Customer.Email.Value,
                Reason: domainEvent.CancellationReason);

            _outbox.Add(integrationEvent);

            return Task.CompletedTask;
        }
    }
}
