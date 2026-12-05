namespace Bookings.Api.Middleware
{
    // Lee (o genera) X-Correlation-Id, lo devuelve en la respuesta y lo añade a todos los logs de la petición.
    public sealed class CorrelationIdMiddleware
    {
        public const string HeaderName = "X-Correlation-Id";
        private const int MaxLength = 64;

        private readonly RequestDelegate _next;
        private readonly ILogger<CorrelationIdMiddleware> _logger;

        public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger) {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context) {
            string? received = context.Request.Headers[HeaderName].FirstOrDefault();

            string correlationId = string.IsNullOrWhiteSpace(received) || received.Length > MaxLength
                ? Guid.NewGuid().ToString()
                : received;

            context.Items[HeaderName] = correlationId;
            // OnStarting: se añade justo antes de enviar la respuesta, así no se pierde si el manejador de errores limpia la respuesta
            context.Response.OnStarting(() => {
                context.Response.Headers[HeaderName] = correlationId;
                return Task.CompletedTask;
            });

            using (_logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId })) {
                await _next(context);
            }
        }
    }
}
