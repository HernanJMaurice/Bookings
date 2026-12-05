using Bookings.Domain.Abstractions;
using System.Linq.Expressions;

namespace Bookings.Domain.Specifications
{
    public sealed class ConfirmedOverlappingBookingSpec : Specification<Booking>
    {
        private readonly ResourceId _resourceId;
        private readonly DateRange _range;
        private readonly BookingId _excludeId;

        public ConfirmedOverlappingBookingSpec(ResourceId resourceId, DateRange range, BookingId excludeId) {
            ArgumentNullException.ThrowIfNull(resourceId);
            ArgumentNullException.ThrowIfNull(range);
            ArgumentNullException.ThrowIfNull(excludeId);

            _resourceId = resourceId;
            _range = range;
            _excludeId = excludeId;
        }

        public override Expression<Func<Booking, bool>> ToExpression() =>
            b => b.ResourceId == _resourceId
              && b.Status == BookingStatus.Confirmed
              && b.BookingId != _excludeId
              && b.DateRange.Start < _range.End
              && _range.Start < b.DateRange.End;
    }
}
