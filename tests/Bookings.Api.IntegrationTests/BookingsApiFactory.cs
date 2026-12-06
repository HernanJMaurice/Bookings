using MassTransit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Testcontainers.PostgreSql;

namespace Bookings.Api.IntegrationTests
{
    // La Api completa en memoria (WebApplicationFactory) con (decisión 114):
    //  - PostgreSQL real en un contenedor (Testcontainers), con las migraciones aplicadas al arrancar;
    //  - RabbitMQ reemplazado por el bus en memoria del test harness de MassTransit, que registra lo que se publica.
    // Necesita Docker en marcha. Un contenedor por clase de test (IClassFixture).
    public sealed class BookingsApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16").Build();

        public Task InitializeAsync() => _postgres.StartAsync();

        async Task IAsyncLifetime.DisposeAsync() {
            await DisposeAsync();
            await _postgres.DisposeAsync();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder) {
            // Entorno propio: no se cargan los appsettings de desarrollo; todo lo que la Api necesita va acá.
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:Bookings", _postgres.GetConnectionString());
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("Database:SeedOnStartup", "false");
            // Obligatorios en la configuración, pero no se usan: el harness reemplaza el transporte de RabbitMQ.
            builder.UseSetting("RabbitMq:Host", "localhost");
            builder.UseSetting("RabbitMq:Username", "test");
            builder.UseSetting("RabbitMq:Password", "test");

            builder.ConfigureTestServices(services => services.AddMassTransitTestHarness(bus =>
                // Inactividad > intervalo del publicador de la Outbox (2 s): si no, el harness podría dar "no se publicó" antes de que publique.
                bus.SetTestTimeouts(testTimeout: TimeSpan.FromSeconds(30), testInactivityTimeout: TimeSpan.FromSeconds(5))));
        }
    }
}
