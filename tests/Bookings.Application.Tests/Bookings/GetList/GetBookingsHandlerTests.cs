using Bookings.Application.Abstractions;
using Bookings.Application.Bookings.GetById;
using Bookings.Application.Bookings.GetList;
using Bookings.Application.Common;
using Bookings.Application.Tests.Builders;
using Bookings.Domain;
using Bookings.Domain.Abstractions;

namespace Bookings.Application.Tests.Bookings.GetList
{
    public class GetBookingsHandlerTests
    {
        // Puerto de lectura falso: guarda lo que recibe y devuelve una página vacía.
        private sealed class FakeBookingReadService : IBookingReadService
        {
            public int ListCalls { get; private set; }
            public Specification<Booking>? LastFilter { get; private set; }
            public BookingSort? LastSort { get; private set; }
            public int LastPage { get; private set; }
            public int LastPageSize { get; private set; }

            public Task<BookingDetailsDto?> GetByIdAsync(BookingId id, CancellationToken cancellationToken) =>
                throw new NotImplementedException();

            public Task<PagedResult<BookingListItemDto>> ListAsync(Specification<Booking> filter, BookingSort sort, int page, int pageSize, CancellationToken cancellationToken) {
                ListCalls++;
                LastFilter = filter;
                LastSort = sort;
                LastPage = page;
                LastPageSize = pageSize;
                return Task.FromResult(new PagedResult<BookingListItemDto>(Array.Empty<BookingListItemDto>(), page, pageSize, 0));
            }
        }

        private static GetBookingsQuery Query(string? resourceId = null, DateTimeOffset? from = null, DateTimeOffset? to = null, string? sort = null) =>
            new GetBookingsQuery(resourceId, from, to, 2, 10, sort);

        [Fact]
        public async Task Handle_PassesPageAndPageSizeAndReturnsThePortResult() {
            FakeBookingReadService readService = new FakeBookingReadService();
            GetBookingsHandler handler = new GetBookingsHandler(readService);

            PagedResult<BookingListItemDto> result = await handler.Handle(Query(), CancellationToken.None);

            Assert.Equal(1, readService.ListCalls);
            Assert.Equal(2, readService.LastPage);
            Assert.Equal(10, readService.LastPageSize);
            Assert.Equal(2, result.Page);
            Assert.Equal(10, result.PageSize);
        }

        [Fact]
        public async Task Handle_WithoutSort_UsesDefaultStartAscending() {
            FakeBookingReadService readService = new FakeBookingReadService();
            GetBookingsHandler handler = new GetBookingsHandler(readService);

            await handler.Handle(Query(sort: null), CancellationToken.None);

            Assert.Equal(BookingSort.Default, readService.LastSort);
        }

        [Fact]
        public async Task Handle_WithSort_PassesTheParsedSort() {
            FakeBookingReadService readService = new FakeBookingReadService();
            GetBookingsHandler handler = new GetBookingsHandler(readService);

            await handler.Handle(Query(sort: "status:desc"), CancellationToken.None);

            Assert.Equal(new BookingSort(BookingSortField.Status, true), readService.LastSort);
        }

        [Fact]
        public async Task Handle_WithResourceId_BuildsAFilterForThatResource() {
            FakeBookingReadService readService = new FakeBookingReadService();
            GetBookingsHandler handler = new GetBookingsHandler(readService);

            await handler.Handle(Query(resourceId: "  Room-A  "), CancellationToken.None);

            Specification<Booking> filter = readService.LastFilter!;
            Assert.True(filter.IsSatisfiedBy(new BookingBuilder().WithResource("Room-A").Build()));
            Assert.False(filter.IsSatisfiedBy(new BookingBuilder().WithResource("Room-B").Build()));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Handle_WithBlankResourceId_DoesNotFilterByResource(string? resourceId) {
            FakeBookingReadService readService = new FakeBookingReadService();
            GetBookingsHandler handler = new GetBookingsHandler(readService);

            await handler.Handle(Query(resourceId: resourceId), CancellationToken.None);

            Specification<Booking> filter = readService.LastFilter!;
            Assert.True(filter.IsSatisfiedBy(new BookingBuilder().WithResource("Room-A").Build()));
            Assert.True(filter.IsSatisfiedBy(new BookingBuilder().WithResource("Room-B").Build()));
        }

        [Fact]
        public async Task Handle_WithFromAndTo_BuildsAFilterForThatRange() {
            // La reserva por defecto del builder es de 10:00 a 11:00 del día de TestTime.
            FakeBookingReadService readService = new FakeBookingReadService();
            GetBookingsHandler handler = new GetBookingsHandler(readService);

            await handler.Handle(Query(from: TestTime.At(11), to: TestTime.At(12)), CancellationToken.None);

            Assert.False(readService.LastFilter!.IsSatisfiedBy(new BookingBuilder().Build()));   // adyacente
        }

        [Fact]
        public async Task Handle_WithNotValidatedSort_ThrowsAndDoesNotRead() {
            // Sin pasar por el validador, un sort inválido es un bug (500), no un error del usuario.
            FakeBookingReadService readService = new FakeBookingReadService();
            GetBookingsHandler handler = new GetBookingsHandler(readService);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.Handle(Query(sort: "hola"), CancellationToken.None).AsTask());

            Assert.Equal(0, readService.ListCalls);
        }
    }
}
