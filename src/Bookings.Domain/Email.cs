using System.Text.RegularExpressions;
using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain
{
    public sealed record Email
    {
        public const int MaxLength = 254;

        private static readonly Regex EmailPattern = new(
            @"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$",
            RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(100));

        public string Value { get; }

        private Email(string value) => Value = value;

        public static Email Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidEmailException();

            string normalized = value.Trim().ToLowerInvariant();

            if (normalized.Length > MaxLength)
                throw new InvalidEmailException();

            if (!EmailPattern.IsMatch(normalized))
                throw new InvalidEmailException();

            return new Email(normalized);
        }

        public override string ToString() => Value;
    }
}
