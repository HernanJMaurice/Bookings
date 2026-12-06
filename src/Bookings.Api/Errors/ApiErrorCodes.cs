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
        public const string NotFound = "request.not_found";
        public const string MethodNotAllowed = "request.method_not_allowed";
        public const string UnsupportedMediaType = "request.unsupported_media_type";
        public const string Failed = "request.failed";

        // Código para los errores que genera ASP.NET Core sin excepción (rutas inexistentes, método o Content-Type no admitidos).
        public static string ForStatus(int status) => status switch
        {
            StatusCodes.Status404NotFound => NotFound,
            StatusCodes.Status405MethodNotAllowed => MethodNotAllowed,
            StatusCodes.Status415UnsupportedMediaType => UnsupportedMediaType,
            >= 500 => Unexpected,
            _ => Failed
        };
    }
}
