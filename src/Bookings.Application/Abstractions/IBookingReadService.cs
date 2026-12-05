using Bookings.Application.Bookings.GetById;
using Bookings.Domain;

namespace Bookings.Application.Abstractions
{
    public interface IBookingReadService
    {
        Task<BookingDetailsDto?> GetByIdAsync(BookingId id, CancellationToken cancellationToken);
    }
}
