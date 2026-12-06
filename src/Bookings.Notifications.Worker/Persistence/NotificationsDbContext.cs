using Microsoft.EntityFrameworkCore;

namespace Bookings.Notifications.Worker.Persistence
{
    // Base propia del Worker (§6.4: "su propia tabla/esquema Notifications"): esquema "notifications" en el mismo PostgreSQL.
    public sealed class NotificationsDbContext : DbContext
    {
        public const string Schema = "notifications";
        public const string MigrationsHistoryTable = "__ef_migrations_history";

        public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options) : base(options) { }

        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.HasDefaultSchema(Schema);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationsDbContext).Assembly);
        }
    }
}
