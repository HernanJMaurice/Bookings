using Bookings.Domain;
using Bookings.Domain.DomainExceptions;
using FluentValidation;

namespace Bookings.Application.Bookings.Cancel
{
    public sealed class CancelBookingCommandValidator : AbstractValidator<CancelBookingCommand>
    {
        public CancelBookingCommandValidator() {
            // El motivo es opcional: null o en blanco es válido (el dominio lo guarda como null).
            // La longitud se mide después del Trim, igual que en el dominio.
            RuleFor(x => x.Reason)
                .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length <= Booking.CancellationReasonMaxLength)
                .WithMessage(BookingErrors.InvalidCancellationReason.Message)
                .WithErrorCode(BookingErrors.Codes.InvalidCancellationReason);
        }
    }
}
