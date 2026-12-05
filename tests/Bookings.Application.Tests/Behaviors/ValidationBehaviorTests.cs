using Bookings.Application.Behaviors;
using FluentValidation;
using FluentValidation.Results;
using Mediator;

namespace Bookings.Application.Tests.Behaviors
{
    public class ValidationBehaviorTests
    {
        // Mensaje y validadores de prueba: el behavior es genérico, así que no hace falta usar un command real.
        public sealed record TestCommand(string Name, int Quantity) : IRequest<string>;

        private sealed class NameValidator : AbstractValidator<TestCommand>
        {
            public NameValidator() => RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre es obligatorio");
        }

        private sealed class QuantityValidator : AbstractValidator<TestCommand>
        {
            public QuantityValidator() => RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor que 0");
        }

        private const string HandlerResult = "resultado del handler";

        // Simula "el siguiente paso" (el handler) y apunta si se llamó.
        private sealed class NextSpy
        {
            public bool WasCalled { get; private set; }

            public ValueTask<string> Invoke(TestCommand message, CancellationToken cancellationToken) {
                WasCalled = true;
                return new ValueTask<string>(HandlerResult);
            }
        }

        private static ValidationBehavior<TestCommand, string> CreateBehavior(params IValidator<TestCommand>[] validators) =>
            new(validators);

        [Fact]
        public async Task Handle_WithoutValidators_CallsNextAndReturnsItsResult() {
            ValidationBehavior<TestCommand, string> behavior = CreateBehavior();
            NextSpy next = new NextSpy();

            string result = await behavior.Handle(new TestCommand("", 0), next.Invoke, CancellationToken.None);

            Assert.True(next.WasCalled);
            Assert.Equal(HandlerResult, result);
        }

        [Fact]
        public async Task Handle_WithValidMessage_CallsNextAndReturnsItsResult() {
            ValidationBehavior<TestCommand, string> behavior = CreateBehavior(new NameValidator(), new QuantityValidator());
            NextSpy next = new NextSpy();

            string result = await behavior.Handle(new TestCommand("Ana", 1), next.Invoke, CancellationToken.None);

            Assert.True(next.WasCalled);
            Assert.Equal(HandlerResult, result);
        }

        [Fact]
        public async Task Handle_WithInvalidMessage_ThrowsValidationExceptionAndDoesNotCallNext() {
            ValidationBehavior<TestCommand, string> behavior = CreateBehavior(new NameValidator());
            NextSpy next = new NextSpy();

            ValidationException ex = await Assert.ThrowsAsync<ValidationException>(
                () => behavior.Handle(new TestCommand("", 1), next.Invoke, CancellationToken.None).AsTask());

            Assert.False(next.WasCalled);
            ValidationFailure error = Assert.Single(ex.Errors);
            Assert.Equal(nameof(TestCommand.Name), error.PropertyName);
            Assert.Equal("El nombre es obligatorio", error.ErrorMessage);
        }

        [Fact]
        public async Task Handle_WithSeveralFailingValidators_CollectsAllErrors() {
            ValidationBehavior<TestCommand, string> behavior = CreateBehavior(new NameValidator(), new QuantityValidator());
            NextSpy next = new NextSpy();

            ValidationException ex = await Assert.ThrowsAsync<ValidationException>(
                () => behavior.Handle(new TestCommand("", 0), next.Invoke, CancellationToken.None).AsTask());

            Assert.False(next.WasCalled);
            Assert.Equal(2, ex.Errors.Count());
            Assert.Contains(ex.Errors, e => e.PropertyName == nameof(TestCommand.Name));
            Assert.Contains(ex.Errors, e => e.PropertyName == nameof(TestCommand.Quantity));
        }

        [Fact]
        public async Task Handle_WhenOnlyOneOfSeveralValidatorsFails_ThrowsAndDoesNotCallNext() {
            ValidationBehavior<TestCommand, string> behavior = CreateBehavior(new NameValidator(), new QuantityValidator());
            NextSpy next = new NextSpy();

            ValidationException ex = await Assert.ThrowsAsync<ValidationException>(
                () => behavior.Handle(new TestCommand("Ana", 0), next.Invoke, CancellationToken.None).AsTask());

            Assert.False(next.WasCalled);
            ValidationFailure error = Assert.Single(ex.Errors);
            Assert.Equal(nameof(TestCommand.Quantity), error.PropertyName);
        }
    }
}
