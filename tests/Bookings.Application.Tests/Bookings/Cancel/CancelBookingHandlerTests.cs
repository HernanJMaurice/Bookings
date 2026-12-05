using Bookings.Application.Bookings.Cancel;
using Bookings.Application.Exceptions;
using Bookings.Application.Tests.Builders;
using Bookings.Application.Tests.Fakes;
using Bookings.Domain;
using Bookings.Domain.DomainExceptions;
using Bookings.Domain.Events;

namespace Bookings.Application.Tests.Bookings.Cancel
{
    public class CancelBookingHandlerTests
    {
        private static readonly DateTimeOffset Now = TestTime.Now.AddHours(1);

        private static CancelBookingHandler CreateHandler(InMemoryBookingRepository repository, FakeUnitOfWork unitOfWork) =>
            new CancelBookingHandler(repository, unitOfWork, new FixedTimeProvider(Now));

        [Fact]
        public async Task Handle_FromPending_CancelsWithTrimmedReasonAndSavesOnce() {
            Booking booking = new BookingBuilder().Build();
            InMemoryBookingRepository repository = new InMemoryBookingRepository(booking);
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            CancelBookingHandler handler = CreateHandler(repository, unitOfWork);

            await handler.Handle(new CancelBookingCommand(booking.BookingId.Value, "  Cambio de planes  "), CancellationToken.None);

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            Assert.Equal(Now, booking.CancelledAt);
            Assert.Equal("Cambio de planes", booking.CancellationReason);
            Assert.Contains(booking.DomainEvents, e => e is BookingCancelled);
            Assert.Equal(1, unitOfWork.SaveChangesCalls);
        }

        [Fact]
        public async Task Handle_FromConfirmedWithoutReason_CancelsAndSavesOnce() {
            Booking booking = new BookingBuilder().Confirmed().Build();
            InMemoryBookingRepository repository = new InMemoryBookingRepository(booking);
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            CancelBookingHandler handler = CreateHandler(repository, unitOfWork);

            await handler.Handle(new CancelBookingCommand(booking.BookingId.Value, null), CancellationToken.None);

            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            Assert.Null(booking.CancellationReason);
            Assert.Equal(1, unitOfWork.SaveChangesCalls);
        }

        // CA5
        [Fact]
        public async Task Handle_WhenAlreadyCancelled_ThrowsInvalidTransitionAndDoesNotSave() {
            Booking booking = new BookingBuilder().Cancelled("Motivo original").Build();
            InMemoryBookingRepository repository = new InMemoryBookingRepository(booking);
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            CancelBookingHandler handler = CreateHandler(repository, unitOfWork);

            InvalidTransitionException ex = await Assert.ThrowsAsync<InvalidTransitionException>(
                () => handler.Handle(new CancelBookingCommand(booking.BookingId.Value, "Otro motivo"), CancellationToken.None).AsTask());

            Assert.Equal(BookingErrors.Codes.InvalidTransition, ex.Code);
            Assert.Equal("Motivo original", booking.CancellationReason);
            Assert.Equal(0, unitOfWork.SaveChangesCalls);
        }

        [Fact]
        public async Task Handle_WhenBookingDoesNotExist_ThrowsNotFoundAndDoesNotSave() {
            InMemoryBookingRepository repository = new InMemoryBookingRepository();
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            CancelBookingHandler handler = CreateHandler(repository, unitOfWork);

            await Assert.ThrowsAsync<BookingNotFoundException>(
                () => handler.Handle(new CancelBookingCommand(Guid.NewGuid(), null), CancellationToken.None).AsTask());

            Assert.Equal(0, unitOfWork.SaveChangesCalls);
        }

        [Fact]
        public async Task Handle_WithEmptyGuid_ThrowsInvalidBookingIdAndDoesNotSave() {
            InMemoryBookingRepository repository = new InMemoryBookingRepository();
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            CancelBookingHandler handler = CreateHandler(repository, unitOfWork);

            await Assert.ThrowsAsync<InvalidBookingIdException>(
                () => handler.Handle(new CancelBookingCommand(Guid.Empty, null), CancellationToken.None).AsTask());

            Assert.Equal(0, unitOfWork.SaveChangesCalls);
        }
    }
}
