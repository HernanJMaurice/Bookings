using Bookings.Domain;

namespace Bookings.Application.Bookings.GetList
{
    public static class GetBookingsErrors
    {
        public static class Codes
        {
            public const string InvalidPage = "query.invalid_page";
            public const string InvalidPageSize = "query.invalid_page_size";
            public const string InvalidSort = "query.invalid_sort";
            public const string InvalidDateRange = "query.invalid_date_range";
        }

        public static class Messages
        {
            public static readonly string InvalidResource = $"El recurso debe tener como máximo {ResourceId.MaxLength} caracteres";
            public const string InvalidPage = "La página debe ser mayor o igual que 1";
            public static readonly string InvalidPageSize = $"El tamaño de página debe estar entre 1 y {GetBookingsQuery.MaxPageSize}";
            public const string InvalidSort = "El orden debe ser resourceId, status, start o end, con :asc o :desc opcional";
            public const string InvalidDateRange = "La fecha 'from' no puede ser posterior a 'to'";
        }
    }
}
