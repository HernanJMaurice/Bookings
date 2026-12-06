namespace Bookings.Infrastructure.Messaging
{
    // Sección "RabbitMq" de appsettings (o variables RabbitMq__Host, etc. en Docker).
    internal sealed class RabbitMqOptions
    {
        public const string SectionName = "RabbitMq";

        public string Host { get; init; } = string.Empty;
        public int Port { get; init; } = 5672;
        public string VirtualHost { get; init; } = "/";
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }
}
