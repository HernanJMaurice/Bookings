using System.Net;
using System.Net.Http.Json;
using Bookings.Contracts.V1;
using MassTransit;
using MassTransit.Testing;

namespace Bookings.Api.IntegrationTests
{
    // §9: test de integración de la Api. Recorre el camino real: endpoint → Mediator → dominio → UnitOfWork (reserva + Outbox
    // en la misma transacción, PostgreSQL real) → publicador de la Outbox en segundo plano → bus (en memoria del harness).
    public sealed class BookingIntegrationEventsTests : IClassFixture<BookingsApiFactory>
    {
        private const string CorrelationIdHeader = "X-Correlation-Id";
        private const string CustomerEmail = "Prueba.Integracion@Example.com";
        private const string NormalizedCustomerEmail = "prueba.integracion@example.com";

        private readonly HttpClient _client;
        private readonly ITestHarness _harness;

        public BookingIntegrationEventsTests(BookingsApiFactory factory) {
            _client = factory.CreateClient();
            _harness = factory.Services.GetTestHarness();
        }

        [Fact]
        public async Task Confirm_PublishesBookingConfirmedV1_WithBookingDataAndCorrelationId() {
            string resourceId = NewResourceId();
            DateTimeOffset start = FutureAt(30, 10);
            DateTimeOffset end = FutureAt(30, 11);
            Guid bookingId = await CreateBookingAsync(resourceId, start, end);
            string correlationId = $"it-confirm-{Guid.NewGuid():N}";

            HttpResponseMessage response = await PostAsync($"/api/bookings/{bookingId}/confirm", correlationId);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(await _harness.Published.Any<BookingConfirmedV1>(m => m.Context.Message.BookingId == bookingId),
                "No se publicó BookingConfirmedV1 para la reserva confirmada.");

            IPublishedMessage<BookingConfirmedV1> published = _harness.Published.Select<BookingConfirmedV1>()
                .First(m => m.Context.Message.BookingId == bookingId);
            BookingConfirmedV1 message = published.Context.Message;
            Assert.NotEqual(Guid.Empty, message.EventId);
            Assert.Equal(resourceId, message.ResourceId);
            Assert.Equal(start, message.Start);
            Assert.Equal(end, message.End);
            Assert.Equal(NormalizedCustomerEmail, message.CustomerEmail);
            Assert.Equal(correlationId, message.CorrelationId);
            // El publicador usa el EventId como MessageId y copia el CorrelationId a la cabecera (decisiones 103 y 110).
            Assert.Equal<Guid?>(message.EventId, published.Context.MessageId);
            Assert.Equal(correlationId, published.Context.Headers.Get<string>(CorrelationIdHeader));
        }

        [Fact]
        public async Task Cancel_PublishesBookingCancelledV1_WithReason() {
            Guid bookingId = await CreateBookingAsync(NewResourceId(), FutureAt(31, 10), FutureAt(31, 11));
            string correlationId = $"it-cancel-{Guid.NewGuid():N}";

            HttpResponseMessage response = await PostAsync($"/api/bookings/{bookingId}/cancel", correlationId, new { reason = "  Cambio de planes  " });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(await _harness.Published.Any<BookingCancelledV1>(m => m.Context.Message.BookingId == bookingId),
                "No se publicó BookingCancelledV1 para la reserva cancelada.");

            BookingCancelledV1 message = _harness.Published.Select<BookingCancelledV1>()
                .First(m => m.Context.Message.BookingId == bookingId).Context.Message;
            Assert.Equal("Cambio de planes", message.Reason);
            Assert.Equal(correlationId, message.CorrelationId);
        }

        [Fact]
        public async Task ConfirmOverlapping_Returns409_AndPublishesNothingForThatBooking() {
            // CA3: solo se notifica si la operación tuvo éxito. Crear tampoco publica nada.
            string resourceId = NewResourceId();
            Guid first = await CreateBookingAsync(resourceId, FutureAt(32, 10), FutureAt(32, 11));
            Guid overlapping = await CreateBookingAsync(resourceId, FutureAt(32, 10, 30), FutureAt(32, 11, 30));

            HttpResponseMessage firstResponse = await PostAsync($"/api/bookings/{first}/confirm", $"it-first-{Guid.NewGuid():N}");
            HttpResponseMessage overlappingResponse = await PostAsync($"/api/bookings/{overlapping}/confirm", $"it-overlap-{Guid.NewGuid():N}");

            Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, overlappingResponse.StatusCode);
            Assert.True(await _harness.Published.Any<BookingConfirmedV1>(m => m.Context.Message.BookingId == first));
            // Espera a que el bus quede inactivo (5 s, más que un ciclo del publicador) y comprueba que no salió nada de la solapada.
            Assert.False(await _harness.Published.Any<BookingConfirmedV1>(m => m.Context.Message.BookingId == overlapping),
                "Se publicó BookingConfirmedV1 para una confirmación que falló con 409.");
        }

        private async Task<Guid> CreateBookingAsync(string resourceId, DateTimeOffset start, DateTimeOffset end) {
            HttpResponseMessage response = await _client.PostAsJsonAsync("/api/bookings", new {
                resourceId,
                customerName = "Prueba Integración",
                customerEmail = CustomerEmail,
                start,
                end
            });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            CreatedBookingResponse? body = await response.Content.ReadFromJsonAsync<CreatedBookingResponse>();
            Assert.NotNull(body);
            return body.Id;
        }

        private async Task<HttpResponseMessage> PostAsync(string url, string correlationId, object? body = null) {
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add(CorrelationIdHeader, correlationId);
            if (body is not null)
                request.Content = JsonContent.Create(body);

            return await _client.SendAsync(request);
        }

        // Un recurso distinto por test: comparten la base del contenedor y así no se pisan.
        private static string NewResourceId() => $"IT-{Guid.NewGuid():N}"[..20];

        private static DateTimeOffset FutureAt(int days, int hour, int minute = 0) =>
            new DateTimeOffset(DateTime.UtcNow.Date.AddDays(days).AddHours(hour).AddMinutes(minute), TimeSpan.Zero);

        private sealed record CreatedBookingResponse(Guid Id);
    }
}
