using Bookings.Api.Errors;
using Bookings.Application.Bookings.Cancel;
using Bookings.Application.Bookings.Confirm;
using Bookings.Application.Bookings.Create;
using Bookings.Application.Bookings.GetById;
using Bookings.Application.Bookings.GetList;
using Bookings.Application.Common;
using Mediator;

namespace Bookings.Api.Endpoints
{
    public static class BookingEndpoints
    {
        private const string GetBookingByIdRouteName = "GetBookingById";

        public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder app) {
            RouteGroupBuilder group = app.MapGroup("/api/bookings").WithTags("Bookings");

            group.MapPost("/", CreateBooking)
                .WithName("CreateBooking")
                .Produces(StatusCodes.Status201Created)
                .ProducesValidationProblem();

            group.MapGet("/", GetBookings)
                .WithName("GetBookings")
                .Produces<PagedResult<BookingListItemDto>>()
                .ProducesValidationProblem();

            group.MapGet("/{id:guid}", GetBookingById)
                .WithName(GetBookingByIdRouteName)
                .Produces<BookingDetailsDto>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound);

            group.MapPost("/{id:guid}/confirm", ConfirmBooking)
                .WithName("ConfirmBooking")
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

            group.MapPost("/{id:guid}/cancel", CancelBooking)
                .WithName("CancelBooking")
                .Produces(StatusCodes.Status200OK)
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

            return app;
        }

        private static async Task<IResult> CreateBooking(CreateBookingRequest request, ISender sender, CancellationToken cancellationToken) {
            CreateBookingCommand command = new CreateBookingCommand(request.ResourceId, request.CustomerName, request.CustomerEmail, request.Start, request.End);

            Guid id = await sender.Send(command, cancellationToken);

            return Results.CreatedAtRoute(GetBookingByIdRouteName, new { id }, new { id });
        }

        private static async Task<IResult> GetBookings([AsParameters] GetBookingsRequest request, ISender sender, CancellationToken cancellationToken) {
            GetBookingsQuery query = new GetBookingsQuery(
                request.ResourceId,
                request.From?.Value,
                request.To?.Value,
                request.Page ?? GetBookingsQuery.DefaultPage,
                request.PageSize ?? GetBookingsQuery.DefaultPageSize,
                request.Sort);

            PagedResult<BookingListItemDto> result = await sender.Send(query, cancellationToken);

            return Results.Ok(result);
        }

        private static async Task<IResult> GetBookingById(Guid id, ISender sender, CancellationToken cancellationToken) {
            BookingDetailsDto? booking = await sender.Send(new GetBookingByIdQuery(id), cancellationToken);

            if (booking is null)
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "La reserva no existe",
                    extensions: new Dictionary<string, object?> { ["code"] = ApiErrorCodes.BookingNotFound });

            return Results.Ok(booking);
        }

        private static async Task<IResult> ConfirmBooking(Guid id, ISender sender, CancellationToken cancellationToken) {
            await sender.Send(new ConfirmBookingCommand(id), cancellationToken);

            return Results.Ok();
        }

        // El body es opcional: al ser nullable, Minimal API acepta la petición sin body (request = null).
        private static async Task<IResult> CancelBooking(Guid id, CancelBookingRequest? request, ISender sender, CancellationToken cancellationToken) {
            await sender.Send(new CancelBookingCommand(id, request?.Reason), cancellationToken);

            return Results.Ok();
        }
    }
}
