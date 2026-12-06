using Bookings.Notifications.Worker.Consumers;
using Bookings.Notifications.Worker.Notifications;
using Bookings.Notifications.Worker.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// ───────────── Logs estructurados (§6.4): consola JSON con scopes (CorrelationId, EventId, BookingId) ─────────────
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options => {
    options.IncludeScopes = true;
    options.UseUtcTimestamp = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
    options.JsonWriterOptions = new JsonWriterOptions { Indented = false };
});

// ───────────── Base propia: esquema notifications (§6.4; decisiones 101 y 112) ─────────────
string connectionString = builder.Configuration.GetConnectionString("Notifications")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'Notifications' en la configuración.");

builder.Services.AddDbContext<NotificationsDbContext>(options => options.UseNpgsql(
    connectionString,
    npgsql => npgsql.MigrationsHistoryTable(NotificationsDbContext.MigrationsHistoryTable, NotificationsDbContext.Schema)));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<NotificationRecorder>();

// ───────────── RabbitMQ con MassTransit (decisiones 92, 95 y 103) ─────────────
string rabbitHost = RequiredSetting("RabbitMq:Host");
ushort rabbitPort = ushort.TryParse(builder.Configuration["RabbitMq:Port"], out ushort port) ? port : (ushort)5672;
string rabbitVirtualHost = builder.Configuration["RabbitMq:VirtualHost"] ?? "/";
string rabbitUsername = RequiredSetting("RabbitMq:Username");
string rabbitPassword = RequiredSetting("RabbitMq:Password");

builder.Services.AddMassTransit(bus => {
    // Colas con nombre propio: notifications-booking-confirmed y notifications-booking-cancelled
    // (y sus colas de error *_error, que crea MassTransit).
    bus.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("notifications", false));

    bus.AddConsumer<BookingConfirmedConsumer>();
    bus.AddConsumer<BookingCancelledConsumer>();

    bus.UsingRabbitMq((context, rabbit) => {
        rabbit.Host(rabbitHost, rabbitPort, rabbitVirtualHost, host => {
            host.Username(rabbitUsername);
            host.Password(rabbitPassword);
        });

        // 3 reintentos con intervalos (decisión 95); si sigue fallando, el mensaje va a la cola <cola>_error (DLQ, §6.4).
        rabbit.UseMessageRetry(retry => retry.Intervals(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10)));

        rabbit.ConfigureEndpoints(context);
    });
});

IHost host = builder.Build();

// ───────────── Migraciones al arrancar (decisión 113) ─────────────
if (builder.Configuration.GetValue<bool>("Database:MigrateOnStartup")) {
    using IServiceScope scope = host.Services.CreateScope();
    NotificationsDbContext dbContext = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
    await dbContext.Database.MigrateAsync();
}

await host.RunAsync();

string RequiredSetting(string key) =>
    builder.Configuration[key] ?? throw new InvalidOperationException($"Falta '{key}' en la configuración.");
