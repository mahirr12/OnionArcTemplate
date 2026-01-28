using System.Linq.Expressions;
using System.Reflection;
using MHS.OnionArcTemplate.Domain.Abstraction.Common;

namespace MHS.OnionArcTemplate.Application.Pagination.Filter
{
    public class BaseFilter<T> : IFilter<T>
    {
        private static readonly BindingFlags PROPERTY_BINDING_FLAGS
            = BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance;

        public IQueryable<T> FilterByEquals(IQueryable<T> query, string propertyName, string value)
        {
            var entityType = typeof(T);

            var propertyInfo = entityType.GetProperty(propertyName, PROPERTY_BINDING_FLAGS);
            if (propertyInfo == null)
            {
                return query.Where(p => 1 == 0);
            }

            var right = GetRightConstantExpression(value, propertyInfo);

            ParameterExpression parameterExpression = Expression.Parameter(entityType, "x");
            MemberExpression left = Expression.Property(parameterExpression, propertyName);
            Expression equalPredicate = Expression.Equal(left, right);
            var selector = Expression.Lambda<Func<T, bool>>(equalPredicate, parameterExpression);

            MethodCallExpression whereCallExpression = Expression.Call(
                typeof(Queryable),
                "Where",
                new[] { query.ElementType },
                query.Expression,
                selector);

            return query.Provider.CreateQuery<T>(whereCallExpression);
        }

        public IQueryable<T> FilterByBoolean(IQueryable<T> query, string propertyName, string value)
        {
            var entityType = typeof(T);

            var propertyInfo = entityType.GetProperty(propertyName, PROPERTY_BINDING_FLAGS);
            if (propertyInfo == null) return query;
            if (!Boolean.TryParse(value, out var booleanValue)) return query;

            ParameterExpression parameterExpression = Expression.Parameter(entityType, "x");
            MemberExpression left = Expression.Property(parameterExpression, propertyName);
            ConstantExpression right = Expression.Constant(booleanValue);
            Expression equalPredicate = Expression.Equal(left, right);
            var selector = Expression.Lambda<Func<T, bool>>(equalPredicate, parameterExpression);

            MethodCallExpression whereCallExpression = Expression.Call(
                typeof(Queryable),
                "Where",
                new[] { query.ElementType },
                query.Expression,
                selector);

            return query.Provider.CreateQuery<T>(whereCallExpression);
        }

        public IQueryable<T> FilterByContains(IQueryable<T> query, string propertyName, string value)
        {
            var entityType = typeof(T);

            var propertyInfo = entityType.GetProperty(propertyName, PROPERTY_BINDING_FLAGS);
            if (propertyInfo == null)
            {
                return query.Where(p => 1 == 0);
            }

            ParameterExpression parameterExpression = Expression.Parameter(entityType, "x");
            MemberExpression left = Expression.Property(parameterExpression, propertyName);

            ConstantExpression right = Expression.Constant(value);
            var method = typeof(string).GetMethod("Contains", new[] { typeof(string) });

            MethodCallExpression containCallExpression = Expression.Call(
                left,
                method,
                right);

            var selector = Expression.Lambda<Func<T, bool>>(containCallExpression, parameterExpression);

            MethodCallExpression whereCallExpression = Expression.Call(
                typeof(Queryable),
                "Where",
                new[] { query.ElementType },
                query.Expression,
                selector);

            return query.Provider.CreateQuery<T>(whereCallExpression);
        }

        public IQueryable<T> FilterByGreaterOrEqual(IQueryable<T> query, string propertyName, string value)
        {
            var entityType = typeof(T);

            var propertyInfo = entityType.GetProperty(propertyName, PROPERTY_BINDING_FLAGS);
            if (propertyInfo == null)
            {
                return query.Where(p => 1 == 0);
            }

            var right = GetRightConstantExpression(value, propertyInfo);

            ParameterExpression parameterExpression = Expression.Parameter(entityType, "x");
            MemberExpression left = Expression.Property(parameterExpression, propertyName);
            Expression equalPredicate = Expression.GreaterThanOrEqual(left, right);
            var selector = Expression.Lambda<Func<T, bool>>(equalPredicate, parameterExpression);

            MethodCallExpression whereCallExpression = Expression.Call(
                typeof(Queryable),
                "Where",
                new[] { query.ElementType },
                query.Expression,
                selector);

            return query.Provider.CreateQuery<T>(whereCallExpression);
        }

        public IQueryable<T> FilterByLessOrEqual(IQueryable<T> query, string propertyName, string value)
        {
            var entityType = typeof(T);

            var propertyInfo = entityType.GetProperty(propertyName, PROPERTY_BINDING_FLAGS);
            if (propertyInfo == null)
            {
                return query.Where(p => 1 == 0);
            }

            var right = GetRightConstantExpression(value, propertyInfo);

            ParameterExpression parameterExpression = Expression.Parameter(entityType, "x");
            MemberExpression left = Expression.Property(parameterExpression, propertyName);
            Expression equalPredicate = Expression.LessThanOrEqual(left, right);
            var selector = Expression.Lambda<Func<T, bool>>(equalPredicate, parameterExpression);

            MethodCallExpression whereCallExpression = Expression.Call(
                typeof(Queryable),
                "Where",
                new[] { query.ElementType },
                query.Expression,
                selector);

            return query.Provider.CreateQuery<T>(whereCallExpression);
        }

        public void SetSecretDataAccessLevel(bool value)
        {
            // It can not be implemented on Base
            throw new NotImplementedException();
        }

        private static ConstantExpression GetRightConstantExpression(string value, PropertyInfo propertyInfo)
        {
            var propertyType = propertyInfo.PropertyType;

            if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                // Get the underlying type of the nullable property
                var underlyingType = Nullable.GetUnderlyingType(propertyType);

                if (underlyingType == typeof(int))
                {
                    return Expression.Constant(int.TryParse(value, out int intValue) ? (int?)intValue : null);
                }

                if (underlyingType == typeof(DateTime))
                {
                    return Expression.Constant(DateTime.TryParse(value, out DateTime dateTimeValue) ? (DateTime?)dateTimeValue : null);
                }

                if (underlyingType == typeof(Guid))
                {
                    return Expression.Constant(Guid.TryParse(value, out Guid guidValue) ? (Guid?)guidValue : null, typeof(Guid?));
                }

                // Handle other types if needed
            }
            else
            {

                if (propertyInfo.PropertyType == typeof(int))
                {
                    return Expression.Constant(int.Parse(value));
                }

                if (propertyInfo.PropertyType == typeof(DateTime))
                {
                    return Expression.Constant(DateTime.Parse(value));
                }

                if (propertyInfo.PropertyType == typeof(Guid))
                {
                    return Expression.Constant(Guid.Parse(value));
                }
            }

            return Expression.Constant(value);
        }
    }
}
