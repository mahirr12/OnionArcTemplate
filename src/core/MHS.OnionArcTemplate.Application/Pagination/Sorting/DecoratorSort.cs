using MHS.OnionArcTemplate.Domain.Abstraction.Common;

namespace MHS.OnionArcTemplate.Application.Pagination.Sorting
{
    public abstract class DecoratorSort<T> : ISort<T>
    {
        private readonly ISort<T> _sorting;

        protected DecoratorSort(ISort<T> sorting)
        {
            _sorting = sorting;
        }

        public virtual IQueryable<T> OrderByAscending(IQueryable<T> query, string propertyName)
            => _sorting.OrderByAscending(query, propertyName);

        public virtual IQueryable<T> OrderByDescending(IQueryable<T> query, string propertyName)
            => _sorting.OrderByDescending(query, propertyName);
    }
}
