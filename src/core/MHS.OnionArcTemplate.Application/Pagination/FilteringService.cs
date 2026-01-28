using MHS.OnionArcTemplate.Domain.Abstraction.Common;

namespace MHS.OnionArcTemplate.Application.Pagination
{
    public static class FilteringService
    {
        public static IQueryable<T> ApplyFilter<T>(
            this IQueryable<T> query, string? filterQueryString, IFilter<T> filter)
        {
            if (!query.Any())
            {
                return query;
            }

            if (string.IsNullOrWhiteSpace(filterQueryString))
                return query;

            var filterParams = filterQueryString.Trim().Split(',');
            foreach (var filterParam in filterParams)
            {
                if (string.IsNullOrEmpty(filterParam) ||
                    !(filterParam.Contains("[") && filterParam.Contains("]"))) continue;

                var expression = GetExpression(filterParam);

                var filters = filterParam.Split($"[{expression}]");
                if (filters.Length != 2) continue;

                var propertyFromQuery = filters[0].Trim();
                var valueFromQuery = filters[1].Trim();

                switch (expression)
                {
                    case "=":
                        query = filter.FilterByEquals(query, propertyFromQuery, valueFromQuery);
                        break;
                    case "like":
                        query = filter.FilterByContains(query, propertyFromQuery, valueFromQuery);
                        break;
                    case "is":
                        query = filter.FilterByBoolean(query, propertyFromQuery, valueFromQuery);
                        break;
                    case "ge":
                        query = filter.FilterByGreaterOrEqual(query, propertyFromQuery, valueFromQuery);
                        break;
                    case "le":
                        query = filter.FilterByLessOrEqual(query, propertyFromQuery, valueFromQuery);
                        break;
                }
            }

            return query;
        }

        private static string GetExpression(string filter)
        {
            var startIndex = filter.IndexOf("[", StringComparison.Ordinal) + 1;
            var length = filter.IndexOf("]", StringComparison.Ordinal) - startIndex;
            var operation = filter.Substring(startIndex, length);
            return operation;
        }
    }
}
