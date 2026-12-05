using Bookings.Application.Abstractions;
using Bookings.Domain;
using Bookings.Domain.Repositories;
using Mediator;

namespace Bookings.Application.Bookings.Create
{
    public sealed class CreateBookingHandler : IRequestHandler<CreateBookingCommand, Guid>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public CreateBookingHandler(IBookingRepository bookingRepository, IUnitOfWork unitOfWork, TimeProvider timeProvider) {
            _bookingRepository = bookingRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async ValueTask<Guid> Handle(CreateBookingCommand request, CancellationToken cancellationToken) {
            Booking booking = Booking.Create(
                ResourceId.Create(request.ResourceId),
                Customer.Create(Name.Create(request.CustomerName), Email.Create(request.CustomerEmail)),
                DateRange.Create(request.Start, request.End),
                _timeProvider.GetUtcNow());

            await _bookingRepository.AddAsync(booking, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return booking.BookingId.Value;
        }
    }
}
