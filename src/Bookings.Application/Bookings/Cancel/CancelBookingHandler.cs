using Bookings.Application.Abstractions;
using Bookings.Application.Exceptions;
using Bookings.Domain;
using Bookings.Domain.Repositories;
using Mediator;

namespace Bookings.Application.Bookings.Cancel
{
    public sealed class CancelBookingHandler : IRequestHandler<CancelBookingCommand>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public CancelBookingHandler(
            IBookingRepository bookingRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider) {
            _bookingRepository = bookingRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async ValueTask<Unit> Handle(CancelBookingCommand request, CancellationToken cancellationToken) {
            BookingId bookingId = BookingId.Create(request.Id);

            Booking booking = await _bookingRepository.GetByIdAsync(bookingId, cancellationToken)
                ?? throw new BookingNotFoundException();

            booking.Cancel(request.Reason, _timeProvider.GetUtcNow());

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
