using Bookings.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookings.Infrastructure.Persistence.Configurations
{
    internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
    {
        public void Configure(EntityTypeBuilder<OutboxMessage> builder) {
            builder.ToTable("outbox_messages");

            builder.HasKey(m => m.EventId).HasName("pk_outbox_messages");
            builder.Property(m => m.EventId)
                .HasColumnName("event_id")
                .ValueGeneratedNever();

            builder.Property(m => m.MessageType)
                .HasColumnName("message_type")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(m => m.Message)
                .HasColumnName("message")
                .HasColumnType("jsonb")
                .IsRequired();

            builder.Property(m => m.CreatedAt).HasColumnName("created_at");
            builder.Property(m => m.ProcessedAt).HasColumnName("processed_at");
            builder.Property(m => m.RetryCount).HasColumnName("retry_count");
            builder.Property(m => m.LastError)
                .HasColumnName("last_error")
                .HasMaxLength(OutboxMessage.LastErrorMaxLength);
            builder.Property(m => m.NextAttemptAt).HasColumnName("next_attempt_at");

            builder.Property(m => m.CorrelationId)
                .HasColumnName("correlation_id")
                .HasMaxLength(64)
                .IsRequired();

            builder.HasIndex(m => m.CreatedAt)
                .HasDatabaseName("ix_outbox_messages_pending")
                .HasFilter("processed_at IS NULL");
        }
    }
}
