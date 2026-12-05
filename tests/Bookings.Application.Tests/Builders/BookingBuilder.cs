using Bookings.Domain;

namespace Bookings.Application.Tests.Builders
{
    // Copia de Bookings.Domain.Tests (decisión 67). Patrón Builder: crea reservas válidas por defecto y permite cambiar solo lo que importa en cada test.
    public sealed class BookingBuilder
    {
        private string _resourceId = "Room-A";
        private string _customerName = "Ana Pérez";
        private string _customerEmail = "ana@example.com";
        private DateTimeOffset _start = TestTime.At(10);
        private DateTimeOffset _end = TestTime.At(11);
        private DateTimeOffset _now = TestTime.Now;
        private BookingStatus _status = BookingStatus.Pending;
        private string? _cancellationReason;

        public BookingBuilder WithResource(string resourceId) {
            _resourceId = resourceId;
            return this;
        }

        public BookingBuilder WithCustomer(string name, string email) {
            _customerName = name;
            _customerEmail = email;
            return this;
        }

        public BookingBuilder WithRange(DateTimeOffset start, DateTimeOffset end) {
            _start = start;
            _end = end;
            return this;
        }

        public BookingBuilder WithRange(int startHour, int startMinute, int endHour, int endMinute) =>
            WithRange(TestTime.At(startHour, startMinute), TestTime.At(endHour, endMinute));

        public BookingBuilder WithNow(DateTimeOffset now) {
            _now = now;
            return this;
        }

        public BookingBuilder Confirmed() {
            _status = BookingStatus.Confirmed;
            return this;
        }

        public BookingBuilder Cancelled(string? reason = null) {
            _status = BookingStatus.Cancelled;
            _cancellationReason = reason;
            return this;
        }

        public Booking Build() {
            Booking booking = Booking.Create(
                ResourceId.Create(_resourceId),
                Customer.Create(Name.Create(_customerName), Email.Create(_customerEmail)),
                DateRange.Create(_start, _end),
                _now);

            if (_status == BookingStatus.Confirmed)
                booking.Confirm(false, _now);
            else if (_status == BookingStatus.Cancelled)
                booking.Cancel(_cancellationReason, _now);

            return booking;
        }
    }
}
