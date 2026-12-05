using Bookings.Domain.Repositories;
using Bookings.Domain.Specifications;

namespace Bookings.Domain.Services
{
    public sealed class BookingConfirmationService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingConfirmationService(IBookingRepository bookingRepository) {
            ArgumentNullException.ThrowIfNull(bookingRepository);
            _bookingRepository = bookingRepository;
        }

        public async Task ConfirmAsync(Booking booking, DateTimeOffset now, CancellationToken cancellationToken = default) {
            ArgumentNullException.ThrowIfNull(booking);

            ConfirmedOverlappingBookingSpec spec = new ConfirmedOverlappingBookingSpec(booking.ResourceId, booking.DateRange, booking.BookingId);
            bool hasOverlap = await _bookingRepository.AnyAsync(spec, cancellationToken);

            booking.Confirm(hasOverlap, now);
        }
    }
}
