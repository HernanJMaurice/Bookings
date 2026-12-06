using Bookings.Application.Abstractions;
using Bookings.Application.Exceptions;
using Bookings.Domain.Abstractions;
using Bookings.Domain.DomainExceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System.Reflection;

namespace Bookings.Infrastructure.Persistence
{
    internal sealed class UnitOfWork : IUnitOfWork
    {
        private static readonly MethodInfo HandleMethodDefinition = typeof(UnitOfWork)
            .GetMethod(nameof(InvokeHandlerAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

        private readonly BookingsDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        public UnitOfWork(BookingsDbContext context, IServiceProvider serviceProvider) {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public async Task SaveChangesAsync(CancellationToken ct) {
            try {
                await DispatchDomainEventsAsync(ct);

                await _context.SaveChangesAsync(ct);
            }
            // Otra petición cambió la misma fila (xmin distinto). Va primero: hereda de DbUpdateException.
            catch (DbUpdateConcurrencyException ex) {
                throw new ConcurrencyConflictException(ex);
            }
            // La restricción de exclusión rechazó dos Confirmed solapadas del mismo recurso.
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ExclusionViolation }) {
                throw new OverlapException();
            }
            // Se agotaron los reintentos ante un error transitorio (por ejemplo, deadlocks seguidos): conflicto de concurrencia, no un bug.
            catch (RetryLimitExceededException ex) {
                throw new ConcurrencyConflictException(ex);
            }
        }

        private async Task DispatchDomainEventsAsync(CancellationToken ct) {
            List<IAggregateRoot> aggregates = _context.ChangeTracker
                .Entries<IAggregateRoot>()
                .Select(entry => entry.Entity)
                .Where(aggregate => aggregate.DomainEvents.Count > 0)
                .ToList();

            List<IDomainEvent> domainEvents = aggregates.SelectMany(aggregate => aggregate.DomainEvents).ToList();

            foreach (IAggregateRoot aggregate in aggregates)
                aggregate.ClearDomainEvents();

            foreach (IDomainEvent domainEvent in domainEvents) {
                Type eventType = domainEvent.GetType();
                Type handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
                MethodInfo handle = HandleMethodDefinition.MakeGenericMethod(eventType);

                foreach (object? handler in _serviceProvider.GetServices(handlerType)) {
                    if (handler is null)
                        continue;

                    await (Task)handle.Invoke(null, new object[] { handler, domainEvent, ct })!;
                }
            }
        }

        private static Task InvokeHandlerAsync<TEvent>(object handler, IDomainEvent domainEvent, CancellationToken ct)
            where TEvent : IDomainEvent =>
            ((IDomainEventHandler<TEvent>)handler).HandleAsync((TEvent)domainEvent, ct);
    }
}
