using Bookings.Application.Abstractions;

namespace Bookings.Application.Tests.Fakes
{
    // Unit of Work falso: no guarda nada, solo cuenta cuántas veces se llamó.
    public sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveChangesCalls { get; private set; }

        public Task SaveChangesAsync(CancellationToken ct) {
            SaveChangesCalls++;
            return Task.CompletedTask;
        }
    }
}
