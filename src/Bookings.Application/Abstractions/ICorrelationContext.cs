namespace Bookings.Application.Abstractions
{
    // Puerto: el CorrelationId de la operación actual (§7: viaja desde la Api hasta los mensajes y los logs del Worker).
    // Lo implementa la Api con el valor que guarda el CorrelationIdMiddleware.
    public interface ICorrelationContext
    {
        string CorrelationId { get; }
    }
}
