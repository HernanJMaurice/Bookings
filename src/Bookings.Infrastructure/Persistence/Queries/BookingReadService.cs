using Bookings.Application.Abstractions;
using Bookings.Application.Bookings.GetById;
using Bookings.Application.Bookings.GetList;
using Bookings.Application.Common;
using Bookings.Domain;
using Bookings.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Bookings.Infrastructure.Persistence.Queries
{
    internal sealed class BookingReadService : IBookingReadService
    {
        private readonly BookingsDbContext _context;

        public BookingReadService(BookingsDbContext context) {
            _context = context;
        }

        public Task<BookingDetailsDto?> GetByIdAsync(BookingId id, CancellationToken cancellationToken) =>
            _context.Bookings
                .AsNoTracking()
                .Where(b => b.BookingId == id)
                .Select(b => new BookingDetailsDto(
                    b.BookingId.Value,
                    b.ResourceId.Value,
                    b.Customer.Name.Value,
                    b.Customer.Email.Value,
                    b.DateRange.Start,
                    b.DateRange.End,
                    b.Status,
                    b.CancellationReason,
                    b.CreatedAt,
                    b.ConfirmedAt,
                    b.CancelledAt))
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<PagedResult<BookingListItemDto>> ListAsync(Specification<Booking> filter, BookingSort sort, int page, int pageSize, CancellationToken cancellationToken) {
            IQueryable<Booking> query = _context.Bookings
                .AsNoTracking()
                .Where(filter.ToExpression());

            int totalCount = await query.CountAsync(cancellationToken);

            List<BookingListItemDto> items = await ApplyOrder(query, sort)
                .ThenBy(b => b.BookingId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookingListItemDto(
                    b.BookingId.Value,
                    b.ResourceId.Value,
                    b.Customer.Name.Value,
                    b.DateRange.Start,
                    b.DateRange.End,
                    b.Status))
                .ToListAsync(cancellationToken);

            return new PagedResult<BookingListItemDto>(items, page, pageSize, totalCount);
        }

        private static IOrderedQueryable<Booking> ApplyOrder(IQueryable<Booking> query, BookingSort sort) =>
            sort.Field switch
            {
                BookingSortField.ResourceId => OrderByDirection(query, b => b.ResourceId, sort.Descending),
                BookingSortField.Status => OrderByDirection(query, b => b.Status, sort.Descending),
                BookingSortField.Start => OrderByDirection(query, b => b.DateRange.Start, sort.Descending),
                BookingSortField.End => OrderByDirection(query, b => b.DateRange.End, sort.Descending),
                _ => throw new ArgumentOutOfRangeException(nameof(sort), sort.Field, "Campo de orden no soportado.")
            };

        private static IOrderedQueryable<Booking> OrderByDirection<TKey>(IQueryable<Booking> query, Expression<Func<Booking, TKey>> key, bool descending) =>
            descending ? query.OrderByDescending(key) : query.OrderBy(key);
    }
}
