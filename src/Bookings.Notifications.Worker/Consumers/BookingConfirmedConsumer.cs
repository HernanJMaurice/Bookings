using Bookings.Contracts.V1;
using Bookings.Notifications.Worker.Notifications;
using MassTransit;

namespace Bookings.Notifications.Worker.Consumers
{
    // Consume BookingConfirmedV1 (§6.4). Reintentos y cola de error los pone MassTransit (Program.cs).
    public sealed class BookingConfirmedConsumer : IConsumer<BookingConfirmedV1>
    {
        public const string NotificationType = "BookingConfirmed";

        private readonly NotificationRecorder _recorder;

        public BookingConfirmedConsumer(NotificationRecorder recorder) {
            _recorder = recorder;
        }

        public Task Consume(ConsumeContext<BookingConfirmedV1> context) {
            BookingConfirmedV1 message = context.Message;

            return _recorder.RecordAsync(new NotificationRequest(
                message.EventId, NotificationType, message.BookingId, message.ResourceId, message.CustomerEmail,
                message.Start, message.End, null, message.CorrelationId, message.OccurredAtUtc), context.CancellationToken);
        }
    }
}
