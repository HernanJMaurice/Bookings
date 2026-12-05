using Bookings.Domain.DomainExceptions;
using Bookings.Domain.Events;
using Bookings.Domain.Tests.Builders;

namespace Bookings.Domain.Tests
{
    public class BookingTests
    {

        [Fact]
        public void Create_WithNullResourceId_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() =>
                Booking.Create(null!, ValidCustomer(), TestTime.Range(10, 0, 11, 0), TestTime.Now));
        }

        [Fact]
        public void Create_WithNullCustomer_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() =>
                Booking.Create(ResourceId.Create("Room-A"), null!, TestTime.Range(10, 0, 11, 0), TestTime.Now));
        }

        [Fact]
        public void Create_WithNullDateRange_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() =>
                Booking.Create(ResourceId.Create("Room-A"), ValidCustomer(), null!, TestTime.Now));
        }

        [Fact]
        public void Create_WhenStartIsInThePast_ThrowsStartInPast() {
            BookingBuilder builder = new BookingBuilder().WithNow(TestTime.At(10, 30)).WithRange(10, 0, 11, 0);

            StartInPastException ex = Assert.Throws<StartInPastException>(() => builder.Build());

            Assert.Equal(BookingErrors.Codes.StartInPast, ex.Code);
        }

        [Fact]
        public void Create_WhenStartEqualsNow_ThrowsStartInPast() {
            BookingBuilder builder = new BookingBuilder().WithNow(TestTime.At(10)).WithRange(10, 0, 11, 0);

            StartInPastException ex = Assert.Throws<StartInPastException>(() => builder.Build());

            Assert.Equal(BookingErrors.Codes.StartInPast, ex.Code);
        }

        [Fact]
        public void Create_WhenStartIsJustAfterNow_IsValid() {
            DateTimeOffset now = TestTime.At(10).AddTicks(-1);

            Booking booking = new BookingBuilder().WithNow(now).WithRange(10, 0, 11, 0).Build();

            Assert.Equal(BookingStatus.Pending, booking.Status);
        }

        [Fact]
        public void Create_WithValidData_IsPendingWithItsData() {
            Booking booking = new BookingBuilder().Build();

            Assert.Equal(BookingStatus.Pending, booking.Status);
            Assert.NotEqual(Guid.Empty, booking.BookingId.Value);
            Assert.Equal(ResourceId.Create("Room-A"), booking.ResourceId);
            Assert.Equal(TestTime.Range(10, 0, 11, 0), booking.DateRange);
            Assert.Equal(TestTime.Now, booking.CreatedAt);
            Assert.Null(booking.ConfirmedAt);
            Assert.Null(booking.CancelledAt);
            Assert.Null(booking.CancellationReason);
        }

        [Fact]
        public void Create_WithValidData_RegistersBookingCreated() {
            Booking booking = new BookingBuilder().Build();

            BookingCreated created = Assert.IsType<BookingCreated>(Assert.Single(booking.DomainEvents));
            Assert.Equal(booking.BookingId, created.BookingId);
            Assert.Equal(booking.ResourceId, created.ResourceId);
            Assert.Equal(booking.DateRange, created.DateRange);
            Assert.Equal(booking.Customer, created.Customer);
            Assert.Equal(booking.CreatedAt, created.OccurredAt);
        }

        [Fact]
        public void Create_WithNonUtcNow_StoresCreatedAtInUtc() {
            DateTimeOffset nowInMadrid = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.FromHours(1));

            Booking booking = new BookingBuilder().WithNow(nowInMadrid).Build();

            Assert.Equal(TimeSpan.Zero, booking.CreatedAt.Offset);
            Assert.Equal(nowInMadrid.UtcDateTime, booking.CreatedAt.UtcDateTime);
        }

        [Fact]
        public void Create_AllowsPendingBookingsToOverlap() {
            Booking first = new BookingBuilder().WithRange(10, 0, 11, 0).Build();
            Booking second = new BookingBuilder().WithRange(10, 30, 11, 30).Build();

            Assert.Equal(BookingStatus.Pending, first.Status);
            Assert.Equal(BookingStatus.Pending, second.Status);
        }

        [Fact]
        public void Confirm_FromPendingWithoutOverlap_IsConfirmed() {
            Booking booking = new BookingBuilder().Build();
            DateTimeOffset now = TestTime.Now.AddHours(1);

            booking.Confirm(false, now);

            Assert.Equal(BookingStatus.Confirmed, booking.Status);
            Assert.Equal(now, booking.ConfirmedAt!.Value);
        }

        [Fact]
        public void Confirm_FromPendingWithoutOverlap_RegistersBookingConfirmed() {
            Booking booking = new BookingBuilder().Build();
            booking.ClearDomainEvents();
            DateTimeOffset now = TestTime.Now.AddHours(1);

            booking.Confirm(false, now);

            BookingConfirmed confirmed = Assert.IsType<BookingConfirmed>(Assert.Single(booking.DomainEvents));
            Assert.Equal(booking.BookingId, confirmed.BookingId);
            Assert.Equal(booking.ResourceId, confirmed.ResourceId);
            Assert.Equal(booking.DateRange, confirmed.DateRange);
            Assert.Equal(booking.Customer, confirmed.Customer);
            Assert.Equal(now, confirmed.OccurredAt);
        }

        [Fact]
        public void Confirm_WithOverlap_ThrowsOverlapAndDoesNotChangeAnything() {
            Booking booking = new BookingBuilder().Build();
            booking.ClearDomainEvents();

            OverlapException ex = Assert.Throws<OverlapException>(() => booking.Confirm(true, TestTime.Now));

            Assert.Equal(BookingErrors.Codes.Overlap, ex.Code);
            Assert.Equal(BookingStatus.Pending, booking.Status);
            Assert.Null(booking.ConfirmedAt);
            Assert.Empty(booking.DomainEvents);
        }

        [Fact]
        public void Confirm_WhenAlreadyConfirmed_ThrowsInvalidTransition() {
            Booking booking = new BookingBuilder().Confirmed().Build();

            InvalidTransitionException ex = Assert.Throws<InvalidTransitionException>(() => booking.Confirm(false, TestTime.Now));

            Assert.Equal(BookingErrors.Codes.InvalidTransition, ex.Code);
        }

        [Fact]
        public void Confirm_WhenCancelled_ThrowsInvalidTransition() {
            Booking booking = new BookingBuilder().Cancelled().Build();

            InvalidTransitionException ex = Assert.Throws<InvalidTransitionException>(() => booking.Confirm(false, TestTime.Now));

            Assert.Equal(BookingErrors.Codes.InvalidTransition, ex.Code);
            Assert.Equal(BookingStatus.Cancelled, booking.Status);
        }

        [Fact]
        public void Confirm_WhenNotPendingAndOverlapping_ThrowsInvalidTransitionFirst() {
            Booking booking = new BookingBuilder().Confirmed().Build();

            Assert.Throws<InvalidTransitionException>(() => booking.Confirm(true, TestTime.Now));
        }

        [Fact]
        public void Confirm_WithNonUtcNow_StoresConfirmedAtInUtc() {
            Booking booking = new BookingBuilder().Build();
            DateTimeOffset nowInMadrid = new DateTimeOffset(2026, 12, 1, 11, 0, 0, TimeSpan.FromHours(1));

            booking.Confirm(false, nowInMadrid);

            DateTimeOffset confirmedAt = booking.ConfirmedAt!.Value;
            Assert.Equal(TimeSpan.Zero, confirmedAt.Offset);
            Assert.Equal(nowInMadrid.UtcDateTime, confirmedAt.UtcDateTime);
        }

        [Fact]
        public void Cancel_FromPending_IsCancelled() {
            Booking booking = new BookingBuilder().Build();
            DateTimeOffset now = TestTime.Now.AddHours(1);

            booking.Cancel("Ya no lo necesito", now);

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            Assert.Equal(now, booking.CancelledAt!.Value);
            Assert.Equal("Ya no lo necesito", booking.CancellationReason);
        }

        [Fact]
        public void Cancel_FromConfirmed_IsCancelled() {
            Booking booking = new BookingBuilder().Confirmed().Build();

            booking.Cancel(null, TestTime.Now.AddHours(1));

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
        }

        [Fact]
        public void Cancel_WhenAlreadyCancelled_ThrowsInvalidTransitionAndDoesNotChangeAnything() {
            // CA5
            Booking booking = new BookingBuilder().Cancelled("Motivo original").Build();
            DateTimeOffset? cancelledAt = booking.CancelledAt;
            booking.ClearDomainEvents();

            InvalidTransitionException ex = Assert.Throws<InvalidTransitionException>(() => booking.Cancel("Otro motivo", TestTime.Now.AddHours(2)));

            Assert.Equal(BookingErrors.Codes.InvalidTransition, ex.Code);
            Assert.Equal(cancelledAt, booking.CancelledAt);
            Assert.Equal("Motivo original", booking.CancellationReason);
            Assert.Empty(booking.DomainEvents);
        }

        [Fact]
        public void Cancel_RegistersBookingCancelledWithTrimmedReason() {
            Booking booking = new BookingBuilder().Build();
            booking.ClearDomainEvents();
            DateTimeOffset now = TestTime.Now.AddHours(1);

            booking.Cancel("  Cambio de planes  ", now);

            Assert.Equal("Cambio de planes", booking.CancellationReason);
            BookingCancelled cancelled = Assert.IsType<BookingCancelled>(Assert.Single(booking.DomainEvents));
            Assert.Equal(booking.BookingId, cancelled.BookingId);
            Assert.Equal(booking.ResourceId, cancelled.ResourceId);
            Assert.Equal(booking.DateRange, cancelled.DateRange);
            Assert.Equal(booking.Customer, cancelled.Customer);
            Assert.Equal("Cambio de planes", cancelled.CancellationReason);
            Assert.Equal(now, cancelled.OccurredAt);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Cancel_WithEmptyReason_StoresNull(string? reason) {
            Booking booking = new BookingBuilder().Build();
            booking.ClearDomainEvents();

            booking.Cancel(reason, TestTime.Now.AddHours(1));

            Assert.Null(booking.CancellationReason);
            BookingCancelled cancelled = Assert.IsType<BookingCancelled>(Assert.Single(booking.DomainEvents));
            Assert.Null(cancelled.CancellationReason);
        }

        [Fact]
        public void Cancel_WithNonUtcNow_StoresCancelledAtInUtc() {
            Booking booking = new BookingBuilder().Build();
            DateTimeOffset nowInMadrid = new DateTimeOffset(2026, 12, 1, 11, 0, 0, TimeSpan.FromHours(1));

            booking.Cancel(null, nowInMadrid);

            DateTimeOffset cancelledAt = booking.CancelledAt!.Value;
            Assert.Equal(TimeSpan.Zero, cancelledAt.Offset);
            Assert.Equal(nowInMadrid.UtcDateTime, cancelledAt.UtcDateTime);
        }

        [Fact]
        public void Cancel_WithReasonAtMaxLength_IsCancelled() {
            Booking booking = new BookingBuilder().Build();
            string reason = new string('a', Booking.CancellationReasonMaxLength);

            booking.Cancel(reason, TestTime.Now.AddHours(1));

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            Assert.Equal(reason, booking.CancellationReason);
        }

        [Fact]
        public void Cancel_WithReasonOverMaxLength_ThrowsAndDoesNotChangeAnything() {
            Booking booking = new BookingBuilder().Build();
            booking.ClearDomainEvents();
            string reason = new string('a', Booking.CancellationReasonMaxLength + 1);

            InvalidCancellationReasonException ex = Assert.Throws<InvalidCancellationReasonException>(() => booking.Cancel(reason, TestTime.Now.AddHours(1)));

            Assert.Equal(BookingErrors.Codes.InvalidCancellationReason, ex.Code);
            Assert.Equal(BookingStatus.Pending, booking.Status);
            Assert.Null(booking.CancelledAt);
            Assert.Null(booking.CancellationReason);
            Assert.Empty(booking.DomainEvents);
        }

        [Fact]
        public void Cancel_WithReasonAtMaxLengthPlusSurroundingSpaces_IsCancelled() {
            // La longitud se mide después del Trim.
            Booking booking = new BookingBuilder().Build();
            string text = new string('a', Booking.CancellationReasonMaxLength);

            booking.Cancel("   " + text + "   ", TestTime.Now.AddHours(1));

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            Assert.Equal(text, booking.CancellationReason);
        }

        [Fact]
        public void Cancel_WhenAlreadyCancelledAndReasonTooLong_ThrowsInvalidTransition() {
            // Primero se comprueba el estado (igual que en Confirm).
            Booking booking = new BookingBuilder().Cancelled().Build();
            string reason = new string('a', Booking.CancellationReasonMaxLength + 1);

            Assert.Throws<InvalidTransitionException>(() => booking.Cancel(reason, TestTime.Now.AddHours(2)));
        }

        [Fact]
        public void DomainEvents_FullLifecycle_AreRegisteredInOrder() {
            Booking booking = new BookingBuilder().Build();

            booking.Confirm(false, TestTime.Now.AddHours(1));
            booking.Cancel(null, TestTime.Now.AddHours(2));

            Assert.Collection(booking.DomainEvents,
                e => Assert.IsType<BookingCreated>(e),
                e => Assert.IsType<BookingConfirmed>(e),
                e => Assert.IsType<BookingCancelled>(e));
        }

        [Fact]
        public void ClearDomainEvents_EmptiesTheList() {
            Booking booking = new BookingBuilder().Confirmed().Build();

            booking.ClearDomainEvents();

            Assert.Empty(booking.DomainEvents);
        }

        private static Customer ValidCustomer() =>
            Customer.Create(Name.Create("Ana"), Email.Create("ana@x.com"));
    }
}
