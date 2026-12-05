namespace Bookings.Api.Endpoints
{
    public sealed record CreateBookingRequest(string ResourceId, string CustomerName, string CustomerEmail, DateTimeOffset Start, DateTimeOffset End);
}
