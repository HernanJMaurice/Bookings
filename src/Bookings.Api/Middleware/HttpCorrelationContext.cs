using Bookings.Application.Abstractions;

namespace Bookings.Api.Middleware
{
    // Adaptador de ICorrelationContext: devuelve el CorrelationId que el CorrelationIdMiddleware dejó en HttpContext.Items.
    // Fuera de una petición HTTP (por ejemplo, el seeder) no hay HttpContext: se usa uno nuevo, fijo para este scope.
    internal sealed class HttpCorrelationContext : ICorrelationContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _fallbackCorrelationId = Guid.NewGuid().ToString();

        public HttpCorrelationContext(IHttpContextAccessor httpContextAccessor) {
            _httpContextAccessor = httpContextAccessor;
        }

        public string CorrelationId =>
            _httpContextAccessor.HttpContext?.Items[CorrelationIdMiddleware.HeaderName] as string ?? _fallbackCorrelationId;
    }
}
