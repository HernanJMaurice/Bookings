using Bookings.Domain;
using Bookings.Domain.DomainExceptions;
using FluentValidation;

namespace Bookings.Application.Bookings.Create
{
    public sealed class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
    {
        public CreateBookingCommandValidator(TimeProvider timeProvider) {
            RuleFor(x => x.ResourceId)
                .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length <= ResourceId.MaxLength)
                .WithMessage(BookingErrors.InvalidResource.Message)
                .WithErrorCode(BookingErrors.Codes.InvalidResource);

            RuleFor(x => x.CustomerName)
                .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length <= Name.MaxLength)
                .WithMessage(BookingErrors.InvalidName.Message)
                .WithErrorCode(BookingErrors.Codes.InvalidName);

            RuleFor(x => x.CustomerEmail)
                .Cascade(CascadeMode.Stop)
                .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length <= Email.MaxLength)
                .WithMessage(BookingErrors.InvalidEmail.Message)
                .WithErrorCode(BookingErrors.Codes.InvalidEmail)
                .EmailAddress()
                .WithMessage(BookingErrors.InvalidEmail.Message)
                .WithErrorCode(BookingErrors.Codes.InvalidEmail);

            RuleFor(x => x.Start)
                .Must(start => start > timeProvider.GetUtcNow())
                .WithMessage(BookingErrors.StartInPast.Message)
                .WithErrorCode(BookingErrors.Codes.StartInPast);

            RuleFor(x => x.End)
                .Must((command, end) => end > command.Start)
                .WithMessage(BookingErrors.InvalidDateRange.Message)
                .WithErrorCode(BookingErrors.Codes.InvalidDateRange);
        }
    }
}
