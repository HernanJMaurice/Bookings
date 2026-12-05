namespace Bookings.Domain.DomainExceptions
{
    public sealed record DomainError(string Code, string Message);
}
