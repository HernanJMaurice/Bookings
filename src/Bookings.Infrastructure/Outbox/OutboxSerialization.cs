using System.Text.Json;

namespace Bookings.Infrastructure.Outbox
{
    internal static class OutboxSerialization
    {
        public static readonly JsonSerializerOptions Options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
    }
}
