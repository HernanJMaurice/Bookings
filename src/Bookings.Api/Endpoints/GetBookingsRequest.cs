using Bookings.Api.Binding;
using Microsoft.AspNetCore.Mvc;

namespace Bookings.Api.Endpoints
{
    public sealed record GetBookingsRequest(
        [FromQuery(Name = "resourceId")] string? ResourceId,
        [FromQuery(Name = "from")] IsoDateTimeOffset? From,
        [FromQuery(Name = "to")] IsoDateTimeOffset? To,
        [FromQuery(Name = "page")] int? Page,
        [FromQuery(Name = "pageSize")] int? PageSize,
        [FromQuery(Name = "sort")] string? Sort);
}
