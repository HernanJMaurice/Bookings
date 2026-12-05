using Bookings.Application.Bookings.GetById;
using Bookings.Application.Bookings.GetList;
using Bookings.Application.Common;
using Bookings.Domain;
using Bookings.Domain.Abstractions;

namespace Bookings.Application.Abstractions
{
    public interface IBookingReadService
    {
        Task<BookingDetailsDto?> GetByIdAsync(BookingId id, CancellationToken cancellationToken);

        Task<PagedResult<BookingListItemDto>> ListAsync(Specification<Booking> filter, BookingSort sort, int page, int pageSize, CancellationToken cancellationToken);
    }
}
