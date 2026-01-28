using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Domain.Entities
{
    public class Position:BaseEntity
    {
        public string Title { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
