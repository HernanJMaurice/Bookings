using Bookings.Application.Abstractions;
using Bookings.Application.Common;
using Bookings.Domain;
using Bookings.Domain.Specifications;
using Mediator;

namespace Bookings.Application.Bookings.GetList
{
    public sealed class GetBookingsHandler : IRequestHandler<GetBookingsQuery, PagedResult<BookingListItemDto>>
    {
        private readonly IBookingReadService _readService;

        public GetBookingsHandler(IBookingReadService readService) {
            _readService = readService;
        }

        public async ValueTask<PagedResult<BookingListItemDto>> Handle(GetBookingsQuery request, CancellationToken cancellationToken) {
            ResourceId? resourceId = string.IsNullOrWhiteSpace(request.ResourceId)
                ? null
                : ResourceId.Create(request.ResourceId);

            BookingsInRangeSpec filter = new BookingsInRangeSpec(resourceId, request.From, request.To);

            if (!BookingSort.TryParse(request.Sort, out BookingSort? sort))
                throw new InvalidOperationException($"El orden '{request.Sort}' no se validó antes de llegar al handler.");

            return await _readService.ListAsync(filter, sort, request.Page, request.PageSize, cancellationToken);
        }
    }
}
