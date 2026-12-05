using Bookings.Application.Abstractions;
using Bookings.Application.Bookings.GetById;
using Bookings.Application.Bookings.GetList;
using Bookings.Application.Common;
using Bookings.Domain;
using Bookings.Domain.Abstractions;
using Bookings.Domain.DomainExceptions;

namespace Bookings.Application.Tests.Bookings.GetById
{
    public class GetBookingByIdHandlerTests
    {
        // Puerto de lectura falso: devuelve lo que se le configura y apunta con qué id lo llamaron.
        private sealed class FakeBookingReadService : IBookingReadService
        {
            private readonly BookingDetailsDto? _result;

            public FakeBookingReadService(BookingDetailsDto? result) {
                _result = result;
            }

            public int Calls { get; private set; }
            public BookingId? LastId { get; private set; }

            public Task<BookingDetailsDto?> GetByIdAsync(BookingId id, CancellationToken cancellationToken) {
                Calls++;
                LastId = id;
                return Task.FromResult(_result);
            }

            // No lo usan estos tests (es del listado, F2).
            public Task<PagedResult<BookingListItemDto>> ListAsync(Specification<Booking> filter, BookingSort sort, int page, int pageSize, CancellationToken cancellationToken) =>
                throw new NotImplementedException();
        }

        private static BookingDetailsDto SampleDto(Guid id) => new BookingDetailsDto(
            id,
            "Room-A",
            "Ana Pérez",
            "ana@example.com",
            new DateTimeOffset(2027, 1, 15, 9, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2027, 1, 15, 10, 0, 0, TimeSpan.Zero),
            BookingStatus.Pending,
            null,
            new DateTimeOffset(2026, 12, 5, 12, 0, 0, TimeSpan.Zero),
            null,
            null);

        [Fact]
        public async Task Handle_WhenBookingExists_ReturnsItsDetails() {
            Guid id = Guid.NewGuid();
            BookingDetailsDto expected = SampleDto(id);
            FakeBookingReadService readService = new FakeBookingReadService(expected);
            GetBookingByIdHandler handler = new GetBookingByIdHandler(readService);

            BookingDetailsDto? result = await handler.Handle(new GetBookingByIdQuery(id), CancellationToken.None);

            Assert.Equal(expected, result);
        }

        [Fact]
        public async Task Handle_WhenBookingDoesNotExist_ReturnsNull() {
            FakeBookingReadService readService = new FakeBookingReadService(null);
            GetBookingByIdHandler handler = new GetBookingByIdHandler(readService);

            BookingDetailsDto? result = await handler.Handle(new GetBookingByIdQuery(Guid.NewGuid()), CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task Handle_PassesTheRequestedIdToTheReadService() {
            Guid id = Guid.NewGuid();
            FakeBookingReadService readService = new FakeBookingReadService(null);
            GetBookingByIdHandler handler = new GetBookingByIdHandler(readService);

            await handler.Handle(new GetBookingByIdQuery(id), CancellationToken.None);

            Assert.Equal(1, readService.Calls);
            Assert.Equal(BookingId.Create(id), readService.LastId);
        }

        [Fact]
        public async Task Handle_WithEmptyGuid_ThrowsInvalidBookingIdAndDoesNotQuery() {
            FakeBookingReadService readService = new FakeBookingReadService(null);
            GetBookingByIdHandler handler = new GetBookingByIdHandler(readService);

            InvalidBookingIdException ex = await Assert.ThrowsAsync<InvalidBookingIdException>(
                () => handler.Handle(new GetBookingByIdQuery(Guid.Empty), CancellationToken.None).AsTask());

            Assert.Equal(BookingErrors.Codes.InvalidId, ex.Code);
            Assert.Equal(0, readService.Calls);
        }
    }
}
