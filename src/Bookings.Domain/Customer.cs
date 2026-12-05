namespace Bookings.Domain
{
    public sealed record Customer
    {
        public Name Name { get; }
        public Email Email { get; }

        private Customer(Name name, Email email) {
            Name = name;
            Email = email;
        }

        public static Customer Create(Name name, Email email) {
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(email);

            return new Customer(name, email);
        }
    }
}
