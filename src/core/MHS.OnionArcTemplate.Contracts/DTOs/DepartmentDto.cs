

namespace MHS.OnionArcTemplate.Contracts.DTOs;

public record DepartmentDto : BaseDto
{
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
}