namespace Bookings.Domain.Abstractions
{
    public interface IDomainEvent
    {
        DateTimeOffset OccurredAt { get; }
    }
}
