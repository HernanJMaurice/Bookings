using Bookings.Domain.Specifications;
using Bookings.Domain.Tests.Builders;

namespace Bookings.Domain.Tests.Specifications
{
    public class ConfirmedOverlappingBookingSpecTests
    {
        private static ConfirmedOverlappingBookingSpec SpecFor(string resource, DateRange range) =>
            new(ResourceId.Create(resource), range, BookingId.New());

        [Fact]
        public void IsSatisfiedBy_ConfirmedSameResourceOverlapping_IsTrue() {
            Booking existing = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Confirmed().Build();

            ConfirmedOverlappingBookingSpec spec = SpecFor("Room-A", TestTime.Range(10, 30, 11, 30));

            Assert.True(spec.IsSatisfiedBy(existing));
        }

        [Fact]
        public void IsSatisfiedBy_ConfirmedSameResourceAdjacent_IsFalse() {
            Booking existing = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Confirmed().Build();

            ConfirmedOverlappingBookingSpec spec = SpecFor("Room-A", TestTime.Range(11, 0, 12, 0));

            Assert.False(spec.IsSatisfiedBy(existing));
        }

        [Fact]
        public void IsSatisfiedBy_ConfirmedOtherResource_IsFalse() {
            Booking existing = new BookingBuilder().WithResource("Room-B").WithRange(10, 0, 11, 0).Confirmed().Build();

            ConfirmedOverlappingBookingSpec spec = SpecFor("Room-A", TestTime.Range(10, 30, 11, 30));

            Assert.False(spec.IsSatisfiedBy(existing));
        }

        [Fact]
        public void IsSatisfiedBy_PendingSameResourceOverlapping_IsFalse() {
            Booking existing = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Build();

            ConfirmedOverlappingBookingSpec spec = SpecFor("Room-A", TestTime.Range(10, 30, 11, 30));

            Assert.False(spec.IsSatisfiedBy(existing));
        }

        [Fact]
        public void IsSatisfiedBy_CancelledSameResourceOverlapping_IsFalse() {
            Booking existing = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Cancelled().Build();

            ConfirmedOverlappingBookingSpec spec = SpecFor("Room-A", TestTime.Range(10, 30, 11, 30));

            Assert.False(spec.IsSatisfiedBy(existing));
        }

        [Fact]
        public void IsSatisfiedBy_TheExcludedBookingItself_IsFalse() {
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Confirmed().Build();

            ConfirmedOverlappingBookingSpec spec = new ConfirmedOverlappingBookingSpec(booking.ResourceId, booking.DateRange, booking.BookingId);

            Assert.False(spec.IsSatisfiedBy(booking));
        }

        [Fact]
        public void Constructor_WithNullResourceId_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() =>
                new ConfirmedOverlappingBookingSpec(null!, TestTime.Range(10, 0, 11, 0), BookingId.New()));
        }

        [Fact]
        public void Constructor_WithNullRange_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() =>
                new ConfirmedOverlappingBookingSpec(ResourceId.Create("Room-A"), null!, BookingId.New()));
        }

        [Fact]
        public void Constructor_WithNullExcludeId_ThrowsArgumentNull() {
            Assert.Throws<ArgumentNullException>(() =>
                new ConfirmedOverlappingBookingSpec(ResourceId.Create("Room-A"), TestTime.Range(10, 0, 11, 0), null!));
        }

        [Theory]
        [InlineData(10, 0, 11, 0, 10, 30, 11, 30)]
        [InlineData(10, 30, 11, 30, 10, 0, 11, 0)]
        [InlineData(10, 0, 11, 0, 11, 0, 12, 0)]
        [InlineData(11, 0, 12, 0, 10, 0, 11, 0)]
        [InlineData(10, 0, 12, 0, 10, 30, 11, 30)]
        [InlineData(10, 30, 11, 30, 10, 0, 12, 0)]
        [InlineData(10, 0, 11, 0, 10, 0, 11, 0)]
        [InlineData(10, 0, 11, 0, 12, 0, 13, 0)]
        public void Spec_MatchesDateRangeOverlaps(
            int aStartH, int aStartM, int aEndH, int aEndM,
            int bStartH, int bStartM, int bEndH, int bEndM) {
            DateRange requested = TestTime.Range(aStartH, aStartM, aEndH, aEndM);
            Booking existing = new BookingBuilder()
                .WithRange(bStartH, bStartM, bEndH, bEndM)
                .Confirmed()
                .Build();

            ConfirmedOverlappingBookingSpec spec = SpecFor("Room-A", requested);

            Assert.Equal(requested.Overlaps(existing.DateRange), spec.IsSatisfiedBy(existing));
        }
    }
}
