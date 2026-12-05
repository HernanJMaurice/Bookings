using Bookings.Domain.Abstractions;
using System.Linq.Expressions;

namespace Bookings.Domain.Specifications
{
    public sealed class BookingsInRangeSpec : Specification<Booking>
    {
        private readonly ResourceId? _resourceId;
        private readonly DateTimeOffset? _from;
        private readonly DateTimeOffset? _to;

        public BookingsInRangeSpec(ResourceId? resourceId, DateTimeOffset? from, DateTimeOffset? to) {
            _resourceId = resourceId;
            _from = from?.ToUniversalTime();
            _to = to?.ToUniversalTime();
        }

        public override Expression<Func<Booking, bool>> ToExpression() =>
            b => (_resourceId == null || b.ResourceId == _resourceId)
              && (_from == null || b.DateRange.End > _from.Value)
              && (_to == null || b.DateRange.Start < _to.Value)
              && (_from == null || _to == null || _from.Value < _to.Value);
    }
}
