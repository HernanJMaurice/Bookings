using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Bookings.Api.IntegrationTests
{
    // Un 400 que rechaza el dominio (no FluentValidation) también trae "errors" por campo (§7, decisión 143).
    public sealed class DomainValidationErrorsTests : IClassFixture<BookingsApiFactory>
    {
        private readonly HttpClient _client;

        public DomainValidationErrorsTests(BookingsApiFactory factory) {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Create_WithEmailRejectedByDomain_Returns400WithCodeAndFieldError() {
            // "a@b" pasa el .EmailAddress() del validador pero no la regla del dominio (decisión 89).
            DateTimeOffset start = new DateTimeOffset(DateTime.UtcNow.Date.AddDays(40).AddHours(10), TimeSpan.Zero);

            HttpResponseMessage response = await _client.PostAsJsonAsync("/api/bookings", new {
                resourceId = "IT-DomainErrors",
                customerName = "Prueba",
                customerEmail = "a@b",
                start,
                end = start.AddHours(1)
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            using JsonDocument problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal("booking.invalid_email", problem.RootElement.GetProperty("code").GetString());
            JsonElement fieldErrors = problem.RootElement.GetProperty("errors").GetProperty("customerEmail");
            Assert.Equal(JsonValueKind.Array, fieldErrors.ValueKind);
            Assert.NotEmpty(fieldErrors.EnumerateArray());
        }
    }
}
