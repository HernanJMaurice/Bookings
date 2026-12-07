using Bookings.Api.Json;
using Bookings.Api.Middleware;
using Bookings.Application.Exceptions;
using Bookings.Domain.DomainExceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Bookings.Api.Errors
{
    // Convierte cualquier excepción en una respuesta ProblemDetails (§7) con la extensión "code".
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) {
            _problemDetailsService = problemDetailsService;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken) {
            ProblemDetails problemDetails = exception switch
            {
                ValidationException validation => FromValidation(validation),
                BadHttpRequestException badRequest => FromBadRequest(badRequest, httpContext.Request.Method),
                DomainException domain => FromDomain(domain),
                BookingNotFoundException notFound => FromNotFound(notFound),
                ConcurrencyConflictException conflict => FromConcurrencyConflict(conflict),
                _ => FromUnexpected(exception)
            };

            if (httpContext.Items[CorrelationIdMiddleware.HeaderName] is string correlationId)
                problemDetails.Extensions["correlationId"] = correlationId;

            httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
                Exception = exception
            });
        }

        // FluentValidation → 400 con "errors" por campo (CA6)
        private static ProblemDetails FromValidation(ValidationException exception) {
            Dictionary<string, string[]> errors = exception.Errors
                .GroupBy(e => ToCamelCase(e.PropertyName))
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

            HttpValidationProblemDetails problem = new HttpValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "La petición tiene errores de validación"
            };
            problem.Extensions["code"] = ApiErrorCodes.Validation;
            return problem;
        }

        // JSON roto, tipos incorrectos o fecha sin offset → 400 con code propio.
        // Body (JSON, o POST/PUT/PATCH) → request.invalid_body; URL de un GET/DELETE → request.invalid_query (decisión 78).
        // Se distingue por método y no por el texto de la excepción: los mensajes de Minimal APIs están en inglés y pueden cambiar.
        private static ProblemDetails FromBadRequest(BadHttpRequestException exception, string method) {
            bool isBodyError = exception.InnerException is JsonException
                || HttpMethods.IsPost(method)
                || HttpMethods.IsPut(method)
                || HttpMethods.IsPatch(method);

            return isBodyError ? FromInvalidBody(exception) : FromInvalidQuery();
        }

        private static ProblemDetails FromInvalidQuery() {
            ProblemDetails problem = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "La URL de la petición tiene parámetros no válidos",
                Detail = $"Revisa los parámetros: las fechas en ISO 8601 con offset ({IsoDateTimeOffsetFormat.Example}; en la URL el '+' se escribe %2B) y page/pageSize numéricos."
            };
            problem.Extensions["code"] = ApiErrorCodes.InvalidQuery;
            return problem;
        }

        private static ProblemDetails FromInvalidBody(BadHttpRequestException exception) {
            ProblemDetails problem = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "El cuerpo de la petición no es válido",
                Detail = "Revisa que el JSON esté bien formado y que cada campo tenga el tipo y el formato esperados."
            };
            problem.Extensions["code"] = ApiErrorCodes.InvalidBody;

            if (exception.InnerException is JsonException { Path: { Length: > 2 } path } json) {
                string field = ToCamelCase(path.TrimStart('$', '.'));
                problem.Extensions["errors"] = new Dictionary<string, string[]> { [field] = [json.Message] };
            }

            return problem;
        }

        // Reglas del dominio → código estable "booking.*"
        private static ProblemDetails FromDomain(DomainException exception) {
            ProblemDetails problem = new ProblemDetails
            {
                Status = StatusFor(exception.Code),
                Title = exception.Message
            };
            problem.Extensions["code"] = exception.Code;

            // Si la regla es de un campo de la petición, también va en "errors" (como los de FluentValidation).
            if (DomainErrorFields.TryGetField(exception.Code, out string? field))
                problem.Extensions["errors"] = new Dictionary<string, string[]> { [field] = [exception.Message] };

            return problem;
        }

        // Command sobre una reserva que no existe → 404 (las queries devuelven null y el 404 lo arma el endpoint)
        private static ProblemDetails FromNotFound(BookingNotFoundException exception) {
            ProblemDetails problem = new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = exception.Message
            };
            problem.Extensions["code"] = ApiErrorCodes.BookingNotFound;
            return problem;
        }

        // Otra petición cambió la misma reserva (xmin) → 409
        private static ProblemDetails FromConcurrencyConflict(ConcurrencyConflictException exception) {
            ProblemDetails problem = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = exception.Message
            };
            problem.Extensions["code"] = ApiErrorCodes.ConcurrencyConflict;
            return problem;
        }

        // Bug → 500 sin detalles internos (sí se loguea)
        private ProblemDetails FromUnexpected(Exception exception) {
            _logger.LogError(exception, "Unhandled exception");

            ProblemDetails problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Ha ocurrido un error inesperado"
            };
            problem.Extensions["code"] = ApiErrorCodes.Unexpected;
            return problem;
        }

        // Tabla código de dominio → HTTP (el resto de reglas del dominio son 400)
        private static int StatusFor(string code) => code switch
        {
            BookingErrors.Codes.Overlap => StatusCodes.Status409Conflict,
            BookingErrors.Codes.InvalidTransition => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status400BadRequest
        };

        private static string ToCamelCase(string value) => JsonNamingPolicy.CamelCase.ConvertName(value);
    }
}
