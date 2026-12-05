namespace Bookings.Application.Exceptions
{
    public sealed class ConcurrencyConflictException : Exception
    {
        public ConcurrencyConflictException(Exception innerException)
            : base("La reserva fue modificada por otra petición. Vuelve a cargarla e inténtalo de nuevo.", innerException) { }
    }
}
