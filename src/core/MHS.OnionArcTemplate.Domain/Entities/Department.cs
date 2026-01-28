using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Domain.Entities
{
    public class Department:BaseEntity
    {
        public string Name { get; set; }

        // Recursive əlaqə
        public Guid? ParentId { get; set; }
        public Department Parent { get; set; }

        public ICollection<Department> SubDepartments { get; set; }
        public ICollection<Employee> Employees { get; set; }
    }

}
