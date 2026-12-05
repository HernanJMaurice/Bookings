using Bookings.Application.Bookings.GetList;
using Bookings.Domain;
using Bookings.Domain.DomainExceptions;
using FluentValidation.Results;

namespace Bookings.Application.Tests.Bookings.GetList
{
    public class GetBookingsQueryValidatorTests
    {
        private static readonly DateTimeOffset TenAm = new DateTimeOffset(2027, 3, 1, 10, 0, 0, TimeSpan.Zero);

        private readonly GetBookingsQueryValidator _validator = new GetBookingsQueryValidator();

        private static GetBookingsQuery Query(
            string? resourceId = null,
            DateTimeOffset? from = null,
            DateTimeOffset? to = null,
            int page = GetBookingsQuery.DefaultPage,
            int pageSize = GetBookingsQuery.DefaultPageSize,
            string? sort = null) =>
            new GetBookingsQuery(resourceId, from, to, page, pageSize, sort);

        private static ValidationFailure SingleFailure(ValidationResult result, string propertyName) {
            ValidationFailure failure = Assert.Single(result.Errors);
            Assert.Equal(propertyName, failure.PropertyName);
            return failure;
        }

        [Fact]
        public void Validate_WithDefaults_IsValid() {
            ValidationResult result = _validator.Validate(Query());

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_WithAllFiltersValid_IsValid() {
            ValidationResult result = _validator.Validate(Query("Room-A", TenAm, TenAm.AddHours(2), 2, 50, "end:desc"));

            Assert.True(result.IsValid);
        }

        // --- page ---

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_WithPageLessThanOne_FailsWithInvalidPage(int page) {
            ValidationResult result = _validator.Validate(Query(page: page));

            ValidationFailure failure = SingleFailure(result, nameof(GetBookingsQuery.Page));
            Assert.Equal(GetBookingsErrors.Codes.InvalidPage, failure.ErrorCode);
            Assert.Equal(GetBookingsErrors.Messages.InvalidPage, failure.ErrorMessage);
        }

        // --- pageSize ---

        [Theory]
        [InlineData(1)]
        [InlineData(GetBookingsQuery.MaxPageSize)]
        public void Validate_WithPageSizeAtTheLimits_IsValid(int pageSize) {
            ValidationResult result = _validator.Validate(Query(pageSize: pageSize));

            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(GetBookingsQuery.MaxPageSize + 1)]
        public void Validate_WithPageSizeOutOfRange_FailsWithInvalidPageSize(int pageSize) {
            ValidationResult result = _validator.Validate(Query(pageSize: pageSize));

            ValidationFailure failure = SingleFailure(result, nameof(GetBookingsQuery.PageSize));
            Assert.Equal(GetBookingsErrors.Codes.InvalidPageSize, failure.ErrorCode);
            Assert.Equal(GetBookingsErrors.Messages.InvalidPageSize, failure.ErrorMessage);
        }

        // --- sort ---

        [Theory]
        [InlineData("createdAt")]
        [InlineData("hola")]
        [InlineData("start:up")]
        public void Validate_WithNotAllowedSort_FailsWithInvalidSort(string sort) {
            ValidationResult result = _validator.Validate(Query(sort: sort));

            ValidationFailure failure = SingleFailure(result, nameof(GetBookingsQuery.Sort));
            Assert.Equal(GetBookingsErrors.Codes.InvalidSort, failure.ErrorCode);
            Assert.Equal(GetBookingsErrors.Messages.InvalidSort, failure.ErrorMessage);
        }

        // --- from / to (decisión 81) ---

        [Fact]
        public void Validate_WithFromAfterTo_FailsOnFromWithInvalidDateRange() {
            ValidationResult result = _validator.Validate(Query(from: TenAm.AddHours(1), to: TenAm));

            ValidationFailure failure = SingleFailure(result, nameof(GetBookingsQuery.From));
            Assert.Equal(GetBookingsErrors.Codes.InvalidDateRange, failure.ErrorCode);
            Assert.Equal(GetBookingsErrors.Messages.InvalidDateRange, failure.ErrorMessage);
        }

        [Fact]
        public void Validate_WithFromEqualToTo_IsValid() {
            // Es válido: devuelve una lista vacía (rango [from, to) vacío).
            ValidationResult result = _validator.Validate(Query(from: TenAm, to: TenAm));

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_WithFromAfterToInAnotherOffset_ComparesTheInstant() {
            // 10:30+01:00 = 09:30Z, que es anterior a 10:00Z: válido.
            DateTimeOffset from = new DateTimeOffset(2027, 3, 1, 10, 30, 0, TimeSpan.FromHours(1));

            ValidationResult result = _validator.Validate(Query(from: from, to: TenAm));

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_WithOnlyFromOrOnlyTo_IsValid() {
            Assert.True(_validator.Validate(Query(from: TenAm)).IsValid);
            Assert.True(_validator.Validate(Query(to: TenAm)).IsValid);
        }

        // --- resourceId ---

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_WithBlankResourceId_IsValid(string resourceId) {
            // En blanco = sin filtro.
            ValidationResult result = _validator.Validate(Query(resourceId: resourceId));

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_WithResourceIdAtMaxLength_IsValid() {
            ValidationResult result = _validator.Validate(Query(resourceId: new string('a', ResourceId.MaxLength)));

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_WithResourceIdTooLong_FailsWithDomainCodeAndListMessage() {
            ValidationResult result = _validator.Validate(Query(resourceId: new string('a', ResourceId.MaxLength + 1)));

            ValidationFailure failure = SingleFailure(result, nameof(GetBookingsQuery.ResourceId));
            Assert.Equal(BookingErrors.Codes.InvalidResource, failure.ErrorCode);
            Assert.Equal(GetBookingsErrors.Messages.InvalidResource, failure.ErrorMessage);
            Assert.DoesNotContain("obligatorio", failure.ErrorMessage);
        }
    }
}
