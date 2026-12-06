using Bookings.Application.Abstractions;
using Bookings.Application.Behaviors;
using Bookings.Application.Bookings.IntegrationEvents;
using Bookings.Domain.Events;
using Bookings.Domain.Services;
using FluentValidation;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace Bookings.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services) {
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            services.AddScoped<BookingConfirmationService>();

            services.AddScoped<IDomainEventHandler<BookingConfirmed>, BookingConfirmedHandler>();
            services.AddScoped<IDomainEventHandler<BookingCancelled>, BookingCancelledHandler>();

            return services;
        }
    }
}
