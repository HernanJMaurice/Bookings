using Bookings.Application.Abstractions;
using Bookings.Application.Exceptions;
using Bookings.Domain.DomainExceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Bookings.Infrastructure.Persistence
{
    internal sealed class UnitOfWork : IUnitOfWork
    {
        private readonly BookingsDbContext _context;

        public UnitOfWork(BookingsDbContext context) {
            _context = context;
        }

        public async Task SaveChangesAsync(CancellationToken ct) {
            try {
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
    }
}
