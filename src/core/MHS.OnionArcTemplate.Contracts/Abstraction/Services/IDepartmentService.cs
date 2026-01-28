using MHS.OnionArcTemplate.Contracts.Abstraction.Common;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Domain.Entities;

namespace MHS.OnionArcTemplate.Contracts.Abstraction.Services
{
    public interface IDepartmentService : IGenericService<DepartmentDto, Department>
    {
    }
}
