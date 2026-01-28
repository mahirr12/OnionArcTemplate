using MHS.OnionArcTemplate.Domain.Abstraction.Common;

namespace MHS.OnionArcTemplate.Application.Pagination.Filter
{
    public abstract class DecoratorFilter<T> : IFilter<T>
    {
        private readonly IFilter<T> _filter;

        protected DecoratorFilter(IFilter<T> filter)
        {
            _filter = filter;
        }

        public virtual IQueryable<T> FilterByEquals(IQueryable<T> query, string propertyName, string value)
            => _filter.FilterByEquals(query, propertyName, value);

        public virtual IQueryable<T> FilterByBoolean(IQueryable<T> query, string propertyName, string value)
            => _filter.FilterByBoolean(query, propertyName, value);

        public virtual IQueryable<T> FilterByContains(IQueryable<T> query, string propertyName, string value)
            => _filter.FilterByContains(query, propertyName, value);

        public virtual IQueryable<T> FilterByGreaterOrEqual(IQueryable<T> query, string propertyName, string value)
            => _filter.FilterByGreaterOrEqual(query, propertyName, value);

        public virtual IQueryable<T> FilterByLessOrEqual(IQueryable<T> query, string propertyName, string value)
            => _filter.FilterByLessOrEqual(query, propertyName, value);

        public virtual void SetSecretDataAccessLevel(bool value)
            => _filter.SetSecretDataAccessLevel(value);
    }
}
