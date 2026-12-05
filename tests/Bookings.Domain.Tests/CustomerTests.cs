namespace Bookings.Domain.Tests
{
    public class CustomerTests
    {
        [Fact]
        public void Create_WithNullName_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() => Customer.Create(null!, Email.Create("ana@x.com")));
        }

        [Fact]
        public void Create_WithNullEmail_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() => Customer.Create(Name.Create("Ana"), null!));
        }

        [Fact]
        public void Create_KeepsNameAndEmail() {
            Name name = Name.Create("Ana");
            Email email = Email.Create("ana@x.com");

            Customer customer = Customer.Create(name, email);

            Assert.Equal(name, customer.Name);
            Assert.Equal(email, customer.Email);
        }

        [Fact]
        public void Equality_SameValues_AreEqual() {
            Customer first = Customer.Create(Name.Create("Ana"), Email.Create("ana@x.com"));
            Customer second = Customer.Create(Name.Create("Ana"), Email.Create("ANA@X.COM"));

            Assert.Equal(first, second);
        }
    }
}
