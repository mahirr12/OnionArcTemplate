using System.Linq.Expressions;
using System.Reflection;
using MHS.OnionArcTemplate.Domain.Abstraction.Common;

namespace MHS.OnionArcTemplate.Application.Pagination.Sorting
{
    public class BaseSort<T> : ISort<T>
    {
        private static readonly string ASCENDING_ORDER = "OrderBy";
        private static readonly string DESCENDING_ORDER = "OrderByDescending";

        private static readonly BindingFlags PROPERTY_BINDING_FLAGS
            = BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance;

        public IQueryable<T> OrderByAscending(IQueryable<T> query, string propertyName)
        {
            return OrderBy(query, propertyName, ASCENDING_ORDER);
        }

        public IQueryable<T> OrderByDescending(IQueryable<T> query, string propertyName)
        {
            return OrderBy(query, propertyName, DESCENDING_ORDER);
        }

        private IQueryable<T> OrderBy(IQueryable<T> query, string propertyName, string orderBy)
        {
            var entityType = typeof(T);

            var propertyInfo = entityType.GetProperty(propertyName, PROPERTY_BINDING_FLAGS);
            if (propertyInfo == null)
            {
                return query;
            }

            ParameterExpression arg = Expression.Parameter(entityType, "x");
            MemberExpression property = Expression.Property(arg, propertyName);
            var selector = Expression.Lambda(property, arg);

            var enumerableType = typeof(Queryable);
            var method = enumerableType.GetMethods()
                .Where(m => m.Name == orderBy && m.IsGenericMethodDefinition)
                .Where(m =>
                {
                    var parameters = m.GetParameters().ToList();
                    return parameters.Count == 2;
                }).Single();

            MethodInfo genericMethod = method
                .MakeGenericMethod(entityType, propertyInfo.PropertyType);
            if (genericMethod == null)
            {
                return query;
            }

            return (IOrderedQueryable<T>)genericMethod
                .Invoke(genericMethod, new object[] { query, selector })! ?? query;
        }
    }
}
