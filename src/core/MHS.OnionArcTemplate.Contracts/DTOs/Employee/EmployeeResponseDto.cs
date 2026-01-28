namespace MHS.OnionArcTemplate.Contracts.DTOs.Employee
{
    public record EmployeeResponseDto : BaseDto
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? FatherName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public Guid DepartmentId { get; set; }
        public Guid PositionId { get; set; }

    }
}
