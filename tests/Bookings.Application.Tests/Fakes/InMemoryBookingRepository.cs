using Bookings.Domain;
using Bookings.Domain.Abstractions;
using Bookings.Domain.Repositories;

namespace Bookings.Application.Tests.Fakes
{
    // Copia de Bookings.Domain.Tests (decisión 67). Repositorio falso en memoria: evalúa la Specification con IsSatisfiedBy.
    public sealed class InMemoryBookingRepository : IBookingRepository
    {
        private readonly List<Booking> _bookings = new List<Booking>();

        public InMemoryBookingRepository(params Booking[] bookings) {
            _bookings.AddRange(bookings);
        }

        public Task<Booking?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_bookings.FirstOrDefault(b => b.BookingId == id));

        public Task AddAsync(Booking booking, CancellationToken cancellationToken = default) {
            _bookings.Add(booking);
            return Task.CompletedTask;
        }

        public Task<bool> AnyAsync(Specification<Booking> specification, CancellationToken cancellationToken = default) =>
            Task.FromResult(_bookings.Any(specification.IsSatisfiedBy));
    }
}
