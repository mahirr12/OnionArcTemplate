using System.Reflection;
using MHS.OnionArcTemplate.Domain.Abstraction.Common;

namespace MHS.OnionArcTemplate.Application.Pagination
{
    public static class SortingService
    {
        private static readonly string ASCENDING_ORDER = "OrderBy";
        private static readonly string DESCENDING_ORDER = "OrderByDescending";

        private static readonly BindingFlags PROPERTY_BINDING_FLAGS
            = BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance;

        public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, string? sortingQueryString, ISort<T> sorting)
        {
            if (!query.Any() || string.IsNullOrWhiteSpace(sortingQueryString))
                return query;

            var orderParams = sortingQueryString.Trim().Split(',');
            bool isFirst = true;

            foreach (var param in orderParams)
            {
                if (string.IsNullOrWhiteSpace(param)) continue;

                var parts = param.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var propertyName = parts[0];
                var isDescending = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

                if (isFirst)
                {
                    query = isDescending
                        ? sorting.OrderByDescending(query, propertyName)
                        : sorting.OrderByAscending(query, propertyName);

                    isFirst = false;
                }
                else
                {
                    query = isDescending
                        ? sorting.OrderByDescending(query, propertyName) // Fixed: Removed ThenByDescending
                        : sorting.OrderByAscending(query, propertyName); // Fixed: Removed ThenByAscending
                }
            }

            return query;
        }
    }
}
