
using MHS.OnionArcTemplate.Contracts.Abstraction.Common;
using MHS.OnionArcTemplate.Contracts.DTOs.Employee;
using MHS.OnionArcTemplate.Contracts.Utils;
using MHS.OnionArcTemplate.Domain.Entities;

namespace MHS.OnionArcTemplate.Contracts.Abstraction.Services
{
    public interface IEmployeeService : IGenericService<EmployeeResponseDto, Employee>
    {
        Task<ServiceResponseDto<EmployeeDetailReponseDto>>CreateEmployeeWithUser(EmployeeRequestDto dto);
        Task<ServiceResponseDto<EmployeeDetailReponseDto>> GetDetailByIdAsync(Guid id);
    }
}
