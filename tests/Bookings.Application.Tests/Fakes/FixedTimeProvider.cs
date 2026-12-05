namespace Bookings.Application.Tests.Fakes
{
    // Reloj fijo: GetUtcNow() siempre devuelve la misma hora (sin paquetes extra).
    public sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow) {
            _utcNow = utcNow.ToUniversalTime();
        }

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}
