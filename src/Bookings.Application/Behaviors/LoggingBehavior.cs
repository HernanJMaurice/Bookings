using Mediator;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Bookings.Application.Behaviors
{
    public sealed class LoggingBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
        where TMessage : notnull, IMessage
    {
        private readonly ILogger<LoggingBehavior<TMessage, TResponse>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TMessage, TResponse>> logger) {
            _logger = logger;
        }

        public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken) {
            string messageName = typeof(TMessage).Name;

            _logger.LogInformation("Handling {MessageName}", messageName);

            Stopwatch stopwatch = Stopwatch.StartNew();

            try {
                TResponse response = await next(message, cancellationToken);

                _logger.LogInformation("Handled {MessageName} in {ElapsedMilliseconds} ms", messageName, stopwatch.ElapsedMilliseconds);

                return response;
            } catch (Exception ex) {
                _logger.LogWarning(ex, "{MessageName} failed after {ElapsedMilliseconds} ms", messageName, stopwatch.ElapsedMilliseconds);

                throw;
            }
        }
    }
}
