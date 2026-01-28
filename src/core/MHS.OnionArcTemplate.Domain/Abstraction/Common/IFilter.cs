using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Domain.Abstraction.Common
{
    public interface IFilter<T>
    {
        public IQueryable<T> FilterByEquals(IQueryable<T> query, string propertyName, string value);

        public IQueryable<T> FilterByBoolean(IQueryable<T> query, string propertyName, string value);

        public IQueryable<T> FilterByContains(IQueryable<T> query, string propertyName, string value);

        public IQueryable<T> FilterByGreaterOrEqual(IQueryable<T> query, string propertyName, string value);

        public IQueryable<T> FilterByLessOrEqual(IQueryable<T> query, string propertyName, string value);

        public void SetSecretDataAccessLevel(bool value);
    }
}
