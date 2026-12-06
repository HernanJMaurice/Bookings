using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Net.Sockets;

namespace Bookings.Infrastructure.Messaging
{
    // Health check de RabbitMQ para /health (§7). El de MassTransit ("masstransit-bus") mide el bus y sus colas de consumo;
    // la Api solo publica (no tiene colas), así que seguía en "Ready" con el broker caído. Este comprueba que RabbitMQ
    // responde en su puerto (conexión TCP con timeout). Decisión 111.
    internal sealed class RabbitMqHealthCheck : IHealthCheck
    {
        private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(2);

        private readonly string _host;
        private readonly int _port;

        public RabbitMqHealthCheck(string host, int port) {
            _host = host;
            _port = port;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) {
            using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(ConnectTimeout);

            try {
                using TcpClient client = new TcpClient();
                await client.ConnectAsync(_host, _port, timeout.Token);
                return HealthCheckResult.Healthy($"RabbitMQ responde en {_host}:{_port}");
            } catch (Exception ex) when (ex is SocketException or OperationCanceledException) {
                return new HealthCheckResult(context.Registration.FailureStatus, $"RabbitMQ no responde en {_host}:{_port}", ex);
            }
        }
    }
}
