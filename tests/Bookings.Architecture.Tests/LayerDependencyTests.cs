using System.Reflection;
using Bookings.Contracts;
using Bookings.Domain;
using Bookings.Notifications.Worker.Notifications;
using NetArchTest.Rules;

namespace Bookings.Architecture.Tests
{
    // Las reglas de dependencia de la arquitectura hexagonal (§4, decisiones 105 y 115), comprobadas sobre los ensamblados compilados:
    // si alguien agrega una referencia prohibida (por ejemplo, EF Core en el dominio), el test falla y dice qué tipo la rompe.
    public sealed class LayerDependencyTests
    {
        private static readonly Assembly DomainAssembly = typeof(Booking).Assembly;
        private static readonly Assembly ApplicationAssembly = typeof(Bookings.Application.DependencyInjection).Assembly;
        private static readonly Assembly InfrastructureAssembly = typeof(Bookings.Infrastructure.DependencyInjection).Assembly;
        private static readonly Assembly ContractsAssembly = typeof(IIntegrationEvent).Assembly;
        private static readonly Assembly WorkerAssembly = typeof(NotificationRecorder).Assembly;

        [Fact]
        public void Domain_DoesNotDependOnOtherLayersOrFrameworks() {
            TestResult result = Types.InAssembly(DomainAssembly)
                .ShouldNot()
                .HaveDependencyOnAny(
                    "Bookings.Application", "Bookings.Infrastructure", "Bookings.Api", "Bookings.Contracts", "Bookings.Notifications",
                    "Microsoft.EntityFrameworkCore", "Microsoft.Extensions", "Microsoft.AspNetCore", "Npgsql", "MassTransit", "Mediator", "FluentValidation")
                .GetResult();

            AssertSuccessful(result);
        }

        [Fact]
        public void Application_DependsOnlyOnDomainAndContracts() {
            // Puede usar Mediator, FluentValidation y abstracciones de Microsoft.Extensions (DI, logging), pero no infraestructura.
            TestResult result = Types.InAssembly(ApplicationAssembly)
                .ShouldNot()
                .HaveDependencyOnAny(
                    "Bookings.Infrastructure", "Bookings.Api", "Bookings.Notifications",
                    "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Npgsql", "MassTransit")
                .GetResult();

            AssertSuccessful(result);
        }

        [Fact]
        public void Contracts_DoNotDependOnAnything() {
            // Contrato público (Published Language): lo usan otros servicios, así que no puede arrastrar nada del sistema de reservas.
            TestResult result = Types.InAssembly(ContractsAssembly)
                .ShouldNot()
                .HaveDependencyOnAny(
                    "Bookings.Domain", "Bookings.Application", "Bookings.Infrastructure", "Bookings.Api", "Bookings.Notifications",
                    "Microsoft.EntityFrameworkCore", "Microsoft.Extensions", "Microsoft.AspNetCore", "MassTransit", "Mediator", "FluentValidation")
                .GetResult();

            AssertSuccessful(result);
        }

        [Fact]
        public void Infrastructure_DoesNotDependOnApi() {
            TestResult result = Types.InAssembly(InfrastructureAssembly)
                .ShouldNot()
                .HaveDependencyOn("Bookings.Api")
                .GetResult();

            AssertSuccessful(result);
        }

        [Fact]
        public void Worker_DependsOnlyOnContracts() {
            // §4: el Worker no conoce el dominio de reservas; solo los eventos de integración.
            TestResult result = Types.InAssembly(WorkerAssembly)
                .ShouldNot()
                .HaveDependencyOnAny("Bookings.Domain", "Bookings.Application", "Bookings.Infrastructure", "Bookings.Api")
                .GetResult();

            AssertSuccessful(result);
        }

        private static void AssertSuccessful(TestResult result) =>
            Assert.True(result.IsSuccessful,
                "Tipos que rompen la regla: " + string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>()));
    }
}
