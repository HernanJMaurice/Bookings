namespace Bookings.Application.Exceptions
{
    public sealed class BookingNotFoundException : Exception
    {
        public BookingNotFoundException() : base("La reserva no existe") { }
    }
}
