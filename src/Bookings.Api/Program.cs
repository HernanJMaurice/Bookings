using Bookings.Api.Binding;
using Bookings.Api.Endpoints;
using Bookings.Api.Errors;
using Bookings.Api.Health;
using Bookings.Api.Json;
using Bookings.Api.Middleware;
using Bookings.Application;
using Bookings.Application.Abstractions;
using Bookings.Infrastructure;
using Bookings.Infrastructure.Persistence;
using Bookings.Infrastructure.Persistence.Seeding;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Consola con hora (UTC) y scopes: así cada línea muestra cuándo pasó y su CorrelationId
builder.Logging.AddSimpleConsole(options => {
    options.TimestampFormat = "HH:mm:ss.fff ";
    options.UseUtcTimestamp = true;
    options.IncludeScopes = true;
});

// ───────────── 1. Registro de servicios (DI) ─────────────

// Mediator: genera el registro de los handlers. Scoped porque usan el repositorio.
builder.Services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);

// Cada capa registra lo suyo
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Reloj real (en los tests se reemplaza por uno falso)
builder.Services.AddSingleton(TimeProvider.System);

// CorrelationId de la petición para Application (puerto ICorrelationContext): viaja dentro de los eventos de integración (§6.2, §7)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICorrelationContext, HttpCorrelationContext>();

// JSON: enums como texto ("Pending") y fechas obligatoriamente con offset
builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.SerializerOptions.Converters.Add(new StrictDateTimeOffsetConverter());
});

// Minimal APIs: lanzar BadHttpRequestException (JSON roto) también fuera de Development, para responder con ProblemDetails
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

// Errores → ProblemDetails
// Todo error lleva la extensión "code" (§7), también los que no pasan por GlobalExceptionHandler (404/405/415 de UseStatusCodePages)
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context => {
    if (!context.ProblemDetails.Extensions.ContainsKey("code"))
        context.ProblemDetails.Extensions["code"] = ApiErrorCodes.ForStatus(context.ProblemDetails.Status ?? context.HttpContext.Response.StatusCode);
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    // Las fechas de la query string (IsoDateTimeOffset) se muestran como texto date-time, no como objeto
    options.MapType<IsoDateTimeOffset>(() => new OpenApiSchema { Type = "string", Format = "date-time" });
    options.MapType<IsoDateTimeOffset?>(() => new OpenApiSchema { Type = "string", Format = "date-time", Nullable = true });
});

// CORS: orígenes permitidos desde appsettings
string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .WithExposedHeaders("Location", "X-Correlation-Id")));   // para que el frontal pueda leerlas

// Health checks (RabbitMQ se suma en F6)
builder.Services.AddHealthChecks()
    .AddDbContextCheck<BookingsDbContext>();

WebApplication app = builder.Build();

// ───────────── 2. Migraciones al arrancar (solo si la configuración lo activa) ─────────────
// Development y docker-compose: true. Producción: false, y se migra en el despliegue (script o bundle).
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup")) {
    using IServiceScope scope = app.Services.CreateScope();
    BookingsDbContext dbContext = scope.ServiceProvider.GetRequiredService<BookingsDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Configuration.GetValue<bool>("Database:SeedOnStartup")) {
    using IServiceScope scope = app.Services.CreateScope();
    await scope.ServiceProvider.SeedBookingsAsync();
}

// ───────────── 3. Pipeline HTTP (el orden importa) ─────────────
app.UseMiddleware<CorrelationIdMiddleware>(); // primero: así hasta los logs de errores llevan el CorrelationId
app.UseExceptionHandler();                    // atrapa todo lo que venga después y lo convierte en ProblemDetails
app.UseStatusCodePages();                     // errores sin cuerpo (404 de ruta, 405…) → ProblemDetails

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");

// ───────────── 4. Endpoints ─────────────
app.MapHealthChecks("/health", new HealthCheckOptions { ResponseWriter = HealthResponseWriter.WriteAsync });
app.MapBookingEndpoints();

app.Run();

// Los tests de integración usan WebApplicationFactory<Program>: con top-level statements la clase Program es interna.
public partial class Program { }
