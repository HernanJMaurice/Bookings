namespace Bookings.Api.Errors
{
    // Códigos de error que genera la propia Api (los de reglas de negocio están en BookingErrors.Codes).
    public static class ApiErrorCodes
    {
        public const string Validation = "validation";
        public const string InvalidBody = "request.invalid_body";
        public const string InvalidQuery = "request.invalid_query";
        public const string Unexpected = "unexpected";
        public const string BookingNotFound = "booking.not_found";
        public const string ConcurrencyConflict = "booking.concurrency_conflict";
    }
}
