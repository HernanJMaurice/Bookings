using Bookings.Domain.Abstractions;
using Bookings.Domain.DomainExceptions;
using Bookings.Domain.Events;

namespace Bookings.Domain
{
    public sealed class Booking : IAggregateRoot
    {
        public const int CancellationReasonMaxLength = 250;

        public BookingId BookingId { get; private set; } = null!;
        public ResourceId ResourceId { get; private set; } = null!;
        public BookingStatus Status { get; private set; }
        public DateRange DateRange { get; private set; } = null!;
        public Customer Customer { get; private set; } = null!;
        public string? CancellationReason { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? ConfirmedAt { get; private set; }
        public DateTimeOffset? CancelledAt { get; private set; }
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();

        private Booking() { }

        private Booking(ResourceId resourceId, Customer customer, DateRange dateRange, DateTimeOffset now) {
            BookingId = BookingId.New();
            ResourceId = resourceId;
            Status = BookingStatus.Pending;
            DateRange = dateRange;
            Customer = customer;
            CreatedAt = now;
        }

        public void Confirm(bool hasOverlap, DateTimeOffset now) {
            DateTimeOffset nowUTC = now.ToUniversalTime();

            if (Status != BookingStatus.Pending)
                throw new InvalidTransitionException();

            if (hasOverlap)
                throw new OverlapException();

            Status = BookingStatus.Confirmed;
            ConfirmedAt = nowUTC;

            _domainEvents.Add(new BookingConfirmed(BookingId, ResourceId, DateRange, Customer, nowUTC));
        }

        public void Cancel(string? reason, DateTimeOffset now) {
            DateTimeOffset nowUTC = now.ToUniversalTime();

            if (Status == BookingStatus.Cancelled)
                throw new InvalidTransitionException();

            string? normalizedReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

            if (normalizedReason is not null && normalizedReason.Length > CancellationReasonMaxLength)
                throw new InvalidCancellationReasonException();

            Status = BookingStatus.Cancelled;
            CancelledAt = nowUTC;
            CancellationReason = normalizedReason;

            _domainEvents.Add(new BookingCancelled(BookingId, ResourceId, DateRange, Customer, CancellationReason, nowUTC));
        }

        public static Booking Create(ResourceId resourceId, Customer customer, DateRange dateRange, DateTimeOffset now) {
            ArgumentNullException.ThrowIfNull(resourceId);
            ArgumentNullException.ThrowIfNull(customer);
            ArgumentNullException.ThrowIfNull(dateRange);

            DateTimeOffset nowUTC = now.ToUniversalTime();

            if (dateRange.Start <= nowUTC)
                throw new StartInPastException();

            Booking booking = new Booking(resourceId, customer, dateRange, nowUTC);

            booking._domainEvents.Add(new BookingCreated(booking.BookingId, booking.ResourceId, booking.DateRange, booking.Customer, booking.CreatedAt));

            return booking;
        }
    }
}
