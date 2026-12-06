using Bookings.Contracts.V1;
using Bookings.Notifications.Worker.Notifications;
using MassTransit;

namespace Bookings.Notifications.Worker.Consumers
{
    // Consume BookingCancelledV1 (§6.4), con el motivo de la cancelación.
    public sealed class BookingCancelledConsumer : IConsumer<BookingCancelledV1>
    {
        public const string NotificationType = "BookingCancelled";

        private readonly NotificationRecorder _recorder;

        public BookingCancelledConsumer(NotificationRecorder recorder) {
            _recorder = recorder;
        }

        public Task Consume(ConsumeContext<BookingCancelledV1> context) {
            BookingCancelledV1 message = context.Message;

            return _recorder.RecordAsync(new NotificationRequest(
                message.EventId, NotificationType, message.BookingId, message.ResourceId, message.CustomerEmail,
                message.Start, message.End, message.Reason, message.CorrelationId, message.OccurredAtUtc), context.CancellationToken);
        }
    }
}
