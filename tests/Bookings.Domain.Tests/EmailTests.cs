using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain.Tests
{
    public class EmailTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_WhenEmpty_ThrowsInvalidEmail(string? value) {
            InvalidEmailException ex = Assert.Throws<InvalidEmailException>(() => Email.Create(value!));

            Assert.Equal(BookingErrors.Codes.InvalidEmail, ex.Code);
        }

        [Theory]
        [InlineData("ana@x.com")]
        [InlineData("ana.perez@mail.co.uk")]
        [InlineData("ana+reservas@example.org")]
        public void Create_WithValidFormat_IsValid(string value) {
            Email email = Email.Create(value);

            Assert.Equal(value, email.Value);
        }

        [Theory]
        [InlineData("a@b")]
        [InlineData("ana@localhost")]
        [InlineData("ana@x..com")]
        [InlineData("ana@.com")]
        [InlineData("ana@x.com.")]
        [InlineData("ana @x.com")]
        [InlineData("a@@x.com")]
        [InlineData("@x.com")]
        [InlineData("ana.x.com")]
        public void Create_WithInvalidFormat_ThrowsInvalidEmail(string value) {
            InvalidEmailException ex = Assert.Throws<InvalidEmailException>(() => Email.Create(value));

            Assert.Equal(BookingErrors.Codes.InvalidEmail, ex.Code);
        }

        [Fact]
        public void Create_TrimsAndLowercases() {
            Email email = Email.Create("  Ana@X.COM  ");

            Assert.Equal("ana@x.com", email.Value);
        }

        [Fact]
        public void Create_WithExactlyMaxLength_IsValid() {
            const string domain = "@x.com";
            string value = new string('a', Email.MaxLength - domain.Length) + domain;

            Email email = Email.Create(value);

            Assert.Equal(Email.MaxLength, email.Value.Length);
        }

        [Fact]
        public void Create_WhenLongerThanMaxLength_ThrowsInvalidEmail() {
            const string domain = "@x.com";
            string value = new string('a', Email.MaxLength - domain.Length + 1) + domain;

            InvalidEmailException ex = Assert.Throws<InvalidEmailException>(() => Email.Create(value));

            Assert.Equal(BookingErrors.Codes.InvalidEmail, ex.Code);
        }

        [Fact]
        public void Equality_DifferentCase_AreEqualAfterNormalization() {
            Assert.Equal(Email.Create("Ana@X.com"), Email.Create("ana@x.com"));
        }
    }
}
