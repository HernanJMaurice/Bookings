using Bookings.Application.Abstractions;
using Bookings.Application.Exceptions;
using Bookings.Domain;
using Bookings.Domain.Repositories;
using Bookings.Domain.Services;
using Mediator;

namespace Bookings.Application.Bookings.Confirm
{
    public sealed class ConfirmBookingHandler : IRequestHandler<ConfirmBookingCommand>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly BookingConfirmationService _confirmationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public ConfirmBookingHandler(
            IBookingRepository bookingRepository,
            BookingConfirmationService confirmationService,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider) {
            _bookingRepository = bookingRepository;
            _confirmationService = confirmationService;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async ValueTask<Unit> Handle(ConfirmBookingCommand request, CancellationToken cancellationToken) {
            BookingId bookingId = BookingId.Create(request.Id);

            Booking booking = await _bookingRepository.GetByIdAsync(bookingId, cancellationToken)
                ?? throw new BookingNotFoundException();

            await _confirmationService.ConfirmAsync(booking, _timeProvider.GetUtcNow(), cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
