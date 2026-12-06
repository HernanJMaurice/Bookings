using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bookings.Notifications.Worker.Persistence
{
    // Solo para "dotnet ef migrations add ..." en este proyecto (en ejecución se usa la configuración del host).
    internal sealed class NotificationsDbContextFactory : IDesignTimeDbContextFactory<NotificationsDbContext>
    {
        public NotificationsDbContext CreateDbContext(string[] args) {
            DbContextOptions<NotificationsDbContext> options = new DbContextOptionsBuilder<NotificationsDbContext>()
                .UseNpgsql("Host=localhost;Port=5432;Database=bookings;Username=bookings;Password=bookings",
                    npgsql => npgsql.MigrationsHistoryTable(NotificationsDbContext.MigrationsHistoryTable, NotificationsDbContext.Schema))
                .Options;

            return new NotificationsDbContext(options);
        }
    }
}
