namespace Bookings.Contracts
{
    public interface IIntegrationEvent
    {
        Guid EventId { get; }
        DateTimeOffset OccurredAtUtc { get; }
        string CorrelationId { get; }
    }
}
