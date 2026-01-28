using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Domain.Abstraction.Common
{
    public interface ISort<T>
    {
        public IQueryable<T> OrderByAscending(IQueryable<T> query, string propertyName);

        public IQueryable<T> OrderByDescending(IQueryable<T> query, string propertyName);
    }
}
