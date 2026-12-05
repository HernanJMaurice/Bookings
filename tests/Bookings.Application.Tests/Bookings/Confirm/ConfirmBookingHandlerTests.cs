using Bookings.Application.Bookings.Confirm;
using Bookings.Application.Exceptions;
using Bookings.Application.Tests.Builders;
using Bookings.Application.Tests.Fakes;
using Bookings.Domain;
using Bookings.Domain.DomainExceptions;
using Bookings.Domain.Events;
using Bookings.Domain.Services;

namespace Bookings.Application.Tests.Bookings.Confirm
{
    public class ConfirmBookingHandlerTests
    {
        private static readonly DateTimeOffset Now = TestTime.Now.AddHours(1);

        private static ConfirmBookingHandler CreateHandler(InMemoryBookingRepository repository, FakeUnitOfWork unitOfWork) =>
            new ConfirmBookingHandler(
                repository,
                new BookingConfirmationService(repository),
                unitOfWork,
                new FixedTimeProvider(Now));

        // §9 obligatorio: sin solape
        [Fact]
        public async Task Handle_WithoutOverlap_ConfirmsAndSavesOnce() {
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Build();
            InMemoryBookingRepository repository = new InMemoryBookingRepository(booking);
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            ConfirmBookingHandler handler = CreateHandler(repository, unitOfWork);

            await handler.Handle(new ConfirmBookingCommand(booking.BookingId.Value), CancellationToken.None);

            Assert.Equal(BookingStatus.Confirmed, booking.Status);
            Assert.Equal(Now, booking.ConfirmedAt);
            Assert.Contains(booking.DomainEvents, e => e is BookingConfirmed);
            Assert.Equal(1, unitOfWork.SaveChangesCalls);
        }

        // §9 obligatorio: con solape
        [Fact]
        public async Task Handle_WithOverlap_ThrowsOverlapAndDoesNotChangeOrSave() {
            Booking existing = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Confirmed().Build();
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(10, 30, 11, 30).Build();
            InMemoryBookingRepository repository = new InMemoryBookingRepository(existing, booking);
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            ConfirmBookingHandler handler = CreateHandler(repository, unitOfWork);

            OverlapException ex = await Assert.ThrowsAsync<OverlapException>(
                () => handler.Handle(new ConfirmBookingCommand(booking.BookingId.Value), CancellationToken.None).AsTask());

            Assert.Equal(BookingErrors.Codes.Overlap, ex.Code);
            Assert.Equal(BookingStatus.Pending, booking.Status);
            Assert.Null(booking.ConfirmedAt);
            Assert.DoesNotContain(booking.DomainEvents, e => e is BookingConfirmed);
            Assert.Equal(0, unitOfWork.SaveChangesCalls);
        }

        // CA4: adyacente (intervalo semiabierto)
        [Fact]
        public async Task Handle_WithAdjacentConfirmed_Confirms() {
            Booking existing = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Confirmed().Build();
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(11, 0, 12, 0).Build();
            InMemoryBookingRepository repository = new InMemoryBookingRepository(existing, booking);
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            ConfirmBookingHandler handler = CreateHandler(repository, unitOfWork);

            await handler.Handle(new ConfirmBookingCommand(booking.BookingId.Value), CancellationToken.None);

            Assert.Equal(BookingStatus.Confirmed, booking.Status);
            Assert.Equal(1, unitOfWork.SaveChangesCalls);
        }

        [Fact]
        public async Task Handle_WhenBookingDoesNotExist_ThrowsNotFoundAndDoesNotSave() {
            InMemoryBookingRepository repository = new InMemoryBookingRepository();
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            ConfirmBookingHandler handler = CreateHandler(repository, unitOfWork);

            await Assert.ThrowsAsync<BookingNotFoundException>(
                () => handler.Handle(new ConfirmBookingCommand(Guid.NewGuid()), CancellationToken.None).AsTask());

            Assert.Equal(0, unitOfWork.SaveChangesCalls);
        }

        [Fact]
        public async Task Handle_WhenAlreadyConfirmed_ThrowsInvalidTransitionAndDoesNotSave() {
            Booking booking = new BookingBuilder().Confirmed().Build();
            InMemoryBookingRepository repository = new InMemoryBookingRepository(booking);
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            ConfirmBookingHandler handler = CreateHandler(repository, unitOfWork);

            InvalidTransitionException ex = await Assert.ThrowsAsync<InvalidTransitionException>(
                () => handler.Handle(new ConfirmBookingCommand(booking.BookingId.Value), CancellationToken.None).AsTask());

            Assert.Equal(BookingErrors.Codes.InvalidTransition, ex.Code);
            Assert.Equal(0, unitOfWork.SaveChangesCalls);
        }

        [Fact]
        public async Task Handle_WithEmptyGuid_ThrowsInvalidBookingIdAndDoesNotSave() {
            InMemoryBookingRepository repository = new InMemoryBookingRepository();
            FakeUnitOfWork unitOfWork = new FakeUnitOfWork();
            ConfirmBookingHandler handler = CreateHandler(repository, unitOfWork);

            await Assert.ThrowsAsync<InvalidBookingIdException>(
                () => handler.Handle(new ConfirmBookingCommand(Guid.Empty), CancellationToken.None).AsTask());

            Assert.Equal(0, unitOfWork.SaveChangesCalls);
        }
    }
}
