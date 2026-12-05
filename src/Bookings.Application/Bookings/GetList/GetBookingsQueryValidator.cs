using Bookings.Domain;
using Bookings.Domain.DomainExceptions;
using FluentValidation;

namespace Bookings.Application.Bookings.GetList
{
    public sealed class GetBookingsQueryValidator : AbstractValidator<GetBookingsQuery>
    {
        public GetBookingsQueryValidator() {
            RuleFor(x => x.ResourceId)
                .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length <= ResourceId.MaxLength)
                .WithMessage(GetBookingsErrors.Messages.InvalidResource)
                .WithErrorCode(BookingErrors.Codes.InvalidResource);

            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1)
                .WithMessage(GetBookingsErrors.Messages.InvalidPage)
                .WithErrorCode(GetBookingsErrors.Codes.InvalidPage);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, GetBookingsQuery.MaxPageSize)
                .WithMessage(GetBookingsErrors.Messages.InvalidPageSize)
                .WithErrorCode(GetBookingsErrors.Codes.InvalidPageSize);

            RuleFor(x => x.Sort)
                .Must(sort => BookingSort.TryParse(sort, out _))
                .WithMessage(GetBookingsErrors.Messages.InvalidSort)
                .WithErrorCode(GetBookingsErrors.Codes.InvalidSort);

            RuleFor(x => x.From)
                .Must((query, from) => from is null || query.To is null || from <= query.To)
                .WithMessage(GetBookingsErrors.Messages.InvalidDateRange)
                .WithErrorCode(GetBookingsErrors.Codes.InvalidDateRange);
        }
    }
}
