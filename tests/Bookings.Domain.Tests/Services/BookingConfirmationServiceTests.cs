using Bookings.Domain.DomainExceptions;
using Bookings.Domain.Services;
using Bookings.Domain.Tests.Builders;
using Bookings.Domain.Tests.Fakes;

namespace Bookings.Domain.Tests.Services
{
    public class BookingConfirmationServiceTests
    {
        [Fact]
        public async Task ConfirmAsync_WithoutOtherBookings_Confirms() {
            Booking booking = new BookingBuilder().Build();
            BookingConfirmationService service = new BookingConfirmationService(new InMemoryBookingRepository(booking));

            await service.ConfirmAsync(booking, TestTime.Now);

            Assert.Equal(BookingStatus.Confirmed, booking.Status);
        }

        [Fact]
        public async Task ConfirmAsync_WithConfirmedOverlapping_ThrowsOverlap() {
            Booking existing = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Confirmed().Build();
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(10, 30, 11, 30).Build();
            BookingConfirmationService service = new BookingConfirmationService(new InMemoryBookingRepository(existing, booking));

            OverlapException ex = await Assert.ThrowsAsync<OverlapException>(() => service.ConfirmAsync(booking, TestTime.Now));

            Assert.Equal(BookingErrors.Codes.Overlap, ex.Code);
            Assert.Equal(BookingStatus.Pending, booking.Status);
        }

        [Fact]
        public async Task ConfirmAsync_WithConfirmedAdjacent_Confirms() {
            Booking existing = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Confirmed().Build();
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(11, 0, 12, 0).Build();
            BookingConfirmationService service = new BookingConfirmationService(new InMemoryBookingRepository(existing, booking));

            await service.ConfirmAsync(booking, TestTime.Now);

            Assert.Equal(BookingStatus.Confirmed, booking.Status);
        }

        [Fact]
        public async Task ConfirmAsync_WithPendingOverlapping_Confirms() {
            Booking otherPending = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Build();
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(10, 30, 11, 30).Build();
            BookingConfirmationService service = new BookingConfirmationService(new InMemoryBookingRepository(otherPending, booking));

            await service.ConfirmAsync(booking, TestTime.Now);

            Assert.Equal(BookingStatus.Confirmed, booking.Status);
        }

        [Fact]
        public void Constructor_WithNullRepository_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() => new BookingConfirmationService(null!));
        }

        [Fact]
        public async Task ConfirmAsync_WithNullBooking_ThrowsArgumentNull() {
            BookingConfirmationService service = new BookingConfirmationService(new InMemoryBookingRepository());

            await Assert.ThrowsAsync<ArgumentNullException>(() => service.ConfirmAsync(null!, TestTime.Now));
        }
    }
}
