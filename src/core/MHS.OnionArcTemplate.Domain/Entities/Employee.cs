namespace MHS.OnionArcTemplate.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; } 
        public string Surname { get; set; } 
        public string? FatherName { get; set; } 
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        // Department əlaqəsi
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; }

        // Position əlaqəsi
        public Guid PositionId { get; set; }
        public Position Position { get; set; }

        // ASP.NET Identity User
        public Guid? UserId { get; set; }
        public AppUser User { get; set; }
    }
}
