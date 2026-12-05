namespace Bookings.Domain.DomainExceptions
{
    public static class BookingErrors
    {
        public static class Codes
        {
            public const string InvalidCancellationReason = "booking.invalid_cancellation_reason";
            public const string InvalidId = "booking.invalid_id";
            public const string InvalidDateRange = "booking.invalid_date_range";
            public const string InvalidEmail = "booking.invalid_email";
            public const string InvalidName = "booking.invalid_name";
            public const string InvalidResource = "booking.invalid_resource";
            public const string InvalidTransition = "booking.invalid_transition";
            public const string Overlap = "booking.overlap";
            public const string StartInPast = "booking.start_in_past";
        }

        public static readonly DomainError InvalidCancellationReason = new(Codes.InvalidCancellationReason, $"El motivo de cancelación debe tener como máximo {Booking.CancellationReasonMaxLength} caracteres");
        public static readonly DomainError InvalidId = new(Codes.InvalidId, "El identificador de la reserva no es válido");
        public static readonly DomainError InvalidDateRange = new(Codes.InvalidDateRange, "La fecha de fin debe ser posterior a la fecha de inicio");
        public static readonly DomainError InvalidEmail = new(Codes.InvalidEmail, $"El email es obligatorio, debe tener un formato válido y como máximo {Email.MaxLength} caracteres");
        public static readonly DomainError InvalidName = new(Codes.InvalidName, $"El nombre es obligatorio y debe tener como máximo {Name.MaxLength} caracteres");
        public static readonly DomainError InvalidResource = new(Codes.InvalidResource, $"El recurso es obligatorio y debe tener como máximo {ResourceId.MaxLength} caracteres");
        public static readonly DomainError InvalidTransition = new(Codes.InvalidTransition, "La reserva no admite este cambio de estado");
        public static readonly DomainError Overlap = new(Codes.Overlap, "El recurso ya tiene una reserva confirmada que se solapa con estas fechas");
        public static readonly DomainError StartInPast = new(Codes.StartInPast, "La fecha de inicio debe ser posterior a la fecha y hora actuales");
    }
}
