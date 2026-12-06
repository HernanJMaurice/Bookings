using Bookings.Application.Abstractions;
using Bookings.Domain.Repositories;
using Bookings.Infrastructure.Outbox;
using Bookings.Infrastructure.Persistence;
using Bookings.Infrastructure.Persistence.Queries;
using Bookings.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bookings.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
            string connectionString = configuration.GetConnectionString("Bookings")
                ?? throw new InvalidOperationException("Falta la cadena de conexión 'Bookings' en la configuración.");

            services.AddDbContext<BookingsDbContext>(options => options.UseNpgsql(
                connectionString,
                npgsql => npgsql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(2), errorCodesToAdd: null)));

            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBookingReadService, BookingReadService>();
            services.AddScoped<IIntegrationEventOutbox, IntegrationEventOutbox>();

            return services;
        }
    }
}
