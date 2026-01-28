using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Contracts.DTOs.Employee
{
    public record EmployeeDetailReponseDto : BaseDto
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? FatherName { get; set; }
        public string FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }

        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }

        public Guid DepartmentId { get; set; }
        public string Department { get; set; }
        public Guid PositionId { get; set; }
        public string Position { get; set; }

    }
}
