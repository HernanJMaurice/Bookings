using Bookings.Notifications.Worker.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bookings.Notifications.Worker.Notifications
{
    // Registra la notificación simulada (§6.4): log estructurado + fila en notifications.notifications.
    // Idempotente (CA11): INSERT ... ON CONFLICT (event_id) DO NOTHING sobre la restricción única (decisiones 97 y 118).
    // Si el EventId ya existe no se inserta nada (0 filas) y no hay excepción: un duplicado es un resultado normal, no un error.
    public sealed class NotificationRecorder
    {
        private readonly NotificationsDbContext _context;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<NotificationRecorder> _logger;

        public NotificationRecorder(NotificationsDbContext context, TimeProvider timeProvider, ILogger<NotificationRecorder> logger) {
            _context = context;
            _timeProvider = timeProvider;
            _logger = logger;
        }

        public async Task RecordAsync(NotificationRequest request, CancellationToken cancellationToken) {
            // §7: el CorrelationId de la Api queda en el scope de todos los logs de este mensaje.
            // Scope con plantilla: el texto se lee bien en el log y los tres valores quedan también como campos propios.
            using IDisposable? scope = _logger.BeginScope("CorrelationId:{CorrelationId} EventId:{EventId} BookingId:{BookingId}",
                request.CorrelationId, request.EventId, request.BookingId);

            string message = BuildMessage(request);

            Notification notification = new Notification(
                request.EventId, request.Type, request.BookingId, request.ResourceId, request.CustomerEmail,
                request.Start, request.End, request.Reason, message, request.CorrelationId,
                request.OccurredAtUtc, _timeProvider.GetUtcNow());

            int inserted = await InsertIfNewAsync(notification, cancellationToken);

            if (inserted == 0) {
                // Mismo mensaje entregado otra vez (entrega at-least-once): ya está registrado, no se duplica.
                _logger.LogInformation("Notificación duplicada ignorada: el evento {EventId} ({NotificationType}) ya estaba registrado",
                    request.EventId, request.Type);
                return;
            }

            // Envío simulado (§2: fuera de alcance el envío real). El email se enmascara en el log (dato personal).
            _logger.LogInformation("Notificación simulada enviada a {CustomerEmail}: {NotificationType} de la reserva {BookingId} ({ResourceId}, {Start} – {End})",
                MaskEmail(request.CustomerEmail), request.Type, request.BookingId, request.ResourceId, request.Start, request.End);
        }

        // SQL a mano solo para el ON CONFLICT (EF Core no lo tiene). Los valores van como parámetros, no concatenados (sin inyección SQL).
        // Los nombres de tabla y columnas son los de NotificationConfiguration.
        private Task<int> InsertIfNewAsync(Notification notification, CancellationToken cancellationToken) =>
            _context.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO notifications.notifications
                    (id, event_id, type, booking_id, resource_id, customer_email, start_utc, end_utc,
                     reason, message, correlation_id, occurred_at_utc, created_at_utc)
                VALUES
                    ({notification.Id}, {notification.EventId}, {notification.Type}, {notification.BookingId},
                     {notification.ResourceId}, {notification.CustomerEmail}, {notification.Start.ToUniversalTime()},
                     {notification.End.ToUniversalTime()}, {notification.Reason}, {notification.Message},
                     {notification.CorrelationId}, {notification.OccurredAtUtc.ToUniversalTime()}, {notification.CreatedAtUtc})
                ON CONFLICT (event_id) DO NOTHING
                """, cancellationToken);

        private static string BuildMessage(NotificationRequest request) =>
            request.Reason is null
                ? $"Reserva {request.BookingId} de {request.ResourceId} ({request.Start:u} – {request.End:u}): {request.Type}"
                : $"Reserva {request.BookingId} de {request.ResourceId} ({request.Start:u} – {request.End:u}): {request.Type}. Motivo: {request.Reason}";

        private static string MaskEmail(string email) {
            int at = email.IndexOf('@');
            return at <= 1 ? "***" + email[Math.Max(at, 0)..] : email[0] + "***" + email[at..];
        }
    }
}
