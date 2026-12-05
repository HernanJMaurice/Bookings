using Bookings.Application.Bookings.Cancel;
using Bookings.Domain;
using Bookings.Domain.DomainExceptions;
using FluentValidation.Results;

namespace Bookings.Application.Tests.Bookings.Cancel
{
    public class CancelBookingCommandValidatorTests
    {
        private readonly CancelBookingCommandValidator _validator = new CancelBookingCommandValidator();

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("Cambio de planes")]
        public void Validate_WithOptionalOrShortReason_IsValid(string? reason) {
            ValidationResult result = _validator.Validate(new CancelBookingCommand(Guid.NewGuid(), reason));

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_WithReasonAtMaxLengthPlusSurroundingSpaces_IsValid() {
            string reason = "  " + new string('a', Booking.CancellationReasonMaxLength) + "  ";

            ValidationResult result = _validator.Validate(new CancelBookingCommand(Guid.NewGuid(), reason));

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_WithReasonOverMaxLength_FailsWithDomainCodeAndMessage() {
            string reason = new string('a', Booking.CancellationReasonMaxLength + 1);

            ValidationResult result = _validator.Validate(new CancelBookingCommand(Guid.NewGuid(), reason));

            ValidationFailure failure = Assert.Single(result.Errors);
            Assert.Equal(nameof(CancelBookingCommand.Reason), failure.PropertyName);
            Assert.Equal(BookingErrors.Codes.InvalidCancellationReason, failure.ErrorCode);
            Assert.Equal(BookingErrors.InvalidCancellationReason.Message, failure.ErrorMessage);
        }
    }
}
