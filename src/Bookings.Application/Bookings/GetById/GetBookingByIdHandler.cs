using Bookings.Application.Abstractions;
using Bookings.Domain;
using Mediator;

namespace Bookings.Application.Bookings.GetById
{
    public sealed class GetBookingByIdHandler : IRequestHandler<GetBookingByIdQuery, BookingDetailsDto?>
    {
        private readonly IBookingReadService _readService;

        public GetBookingByIdHandler(IBookingReadService readService) {
            _readService = readService;
        }

        public async ValueTask<BookingDetailsDto?> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken) {
            BookingId bookingId = BookingId.Create(request.Id);

            return await _readService.GetByIdAsync(bookingId, cancellationToken);
        }
    }
}
