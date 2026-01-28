using MHS.OnionArcTemplate.Domain.Abstraction.Common;
using MHS.OnionArcTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MHS.OnionArcTemplate.Application.Pagination.Filter
{
    public class EmployeeFilter : DecoratorFilter<Employee>
    {
        private static readonly string EXCEPTION_USER_PARAMETER = "UserId";
        public EmployeeFilter(IFilter<Employee> filter) : base(filter)
        {
        }

        public override IQueryable<Employee> FilterByEquals(IQueryable<Employee> query, string propertyName, string value)
        {


            if (propertyName.ToLower().Equals(EXCEPTION_USER_PARAMETER.ToLower()))
            {
                return FilterByUser(query, value);
            }

            return base.FilterByEquals(query, propertyName, value);
        }

        private IQueryable<Employee> FilterByUser(
        IQueryable<Employee> query, string value)
        {
            return query
                .Include(p => p.User)
                .Where(p => p.User != null && p.User.Id.Equals(Guid.Parse(value)));
        }
    }
}
