using Bookings.Application.Abstractions;

namespace Bookings.Infrastructure.Persistence
{
    internal sealed class UnitOfWork : IUnitOfWork
    {
        private readonly BookingsDbContext _context;

        public UnitOfWork(BookingsDbContext context) {
            _context = context;
        }

        public async Task SaveChangesAsync(CancellationToken ct) {
            await _context.SaveChangesAsync(ct);
        }
    }
}
