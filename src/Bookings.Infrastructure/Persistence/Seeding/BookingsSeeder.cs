using Bookings.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bookings.Infrastructure.Persistence.Seeding
{
    internal sealed class BookingsSeeder
    {
        private const string CancellationReason = "Cambio de planes";

        private readonly BookingsDbContext _context;
        private readonly TimeProvider _timeProvider;

        public BookingsSeeder(BookingsDbContext context, TimeProvider timeProvider) {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task SeedAsync(CancellationToken cancellationToken) {
            if (await _context.Bookings.AnyAsync(cancellationToken))
                return;

            DateTimeOffset now = _timeProvider.GetUtcNow();
            DateTimeOffset tomorrow = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero).AddDays(1);
            DateTimeOffset dayAfterTomorrow = tomorrow.AddDays(1);

            Booking confirmed = Create("Room-A", "Ana Pérez", "ana.perez@example.com", tomorrow.AddHours(10), tomorrow.AddHours(11), now);
            confirmed.Confirm(false, now);

            Booking overlapping = Create("Room-A", "Luis Gómez", "luis.gomez@example.com", tomorrow.AddHours(10).AddMinutes(30), tomorrow.AddHours(11).AddMinutes(30), now);

            Booking adjacent = Create("Room-A", "Marta Ruiz", "marta.ruiz@example.com", tomorrow.AddHours(11), tomorrow.AddHours(12), now);

            Booking cancelled = Create("Room-B", "Carlos Díaz", "carlos.diaz@example.com", dayAfterTomorrow.AddHours(9), dayAfterTomorrow.AddHours(10), now);
            cancelled.Cancel(CancellationReason, now);

            Booking[] bookings = [confirmed, overlapping, adjacent, cancelled];

            foreach (Booking booking in bookings)
                booking.ClearDomainEvents();

            _context.Bookings.AddRange(bookings);
            await _context.SaveChangesAsync(cancellationToken);
        }

        private static Booking Create(string resourceId, string customerName, string customerEmail, DateTimeOffset start, DateTimeOffset end, DateTimeOffset now) =>
            Booking.Create(
                ResourceId.Create(resourceId),
                Customer.Create(Name.Create(customerName), Email.Create(customerEmail)),
                DateRange.Create(start, end),
                now);
    }
}
