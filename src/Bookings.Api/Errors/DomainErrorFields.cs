using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Bookings.Api.Endpoints;
using Bookings.Domain.DomainExceptions;

namespace Bookings.Api.Errors
{
    // Errores de dominio que corresponden a un campo de la petición → nombre de ese campo en el JSON (decisión 143).
    // §7: "en validación, el diccionario errors por campo". Sin esto, un 400 que rechaza el dominio y no FluentValidation
    // (por ejemplo, el email "a@b") llegaría solo con "code" y el frontal no sabría junto a qué input mostrarlo.
    internal static class DomainErrorFields
    {
        private static readonly IReadOnlyDictionary<string, string> FieldByCode = new Dictionary<string, string>
        {
            [BookingErrors.Codes.InvalidResource] = Field(nameof(CreateBookingRequest.ResourceId)),
            [BookingErrors.Codes.InvalidName] = Field(nameof(CreateBookingRequest.CustomerName)),
            [BookingErrors.Codes.InvalidEmail] = Field(nameof(CreateBookingRequest.CustomerEmail)),
            [BookingErrors.Codes.StartInPast] = Field(nameof(CreateBookingRequest.Start)),
            [BookingErrors.Codes.InvalidDateRange] = Field(nameof(CreateBookingRequest.End)),
            [BookingErrors.Codes.InvalidCancellationReason] = Field(nameof(CancelBookingRequest.Reason))
        };

        public static bool TryGetField(string code, [NotNullWhen(true)] out string? field) =>
            FieldByCode.TryGetValue(code, out field);

        // Mismo nombre que en el JSON (camelCase), sacado de los records de la petición: si se renombra una propiedad, esto sigue.
        private static string Field(string propertyName) => JsonNamingPolicy.CamelCase.ConvertName(propertyName);
    }
}
