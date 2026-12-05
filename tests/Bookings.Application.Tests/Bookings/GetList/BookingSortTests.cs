using Bookings.Application.Bookings.GetList;

namespace Bookings.Application.Tests.Bookings.GetList
{
    public class BookingSortTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void TryParse_WithoutValue_ReturnsDefaultStartAscending(string? value) {
            bool ok = BookingSort.TryParse(value, out BookingSort? sort);

            Assert.True(ok);
            Assert.Equal(BookingSort.Default, sort);
            Assert.Equal(BookingSortField.Start, sort!.Field);
            Assert.False(sort.Descending);
        }

        [Theory]
        [InlineData("resourceId", BookingSortField.ResourceId, false)]
        [InlineData("status", BookingSortField.Status, false)]
        [InlineData("start", BookingSortField.Start, false)]
        [InlineData("end", BookingSortField.End, false)]
        [InlineData("start:asc", BookingSortField.Start, false)]
        [InlineData("end:desc", BookingSortField.End, true)]
        [InlineData("STATUS:DESC", BookingSortField.Status, true)]
        [InlineData("ResourceId:Asc", BookingSortField.ResourceId, false)]
        [InlineData(" start : desc ", BookingSortField.Start, true)]
        public void TryParse_WithAllowedValue_ReturnsFieldAndDirection(string value, BookingSortField expectedField, bool expectedDescending) {
            bool ok = BookingSort.TryParse(value, out BookingSort? sort);

            Assert.True(ok);
            Assert.Equal(expectedField, sort!.Field);
            Assert.Equal(expectedDescending, sort.Descending);
        }

        [Theory]
        [InlineData("createdAt")]        // ya no se permite (decisión 79: recurso, estado, inicio y fin)
        [InlineData("customerName")]
        [InlineData("hola")]
        [InlineData("start:up")]
        [InlineData("start:desc:x")]
        [InlineData(":desc")]
        [InlineData("start:")]
        public void TryParse_WithNotAllowedValue_ReturnsFalse(string value) {
            bool ok = BookingSort.TryParse(value, out BookingSort? sort);

            Assert.False(ok);
            Assert.Null(sort);
        }
    }
}
