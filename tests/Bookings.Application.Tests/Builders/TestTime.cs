using Bookings.Domain;

namespace Bookings.Application.Tests.Builders
{
    // Copia de Bookings.Domain.Tests (decisión 67). Fechas fijas para que los tests no dependan del reloj real.
    public static class TestTime
    {
        // "Ahora" por defecto: 1 de diciembre a las 09:00 UTC.
        public static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

        // Una hora del día de las reservas (10 de diciembre, UTC).
        public static DateTimeOffset At(int hour, int minute = 0) =>
            new(2026, 12, 10, hour, minute, 0, TimeSpan.Zero);

        public static DateRange Range(int startHour, int startMinute, int endHour, int endMinute) =>
            DateRange.Create(At(startHour, startMinute), At(endHour, endMinute));
    }
}
