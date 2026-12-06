using Bookings.Contracts;
using Bookings.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Bookings.Infrastructure.Outbox
{
    // Publicador de la Outbox (§6.3): publica los pendientes en RabbitMQ, los marca como procesados y reintenta ante fallos.
    // Corre en segundo plano dentro del proceso de la Api (decisión 98). Decisiones 107–110.
    internal sealed class OutboxPublisher : BackgroundService
    {
        private const int BatchSize = 20;                                              // P2
        private const int MaxAttempts = 3;                                             // P3: solo para mensajes rotos
        private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(2);    // P1
        private static readonly TimeSpan PublishTimeout = TimeSpan.FromSeconds(5);     // P6
        private static readonly TimeSpan[] RetryDelays =                               // P3: espera creciente
            [TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(90)];

        public const string CorrelationIdHeader = "X-Correlation-Id";                  // P8

        // Singleton (BackgroundService) → NO se inyecta el DbContext (Scoped): se crea un scope por vuelta (captive dependency).
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IBus _bus;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<OutboxPublisher> _logger;

        public OutboxPublisher(IServiceScopeFactory scopeFactory, IBus bus, TimeProvider timeProvider, ILogger<OutboxPublisher> logger) {
            _scopeFactory = scopeFactory;
            _bus = bus;
            _timeProvider = timeProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
            using PeriodicTimer timer = new PeriodicTimer(PollingInterval);

            do {
                try {
                    await PublishPendingAsync(stoppingToken);
                } catch (Exception ex) when (!stoppingToken.IsCancellationRequested) {
                    // Un error inesperado (por ejemplo, la base caída) no puede matar el publicador: se reintenta en la próxima vuelta.
                    _logger.LogError(ex, "Outbox: error inesperado en la vuelta del publicador");
                }
            } while (await WaitNextTickAsync(timer, stoppingToken));
        }

        private static async Task<bool> WaitNextTickAsync(PeriodicTimer timer, CancellationToken stoppingToken) {
            try {
                return await timer.WaitForNextTickAsync(stoppingToken);
            } catch (OperationCanceledException) {
                return false;   // la aplicación se está apagando
            }
        }

        private async Task PublishPendingAsync(CancellationToken stoppingToken) {
            using IServiceScope scope = _scopeFactory.CreateScope();
            BookingsDbContext context = scope.ServiceProvider.GetRequiredService<BookingsDbContext>();
            DateTimeOffset now = _timeProvider.GetUtcNow();

            // Pendientes, en orden, que no agotaron sus intentos y cuya espera ya pasó (usa ix_outbox_messages_pending).
            List<OutboxMessage> pending = await context.OutboxMessages
                .Where(m => m.ProcessedAt == null
                         && m.RetryCount < MaxAttempts
                         && (m.NextAttemptAt == null || m.NextAttemptAt <= now))
                .OrderBy(m => m.CreatedAt)
                .Take(BatchSize)
                .ToListAsync(stoppingToken);

            if (pending.Count == 0)
                return;

            foreach (OutboxMessage message in pending) {
                // 1. Leer el mensaje. Si falla, el problema es del MENSAJE: cuenta un intento con espera creciente (P3).
                object integrationEvent;
                Type messageType;
                try {
                    messageType = ResolveType(message.MessageType);
                    integrationEvent = JsonSerializer.Deserialize(message.Message, messageType, OutboxSerialization.Options)
                        ?? throw new InvalidOperationException("El mensaje deserializado es null.");
                } catch (Exception ex) when (ex is not OperationCanceledException) {
                    TimeSpan delay = RetryDelays[Math.Min(message.RetryCount, RetryDelays.Length - 1)];
                    message.RegisterFailure(ex.Message, now + delay);
                    _logger.LogError(ex, "Outbox: no se pudo leer el mensaje {EventId} ({MessageType}); intento {Attempt} de {MaxAttempts}",
                        message.EventId, message.MessageType, message.RetryCount, MaxAttempts);
                    continue;
                }

                // 2. Publicar. Si falla, el problema es del BROKER (caído o lento): no es culpa del mensaje, no cuenta intento
                //    y se corta la vuelta; se reintenta en la próxima (CA10: al volver RabbitMQ, el evento se publica).
                try {
                    using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                    timeout.CancelAfter(PublishTimeout);

                    IPipe<PublishContext> headers = Pipe.Execute<PublishContext>(publishContext => {
                        publishContext.MessageId = message.EventId;                                   // mismo id en RabbitMQ, Outbox y Worker
                        publishContext.Headers.Set(CorrelationIdHeader, message.CorrelationId);       // extra; el obligatorio va en el cuerpo
                    });

                    await _bus.Publish(integrationEvent, messageType, headers, timeout.Token);

                    message.MarkAsProcessed(_timeProvider.GetUtcNow());
                    _logger.LogInformation("Outbox: publicado {MessageType} {EventId} (CorrelationId {CorrelationId})",
                        message.MessageType, message.EventId, message.CorrelationId);
                } catch (Exception ex) when (!stoppingToken.IsCancellationRequested) {
                    _logger.LogWarning(ex, "Outbox: RabbitMQ no disponible; {EventId} queda pendiente para la próxima vuelta", message.EventId);
                    break;
                }
            }

            // Guarda las marcas (procesados y fallos). Con el DbContext directo: no hay eventos de dominio que despachar.
            await context.SaveChangesAsync(stoppingToken);
        }

        // Los contratos viven en Bookings.Contracts: se busca el tipo por su nombre completo en ese ensamblado.
        private static Type ResolveType(string messageType) =>
            typeof(IIntegrationEvent).Assembly.GetType(messageType, throwOnError: false)
            ?? throw new InvalidOperationException($"Tipo de mensaje desconocido: {messageType}");
    }
}
