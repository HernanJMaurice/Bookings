using Bookings.Application.Bookings.Create;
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

            return app;
        }

        private static async Task<IResult> CreateBooking(CreateBookingRequest request, ISender sender, CancellationToken cancellationToken) {
            CreateBookingCommand command = new CreateBookingCommand(request.ResourceId, request.CustomerName, request.CustomerEmail, request.Start, request.End);

            Guid id = await sender.Send(command, cancellationToken);

            return Results.CreatedAtRoute(GetBookingByIdRouteName, new { id }, new { id });
        }
    }
}
