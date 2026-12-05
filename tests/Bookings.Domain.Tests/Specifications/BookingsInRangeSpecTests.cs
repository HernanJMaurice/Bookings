using Bookings.Domain.Specifications;
using Bookings.Domain.Tests.Builders;

namespace Bookings.Domain.Tests.Specifications
{
    // Filtro del listado (F2): una reserva aparece si intersecta [from, to), con from/to opcionales (decisiones 76 y 81).
    // La reserva de referencia es Room-A, 10:00–11:00 (UTC) del día de TestTime.
    public class BookingsInRangeSpecTests
    {
        private static Booking RoomA10To11() =>
            new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Build();

        private static BookingsInRangeSpec SpecFor(string? resource, DateTimeOffset? from, DateTimeOffset? to) =>
            new BookingsInRangeSpec(resource is null ? null : ResourceId.Create(resource), from, to);

        [Fact]
        public void IsSatisfiedBy_WithoutFilters_IsTrue() {
            BookingsInRangeSpec spec = SpecFor(null, null, null);

            Assert.True(spec.IsSatisfiedBy(RoomA10To11()));
        }

        [Fact]
        public void IsSatisfiedBy_SameResource_IsTrue() {
            BookingsInRangeSpec spec = SpecFor("Room-A", null, null);

            Assert.True(spec.IsSatisfiedBy(RoomA10To11()));
        }

        [Fact]
        public void IsSatisfiedBy_OtherResource_IsFalse() {
            BookingsInRangeSpec spec = SpecFor("Room-B", null, null);

            Assert.False(spec.IsSatisfiedBy(RoomA10To11()));
        }

        [Fact]
        public void IsSatisfiedBy_OtherResourceInsideTheRange_IsFalse() {
            BookingsInRangeSpec spec = SpecFor("Room-B", TestTime.At(9), TestTime.At(12));

            Assert.False(spec.IsSatisfiedBy(RoomA10To11()));
        }

        // CA9: devuelve solo las que intersectan
        [Theory]
        [InlineData(9, 0, 10, 30)]    // se solapa por el inicio
        [InlineData(10, 30, 12, 0)]   // se solapa por el final
        [InlineData(10, 15, 10, 45)]  // el filtro está dentro de la reserva
        [InlineData(9, 0, 12, 0)]     // la reserva está dentro del filtro
        [InlineData(10, 0, 11, 0)]    // exactamente el mismo rango
        public void IsSatisfiedBy_RangeThatIntersects_IsTrue(int fromH, int fromM, int toH, int toM) {
            BookingsInRangeSpec spec = SpecFor("Room-A", TestTime.At(fromH, fromM), TestTime.At(toH, toM));

            Assert.True(spec.IsSatisfiedBy(RoomA10To11()));
        }

        // Semiabierto: tocar el borde no es intersectar
        [Theory]
        [InlineData(9, 0, 10, 0)]     // adyacente por la izquierda (to == Start)
        [InlineData(11, 0, 12, 0)]    // adyacente por la derecha (from == End)
        [InlineData(7, 0, 8, 0)]      // antes, sin tocar
        [InlineData(13, 0, 14, 0)]    // después, sin tocar
        public void IsSatisfiedBy_RangeThatDoesNotIntersect_IsFalse(int fromH, int fromM, int toH, int toM) {
            BookingsInRangeSpec spec = SpecFor("Room-A", TestTime.At(fromH, fromM), TestTime.At(toH, toM));

            Assert.False(spec.IsSatisfiedBy(RoomA10To11()));
        }

        // Solo from: aparece si termina después de from
        [Theory]
        [InlineData(10, 59, true)]
        [InlineData(11, 0, false)]
        public void IsSatisfiedBy_OnlyFrom_MatchesWhenEndIsAfterFrom(int fromH, int fromM, bool expected) {
            BookingsInRangeSpec spec = SpecFor(null, TestTime.At(fromH, fromM), null);

            Assert.Equal(expected, spec.IsSatisfiedBy(RoomA10To11()));
        }

        // Solo to: aparece si empieza antes de to
        [Theory]
        [InlineData(10, 1, true)]
        [InlineData(10, 0, false)]
        public void IsSatisfiedBy_OnlyTo_MatchesWhenStartIsBeforeTo(int toH, int toM, bool expected) {
            BookingsInRangeSpec spec = SpecFor(null, null, TestTime.At(toH, toM));

            Assert.Equal(expected, spec.IsSatisfiedBy(RoomA10To11()));
        }

        // D5 (81): from == to es un rango vacío, aunque el instante esté dentro de la reserva
        [Fact]
        public void IsSatisfiedBy_FromEqualsToInsideTheBooking_IsFalse() {
            BookingsInRangeSpec spec = SpecFor("Room-A", TestTime.At(10, 30), TestTime.At(10, 30));

            Assert.False(spec.IsSatisfiedBy(RoomA10To11()));
        }

        // La spec no valida: con from > to simplemente no encuentra nada (el 400 lo da el validador)
        [Fact]
        public void IsSatisfiedBy_FromAfterTo_IsFalse() {
            BookingsInRangeSpec spec = SpecFor("Room-A", TestTime.At(10, 45), TestTime.At(10, 15));

            Assert.False(spec.IsSatisfiedBy(RoomA10To11()));
        }

        // D9 (85): no filtra por estado
        [Fact]
        public void IsSatisfiedBy_ConfirmedInsideTheRange_IsTrue() {
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Confirmed().Build();
            BookingsInRangeSpec spec = SpecFor("Room-A", TestTime.At(9), TestTime.At(12));

            Assert.True(spec.IsSatisfiedBy(booking));
        }

        [Fact]
        public void IsSatisfiedBy_CancelledInsideTheRange_IsTrue() {
            Booking booking = new BookingBuilder().WithResource("Room-A").WithRange(10, 0, 11, 0).Cancelled("Cambio de planes").Build();
            BookingsInRangeSpec spec = SpecFor("Room-A", TestTime.At(9), TestTime.At(12));

            Assert.True(spec.IsSatisfiedBy(booking));
        }

        // from/to con offset se comparan como su equivalente en UTC
        [Fact]
        public void IsSatisfiedBy_RangeWithOffset_IsComparedInUtc() {
            TimeSpan plusOne = TimeSpan.FromHours(1);
            DateTimeOffset from = TestTime.At(10, 30).ToOffset(plusOne);   // 11:30+01:00 = 10:30Z
            DateTimeOffset to = TestTime.At(12, 0).ToOffset(plusOne);      // 13:00+01:00 = 12:00Z
            BookingsInRangeSpec spec = SpecFor("Room-A", from, to);

            Assert.True(spec.IsSatisfiedBy(RoomA10To11()));
        }

        [Fact]
        public void IsSatisfiedBy_AdjacentRangeWithOffset_IsFalse() {
            DateTimeOffset from = TestTime.At(11, 0).ToOffset(TimeSpan.FromHours(1));   // 12:00+01:00 = 11:00Z = End
            BookingsInRangeSpec spec = SpecFor("Room-A", from, null);

            Assert.False(spec.IsSatisfiedBy(RoomA10To11()));
        }
    }
}
