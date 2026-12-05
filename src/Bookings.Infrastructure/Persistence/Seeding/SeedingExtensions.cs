using Microsoft.Extensions.DependencyInjection;

namespace Bookings.Infrastructure.Persistence.Seeding
{
    public static class SeedingExtensions
    {
        public static Task SeedBookingsAsync(this IServiceProvider services, CancellationToken cancellationToken = default) {
            BookingsSeeder seeder = ActivatorUtilities.CreateInstance<BookingsSeeder>(services);
            return seeder.SeedAsync(cancellationToken);
        }
    }
}
