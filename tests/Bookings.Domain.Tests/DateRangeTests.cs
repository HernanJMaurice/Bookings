using Bookings.Domain.DomainExceptions;
using Bookings.Domain.Tests.Builders;

namespace Bookings.Domain.Tests
{
    public class DateRangeTests
    {
        [Fact]
        public void Create_WhenStartEqualsEnd_ThrowsInvalidDateRange() {
            InvalidDateRangeException ex = Assert.Throws<InvalidDateRangeException>(() => DateRange.Create(TestTime.At(10), TestTime.At(10)));

            Assert.Equal(BookingErrors.Codes.InvalidDateRange, ex.Code);
        }

        [Fact]
        public void Create_WhenStartAfterEnd_ThrowsInvalidDateRange() {
            InvalidDateRangeException ex = Assert.Throws<InvalidDateRangeException>(() => DateRange.Create(TestTime.At(11), TestTime.At(10)));

            Assert.Equal(BookingErrors.Codes.InvalidDateRange, ex.Code);
        }

        [Fact]
        public void Create_NormalizesToUtcKeepingTheSameInstant() {
            DateTimeOffset start = new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.FromHours(1));
            DateTimeOffset end = new DateTimeOffset(2026, 12, 10, 11, 0, 0, TimeSpan.FromHours(1));

            DateRange range = DateRange.Create(start, end);

            Assert.Equal(TimeSpan.Zero, range.Start.Offset);
            Assert.Equal(TimeSpan.Zero, range.End.Offset);
            Assert.Equal(start.UtcDateTime, range.Start.UtcDateTime);
            Assert.Equal(end.UtcDateTime, range.End.UtcDateTime);
        }

        [Fact]
        public void Create_ComparesInstantsNotWrittenHours() {
            DateTimeOffset start = new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.FromHours(1));
            DateTimeOffset end = new DateTimeOffset(2026, 12, 10, 7, 0, 0, TimeSpan.FromHours(-3));

            DateRange range = DateRange.Create(start, end);

            Assert.Equal(TestTime.At(9), range.Start);
            Assert.Equal(TestTime.At(10), range.End);
        }

        [Fact]
        public void Equality_SameInstantsWithDifferentOffsets_AreEqual() {
            DateRange inMadrid = DateRange.Create(
                new DateTimeOffset(2026, 12, 10, 11, 0, 0, TimeSpan.FromHours(1)),
                new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.FromHours(1)));

            Assert.Equal(TestTime.Range(10, 0, 11, 0), inMadrid);
        }

        [Theory]
        [InlineData(10, 0, 11, 0, 10, 30, 11, 30, true)]
        [InlineData(10, 30, 11, 30, 10, 0, 11, 0, true)]
        [InlineData(10, 0, 11, 0, 11, 0, 12, 0, false)]
        [InlineData(11, 0, 12, 0, 10, 0, 11, 0, false)]
        [InlineData(10, 0, 12, 0, 10, 30, 11, 30, true)]
        [InlineData(10, 30, 11, 30, 10, 0, 12, 0, true)]
        [InlineData(10, 0, 11, 0, 10, 0, 11, 0, true)]
        [InlineData(10, 0, 11, 0, 12, 0, 13, 0, false)]
        public void Overlaps_ReturnsExpected(
            int aStartH, int aStartM, int aEndH, int aEndM,
            int bStartH, int bStartM, int bEndH, int bEndM,
            bool expected) {
            DateRange a = TestTime.Range(aStartH, aStartM, aEndH, aEndM);
            DateRange b = TestTime.Range(bStartH, bStartM, bEndH, bEndM);

            Assert.Equal(expected, a.Overlaps(b));
        }

        [Fact]
        public void Overlaps_WithDifferentOffsets_ComparesInstants() {
            DateRange madrid = DateRange.Create(
                new DateTimeOffset(2026, 12, 10, 11, 0, 0, TimeSpan.FromHours(1)),
                new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.FromHours(1)));

            Assert.False(madrid.Overlaps(TestTime.Range(11, 0, 12, 0)));
            Assert.True(madrid.Overlaps(TestTime.Range(10, 30, 11, 30)));
        }

        [Fact]
        public void Overlaps_WithNull_ThrowsArgumentNull() {
            DateRange range = TestTime.Range(10, 0, 11, 0);

            Assert.Throws<ArgumentNullException>(() => range.Overlaps(null!));
        }
    }
}
