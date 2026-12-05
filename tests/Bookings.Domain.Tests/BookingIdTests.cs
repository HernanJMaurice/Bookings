using Bookings.Domain.DomainExceptions;

namespace Bookings.Domain.Tests
{
    public class BookingIdTests
    {
        [Fact]
        public void New_GeneratesNonEmptyUniqueIds() {
            BookingId first = BookingId.New();
            BookingId second = BookingId.New();

            Assert.NotEqual(Guid.Empty, first.Value);
            Assert.NotEqual(first, second);
        }

        [Fact]
        public void Create_WithEmptyGuid_ThrowsInvalidBookingId() {
            InvalidBookingIdException ex = Assert.Throws<InvalidBookingIdException>(() => BookingId.Create(Guid.Empty));

            Assert.Equal(BookingErrors.Codes.InvalidId, ex.Code);
        }

        [Fact]
        public void Create_WithGuid_KeepsValue() {
            Guid guid = Guid.NewGuid();

            BookingId id = BookingId.Create(guid);

            Assert.Equal(guid, id.Value);
        }

        [Fact]
        public void Equality_SameGuid_AreEqual() {
            Guid guid = Guid.NewGuid();

            Assert.Equal(BookingId.Create(guid), BookingId.Create(guid));
        }
    }
}
