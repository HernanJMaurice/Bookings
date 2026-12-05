using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain
{
    public sealed record ResourceId
    {
        public const int MaxLength = 25;

        public string Value { get; }

        private ResourceId(string value) => Value = value;

        public static ResourceId Create(string resourceId) {
            if (string.IsNullOrWhiteSpace(resourceId) || resourceId.Trim().Length > MaxLength)
                throw new InvalidResourceException();

            return new ResourceId(resourceId.Trim());
        }

        public override string ToString() => Value.ToString();
    }
}
