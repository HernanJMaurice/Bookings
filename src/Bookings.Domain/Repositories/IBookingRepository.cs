using Bookings.Domain.Abstractions;

namespace Bookings.Domain.Repositories
{
    public interface IBookingRepository
    {
        Task<Booking?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default);
        Task AddAsync(Booking booking, CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(Specification<Booking> specification, CancellationToken cancellationToken = default);
    }
}
