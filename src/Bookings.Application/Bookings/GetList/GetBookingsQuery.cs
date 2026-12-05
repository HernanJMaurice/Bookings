using Bookings.Application.Common;
using Mediator;

namespace Bookings.Application.Bookings.GetList
{
    public sealed record GetBookingsQuery(
        string? ResourceId,
        DateTimeOffset? From,
        DateTimeOffset? To,
        int Page,
        int PageSize,
        string? Sort) : IRequest<PagedResult<BookingListItemDto>>
    {
        public const int DefaultPage = 1;
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 100;
    }
}
