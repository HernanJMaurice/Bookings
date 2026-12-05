using FluentValidation;
using FluentValidation.Results;
using Mediator;

namespace Bookings.Application.Behaviors
{
    public sealed class ValidationBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
        where TMessage : notnull, IMessage
    {
        private readonly IEnumerable<IValidator<TMessage>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TMessage>> validators) {
            _validators = validators;
        }

        public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken) {
            if (!_validators.Any())
                return await next(message, cancellationToken);

            List<ValidationFailure> failures = new List<ValidationFailure>();

            foreach (IValidator<TMessage> validator in _validators) {
                ValidationResult result = await validator.ValidateAsync(message, cancellationToken);
                failures.AddRange(result.Errors);
            }

            if (failures.Count > 0)
                throw new ValidationException(failures);

            return await next(message, cancellationToken);
        }
    }
}