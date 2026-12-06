using Bookings.Application.Abstractions;
using Bookings.Domain.Repositories;
using Bookings.Infrastructure.Messaging;
using Bookings.Infrastructure.Outbox;
using Bookings.Infrastructure.Persistence;
using Bookings.Infrastructure.Persistence.Queries;
using Bookings.Infrastructure.Persistence.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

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

            // RabbitMQ con MassTransit (decisión 92). La Api solo PUBLICA: no hay consumidores ni colas propias.
            // MassTransit registra además su propio health check ("masstransit-bus").
            RabbitMqOptions rabbitMq = new RabbitMqOptions
            {
                Host = RequiredSetting(configuration, "Host"),
                Port = int.TryParse(configuration[$"{RabbitMqOptions.SectionName}:Port"], out int port) ? port : 5672,
                VirtualHost = configuration[$"{RabbitMqOptions.SectionName}:VirtualHost"] ?? "/",
                Username = RequiredSetting(configuration, "Username"),
                Password = RequiredSetting(configuration, "Password")
            };

            services.AddMassTransit(bus => {
                bus.UsingRabbitMq((context, rabbit) => {
                    rabbit.Host(rabbitMq.Host, (ushort)rabbitMq.Port, rabbitMq.VirtualHost, host => {
                        host.Username(rabbitMq.Username);
                        host.Password(rabbitMq.Password);
                    });
                });
            });

            // /health (§7): ¿RabbitMQ responde? (el check "masstransit-bus" no lo detecta en una Api que solo publica; decisión 111)
            services.AddHealthChecks()
                .AddCheck("rabbitmq", new RabbitMqHealthCheck(rabbitMq.Host, rabbitMq.Port), HealthStatus.Unhealthy, ["ready"]);

            // Publicador de la Outbox en segundo plano (decisiones 98 y 107–110).
            services.AddHostedService<OutboxPublisher>();

            return services;
        }

        private static string RequiredSetting(IConfiguration configuration, string key) =>
            configuration[$"{RabbitMqOptions.SectionName}:{key}"]
            ?? throw new InvalidOperationException($"Falta '{RabbitMqOptions.SectionName}:{key}' en la configuración.");
    }
}
