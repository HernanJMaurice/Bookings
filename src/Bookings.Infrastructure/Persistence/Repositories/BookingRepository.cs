using Bookings.Domain;
using Bookings.Domain.Abstractions;
using Bookings.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bookings.Infrastructure.Persistence.Repositories
{
    internal sealed class BookingRepository : IBookingRepository
    {
        private readonly BookingsDbContext _context;

        public BookingRepository(BookingsDbContext context) {
            _context = context;
        }

        public Task<Booking?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default) =>
            _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == id, cancellationToken);

        public async Task AddAsync(Booking booking, CancellationToken cancellationToken = default) =>
            await _context.Bookings.AddAsync(booking, cancellationToken);

        public Task<bool> AnyAsync(Specification<Booking> specification, CancellationToken cancellationToken = default) =>
            _context.Bookings.AnyAsync(specification.ToExpression(), cancellationToken);
    }
}
