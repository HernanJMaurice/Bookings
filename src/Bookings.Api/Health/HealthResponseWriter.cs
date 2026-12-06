using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace Bookings.Api.Health
{
    // /health en JSON con el estado de cada check (base de datos, RabbitMQ…), no solo una palabra.
    // Sirve para diagnosticar y para el README; el código HTTP sigue siendo 200 (Healthy/Degraded) o 503 (Unhealthy).
    internal static class HealthResponseWriter
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true };

        public static Task WriteAsync(HttpContext context, HealthReport report) {
            context.Response.ContentType = "application/json";

            Dictionary<string, object?> checks = report.Entries.ToDictionary(
                entry => entry.Key,
                entry => (object?)new {
                    status = entry.Value.Status.ToString(),
                    description = entry.Value.Description,
                    durationMs = Math.Round(entry.Value.Duration.TotalMilliseconds),
                    tags = entry.Value.Tags
                });

            object body = new {
                status = report.Status.ToString(),
                totalDurationMs = Math.Round(report.TotalDuration.TotalMilliseconds),
                checks
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(body, Options));
        }
    }
}
