using Bookings.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookings.Infrastructure.Persistence.Configurations
{
    public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder) {
            builder.ToTable("bookings");
            builder.HasKey(b => b.BookingId).HasName("pk_bookings");

            builder.Property(b => b.BookingId)
                .HasColumnName("id")
                .HasConversion(id => id.Value, value => BookingId.Create(value))
                .ValueGeneratedNever();

            builder.Property(b => b.ResourceId)
                .HasColumnName("resource_id")
                .HasConversion(r => r.Value, value => ResourceId.Create(value))
                .HasMaxLength(ResourceId.MaxLength)
                .IsRequired();

            builder.OwnsOne(b => b.Customer, customer => {
                customer.Property(c => c.Name)
                    .HasColumnName("customer_name")
                    .HasConversion(n => n.Value, value => Name.Create(value))
                    .HasMaxLength(Name.MaxLength)
                    .IsRequired();

                customer.Property(c => c.Email)
                    .HasColumnName("customer_email")
                    .HasConversion(e => e.Value, value => Email.Create(value))
                    .HasMaxLength(Email.MaxLength)
                    .IsRequired();
            });
            builder.Navigation(b => b.Customer).IsRequired();

            builder.OwnsOne(b => b.DateRange, range => {
                range.Property(r => r.Start).HasColumnName("start_utc").IsRequired();
                range.Property(r => r.End).HasColumnName("end_utc").IsRequired();
            });
            builder.Navigation(b => b.DateRange).IsRequired();

            builder.Property(b => b.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(b => b.CancellationReason)
                .HasColumnName("cancellation_reason")
                .HasMaxLength(Booking.CancellationReasonMaxLength);
            builder.Property(b => b.CreatedAt).HasColumnName("created_at");
            builder.Property(b => b.ConfirmedAt).HasColumnName("confirmed_at");
            builder.Property(b => b.CancelledAt).HasColumnName("cancelled_at");

            // Token de concurrencia: propiedad "shadow" que Npgsql mapea a la columna de sistema xmin.
            builder.Property<uint>("Version").IsRowVersion();

            builder.Ignore(b => b.DomainEvents);
        }
    }
}
