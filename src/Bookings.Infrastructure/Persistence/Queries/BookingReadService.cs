using Bookings.Application.Abstractions;
using Bookings.Application.Bookings.GetById;
using Bookings.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bookings.Infrastructure.Persistence.Queries
{
    internal sealed class BookingReadService : IBookingReadService
    {
        private readonly BookingsDbContext _context;

        public BookingReadService(BookingsDbContext context) {
            _context = context;
        }

        public Task<BookingDetailsDto?> GetByIdAsync(BookingId id, CancellationToken cancellationToken) =>
            _context.Bookings
                .AsNoTracking()
                .Where(b => b.BookingId == id)
                .Select(b => new BookingDetailsDto(
                    b.BookingId.Value,
                    b.ResourceId.Value,
                    b.Customer.Name.Value,
                    b.Customer.Email.Value,
                    b.DateRange.Start,
                    b.DateRange.End,
                    b.Status,
                    b.CancellationReason,
                    b.CreatedAt,
                    b.ConfirmedAt,
                    b.CancelledAt))
                .FirstOrDefaultAsync(cancellationToken);
    }
}
