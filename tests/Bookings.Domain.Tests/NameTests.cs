using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain.Tests
{
    public class NameTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_WhenEmpty_ThrowsInvalidName(string? value) {
            InvalidNameException ex = Assert.Throws<InvalidNameException>(() => Name.Create(value!));

            Assert.Equal(BookingErrors.Codes.InvalidName, ex.Code);
        }

        [Fact]
        public void Create_WithExactlyMaxLength_IsValid() {
            string value = new string('a', Name.MaxLength);

            Name name = Name.Create(value);

            Assert.Equal(value, name.Value);
        }

        [Fact]
        public void Create_WhenLongerThanMaxLength_ThrowsInvalidName() {
            string value = new string('a', Name.MaxLength + 1);

            InvalidNameException ex = Assert.Throws<InvalidNameException>(() => Name.Create(value));

            Assert.Equal(BookingErrors.Codes.InvalidName, ex.Code);
        }

        [Fact]
        public void Create_TrimsSurroundingSpaces() {
            Name name = Name.Create("  Ana  ");

            Assert.Equal("Ana", name.Value);
        }

        [Fact]
        public void Create_MeasuresLengthAfterTrim() {
            string value = "   " + new string('a', Name.MaxLength) + "   ";

            Name name = Name.Create(value);

            Assert.Equal(Name.MaxLength, name.Value.Length);
        }

        [Fact]
        public void Equality_SameValue_AreEqual() {
            Assert.Equal(Name.Create("Ana"), Name.Create(" Ana "));
        }
    }
}
