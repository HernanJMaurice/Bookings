using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain.Tests
{
    public class ResourceIdTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_WhenEmpty_ThrowsInvalidResource(string? value) {
            InvalidResourceException ex = Assert.Throws<InvalidResourceException>(() => ResourceId.Create(value!));

            Assert.Equal(BookingErrors.Codes.InvalidResource, ex.Code);
        }

        [Fact]
        public void Create_WithExactlyMaxLength_IsValid() {
            string value = new string('a', ResourceId.MaxLength);

            ResourceId resourceId = ResourceId.Create(value);

            Assert.Equal(value, resourceId.Value);
        }

        [Fact]
        public void Create_WhenLongerThanMaxLength_ThrowsInvalidResource() {
            string value = new string('a', ResourceId.MaxLength + 1);

            InvalidResourceException ex = Assert.Throws<InvalidResourceException>(() => ResourceId.Create(value));

            Assert.Equal(BookingErrors.Codes.InvalidResource, ex.Code);
        }

        [Fact]
        public void Create_MeasuresLengthAfterTrim() {
            string value = "   " + new string('a', ResourceId.MaxLength) + "   ";

            ResourceId resourceId = ResourceId.Create(value);

            Assert.Equal(ResourceId.MaxLength, resourceId.Value.Length);
        }

        [Fact]
        public void Create_TrimsSurroundingSpaces() {
            ResourceId resourceId = ResourceId.Create("  Room-A  ");

            Assert.Equal("Room-A", resourceId.Value);
        }

        [Fact]
        public void Equality_SameValue_AreEqual() {
            Assert.Equal(ResourceId.Create("Room-A"), ResourceId.Create("Room-A"));
        }
    }
}
