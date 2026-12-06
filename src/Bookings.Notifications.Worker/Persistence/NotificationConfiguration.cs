using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookings.Notifications.Worker.Persistence
{
    // Tabla notifications.notifications (snake_case, decisión 104).
    internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public const string UniqueEventIdIndex = "ux_notifications_event_id";

        public void Configure(EntityTypeBuilder<Notification> builder) {
            builder.ToTable("notifications");
            builder.HasKey(n => n.Id).HasName("pk_notifications");
            builder.Property(n => n.Id).HasColumnName("id").ValueGeneratedNever();

            // Idempotencia (CA11, decisión 97): la base garantiza una sola notificación por evento.
            builder.Property(n => n.EventId).HasColumnName("event_id");
            builder.HasIndex(n => n.EventId).IsUnique().HasDatabaseName(UniqueEventIdIndex);

            builder.Property(n => n.Type).HasColumnName("type").HasMaxLength(50).IsRequired();
            builder.Property(n => n.BookingId).HasColumnName("booking_id");
            builder.Property(n => n.ResourceId).HasColumnName("resource_id").HasMaxLength(25).IsRequired();
            builder.Property(n => n.CustomerEmail).HasColumnName("customer_email").HasMaxLength(254).IsRequired();
            builder.Property(n => n.Start).HasColumnName("start_utc");
            builder.Property(n => n.End).HasColumnName("end_utc");
            builder.Property(n => n.Reason).HasColumnName("reason").HasMaxLength(250);
            builder.Property(n => n.Message).HasColumnName("message").HasMaxLength(500).IsRequired();
            builder.Property(n => n.CorrelationId).HasColumnName("correlation_id").HasMaxLength(64).IsRequired();
            builder.Property(n => n.OccurredAtUtc).HasColumnName("occurred_at_utc");
            builder.Property(n => n.CreatedAtUtc).HasColumnName("created_at_utc");
        }
    }
}
